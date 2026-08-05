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
using System.Collections.Generic;
using System.Drawing;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

using Infragistics.UltraChart.Resources.Appearance;
using Infragistics.WebUI.WebSchedule.UltraWebTab;
using Infragistics.UltraChart.Shared.Styles;
using Infragistics.UltraChart.Core.Layers;
using Infragistics.WebUI.Shared;

public partial class frmChargebackRefund : frmBaseSearch
{
    private Dictionary<string, CBReasonCodes> _DiCBRC = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "CB Returns Comparison";

        this._DiCBRC = LookupTableHandler.GetCBReasonCodesAll();

        UltraChart6.ResetDeploymentScenario();
        UltraChart6.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart6.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart6);

        UltraChart7.ResetDeploymentScenario();
        UltraChart7.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart7.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart7);

        if (!IsPostBack)
        {

            pnlReport.Visible = false;

            //Set the current page
            this.CurrentPage = grdCCBatchSummary.PageIndex + 1;
            LoadDate();
            if (Request.QueryString["rd"] != null)
                this.ViewStateFromDate = Request.QueryString["rd"];

            LoadBatchSummary(this.ViewStateFromDate, this.ViewStateMerchant);
        }
    }

    private void LoadBatchSummary(string fromDate, string SettlePlatformMid)
    {
        Hashtable prms = new Hashtable();

        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;

        pnlRefunds.Visible = false;
        pnlNoRefunds.Visible = true;

        grdCCBatchSummary.PageSize = this.PageSize;

        if (!(fromDate.Equals("0")))
        {
            if (!fromDate.Equals(DateTime.Today.ToShortDateString()))
            {
                DateTime dt = Convert.ToDateTime(fromDate);

                if (dt.Month == DateTime.Today.Month && dt.Year == DateTime.Today.Year)
                    dt = DateTime.Today;
                else
                    dt = dt.AddMonths(1).AddDays(-1);

                prms.Add("@Date", dt);
                prms.Add("@MerchantID", SettlePlatformMid);

                DataSet ds = DataCCBatchDeposits.GetChargebackRefund(prms);

                GridView1.DataSource = ds.Tables[2];
                GridView1.DataBind();

                PaintElement pe = new PaintElement();
                pe.Fill = Color.FromArgb(7, 108, 176);
                pe.FillGradientStyle = GradientStyle.Horizontal;
                pe.ElementType = PaintElementType.Gradient;
                pe.FillStopColor = Color.FromArgb(53, 200, 255);
                pe.StrokeWidth = 0;


                //Count Graphs

                ChangeDatatableColumnData(ds.Tables[2]);

                NumericSeries seriesColumn = new NumericSeries();
                NumericSeries seriesLine = new NumericSeries();
                NumericSeries seriesLine1 = new NumericSeries();

                AxisItem xaxis = new AxisItem(UltraChart6, AxisNumber.X_Axis);

                seriesColumn.Data.DataSource = ds.Tables[2];
                seriesColumn.Data.LabelColumn = "Period";
                seriesColumn.Data.ValueColumn = "SaleCount";
                seriesColumn.Label = "Sales";
                seriesColumn.PEs.Add(pe);

                seriesLine.Data.DataSource = ds.Tables[2];
                seriesLine.Data.LabelColumn = "Period";
                seriesLine.Data.ValueColumn = "%CBCount";
                seriesLine.Label = "Chargebacks";
                seriesLine.PEs.Add(new PaintElement(Color.Green));

                seriesLine1.Data.DataSource = ds.Tables[2];
                seriesLine1.Data.LabelColumn = "Period";
                seriesLine1.Data.ValueColumn = "%RetCount";
                seriesLine1.Label = "Returns";
                seriesLine1.PEs.Add(new PaintElement(Color.Red));

                UltraChart6.CompositeChart.ChartLayers[0].ChartArea = UltraChart6.CompositeChart.ChartAreas[0];
                UltraChart6.CompositeChart.ChartLayers[0].AxisX = UltraChart6.CompositeChart.ChartAreas[0].Axes[0];
                UltraChart6.CompositeChart.ChartLayers[0].AxisY = UltraChart6.CompositeChart.ChartAreas[0].Axes[1];
                UltraChart6.CompositeChart.ChartLayers[0].Series.Clear();
                UltraChart6.CompositeChart.ChartLayers[0].Series.Add(seriesColumn);
                UltraChart6.CompositeChart.ChartLayers[0].LegendItem = LegendItemType.Series;

                UltraChart6.CompositeChart.ChartLayers[1].ChartArea = UltraChart6.CompositeChart.ChartAreas[0];
                UltraChart6.CompositeChart.ChartLayers[1].AxisX = UltraChart6.CompositeChart.ChartAreas[0].Axes[3];
                UltraChart6.CompositeChart.ChartLayers[1].AxisY = UltraChart6.CompositeChart.ChartAreas[0].Axes[2];
                UltraChart6.CompositeChart.ChartLayers[1].Series.Clear();
                UltraChart6.CompositeChart.ChartLayers[1].Series.Add(seriesLine);
                UltraChart6.CompositeChart.ChartLayers[1].Series.Add(seriesLine1);
                UltraChart6.CompositeChart.ChartLayers[1].LegendItem = LegendItemType.Series;

                UltraChart6.Data.ZeroAligned = true;
                UltraChart6.Series.AddRange(new Infragistics.UltraChart.Data.Series.ISeries[] { seriesLine1, seriesLine, seriesColumn });

                Hashtable labelHash = new Hashtable();
                labelHash.Add("CUSTOM", new LabelRenderer1());
                UltraChart6.LabelHash = labelHash;
                UltraChart6.Tooltips.FormatString = "<CUSTOM>";

                //Amount Graphs

                seriesColumn = new NumericSeries();
                seriesLine = new NumericSeries();
                seriesLine1 = new NumericSeries();

                seriesColumn.Data.DataSource = ds.Tables[2];
                seriesColumn.Data.LabelColumn = "Period";
                seriesColumn.Data.ValueColumn = "SaleAmount";
                seriesColumn.Label = "Sales";
                seriesColumn.PEs.Add(pe);

                seriesLine.Data.DataSource = ds.Tables[2];
                seriesLine.Data.LabelColumn = "Period";
                seriesLine.Data.ValueColumn = "%CBAmount";
                seriesLine.Label = "Chargebacks";
                seriesLine.PEs.Add(new PaintElement(Color.Green));

                seriesLine1.Data.DataSource = ds.Tables[2];
                seriesLine1.Data.LabelColumn = "Period";
                seriesLine1.Data.ValueColumn = "%RetAmount";
                seriesLine1.Label = "Returns";
                seriesLine1.PEs.Add(new PaintElement(Color.Red));

                UltraChart7.CompositeChart.ChartLayers[0].ChartArea = UltraChart7.CompositeChart.ChartAreas[0];
                UltraChart7.CompositeChart.ChartLayers[0].AxisX = UltraChart7.CompositeChart.ChartAreas[0].Axes[0];
                UltraChart7.CompositeChart.ChartLayers[0].AxisY = UltraChart7.CompositeChart.ChartAreas[0].Axes[1];
                UltraChart7.CompositeChart.ChartLayers[0].Series.Clear();
                UltraChart7.CompositeChart.ChartLayers[0].Series.Add(seriesColumn);
                UltraChart7.CompositeChart.ChartLayers[0].LegendItem = LegendItemType.Series;

                UltraChart7.CompositeChart.ChartLayers[1].ChartArea = UltraChart7.CompositeChart.ChartAreas[0];
                UltraChart7.CompositeChart.ChartLayers[1].AxisX = UltraChart7.CompositeChart.ChartAreas[0].Axes[3];
                UltraChart7.CompositeChart.ChartLayers[1].AxisY = UltraChart7.CompositeChart.ChartAreas[0].Axes[2];
                UltraChart7.CompositeChart.ChartLayers[1].Series.Clear();
                UltraChart7.CompositeChart.ChartLayers[1].Series.Add(seriesLine);
                UltraChart7.CompositeChart.ChartLayers[1].Series.Add(seriesLine1);
                UltraChart7.CompositeChart.ChartLayers[1].LegendItem = LegendItemType.Series;

                UltraChart7.Data.ZeroAligned = true;
                UltraChart7.Series.AddRange(new Infragistics.UltraChart.Data.Series.ISeries[] { seriesLine1, seriesLine, seriesColumn });
                UltraChart7.Series.DataBind();

                labelHash = new Hashtable();
                labelHash.Add("CUSTOM", new LabelRenderer());
                UltraChart7.LabelHash = labelHash;
                UltraChart7.Tooltips.FormatString = "<CUSTOM>";
            }
        }
    }

    class LabelRenderer : Infragistics.UltraChart.Resources.IRenderLabel
    {
        public string ToString(Hashtable context)
        {
            double value = (double)context["DATA_VALUE"];
            string customLabel = string.Empty;

            if (context["SERIES_LABEL"].ToString() == "Sales")
                customLabel = value.ToString("c");
            else
                customLabel = value.ToString("0.00 %");

            return customLabel;
        }

    }

    class LabelRenderer1 : Infragistics.UltraChart.Resources.IRenderLabel
    {
        public string ToString(Hashtable context)
        {
            double value = (double)context["DATA_VALUE"];
            string customLabel = string.Empty;

            if (context["SERIES_LABEL"].ToString() == "Sales")
                customLabel = value.ToString("#,##,##0");
            else
                customLabel = value.ToString("0.00 %");

            return customLabel;
        }

    }

    private void ChangeDatatableColumnData(DataTable dataTable)
    {
        DataRow dr = null;

        for (int m = 0; m < dataTable.Rows.Count; m++)
        {
            dr = dataTable.Rows[m];
            dr["Period"] = DataLayer.Field2Date("1 - " + dr["Period"].ToString()).ToString("MMM-yy");
        }
    }

    protected void btnExpExcelRetrievalsDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Chargeback report from " + this.ViewStateFromDate.Trim().Replace("/", "-") + ".xls";

        FormHandler.Export2Excel(file, grdCCBatchSummary);
    }

    protected void btnExp_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Returns report from " + this.ViewStateFromDate.Trim().Replace("/", "-") + ".xls";

        FormHandler.Export2Excel(file, grdRefund);
    }

    protected void btnExcelTrans_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Returns report from " + this.ViewStateFromDate.Trim().Replace("/", "-") + ".xls";

        FormHandler.Export2Excel(file, GridView1);
    }

    private string ViewStateFromDate
    {
        get
        {
            if (Session[this.Page.ToString() + "_fd"] != null)
                return Session[this.Page.ToString() + "_fd"].ToString();
            else
                return DateTime.Today.ToShortDateString();
        }
        set
        {
            Session[this.Page.ToString() + "_fd"] = value;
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

    private void LoadDate()
    {
        DateTime dt = DateTime.Today.AddDays(-1);

        int i = 1;
        ddpRun.Items.Clear();

        while (i < 13)
        {
            string month = dt.Month.ToString();
            string year = dt.Year.ToString();
            ddpRun.Items.Add(new ListItem(month + "/" + year, month + "/" + year));
            dt = dt.AddMonths(-1);
            i++;
        }

        if (!(string.IsNullOrEmpty(ViewStateFromDate)))
        {
            dt = Convert.ToDateTime(ViewStateFromDate);
            ListHandler.ListFindItem(ddpRun, dt.Month.ToString() + "/" + dt.Year.ToString());
        }
        else
            ddpRun.SelectedIndex = 0;

        ViewStateFromDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pnlReport.Visible = true;

        pnlBatchSummary.Visible = false;
        this.pnlNoRecords.Visible = true;
        DateTime dt = Convert.ToDateTime(ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/"));

        this.ViewStateFromDate = dt.ToShortDateString();
        this.LoadBatchSummary(dt.ToShortDateString(), UserSessions.CurrentMerchant.SettlePlatformMid);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ddpRun.SelectedIndex = 0;
        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;
        this.ViewStateFromDate = null;
        pnlReport.Visible = false;
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdCCBatchSummary.PageIndex = 0;
        grdCCBatchSummary.PageSize = this.PageSize;
        this.LoadBatchSummary(this.ViewStateFromDate, this.ViewStateMerchant);
    }

    protected void grdCCBatchSummary_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCCBatchSummary.PageIndex = e.NewPageIndex;
        this.CurrentPage = e.NewPageIndex + 1;
        LoadBatchSummary(this.ViewStateFromDate, this.ViewStateMerchant);
    }

    protected void odsChargeBack_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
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

            if (((GridView)sender).ID == "grdCCBatchSummary")
                oTableCell.ColumnSpan = 2;
            else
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

    protected void grdCCBatchSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;

        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                Label hy2 = (Label)e.Row.FindControl("lblCBReasonCode");

                if (hy2 != null)
                {
                    string cbrc1 = DataBinder.Eval(e.Row.DataItem, "CBReasonCode").ToString();

                    if (!string.IsNullOrEmpty(cbrc1) && this._DiCBRC != null && this._DiCBRC.ContainsKey(cbrc1))
                    {
                        Literal mylit2 = new Literal();
                        mylit2.Text = cbrc1;
                        hy2.Controls.Add(mylit2);

                        Label myl2 = new Label();
                        myl2.Text = this._DiCBRC[cbrc1].description;
                        hy2.Controls.Add(myl2);
                    }
                }

                for (int m = 1; m < cnt; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }
                }

                break;

        }
    }

    protected void grd1_RowCreated(object sender, GridViewRowEventArgs e)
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
            oTableCell.Text = "Sales";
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
            oTableCell.Text = "Returns";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Percentage
            oTableCell = new TableCell();
            oTableCell.Text = "Chargebacks";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 4;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add empty
            oTableCell = new TableCell();
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }
}
