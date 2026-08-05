using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.Facade;
using Infragistics.UltraChart.Resources.Appearance;
using Infragistics.UltraChart.Shared.Styles;

public partial class frmMonthlyThresholdSummary : frmBaseSearch
{

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        TabControl.InstantiateTemplates();
        EnsureChildControls();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "Threshold Summary";

        UltraChart1.ResetDeploymentScenario();
        UltraChart1.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart1.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart1);

        UltraChart2.ResetDeploymentScenario();
        UltraChart2.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart2.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart2);


        if (!IsPostBack)
        {
            LoadDate();
            if (Request.QueryString["rd"] != null)
                this.ViewStateReportDate = Request.QueryString["rd"];

            this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
        this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    private void LoadMonthlyThresholdDetail(string SettlePlatformMID, string rd)
    {
        DateTime reportDate = DataLayer.Field2Date(rd);
        Hashtable prms = new Hashtable();

        DateTime dt = Convert.ToDateTime(rd);

        if (dt.Month == DateTime.Today.Month && dt.Year == DateTime.Today.Year)
            dt = DateTime.Today;
        else
            dt = dt.AddMonths(1).AddDays(-1);

        prms.Add("@Date", dt);
        prms.Add("@MerchantID", SettlePlatformMID);

        DataSet ds = DataCCBatchDeposits.GetMonthlyThresholdSummary(prms);
        GridView1.DataSource = ds.Tables[0];
        GridView1.DataBind();

        GridView2.DataSource = ds.Tables[1];
        GridView2.DataBind();

        ChangeDatatableColumnData(ds.Tables[0]);
        ChangeDatatableColumnData(ds.Tables[1]);

        UltraChart1.DataSource = ds.Tables[0];
        UltraChart1.Data.SwapRowsAndColumns = true;
        UltraChart1.Data.RowLabelsColumn = 6;
        UltraChart1.Data.UseRowLabelsColumn = true;
        UltraChart1.DataBind();

        for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
        {
            if (i != 2)
                UltraChart1.Data.IncludeColumn(i, false);
        }

        UltraChart2.DataSource = ds.Tables[1];
        UltraChart2.Data.SwapRowsAndColumns = true;
        UltraChart2.DataBind();

        for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
        {
            if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4)
                UltraChart2.Data.IncludeColumn(i, false);
        }

        LineAppearance item = new LineAppearance();
        item.Thickness = 4;
        //item.IconAppearance.Icon = SymbolIcon.Square;
        //item.IconAppearance.IconSize = SymbolIconSize.Auto;
        UltraChart1.LineChart.LineAppearances.Add(item);
        UltraChart2.LineChart.LineAppearances.Add(item);

        pnlMonthlyThresholdDay.Visible = (GridView1.Rows.Count > 0);
        pnlNoRecords.Visible = (GridView1.Rows.Count == 0);

        pnlGraphs.Visible = (GridView2.Rows.Count > 0);
        Panel2.Visible = (GridView2.Rows.Count == 0);
    }

    private void ChangeDatatableColumnData(DataTable dataTable)
    {
        DataRow dr = null;

        for (int m = 0; m < dataTable.Rows.Count; m++)
        {
            dr = dataTable.Rows[m];
            dr["Period"] = DataLayer.Field2Date("1 - " + dr["Period"].ToString()).ToString("MMM-yy");

            if (dataTable.Columns.Contains("Visa"))
                dr["Visa"] = Convert.ToDecimal(dr["Visa"]) * 100;

            if (dataTable.Columns.Contains("MC"))
                dr["MC"] = Convert.ToDecimal(dr["MC"]) * 100;

            if (dataTable.Columns.Contains("Discover"))
                dr["Discover"] = Convert.ToDecimal(dr["Discover"]) * 100;
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                //Label lbMID = (Label)e.Row.FindControl("lblMID");

                //if (lbMID != null)
                //{
                //    string orig_mid = lbMID.Text;

                //    Literal mylit2 = new Literal();
                //    mylit2.Text = orig_mid;
                //    lbMID.Controls.Add(mylit2);

                //    Label myl2 = new Label();
                //    myl2.Text = UserSessions.CurrentMerchant.BusinessDBAName;
                //    lbMID.Controls.Add(myl2);
                //}


                break;

            case DataControlRowType.Footer:

                break;

            default:

                break;
        }
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "Amount":
                if (GridView1 != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    //lblDate.Text = grdRow.Cells[1].Text;
                    //lblPDate.Text = grdRow.Cells[2].Text;
                    //lblReqType.Text = grdRow.Cells[4].Text;
                    //lblCardType.Text = grdRow.Cells[5].Text;
                    //lblCardNumber.Text = GridView1.DataKeys[grdRow.RowIndex].Values["CardNo"].ToString();
                    //lblAmount.Text = ((LinkButton)e.CommandSource).Text;
                }
                break;
            default:
                break;
        }
    }

    private string ViewStateMerchant
    {
        get
        {
            if (Session[this.Page.ToString() + "_merchant"] != null)
                return Session[this.Page.ToString() + "_merchant"].ToString();
            else
                return UserSessions.CurrentMerchant.SettlePlatformMid;
        }
    }

    private string ViewStateReportDate
    {
        get
        {
            if (ViewState["rd"] != null)
                return ViewState["rd"].ToString();
            else return string.Empty;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["rd"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["rd"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["rd"] = value;
            }
        }
    }

    private string GetMonthString(int month)
    {
        switch (month)
        {
            case 1: return "January";
            case 2: return "February";
            case 3: return "March";
            case 4: return "April";
            case 5: return "May";
            case 6: return "June";
            case 7: return "July";
            case 8: return "August";
            case 9: return "September";
            case 10: return "October";
            case 11: return "November";
            case 12: return "December";
            default: return "Unknown";
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Volume Monthly Thresholds from " + ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView1);
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Chargeback Monthly Thresholds from " + ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView2);
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    private int ConvertSortDirectionToSql(SortDirection direction)
    {
        int newSortDirection;

        switch (direction)
        {
            case SortDirection.Descending:
                newSortDirection = 1;
                this.SortDirectionSearch = SortDirection.Descending;
                break;

            default:
                newSortDirection = 0;
                this.SortDirectionSearch = SortDirection.Ascending;
                break;
        }

        return newSortDirection;
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridView1.PageIndex = 0;
        this.LoadMonthlyThresholdDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = DateTime.Now.Date.ToString();
        ddpRun.SelectedIndex = 0;
        pnlGraphs.Visible = pnlMonthlyThresholdDay.Visible = false;
        Panel2.Visible = pnlNoRecords.Visible = true;
    }

    private void LoadDate()
    {
        DateTime dt = DateTime.Today.AddDays(-1);

        int i = 1;
        ddpRun.Items.Clear();

        while (i < 13)
        {
            string month = dt.Month.ToString("00");
            string year = dt.Year.ToString();
            ddpRun.Items.Add(new ListItem(month + "/" + year, month + "/" + year));
            dt = dt.AddMonths(-1);
            i++;
        }

        if (!(string.IsNullOrEmpty(ViewStateReportDate)))
        {
            dt = Convert.ToDateTime(ViewStateReportDate);
            ListHandler.ListFindItem(ddpRun, dt.Month.ToString("00") + "/" + dt.Year.ToString());
        }
        else
            ddpRun.SelectedIndex = 0;

        ViewStateReportDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
    }

}