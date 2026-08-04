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

public partial class frmTransactionDetail : frmBaseSearch
{
    private string ResponseCode
    {
        get
        {
            if (ViewState["ResponseCode"] != null)
                return ViewState["ResponseCode"].ToString();
            else
                return string.Empty;
        }
        set
        {
            ViewState["ResponseCode"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //((HyperLink)this.Master.FindControl("lnkTransactionDetail")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.R_TransactionDetail);

        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        bool isValid = FormHandler.getPageAccess("~/frmPostCredit.aspx");
        bool isVoid = FormHandler.getPageAccess("~/frmVoidTransaction.aspx");

        grdCCSales.GridTitle = "Credit Card History";        
        grdCCSales.DataSourceSelectCountMethod = "GetCCTransactionsPagingRowCount";
        grdCCSales.DataSourceSelectMethod = "GetCCTransactionsPaging";
        grdCCSales.AccessPostsale = FormHandler.getPageAccess("~/frmPostSale.aspx");
        grdCCSales.AccessPostCredit = isValid;
        grdCCSales.VoidTransaction = isVoid;

        grdACHSales.GridTitle = "ACH History";
        grdACHSales.DataSourceSelectCountMethod = "GetACHTransactionsPagingRowCount";
        grdACHSales.DataSourceSelectMethod = "GetACHTransactionsPaging";
        grdACHSales.AccessPostCredit = isValid;
        grdACHSales.VoidTransaction = isVoid;

        grdACHSales.PostBackURL = "~/FormReports/frmTransactionDetail.aspx";
        grdCCSales.PostBackURL = "~/FormReports/frmTransactionDetail.aspx";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            if (UserSessions.CurrentMerchant.AuthPlatformUID.ToUpper() == "41B9A722-9CBB-48DB-A6FC-B0573BE77330") //pago
            {
                LookupHandler.LoadCurrencies(Currency, true);
                this.pnlCurrency.Visible = true;
            }

            SetCustomFields();

            LookupHandler.LoadUsers(UserCreated);
            LookupHandler.LoadPaymentMethods(PaymentMethod);

            if (Request["Type"] != null)
            {
                string type = Request["Type"].ToString();
                ListHandler.ListFindItem(PaymentMethod, type);

                //override save parameter
                SearchParameter prms = new SearchParameter();

                //set approved status
                if (type == "CC")
                {
                    prms.StatusID = "0";
                    prms.TransTypeList = "310,312,314,326";

                    if (Request["Void"] != null && Request["Void"].ToString() == "0")
                        prms.ShowVoidTrans = false;

                    if (Request["ResponseCode"] != null)
                    {
                        this.ResponseCode = Request["ResponseCode"].ToString();
                    }
                }
                else if (type == "PayPal")
                {
                    prms.TransTypeList = "410,412,411,413,414,450";
                }
                else
                {
                    // ach
                    prms.TransTypeList = "27,37,28,38,22,32";
                }

                ListHandler.SetListSelectedItemValues(TransTypeList, prms.TransTypeList);

                prms.SearchBeginDate = Request["StartDate"].ToString();
                prms.SearchEndDate = Request["EndDate"].ToString();
                prms.PaymentMethod = type;
                this.SearchParameters = prms;
            }
            else if (CommonUtility.Util.if_s(Request.QueryString["AR"]) != "")
            {
                string date = Request.QueryString["AR"].ToString();

                DateTime resultDate;

                //redirect to trans detail only if we have a valid date for AR [AutoReview] parameter
                if (DateTime.TryParseExact(date, "yyyyMMddHHmmss", new CultureInfo("en-US"), DateTimeStyles.None, out resultDate))
                {
                    SearchBeginDate.Text = resultDate.Subtract(new TimeSpan(30, 0, 0, 0)).ToString("MM/dd/yyyy");
                    SearchEndDate.Text = resultDate.ToString("MM/dd/yyyy");

                    SearchParameter prms = new SearchParameter();

                    prms.TransTypeList = "310,312,314,326";
                    prms.SearchBeginDate = SearchBeginDate.Text;
                    prms.SearchEndDate = SearchEndDate.Text;
                    prms.PaymentMethod = "CC";
                    prms.AutoReviewID = long.Parse(date);

                    this.SearchParameters = prms;
                }
                else
                {
                    SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                    SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
                }
            }
            else
            {
                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            }

            if (CommonUtility.Util.if_s(Request.QueryString["CustomerID"]) != "")
            {
                CustomerID.Text = Request.QueryString["CustomerID"].Trim();
                ((SearchParameter)this.SearchParameters).CustomerID = Request.QueryString["CustomerID"].Trim();
            }

            if (CommonUtility.Util.if_s(Request.QueryString["StatusID"]) != "")
            {
                StatusID.SelectedValue = Request.QueryString["StatusID"];
                ((SearchParameter)this.SearchParameters).StatusID = Request.QueryString["StatusID"].Trim();
            }

            SearchParameter sp = (SearchParameter)this.SearchParameters;

            if (sp != null)
            {
                ListHandler.ListFindItem(PaymentMethod, sp.PaymentMethod);

                if (sp.PaymentMethod == "ACH")
                {
                    LookupHandler.LoadACHStatus(StatusID, true, (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn));
                }
                else
                {
                    LookupHandler.LoadCCStatus(StatusID, true);
                    LookupHandler.LoadResponseMessage(ResponseMessage, true);
                }
            }

            if (this.PaymentMethod.SelectedIndex != -1)
                this.SetPanelPaymentType();

            this.Search(true);
        }
    }

    public void SetCustomFields()
    {
        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {

            System.Reflection.PropertyInfo dsp = objType.GetProperty("DisplayMDF" + i.ToString());

            bool bdsp = Convert.ToBoolean(dsp.GetValue(app, null));
            HtmlTableRow pnl = (HtmlTableRow)pnlAdvanceSearch.FindControl("pnlCustomInfo" + i.ToString());
            pnl.Visible = bdsp;

            System.Reflection.PropertyInfo prop = objType.GetProperty("NameMDF" + i.ToString());
            string str = (prop.GetValue(app, null) == null) ? string.Empty : prop.GetValue(app, null).ToString();

            if (!string.IsNullOrEmpty(str))
            {
                Label lbl = (Label)pnlAdvanceSearch.FindControl("lblCustomInfo" + i.ToString());
                lbl.Text = str + ":";
            }
        }
    }
   
    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
            ListHandler.SetListSelectedItemValues(TransTypeList, sp.TransTypeList);
        }
        else
        {
            sp = new SearchParameter();
        }
        
        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            this.SetPanel();

            FormBinding.BindControlsToObject(sp, pnlSearch);

            // get list
            sp.TransTypeList = ListHandler.GetListSelectedItemValues(TransTypeList);

            // save new search params
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);

            if (TransID.Text != string.Empty)
                if (TransID.Text == "0")
                    TransID.Text = string.Empty;
                else
                    prms.Add("@TransID", Convert.ToInt64(TransID.Text));

            if (CustomerID.Text.Trim() != string.Empty)
                prms.Add("@CustomerID", CustomerID.Text);

            if (CustomerName.Text.Trim() != string.Empty)
                prms.Add("@CustomerName", CustomerName.Text);

            if (AccountNumber.Text != string.Empty)
                prms.Add("@AccountNo", AccountNumber.Text);

            if (AccountName.Text != string.Empty)
                prms.Add("@AccountName", AccountName.Text);

            if (ReferenceNumber.Text != string.Empty)
                prms.Add("@RefID", ReferenceNumber.Text);

            if (Amount.Text != string.Empty)
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));

            if (StatusID.SelectedIndex > 0)
                prms.Add("@StatusID", StatusID.SelectedItem.Value);

            if (AccountNoLastFour.Text != string.Empty)
                prms.Add("@AccountNoLastFour", AccountNoLastFour.Text);

            

            //if (CustomInfo1.Text != string.Empty)
            //    prms.Add("@CustomInfo1", CustomInfo1.Text);

            //if (CustomInfo2.Text != string.Empty)
            //    prms.Add("@CustomInfo2", CustomInfo2.Text);

            //if (CustomInfo3.Text != string.Empty)
            //    prms.Add("@CustomInfo3", CustomInfo3.Text);

            /* mdf */
            for (int i = 1; i < 21; i++)
            {
                TextBox txt = (TextBox)pnlSearch.FindControl("CustomInfo" + i.ToString());

                if (txt.Text != string.Empty)
                    prms.Add("@CustomInfo" + i.ToString(), txt.Text);
            }

            if (RecurID.Text != string.Empty)
                prms.Add("@RecurringPaymentID", RecurID.Text);

            if (CreditID.Text != string.Empty)
                prms.Add("@CreditID", CreditID.Text);


            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            prms.Add("@CurrentPage", 1);
            prms.Add("@TransTypeList", ListHandler.GetListSelectedItemValues(TransTypeList));

            if(pnlCard.Visible)
                prms.Add("@CardTypeList", ListHandler.GetListSelectedItemValues(CardTypeList));

            if (UserCreated.SelectedIndex != 0)
                prms.Add("@UserCreated", UserCreated.SelectedItem.Value);

            if (Currency.SelectedIndex > 0)
                prms.Add("@Currency", Currency.SelectedItem.Value);

            prms.Add("@RecurOnly", this.chkRecurOnly.Checked);
            prms.Add("@SortOrder", "DateCreated");

            switch (this.PaymentMethod.SelectedItem.Value)
            {
                case "ACH":
                    if (NextProcessDate.Text.Trim() != string.Empty)
                        prms.Add("@NextProcessDate", NextProcessDate.Text);


                    //prms.Add("@TransTypeList", "27,37,28,38,22,32");

                    this.LoadSales(prms);
                    //this.LoadCredits(prms);
                    break;

                case "CC":
                case "PayPal":

                    if (AuthCode.Text != string.Empty)
                        prms.Add("@AuthCode", AuthCode.Text);

                    if (ClerkID.Text != string.Empty)
                        prms.Add("@ClerkID", ClerkID.Text);

                    //Modified code by Ashessh for PXP-8911
                    if (!string.IsNullOrWhiteSpace(this.ResponseCode))
                    {
                        prms.Add("@ResponseCode", this.ResponseCode);
                    }
                    else
                    {
                        if (ResponseMessage.SelectedIndex > 0)
                            prms.Add("@ResponseCode", ResponseMessage.SelectedItem.Value);
                    }

                    prms.Add("@IncludeVoid", sp.ShowVoidTrans);
                    prms.Add("@AutoReviewID", sp.AutoReviewID);

                    //prms.Add("@TransTypeList", ListHandler.GetListSelectedItemValues(TransType));
                    //prms.Add("@TransTypeList", "310,312,314,326");

                    this.LoadCCSales(prms);
                    //this.LoadCCCredits(prms);
                    break;

                
            }
        }
    }
    
    private void LoadSales(Hashtable prms)
    {
        grdACHSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void LoadCCSales(Hashtable prms)
    {
        grdCCSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

        grdACHSales.ClearGrid();
        grdCCSales.ClearGrid();

        this.ResponseCode = "";

        this.SetPanel();
        this.SetPanelPaymentType();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateSearch())
        {
            this.SearchParameters = new SearchParameter();
            this.Search(false);
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    private void SetPanel()
    {
        lblNextProcessDate.Visible = PaymentMethod.SelectedItem.Value == "ACH";
        NextProcessDate.Visible = PaymentMethod.SelectedItem.Value == "ACH";
        imgNextProcessDate.Visible = PaymentMethod.SelectedItem.Value == "ACH";

        lblClerkID.Visible = PaymentMethod.SelectedItem.Value == "CC";
        ClerkID.Visible = PaymentMethod.SelectedItem.Value == "CC";

        switch (this.PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                MultiView1.SetActiveView(vwCC);
                grdCCSales.GridTitle = "Credit Card History";
                break;

            case "ACH":
                MultiView1.SetActiveView(vwACH);
                break;

            case "PayPal":
                MultiView1.SetActiveView(vwCC);
                grdCCSales.GridTitle = "PayPal History"; 
                break;
        }
    }

    private void SetPanelPaymentType()
    {
        pnlCard.Visible = false;
        switch (this.PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                pnlCard.Visible = true;
                LookupHandler.LoadCCStatus(StatusID, true);
                LookupHandler.LoadCCTransTypeIDs(TransTypeList);
                LookupHandler.LoadCCCardTypeIDs(CardTypeList);
                //Added code by Ashessh for PXP-8911
                trResponseMsg.Visible = true;
                LookupHandler.LoadResponseMessage(ResponseMessage, true);
                break;

            case "ACH":
                trResponseMsg.Visible = false;
                LookupHandler.LoadACHStatus(StatusID, true, (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn));
                LookupHandler.LoadACHTransTypeIDs(TransTypeList);
                break;

            case "PayPal":
                trResponseMsg.Visible = false;
                LookupHandler.LoadCCStatus(StatusID, true);
                LookupHandler.LoadPayPalTransTypeIDs(TransTypeList);
                break;
        }
    }

    private bool ValidateSearch()
    {
        //check to see if user entered from date
        DateTime fromDate;
        DateTime toDate;

        if (!string.IsNullOrWhiteSpace(this.SearchBeginDate.Text) && DateTime.TryParse(SearchBeginDate.Text, out fromDate))
        {
            //a valid begin search date was provided, now check if the end date was specified correctly
            if (!DateTime.TryParse(this.SearchEndDate.Text, out toDate))
            {
                //invalid search end date was supplied or user did not enter end date
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = "End Date must be provided";

                return false;
            }

            //check to see if the date range is within 90 days
            TimeSpan ts = toDate.Subtract(fromDate);

            if (ts.Days > 90)
            {
                //if the diff is greater than 90 days, then we have an error
                this.lblNote.Style.Add("font-weight", "bold");

                return false;
            }

            //obviously the begin date can;t be later than the end date so we'll check for it
            if (fromDate.CompareTo(toDate) > 0)
            {
                //begin date is greater than end date
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = "The begin date cannot be greater than the end date";
                return false;
            }
        }

        return true;
    }

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.SetPanel();
        this.SetPanelPaymentType();
        this.Search(false);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
