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
using System.Collections.Generic;
using System.Drawing;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

using Infragistics.UltraChart.Resources.Appearance;
using Infragistics.WebUI.WebSchedule.UltraWebTab;
using Infragistics.UltraChart.Shared.Styles;
using Infragistics.UltraChart.Core.Layers;
using Infragistics.WebUI.Shared;

public partial class frmPreresolvedSummary : frmBaseSearch
{
    decimal[] Total = new decimal[19];
    int m = 0;


    private Dictionary<string, CBReasonCodes> _DiCBRC = null;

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
        ((MasterPageReport)this.Master).SetSideMenu = "Pre-Resolved Summary";

        UltraChart7.ResetDeploymentScenario();
        UltraChart7.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart7.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart7);

        UltraChart6.ResetDeploymentScenario();
        UltraChart6.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart6.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart6);

        UltraChart1.ResetDeploymentScenario();
        UltraChart1.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart1.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart1);

        rptTransCount.ResetDeploymentScenario();
        rptTransCount.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        rptTransCount.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.rptTransCount);

        UltraChart2.ResetDeploymentScenario();
        UltraChart2.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart2.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart2);

        UltraChart3.ResetDeploymentScenario();
        UltraChart3.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart3.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart3);


        this._DiCBRC = LookupTableHandler.GetCBReasonCodesAll();


        if (!IsPostBack)
        {
            LoadDate();
            if (Request.QueryString["rd"] != null)
                this.ViewStateReportDate = Request.QueryString["rd"];

            this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewStateReportDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    private void LoadPreReolvedDetail(string SettlePlatformMID, string rd)
    {
        Hashtable prms = new Hashtable();

        DateTime dt = Convert.ToDateTime(rd);

        if (dt.Month == DateTime.Today.Month && dt.Year == DateTime.Today.Year)
            dt = DateTime.Today;
        else
            dt = dt.AddMonths(1).AddDays(-1);

        prms.Add("@Date", dt);
        prms.Add("@MerchantID", SettlePlatformMID);

        DataSet ds = DataCCBatchDeposits.GetPreResolvedSummaryReport(prms);
        grdTrend.DataSource = ds.Tables[0];
        grdTrend.DataBind();

        this.grdCCPreResolvedDetail.DataSource = ds.Tables[1];
        this.grdCCPreResolvedDetail.DataBind();

        GridView1.DataSource = ds.Tables[2];
        GridView1.DataBind();

        GridView2.DataSource = ds.Tables[3];
        GridView2.DataBind();

        GridView3.DataSource = ds.Tables[4];
        GridView3.DataBind();

        GridView4.DataSource = ds.Tables[5];
        GridView4.DataBind();

        GridView5.DataSource = ds.Tables[6];
        GridView5.DataBind();

        GridView6.DataSource = ds.Tables[7];
        GridView6.DataBind();

        UltraChart1.DataSource = ds.Tables[9];
        UltraChart1.PieChart.ColumnIndex = 1;
        UltraChart1.DataBind();

        rptTransCount.DataSource = ds.Tables[8];
        rptTransCount.DataBind();

        //rptTransAmount.DataSource = ds.Tables[8];
        //rptTransAmount.DataBind();

        UltraChart2.DataSource = ds.Tables[11];
        UltraChart2.PieChart.ColumnIndex = 1;
        UltraChart2.DataBind();

        UltraChart3.DataSource = ds.Tables[10];
        UltraChart3.DataBind();
        //Added by Amit for PXP-4646
        if (ds.Tables[10].Rows.Count <= 10)
            UltraChart3.Width = Unit.Pixel(340);
        else if(ds.Tables[10].Rows.Count > 10 && ds.Tables[10].Rows.Count <=30)
            UltraChart3.Width = Unit.Pixel(900);
        else
            UltraChart3.Width = Unit.Pixel(1400);
        //End for PXP-4646
        //UltraChart4.DataSource = ds.Tables[10];
        //UltraChart4.DataBind();


        pnlGraphs.Visible = this.pnlPreResolvedDay.Visible = (grdCCPreResolvedDetail.Rows.Count > 0);
        this.pnlNoRecords.Visible = (grdCCPreResolvedDetail.Rows.Count == 0);

        pnlReasonCharts.Visible = pnlCBReason.Visible = (GridView1.Rows.Count > 0);
        Panel1.Visible = !pnlCBReason.Visible;

        pnlTransAmount.Visible = (GridView6.Rows.Count > 0);
        Panel2.Visible = !pnlTransAmount.Visible;

        PaintElement pe = new PaintElement();
        pe.Fill = Color.FromArgb(7, 108, 176);
        pe.FillGradientStyle = GradientStyle.Horizontal;
        pe.ElementType = PaintElementType.Gradient;
        pe.FillStopColor = Color.FromArgb(53, 200, 255);
        pe.StrokeWidth = 0;


        //Count Graphs

        ChangeDatatableColumnData(ds.Tables[0]);

        NumericSeries seriesColumn = new NumericSeries();
        NumericSeries seriesLine = new NumericSeries();

        seriesColumn.Data.DataSource = ds.Tables[0];
        seriesColumn.Data.LabelColumn = "Period";
        seriesColumn.Data.ValueColumn = "TransCount";
        seriesColumn.Label = "Sales";
        seriesColumn.PEs.Add(pe);

        seriesLine.Data.DataSource = ds.Tables[0];
        seriesLine.Data.LabelColumn = "Period";
        seriesLine.Data.ValueColumn = "ChargebackRatio";
        seriesLine.Label = "Pre-Resolved";
        seriesLine.PEs.Add(new PaintElement(Color.Green));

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
        UltraChart6.CompositeChart.ChartLayers[1].LegendItem = LegendItemType.Series;

        UltraChart6.Data.ZeroAligned = true;
        UltraChart6.Series.AddRange(new Infragistics.UltraChart.Data.Series.ISeries[] { seriesLine, seriesColumn });

        Hashtable labelHash = new Hashtable();
        labelHash.Add("CUSTOM", new LabelRenderer1());
        UltraChart6.LabelHash = labelHash;
        UltraChart6.Tooltips.FormatString = "<CUSTOM>";


        //Amount Graphs

        seriesColumn = new NumericSeries();
        seriesLine = new NumericSeries();

        seriesColumn.Data.DataSource = ds.Tables[0];
        seriesColumn.Data.LabelColumn = "Period";
        seriesColumn.Data.ValueColumn = "TransVolume";
        seriesColumn.Label = "Sales";
        seriesColumn.PEs.Add(pe);

        seriesLine.Data.DataSource = ds.Tables[0];
        seriesLine.Data.LabelColumn = "Period";
        seriesLine.Data.ValueColumn = "% of Sales Amount";
        seriesLine.Label = "Pre-Resolved";
        seriesLine.PEs.Add(new PaintElement(Color.Green));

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
        UltraChart7.CompositeChart.ChartLayers[1].LegendItem = LegendItemType.Series;

        UltraChart7.Data.ZeroAligned = true;
        UltraChart7.Series.AddRange(new Infragistics.UltraChart.Data.Series.ISeries[] { seriesLine, seriesColumn });
        UltraChart7.Series.DataBind();

        labelHash = new Hashtable();
        labelHash.Add("CUSTOM", new LabelRenderer());
        UltraChart7.LabelHash = labelHash;
        UltraChart7.Tooltips.FormatString = "<CUSTOM>";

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

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                for (m = 0; m < cnt; m++)
                { Total[m] = 0.0M; }

                break;

            case DataControlRowType.DataRow:

                string strValue = string.Empty;

                for (m = 1; m < cnt; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }

                    strValue = CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text);
                    if (CommonUtility.Util.IsValidInt32(strValue) || CommonUtility.Util.IsValidDec(strValue))
                        Total[m] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));
                }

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

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1 && (CommonUtility.Util.IsValidInt32(e.Row.Cells[i].Text) || CommonUtility.Util.IsValidDec(e.Row.Cells[i].Text)))
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                break;

            case DataControlRowType.Footer:

                if (cnt > 0)
                {

                    e.Row.Cells[0].Text = "Grand Totals:";

                    for (int j = 1; j < cnt; j++)
                    {
                        if (((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[j])).ContainingField.ControlStyle.CssClass == "intValue")
                            e.Row.Cells[j].Text = Convert.ToInt32(Total[j]).ToString("N0");
                        else if (((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[j])).ContainingField.ControlStyle.CssClass == "decValue")
                            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j]).ToString("c");
                        else
                        {
                            switch (j)
                            {
                                case 3:
                                case 4:
                                case 5:
                                case 6:
                                    e.Row.Cells[j].Text = "100%";
                                    break;
                            }
                        }
                    }
                }

                break;
        }
    }

    protected void GridView6_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                for (m = 0; m < cnt; m++)
                { Total[m] = 0.0M; }

                break;

            case DataControlRowType.DataRow:

                string strValue = string.Empty;

                for (m = 1; m < cnt; m++)
                {
                    if (e.Row.Cells[m].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[m].ForeColor = System.Drawing.Color.Red;
                    }

                    strValue = CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text);
                    if (CommonUtility.Util.IsValidInt32(strValue) || CommonUtility.Util.IsValidDec(strValue))
                        Total[m] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text));
                }

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1 && (CommonUtility.Util.IsValidInt32(e.Row.Cells[i].Text) || CommonUtility.Util.IsValidDec(e.Row.Cells[i].Text)))
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                break;

            case DataControlRowType.Footer:

                if (cnt > 0)
                {
                    e.Row.Cells[0].Text = "Totals:";

                    for (m = 1; m < cnt; m++)
                    {
                        if (((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[m])).ContainingField.ControlStyle.CssClass == "intValue")
                            e.Row.Cells[m].Text = Convert.ToInt32(Total[m]).ToString();
                        else if (((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[m])).ContainingField.ControlStyle.CssClass == "decValue")
                            e.Row.Cells[m].Text = Convert.ToDecimal(Total[m]).ToString("c");
                        else
                        {
                            switch (m)
                            {
                                case 13: // visa percent
                                    e.Row.Cells[m].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[1]), Convert.ToInt32(Total[6])));
                                    break;

                                case 14: // mc percent
                                    e.Row.Cells[m].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[2]), Convert.ToInt32(Total[6])));
                                    break;

                                case 15: // amex percent
                                    e.Row.Cells[m].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[3]), Convert.ToInt32(Total[6])));
                                    break;

                                case 16: // discover percent
                                    e.Row.Cells[m].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[4]), Convert.ToInt32(Total[6])));
                                    break;

                                case 17: // bank card percent
                                    e.Row.Cells[m].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[5]), Convert.ToInt32(Total[6])));
                                    break;

                                case 18: // total percent
                                    e.Row.Cells[m].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[6]), Convert.ToInt32(Total[6])));
                                    break;

                            }

                        }
                    }
                }

                break;
        }
    }

    protected void grdTrend_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:
                break;

            case DataControlRowType.DataRow:

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1 && (CommonUtility.Util.IsValidInt32(e.Row.Cells[i].Text) || CommonUtility.Util.IsValidDec(e.Row.Cells[i].Text.Replace("(", "").Replace(")", "").Replace("$", ""))))
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                break;

            case DataControlRowType.Footer:
                break;
        }
    }

    protected void grdCCChargebackDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                for (m = 0; m < cnt; m++)
                { Total[m] = 0.0M; }

                break;

            case DataControlRowType.DataRow:

                string strValue = string.Empty;

                for (m = 1; m < cnt; m++)
                {
                    strValue = CommonUtility.Formatting.CleanDecimalString(e.Row.Cells[m].Text);
                    if (CommonUtility.Util.IsValidInt32(strValue) || CommonUtility.Util.IsValidDec(strValue))
                        Total[m] += Decimal.Parse(CommonUtility.Formatting.CleanDecimalString(strValue));
                }

                for (int i = 1; i < e.Row.Cells.Count; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1 && (CommonUtility.Util.IsValidInt32(e.Row.Cells[i].Text) || CommonUtility.Util.IsValidDec(e.Row.Cells[i].Text.Replace("(", "").Replace(")", "").Replace("$", ""))))
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                break;

            case DataControlRowType.Footer:

                if (cnt > 0)
                {
                    e.Row.Cells[0].Text = "Grand Totals:";

                    for (int j = 1; j < cnt; j++)
                    {
                        if (((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[j])).ContainingField.ControlStyle.CssClass == "intValue")
                            e.Row.Cells[j].Text = Convert.ToInt32(Total[j]).ToString("N0");
                        else if (((System.Web.UI.WebControls.DataControlFieldCell)(e.Row.Cells[j])).ContainingField.ControlStyle.CssClass == "decValue")
                            e.Row.Cells[j].Text = Convert.ToDecimal(Total[j]).ToString("c");
                        else
                        {
                            switch (j)
                            {
                                case 5:
                                    e.Row.Cells[j].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[1]), Convert.ToInt32(Total[3])));
                                    break;
                                case 6:
                                    e.Row.Cells[j].Text = CommonUtility.Formatting.GetTotalPercentageString(CommonUtility.Formatting.GetRatio(Convert.ToInt32(Total[2]), Convert.ToInt32(Total[4])));
                                    break;
                            }
                        }
                    }
                }

                break;
        }
    }

    protected void grdCCChargebackDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "Amount":
                if (grdCCPreResolvedDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                }
                break;
            default:
                break;
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    protected void btnExpExcelPreResolvedDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Pre-ResolvedSummary " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, grdCCPreResolvedDetail);
    }

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Pre-ResolvedSummary " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        TogglegridFields(true);
        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView1);
        TogglegridFields(false);
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Pre-ResolvedSummary " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, GridView6);
    }

    protected void btnExcelChargebacks_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Pre-ResolvedSummary " + this.ViewStateReportDate.Replace("/", "-") + ".xls";

        TogglegridFields(true);
        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        FormHandler.Export2Excel(file, grdTrend);
        TogglegridFields(false);
    }

    protected void grdCCChargebackDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    protected void grdCCChargebackDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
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
        grdCCPreResolvedDetail.PageIndex = 0;
        this.LoadPreReolvedDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.ViewStateReportDate = DateTime.Now.Date.ToShortDateString();
        ddpRun.SelectedIndex = 0;
        pnlGraphs.Visible = pnlPreResolvedDay.Visible = false;
        pnlNoRecords.Visible = true;

        pnlReasonCharts.Visible = pnlCBReason.Visible = false;
        Panel1.Visible = true;

        pnlTransAmount.Visible = false;
        Panel2.Visible = true;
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
            oTableCell.Text = "Count";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amount
            oTableCell = new TableCell();
            oTableCell.Text = "Amount";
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
            oTableCell.Text = "Count Percentage";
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

    public void TogglegridFields(bool visible)
    {
        for (int i = 0; i < GridView1.Columns.Count; i++)
        {
            if (GridView1.Columns[i].ItemStyle.CssClass == "toggle")
            {
                GridView1.Columns[i].Visible = visible;
            }
            else if (GridView1.Columns[i].ItemStyle.CssClass == "togglehidden")
                GridView1.Columns[i].Visible = !visible;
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
            oTableCell.Text = "Pre-Resolved";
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

        }
    }

}