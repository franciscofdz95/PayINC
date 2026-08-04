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
using PaymentXP.DataObjects;
using System.Collections.Generic;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

public partial class frmPostRecurring : frmBaseDataEntry
{

    public int MerchantID
    {
        get { return pnlCC.MerchantID; }
    }

    public IDictionary<int, TransactionItem> transItems
    {
        get { if (Session["transItems"] != null) return (IDictionary<int, TransactionItem>)Session["transItems"]; else return null; }
        set { Session["transItems"] = value; }

    }

    private Transaction _OrigTrans = null;

    private int CurrentRecurID
    {
        get { return Convert.ToInt32(ViewState["CurrentRecurID"] ?? "0"); }
        set { ViewState["CurrentRecurID"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Form.DefaultButton = btnSubmit.UniqueID;
        //((HyperLink)this.Master.FindControl("lnkRecurring")).CssClass = "active";
        ((MasterPageTransactions)this.Master).SetActiveMenu(WebEnums.eMenu.VT_PostRecurring);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        MasterPageTransactions m = (MasterPageTransactions)Master;
        //m.ReaderFlag = UserSessions.CurrentMerchant.VTCardSwiper;

        this.pnlCC.PaymentSelected += new wucTransactionRecurring.PaymentTypeChanged(PaymentTypeChanged);

        if (!this.IsPostBack)
        {
            //pnlSchedule.FormNew();
            wucScheduleSimple1.FormNew();

            if (Request["TransTypeID"] != null)
            {
                ListHandler.ListFindItem(pnlCC.lstTransactionType, Request["TransTypeID"]);

                switch (CommonUtility.Util.if_s(Request["TransTypeID"]))
                {
                    case "310":
                    case "331":
                        pnlCC.lstTransactionType.SelectedValue = "312"; // force to sale, if auth
                        break;
                }

                pnlCC.ShowPaymentFields();
            }

            /* Edit an existing recurring payment */
            if (Request.QueryString["TransID"] != null && Request["TransTypeID"] != null)
            {
                //Button btn1 = (Button)pnlCC.FindControl("btnLookupCustomer");
                //btn1.Enabled = false;
                pnlCC.DisableControls();

                if (Request.QueryString["EditMode"] != null)
                {
                    // edit an existing rule. usually from the grid.

                    this.EditMode = true;

                    //pnlSchedule.IsNew = false;
                    wucScheduleSimple1.IsNew = false;

                    if (this.pnlCC.lstTransactionType.SelectedItem.Value == "312")
                    {
                        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                        CreditCardTransaction trans = facade.GetCCRecurringTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                        this.CurrentRecurID = Convert.ToInt32(Request.QueryString["TransID"]);

                        if (MerchantFacade.HasValidEncryptedNumber(trans.CardNumber, trans.CardNumberMask) == false)
                        {
                            WucMessage1.AddMessageError("ERROR: Card Number is invalid. Please Re-enter!");
                        }

                        if (trans != null)
                        {
                            this.CurrentObject = trans;
                            trans.CloneTransaction();

                            FormBinding.BindObjectToControls(trans, pnlCC);

                            //if (((HiddenField)pnlCC.FindControl("CardTokenID")) != null)
                            //{
                            //    ((HiddenField)pnlCC.FindControl("CardTokenID")).Value = trans.CardTokenID.ToString();
                            //}

                            CardTokenID.Value = trans.PaymentTokenID.ToString();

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
                                        if (acct != null)
                                            acct.Text = updatedAccount.UpdatedCardNumberMask;

                                        if (expdate != null)
                                            expdate.Text = updatedAccount.UpdatedCardExp;
                                    }
                                }
                            }


                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans.CompanyName;

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;

                            if (!string.IsNullOrEmpty(trans.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                            }

                            wucScheduleSimple1.SetScheduleObj(trans.Schedule);
                        }
                    }
                    else
                    {
                        AchTransactionFacade facade = new AchTransactionFacade();
                        AchTransaction trans = facade.GetRecurringAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                        this.CurrentRecurID = Convert.ToInt32(Request.QueryString["TransID"]);

                        if (MerchantFacade.HasValidEncryptedNumber(trans.AccountNumber, trans.MaskedAccountNumber) == false)
                        {
                            WucMessage1.AddMessageError("ERROR: Account number is invalid. Please Re-enter!");
                        }

                        if (trans != null)
                        {
                            this.CurrentObject = trans;
                            trans.CloneTransaction();

                            FormBinding.BindObjectToControls(trans, pnlCC);

                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans.CompanyName;

                            TextBox tbAN = (TextBox)pnlCC.FindControl("AccountNumber");
                            tbAN.Text = trans.MaskedAccountNumber;

                            if (!string.IsNullOrEmpty(trans.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                            }

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;

                            wucScheduleSimple1.SetScheduleObj(trans.Schedule);
                        }
                    }
                }
                else if (Request["TransID"] != null)
                {
                    /* Create a recurring payment from an existing sales transaction */

                    Hashtable prms = new Hashtable();

                    //pnlSchedule.IsNew = true;
                    wucScheduleSimple1.IsNew = true;

                    if (Request["TransTypeID"].ToString() == "312" || Request["TransTypeID"].ToString() == "310")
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
                                        if (acct != null)
                                            acct.Text = updatedAccount.UpdatedCardNumberMask;

                                        if (expdate != null)
                                            expdate.Text = updatedAccount.UpdatedCardExp;

                                    }
                                }
                            }

                            TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                            amount.Text = trans.Amount.ToString("#,##0.00");

                            HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                            hfCI.Value = trans.CustomerID;

                            HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                            hfCN.Value = trans.CompanyName;

                            if (!string.IsNullOrEmpty(trans.FreightAmount))
                            {
                                TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                                shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                            }

                            if (!string.IsNullOrEmpty(trans.TaxAmount))
                            {
                                TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                                taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                            }

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;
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

                            CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                            if (trans2.TaxIndicator == "2")
                                taxindicator.Checked = true;
                            else
                                taxindicator.Checked = false;
                        }
                    }
                }
            }   /* Edit an existing recurring payment */
            else if (!string.IsNullOrEmpty(CommonUtility.Util.if_s(Request.QueryString["CustomerID"])))
            {
                pnlCC.SetCustomerLookUp(false, true, true);

                MerchantFacade mf = new MerchantFacade();

                Hashtable prms = new Hashtable();

                prms.Add("@CustomerID", Request.QueryString["CustomerID"]);
                prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

                Customer c = mf.GetCustomer(prms);

                if (c != null && !c.IsDeleted)
                {
                    //statement below fixes a bug where credit card numbers get overwritten
                    //going from customer vault to post sale. this happens because a charge again
                    //transaction (CurrentObject) gets stored in session. setting the session
                    //for the charge again transaction to null ensures we do not overwrite
                    //a customer's credit card number coming from the customer vault
                    this.CurrentObject = null;

                    FormBinding.BindObjectToControls(c, pnlCC);

                    TransTypeID CurrentTTID = (TransTypeID)Convert.ToInt32(Request["TransTypeID"]);

                    CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                    if (CreditCardTransactionFacade.IsPayPalRebillEnabled(c))
                    {

                        if (CurrentTTID == TransTypeID.None)
                        {
                            // transaction based on exiting customer id, (redirected from "Add Transaction" button from customer vault)
                            LookupHandler.LoadSaleTransTypeIDs(pnlCC.lstTransactionType, c.PayPalBillingID);
                        }
                        else if (CurrentTTID == TransTypeID.PayPalAuth)
                        {
                            // transtypeid was passed in
                            // if its a paypal auth, force it to be a sale on rebill.
                            ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)TransTypeID.PayPalSale));
                        }
                        else
                        {
                            // transtypeid was passed in
                            ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)CurrentTTID));
                        }

                        pnlCC.ShowPaymentFields();
                    }

                    ((HiddenField)pnlCC.FindControl("hidAccountNumber")).Value = c.AccountNumberMask;
                    ((HiddenField)pnlCC.FindControl("hidRoutingNumber")).Value = c.RoutingNumber;

                    ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value = c.CustomerID;
                    ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value = c.CustomerName;

                    ((TextBox)pnlCC.FindControl("AccountNumber")).Text = c.AccountNumberMask;
                    ((TextBox)pnlCC.FindControl("RoutingNumber")).Text = c.RoutingNumber;

                    if (((HiddenField)pnlCC.FindControl("hidCardNumber")) != null)
                        ((HiddenField)pnlCC.FindControl("hidCardNumber")).Value = c.CardNumberMask;

                    if (((HiddenField)pnlCC.FindControl("hidCardExpDate")) != null)
                        ((HiddenField)pnlCC.FindControl("hidCardExpDate")).Value = c.CardExpDate;

                    if (((TextBox)pnlCC.FindControl("CardNumber")) != null)
                        ((TextBox)pnlCC.FindControl("CardNumber")).Text = c.CardNumberMask;

                    if (((TextBox)pnlCC.FindControl("CardExpDate")) != null)
                        ((TextBox)pnlCC.FindControl("CardExpDate")).Text = c.CardExpDate;

                    // check for updated cardnumber and updated exp date
                    if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                    {
                        CardAccountService cas = new CardAccountService(new CardAccountRepository());
                        CardAccount updatedAccount = cas.GetUpdateCardAccount(c.CardNumber);

                        if (updatedAccount != null)
                        {
                            if (c.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                || c.CardExpDate.Trim() != updatedAccount.UpdatedCardExp)
                            {
                                if (((HiddenField)pnlCC.FindControl("hidCardNumber")) != null)
                                    ((HiddenField)pnlCC.FindControl("hidCardNumber")).Value = updatedAccount.UpdatedCardNumberMask;

                                if (((HiddenField)pnlCC.FindControl("hidCardExpDate")) != null)
                                    ((HiddenField)pnlCC.FindControl("hidCardExpDate")).Value = updatedAccount.UpdatedCardExp;

                                if (((TextBox)pnlCC.FindControl("CardNumber")) != null)
                                    ((TextBox)pnlCC.FindControl("CardNumber")).Text = updatedAccount.UpdatedCardNumberMask;

                                if (((TextBox)pnlCC.FindControl("CardExpDate")) != null)
                                    ((TextBox)pnlCC.FindControl("CardExpDate")).Text = updatedAccount.UpdatedCardExp;

                            }
                        }
                    }

                }
                else
                {
                    // creating a new recurring.
                    wucScheduleSimple1.IsNew = true;
                    wucScheduleSimple1.SetScheduleObj(null);

                }
            }
        }
    }

    //private void ShowRecurring(Schedule schedule)
    //{
    //    //TextBox tbAmount = (TextBox)pnlCC.FindControl("Amount");
    //    //wucScheduleSimple1.RecurringAmount = CommonUtility.Util.if_dec(tbAmount.Text, 0);
    //    wucScheduleSimple1.SetScheduleObj(schedule);
        

    //    ListControl cboOccurenceOption = (ListControl)pnlSchedule.FindControl("cboOccurenceOption");
    //    ListControl cboDayly = (ListControl)pnlSchedule.FindControl("cboDayly");
    //    ListControl cboMonthlyDurMonth = (ListControl)pnlSchedule.FindControl("cboMonthlyDurMonth");
    //    ListControl cboMontylyDay = (ListControl)pnlSchedule.FindControl("cboMontylyDay");
    //    ListControl cboMontylyMonth = (ListControl)pnlSchedule.FindControl("cboMontylyMonth");
    //    ListControl cboMonthlyDurYear = (ListControl)pnlSchedule.FindControl("cboMonthlyDurYear");
    //    ListControl cboMonthlyWeekDay = (ListControl)pnlSchedule.FindControl("cboMonthlyWeekDay");
    //    ListControl cboMonthlyWeek = (ListControl)pnlSchedule.FindControl("cboMonthlyWeek");
    //    ListControl cboMontlyMonthDay = (ListControl)pnlSchedule.FindControl("cboMontlyMonthDay");
    //    ListControl cboMonthlyDurYearEnd = (ListControl)pnlSchedule.FindControl("cboMonthlyDurYearEnd");
    //    ListControl cboMonthlyDurMonthEnd = (ListControl)pnlSchedule.FindControl("cboMonthlyDurMonthEnd");
    //    TextBox txtStart = (TextBox)pnlSchedule.FindControl("txtStart");
    //    TextBox txtEnd = (TextBox)pnlSchedule.FindControl("txtEnd");
    //    RadioButton optdDurationEnd = (RadioButton)pnlSchedule.FindControl("optdDurationEnd");
    //    RadioButton rdOptMonthDay = (RadioButton)pnlSchedule.FindControl("rdOptMonthDay");
    //    RadioButton rdMonthlyDurEnd = (RadioButton)pnlSchedule.FindControl("rdMonthlyDurEnd");
    //    RadioButton rdOptMonthlyWeekDay = (RadioButton)pnlSchedule.FindControl("rdOptMonthlyWeekDay");
    //    RadioButton rdMonthlyDurNoEnd = (RadioButton)pnlSchedule.FindControl("rdMonthlyDurNoEnd");
    //    CheckBox IsEnabled = (CheckBox)pnlSchedule.FindControl("IsEnabled");
    //    IsEnabled.Checked = schedule.IsEnabled;
    //    optdDurationEnd.Checked = schedule.IsEndDate == true;
    //    pnlSchedule.SetEndDatePanel();

    //    string occurenceOption = Convert.ToInt32(schedule.OccurenceOption).ToString();
    //    string dayOfMonthOption = Convert.ToInt32(schedule.DayOfMonthOption).ToString();
    //    string monthOfYearOption = Convert.ToInt32(schedule.MonthOfYearOption).ToString();
    //    string montlyOption = Convert.ToInt32(schedule.MontlyOption).ToString();
    //    string weekOption = Convert.ToInt32(schedule.WeekOption).ToString();
    //    string weekdayOption = Convert.ToInt32(schedule.WeekdayOption).ToString();

    //    ListHandler.ListFindItem(cboOccurenceOption, occurenceOption);
    //    pnlSchedule.SetOccurrencePanels();
    //    pnlSchedule.SetEnableColor();

    //    if (schedule.OccurenceOption == OccurenceOptions.Daily)
    //    {
    //        if (schedule.StartDate != string.Empty)
    //            txtStart.Text = Convert.ToDateTime(schedule.StartDate).ToString("MM/dd/yyyy");

    //        if (schedule.EndDate != string.Empty)
    //            txtEnd.Text = Convert.ToDateTime(schedule.EndDate).ToString("MM/dd/yyyy");

    //        ListHandler.ListFindItem(cboDayly, dayOfMonthOption);
    //    }
    //    else
    //    {
    //        if (schedule.StartDate != string.Empty)
    //            txtStart.Text = Convert.ToDateTime(schedule.StartDate).ToString("MM/dd/yyyy");

    //        if (schedule.EndDate != string.Empty)
    //            txtEnd.Text = Convert.ToDateTime(schedule.EndDate).ToString("MM/dd/yyyy");

    //        rdMonthlyDurEnd.Checked = schedule.IsEndDate == true;
    //        rdMonthlyDurNoEnd.Checked = schedule.IsEndDate != true;

    //        if (schedule.IsEndDate)
    //        {
    //            ListHandler.ListFindItem(cboMonthlyDurMonthEnd, Convert.ToDateTime(schedule.EndDate).Month.ToString());
    //            ListHandler.ListFindItem(cboMonthlyDurYearEnd, Convert.ToDateTime(schedule.EndDate).Year.ToString());
    //        }

    //        ListHandler.ListFindItem(cboMonthlyDurMonth, Convert.ToDateTime(schedule.StartDate).Month.ToString());
    //        ListHandler.ListFindItem(cboMonthlyDurYear, Convert.ToDateTime(schedule.StartDate).Year.ToString());

    //        if (schedule.MontlyOption == MontlyOptions.Day)
    //        {
    //            rdOptMonthDay.Checked = true;
    //            ListHandler.ListFindItem(cboMontylyDay, dayOfMonthOption);
    //            ListHandler.ListFindItem(cboMontylyMonth, monthOfYearOption);
    //        }
    //        else
    //        {
    //            rdOptMonthlyWeekDay.Checked = true;
    //            ListHandler.ListFindItem(cboMonthlyWeekDay, weekOption);
    //            ListHandler.ListFindItem(cboMonthlyWeek, weekdayOption);
    //            ListHandler.ListFindItem(cboMontlyMonthDay, monthOfYearOption);
    //        }
    //    }
    //}

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            this.FormSave();
        }
    }
    protected string GetSubmitPostBack()
    {
        return Page.ClientScript.GetPostBackEventReference(btnSubmit, string.Empty);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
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

    public override bool FormSave()
    {
        bool perform = false;

        if (Page.IsValid)
        {
            switch (pnlCC.lstTransactionType.SelectedItem.Value)
            {
                case "22":
                case "32":
                case "27":
                case "37":
                    perform = this.SaveACH();
                    break;

                case "312":
                    perform = this.SaveCC();
                    break;
            }
        }

        return perform;
    }

    private bool SaveCC()
    {
        try
        {
            CreditCardTransaction trans = null;

            if (this.EditMode)
            {
                trans = (CreditCardTransaction)this.CurrentObject;
                
                TextBox cn = (TextBox)pnlCC.FindControl("CardNumber");
                if (cn != null && cn.Text.Contains("*"))
                    cn.Text = trans.CardNumber;

                trans.RecurID = Convert.ToInt32(trans.TransID);
            }
            else
            {
                trans = new CreditCardTransaction();
            }

            bool recurringEnabled = trans.Schedule.IsEnabled;
            string difference = string.Empty;

            trans.Schedule = new Schedule();
            FormBinding.BindControlsToObject(trans, pnlCC);

            trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
            trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

            string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

            // basically, we override the stored customer name, in favor of what's passed in.
            if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
            {
                trans.CustomerName = inputted_customer_name.Trim();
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

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

            //ListControl cboOccurenceOption = (ListControl)pnlSchedule.FindControl("cboOccurenceOption");
            //ListControl cboDayly = (ListControl)pnlSchedule.FindControl("cboDayly");
            //ListControl cboMonthlyDurMonth = (ListControl)pnlSchedule.FindControl("cboMonthlyDurMonth");
            //ListControl cboMontylyDay = (ListControl)pnlSchedule.FindControl("cboMontylyDay");
            //ListControl cboMontylyMonth = (ListControl)pnlSchedule.FindControl("cboMontylyMonth");
            //ListControl cboMonthlyDurYear = (ListControl)pnlSchedule.FindControl("cboMonthlyDurYear");
            //ListControl cboMonthlyWeekDay = (ListControl)pnlSchedule.FindControl("cboMonthlyWeekDay");
            //ListControl cboMonthlyWeek = (ListControl)pnlSchedule.FindControl("cboMonthlyWeek");
            //ListControl cboMontlyMonthDay = (ListControl)pnlSchedule.FindControl("cboMontlyMonthDay");
            //ListControl cboMonthlyDurYearEnd = (ListControl)pnlSchedule.FindControl("cboMonthlyDurYearEnd");
            //ListControl cboMonthlyDurMonthEnd = (ListControl)pnlSchedule.FindControl("cboMonthlyDurMonthEnd");
            //TextBox txtStart = (TextBox)pnlSchedule.FindControl("txtStart");
            //TextBox txtEnd = (TextBox)pnlSchedule.FindControl("txtEnd");
            //RadioButton optdDurationEnd = (RadioButton)pnlSchedule.FindControl("optdDurationEnd");
            //RadioButton rdOptMonthDay = (RadioButton)pnlSchedule.FindControl("rdOptMonthDay");
            //RadioButton rdMonthlyDurEnd = (RadioButton)pnlSchedule.FindControl("rdMonthlyDurEnd");
            //CheckBox IsEnabled = (CheckBox)pnlSchedule.FindControl("IsEnabled");

            TextBox txt = (TextBox)pnlCC.FindControl("CardExpDate");
            trans.CardExpDateMMYY = txt.Text;
            //trans.TransTypeID = (TransTypeID)Convert.ToInt32(pnlCC.lstTransactionType.SelectedItem.Value);
            trans.TransTypeID = TransTypeID.CCCharge;   // force to SALE
            trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;
            trans.UserUpdated = UserSessions.CurrentUser.UserName;
            //trans.Schedule.IsEnabled = IsEnabled.Checked;

            //trans.Schedule = wucScheduleSimple1.ScheduleObj;

            trans.Schedule = wucScheduleSimple1.GetScheduleFromPage();

            //switch (cboOccurenceOption.SelectedItem.Text)
            //{
            //    case "Daily":
            //        trans.Schedule.OccurenceOption = OccurenceOptions.Daily;
            //        trans.Schedule.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(cboDayly.SelectedItem.Value);
            //        trans.Schedule.StartDate = txtStart.Text.ToString();

            //        trans.Schedule.IsEndDate = optdDurationEnd.Checked;
            //        if (optdDurationEnd.Checked && txtEnd.Text != string.Empty)
            //        {
            //            trans.Schedule.EndDate = txtEnd.Text.ToString();
            //        }

            //        break;

            //    case "Monthly":
            //        trans.Schedule.OccurenceOption = OccurenceOptions.Monthly;

            //        if (rdOptMonthDay.Checked)
            //        {
            //            trans.Schedule.MontlyOption = MontlyOptions.Day;
            //            trans.Schedule.DayOfMonthOption = (DayOfMonthOptions)Convert.ToInt32(cboMontylyDay.SelectedItem.Value);
            //            trans.Schedule.MonthOfYearOption = (MonthOfYearOptions)Convert.ToInt32(cboMontylyMonth.SelectedItem.Value);
            //            trans.Schedule.StartDate = cboMonthlyDurMonth.SelectedItem.Value + "/" + cboMontylyDay.SelectedItem.Value + "/" + cboMonthlyDurYear.SelectedItem.Value;
            //        }
            //        else
            //        {
            //            trans.Schedule.MontlyOption = MontlyOptions.The;
            //            trans.Schedule.WeekOption = (WeekOptions)Convert.ToInt32(cboMonthlyWeekDay.SelectedItem.Value);
            //            trans.Schedule.WeekdayOption = (WeekdayOptions)Convert.ToInt32(cboMonthlyWeek.SelectedItem.Value);
            //            trans.Schedule.MonthOfYearOption = (MonthOfYearOptions)Convert.ToInt32(cboMontlyMonthDay.SelectedItem.Value);
            //            trans.Schedule.StartDate = cboMonthlyDurMonth.SelectedItem.Value + "/1/" + cboMonthlyDurYear.SelectedItem.Value;
            //            trans.Schedule.StartDate = trans.Schedule.SetMonthlyTheOption().ToString("MM/dd/yyyy");
            //        }
            //        trans.Schedule.IsEndDate = rdMonthlyDurEnd.Checked;

            //        if (rdMonthlyDurEnd.Checked)
            //        {
            //            trans.Schedule.EndDate = DateTime.Parse(cboMonthlyDurMonthEnd.SelectedItem.Value + "/1/" + cboMonthlyDurYearEnd.SelectedItem.Value).AddMonths(1).AddMinutes(-1).ToString("MM/dd/yyyy HH:mm");
            //        }
            //        break;
            //}

            ResponseCC response = null;

            if (this.EditMode)
            {
                //if (this.CurrentObject is CreditCardTransaction)
                //{
                //    CreditCardTransaction orig = (CreditCardTransaction)this.CurrentObject;
                //    HiddenField customerid = (HiddenField)pnlCC.FindControl("hidCustomerID");
                //    TextBox cn = (TextBox)pnlCC.FindControl("CardNumber");

                //    if (cn.Text.Contains("*"))
                //        trans.CardNumber = orig.CardNumber;


                //    //If customer ID is the same
                //    if (customerid.Value.Trim() == trans.CustomerID.Trim() && cn.Text.LastIndexOf("*") != -1)
                //        trans.CardNumber = orig.CardNumber;

                //    trans.RecurID = Convert.ToInt32(orig.TransID);
                //}
                //trans.PortalUID = Constants.PORTAL_PAYMENTXP;
                trans.UserUpdated = UserSessions.CurrentUser.UserName;

                trans.TransTypeID = TransTypeID.CCChargeRecurringUpdate;
                response = facade.UpdateRecurringTransaction(trans);

            }
            else
            {
                /* set card number if recurring is created from an existing transaction */
                if (Request["TransID"] != null && Request["TransTypeID"] != null)
                {
                    if (Request["TransTypeID"].ToString() == "312" || Request["TransTypeID"].ToString() == "310")
                    {
                        TextBox cn = (TextBox)pnlCC.FindControl("CardNumber");
                        if (cn.Text.LastIndexOf("*") != -1)
                        {
                            CreditCardTransaction orig = (CreditCardTransaction)this.CurrentObject;
                            trans.CardNumber = orig.CardNumber;
                        }
                    }
                }

                response = facade.AddRecurringTransaction(trans);

            }

            if (trans.TransactionResponse.RecurID != string.Empty && trans.TransactionResponse.RecurID != "-1")
            {
                WucMessage1.AddMessageStatus("Recurring Credit Card Transaction Added");

                if (this.EditMode)
                {
                    this.EditMode = false;

                    if (Request["PostBackURL"] != null)
                    {
                        string url = "~/frmError.aspx";

                        if (Session["frmPostRecurring_PostbackURL"] != null)
                        {
                            string SessionValue = Server.UrlDecode(Session["frmPostRecurring_PostbackURL"].ToString());
                            string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                            if (SessionValue == QSValue)
                                url = Request.QueryString["PostBackURL"].ToString();
                        }

                        Response.Redirect(url);
                    }
                    else
                        Response.Redirect("~/FormReports/frmRecurringDetail.aspx");
                }
                else
                {
                    Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostRecurring.aspx";
                    Response.Redirect("~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostRecurring.aspx&Type=CCRecurring&RecurID=" + trans.TransactionResponse.RecurID.ToString());
                }
            }
            else
            {
                trans.Schedule.IsEnabled = recurringEnabled;
                WucMessage1.AddMessageError("Error saving recurring payment. Message: " + trans.TransactionResponse.ResponseMessage);
            }

            return true;
        }
        catch (Exception exc)
        {
            lblError.Text = exc.Message;
            return false;
        }
    }

    private bool SaveACH()
    {
        bool perform = false;

        try
        {
            AchTransaction trans = null;

            if (this.EditMode)
            {
                trans = (AchTransaction)this.CurrentObject;

                TextBox cn = (TextBox)pnlCC.FindControl("AccountNumber");
                if (cn.Text.Contains("*"))
                    cn.Text = trans.AccountNumber;

                trans.RecurID = Convert.ToInt32(trans.TransID);
            }
            else
            {
                trans = new AchTransaction();

            }

            bool recurringEnabled = trans.Schedule.IsEnabled;
            string difference = string.Empty;


            trans.Schedule = new Schedule();
            FormBinding.BindControlsToObject(trans, pnlCC);

            trans.CustomerID = ((HiddenField)pnlCC.FindControl("hidCustomerID")).Value;
            trans.CustomerName = ((HiddenField)pnlCC.FindControl("hidCustomerName")).Value;

            string inputted_customer_name = ((TextBox)pnlCC.FindControl("CustomerName")).Text;

            // basically, we override the stored customer name, in favor of what's passed in.
            if (!string.IsNullOrEmpty(inputted_customer_name) && inputted_customer_name.Trim() != trans.CustomerName.Trim())
            {
                trans.CustomerName = inputted_customer_name.Trim();
            }

            AchTransactionFacade facade = new AchTransactionFacade();

            trans.TransTypeID = (TransTypeID)Convert.ToInt32(pnlCC.lstTransactionType.SelectedItem.Value);
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;
            trans.MerchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
            trans.OriginID = 16;
            trans.AccountName = ((TextBox)pnlCC.FindControl("CustomerName")).Text;
            //trans.Schedule.IsEnabled = IsEnabled.Checked;

            trans.Schedule = wucScheduleSimple1.GetScheduleFromPage();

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

            if (this.EditMode)
            {
                trans.UserUpdated = UserSessions.CurrentUser.UserName;
                perform = facade.UpdateRecurringTransaction(trans);

                if (perform)
                {
                    
                    //if (recurringEnabled != IsEnabled.Checked)
                    if (recurringEnabled != trans.Schedule.IsEnabled)
                    {
                        
                        //difference = CommonUtility.Formatting.GetLogItemFormatted("Enable", Convert.ToString(recurringEnabled), Convert.ToString(IsEnabled.Checked));
                        difference = CommonUtility.Formatting.GetLogItemFormatted("Enable", Convert.ToString(recurringEnabled), Convert.ToString(trans.Schedule.IsEnabled));
                        DataUser.GetInstance().InsertChangeLog(UserSessions.CurrentMerchant.BusinessDBAName, UserSessions.CurrentUser.UserName, null, trans.RecurID.ToString(), "RecurringCC", difference, Constants.PORTAL_PAYMENTXP);
                    }

                    WucMessage1.AddMessageStatus("Recurring ACH Transaction Updated");
                }
            }
            else
            {

                //set account number if recurring is created from an existing transaction 
                if (Request["TransID"] != null && Request["TransTypeID"] != null)
                {
                    switch (Request["TransTypeID"].ToString())
                    {
                        case "22":
                        case "27":
                        case "32":
                        case "37":

                            TextBox cn = (TextBox)pnlCC.FindControl("AccountNumber");
                            if (cn.Text.LastIndexOf("*") != -1)
                            {
                                AchTransaction orig = (AchTransaction)this.CurrentObject;
                                trans.AccountNumber = orig.AccountNumber;
                            }

                            break;
                    }
                }

                //this logic handles mask account numbers for ACH. masked account
                //numbers are only applicable if the user selected a customer
                //from the customer vault and the account number is not changed in
                //the textbox
                HiddenField hdnAccountMask = (HiddenField)pnlCC.FindControl("hidAccountNumber");

                if (trans.CustomerID != "" && hdnAccountMask.Value == trans.AccountNumber)
                {
                    //populate the actual account number so we don't have validation errors
                    //for ACH recurring the facade
                    MerchantFacade merchantFacade = new MerchantFacade();

                    Hashtable prms = new Hashtable();
                    prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
                    prms.Add("@CustomerID", trans.CustomerID);

                    Customer cust = merchantFacade.GetCustomer(prms);
                    trans.AccountNumber = cust.AccountNumber;
                }

                perform = facade.AddRecurringTransaction(trans);

                if (perform)
                {
                    WucMessage1.AddMessageStatus("Recurring ACH Transaction Added");
                }
            }

            if (perform)
            {

                if (this.EditMode)
                {
                    this.EditMode = false;

                    if (Request["PostBackURL"] != null)
                    {
                        if (Session["frmPostRecurring_PostbackURL"] != null)
                        {
                            string SessionValue = Server.UrlDecode(Session["frmPostRecurring_PostbackURL"].ToString());
                            string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                            if (SessionValue == QSValue)
                                Response.Redirect(Request["PostBackURL"].ToString());
                        }

                        Response.Redirect("~/frmError.aspx");
                    }
                    else
                        Response.Redirect("~/FormReports/frmRecurringDetail.aspx");
                }
                else
                {
                    Session["frmResponse_PostbackURL"] = "~/FormTransaction/frmPostRecurring.aspx";
                    Response.Redirect("~/FormTransaction/frmResponse.aspx?PostBackURL=~/FormTransaction/frmPostRecurring.aspx&Type=ACHRecurring&RecurID=" + trans.TransID.ToString());
                }
            }
            else
            {
                WucMessage1.AddMessageError(trans.TransactionResponse.Message);
            }

            perform = true;
        }
        catch (Exception exc)
        {
            perform = false;
            FormHandler.DisplayError(lblError, exc);
        }

        return perform;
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
        List<string> liError = new List<string>();

        string error = string.Empty;

        switch (pnlCC.lstTransactionType.SelectedItem.Value)
        {
            case "27":
            case "37":
                error += pnlCC.ValidateDataACH();
                break;

            case "312":
                error += pnlCC.ValidateDataCC();
                break;
        }

        error += wucScheduleSimple1.ValidateData();

        if (error.Trim() == string.Empty)
            return true;
        else
        {
            // we're gonna use the pipe as a delimiter. let's make sure it's not in the error message.
            string[] arrError = error.Replace("<br />", "|").Replace("<br>", "|").Split(new char[] { '|' });

            foreach (string s in arrError)
            {
                WucMessage1.AddMessageError(s);
            }

            //lblError.Text = error;
            return false;
        }
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormClear()
    {
        TransTypeID eTTID = pnlCC.GetTransactionType();

        FormHandler.ClearAllControls(pnlDetails);

        pnlCC.SetTransactionType(eTTID);

        pnlCC.ResetFields();


        if (!String.IsNullOrEmpty(Request["TransID"]))
        {
            // if we're editing an existing recuring, and we click reset, then it should redirect back to this page, to ENSURE a clean pull from the database.
            Response.Redirect(WebUtil.GetMyUrl());
        }

    }

    private void PaymentTypeChanged(bool isACH)
    {
        this.wucScheduleSimple1.ToggleWeeklyDayOption(isACH);
    }
}
