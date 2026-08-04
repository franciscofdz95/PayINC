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

using pxp.FormPanels.FraudXP;
using System.Collections.Generic;

public partial class wucTransactionRecurringCCReadOnly : System.Web.UI.UserControl
{

    private const string CSS_SLIDER_ON = "fxpslideron";
    private const string CSS_SLIDER_OFF = "fxpslideroff";

    public long CardTokenID1
    {
        get { return Convert.ToInt64(Session[UserSessions.CurrentMerchant.ID + "_CardTokenID"] ?? 0); }
        set { Session[UserSessions.CurrentMerchant.ID + "_CardTokenID"] = value; }
    }

    public int MerchantID
    {
        get { if (UserSessions.CurrentMerchant != null) return Convert.ToInt32(UserSessions.CurrentMerchant.ID); else return 0; }

    }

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

    public void ToggleButtons(CreditCardTransaction trans)
    {

    }

    protected void WucEmail1_EmailSucceeded(object sender, EventArgs e)
    {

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

        this.PreRender += new EventHandler(wucTransactionCCReadOnly_PreRender);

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
            HtmlGenericControl pnl = (HtmlGenericControl)pnlDetails.FindControl("pnlCustomInfo" + i.ToString());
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
        string url = string.Empty;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
        {
            if (Session["frmResponse_PostbackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmResponse_PostbackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();
            }
        }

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
            case "VOID CREDIT":  // Fady Massoud 06/18/2020  Credit Reversal
                transtype = "343";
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

        //switch (this.GetTransTypeID())
        //{
        //    case "326":
        //        if (UserSessions.CurrentMerchant.AllowBlindCredits)
        //            url = "~/FormTransaction/frmPostBlindCredit.aspx?TransTypeID=" + this.GetTransTypeID();
        //        else
        //            url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=27";
        //        break;
        //}

        Response.Redirect(url);
    }

    protected void lnkChargeAgain_Click(object sender, EventArgs e)
    {
        string transtype = this.GetTransTypeID();

        //if (transtype == "326")
        //{
        //    Response.Redirect("~/FormTransaction/frmPostBlindCredit.aspx?TransTypeID=" + transtype + "&RecurID=" + TransID.Text);
        //}
        //else
        //{
        Response.Redirect("~/FormTransaction/frmPostSale.aspx?TransTypeID=" + transtype + "&RecurID=" + TransID.Text);
        // }
    }

    protected void lnkRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmPostRecurring.aspx?EditMode=True&TransTypeID=" + this.GetTransTypeID() + "&TransID=" + TransID.Text.ToString());
    }

    protected void lnkAddToCV_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormProfile/frmCustomers.aspx?x=0&CCACH=CC&RecurID=" + TransID.Text.ToString());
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

    public void FormShow(CreditCardTransaction trans)
    {

        DataCreditCardTransaction.GetInstance().GetFraudXPDetails(trans);

        FormBinding.BindObjectToControls(trans, pnlDetails);

        if ((trans.StatusID == 19 || trans.StatusID == 33) && UserSessions.CurrentMerchant.FraudXPOn)
        {
            string fxpResp = DataCreditCardTransaction.GetInstance().GetFraudXPTransResponse(trans.TransID);

            if (!string.IsNullOrEmpty(fxpResp.Trim()))
            {
                this.ResponseMsg.Text = fxpResp;
            }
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
                lblPaymentType.Text = "PayPal";
                trPayPalInfo.Visible = true;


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
                lblPaymentType.Text = "Credit Card";
                trPayPalInfo.Visible = false;
                hypPPDeepLink.Visible = false;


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

        if (UserSessions.CurrentMerchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Borgun)
        {
            pnlCurrency.Visible = true;
        }

        Customer c = null;
        if (!string.IsNullOrEmpty(CustomerID.Text))
        {
            c = DataMerchantApp.GetInstance().GetCustomer(UserSessions.CurrentMerchant.ID, CustomerID.Text);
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

        this.CardTokenID1 = trans.PaymentTokenID;
        CardTokenID.Value = trans.PaymentTokenID.ToString();

        ToggleButtons(trans);
        FormShow(trans.TransID);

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
                    //this.lnkVoid.Visible = false;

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
                //this.lnkRelease.Visible = false;

                //generat event
                wucMessage1.AddMessageStatus("Transaction Released");

                if (this.TransactionReleased != null)
                    TransactionReleased();
            }
            else
            {
                wucMessage1.AddMessageError("Error, Transaction was not released!");
            }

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

    public void FormShow(long transID)
    {


    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        long transId = 0;
        long.TryParse(TransID.Text, out transId);
        FormShow(transId);
    }


    public void SetScheduleObj(Schedule sch)
    {

        if (sch != null)
        {
            // used when we want to populate the web controls with values from our schedule object.

            if (sch.OccurenceOption == OccurenceOptions.Daily)
            {
                rblOccuranceOption.SelectedValue = "Daily";
                this.HandlePanelOccurance(OccurenceOptions.Daily);
                ddlDaily_DaysBetween.SelectedValue = Convert.ToString((int)sch.DayOfMonthOption);
            }
            else
            {
                rblOccuranceOption.SelectedValue = "Monthly";
                this.HandlePanelOccurance(OccurenceOptions.Monthly);

                if (sch.MontlyOption == MontlyOptions.Day)
                {

                    if (sch.MonthOfYearOption == MonthOfYearOptions.One || sch.MonthOfYearOption == MonthOfYearOptions.None)
                    {
                        MonthlyDisplaySimple.Visible = true;
                        MonthlyDisplayAdvanced.Visible = false;

                    }
                    else
                    {
                        MonthlyDisplaySimple.Visible = false;
                        MonthlyDisplayAdvanced.Visible = true;

                        cboMontylyDay.SelectedValue = Convert.ToString((int)sch.DayOfMonthOption);
                        cboMontylyMonth.SelectedValue = Convert.ToString((int)sch.MonthOfYearOption);
                    }

                    rdOptMonthDay.Checked = true;
                    rdOptMonthlyWeekDay.Checked = false;

                    ddlMonthly_MonthsBetween.SelectedValue = Convert.ToString((int)sch.DayOfMonthOption);
                }
                else if (sch.MontlyOption == MontlyOptions.The)
                {
                    MonthlyDisplaySimple.Visible = false;
                    MonthlyDisplayAdvanced.Visible = true;

                    rdOptMonthDay.Checked = false;
                    rdOptMonthlyWeekDay.Checked = true;

                    cboMonthlyWeekDay.SelectedValue = Convert.ToString((int)sch.WeekOption);
                    cboMonthlyWeek.SelectedValue = Convert.ToString((int)sch.WeekdayOption);
                    cboMontlyMonthDay.SelectedValue = Convert.ToString((int)sch.MonthOfYearOption);
                }
            }


            DateTime dtTemp = DateTime.Parse(sch.StartDate);
            dtTemp = new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0); // force the time to zero's

            tbStartDate.Text = dtTemp.ToShortDateString();



            if (!string.IsNullOrWhiteSpace(sch.EndDate) && CommonUtility.Util.IsValidDateTime(sch.EndDate))
            {
                if (CommonUtility.Util.if_i(sch.NumOfInstallments, 0) > 0)
                {
                    rblBillingCycles.SelectedValue = "Fixed";
                    tbInstallments_Count.Text = sch.NumOfInstallments.ToString();
                    this.HandlePanelBillingCycles(BillingCycles.Fixed);
                }
                else
                {
                    rblBillingCycles.SelectedValue = "EndDate";
                    this.HandlePanelBillingCycles(BillingCycles.EndDate);
                }
            }
            else
            {
                rblBillingCycles.SelectedValue = "Auto";
                this.HandlePanelBillingCycles(BillingCycles.Auto);
            }

            DateTime dtTempEnd;
            if (DateTime.TryParse(sch.EndDate, out dtTempEnd))
            {
                tbEndDate.Text = dtTempEnd.ToShortDateString();
            }
            else
            {
                tbEndDate.Text = "";
            }

            FormHandler.SetControlEditMode(pnlRPEnable, false);

            this.lnkBtnEnable.CommandArgument = sch.IsEnabled.ToString();
            this.lnkBtnEnable.CssClass = sch.IsEnabled ? CSS_SLIDER_ON : CSS_SLIDER_OFF;

        }
        else
        {
            // used when no object is passed in, and we want default settings to appear. typical on "New" rules.

            // set defaults:
            this.lnkBtnEnable.CssClass = CSS_SLIDER_ON;
            this.lnkBtnEnable.CommandArgument = "True";

            this.HandlePanelOccurance(OccurenceOptions.Monthly);

            tbStartDate.Text = DateTime.Now.AddDays(1).ToShortDateString();

            tbEndDate.Text = DateTime.Now.AddYears(5).ToShortDateString();

            rblBillingCycles.SelectedValue = "Auto";

            this.HandlePanelBillingCycles(BillingCycles.Auto);

            // make sure the start date is set correctly.
            this.ddlMonthly_MonthsBetween_SelectedIndexChanged(null, null);

        }

    }


    protected void ddlMonthly_MonthsBetween_SelectedIndexChanged(object sender, EventArgs e)
    {
        Schedule s = this.GetScheduleFromPage();
        DateTime dt = this.CalculateStartDate(s);

        // if the start date is today, and it's after 6pm PST then move the day 1 up.
        if (DateTime.Today.Date == dt.Date && DateTime.Now.TimeOfDay > new TimeSpan(18, 0, 0))
        {
            int next_index = ddlMonthly_MonthsBetween.SelectedIndex + 1;

            if (next_index == 31)
            {
                // we hit the end, overflow, so we wrap back to beginning.
                next_index = 0;
            }

            // modify code front values
            ddlMonthly_MonthsBetween.SelectedIndex = next_index;

            // pull schdule from page, calculate start date, set that start date in control.
            tbStartDate.Text = this.CalculateStartDate(this.GetScheduleFromPage()).ToShortDateString();
        }
        else
        {
            tbStartDate.Text = dt.ToShortDateString();
        }

    }


    private void HandlePanelBillingCycles(BillingCycles bc)
    {
        pnlRPEndDate.Visible = false;
        pnlRPInstallments.Visible = false;

        rblBillingCycles.SelectedValue = bc.ToString();

        switch (bc)
        {
            case BillingCycles.Fixed:
                pnlRPInstallments.Visible = true;

                break;

            case BillingCycles.EndDate:
                pnlRPEndDate.Visible = true;
                break;

            case BillingCycles.Auto:

                break;

            default:

                break;
        }
    }

    private void HandlePanelOccurance(OccurenceOptions oo)
    {
        pnlRPMonthly.Visible = false;
        pnlRPDaily.Visible = false;

        rblOccuranceOption.SelectedValue = oo.ToString();

        switch (oo)
        {
            case OccurenceOptions.Daily:
                pnlRPDaily.Visible = true;
                rblOccuranceOption.SelectedValue = "Daily";
                break;

            default: // monthly
                pnlRPMonthly.Visible = true;
                rblOccuranceOption.SelectedValue = "Monthly";
                break;
        }

    }

    public Schedule GetScheduleFromPage()
    {
        // NOTE: DO SOME VALIDATION FIRST!!!!!!

        Schedule s = new Schedule();

        DateTime dtTemp;

        //s.IsEnabled = CommonUtility.Util.if_b(rblEnable.SelectedValue, false);
        s.IsEnabled = CommonUtility.Util.if_b(this.lnkBtnEnable.CommandArgument, false);

        OccurenceOptions oo = (OccurenceOptions)Enum.Parse(typeof(OccurenceOptions), rblOccuranceOption.SelectedValue);

        BillingCycles bc = (BillingCycles)Enum.Parse(typeof(BillingCycles), rblBillingCycles.SelectedValue);

        int daily_daysbetween = CommonUtility.Util.if_i(ddlDaily_DaysBetween.SelectedValue, 0);
        int monthly_monthsbetween = CommonUtility.Util.if_i(ddlMonthly_MonthsBetween.SelectedValue, 0);

        int installment_counts = CommonUtility.Util.if_i(tbInstallments_Count.Text, 0);

        s.StartDate = DateTime.Parse(tbStartDate.Text).ToShortDateString();


        switch (oo)
        {
            case OccurenceOptions.Daily:

                s.OccurenceOption = OccurenceOptions.Daily;
                s.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(ddlDaily_DaysBetween.SelectedValue);
                break;

            case OccurenceOptions.Monthly:

                s.OccurenceOption = OccurenceOptions.Monthly;

                if (MonthlyDisplaySimple.Visible)
                {
                    // simple option
                    s.MontlyOption = MontlyOptions.Day;
                    s.DayOfMonthOption = (DayOfMonthOptions)monthly_monthsbetween;
                    s.MonthOfYearOption = (MonthOfYearOptions)1;
                }
                else
                {
                    // advanced option
                    if (rdOptMonthDay.Checked)
                    {
                        s.MontlyOption = MontlyOptions.Day;
                        s.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(cboMontylyDay.SelectedItem.Value);
                        s.MonthOfYearOption = (MonthOfYearOptions)Convert.ToInt32(cboMontylyMonth.SelectedItem.Value);

                    }
                    else
                    {
                        s.MontlyOption = MontlyOptions.The;
                        s.WeekOption = (WeekOptions)Convert.ToInt32(cboMonthlyWeekDay.SelectedItem.Value);
                        s.WeekdayOption = (WeekdayOptions)Convert.ToInt32(cboMonthlyWeek.SelectedItem.Value);
                        s.MonthOfYearOption = (MonthOfYearOptions)Convert.ToInt32(cboMontlyMonthDay.SelectedItem.Value);

                    }


                }

                break;

        }

        if (bc == BillingCycles.Auto)
        {
            s.IsEndDate = false;
            s.EndDate = "";
        }
        else if (bc == BillingCycles.EndDate)
        {
            s.IsEndDate = true;

            dtTemp = DateTime.Parse(tbEndDate.Text.Trim());
            dtTemp = new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0); // force the time to zero's

            s.EndDate = dtTemp.ToShortDateString();
        }
        else if (bc == BillingCycles.Fixed)
        {
            s.IsEndDate = true;

            s.NumOfInstallments = installment_counts;

            s.EndDate = this.CalculateEndDate(s).ToShortDateString();
        }

        return s;
    }

    /// <summary>
    /// used specifically for fixed payments!
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public DateTime CalculateEndDate(Schedule s)
    {
        DateTime dt = DateTime.MaxValue;

        List<DateTime> li = GetRecurringBillingDatesAll(s);

        if (li != null)
        {
            // if we're doing installments, if it surpases our max, then we kick it down to waht we caluclated.
            // this prevents us from having a million records in this list
            if (s.NumOfInstallments > 0 && s.NumOfInstallments != li.Count)
            {
                s.NumOfInstallments = li.Count;
            }

            dt = li[s.NumOfInstallments - 1];
        }

        return dt;
    }

    public DateTime CalculateStartDate(Schedule s)
    {
        DateTime dtS = DateTime.Today;

        // this is our date pointer.
        DateTime dtP = dtS;

        if (s.OccurenceOption == OccurenceOptions.Daily)
        {
            dtP = dtP.AddDays(Convert.ToInt32(s.DayOfMonthOption));
        }
        else if (s.OccurenceOption == OccurenceOptions.Monthly)
        {
            if (s.MontlyOption == MontlyOptions.Day)
            {
                dtP = this.SetMonthlyDayOption(dtP, (int)s.DayOfMonthOption);
            }
            else if (s.MontlyOption == MontlyOptions.The)
            {
                dtP = this.SetMonthlyTheOption(dtP, (int)s.WeekdayOption, (int)s.WeekOption);
            }
        }


        return dtP;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dtStart"></param>
    /// <param name="day_of_the_week">WeekdayOptions</param>
    /// <param name="week_of_the_month">WeekOptions</param>
    /// <returns></returns>
    public DateTime SetMonthlyTheOption(DateTime dtStart, int day_of_the_week, int week_of_the_month)
    {

        // the code after this line is what's in the SetScheule() function in the facade.

        DateTime sdBuffer = dtStart;
        DateTime StartDate = new DateTime(sdBuffer.Year, sdBuffer.Month, 1); // assumption

        DateTime currentDate = StartDate;

        for (int day = 0; day < 7; day++)
        {
            currentDate = StartDate.AddDays(day);

            if (currentDate.DayOfWeek.ToString().Equals(((WeekdayOptions)day_of_the_week).ToString()))
            {
                for (int aday = 1; aday < week_of_the_month; aday++)
                    currentDate = currentDate.AddDays(7);

                if (currentDate.Month != StartDate.Month)
                    currentDate = currentDate.AddDays(-7);

                break;
            }
        }

        return currentDate;
    }

    public DateTime SetMonthlyDayOption(DateTime dtStart, int day_of_month)
    {

        int charge_on_day_of_month = day_of_month;

        int charge_on_this_day = charge_on_day_of_month;

        int last_day_of_month = DateTime.DaysInMonth(dtStart.Year, dtStart.Month);

        // make sure that our start interval date exists!
        if (charge_on_this_day > last_day_of_month)
        {
            charge_on_this_day = last_day_of_month;
        }

        DateTime dtP = new DateTime(dtStart.Year, dtStart.Month, charge_on_this_day);

        if (dtP < dtStart)
        {
            dtP = dtP.AddMonths(1);
        }

        return dtP;
    }

    /// <summary>
    /// returns a full list of all dates this payment will execute on.
    /// </summary>
    /// <param name="s"></param>
    /// <param name="max_count"></param>
    /// <returns></returns>
    public List<DateTime> GetRecurringBillingDatesAll(Schedule s)
    {
        List<DateTime> li = new List<DateTime>();

        // hard stop at 10000 entries.
        int max_count = 10000;

        if (s.NumOfInstallments > 0)
        {
            max_count = s.NumOfInstallments;
        }


        int count = 1;

        DateTime dtTemp = DateTime.Parse(s.StartDate);
        DateTime dtS = new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0); // force the time to zero's

        // this is our date pointer.
        DateTime dtP = dtS;

        // if we don't have an end date, then we set the end date to the MaxValue;
        if (DateTime.TryParse(s.EndDate, out dtTemp))
        {
            dtTemp = DateTime.Parse(s.EndDate);
        }
        else
        {
            dtTemp = DateTime.MaxValue;
        }

        DateTime dtE = (s.IsEndDate) ? new DateTime(dtTemp.Year, dtTemp.Month, dtTemp.Day, 0, 0, 0) : DateTime.MaxValue; // force the time to zero's

        int every_x_months = (int)s.MonthOfYearOption;

        if (dtP > dtE)
        {
            // startdate after enddate, this can't happen
            return li;
        }

        try
        {
            do
            {
                // get next date
                if (s.OccurenceOption == OccurenceOptions.Daily)
                {
                    // write to list first before caluclating next day.
                    li.Add(dtP);
                    dtP = dtP.AddDays(Convert.ToInt32(s.DayOfMonthOption));
                }
                else if (s.OccurenceOption == OccurenceOptions.Monthly)
                {
                    if (s.MontlyOption == MontlyOptions.Day)
                    {
                        dtP = this.SetMonthlyDayOption(dtP, (int)s.DayOfMonthOption);
                    }
                    else if (s.MontlyOption == MontlyOptions.The)
                    {
                        DateTime orig_start = dtP;

                        dtP = this.SetMonthlyTheOption(dtP, (int)s.WeekdayOption, (int)s.WeekOption);

                        // this fixes a very specific problem where the function SetMonthlyTheOption() sets a start date in the past. 
                        // so the fix is just to add anohter month.

                        if (dtP < orig_start)
                        {
                            dtP = dtP.AddMonths(1);
                            dtP = this.SetMonthlyTheOption(dtP, (int)s.WeekdayOption, (int)s.WeekOption);
                        }

                    }

                    if (dtP > dtE)
                    {
                        // current date cannot be greater than end date
                        break;
                    }

                    // write to list after determining first day.
                    li.Add(dtP);

                    // advance to the next month.
                    dtP = new DateTime(dtP.AddMonths(every_x_months).Year, dtP.AddMonths(every_x_months).Month, 1);
                }

                // increment counter
                ++count;

            } while (!(dtP > dtE) && count <= max_count);

        }
        catch (Exception ex)
        {
            string err = ex.Message;
        }

        return li;
    }

    /// <summary>
    /// returns a list meant to be displayed.
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public List<string> GetRecurringBillingDates(Schedule s)
    {
        List<string> li = new List<string>();

        try
        {
            // there are basically 3 display types:
            // 1) there is no end date, so the last line will display "until forever"
            // 2) there is a lot, but finite dates, so it will display "..." before the last date
            // 3) there is a finite (and small) list that can be displayed entirely only on screen.

            List<DateTime> liD = this.GetRecurringBillingDatesAll(s);

            int liDCount = liD.Count;

            // maximum number of items on screen.
            int display_max = 12;

            int count = 0;


            if (liDCount > display_max)
            {

                if (s.IsEndDate)
                {
                    //#2 there is a lot, but finite dates, so it will display "..." before the last date
                    foreach (DateTime dt in liD)
                    {
                        if (count <= display_max)
                        {
                            li.Add(GetNicePaymentLine(dt));
                            count++;
                        }
                        else
                        {
                            li.Add(". . .");
                            li.Add(GetNicePaymentLine(liD[liDCount - 1]));
                            break;
                        }

                    }

                    lblTotalPayments.Text = "Total Payments: " + liD.Count.ToString();
                }
                else
                {
                    //#1 there is no end date, so the last line will display "until forever"
                    foreach (DateTime dt in liD)
                    {

                        if (count <= display_max)
                        {

                            li.Add(GetNicePaymentLine(dt));
                            count++;
                        }
                        else
                        {
                            li.Add(". . .");
                            li.Add("Until Forever");
                            break;
                        }

                    }

                    lblTotalPayments.Text = "";

                }
            }
            else
            {
                // #3 there is a finite (and small) list that can be displayed entirely only on screen.
                foreach (DateTime dt in liD)
                {
                    li.Add(GetNicePaymentLine(dt));
                    count++;

                }

                lblTotalPayments.Text = "Total Payments: " + liD.Count;
            }

        }
        catch (Exception ex)
        {
            string err = ex.Message;
        }

        return li;

    }

    private string GetNicePaymentLine(DateTime dt)
    {
        //return string.Format("{0} - ${1:F2}", dt.ToShortDateString(), this.RecurringAmount);
        return string.Format("{0}", dt.ToShortDateString());
    }

}
