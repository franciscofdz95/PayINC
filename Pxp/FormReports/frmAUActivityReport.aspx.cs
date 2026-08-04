using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using pxp.Classes;

namespace pxp.FormReports
{
    public partial class frmAUActivityReport : frmBaseSearch
    {      

        protected void Page_Load(object sender, EventArgs e)
        {
            this.m_Prms = this.m_Prms ?? new Hashtable();

            bool isValid = FormHandler.getPageAccess("~/frmPostCredit.aspx");
            bool isVoid = FormHandler.getPageAccess("~/frmVoidTransaction.aspx");

            grdCCSales.GridTitle = "Credit Card History";
            grdCCSales.DataSourceSelectCountMethod = "GetAUReportActivityCount";
            grdCCSales.DataSourceSelectMethod = "GetAUReportActivityPaging";
            grdCCSales.AccessPostsale = FormHandler.getPageAccess("~/frmPostSale.aspx");
            grdCCSales.AccessPostCredit = isValid;
            grdCCSales.VoidTransaction = isVoid;

            grdCCSales.PostBackURL = "~/FormReports/frmAUActivityReport.aspx";

            if (!this.IsPostBack)
            {
                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

                if (this.SearchParameters != null)
                {
                    SearchParameter app = (SearchParameter)this.SearchParameters;
                    FormBinding.BindObjectToControls(app, pnlSearch);

                    this.Search(true);
                }
                else
                {
                    this.btnReset_Click(null, null);

                    // default to 30 days on first load.
                    DateRange.SelectedValue = "0";
                    this.ddlTimeFrame_SelectedIndexChanged(null, null);
                }
            }
        }

        protected void ods_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (this.m_Prms == null)
            {
                e.Cancel = true;
            }
            else
            {
                e.InputParameters[0] = this.m_Prms;
            }
        }
        
        protected void ddlTimeFrame_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (DateRange.SelectedValue)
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

                default:
                    // month to date
                    SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                    SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
                    break;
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
            if (string.IsNullOrWhiteSpace(SearchBeginDate.Text))
            {
                WucMessage1.AddMessageError("Beginning Trans Date Required");
            }
            else if (string.IsNullOrWhiteSpace(SearchEndDate.Text))
            {
                WucMessage1.AddMessageError("Ending Trans Date Required");
            }
            else
            {
                this.Search(false);
            }
        }

        public override void Search(bool IsOnLoad)
        {

            if (IsOnLoad && this.SearchParameters != null)
            {
                SearchParameter app = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(app, pnlSearch);
            }


            if (this.m_Prms != null)
            {

                if (!m_Prms.ContainsKey("@PageSize"))
                    m_Prms.Add("@PageSize", this.PageSize);
                else
                    m_Prms["@PageSize"] = this.PageSize;

                if (!m_Prms.ContainsKey("@CurrentPage"))
                    m_Prms.Add("@CurrentPage", this.CurrentPage);
                else
                    m_Prms["@CurrentPage"] = this.CurrentPage;

                if (!m_Prms.ContainsKey("@SortOrder"))
                    m_Prms.Add("@SortOrder", "DateCreated");
                else
                    m_Prms["@SortOrder"] = this.SortOrder;

                m_Prms["@SortDirection"] = SqlUtil.ConvertSortDirectionToSql(this.SortDirectionSearch);

                m_Prms["@MerchantID"] = Convert.ToInt32(UserSessions.CurrentMerchant.ID);


                m_Prms["@BeginPostedDate"] = SearchBeginDate.Text;
                m_Prms["@EndPostedDate"] = SearchEndDate.Text;

                pnlResults.Visible = true;

            }
            else
            {
                pnlResults.Visible = false;
            }

           
            grdCCSales.SetDataSource(m_Prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
            
            this.RefreshLabels();

            SearchParameter app1 = new SearchParameter();
            FormBinding.BindControlsToObject(app1, pnlSearch);
            this.SearchParameters = app1;


        }

        private void RefreshLabels()
        {
            DataView dv = DataGridPaging.GetAUReportActivityStats(this.m_Prms, this.PageSize, this.CurrentPage, "AUActivityReport");

            if (dv != null && dv.Table != null)
            {
                DataTable dt = dv.ToTable();

                if (dt != null && dt.Rows.Count > 0)
                {
                    int updated_record_count = Convert.ToInt32(dt.Rows[0]["AUTransCount"]);
                    decimal updated_record_amount = Convert.ToDecimal(dt.Rows[0]["AUTransAmount"]);

                    int total_record_count = Convert.ToInt32(dt.Rows[0]["TransCount"]);
                    decimal total_record_amount = Convert.ToDecimal(dt.Rows[0]["TransAmount"]);

                    decimal display_count_percent = 0;
                    decimal display_amount_percent = 0;

                    if (total_record_count != 0)
                    {
                        display_count_percent = (Convert.ToDecimal(updated_record_count) / Convert.ToDecimal(total_record_count)) * 100;
                    }

                    if (total_record_amount != 0)
                    {
                        display_amount_percent = (Convert.ToDecimal(updated_record_amount) / Convert.ToDecimal(total_record_amount)) * 100;
                    }

                    lblTotalTokenUpdates.Text = Convert.ToInt32(dt.Rows[0]["UpdateCount"]).ToString();

                    lblCountRecovered.Text = string.Format("{0} ({1:f2}%)", updated_record_count, display_count_percent);

                    lblAmountRecovered.Text = string.Format("{0:C} ({1:f2}%)", updated_record_amount, display_amount_percent);
                    
                }
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            DateRange.SelectedIndex = 0;
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            pnlResults.Visible = false;
        }

        protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.PageSize = CommonUtility.Util.if_i(cboPageSize.SelectedValue, 0);
            this.CurrentPage = 1;
            this.Search(false);
        }


    }
}