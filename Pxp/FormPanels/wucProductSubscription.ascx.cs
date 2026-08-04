using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;
using PaymentXP.Facade;

/// <summary>
/// Given Merchant and Portal, this control pulls its own Merchant to set important identifiers (MerchantAppUID, AgentUID, etc)
/// </summary>
public partial class wucProductSubscription : System.Web.UI.UserControl
{
    #region Properties

    public int MerchantID { get; set; }
    public int PortalID { get; set; }
    public string PrivateLabelUID { get; set; }
    public Guid UserUID { get; set; }

    private bool isCompassMerchant { get; set; }
    private MerchantApp Merchant = null;

    private List<PaymentXP.BusinessObjects.Subscription> SubscriptionList = null;

    #endregion

    #region Constants

    const string VS_KEY_CONTROL_STATE = "ControlState";
    const string VS_KEY_PRODUCT_ID = "ProductID";

    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        this.NoData.Visible = false;

        this.ClearErrorPanel();

        if (MerchantID < 1)
        {
            throw new ArgumentNullException("MerchantID is Null");
        }

        this.Merchant = DataMerchantApp.GetInstance().GetMerchantApp(this.MerchantID);


        if (this.Merchant != null)
        {
            isCompassMerchant = (this.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass
          && this.Merchant.SettlePlatformUID.ToUpper() == SettlementPlatforms.North);
        }


        if (!Page.IsPostBack)
        {
            this.InitializeControl();

            this.DisplayPanel(ProductListPanel);
            this.ProductList_Load();
        }
        else
        {
            if (Request["__EVENTARGUMENT"] != null &&
                Request["__EVENTARGUMENT"] != string.Empty)
            {
                ViewState[VS_KEY_PRODUCT_ID] = int.Parse(Request["__EVENTARGUMENT"].ToString());
                this.DisplayPanel(ProductDetailPanel);
                this.DisplayProductDetails("");
            }
        }
    }

    private void ClearErrorPanel()
    {
        this.ErrorPanel.Visible = false;
        this.ErrorMessage.Text = "";
    }

    #endregion

    #region Helper Functions
    //***************************************************
    private void ProductList_Load()
    {
        this.GetSubscriptionList();

        if (!Page.IsPostBack)
        {
            this.PopulateGrid();
        }
    }

    public void DisplayPanel(Panel ctrl)
    {
        ProductListPanel.Visible = false;
        ProductDetailPanel.Visible = false;
        ConfirmationPanel.Visible = false;
        ctrl.Visible = true;
    }

    private string GetContractLink(List<Product> productList)
    {
        Product product = productList.FirstOrDefault(x => x.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));
        if (product != null)
        {
            if (product.Contract != null)
            {
                return String.Format("<a href='{0}'>Terms & Conditions</a>", product.Contract.Url);
            }
        }

        return "<a href='#'>Terms & Conditions</a>";
    }
    //***************************************************
    #endregion

    #region ProductList

    /// <summary>
    /// the subscription table is like a log. so if you've never subscribed to a product before, then it will not show up.
    /// however, if you have in the past, but you've unsubscirbed, it will still show, but will be IsActive=False. so to check if 
    /// a merchant is not subscribed to a product, check to see that the entry is NULL, or NOTNULL and IsActive=False.
    /// </summary>
    /// <param name="forceRefresh"></param>
    private void GetSubscriptionList(bool forceRefresh = false)
    {
        if (forceRefresh || SubscriptionList == null)
        {
            SubscriptionList = PaymentXP.DataObjects.DataProduct.GetMerchantCurrentProductSubscriptionList(int.Parse(this.Merchant.ID));
        }
    }

    private void PopulateGrid()
    {
        List<Product> productList = DataProduct.GetProductList(true);

        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("ProductID", typeof(System.Int32)));
        dt.Columns.Add(new DataColumn("Name", typeof(System.String)));
        dt.Columns.Add(new DataColumn("Description", typeof(System.String)));

        DataRow row = null;
        foreach (var x in productList)
        {
            if (!x.IsActive) { continue; }

            //ALWAYS SHOW ACCOUNT UPDATER FOR 10979 IN PRODUCTS PAGE FOR DEMO PURPOSES
            if (!x.IsVisibleOnPortal(this.PortalID) && !(this.Merchant.ID.Equals("10979") && x.ProductId == 16)) { continue; }

            //hide products that we don't show on private labeled merchants
            if (PrivateLabelUID != string.Empty)
            {
                if (!x.IsVisibleOnPrivateLabel)
                {
                    continue;
                }
            }

            row = dt.NewRow();
            row["ProductID"] = x.ProductId;
            row["Name"] = x.Name;
            row["Description"] = x.Description;
            dt.Rows.Add(row);
        }

        ProductGrid.DataSource = dt;
        ProductGrid.DataBind();

        if (dt.Rows.Count == 0)
        {
            NoData.Visible = true;
        }
    }

    protected void ProductGrid_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Button subscribeButton = (Button)e.Item.FindControl("SubscriptionLink");
            HiddenField ProductIDControl = (HiddenField)e.Item.FindControl("ProductIDControl");

            subscribeButton.Text = "Subscribe";
            subscribeButton.OnClientClick = String.Format("__doPostBack('', {0});", ProductIDControl.Value);

            if (ProductIDControl.Value == string.Empty) { return; }

            if (SubscriptionList != null)
            {
                Subscription subscription = SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == int.Parse(ProductIDControl.Value.ToString()));
                if (subscription != null)
                {
                    if (subscription.IsActive)
                    {
                        subscribeButton.Text = "Active";
                    }
                }
            }

            if (CommonUtility.Util.if_i(ProductIDControl.Value, 0) == (int)ProductTypes.UPDATE_XP && !(this.Merchant.ID.Equals("10979")))
            {
                e.Item.Visible = (this.Merchant.Office == CommonUtility.Util.Offices.Irvine);
            }
        }
    }

    #endregion

    #region ProductDetails

    public void DisplayProductDetails(string ID)
    {
        List<Product> productList = DataProduct.GetAgentProductList(new Guid(this.Merchant.AgentUID), int.Parse(this.Merchant.ID));

        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));

        this.GetSubscriptionList();

        if (product == null) { return; }

        this.ProductName.Text = product.Name;
        this.MarketingContent.Text = product.MarketingContent;

        if (SubscriptionList != null)
        {
            Subscription subscription = SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));
            if (subscription != null)
            {
                if (subscription.IsActive)
                {
                    this.AgreementPanel.Visible = false;
                }
            }
        }

        AgreementBox.Text = String.Format("I agree to the following {0}", GetContractLink(productList));

        Submit.Attributes.Add("onclick", "return clickSubmit()");

        decimal updatexpPerMatch = 9.99M;
        decimal updatexpSetupFee = 4.00M;
        decimal updatexpMonthlyFee = 3.00M;

        pnlUpdateXP.Visible = false;

        if (product.FeeList != null)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("FeeName", typeof(System.String)));
            dt.Columns.Add(new DataColumn("MerchantCost", typeof(System.String)));

            DataRow row = null;
            foreach (var x in product.FeeList)
            {
                row = dt.NewRow();
                row["FeeName"] = x.Name;
                row["MerchantCost"] = CommonUtility.Util.if_dec(x.MerchantCost,0M).ToString("C");

                if (x.FeeId == 340) //updatexp Service Fee
                    updatexpMonthlyFee = x.MerchantCost;
                else if (x.FeeId == 341) //updatexpSetup Fee
                    updatexpSetupFee = x.MerchantCost;
                else if (x.FeeId == 344)// Update Xp Per Match Fee
                    updatexpPerMatch = x.MerchantCost;

                dt.Rows.Add(row);
            }

            if (product.ProductId == 16)
            {
                pnlUpdateXP.Visible = true;

                dt.Rows.Clear();

                dt.Rows.Add(new Object[] { "Monthly Fee", updatexpMonthlyFee.ToString("c") });
                dt.Rows.Add(new Object[] { "Setup Fee", updatexpSetupFee.ToString("c") });
                dt.Rows.Add(new Object[] { "Per Match Fee", updatexpPerMatch.ToString("c") });
            }

            FeeGrid.DataSource = dt;
            FeeGrid.DataBind();           

        }
        else
        {
            FeePanel.Visible = false;
            return;
        }
    }

    protected void Submit_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            if (this.FormSave())
            {
                this.DisplayPanel(ConfirmationPanel);
                this.DisplayConfirmation();
            }
        }
    }

    private void DisplayConfirmation()
    {
        PrivateLabel pl = DataMerchantApp.GetInstance().GetPrivateLabel(this.Merchant.PrivateLabelUID);

        int ProductID = int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString());

        if (!string.IsNullOrWhiteSpace(this.Merchant.BusinessEmailAddress))
        {
            if(ProductID == (int)ProductTypes.UPDATE_XP)
                WelcomePacketInfo.Text = String.Format("A confirmation email will be sent to {0} containing important information regarding your Update XP subscription. Should you have any questions or concerns please contact us at {1}.", this.Merchant.BusinessEmailAddress,pl.PLEmail);
            else
                WelcomePacketInfo.Text = String.Format("A confirmation email will be sent to {0} and contain support documentation that will help you get started now. Our services team will also contact you within the next business day to schedule your welcome call and training, if necessary.", this.Merchant.BusinessEmailAddress);
        }
        else
        {
            WelcomePacketInfo.Text = String.Format("Unfortunately we do not have your email address on file. If you would like to receive a Welcome Packet, please contact our Client Services department at {0}. Our services team will also contact you within the next business day to schedule your welcome call and training, if necessary.", pl.PLEmail);
        }

        PrivateLabelDBAName.Text = pl.PLCompanyName;
        PrivateLabelPhoneNumber.Text = pl.PLPhone;
    }

    public const string CBMS_PRODUCT_ID = "3";
    public const string CBMSPLUS_PRODUCT_ID = "12";

    public bool FormSave()
    {
        List<Product> productList = DataProduct.GetAgentProductList(new Guid(this.Merchant.AgentUID), int.Parse(this.Merchant.ID));

        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));

        User user = DataUser.GetInstance().GetUser(this.UserUID.ToString());

        PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.PAYMENTXP, product);

        // if we're adding cbmsplus, then also add in CBMS if its not already subscribed.
        if (product.ProductId.ToString() == CBMSPLUS_PRODUCT_ID)
        {
            Product productcbms = productList.FirstOrDefault<Product>(x => x.ProductId == int.Parse(CBMS_PRODUCT_ID));

            this.GetSubscriptionList();

            Subscription objCBMSSubcr = this.SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == int.Parse(CBMS_PRODUCT_ID));

            if (objCBMSSubcr == null)
            {
                PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.PAYMENTXP, productcbms);
            }
            else if (objCBMSSubcr != null && !objCBMSSubcr.IsActive)
            {
                PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.PAYMENTXP, productcbms);
            }
        }

        return true;
    }

    public bool FormDataCheck()
    {
        if (!AgreementBox.Checked)
        {
            DisplayError("You cannot subscribe without confirming that you agree to the Terms & Conditions. 'I Agree' is unchecked.");
            return false;
        }

        return true;
    }

    private void DisplayError(string p)
    {
        ErrorPanel.Visible = true;
        ErrorMessage.Text = p;
    }

    #endregion

    #region General Control Management
    private void InitializeControl()
    {
        if (ViewState[VS_KEY_CONTROL_STATE] == null)
            ViewState.Add(VS_KEY_CONTROL_STATE, GetActivePanel());

        if (ViewState[VS_KEY_PRODUCT_ID] == null)
            ViewState.Add(VS_KEY_PRODUCT_ID, int.MinValue);
    }

    private string GetActivePanel()
    {
        if (ProductListPanel.Visible) { return ProductListPanel.ID; }
        if (ProductDetailPanel.Visible) { return ProductDetailPanel.ID; }
        if (ConfirmationPanel.Visible) { return ConfirmationPanel.ID; }

        return string.Empty;
    }
    #endregion




}