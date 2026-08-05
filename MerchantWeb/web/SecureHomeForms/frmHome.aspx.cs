using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data.SqlClient;
using CommonUtility;

public partial class frmHome : frmBaseSearch
{
    #region " Batch Deposits Total "

    private int bdTTLDayCnt = 0;
    private decimal bdTTLDayAmt = 0.00M;
    private int bdTTLMTDCnt = 0;
    private decimal bdTTLMTDAmt = 0.00M;
    private int bdTTLPriorMonthCnt = 0;
    private decimal bdTTLPriorMonthAmt = 0.00M;
    private int bdTTLYTDCnt = 0;
    private decimal bdTTLYTDAmt = 0.00M;
    private int PYTDCnt = 0;
    private decimal PYTDAmt = 0.00M;

    #endregion

    #region " Chargebacks Total "

    private int cbTTLDayCnt = 0;
    private decimal cbTTLDayAmt = 0.00M;
    private int cbTTLMTDCnt = 0;
    private decimal cbTTLMTDAmt = 0.00M;
    private int cbTTLPriorMonthCnt = 0;
    private decimal cbTTLPriorMonthAmt = 0.00M;
    private int cbTTLYTDCnt = 0;
    private decimal cbTTLYTDAmt = 0.00M;
    private int cbTTLPYTDCnt = 0;
    private decimal cbTTLPYTDAmt = 0.00M;

    #endregion

    #region " Pre-Resolved Summary "

    private int prTTLDayCnt = 0;
    private decimal prTTLDayAmt = 0.00M;
    private int prTTLMTDCnt = 0;
    private decimal prTTLMTDAmt = 0.00M;
    private int prTTLPriorMonthCnt = 0;
    private decimal prTTLPriorMonthAmt = 0.00M;
    private int prTTLYTDCnt = 0;
    private decimal prTTLYTDAmt = 0.00M;
    private int prTTLPYTDCnt = 0;
    private decimal prTTLPYTDAmt = 0.00M;

    #endregion


    #region " Retrievals Total "

    private int rTTLDayCnt = 0;
    private decimal rTTLDayAmt = 0.00M;
    private int rTTLMTDCnt = 0;
    private decimal rTTLMTDAmt = 0.00M;
    private int rTTLPriorMonthCnt = 0;
    private decimal rTTLPriorMonthAmt = 0.00M;
    private int rTTLYTDCnt = 0;
    private decimal rTTLYTDAmt = 0.00M;
    private int rTTLPYTDCnt = 0;
    private decimal rTTLPYTDAmt = 0.00M;

    #endregion

    private string cardListType = string.Empty;
    private DataTable rs_vamp_ratio_data;

    protected override void OnInit(EventArgs e)
    {

        base.OnInit(e);


        ExportBatchDeposit.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExportBatchDeposit_Click);
        ExportChargebacks.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExportChargebacks_Click);
        ExportVAMPRatio.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExportVAMPRatio_click);
        ExportPreresolvedSummary.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnPreresolvedSummary_ExportClick);
        ExportRetrievals.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExportRetrievals_Click);
        ExportTrans.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExportTrans_Click);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));

        this.Master.SetTopMenu = Enums.eTopMenu.Home;

        //UltraChart1.DeploymentScenario.FilePath = ConfigurationManager.AppSettings["ChartImageDir"];
        //UltraChart1.DeploymentScenario.ImageURL


        //if (!this.IsPostBack)
        //{
        if (UserSessions.CurrentMerchant == null)
            Response.Redirect("~/Web/SecureHomeForms/frmSelectMerchant.aspx");

        this.LoadChart();

        string[] str = new string[3];
        str = ConfigurationManager.AppSettings["ID"].ToString().Split(',');
        if (Array.IndexOf(str, UserSessions.CurrentMerchant.ID.ToString()) > -1)
        {
            pnlTransaction.Visible = true; pnlBatch.Visible = false;
            this.LoadTransactionSummary(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date);
        }
        else
        {
            pnlTransaction.Visible = false; pnlBatch.Visible = true;
            this.LoadBatchDepositSummary(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date);
        }
        //this.LoadAdjustmentSummary(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date);            
        this.LoadChargebackSummary(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date);
        this.LoadPreresolvedSummary(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date); //DM-2165
        this.LoadRetrievalSummary(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date);
        this.LoadVAMPRatio(UserSessions.CurrentMerchant.SettlePlatformMid, DateTime.Now.AddDays(-1).Date);  ///DM-6775
        //}


        this.SetBreadCrumb();
    }

    private void SetBreadCrumb()
    {
        Session["BreadCrumbs"] = null;

        HyperLink link = null;

        // home link
        link = new HyperLink();
        link.Text = "Home";
        link.NavigateUrl = "~/web/SecureHomeForms/frmHome.aspx";

        Stack stack = new Stack();
        stack.Push(link);
        Session["BreadCrumbs"] = stack;
    }

    private void LoadChart()
    {



        string SettlePlatformMID = string.Empty, ACHID = string.Empty;

        Hashtable prms = new Hashtable();

        if (UserSessions.CurrentMerchant.AchID > 1)
            prms.Add("@AID", UserSessions.CurrentMerchant.AchID);

        prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);

        UltraChart1.ResetDeploymentScenario();
        UltraChart1.DeploymentScenario.Scenario = Infragistics.UltraChart.Shared.Styles.ImageDeploymentScenario.Session;
        UltraChart1.ImagePipePageName = Infragistics.WebUI.Shared.Util.ClientScript.ResolveUrl("~/ImagePipe.aspx", this.UltraChart1);



        DataTable dtsummary = DataCCBatchDeposits.GetReportSummary(prms);

        if (dtsummary != null && dtsummary.Rows.Count > 0)
        {
            this.UltraChart1.DataSource = dtsummary;
            for (int i = 0; i < dtsummary.Columns.Count; i++)
            {
                if (i == 1)
                    UltraChart1.Data.IncludeColumn(i, false);
            }
            this.UltraChart1.DataBind();
        }



    }

    #region " Batch Deposits "

    private void LoadBatchDepositSummary(string SettlePlatformMID, DateTime ReportDate)
    {
        this.cardListType = string.Empty;
        Hashtable prms = new Hashtable();

        prms.Add("@Date", ReportDate.Date);
        prms.Add("@MID", SettlePlatformMID);

        if (UserSessions.CurrentMerchant.AchID > 1)
            prms.Add("@AchID", UserSessions.CurrentMerchant.AchID);

        // TOL REMOVE: comment out these lines if you're running on test.

        this.grdCCBatchDepositsSummary.DataSource = DataCCBatchDeposits.GetBatchDepositSummary(prms);
        this.grdCCBatchDepositsSummary.DataBind();
    }

    protected void grdCCBatchDepositsSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string url = string.Empty;

        switch (e.Row.Cells[0].Text)
        {
            case "ACH":
                url = Constants.m_ACHURL;
                break;
            case "Adjustments":
                url = Constants.m_BatchAdjusmentURL;
                break;
            default:
                url = Constants.m_BatchDepositURL;
                break;
        }

        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                // Daily
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[1].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[2].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Month To Date (MTD)
                link = (HyperLink)e.Row.Cells[3].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[4].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Prior Month To Date (MTD)
                link = (HyperLink)e.Row.Cells[5].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[6].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Year To Date (YTD)
                link = (HyperLink)e.Row.Cells[7].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[8].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Prior Year To Date (YTD)
                link = (HyperLink)e.Row.Cells[9].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[10].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? url + "ct=" + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // this is for all card types
                this.cardListType += "," + this.grdCCBatchDepositsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString();

                this.bdTTLDayCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TodayCount"));
                this.bdTTLDayAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayAmount"));

                this.bdTTLMTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MTDCount"));
                this.bdTTLMTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDAmount"));

                this.bdTTLPriorMonthCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PrioMonthCount"));
                this.bdTTLPriorMonthAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PrioMonthAmount"));

                this.bdTTLYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "YTDCount"));
                this.bdTTLYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDAmount"));

                this.PYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PYTDCount"));
                this.PYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PYTDAmount"));

                for (int i = 2; i < 11; i = i + 2)
                {
                    HyperLink link1 = ((HyperLink)e.Row.Cells[i].Controls[0]);
                    if (link1.Text.IndexOf('(') != -1)
                    {
                        link1.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        link1.ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced by Ali for PXP-7932 to Change the  Link Color #00C8D2
                    }
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[1].Text = this.bdTTLDayCnt.ToString("N0");
                e.Row.Cells[2].Text = this.bdTTLDayAmt.ToString("c");
                e.Row.Cells[3].Text = this.bdTTLMTDCnt.ToString("N0");
                e.Row.Cells[4].Text = this.bdTTLMTDAmt.ToString("c");
                e.Row.Cells[5].Text = this.bdTTLPriorMonthCnt.ToString("N0");
                e.Row.Cells[6].Text = this.bdTTLPriorMonthAmt.ToString("c");
                e.Row.Cells[7].Text = this.bdTTLYTDCnt.ToString("N0");
                e.Row.Cells[8].Text = this.bdTTLYTDAmt.ToString("c");
                e.Row.Cells[9].Text = this.PYTDCnt.ToString("N0");
                e.Row.Cells[10].Text = this.PYTDAmt.ToString("c");

                for (int i = 2; i < 11; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void NavigateCountBatchDepositSummary(GridViewRow row, int cellIndex, GridView grid, int dt)
    {
        var link = (HyperLink)row.Cells[cellIndex].Controls[0];
        link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + grid.DataKeys[row.DataItemIndex].Values[0].ToString() + "&dt=" + dt + "&rd=" + HttpUtility.UrlEncode(((DateTime)grid.DataKeys[row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
        link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
        link.Enabled = link.NavigateUrl != string.Empty;
    }

    protected void btnExportBatchDeposit_Click(object sender, EventArgs e)
    {
        ExportBatchDeposit.BasicExportData("Batch Deposits Summary " + DateTime.Now.ToString("yyyy-MM-dd"), grdCCBatchDepositsSummary);
    }
    #endregion

    #region " Chargebacks "

    private void LoadChargebackSummary(string SettlePlatformMID, DateTime ReportDate)
    {
        this.cardListType = string.Empty;
        Hashtable prms = new Hashtable();

        prms.Add("@Date", ReportDate.Date);
        prms.Add("@MID", SettlePlatformMID);
        prms.Add("@CBType", 1);

        this.grdCCChargebackSummary.DataSource = DataCCChargeback.GetMerchantChargebacksSummary(prms);
        this.grdCCChargebackSummary.DataBind();
    }

    protected void grdChargebackSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                // Daily
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[1].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[2].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Month To Date (MTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[3].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[4].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // Prior Month To Date (MTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[5].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[6].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Year To Date (YTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[7].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[8].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Prior Year To Date (YTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[9].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[10].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // this is for all card types
                this.cardListType += "," + this.grdCCChargebackSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString();

                this.cbTTLDayCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TodayCount"));
                this.cbTTLDayAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayAmount"));

                this.cbTTLMTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MTDCount"));
                this.cbTTLMTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDAmount"));

                this.cbTTLPriorMonthCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PrioMonthCount"));
                this.cbTTLPriorMonthAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PrioMonthAmount"));

                this.cbTTLYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "YTDCount"));
                this.cbTTLYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDAmount"));

                this.cbTTLPYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PYTDCount"));
                this.cbTTLPYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PYTDAmount"));

                for (int i = 2; i < 11; i = i + 2)
                {
                    HyperLink link1 = ((HyperLink)e.Row.Cells[i].Controls[0]);
                    if (link1.Text.IndexOf('(') != -1)
                    {
                        link1.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        link1.ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[1].Text = this.cbTTLDayCnt.ToString("N0");
                e.Row.Cells[2].Text = this.cbTTLDayAmt.ToString("c");
                e.Row.Cells[3].Text = this.cbTTLMTDCnt.ToString("N0");
                e.Row.Cells[4].Text = this.cbTTLMTDAmt.ToString("c");
                e.Row.Cells[5].Text = this.cbTTLPriorMonthCnt.ToString("N0");
                e.Row.Cells[6].Text = this.cbTTLPriorMonthAmt.ToString("c");
                e.Row.Cells[7].Text = this.cbTTLYTDCnt.ToString("N0");
                e.Row.Cells[8].Text = this.cbTTLYTDAmt.ToString("c");
                e.Row.Cells[9].Text = this.cbTTLPYTDCnt.ToString("N0");
                e.Row.Cells[10].Text = this.cbTTLPYTDAmt.ToString("c");

                for (int i = 2; i < 11; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.FromArgb(0, 200, 210); // Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void NavigateCountChargebackSummary(GridViewRow row, int cellIndex, GridView grid, int dt)
    {
        var link = (HyperLink)row.Cells[cellIndex].Controls[0];
        link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + grid.DataKeys[row.DataItemIndex].Values[0].ToString() + "&dt=" + dt + "&rd=" + HttpUtility.UrlEncode(((DateTime)grid.DataKeys[row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
        link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
        link.Enabled = link.NavigateUrl != string.Empty;
    }

    protected void btnExportChargebacks_Click(object sender, EventArgs e)
    {
        ExportChargebacks.BasicExportData("Chargeback Summary " + DateTime.Now.ToString("yyyy-MM-dd"), grdCCChargebackSummary);
    }
    #endregion

    #region " VAMP Ratio (Visa CNP Only) "
    private void LoadVAMPRatio(string SettlePlatformMID, DateTime ReportDate)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@Date", ReportDate.Date);
        prms.Add("@MID", SettlePlatformMID);

        rs_vamp_ratio_data = DataCCChargeback.GetVAMPRatioSummary(prms);
        this.grdVAMPRatio.DataSource = rs_vamp_ratio_data;
        this.grdVAMPRatio.DataBind();
    }

    protected void grdVAMPRatio_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                e.Row.Cells[1].Text = DateTime.Now.AddDays(-1).ToString("MM/dd");
                break;

            case DataControlRowType.DataRow:

                if (HttpUtility.HtmlDecode(e.Row.Cells[0].Text.Trim()).Equals("RDR", StringComparison.OrdinalIgnoreCase))
                {
                    // Daily Count
                    NavigateCountPreresolvedDetail(e.Row, 1, grdVAMPRatio, 1);
                    // Month To Date (MTD) Count
                    NavigateCountPreresolvedDetail(e.Row, 2, grdVAMPRatio, 2);
                    // Prior Month To Date (MTD) Count
                    NavigateCountPreresolvedDetail(e.Row, 3, grdVAMPRatio, 3);
                    // Year To Date (YTD) Count
                    NavigateCountPreresolvedDetail(e.Row, 4, grdVAMPRatio, 4);
                    // Prior Year To Date (YTD) Count
                    NavigateCountPreresolvedDetail(e.Row, 5, grdVAMPRatio, 6);
                }
                else if (HttpUtility.HtmlDecode(e.Row.Cells[0].Text.Trim()).Equals("CB's (Counted)", StringComparison.OrdinalIgnoreCase))
                {
                    // Daily Count
                    NavigateCountChargebackSummary(e.Row, 1, grdVAMPRatio, 1);
                    // Month To Date (MTD) Count
                    NavigateCountChargebackSummary(e.Row, 2, grdVAMPRatio, 2);
                    // Prior Month To Date (MTD) Count
                    NavigateCountChargebackSummary(e.Row, 3, grdVAMPRatio, 3);
                    // Year To Date (YTD) Count
                    NavigateCountChargebackSummary(e.Row, 4, grdVAMPRatio, 4);
                    // Prior Year To Date (YTD) Count
                    NavigateCountChargebackSummary(e.Row, 5, grdVAMPRatio, 6);
                }
                else if (HttpUtility.HtmlDecode(e.Row.Cells[0].Text.Trim()).Equals("Fraud (Counted)", StringComparison.OrdinalIgnoreCase))
                {
                    // Daily Count
                    NavigateCountFraud(e.Row, 1, grdVAMPRatio, 1);
                    // Month To Date (MTD) Count
                    NavigateCountFraud(e.Row, 2, grdVAMPRatio, 2);
                    // Prior Month To Date (MTD) Count
                    NavigateCountFraud(e.Row, 3, grdVAMPRatio, 3);
                    // Year To Date (YTD) Count
                    NavigateCountFraud(e.Row, 4, grdVAMPRatio, 4);
                    // Prior Year To Date (YTD) Count
                    NavigateCountFraud(e.Row, 5, grdVAMPRatio, 6);
                }
                else if (HttpUtility.HtmlDecode(e.Row.Cells[0].Text.Trim()).Equals("Total VAMP Count", StringComparison.OrdinalIgnoreCase))
                {
                    // Daily Count
                    NavigateCountFraud(e.Row, 1, grdVAMPRatio, 1);
                    // Month To Date (MTD) Count
                    NavigateCountFraud(e.Row, 2, grdVAMPRatio, 2);
                    // Prior Month To Date (MTD) Count
                    NavigateCountFraud(e.Row, 3, grdVAMPRatio, 3);
                    // Year To Date (YTD) Count
                    NavigateCountFraud(e.Row, 4, grdVAMPRatio, 4);
                    // Prior Year To Date (YTD) Count
                    NavigateCountFraud(e.Row, 5, grdVAMPRatio, 6);
                }
                else if (HttpUtility.HtmlDecode(e.Row.Cells[0].Text.Trim()).Equals("Transactions", StringComparison.OrdinalIgnoreCase))
                {
                    // Daily Count
                    NavigateCountBatchDepositSummary(e.Row, 1, grdVAMPRatio, 1);
                    // Month To Date (MTD) Count
                    NavigateCountBatchDepositSummary(e.Row, 2, grdVAMPRatio, 2);
                    // Prior Month To Date (MTD) Count
                    NavigateCountBatchDepositSummary(e.Row, 3, grdVAMPRatio, 3);
                    // Year To Date (YTD) Count
                    NavigateCountBatchDepositSummary(e.Row, 4, grdVAMPRatio, 4);
                    // Prior Year To Date (YTD) Count
                    NavigateCountBatchDepositSummary(e.Row, 5, grdVAMPRatio, 6);
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "VAMP Ratio:";
                e.Row.Cells[1].Text = (rs_vamp_ratio_data.DivideColumn("TodayCount", 3, 4) * 100.0).ToString("N2") + "%";
                e.Row.Cells[2].Text = (rs_vamp_ratio_data.DivideColumn("MTDCount", 3, 4) * 100.0).ToString("N2") + "%";
                e.Row.Cells[3].Text = (rs_vamp_ratio_data.DivideColumn("PrioMonthCount", 3, 4) * 100.0).ToString("N2") + "%";
                e.Row.Cells[4].Text = (rs_vamp_ratio_data.DivideColumn("YTDCount", 3, 4) * 100.0).ToString("N2") + "%";
                e.Row.Cells[5].Text = (rs_vamp_ratio_data.DivideColumn("PYTDCount", 3, 4) * 100.0).ToString("N2") + "%";
                break;

            default:

                break;
        }
    }

    protected void NavigateCountFraud(GridViewRow row, int cellIndex, GridView grid, int dt)
    {
        var link = (HyperLink)row.Cells[cellIndex].Controls[0];
        link.NavigateUrl = string.Empty;
        link.ForeColor = Constants.m_LinkNoData;
        link.Enabled = false;
    }

    protected void btnExportVAMPRatio_click(object sender, EventArgs e)
    {
        ExportVAMPRatio.BasicExportData("VAMP Ratio (Visa CNP Only) " + DateTime.Now.ToString("yyyy-MM-dd"), grdVAMPRatio);
    }
    #endregion

    #region " Pre-Resolved Summary "
    private void LoadPreresolvedSummary(string SettlePlatformMID, DateTime ReportDate)
    {
        this.cardListType = string.Empty;
        Hashtable prms = new Hashtable();

        prms.Add("@Date", ReportDate.Date);
        prms.Add("@MID", SettlePlatformMID);
        prms.Add("@CBTypeID", 1);

        this.grdPreresolvedSummary.DataSource = DataCCChargeback.GetPreresolvedDetailSummary(prms);
        this.grdPreresolvedSummary.DataBind();
    }

    protected void grdPreresolvedSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                // Daily
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[1].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[2].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Month To Date (MTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[3].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[4].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // Prior Month To Date (MTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[5].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[6].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Year To Date (YTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[7].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[8].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Prior Year To Date (YTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[9].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[10].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // this is for all card types
                this.cardListType += "," + this.grdPreresolvedSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString();

                this.prTTLDayCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TodayCount"));
                this.prTTLDayAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayAmount"));

                this.prTTLMTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MTDCount"));
                this.prTTLMTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDAmount"));

                this.prTTLPriorMonthCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PrioMonthCount"));
                this.prTTLPriorMonthAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PrioMonthAmount"));

                this.prTTLYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "YTDCount"));
                this.prTTLYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDAmount"));

                this.prTTLPYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PYTDCount"));
                this.prTTLPYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PYTDAmount"));

                for (int i = 2; i < 11; i = i + 2)
                {
                    HyperLink link1 = ((HyperLink)e.Row.Cells[i].Controls[0]);
                    if (link1.Text.IndexOf('(') != -1)
                    {
                        link1.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        link1.ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[1].Text = this.prTTLDayCnt.ToString("N0");
                e.Row.Cells[2].Text = this.prTTLDayAmt.ToString("c");
                e.Row.Cells[3].Text = this.prTTLMTDCnt.ToString("N0");
                e.Row.Cells[4].Text = this.prTTLMTDAmt.ToString("c");
                e.Row.Cells[5].Text = this.prTTLPriorMonthCnt.ToString("N0");
                e.Row.Cells[6].Text = this.prTTLPriorMonthAmt.ToString("c");
                e.Row.Cells[7].Text = this.prTTLYTDCnt.ToString("N0");
                e.Row.Cells[8].Text = this.prTTLYTDAmt.ToString("c");
                e.Row.Cells[9].Text = this.prTTLPYTDCnt.ToString("N0");
                e.Row.Cells[10].Text = this.prTTLPYTDAmt.ToString("c");

                for (int i = 2; i < 11; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.FromArgb(0, 200, 210); // Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void NavigateCountPreresolvedDetail(GridViewRow row, int cellIndex, GridView grid, int dt)
    {
        var link = (HyperLink)row.Cells[cellIndex].Controls[0];
        link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmPreresolvedDetail.aspx?ct=" + grid.DataKeys[row.DataItemIndex].Values[0].ToString() + "&dt=" + dt + "&rd=" + HttpUtility.UrlEncode(((DateTime)grid.DataKeys[row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
        link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
        link.Enabled = link.NavigateUrl != string.Empty;
    }

    protected void btnPreresolvedSummary_ExportClick(object sender, EventArgs e)
    {
        ExportPreresolvedSummary.BasicExportData("Pre-Resolved Summary " + DateTime.Now.ToString("yyyy-MM-dd"), grdPreresolvedSummary);
    }
    #endregion

    #region " Retrievals "

    private void LoadRetrievalSummary(string SettlePlatformMID, DateTime ReportDate)
    {
        this.cardListType = string.Empty;
        Hashtable prms = new Hashtable();

        prms.Add("@Date", ReportDate.Date);
        prms.Add("@MID", SettlePlatformMID);

        this.grdCCRetrievalsSummary.DataSource = DataCCRetrievals.GetRetrievalSummary(prms);
        this.grdCCRetrievalsSummary.DataBind();
    }

    protected void grdCCRetrievals_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[1].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[2].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Month To Date (MTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[3].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[4].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Prior Month To Date (MTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[5].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[6].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Year To Date (YTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[7].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[8].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                //Prior Year To Date (YTD)
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[9].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[10].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) > 0.00M ? "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString() + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy")) : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // this is for all card types
                this.cardListType += "," + this.grdCCRetrievalsSummary.DataKeys[e.Row.DataItemIndex].Values[0].ToString();

                this.rTTLDayCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TodayCount"));
                this.rTTLDayAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayAmount"));

                this.rTTLMTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MTDCount"));
                this.rTTLMTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDAmount"));

                this.rTTLPriorMonthCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PrioMonthCount"));
                this.rTTLPriorMonthAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PrioMonthAmount"));

                this.rTTLYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "YTDCount"));
                this.rTTLYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDAmount"));

                this.rTTLPYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PYTDCount"));
                this.rTTLPYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PYTDAmount"));

                for (int i = 2; i < 11; i = i + 2)
                {
                    HyperLink link1 = ((HyperLink)e.Row.Cells[i].Controls[0]);
                    if (link1.Text.IndexOf('(') != -1)
                    {
                        link1.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        link1.ForeColor = System.Drawing.Color.FromArgb(0, 200, 210); // Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[1].Text = this.rTTLDayCnt.ToString("N0");
                e.Row.Cells[2].Text = this.rTTLDayAmt.ToString("c");
                e.Row.Cells[3].Text = this.rTTLMTDCnt.ToString("N0");
                e.Row.Cells[4].Text = this.rTTLMTDAmt.ToString("c");
                e.Row.Cells[5].Text = this.rTTLPriorMonthCnt.ToString("N0");
                e.Row.Cells[6].Text = this.rTTLPriorMonthAmt.ToString("c");
                e.Row.Cells[7].Text = this.rTTLYTDCnt.ToString("N0");
                e.Row.Cells[8].Text = this.rTTLYTDAmt.ToString("c");
                e.Row.Cells[9].Text = this.rTTLPYTDCnt.ToString("N0");
                e.Row.Cells[10].Text = this.rTTLPYTDAmt.ToString("c");

                for (int i = 2; i < 11; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void btnExportRetrievals_Click(object sender, EventArgs e)
    {
        ExportRetrievals.BasicExportData("Retrieval Summary " + DateTime.Now.ToString("yyyy-MM-dd"), grdCCRetrievalsSummary);
    }
    #endregion

    #region " Transaction Deposits "

    private void LoadTransactionSummary(string SettlePlatformMID, DateTime ReportDate)
    {
        this.cardListType = string.Empty;
        Hashtable prms = new Hashtable();

        prms.Add("@Date", ReportDate.Date);
        prms.Add("@MID", SettlePlatformMID);

        if (UserSessions.CurrentMerchant.AchID > 1)
            prms.Add("@AchID", UserSessions.CurrentMerchant.AchID);

        // TOL REMOVE: comment out these lines if you're running on test.

        this.grdTransaction.DataSource = DataCCBatchDeposits.GetTransactionSummary(prms);
        this.grdTransaction.DataBind();
    }

    protected void grdTransaction_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string url = string.Empty;

        switch (e.Row.Cells[0].Text)
        {
            case "ACH":
                url = Constants.m_ACHURL;
                break;
            case "Adjustments":
                url = Constants.m_BatchAdjusmentURL;
                break;
            default:
                url = Constants.m_BatchDepositURL;
                break;
        }

        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                // Daily
                // DateTime.Now(-1) Days Count
                link = (HyperLink)e.Row.Cells[1].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // DateTime.Now(-1) Days Amount
                link = (HyperLink)e.Row.Cells[2].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ?
                            url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                            + "&dt=1&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                            + "&datetype=transDate"
                        : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Month To Date (MTD)
                link = (HyperLink)e.Row.Cells[3].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ?
                            url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                            + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                            + "&datetype=transDate"
                        : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[4].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ?
                            url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                            + "&dt=2&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                            + "&datetype=transDate"
                        : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Prior Month To Date (MTD)
                link = (HyperLink)e.Row.Cells[5].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[6].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=3&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Year To Date (YTD)
                link = (HyperLink)e.Row.Cells[7].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[8].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=4&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                //Prior Year To Date (YTD)
                link = (HyperLink)e.Row.Cells[9].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[10].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ?
                        url + "ct=" + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString()
                        + "&dt=6&rd=" + HttpUtility.UrlEncode(((DateTime)this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[1]).Date.ToString("MM/dd/yyyy"))
                        + "&datetype=transDate"
                    : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // this is for all card types
                this.cardListType += "," + this.grdTransaction.DataKeys[e.Row.DataItemIndex].Values[0].ToString();

                this.bdTTLDayCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TodayCount"));
                this.bdTTLDayAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TodayAmount"));

                this.bdTTLMTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MTDCount"));
                this.bdTTLMTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MTDAmount"));

                this.bdTTLPriorMonthCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PrioMonthCount"));
                this.bdTTLPriorMonthAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PrioMonthAmount"));

                this.bdTTLYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "YTDCount"));
                this.bdTTLYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "YTDAmount"));

                this.PYTDCnt += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PYTDCount"));
                this.PYTDAmt += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PYTDAmount"));

                for (int i = 2; i < 11; i = i + 2)
                {
                    HyperLink link1 = ((HyperLink)e.Row.Cells[i].Controls[0]);
                    if (link1.Text.IndexOf('(') != -1)
                    {
                        link1.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        link1.ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[1].Text = this.bdTTLDayCnt.ToString("N0");
                e.Row.Cells[2].Text = this.bdTTLDayAmt.ToString("c");
                e.Row.Cells[3].Text = this.bdTTLMTDCnt.ToString("N0");
                e.Row.Cells[4].Text = this.bdTTLMTDAmt.ToString("c");
                e.Row.Cells[5].Text = this.bdTTLPriorMonthCnt.ToString("N0");
                e.Row.Cells[6].Text = this.bdTTLPriorMonthAmt.ToString("c");
                e.Row.Cells[7].Text = this.bdTTLYTDCnt.ToString("N0");
                e.Row.Cells[8].Text = this.bdTTLYTDAmt.ToString("c");
                e.Row.Cells[9].Text = this.PYTDCnt.ToString("N0");
                e.Row.Cells[10].Text = this.PYTDAmt.ToString("c");

                for (int i = 2; i < 11; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.FromArgb(0, 200, 210);// Replaced Green by Ali for PXP-7932 to Change the Link Color #00C8D2
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void btnExportTrans_Click(object sender, EventArgs e)
    {
        ExportTrans.BasicExportData("Transaction Summary " + DateTime.Now.ToString("yyyy-MM-dd"), grdTransaction);
    }
    #endregion

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add Today
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Today
            oTableCell = new TableCell();
            oTableCell.Text = DateTime.Now.AddDays(-1).Date.ToString("MM/dd");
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

            //Add MTD
            oTableCell = new TableCell();
            oTableCell.Text = "Current MTD";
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

            //Add MTD
            oTableCell = new TableCell();
            oTableCell.Text = "Prior Month";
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

            ////Add YTD
            oTableCell = new TableCell();
            oTableCell.Text = "Current YTD";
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

            ////Add Prior YTD
            oTableCell = new TableCell();
            oTableCell.Text = "Prior Year";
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

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    //protected void btnExportPdf_Click(object sender, EventArgs e)
    //{
    //    FormHandler.ExportToPDF(grdTransaction, false, "ReportTransactionSummary");
    //}
}