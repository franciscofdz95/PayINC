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

public partial class frmRecurringDetail : frmBaseSearch
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //((HyperLink)this.Master.FindControl("lnkRecurringDetail")).CssClass = "active";
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetActiveMenu(WebEnums.eMenu.R_RecurringDetail);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        bool isValid = FormHandler.getPageAccess("~/frmPostRecurring"); // check if user has access to post recurring page.

        grdACHSales.GridTitle = "ACH Recurring History";
        grdACHSales.DataSourceSelectCountMethod = "GetACHRecurringPagingRowCount";
        grdACHSales.DataSourceSelectMethod = "GetACHRecurringPaging";
        grdACHSales.AccessPostRecurring = isValid;

        grdCCSales.GridTitle = "Credit Card Recurring History";
        grdCCSales.DataSourceSelectCountMethod = "GetCCRecurringPagingRowCount";
        grdCCSales.DataSourceSelectMethod = "GetCCRecurringPaging";
        grdCCSales.AccessPostRecurring = isValid;

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        string type = string.Empty;


        if (!this.IsPostBack)
        {

            if (CommonUtility.Util.if_s(Request["Type"]) != "")
            {
                type = Request["Type"].ToString();
                ListHandler.ListFindItem(PaymentMethod, type);

                //override save parameter
                SearchParameter prms = new SearchParameter();

                //set approved status
                if (type == "CC")
                {
                    prms.StatusID = "0";
                    prms.TransTypeList = "310,312,314,326";
                }
                else
                {
                    prms.TransTypeList = "27,37,28,38,22,32";

                }
                // ListHandler.SetListSelectedItemValues(TransTypeList, prms.TransTypeList);

                prms.SearchBeginDate = Request["StartDate"].ToString();
                prms.SearchEndDate = Request["EndDate"].ToString();
                prms.PaymentMethod = type;
                this.SearchParameters = prms;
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


            LookupHandler.LoadPaymentMethods(PaymentMethod);
            this.Search(true);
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
        }

        this.SetPanel();

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);

            if (TransID.Text != string.Empty)
                if (TransID.Text == "0")
                    TransID.Text = string.Empty;
                else
                    prms.Add("@Recur_ID", Convert.ToInt64(TransID.Text));

            if (CustomerID.Text.Trim() != string.Empty)
                prms.Add("@CustomerID", CustomerID.Text);

            if (CustomerName.Text.Trim() != string.Empty)
                prms.Add("@CustomerName", CustomerName.Text);

            if (AccountNumber.Text != string.Empty)
                prms.Add("@AccountNo", AccountNumber.Text);

            if (AccountName.Text != string.Empty)
                prms.Add("@AccountName", AccountName.Text);

            if (Amount.Text != string.Empty)
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));

            if (ddlEnabled.SelectedValue != "")
            {
                prms.Add("@IsEnabled", Convert.ToInt32(ddlEnabled.SelectedValue));
            }


            //if (SchedulDate.Text != string.Empty)
            //    prms.Add("@Schedule_Date", SchedulDate.Text);

            if (AccountNoLastFour.Text != string.Empty)
                prms.Add("@AccountNoLastFour", AccountNoLastFour.Text);

            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            switch (this.PaymentMethod.SelectedItem.Value)
            {
                case "ACH":
                    prms.Add("@TransTypeList", "22,32,27,37,28,38");

                    //Save search fields in session variable
                    if (ReferenceNumber.Text != string.Empty)
                        prms.Add("@RefID", ReferenceNumber.Text);

                    prms.Add("@DatePeriod", this.ddlDatePeriod.SelectedItem.Value);

                    this.LoadSales(prms);

                    break;

                case "CC":

                    prms.Add("@DatePeriod", this.ddlDatePeriod.SelectedItem.Value);
                    this.LoadCCSales(prms);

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

    //private void LoadCredits(Hashtable prms)
    //{
    //    Hashtable prms2 = (Hashtable)prms.Clone();
    //    prms2["@TransTypeList"] = "22,32";
    //    grdACHCredit.SetDataSource(prms2, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    //}

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

        //IsEnabled.Checked = true;
        ddlEnabled.SelectedValue = "";

        grdACHSales.ClearGrid();
        grdCCSales.ClearGrid();

        this.SetPanel();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return;
        }

        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (ddlDateRange.SelectedValue)
        {
            case "1":
                // last 30 days
                SearchBeginDate.Text = DateTime.Now.AddDays(-30).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "2":
                // last 60 days
                SearchBeginDate.Text = DateTime.Now.AddDays(-60).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();

                break;

            case "3":
                // last 90 days
                SearchBeginDate.Text = DateTime.Now.AddDays(-90).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "4":
                // last month
                DateTime dtLastMonth = DateTime.Now.AddMonths(-1);
                SearchBeginDate.Text = new DateTime(dtLastMonth.Year, dtLastMonth.Month, 1).ToShortDateString();
                SearchEndDate.Text = new DateTime(dtLastMonth.Year, dtLastMonth.Month, DateTime.Now.AddDays(DateTime.Now.Day * -1).Day).ToShortDateString();
                break;

            case "5":
                // month to date
                SearchBeginDate.Text = DateTime.Now.AddDays((DateTime.Now.Day * -1) + 1).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "6":
                // from beginning
                SearchBeginDate.Text = UserSessions.CurrentMerchant.DateCreated.ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;
        }
    }

    private void SetPanel()
    {
        switch (this.PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                MultiView1.SetActiveView(vwCC);
                break;
            case "ACH":
                MultiView1.SetActiveView(vwACH);
                break;
        }
    }

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.SetPanel();
        this.Search(false);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
