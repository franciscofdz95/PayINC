using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

public partial class frmPostBlindCredit : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Form.DefaultButton = btnSubmit.UniqueID;

        //((HyperLink)this.Master.FindControl("lnkBlindCredit")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.VT_PostBlindCredit);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        MasterPageTransactions m = (MasterPageTransactions)Master;
        //m.ReaderFlag = UserSessions.CurrentMerchant.VTCardSwiper;


        this.EditMode = true;

        if (!this.IsPostBack)
        {

            if (!UserSessions.CurrentMerchant.AllowBlindCredits)
                Response.Redirect("~/frmErrorNoAccess.aspx");

            //LookupHandler.LoadBlindCreditTransTypeIDs(lstTransTypeID);

            //if (Request["TransTypeID"] != null)
            //    ListHandler.ListFindItem(lstTransTypeID,Request["TransTypeID"]);

            if (Request["TransTypeID"] != null)
            {
                ListHandler.ListFindItem(pnlCC.lstTransactionType, Request["TransTypeID"]);
                pnlCC.ShowPaymentFields();
            }

            if (Request["TransID"] != null && Request["TransTypeID"] != null)
            {
                pnlCC.DisableCustomerLookup();

                this.EditMode = true;

                Hashtable prms = new Hashtable();

                if (Request["TransTypeID"].ToString() == "326") //Blind Credit
                {
                    CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                    CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                    if (trans != null)
                    {
                        this.CurrentObject = trans;
                        FormBinding.BindObjectToControls(trans, pnlCC);

                        TextBox acct = (TextBox)pnlCC.FindControl("CardNumber");
                        if (acct != null)
                            acct.Text = trans.CardNumberMask;

                        TextBox expdate = (TextBox)pnlCC.FindControl("CardExpDate");
                        if (expdate != null)
                            expdate.Text = trans.CardExpDateMMYY;

                        // check for updated cardnumber and updated exp date
                        if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                        {
                            CardAccountService cas = new CardAccountService(new CardAccountRepository());
                            CardAccount updatedAccount = cas.GetUpdateCardAccount(trans.CardNumber);

                            if (updatedAccount != null)
                            {
                                if (trans.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                    || trans.CardExpDateMMYY.Trim() != updatedAccount.UpdatedCardExp)
                                {                                    
                                    if (expdate != null)
                                        expdate.Text = updatedAccount.UpdatedCardExp;

                                    if (acct != null)
                                        acct.Text = updatedAccount.UpdatedCardNumberMask;
                                }
                            }
                        }


                        TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                        if (amount != null)
                            amount.Text = trans.Amount.ToString("#,##0.00");

                        HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                        if (hfCI != null)
                            hfCI.Value = trans.CustomerID;

                        HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                        if (hfCN != null)
                            hfCN.Value = trans.CompanyName;

                        if (!string.IsNullOrEmpty(trans.FreightAmount))
                        {
                            TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                            if (shippingamount != null)
                                shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                        }

                        if (!string.IsNullOrEmpty(trans.TaxAmount))
                        {
                            TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                            if (taxamount != null)
                                taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                        }
                    }
                }
                else
                {
                    AchTransactionFacade facade = new AchTransactionFacade();
                    AchTransaction trans2 = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                    if (trans2 != null)
                    {
                        this.CurrentObject = trans2;

                        FormBinding.BindObjectToControls(trans2, pnlCC);

                        TextBox acct = (TextBox)pnlCC.FindControl("AccountNumber");
                        acct.Text = trans2.MaskedAccountNumber;

                        TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                        amount.Text = trans2.Amount.ToString("#,##0.00");

                        HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                        hfCI.Value = trans2.CustomerID;

                        HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                        hfCN.Value = trans2.CompanyName;

                        if (!string.IsNullOrEmpty(trans2.FreightAmount))
                        {
                            TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                            shippingamount.Text = Convert.ToDecimal(trans2.FreightAmount).ToString("#,##0.00");
                        }

                        if (!string.IsNullOrEmpty(trans2.TaxAmount))
                        {
                            TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                            taxamount.Text = Convert.ToDecimal(trans2.TaxAmount).ToString("#,##0.00");
                        }
                    }

                }

            }

        }
        //this.lstTransTypeID_SelectedIndexChanged(this.lstTransTypeID, new EventArgs());


    }

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override void FormShow(string ID)
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        bool perform = false;

        if (Page.IsValid)
        {

            switch (this.pnlCC.lstTransactionType.SelectedItem.Value)
            {
                case "22":
                case "32":
                    perform = this.SaveACH();
                    break;
                case "326":
                    perform = this.SaveCC();
                    break;
            }

        }

        return perform;
    }

    private bool SaveACH()
    {
        try
        {
            AchTransaction trans = new AchTransaction();
            FormBinding.BindControlsToObject(trans, pnlDetails);

            trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
            trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

            string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

            // basically, we override the stored customer name, in favor of what's passed in.
            if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
            {
                trans.CustomerName = inputted_customer_name.Trim();
            }


            AchTransactionFacade facade = new AchTransactionFacade();


            trans.TransTypeID = (TransTypeID)Convert.ToInt32(this.pnlCC.lstTransactionType.SelectedItem.Value);
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;
            trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
            trans.OriginID = 16;
            trans.AccountName = trans.CustomerName;

            if (facade.AddTransaction(trans))
            {
                Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostBlindCredit.aspx";
                Response.Redirect("~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostBlindCredit.aspx&Type=ACH&TransID=" + trans.TransID.ToString());
            }
            else
                lblError.Text = trans.TransactionResponse.Message;

            return true;
        }
        catch (Exception exc)
        {
            lblError.Text = exc.Message;
            return false;
        }
    }

    private bool SaveCC()
    {
        CreditCardTransaction trans = new CreditCardTransaction();
        FormBinding.BindControlsToObject(trans, pnlCC);

        trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
        trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

        string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

        // basically, we override the stored customer name, in favor of what's passed in.
        if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
        {
            trans.CustomerName = inputted_customer_name.Trim();
        }

        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        //ListControl lstTransactionType = (ListControl)pnlTransaction.FindControl("lstTransactionType");

        TextBox txt = (TextBox)pnlCC.FindControl("CardExpDate");

        if (this.EditMode)
        {
            TextBox cn = (TextBox)pnlCC.FindControl("CardNumber");

            if (this.CurrentObject is CreditCardTransaction)
            {
                CreditCardTransaction orig = (CreditCardTransaction)this.CurrentObject;

                HiddenField customerid = (HiddenField)pnlCC.FindControl("hidCustomerID");

                //If customer ID is the same
                if (customerid.Value.Trim() == trans.CustomerID.Trim() && cn.Text.IndexOf("*") != -1)
                {
                    trans.CardNumber = orig.CardNumber;
                }
            }
        }

        if (!string.IsNullOrEmpty(trans.TaxAmount) && Convert.ToDecimal(trans.TaxAmount) != 0)
            trans.TaxIndicator = "1";
        else
        {
            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
            if (taxindicator.Checked)
                trans.TaxIndicator = "2";
            else
                trans.TaxIndicator = "0";
        }

        trans.CardExpDateMMYY = txt.Text;
        trans.TransTypeID = (TransTypeID)Convert.ToInt32(this.pnlCC.lstTransactionType.SelectedItem.Value);
        trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
        trans.MerchantID = UserSessions.CurrentMerchant.ID;
        trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
        trans.UserCreated = UserSessions.CurrentUser.UserName;
        trans.UserUpdated = UserSessions.CurrentUser.UserName;
        trans.SourceApp = "VT";

        string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
        trans.MerchantIP = clientIp;

        ResponseCC response = facade.AddTransaction(trans);

        if (response.TransactionID == "" || response.TransactionID == "0")
        {
            lblError.Text = "ERROR: " + response.ResponseMessage;
        }
        else
        {
            Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostBlindCredit.aspx";
            Response.Redirect("~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostBlindCredit.aspx&Type=CC&TransID=" + trans.TransID.ToString());
        }

        return true;
    }

    public override void FormNew()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    //protected void lstTransTypeID_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    if (lstTransTypeID.Items.Count == 0)
    //        return;

    //    switch (this.lstTransTypeID.SelectedItem.Value)
    //    { 
    //        case "22":
    //        case "32":
    //            MultiView1.SetActiveView(vwACH);
    //            break;
    //        case "326":
    //            MultiView1.SetActiveView(vwCC);
    //            break;
    //    }
    //}

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        this.FormSave();
    }
    protected string GetSubmitPostBack()
    {
        return Page.ClientScript.GetPostBackEventReference(btnSubmit, string.Empty);
    }

    //protected void Number_Init(object sender, EventArgs e)
    //{
    //    WebNumericEdit txt = (WebNumericEdit)sender;
    //    NumberFormatInfo numInfo = new NumberFormatInfo();
    //    numInfo.NumberGroupSeparator = "";
    //    txt.NumberFormat = numInfo;

    //}

    protected void btnReset_Click(object sender, EventArgs e)
    {
        TransTypeID eTTID = pnlCC.GetTransactionType();

        FormHandler.ClearAllControls(pnlDetails);

        pnlCC.SetTransactionType(eTTID);

        pnlCC.ResetFields();
    }

}
