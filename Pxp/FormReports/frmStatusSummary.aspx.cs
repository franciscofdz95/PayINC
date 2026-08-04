using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;

public partial class frmStatusSummary : frmBaseSearch
{
    internal enum StatusDetailGrid
    {
        NONE = 0,
        ISSUER_DECLINE = 1,
        FXP_DECLINE = 2,
        FXP_REVIEW = 3
    }

    private string StartDate
    {
        get
        {
            if (ViewState["StartDate"] != null)
                return ViewState["StartDate"].ToString();
            else
                return string.Empty;
        }
        set
        {
            ViewState["StartDate"] = value;
        }
    }

    private string EndDate
    {
        get
        {
            if (ViewState["EndDate"] != null)
                return ViewState["EndDate"].ToString();
            else
                return string.Empty;
        }
        set
        {
            ViewState["EndDate"] = value;
        }
    }

    private StatusDetailGrid CurrentDetailGrid
    {
        get
        {
            if (ViewState["CurrentDetailGrid"] != null)
                return (StatusDetailGrid)ViewState["CurrentDetailGrid"];
            else
                return StatusDetailGrid.NONE;
        }
        set
        {
            ViewState["CurrentDetailGrid"] = value;
        }
    }

    private string CurrentDetailGridStatus
    {
        get
        {
            if (ViewState["CurrentDetailGridStatus"] != null)
                return (string)ViewState["CurrentDetailGridStatus"];
            else
                return "";
        }
        set
        {
            ViewState["CurrentDetailGridStatus"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        if (Request["x"] == "1")
        {
            this.Master.SetActiveMenu(WebEnums.eMenu.FXP_StatusSummary);
        }
        else
            this.Master.SetActiveMenu(WebEnums.eMenu.R_StatusSummary);

        ucCount.ResetDeploymentScenario();
        ucCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        ucCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.ucCount);

        ucAmount.ResetDeploymentScenario();
        ucAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        ucAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.ucAmount);

        rptCount.ResetDeploymentScenario();
        rptCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptCount);

        rptAmount.ResetDeploymentScenario();
        rptAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptAmount);

        if (!IsPostBack)
        {
            LookupHandler.LoadPaymentMethods(PaymentMethod);
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            Search(true);
        }
        else
            Search(false);

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.SearchParameters = null;
        Search(false);
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;
        Hashtable prms = new Hashtable();

        //Populate search fields
        if (IsOnLoad && SearchParameters != null)
        {
            sp = (SearchParameter)SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
        }
        else
        {
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            SearchParameters = sp;
        }

        StartDate = SearchBeginDate.Text;
        EndDate = SearchEndDate.Text;

        prms.Add("@BeginDate", SearchBeginDate.Text + " 00:00:00");
        prms.Add("@EndDate", SearchEndDate.Text + " 23:59:59");
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        if (PaymentMethod.SelectedValue == "CC")
            prms.Add("@FraudXPOn", UserSessions.CurrentMerchant.FraudXPOn);
        else if (PaymentMethod.SelectedValue == "ACH")
            prms.Add("@ACHGuardOn", UserSessions.CurrentMerchant.ACHGuardOn);

        BindStatusSummaryGrid(prms);

    }

    private void BindStatusSummaryGrid(Hashtable prms)
    {
        DataSet summary = null;

        if (PaymentMethod.SelectedValue == "CC")
        {
            summary = DataGridPaging.GetTransactionStatus(prms);

            if (summary.Tables.Count > 0)
            {
                grdStatusSummary.DataSource = summary.Tables[0];
                grdStatusSummary.DataBind();

                if (summary.Tables.Count > 1)
                {
                    ucCount.DataSource = summary.Tables[1];
                    ucCount.DataBind();
                }

                if (summary.Tables.Count > 2)
                {
                    ucAmount.DataSource = summary.Tables[2];
                    ucAmount.DataBind();
                }

            }
            else
            {
                grdStatusSummary.DataSource = null;
                grdStatusSummary.DataBind();
            }
        }
        else if (PaymentMethod.SelectedValue == "ACH")
        {
            summary = DataGridPaging.GetACHTransactionStatus(prms);

            if (summary.Tables.Count > 0)
            {
                grdStatusSummary.DataSource = summary.Tables[0];
                grdStatusSummary.DataBind();

                if (summary.Tables.Count > 1)
                {
                    ucCount.DataSource = summary.Tables[1];
                    ucCount.DataBind();
                }

                if (summary.Tables.Count > 2)
                {
                    ucAmount.DataSource = summary.Tables[2];
                    ucAmount.DataBind();
                }

            }
            else
            {
                grdStatusSummary.DataSource = null;
                grdStatusSummary.DataBind();
            }
        }

        pnlRecords.Visible = grdStatusSummary.Rows.Count > 0;
        pnlNoRecords.Visible = grdStatusSummary.Rows.Count == 0;
        pnlIssuerDeclined.Visible = false;
        pnlBarGraphs.Visible = false;
        pnlGraphs.Visible = grdStatusSummary.Rows.Count > 0;

    }

    private void BindIssuerDeclineGrid(string statusid)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@BeginDate", StartDate + " 00:00:00");
        prms.Add("@EndDate", EndDate + " 23:59:59");
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@SortOrder", SortOrder);
        prms.Add("@SortDirection", ConvertSortDirectionToSql(SortDirectionSearch));

        DataSet summary = new DataSet();

        if (PaymentMethod.SelectedValue == "CC")
        {
            summary = DataGridPaging.GetIssuerDeclineTransactions(prms);

            lblStatusDetail.Text = "Issuer Declined";
            lblStatusDescription.Text = "These transactions have been declined by the cardholder's issuing bank.";
        }
        else if (PaymentMethod.SelectedValue == "ACH")
        {
            prms.Add("@statusid", statusid);
            summary = DataGridPaging.GetIssuerDeclineACHTransactions(prms);

            if (statusid == "9" || statusid == "11")
            {
                lblStatusDetail.Text = "ACH Returns";
                lblStatusDescription.Text = "These transactions have been returned when submitted for settlement";
            }
            else if (statusid == "10")
            {
                lblStatusDetail.Text = "ACH Corrections";
                lblStatusDescription.Text = "These transactions have been returned for corrections, when submitted for settlement";
            }
        }

        BindGrid(summary);
    }

    private void BindFXPDeclinedGrid()
    {
        Hashtable prms = new Hashtable();

        prms.Add("@BeginDate", StartDate + " 00:00:00");
        prms.Add("@EndDate", EndDate + " 23:59:59");
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@SortOrder", SortOrder);
        prms.Add("@SortDirection", ConvertSortDirectionToSql(SortDirectionSearch));

        DataSet summary = new DataSet();

        if (PaymentMethod.SelectedValue == "CC")
        {
            summary = DataGridPaging.GetFXPDeclineTransactions(prms);

            lblStatusDetail.Text = "Fraud XP Decline";
            lblStatusDescription.Text = "These transactions have been declined by Fraud XP filters. A transaction can trigger multiple filters. The sum of the filter counts may be greater than the number of transactions declined by Fraud XP.";
        }
        else if (PaymentMethod.SelectedValue == "ACH")
        {
            summary = DataGridPaging.GetFXPDeclineACHTransactions(prms);

            lblStatusDetail.Text = "ACH Guard/FXP Decline";
            lblStatusDescription.Text = "These transactions have been review by Fraud XP filters. A transaction can trigger multiple filters. The sum of the filter counts may be greater than the number of transactions reviewed by Fraud XP.";

        }

        BindGrid(summary);

    }

    private void BindFXPReviewGrid()
    {
        Hashtable prms = new Hashtable();

        prms.Add("@BeginDate", StartDate + " 00:00:00");
        prms.Add("@EndDate", EndDate + " 23:59:59");
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@SortOrder", SortOrder);
        prms.Add("@SortDirection", ConvertSortDirectionToSql(SortDirectionSearch));

        DataSet summary = new DataSet();

        if (PaymentMethod.SelectedValue == "CC")
        {
            summary = DataGridPaging.GetFXPReviewTransactions(prms);

            lblStatusDetail.Text = "Fraud XP Review";
            lblStatusDescription.Text = "These transactions have been placed in review by Fraud XP filters. A transaction can trigger multiple filters. The sum of the filter counts may be greater than the number of transactions reviewed by Fraud XP.";
        }
        else if (PaymentMethod.SelectedValue == "ACH")
        {
            summary = DataGridPaging.GetFXPReviewACHTransactions(prms);

            lblStatusDetail.Text = "ACH Guard/FXP Review";
            lblStatusDescription.Text = "These transactions have been review by Fraud XP filters. A transaction can trigger multiple filters. The sum of the filter counts may be greater than the number of transactions reviewed by Fraud XP.";

        }

        BindGrid(summary);

    }

    private void BindGrid(DataSet summary)
    {
        if (summary.Tables.Count > 0)
        {

            grdStatusDetail.DataSource = summary.Tables[0];
            grdStatusDetail.DataBind();

            if (summary.Tables.Count > 1)
            {
                rptCount.DataSource = summary.Tables[1];
                rptCount.DataBind();
            }

            if (summary.Tables.Count > 2)
            {
                rptAmount.DataSource = summary.Tables[2];
                rptAmount.DataBind();
            }

        }
        else
        {
            grdStatusDetail.DataSource = null;
            grdStatusDetail.DataBind();
        }

        pnlIssuerDeclined.Visible = grdStatusDetail.Rows.Count > 0;

        pnlGraphs.Visible = grdStatusDetail.Rows.Count == 0;
        pnlBarGraphs.Visible = grdStatusDetail.Rows.Count > 0;

    }

    protected void grdStatusSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int hitCount = CommonUtility.Util.if_i(e.Row.Cells[1].Text, 0);

            if (PaymentMethod.SelectedValue == "CC")
            {
                if (e.Row.RowIndex > 0 && hitCount > 0)
                {
                    LinkButton btn = e.Row.FindControl("lbtnStatus") as LinkButton;

                    //we'll use the row index to derive the type of status summary. as of now
                    //1 = issuer decline
                    //2 = fraud xp decline
                    //3 = fraud xp review
                    //if the sp that binds the grdStatusSummary grid returns rows out of the above
                    //order then we're going to have a bug where the wrong summary gets displayed
                    //for the link button click. we also store the begin and end date in the
                    //link button argument so that we can get a snapshot of the query params
                    //at the time the grdStatusSummary grid was bounded
                    btn.CommandArgument = e.Row.RowIndex.ToString();
                    btn.Visible = true;
                }
                else
                {
                    Label btn = e.Row.FindControl("lblStatus") as Label;
                    btn.Text = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "StatusID"));
                }
            }
            else if (PaymentMethod.SelectedValue == "ACH")
            {
                int statusid = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "StatusID"), -1);

                if ((statusid != 0 && statusid != 3 && statusid != 4) && hitCount > 0)
                {
                    LinkButton btn = e.Row.FindControl("lbtnStatus") as LinkButton;
                    btn.CommandArgument = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "StatusID"));
                    btn.Text = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "Status"));
                    btn.Visible = true;
                }
                else
                {
                    Label btn1 = e.Row.FindControl("lblStatus") as Label;
                    btn1.Text = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "Status"));
                }
            }

        }
    }

    protected void grdStatusSummary_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
        {
            lnk = (LinkButton)e.CommandSource;
            string grid = lnk.CommandArgument;

            if (PaymentMethod.SelectedValue == "CC")
            {
                switch (grid)
                {
                    case "1": //issuer decline
                        this.CurrentDetailGrid = StatusDetailGrid.ISSUER_DECLINE;
                        BindIssuerDeclineGrid(grid);
                        break;

                    case "2": //fraud xp declined
                        this.CurrentDetailGrid = StatusDetailGrid.FXP_DECLINE;
                        BindFXPDeclinedGrid();
                        break;

                    case "3": //fraud xp reviewed
                        this.CurrentDetailGrid = StatusDetailGrid.FXP_REVIEW;
                        BindFXPReviewGrid();
                        break;

                    default:
                        break;
                }
            }
            else if (PaymentMethod.SelectedValue == "ACH")
            {
                switch (grid)
                {
                    case "9": //issuer decline
                    case "4":
                    case "10":
                    case "11":
                        this.CurrentDetailGrid = StatusDetailGrid.ISSUER_DECLINE;
                        CurrentDetailGridStatus = grid;
                        BindIssuerDeclineGrid(grid);
                        break;

                    case "19": //fraud xp declined
                        this.CurrentDetailGrid = StatusDetailGrid.FXP_DECLINE;
                        BindFXPDeclinedGrid();
                        break;

                    case "33": //fraud xp reviewed
                        this.CurrentDetailGrid = StatusDetailGrid.FXP_REVIEW;
                        BindFXPReviewGrid();
                        break;

                    default:
                        break;
                }
            }

        }
    }

    protected void grdStatusDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (e.SortExpression == SortOrder)
        {
            if (SortDirectionSearch == SortDirection.Ascending)
                SortDirectionSearch = SortDirection.Descending;
            else
                SortDirectionSearch = SortDirection.Ascending;
        }
        else
        {
            SortDirectionSearch = e.SortDirection;
        }

        SortOrder = e.SortExpression;

        if (CurrentDetailGrid == StatusDetailGrid.ISSUER_DECLINE)
        {
            BindIssuerDeclineGrid(CurrentDetailGridStatus);
        }
        else if (CurrentDetailGrid == StatusDetailGrid.FXP_DECLINE)
        {
            BindFXPDeclinedGrid();
        }
        else if (CurrentDetailGrid == StatusDetailGrid.FXP_REVIEW)
        {
            BindFXPReviewGrid();
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        FormHandler.ClearAllControls(pnlSearch);
        PaymentMethod.SelectedIndex = 0;

        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

        grdStatusSummary.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;

        pnlIssuerDeclined.Visible = false;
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

    private int ConvertSortDirectionToSql(SortDirection direction)
    {
        int newSortDirection;

        switch (direction)
        {
            case SortDirection.Descending:
                newSortDirection = 1;
                SortDirectionSearch = SortDirection.Descending;
                break;

            default:
                newSortDirection = 0;
                SortDirectionSearch = SortDirection.Ascending;
                break;
        }

        return newSortDirection;
    }



    protected void grdStatusDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //get search params with response code and from/to date, put it in the hyperlink and we should be done!
            HyperLink lnk = e.Row.FindControl("lnkResponseCode") as HyperLink;

            if (this.CurrentDetailGrid == StatusDetailGrid.ISSUER_DECLINE)
            {
                lnk.Text = DataBinder.Eval(e.Row.DataItem, "ResponseCode").ToString();

                string _StatusID = "19";
                if (PaymentMethod.SelectedValue == "CC")
                {
                    _StatusID = "19";
                }
                else if (PaymentMethod.SelectedValue == "ACH")
                {
                    object achStatusID = DataBinder.Eval(e.Row.DataItem, "ACHStatusID");
                    _StatusID = achStatusID != null ? achStatusID.ToString() : "9";
                }

                lnk.NavigateUrl = string.Format("~/FormReports/frmTransactionDetail.aspx?Type={0}&StartDate={1}&EndDate={2}&ResponseCode={3}&StatusID={4}", PaymentMethod.SelectedValue, StartDate, EndDate, lnk.Text, _StatusID);
            }
            else
            {
                lnk.Visible = false;
                e.Row.Cells[0].Text = DataBinder.Eval(e.Row.DataItem, "ResponseCode").ToString();
            }
        }
    }
}
