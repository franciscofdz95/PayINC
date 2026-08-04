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

public partial class frmAUSummaryReport : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AccountUpdaterOn)
        {
            this.m_Prms = this.m_Prms ?? new Hashtable();

            this.Master.SetActiveMenu(WebEnums.eMenu.AU_TokenDetails);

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
        else
        {
            Response.Redirect("~/FormHome/frmDesktop.aspx");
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
            WucMessage1.AddMessageError(CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE);
            return;
        }

        this.SearchParameters = null;
        m_Prms.Clear();

        if (string.IsNullOrWhiteSpace(SearchBeginDate.Text))
        {
            WucMessage1.AddMessageError("Beginning Updated Date Required");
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

        pnlResults.Visible = true;
        pnlNoRecords.Visible = false;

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

            if (TokenID.Text.Trim() != string.Empty)
                m_Prms["@PaymentTokenID"] = TokenID.Text;

            if (CardTokenID.Text.Trim() != string.Empty)
                m_Prms["@CardNumber"] = CardTokenID.Text;

        }
        //else
        //{
        //    pnlResults.Visible = false;
        //}


        grdSummary.SetDataSource(m_Prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));

        this.RefreshLabels();

        SearchParameter app1 = new SearchParameter();
        FormBinding.BindControlsToObject(app1, pnlSearch);
        this.SearchParameters = app1;
    }

    private void RefreshLabels()
    {
        DataView dv = DataGridPaging.GetAUSummaryPagingStats(this.m_Prms, this.PageSize, this.CurrentPage, "AUActivityReport");

        lblTotalTokenUpdates.Text = "0";
        lblTotalFundsRecovered.Text = "$0.00";
        lblCountRecovered.Text = "0";

        lblAmountRecovered.Text = "$0.00";

        if (dv != null && dv.Table != null)
        {
            DataTable dt = dv.ToTable();

            if (dt != null && dt.Rows.Count > 0)
            {
                int TotalAccountsUpdated = Convert.ToInt32(dt.Rows[0]["TotalAccountsUpdated"]);
                decimal AverageRecoveryPerupdate = Convert.ToDecimal(dt.Rows[0]["AverageRecoveryPerupdate"]);

                int TotalTransactionsRecovered = Convert.ToInt32(dt.Rows[0]["TotalTransactionsRecovered"]);
                decimal TotalFundsRecovered = Convert.ToDecimal(dt.Rows[0]["TotalFundsRecovered"]);

                lblTotalTokenUpdates.Text = Convert.ToInt32(TotalAccountsUpdated).ToString();

                lblTotalFundsRecovered.Text = string.Format("{0:c2}", TotalFundsRecovered);

                lblCountRecovered.Text = Convert.ToInt32(TotalTransactionsRecovered).ToString();

                lblAmountRecovered.Text = string.Format("{0:C2}", AverageRecoveryPerupdate);

            }
        }

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.SearchParameters = null;
        m_Prms.Clear();
        FormHandler.ClearAllControls(pnlSearch);
        DateRange.SelectedIndex = 0;
        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");


        pnlNoRecords.Visible = true;
        pnlResults.Visible = false;
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.PageSize = CommonUtility.Util.if_i(cboPageSize.SelectedValue, 0);
        this.CurrentPage = 1;
        this.Search(false);
    }

}