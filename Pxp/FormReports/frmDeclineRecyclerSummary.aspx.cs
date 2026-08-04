using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data;
using PaymentXP.DataObjects;

namespace pxp.FormReports
{
    public partial class frmDeclineRecyclerSummary : frmBaseSearch
    {
        private string ViewStateStartDate
        {
            get
            {
                if (ViewState["sd"] != null)
                    return ViewState["sd"].ToString();
                else
                    return string.Empty;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    ViewState["sd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
                }
                else
                {
                    if (!DataLayer.IsDate(value))
                        ViewState["sd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                    else
                        ViewState["sd"] = value;
                }
            }
        }

        private string ViewStateEndDate
        {
            get
            {
                if (ViewState["rd"] != null)
                    return ViewState["rd"].ToString();
                else
                    return string.Empty;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    ViewState["rd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
                }
                else
                {
                    if (!DataLayer.IsDate(value))
                        ViewState["rd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                    else
                        ViewState["rd"] = value;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
            //((HyperLink)this.Master.FindControl("lnkBatchSummary")).CssClass = "active";
            this.Master.SetActiveMenu(WebEnums.eMenu.R_DeclineRecyclerSummary);
            ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

            this.Form.DefaultButton = this.btnSearch.UniqueID;
            if (!this.IsPostBack)
            {
                LookupHandler.LoadCreditCardAndACHPaymentMethods(PaymentMethod);

                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

                if (Request["BeginDate"] != null && Request["EndDate"] != null)
                {
                    this.SearchParameters = new SearchParameter();
                    SearchBeginDate.Text = Convert.ToDateTime(Request["BeginDate"]).ToShortDateString();
                    SearchEndDate.Text = Convert.ToDateTime(Request["EndDate"]).ToShortDateString();
                    this.Search(false);
                }
                else
                {
                    this.SearchParameters = null;
                    this.Search(true);
                }
            }
        }

        public override void Search(bool IsOnLoad)
        {
            SearchParameter sp;

            grd.DataSource = null; //reset binding
            grd.DataBind();

            //Populate search fields
            if (IsOnLoad && this.SearchParameters != null)
            {
                sp = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(sp, pnlSearch);

            }

            //hash table is use to store parameters which will be passed to the stored procedure

            Hashtable prms = new Hashtable();
            if (this.SearchParameters != null)
            {
                DateTime dtSearchBeginDate = DateTime.MinValue;
                DateTime.TryParse(SearchBeginDate.Text.Trim(), out dtSearchBeginDate);

                DateTime dtSearchEndDate = DateTime.MinValue;
                DateTime.TryParse(SearchEndDate.Text.Trim(), out dtSearchEndDate);

                if (dtSearchBeginDate == null || dtSearchBeginDate == DateTime.MinValue)
                {
                    WucMessage1.AddMessageError("This date range is invalid. Please select a valid date range.");
                    return;
                }

                if (dtSearchEndDate == null || dtSearchEndDate == DateTime.MinValue)
                {
                    WucMessage1.AddMessageError("This date range is invalid. Please select a valid date range.");
                    return;
                }

                if (dtSearchBeginDate.CompareTo(dtSearchEndDate) == 1)
                {
                    WucMessage1.AddMessageError("This date range is invalid. Please select a valid date range.");
                    return;
                }

                sp = new SearchParameter();
                FormBinding.BindControlsToObject(sp, pnlSearch);
                this.SearchParameters = sp;

                prms.Add("@StartDate", SearchBeginDate.Text.Trim());
                prms.Add("@EndDate", SearchEndDate.Text.Trim());
                prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

                int merchantID = int.Parse(UserSessions.CurrentMerchant.ID);
                DateTime startDate = DateTime.Parse(SearchBeginDate.Text.Trim());
                DateTime endDate = DateTime.Parse(SearchEndDate.Text.Trim());

                DataTable dt = null;

                if (this.PaymentMethod.SelectedItem.Value == "ACH")
                {
                    dt = PaymentXP.DataObjects.DataAchMerchant.GetDeclineRecyclerReport(merchantID, startDate, endDate);
                }
                else
                {
                    dt = PaymentXP.DataObjects.DataBillRetry.GetDeclineRecyclerReport(merchantID, startDate, endDate);
                }
                if (dt != null)
                {
                    grd.DataSource = dt;
                    grd.DataBind();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
            {
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
                return;
            }

            this.ViewStateEndDate = this.SearchEndDate.Text;
            this.ViewStateStartDate = this.SearchBeginDate.Text;

            this.SearchParameters = new SearchParameter();
            this.Search(false);
        }

        private void FormClear()
        {
            FormHandler.ClearAllControls(pnlSearch);
            this.SearchParameters = null;
            grd.DataSource = null;
            grd.DataBind();
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.FormClear();
        }

        protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Search(false);
        }

        protected void ddlTimeFrame_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DropDownList ddl = ddlSelectExportFormat;

            switch (ddl.SelectedValue.Trim().ToLower())
            {
                case "excel":
                    this.Search(false);
                    FormHandler.Export2Excel("RecurringActivitySummary.xls", grd);
                    break;

                case "csv":
                    FormHandler.Export2CSV("RecurringActivitySummary.cvs", grd);
                    this.Search(false);
                    break;

                case "tab":

                    FormHandler.Export2Tab("RecurringActivitySummary.txt", grd);
                    this.Search(false);
                    break;

                case "pdf":
                    FormHandler.ExportToPDF(grd, true, "RecurringActivitySummary", 3);
                    this.Search(false);
                    break;
            }
        }

        protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Search(false);
        }
        
        protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[0].Text == "Approved % (1st attempt)" || e.Row.Cells[0].Text == "Approved % (Multiple Attempts)")
                {
                    e.Row.Cells[1].Text = e.Row.Cells[1].Text + "%";
                }
            }
        }
    }
}