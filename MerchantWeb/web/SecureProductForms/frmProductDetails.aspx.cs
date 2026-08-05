using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;

public partial class frmProductDetails : frmBaseDataEntry
{
    #region Properties

    private List<PaymentXP.BusinessObjects.Subscription> SubscriptionList = null;

    private int ProductId = int.MinValue;

    #endregion

    #region Implementing frmBaseDataEntry

    public override void FormShow(string ID)
    {
        List<Product> productList = DataProduct.GetAgentProductList(new Guid(UserSessions.CurrentMerchant.AgentUID));

        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == this.ProductId);

        this.GetSubscriptionList();

        if (product == null) { return; }

        this.ProductName.Text = product.Name;
        this.MarketingContent.Text = product.MarketingContent;

        if (product.FeeList != null)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("FeeName", typeof(System.String)));
            dt.Columns.Add(new DataColumn("MerchantCost", typeof(System.Decimal)));

            DataRow row = null;
            foreach (var x in product.FeeList)
            {
                row = dt.NewRow();
                row["FeeName"] = x.Name;
                row["MerchantCost"] = x.MerchantCost;
                dt.Rows.Add(row);
            }

            FeeGrid.DataSource = dt;
            FeeGrid.DataBind();
        }
        else
        {
            FeePanel.Visible = false;
            return;
        }

        if (SubscriptionList != null)
        {
            Subscription subscription = SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == this.ProductId);
            if (subscription != null)
            {
                if (subscription.IsActive)
                {
                    this.AgreementPanel.Visible = false;
                }
            }
        }

        AgreementBox.Text = String.Format("I agree to the following {0}", GetContractLink());

        Submit.Attributes.Add("onclick", "return confirm(\"You are about to submit your request. Do you want to proceed?\");");
    }

    public override void FormNew()
    {
        throw new NotImplementedException();
    }

    public override bool FormDelete()
    {
        throw new NotImplementedException();
    }

    public override bool FormDataCheck()
    {
        if (!AgreementBox.Checked)
        {
            DisplayError("You cannot subscribe without confirming that you agree to the Terms & Conditions. 'I Agree' is unchecked.");
            return false;
        }

        if (!BillingAuthBox.Checked)
        {
            DisplayError("You cannot subscribe without confirming that you authorize Billing. Billing Authorization is unchecked.");
            return false;
        }

        return true;
    }

    public override void FormClear()
    {
        throw new NotImplementedException();
    }

    public override bool FormSave()
    {
        this.SetProductId();

        List<Product> productList = DataProduct.GetAgentProductList(new Guid(UserSessions.CurrentMerchant.AgentUID));

        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == this.ProductId);

        DataProduct.InsertMerchantProductSubscription(
                                            ProductId,
                                            int.Parse(UserSessions.CurrentMerchant.ID),
                                            true,
                                            (int)ePortals.MERCHANT,
                                            int.Parse(UserSessions.CurrentUser.UserID));

        if (product.FeeList != null)
        {
            switch (product.ProductId)
            {
                case 2:
                    DataProduct.InsertMerchantProductFeesPaymentXP(new Guid(UserSessions.CurrentMerchant.MerchantAppUID),
                                        product.FeeList.First(x => x.FeeId == 170).MerchantCost,
                                        product.FeeList.First(x => x.FeeId == 150).MerchantCost,
                                        product.FeeList.First(x => x.FeeId == 160).MerchantCost);
                    break;
                case 3:
                    DataProduct.InsertMerchantProductFeesCBMS(
                                        new Guid(UserSessions.CurrentMerchant.MerchantAppUID),
                                        product.FeeList.First(x => x.FeeId == 281).MerchantCost,
                                        product.FeeList.First(x => x.FeeId == 282).MerchantCost,
                                        product.FeeList.First(x => x.FeeId == 283).MerchantCost);
                    break;
                case 4:
                    DataProduct.InsertMerchantProductFeesFraudXP(new Guid(UserSessions.CurrentMerchant.MerchantAppUID),
                                        product.FeeList.First(x => x.FeeId == 300).MerchantCost,
                                        product.FeeList.First(x => x.FeeId == 280).MerchantCost,
                                        product.FeeList.First(x => x.FeeId == 290).MerchantCost);
                    break;
            }
        }

        return true;
    }

    public override void FormCancel()
    {
        throw new NotImplementedException();
    }

    public override void ToggleButtons()
    {
        throw new NotImplementedException();
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Products;
        this.ErrorPanel.Visible = false;

        this.SetProductId();

        FeePanel.Visible = true;

        if (!Page.IsPostBack)
        {
            this.FormShow(UserSessions.CurrentMerchant.ID);
        }
    }

    protected void Submit_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            if (this.FormSave())
            {
                Response.Redirect("~/web/SecureProductForms/frmProductConfirmation.aspx");
            }
        }
    }

    #endregion

    #region Helper Methods

    private void SetProductId()
    {
        if (Request.QueryString["Id"] != null)
        {
            int.TryParse(Request.QueryString["Id"], out ProductId);
        }
    }

    public void DisplayError(string msg)
    {
        this.ErrorPanel.Visible = true;
        this.ErrorMessage.Text = msg;
    }

    private void GetSubscriptionList(bool forceRefresh = false)
    {
        if (forceRefresh || SubscriptionList == null)
        {
            SubscriptionList = PaymentXP.DataObjects.DataProduct.GetMerchantCurrentProductSubscriptionList(int.Parse(UserSessions.CurrentMerchant.ID));
        }
    }

    private string GetContractLink()
    {
        return String.Format("<a href='/web/SecureProductForms/frmContract.aspx?ID={0}'>Terms & Conditions</a>", ProductId);
    }

    #endregion
}