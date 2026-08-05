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
using System.Text;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.Facade;

using Infragistics.UltraChart.Resources.Appearance;
using Infragistics.UltraChart.Data.Series;
using Infragistics.UltraChart.Shared.Styles;
using Infragistics.UltraChart.Core.Layers;
using Infragistics.WebUI.UltraWebChart;
using System.Drawing;

public partial class frmAccountSummary : frmBaseSearch
{
    decimal[] Total = new decimal[6];
    int m = 0;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        EnsureChildControls();
        TabControl.InstantiateTemplates();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        rptTransAmount.ResetDeploymentScenario();
        rptTransAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptTransAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransAmount);

        rptTransCount.ResetDeploymentScenario();
        rptTransCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptTransCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransCount);

        rptCardCount.ResetDeploymentScenario();
        rptCardCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptCardCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptCardCount);

        rptCardAmount.ResetDeploymentScenario();
        rptCardAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptCardAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptCardAmount);

        rptDayCount.ResetDeploymentScenario();
        rptDayCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptDayCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptDayCount);

        rptDayAmount.ResetDeploymentScenario();
        rptDayAmount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptDayAmount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptDayAmount);

        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "Account Summary";

        if (!IsPostBack)
        {
            LoadDate();
            if (Request.QueryString["rd"] != null)
                this.ViewStateReportDate = Request.QueryString["rd"];

            this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
        LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateReportDate);
    }

    private void LoadAccountDetail(string SettlePlatformMID, string fromDate)
    {
        Hashtable prms = new Hashtable();

        DateTime dt = Convert.ToDateTime(fromDate);

        if (dt.Month == DateTime.Today.Month && dt.Year == DateTime.Today.Year)
            dt = DateTime.Today;
        else
            dt = dt.AddMonths(1).AddDays(-1);

        prms.Add("@Date", dt);
        prms.Add("@MerchantID", SettlePlatformMID);

        DataSet ds = DataCCBatchDeposits.GetAccountSummaryReport(prms);
        StringBuilder sb = new StringBuilder();
        sb.Append(" TransType NOT LIKE '*[%]'");

        DataView dv = new DataView();

        //Account summary by Transtype 
        if (ds.Tables.Count > 0)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gridview1.DataSource = ds.Tables[0];
                Gridview1.DataBind();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                ChangeDatatableColumns(ds.Tables[1]);

                rptTransAmount.DataSource = ds.Tables[1];
                rptTransAmount.DataBind();
            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                Gridview4.DataSource = ds.Tables[2];
                Gridview4.DataBind();

                dv = ds.Tables[2].DefaultView;
                dv.RowFilter = sb.ToString();

                ChangeDatatableColumns(ds.Tables[2]);

                rptTransCount.DataSource = dv;
                rptTransCount.DataBind();
            }


            //Account summary by Cardtype 

            if (ds.Tables[3].Rows.Count > 0)
            {
                GridView2.DataSource = ds.Tables[3];
                GridView2.DataBind();

                ChangeDatatableColumns(ds.Tables[3]);

                rptCardAmount.DataSource = ds.Tables[3];
                rptCardAmount.DataBind();
            }

            if (ds.Tables[4].Rows.Count > 0)
            {
                Gridview5.DataSource = ds.Tables[4];
                Gridview5.DataBind();

                ChangeDatatableColumns(ds.Tables[4]);

                rptCardCount.DataSource = ds.Tables[4];
                rptCardCount.DataBind();
            }


            //Account summary by Day 

            if (ds.Tables[5].Rows.Count > 0)
            {
                GridView3.DataSource = ds.Tables[5];
                GridView3.DataBind();
            }

            if (ds.Tables.Count > 6 && ds.Tables[6].Rows.Count > 0)
            {
                rptDayAmount.DataSource = ds.Tables[6];
                rptDayAmount.DataBind();
            }

            if (ds.Tables.Count > 7 && ds.Tables[7].Rows.Count > 0)
            {
                rptDayCount.DataSource = ds.Tables[7];
                rptDayCount.DataBind();
            }
        }


        LineAppearance item = new LineAppearance();
        item.Thickness = 4;
        //item.IconAppearance.Icon = SymbolIcon.Square;
        //item.IconAppearance.IconSize = SymbolIconSize.Auto;
        rptDayCount.LineChart.LineAppearances.Add(item);
        rptDayAmount.LineChart.LineAppearances.Add(item);
        rptCardAmount.LineChart.LineAppearances.Add(item);
        rptCardCount.LineChart.LineAppearances.Add(item);

        Hashtable labelRenderers = new Hashtable();
        labelRenderers.Add("CUSTOM", new LabelRenderer());

        rptDayCount.LabelHash = labelRenderers;
        rptDayCount.Legend.FormatString = "<CUSTOM>";

        rptDayAmount.LabelHash = labelRenderers;
        rptDayAmount.Legend.FormatString = "<CUSTOM>";

        pnlTransGraphs.Visible = pnlTransAccount.Visible = (Gridview1.Rows.Count > 0);
        pnlNoRecords1.Visible = (Gridview1.Rows.Count == 0);

        pnlCardGraphs.Visible = pnlCardAccount.Visible = (GridView2.Rows.Count > 0);
        pnlNoRecords2.Visible = (GridView2.Rows.Count == 0);

        pnlDayGraphs.Visible = pnlDayAccount.Visible = (GridView3.Rows.Count > 0);
        pnlNoRecords3.Visible = (GridView3.Rows.Count == 0);
    }

    private void ChangeDatatableColumns(DataTable dataTable)
    {
        for (int m = 1; m < dataTable.Columns.Count; m++)
            dataTable.Columns[m].ColumnName = DataLayer.Field2Date(ViewStateReportDate).AddMonths(m - 6).ToString("MMM-yy");
    }

    class LabelRenderer : Infragistics.UltraChart.Resources.IRenderLabel
    {
        public string ToString(Hashtable Context)
        {
            string label = (string)(Context["ITEM_LABEL"]);

            if (label == "ROW #0")
                return "MTD";
            else if (label == "ROW #1")
                return "Prev Month";
            else
                return "YTD Average";
        }
    }

    protected void Gridview1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                string text = string.Empty;

                for (int m = 1; m < cnt; m++)
                {
                    text = DataLayer.Field2Date(ViewStateReportDate).AddMonths(m - 6).ToString("MMM-yyyy");
                    e.Row.Cells[m].Text = text;
                }

                break;

            case DataControlRowType.DataRow:

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[0].Text.IndexOf('%') != -1)
                    {
                        e.Row.Cells[i].Text = Convert.ToDecimal(CommonUtility.Formatting.CleanExactDecimalString(e.Row.Cells[i].Text)).ToString("#0.00 %");
                        e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0.00 %" || e.Row.Cells[i].Text.IndexOf('-') == -1) ? e.Row.Cells[i].Text : e.Row.Cells[i].Text.Replace("-", "");
                    }
                    else
                        e.Row.Cells[i].Text = Convert.ToDecimal(CommonUtility.Formatting.CleanExactDecimalString(e.Row.Cells[i].Text)).ToString("c");
                    //   e.Row.Cells[i].Text = Convert.ToInt32(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[i].Text)).ToString("N0");
                }

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1 || e.Row.Cells[i].Text.IndexOf('-') != -1)
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                }

                break;

            case DataControlRowType.Footer:

                break;

            default:

                break;
        }
    }

    protected void Gridview4_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                string text = string.Empty;

                for (int m = 1; m < cnt; m++)
                {
                    text = DataLayer.Field2Date(ViewStateReportDate).AddMonths(m - 6).ToString("MMM-yyyy");
                    e.Row.Cells[m].Text = text;
                }

                break;

            case DataControlRowType.DataRow:

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[0].Text.IndexOf('%') != -1)
                    {
                        e.Row.Cells[i].Text = Convert.ToDecimal(CommonUtility.Formatting.CleanExactDecimalString(e.Row.Cells[i].Text)).ToString("#0.00 %");
                        e.Row.Cells[i].Text = (e.Row.Cells[i].Text == "0.00 %" || e.Row.Cells[i].Text.IndexOf('-') == -1) ? e.Row.Cells[i].Text : e.Row.Cells[i].Text.Replace("-", "");
                    }
                    else
                        e.Row.Cells[i].Text = Convert.ToInt32(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[i].Text).Replace(".0000", "")).ToString("N0");
                }

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1 || e.Row.Cells[i].Text.IndexOf('-') != -1)
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                }

                break;

            case DataControlRowType.Footer:

                break;

            default:

                break;
        }
    }

    protected void Gridview2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                //for (m = 0; m < cnt - 1; m++)
                //{ Total[m] = 0.0M; }

                string text = string.Empty;

                for (int m = 1; m < cnt; m++)
                {
                    text = DataLayer.Field2Date(ViewStateReportDate).AddMonths(m - 6).ToString("MMM-yyyy");
                    e.Row.Cells[m].Text = text;
                }

                break;

            case DataControlRowType.DataRow:

                for (m = 1; m < cnt; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }

                    //if (e.Row.RowIndex > 0)
                    //    Total[m - 1] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));
                }

                break;

            case DataControlRowType.Footer:

                //if (cnt > 0)
                //{
                //    e.Row.Cells[0].Text = "Grand Totals:";

                //    for (int j = 1; j < cnt; j++)
                //    {
                //        if (j % 2 != 0)
                //        {
                //            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("N0");
                //        }
                //        else
                //        {
                //            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("c");
                //        }
                //    }
                //}

                break;

            default:

                break;
        }
    }

    protected void Gridview3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                //for (m = 0; m < cnt - 1; m++)
                //{ Total[m] = 0.0M; }

                break;

            case DataControlRowType.DataRow:

                for (m = 1; m < cnt; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }

                    // Total[m - 1] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));
                }

                break;

            case DataControlRowType.Footer:

                //if (cnt > 0)
                //{
                //    e.Row.Cells[0].Text = "Grand Totals:";

                //    for (int j = 1; j < cnt; j++)
                //    {
                //        if (j % 2 != 0 && j != cnt - 2)
                //        {
                //            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("N0");
                //        }
                //        else if (j == cnt - 2)
                //            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("#0.00");
                //        else
                //        {
                //            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j - 1]).ToString("c");
                //        }
                //    }
                //}

                break;
        }
    }

    protected void Gridview1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "Amount":
                if (Gridview1 != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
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

    protected void btnExpExcelAccountsDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "AccountSummary by Transtype from " + ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, Gridview1);
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "AccountSummary by Cardtype from " + ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView2);
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "AccountSummary by Day from " + ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView3);
    }

    protected void btnExpExcelAccountsTrendCount_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "AccountSummary by Transtype from " + ViewStateReportDate.Replace("/", "-") + ".xls";
        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, Gridview4);
    }
    protected void btnExpExcelAccountsPaymentTypeCount_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "AccountSummary by Cardtype from " + ViewStateReportDate.Replace("/", "-") + ".xls";
        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, Gridview5);
    }
    protected void Gridview1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    protected void Gridview1_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadAccountDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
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

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = DateTime.Now.Date.ToString();
        ddpRun.SelectedIndex = 0;
        pnlTransGraphs.Visible = pnlCardGraphs.Visible = pnlDayGraphs.Visible = pnlTransAccount.Visible = pnlCardAccount.Visible = pnlDayAccount.Visible = false;
        pnlNoRecords1.Visible = pnlNoRecords2.Visible = pnlNoRecords3.Visible = true;
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Count
            oTableCell = new TableCell();
            oTableCell.Text = "MTD";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amount
            oTableCell = new TableCell();
            oTableCell.Text = "Prev Month";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Percentage
            oTableCell = new TableCell();
            if (((GridView)sender).ID == "GridView3")
                oTableCell.Text = "YTD Average";
            else
                oTableCell.Text = "YTD";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

}