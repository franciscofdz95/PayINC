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
using System.IO;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

//PAYPAL BREADCRUMB
//using com.paypal.sdk.profiles;
//using ASPDotNetSamples.AspNet;
//using com.paypal.sdk.util;
using pxp.FormPanels.FraudXP;

public partial class wucTransactionCCReadOnly : System.Web.UI.UserControl
{
    //public long CardTokenID1
    //{
    //    get { return Convert.ToInt64((UserSessions.CurrentMerchant != null) ? (Session[UserSessions.CurrentMerchant.ID + "_CardTokenID"] ?? 0) : 0); }
    //    set { Session[UserSessions.CurrentMerchant.ID + "_CardTokenID"] = value; }
    //}

    public int MerchantID
    {
        get { return (UserSessions.CurrentMerchant != null) ? Convert.ToInt32(UserSessions.CurrentMerchant.ID) : 0; }

    }

    private decimal total = 0.0M;

    override protected void OnInit(EventArgs e)
    {
        wucCardNumberBlockingAdd1.RefreshGridCommand += new wucCardNumberBlockingAdd.RefreshGridHandler(RefreshGrid);
        base.OnInit(e);
    }

    private void RefreshGrid()
    {
        dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    public delegate void ActionPerformed();

    public event ActionPerformed TransactionVoided;

    public event ActionPerformed TransactionReleased;

    public event ActionPerformed TransactionOverridden;

    private CreditCardTransaction _MyTrans = null;

    public string vsPayPalBillingID
    {
        get
        {
            if (ViewState["vsPayPalBillingID"] == null)
            {
                return null;
            }
            else
            {
                return (string)ViewState["vsPayPalBillingID"];
            }
        }

        set { ViewState["vsPayPalBillingID"] = value; }
    }

    public bool IsPayPalRebillEnabled
    {
        get
        {
            if (ViewState["IsPayPalRebillEnabled"] == null)
            {
                return false;
            }
            else
            {
                return (bool)ViewState["IsPayPalRebillEnabled"];
            }
        }

        set { ViewState["IsPayPalRebillEnabled"] = value; }
    }

    public bool IsPayPal
    {
        get
        {
            if (ViewState["IsPayPal"] == null)
            {
                return false;
            }
            else
            {
                return (bool)ViewState["IsPayPal"];
            }
        }

        set { ViewState["IsPayPal"] = value; }
    }

    public string MerchantOldZID
    {
        get
        {
            if (ViewState["MerchantOldZID"] == null)
            {
                return null;
            }
            else
            {
                return (string)ViewState["MerchantOldZID"];
            }
        }

        set { ViewState["MerchantOldZID"] = value; }
    }

    

    public void ToggleButtons(CreditCardTransaction trans)
    {
        if (EntryMode.Value.Trim().ToUpper() == "301")
            lblEntryMode.Text = "Swiped";
        else
            lblEntryMode.Text = "Keyed";

        bool perform = StatusName.Text.Trim().ToUpper() == "SUCCESS";
        //pnlReceipt.Visible = perform;

        if (!string.IsNullOrEmpty(TransID.Text))
        {
            WucEmail1.TransID = Convert.ToInt64(TransID.Text);
            WucEmail1.Amount = Convert.ToDecimal(Amount.Text.Replace("$", ""));
            WucEmail1.ReferenceNumber = ReferenceNumber.Text;

            if (TransTypeName.Text.ToUpper().Contains("PAYPAL"))
            {
                WucEmail1.CardType = "PayPal";
            }
            else
            {
                WucEmail1.CardType = "Credit Card";
            }

            WucEmail1.initialize();
        }

        if (perform == true && string.IsNullOrEmpty(CustomerID.Text))
        {
            // no customer id exists, so its a candidate to add to customer vault.
            lnkAddToCV.Visible = true;

            if (TransTypeName.Text.ToUpper().Contains("PAYPAL"))
            {
                // if its a paypal transaction, and no customerid is set, and requirments okay for rebill, then show.
                lnkAddToCV.Visible = this.IsPayPalRebillEnabled;
            }
        }
        else
        {
            lnkAddToCV.Visible = false;
        }


        lnkNew.Visible = true;
        lnkRecurring.Visible = true;
        lnkDisablePayPalBillingID.Visible = false;
        lnkOverride.Visible = false;

        //check is user has access to the page.
        bool isvalid = FormHandler.getPageAccess("~/frmPostSale.aspx");

        lnkNew.Visible = lnkChargeAgain.Visible = isvalid;
        lnkRecurring.Visible = FormHandler.getPageAccess("~/frmPostRecurring.aspx");

        switch (trans.TransTypeID)
        {
            case PaymentXP.BusinessObjects.TransTypeID.CCCharge: //"SALE":
            case PaymentXP.BusinessObjects.TransTypeID.CCAuthorize:// "AUTH":

                pnlButtons.Visible = true;
                lnkRecurring.Visible = perform;
                lnkChargeAgain.Visible = true;

                if (trans.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_SUCCESS)
                {
                    lnkVoid.Visible = true;
                    lnkNew.Visible = false;
                    lnkRelease.Visible = false;
                }
                else if (trans.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_REVIEW)
                {
                    lnkRelease.Visible = true;
                    lnkVoid.Visible = true;
                }

                if (UserSessions.CurrentMerchant.FraudXPOn)
                {
                    lnkWhiteList.Visible = true;
                    lnkBlackList.Visible = true;
                }

                break;

            case PaymentXP.BusinessObjects.TransTypeID.CCReturnBlind:// "BL CREDIT":

                pnlButtons.Visible = true;
                lnkRecurring.Visible = false; // on blind credit, we dont want them to setup recurring.

                break;

            case PaymentXP.BusinessObjects.TransTypeID.CCVoid:// "VOID":
            case PaymentXP.BusinessObjects.TransTypeID.CCReturn://  "CREDIT":
                // Fady Massoud  06/18/2020 
                // Credit Reversal
            case PaymentXP.BusinessObjects.TransTypeID.CCCreditReversal: // "CREDIT REVERSAL "
                pnlButtons.Visible = false;
                //pnlReceipt.Visible = true;

                break;

            case PaymentXP.BusinessObjects.TransTypeID.CCSettle:// "CAPTURE":
            case PaymentXP.BusinessObjects.TransTypeID.PayPalVoid:// "PAYPAL VOID":
            case PaymentXP.BusinessObjects.TransTypeID.PayPalCapture:// "PAYPAL CAPTURE":

                pnlButtons.Visible = false;
                //pnlReceipt.Visible = false;

                break;

            case PaymentXP.BusinessObjects.TransTypeID.PayPalSale:// "PAYPAL SALE":
            case PaymentXP.BusinessObjects.TransTypeID.PayPalAuth:// "PAYPAL AUTH":

                pnlButtons.Visible = true;
                lnkNew.Visible = false;
                lnkRecurring.Visible = false;

                if (isvalid)
                    lnkChargeAgain.Visible = this.IsPayPalRebillEnabled;

                lnkDisablePayPalBillingID.Visible = this.IsPayPalRebillEnabled;

                break;

            case PaymentXP.BusinessObjects.TransTypeID.PayPalCredit:// "PAYPAL REFUND":

                pnlButtons.Visible = true;
                lnkNew.Visible = false;
                lnkRecurring.Visible = false;
                lnkChargeAgain.Visible = false;
                lnkDisablePayPalBillingID.Visible = false;

                break;
         

        }

        //turn on dummy settle for test transactions
        lnkDummySettle.Visible = (perform && GatewayModeUID.Value.ToUpper() == "28956535-8AA8-41BC-A4C6-E5442FCAA63A") ? true : false;

        string actions = trans.Action;

        if (!string.IsNullOrEmpty(actions))
        {

            if (actions.ToUpper().Contains("V") && !actions.ToUpper().Contains("VOIDED")) // void
            {
                lnkVoid.Visible = FormHandler.getPageAccess("~/frmVoidTransaction.aspx"); //check if user has access to Void Transaction page.
            }
            else
            {
                lnkVoid.Visible = false;
            }

            if (actions.ToUpper().Contains("S")) // capture
            {
                lnkCapture.Visible = true;
            }

            if (actions.ToUpper().Contains("A") && actions.Length < 4) // auth
            {
                lnkAuthorize.Visible = true;
            }

            if (actions.ToUpper().Contains("C") && actions.Length < 4) // credit/refund
            {
                lnkCredit.Visible = FormHandler.getPageAccess("~/frmPostCredit.aspx"); //check if user has access to PostCredit page.
                lnkVoid.Visible = false;
            }

            //DateTime transDate = CommonUtility.Util.if_date(trans., DateTime.MinValue);
            //TimeSpan span = DateTime.Today - transDate;
            //int days = transDate != DateTime.MinValue ? span.Days : 0;
            lnkOverride.Visible = false;

            //when the transaction is declined and AChGurad product is enabled for the merchant, show the Override button.
            if (actions.ToUpper().Contains("O") && (trans.StatusID == 19 && (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.FraudXPOn))) // override
            {
                lnkOverride.Visible = FormHandler.getPageAccess("~/frmReview.aspx"); //check if user has access to Review Transactions page.
            }

        }


    }

    protected void WucEmail1_EmailSucceeded(object sender, EventArgs e)
    {
        lblStatus.Text = "Email sent successfully";

        if (((TextBox)WucEmail1.FindControl("txtEmailAddress")) != null)
            ((TextBox)WucEmail1.FindControl("txtEmailAddress")).Text = "";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.TransID.Text == null || this.TransID.Text == string.Empty)
            this.TransID.Text = Request[this.TransID.UniqueID];

        if (this.CustomerID.Text == null || this.CustomerID.Text == string.Empty)
            this.CustomerID.Text = Request[this.CustomerID.UniqueID];

        if (this.CustomerName.Text == null || this.CustomerName.Text == string.Empty)
            this.CustomerName.Text = Request[this.CustomerName.UniqueID];

        this.SetRequiredFields();

        lblStatus.Text = "";

        this.PreRender += new EventHandler(wucTransactionCCReadOnly_PreRender);

        if (UserSessions.CurrentMerchant == null || UserSessions.CurrentMerchant.L2L3Data == false)
            dvLevelData.Style.Add("display", "none");

        LookupHandler.LoadAvailableCountries(ShipToCountryCode, false);

        if (UserSessions.CurrentMerchant != null)
        {
            phCardHistory.Visible = UserSessions.CurrentMerchant.AccountUpdaterOn;
        }

        
    }

    public void SetRequiredFields()
    {
        if (UserSessions.CurrentMerchant == null)
            return;

        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {
            System.Reflection.PropertyInfo dsp = objType.GetProperty("DisplayMDF" + i.ToString());
            bool bdsp = Convert.ToBoolean(dsp.GetValue(app, null));
            HtmlTableRow pnl = (HtmlTableRow)pnlDetails.FindControl("pnlCustomInfo" + i.ToString());
            pnl.Visible = bdsp;

            System.Reflection.PropertyInfo prop = objType.GetProperty("NameMDF" + i.ToString());
            string str = (prop.GetValue(app, null) == null) ? string.Empty : prop.GetValue(app, null).ToString();

            if (!string.IsNullOrEmpty(str))
            {
                Label lbl = (Label)pnlDetails.FindControl("lblCustomInfo" + i.ToString());
                lbl.Text = str + ":";
            }
        }
    }

    protected void wucTransactionCCReadOnly_PreRender(object sender, EventArgs e)
    {
        int orig_trans_id = CommonUtility.Util.if_i(OriginalTransID.Text, 0);


        bool HasOrigTransID = (orig_trans_id == 0) ? false : true;

        lblOriginalTransID.Visible = HasOrigTransID;
        OriginalTransID.Visible = HasOrigTransID;
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
            url = Request.QueryString["PostBackURL"].ToString();

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }

    private string GetTransTypeID()
    {
        string transtype = string.Empty;

        switch (TransTypeName.Text.Trim().ToUpper())
        {
            case "SALE":
                transtype = "312";
                break;
            case "AUTH":
                transtype = "310";
                break;
            case "BL CREDIT":
                transtype = "326";
                break;
            case "CAPTURE":
                transtype = "311";
                break;
            case "VOID":
                transtype = "313";
                break;
            case "CAPTURE ONLY":
                transtype = "331";
                break;
            case "PAYPAL AUTH":
                transtype = "410";
                break;
            case "PAYPAL SALE":
                transtype = "412";
                break;
            case "PAYPAL ORDER":
                transtype = "450";
                break;
            default:
                transtype = "312";
                break;
        }

        return transtype;
    }

    protected void btnAddRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmCCRecurringPost.aspx?TransID=" + TransID.Text.ToString() + "&TransTypeID=" + this.GetTransTypeID());
    }

    protected void lnkNew_Click(object sender, EventArgs e)
    {
        string url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=" + this.GetTransTypeID();

        switch (this.GetTransTypeID())
        {
            case "326":
                if (UserSessions.CurrentMerchant.AllowBlindCredits)
                    url = "~/FormTransaction/frmPostBlindCredit.aspx?TransTypeID=" + this.GetTransTypeID();
                else
                    url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=27";
                break;
        }

        Response.Redirect(url);
    }

    protected void lnkChargeAgain_Click(object sender, EventArgs e)
    {
        string transtype = this.GetTransTypeID();

        if (transtype == "326")
        {
            Response.Redirect("~/FormTransaction/frmPostBlindCredit.aspx?TransTypeID=" + transtype + "&TransID=" + TransID.Text);//MerchantOldZID
        }
        else
        {
            Response.Redirect("~/FormTransaction/frmPostSale.aspx?TransTypeID=" + transtype + "&TransID=" + TransID.Text + "&MerchantOldZID=" + MerchantOldZID);
        }
    }

    protected void lnkDisablePayPalBillingID_Click(object sender, EventArgs e)
    {
        
    }

    protected void lnkRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmPostRecurring.aspx?TransTypeID=" + this.GetTransTypeID() + "&TransID=" + TransID.Text.ToString());
    }

    protected void lnkAddToCV_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormProfile/frmCustomers.aspx?x=0&CCACH=CC&TransID=" + TransID.Text.ToString());
    }

    protected void lnkDummySettle_Click(object sender, EventArgs e)
    {
        DoDummySettle(TransID.Text);
    }

    private void DoDummySettle(string transid)
    {
        try
        {
            DataAccess.DataCreditCardTransactionDao.UpdateDummySettle(UserSessions.CurrentMerchant.ID, Convert.ToInt64(transid));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    //START: PXP-8888 By Ali Khan
    private void NutraMerchantPanelVisible(CreditCardTransaction trans) 
    {
       pnlNutraMerchants.Visible = UserSessions.CurrentUser.IsInternal && trans.IsNutraMerchant && trans.IsDataAvailableFromGateway;
    }
    //END: PXP-8888 By Ali Khan

    public void FormShow(CreditCardTransaction trans)
    {
        lnkCredit.CommandArgument = trans.TransID.ToString();
        lnkCredit.CommandName = "Credit";

        lnkVoid.CommandArgument = trans.TransID.ToString();
        lnkVoid.CommandName = "Void";

        lnkCapture.CommandArgument = trans.TransID.ToString();
        lnkCapture.CommandName = "Capture";

        lnkAuthorize.CommandArgument = trans.TransID.ToString();
        lnkAuthorize.CommandName = "Authorize";

        //FormBinding.BindObjectToControls(trans, pnlDetails);

        lnkOverride.CommandArgument = trans.TransID.ToString();
        lnkOverride.CommandName = "Override";

        DataCreditCardTransaction.GetInstance().GetFraudXPDetails(trans);

        FormBinding.BindObjectToControls(trans, pnlDetails);
        //START: PXP-8888 By Ali Khan
        NutraMerchantPanelVisible(trans);
        //END: PXP-8888 By Ali Khan
        trDynamicDescriptor.Visible = !string.IsNullOrEmpty(trans.DynamicDescriptor);

        if ((trans.StatusID == 19 || trans.StatusID == 33) && UserSessions.CurrentMerchant.FraudXPOn)
        {
            string fxpResp = DataCreditCardTransaction.GetInstance().GetFraudXPTransResponse(trans.TransID);

            if (!string.IsNullOrEmpty(fxpResp.Trim()))
            {
                this.ResponseMsg.Text = fxpResp;
            }
        }

        if (trans.ReleaseDate == DateTime.MinValue)
            this.ReleaseDate.Text = "";

        //if (trans.GatewayModeUID.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.GATEWAY_MODE_TEST))
        //    divTestMode.Visible = true;

        dvLevelData.Attributes.Add("style", "display:none;");
        pnlreference.Attributes.Add("style", "display:inline;");
        lnkLevelData.Attributes.Add("style", "display:none;");
        ReferenceNumber1.Text = trans.ReferenceNumber;
        TaxAmount.Text = CommonUtility.Util.if_dec(trans.TaxAmount, 0.00M).ToString("0.00");

        MerchantOldZID = Convert.ToString(trans.MerchantID);

        if (trans.L2L3Qualified)
        {
            dvLevelData.Attributes.Add("style", "display:inline;");
            pnlreference.Attributes.Add("style", "display:none;");

            if (trans.StatusID == 0 && trans.ReleasedByUser == string.Empty && trans.VoidedByUser == string.Empty && (trans.SettleDate == string.Empty || trans.SettleDate == DateTime.MinValue.ToString()))
                lnkLevelData.Attributes.Add("style", "display:inline;");
        }

        if (UserSessions.CurrentUser.IsInternal)
        {
            trHostMsg.Visible = true;
        }

        switch (trans.TransTypeID)
        {
            case PaymentXP.BusinessObjects.TransTypeID.PayPalAuth:
            case PaymentXP.BusinessObjects.TransTypeID.PayPalOrder:
            case PaymentXP.BusinessObjects.TransTypeID.PayPalSale:
            case PaymentXP.BusinessObjects.TransTypeID.PayPalVoid:
            case PaymentXP.BusinessObjects.TransTypeID.PayPalCredit:
            case PaymentXP.BusinessObjects.TransTypeID.PayPalRebill:
            case PaymentXP.BusinessObjects.TransTypeID.PayPalCapture:

                trCCResponse.Visible = false;
                trCCInfo.Visible = false;
                trEntryMode.Visible = false;
                lblPaymentType.Text = "PayPal";
                trPayPalInfo.Visible = true;

                lnkCapture.CommandArgument = trans.TransID.ToString();
                lnkCapture.CommandName = "CapturePayPalOrder";  // override it to denote this is specifically a paypal capture

                if (!string.IsNullOrEmpty(trans.ResponseTransID))
                {
                    hypPPDeepLink.Visible = true;
                    if (ConfigurationManager.AppSettings["PayPal_Environment"].ToLower() == "sandbox")
                    {
                        hypPPDeepLink.NavigateUrl = "https://www.sandbox.paypal.com/cgi-bin/webscr?cmd=_view-a-trans&id=" + trans.ResponseTransID;
                    }
                    else
                    {
                        hypPPDeepLink.NavigateUrl = "https://www.paypal.com/cgi-bin/webscr?cmd=_view-a-trans&id=" + trans.ResponseTransID;
                    }
                }

                break;

            default:

                trCCResponse.Visible = true;
                trCCInfo.Visible = true;
                trEntryMode.Visible = true;
                lblPaymentType.Text = "Credit Card";
                trPayPalInfo.Visible = false;
                hypPPDeepLink.Visible = false;

                // todo: make sure this only runs once
                if (UserSessions.CurrentMerchant.FraudXPOn)
                {
                    //pnlFraudXP.Visible = true;

                    lnkRelease.CommandArgument = trans.TransID.ToString();

                    Hashtable prmsFXP = new Hashtable();
                    prmsFXP.Add("@TransID", trans.TransID);
                    DataSet ds = DataRisk.GetInstance().GetTransIDDetails(prmsFXP);

                    if (ds != null
                            && ds.Tables != null
                            && ds.Tables.Count == 1
                            && ds.Tables[0].Rows.Count > 0
                            )
                    {
                        EndUserIP.Text = CommonUtility.Util.if_s(ds.Tables[0].Rows[0]["EndUserIP"]);
                        //mm_explanation.Text = CommonUtility.Util.if_s(ds.Tables[0].Rows[0]["mm_explanation"]);
                    }

                }

                break;

        }

        if (!string.IsNullOrEmpty(AuthCode.Text) && AuthCode.Text.Trim() != "0")
        {
            lblAuthCode.Visible = true;
            AuthCode.Visible = true;
        }
        else
        {
            lblAuthCode.Visible = false;
            AuthCode.Visible = false;
        }

        Amount.Text = Math.Round(trans.Amount, 2).ToString();

        StatusName.Text = trans.StatusName;

        if (trans.StatusID == 0)
            StatusName.ForeColor = System.Drawing.Color.Green;
        else
            StatusName.ForeColor = System.Drawing.Color.Red;

        //lnkReceipt.NavigateUrl = "~/FormTransaction/frmCCReceipt.aspx?TransID=" + trans.TransID.ToString();

        btnReceipt.OnClientClick = string.Format("window.open('../FormTransaction/frmCCReceiptV2.aspx?TransID={0}')", trans.TransID);
        btnReceiptThermal.OnClientClick = string.Format("window.open('../FormTransaction/frmCCReceiptV2.aspx?Thermal=1&TransID={0}')", trans.TransID);

        if (UserSessions.CurrentMerchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Borgun)
        {
            pnlCurrency.Visible = true;
        }

        Customer c = null;
        if (!string.IsNullOrEmpty(CustomerID.Text))
        {
            c = DataMerchantApp.GetInstance().GetCustomer(UserSessions.CurrentMerchant.ID, CustomerID.Text);
            //this.vsPayPalBillingID = c.PayPalBillingID;
        }


        if (CreditCardTransactionFacade.IsPayPalRebillEnabled(trans))
        {
            this.IsPayPalRebillEnabled = true;
            this.vsPayPalBillingID = trans.PayPalBillingID;
        }
        else if (CreditCardTransactionFacade.IsPayPalRebillEnabled(c))
        {
            this.IsPayPalRebillEnabled = true;
            this.vsPayPalBillingID = c.PayPalBillingID;
        }
        else
        {
            this.IsPayPalRebillEnabled = false;
            this.vsPayPalBillingID = "";
        }

        FreightAmount.Text = CommonUtility.Util.if_dec(trans.FreightAmount, 0.00M).ToString("N2");
        DutyAmount.Text = CommonUtility.Util.if_dec(trans.DutyAmount, 0.00M).ToString("N2");
        //DiscountAmount.Text = CommonUtility.Util.if_dec(trans.DiscountAmount, 0.00M).ToString("N2");

        ToggleButtons(trans);
        FormShow(trans.TransID);

        //this.CardTokenID1 = trans.CardTokenID;
        PaymentTokenID.Value = trans.PaymentTokenID.ToString();

        if (((TextBox)WucEmail1.FindControl("txtEmailAddress")) != null)
            ((TextBox)WucEmail1.FindControl("txtEmailAddress")).Text = "";

        // enable thermal print button
        btnReceiptThermal.Visible = (UserSessions.CurrentReceiptConfiguration != null && UserSessions.CurrentReceiptConfiguration.EnableThermalPrinting);
    }

    protected void lnkLevelData_Click(object sender, EventArgs e)
    {
        Session["frmAddLevelData_PostBackURL"] = "~/FormReports/frmTransactionDetail.aspx";
        Response.Redirect("~/FormTransaction/frmAddLevelData.aspx?TransID=" + TransID.Text.ToString() + "&EditMode=false&TransTypeID=" + GetTransTypeID() + "&PostbackUrl=~/FormReports/frmTransactionDetail.aspx");
    }

    protected void lnkCredit_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        long TransID = Convert.ToInt64(b.CommandArgument);

        Session["frmRefund_PostBackURL"] = WebUtil.GetMyUrl();
        string redir = string.Format("{0}FormReports/frmRefund.aspx?TransID={1}&PostBackURL={2}",
                WebUtil.GetBaseUrl(),
                TransID,
                Server.UrlEncode(WebUtil.GetMyUrl()));

        Response.Redirect(redir);
    }
    // Fady Massoud  03/23/2020       
    // PXP-13440
    // Implement Credit Reversal feature in PXP
    protected void lnkCreditReversal_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        long TransID = Convert.ToInt64(b.CommandArgument);

        Session["frmCreditReverse_PostBackURL"] = WebUtil.GetMyUrl();
        //Need to change the refund page to credit reversal page
        string redir = string.Format("{0}FormReports/frmRefundReversal.aspx?TransID={1}&PostBackURL={2}",
              WebUtil.GetBaseUrl(),
              TransID,
              Server.UrlEncode(WebUtil.GetMyUrl()));

        Response.Redirect(redir);
    }

    protected void lnkVoid_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        if (!string.IsNullOrEmpty(b.CommandArgument) && CommonUtility.Util.IsValidLong(b.CommandArgument))
        {
            long TransID = Convert.ToInt64(b.CommandArgument);

            CreditCardTransaction trans = DataCreditCardTransaction.GetInstance().GetCCTransaction(UserSessions.CurrentMerchant.ID, TransID);
            if (trans != null)
            {
                if (this.DoVoid(trans))
                {
                    //since the void was successful, we need to hide the void button
                    this.lnkVoid.Visible = false;

                    //generate event
                    if (this.TransactionVoided != null)
                        TransactionVoided();
                }

                // no matter what, success or fail, we always redirect back to current page.
                //Response.Redirect(WebUtil.GetMyUrl());
            }
        }

    }

    protected void lnkCapture_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        if (!string.IsNullOrEmpty(b.CommandArgument)
                && CommonUtility.Util.IsValidLong(b.CommandArgument)
                && b.CommandName == "CapturePayPalOrder")
        {

            long TransID = Convert.ToInt64(b.CommandArgument);

            Session["frmCapture_PostBackURL"] = WebUtil.GetMyUrl();
            Response.Redirect(string.Format("~/FormReports/frmCapture.aspx?TransID={0}&PostBackURL={1}&PPAction={2}"
                , TransID
                , Server.UrlEncode(WebUtil.GetMyUrl())
                , "capture"
                ));
        }
        else
        {
            Session["frmCapture_PostBackURL"] = WebUtil.GetMyUrl();
            Response.Redirect("~/FormReports/frmCapture.aspx?TransID=" + b.CommandArgument + "&PostBackURL=" + Server.UrlEncode(WebUtil.GetMyUrl()));
        }


    }

    protected void lnkAuthorize_Click(object sender, EventArgs e)
    {
        // this is only a paypal button. used to authorize and order.
        Button b = (Button)sender;

        long TransID = Convert.ToInt64(b.CommandArgument);

        Session["frmCapture_PostBackURL"] = WebUtil.GetMyUrl();
        Response.Redirect(string.Format("~/FormReports/frmCapture.aspx?TransID={0}&PostBackURL={1}&PPAction={2}"
                       , TransID
                       , Server.UrlEncode(WebUtil.GetMyUrl())
                       , "auth"
                       ));

    }

    private bool DoVoid(CreditCardTransaction trans)
    {
        try
        {

            switch (trans.TransTypeID)
            {
                case PaymentXP.BusinessObjects.TransTypeID.PayPalAuth:
                case PaymentXP.BusinessObjects.TransTypeID.PayPalSale:
                case PaymentXP.BusinessObjects.TransTypeID.PayPalCredit:
                case PaymentXP.BusinessObjects.TransTypeID.PayPalOrder:
                    trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.PayPalVoid;
                    break;
                default:
                    trans.TransTypeID = PaymentXP.BusinessObjects.TransTypeID.CCVoid;
                    break;

            }

            long originalTransId = trans.TransID;

            trans.EntryMode = Constant.ENTRYMODE_MANUAL;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.ClerkID = string.Empty;
            trans.ReferenceNumber = string.Empty;
            trans.SourceApp = "VT";
            //trans.VoidedByUser = UserSessions.CurrentUser.UserName;
            //trans.VoidDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            ResponseCC response = facade.VoidCaptureTransaction(trans);

            if (response != null && response.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_SUCCESS)
            {
                if (facade.UpdateVoidTransaction(trans, originalTransId, UserSessions.CurrentUser.UserName))
                {
                    wucMessage1.AddMessageStatus("Transaction Successfully Voided");
                    return true;
                }
            }
            else
            {
                wucMessage1.AddMessageError("ERROR: Could not void transaction.");
            }

            return false;
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    protected void lnkRelease_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        if (!string.IsNullOrEmpty(b.CommandArgument)
               && CommonUtility.Util.IsValidLong(b.CommandArgument)
               && b.CommandName == "Release")
        {

            long TransID = Convert.ToInt64(b.CommandArgument);

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, TransID);

            trans.ReleasedBy = CommonUtility.Util.if_i(UserSessions.CurrentUser.UserID, 0);

            if (facade.ReleaseTransaction(trans))
            {
                //since the release was successful, we need to hide the release button
                this.lnkRelease.Visible = false;

                //generat event
                wucMessage1.AddMessageStatus("Transaction Released");

                if (this.TransactionReleased != null)
                    TransactionReleased();
            }
            else
            {
                wucMessage1.AddMessageError("Error, Transaction was not released!");
            }

            //Response.Redirect(WebUtil.GetMyUrl());
        }

    }

    protected void lnkBlackList_Click(object sender, EventArgs e)
    {
        wucCardNumberBlockingAdd1.FormClear();
        wucCardNumberBlockingAdd1.IsWhiteList = false;
        wucCardNumberBlockingAdd1.SetFraudReason(false);
        wucCardNumberBlockingAdd1.FormShow(TransID.Text, CardNumberMask.Text);
        dlgTransaction.Header.CaptionText = "Add Credit Card to Blacklist";
        dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }

    protected void lnkWhiteList_Click(object sender, EventArgs e)
    {
        wucCardNumberBlockingAdd1.FormClear();
        wucCardNumberBlockingAdd1.IsWhiteList = true;
        wucCardNumberBlockingAdd1.SetFraudReason(true);
        wucCardNumberBlockingAdd1.FormShow(TransID.Text, CardNumberMask.Text);
        dlgTransaction.Header.CaptionText = "Add Credit Card to Whitelist";
        dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                total = 0.0M;

                break;

            case DataControlRowType.DataRow:


                decimal itemTotal = (DataLayer.Field2IntSafe(DataBinder.Eval(e.Row.DataItem, "Quantity")) *
                    DataLayer.Field2DecSafe(DataBinder.Eval(e.Row.DataItem, "UnitCost"))) +
                    DataLayer.Field2DecSafe(DataBinder.Eval(e.Row.DataItem, "TaxAmount"));

                e.Row.Cells[grd.Columns.Count - 1].Text = itemTotal.ToString("N2");
                total += itemTotal;

                break;

            case DataControlRowType.Footer:
                InvoiceAmount.Text = total.ToString("N2");
                break;

        }
    }

    public void FormShow(long transID)
    {

        if (transID > 0)
        {
            DataCreditCardTransaction data = new DataCreditCardTransaction();
            DataTable dt = data.GetTransactionItems(transID);
            grd.DataSource = dt;
        }
        else
        {
            grd.DataSource = null;
        }

        grd.DataBind();

        if (grd.Rows.Count == 0)
        {
            InvoiceAmount.Text = "0.00";
        }

        //calculating the InvoiceTotal ,which is total of the shipping, invoiceamount,duty amount and subtract the discount.
        decimal total = (CommonUtility.Util.if_dec(DutyAmount.Text, 0.00M) + CommonUtility.Util.if_dec(FreightAmount.Text, 0.00M)) + CommonUtility.Util.if_dec(InvoiceAmount.Text, 0.00M);

        InvoiceTotal.Text = total.ToString("N2");

    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd.PageIndex = e.NewPageIndex + 1;
        long transId = 0;
        long.TryParse(TransID.Text, out transId);
        FormShow(transId);
    }

    protected void lnkOverride_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        if (!string.IsNullOrEmpty(b.CommandArgument) && CommonUtility.Util.IsValidLong(b.CommandArgument))
        {

            long TransID = Convert.ToInt64(b.CommandArgument);

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, TransID);

            int userID = CommonUtility.Util.if_i(UserSessions.CurrentUser.UserID, 0);

            if (facade.OverrideTransaction(trans, userID))
            {
                //since the release was successful, we need to hide the release button
                this.lnkOverride.Visible = false;

                //generat event
                wucMessage1.AddMessageStatus("Transaction Overridden");

                if (this.TransactionOverridden != null)
                    TransactionOverridden();
            }
            else
            {
                wucMessage1.AddMessageError("Error, Failed to override transaction");
            }

            //Response.Redirect(WebUtil.GetMyUrl());
        }
    }


}
