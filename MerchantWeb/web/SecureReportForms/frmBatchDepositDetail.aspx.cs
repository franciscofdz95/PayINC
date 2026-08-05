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


public partial class frmBatchDepositDetail : frmBaseSearch
{

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        this.ct = CommonUtility.Util.if_s(Request.QueryString["ct"], "0");
        this.rd = CommonUtility.Util.if_s(Request.QueryString["rd"], "0");
        this.td = CommonUtility.Util.if_s(Request.QueryString["td"], "0");
        this.batch = CommonUtility.Util.if_s(Request.QueryString["batch"], "0");
        this.cardtype = CommonUtility.Util.if_s(Request.QueryString["cardtype"], "0");
        this.IsDailyBreakDown = CommonUtility.Util.if_b(Request.QueryString["IsDailyBreakDown"], false);

        if (Request.QueryString["dateType"] != null)
            this.dateType = Request.QueryString["dateType"].ToString();

        if (Request.QueryString["dt"] != null)
            this.dt = Request.QueryString["dt"].ToString();

        ExportBatchDepositDay.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExpExcelBatchDepositDay_Click);
        ExportBatchDepositDay.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(cboPageSize_SelectedIndexChanged);
        ExportBatchDepositMTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelBatchDepositMTD_Click);
        ExportBatchDepositYTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelBatchDepositYTD_Click);

    }

    private string _ct = "";
    public string ct
    {
        set { this._ct = value; }
        get { return this._ct; }
    }

    private string _dt = "";
    public string dt
    {
        set { this._dt = value; }
        get { return this._dt; }
    }

    private string _rd = "";
    public string rd
    {
        set { this._rd = value; }
        get { return this._rd; }
    }

    private string _td = "";
    public string td
    {
        set { this._td = value; }
        get { return this._td; }
    }

    private string _dateType = "";
    public string dateType
    {
        set { this._dateType = value; }
        get { return this._dateType; }
    }

    private string _batch = "";
    public string batch
    {
        set { this._batch = value; }
        get { return this._batch; }
    }

    private string _cardtype = "";
    public string cardtype
    {
        set { this._cardtype = value; }
        get { return this._cardtype; }
    }

    private bool _IsDailyBreakDown = false;
    public bool IsDailyBreakDown
    {
        set { this._IsDailyBreakDown = value; }
        get { return this._IsDailyBreakDown; }
    }

    private decimal cbTTLAmount = 0.00M;
    private int mtdTTLCount = 0;
    private decimal mtdTTLAmount = 0.00M;
    private int ytdTTLCount = 0;
    private decimal ytdTTLAmount = 0.00M;

    public decimal DataTableTotals
    {
        get
        {
            if (ViewState["DataTableTotals"] != null)
                return (decimal)ViewState["DataTableTotals"];
            else
                return 0;
        }
        set
        {
            ViewState["DataTableTotals"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Reports;
        this.Master.SetSideMenu = "Transaction Detail";

        window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

        if (!this.IsPostBack)
        {
            //Set the current page
            UserSessions.CurrentPage = "> " + UserSessions.CurrentModule + " > Batch Deposit Details";
            this.ViewStateCardType = ct;
            this.ViewStateDateType = dt;
            this.ViewStateReportDate = rd;
            this.ViewStateToDate = td;
            this.ViewStateBatch = batch;
            this.ViewStateCardTypeName = cardtype;
            this.ViewStateTypeDate = dateType;

            this.LoadBatchDepositDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate, this.ViewStateToDate);
        }

        this.PageSize = ExportBatchDepositDay.PageSizeValue;
    }

    private void LoadBatchDepositDetail(string SettlePlatformMID, string ct, string dt, string rd, string td)
    {
        string headerText = string.Empty, headerDate = string.Empty;
        string breadCrumb = string.Empty;
        int batchDetailRows = 0;
        DateTime reportDate = DataLayer.Field2Date(rd);
        DateTime toDate = DataLayer.Field2Date(td);

        Hashtable prms = new Hashtable();
        odsBatchDetails.FilterParameters.Clear();
        grdCCBatchDepositDetail.PageSize = this.PageSize;

        prms.Add("@MID", SettlePlatformMID);

        if (dt.Equals("0") || dt.Equals("1") || dt.Equals("5") || dt.Equals("7"))
        {
            prms.Add("@PageSize", this.PageSize);
            prms.Add("@CurrentPage", this.CurrentPage);

            if (this.SortOrder == string.Empty)
                prms["@SortOrder"] = "ReportDate";
            else
                prms["@SortOrder"] = this.SortOrder;

            prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);
        }

        headerDate = "Report Date: ";

        if (ViewStateTypeDate.ToUpper() == "TRANSDATE")
        {
            prms.Add("@DateSearchBy", "TransactionDate");
            headerDate = "Trans Date: ";
        }
        else if (ViewStateTypeDate.ToUpper() == "REPORTDATE")
        {
            prms.Add("@DateSearchBy", "ReportDate");
            headerDate = "Report Date: ";
        }
        else
            prms.Add("@DateSearchBy", ddlDateSearchBy.SelectedValue);


        if (ct.Equals("6") || !(ct.Equals("0")))
            pnlDetail.Visible = false;

        switch (ct)
        {
            case "0":  // Transaction Search
            case "6":
                breadCrumb = "Search ";

                break;

            case "1":  // VISA

                headerText += " for VISA ";
                breadCrumb = "VISA ";

                prms.Add("@CardTypeList", "1");

                break;

            case "2":  // MasterCard

                headerText += " for MASTERCARD ";
                breadCrumb = "MASTERCARD ";

                prms.Add("@CardTypeList", "2");

                break;

            case "3":  // AMERICAN EXPRESS

                headerText += " for AMERICAN EXPRESS ";
                breadCrumb = "AMERICAN EXPRESS ";
                prms.Add("@CardTypeList", "3");

                break;

            case "4":  // DISCOVER

                headerText += " for DISCOVER ";
                breadCrumb = "DISCOVER ";
                prms.Add("@CardTypeList", "4");

                break;

            case "5":  // DEBIT

                headerText += " for DEBIT ";
                breadCrumb = "DEBIT ";
                prms.Add("@CardTypeList", "5");

                break;

            default:   // ALL

                if (dt != "5" && ViewStateCardTypeName == string.Empty)
                {
                    headerText += " for All Card Types";
                    breadCrumb = "ALL CARD TYPES ";
                    if (ct != string.Empty)
                        prms.Add("@CardTypeList", ct);
                }
                else
                {
                    headerText += " for " + ViewStateCardTypeName.ToUpper();
                    breadCrumb = ViewStateCardTypeName.ToUpper();
                    prms.Add("@CardTypeList", ct);
                }
                break;
        }

        if (dt == "7")
        {
            pnlDetail.Visible = true;
            wdcFromDate.Value = this.ViewStateReportDate;
            wdcToDate.Value = this.ViewStateToDate;

            if (ct != "0")
                ListHandler.ListFindItem(ddlCardType, ct);
            else
                ddlCardType.SelectedIndex = 0;

            headerText = "";

            if (this.dateType.ToUpper() == "TRANSDATE")
                ListHandler.ListFindItem(ddlDateSearchBy, "TransactionDate");
            else
                ListHandler.ListFindItem(ddlDateSearchBy, "ReportDate");
        }

        switch (dt)
        {
            case "0": // Transaction Search  
            case "7":
                if (!string.IsNullOrEmpty(this.wteAuthCode.Text.Trim()))
                    prms.Add("@AuthCode", this.wteAuthCode.Text.Trim());

                if (!string.IsNullOrEmpty(this.tbxLastFour.Text.Trim()))
                    prms.Add("@CardNoLastFour", this.tbxLastFour.Text.Trim());

                if (!string.IsNullOrEmpty(this.wceTransAmount.Text.Trim()))
                {
                    string Temp = this.wceTransAmount.Text.Trim();
                    Temp = Temp.Replace("(", "-");
                    Temp = Temp.Replace(")", string.Empty);
                    prms.Add("@TransAmount", Temp);
                }

                if (!string.IsNullOrEmpty(this.txtDeviceID.Text.Trim()))
                    prms.Add("@DeviceID", this.txtDeviceID.Text.Trim());

                if (pnlDetail.Visible)
                {
                    if (!string.IsNullOrEmpty(this.txtBatchNumber.Text.Trim()))
                        prms.Add("@BatchNumber", this.txtBatchNumber.Text.Trim());
                }
                else
                    prms.Add("@BatchNumber", string.IsNullOrEmpty(this.ViewStateBatch) ? null : this.ViewStateBatch);

                if (this.ddlCardType.SelectedIndex != 0 && prms.ContainsKey("@CardTypeList") == false)
                    prms.Add("@CardTypeList", this.ddlCardType.SelectedValue);

                string transtype = string.Empty;
                foreach (ListItem lstItem in ddlTransType.Items)
                {
                    if (lstItem.Selected)
                        transtype += lstItem.Value + ",";
                }

                if (transtype.Length > 0)
                {
                    transtype = transtype.Remove(transtype.Length - 1);
                    prms.Add("@TransTypeList", transtype);
                }

                prms.Add("@FromDate", this.wdcFromDate.Value.ToString());

                if (Convert.ToDateTime(wdcFromDate.Value) == Convert.ToDateTime(wdcToDate.Value))
                    wdcToDate.Value = Convert.ToDateTime(Convert.ToDateTime(wdcToDate.Value).ToShortDateString() + " 23:59");

                prms.Add("@ToDate", this.wdcToDate.Value.ToString());
                prms.Add("@IsDailyBreakDown", IsDailyBreakDown);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsBatchDetails.FilterParameters.Add(prm, null);
                    else
                        odsBatchDetails.FilterParameters.Add(prm, prms[prm].ToString());
                }

                DataTableTotals = DataGridPaging.GetBatchDepositDetailTotals(prms);

                this.grdCCBatchDepositDetail.PageSize = this.PageSize;
                this.grdCCBatchDepositDetail.DataBind();

                batchDetailRows = DataGridPaging.GetBatchDepositDetailPagingCount(prms, this.PageSize, this.CurrentPage);

                this.pnlNoRecords.Visible = !(batchDetailRows > 0);
                this.pnlBatchDepositDay.Visible = (batchDetailRows > 0);

                if (pnlNoRecords.Visible)
                {
                    headerText = "";
                }

                lblRecordCount.Text = batchDetailRows.ToString();
                this.pnlBatchDepositMTD.Visible = false;
                this.pnlBatchDepositYTD.Visible = false;
                this.bcBreadCrumbs.SetBreadCrumbHome();

                this.ViewStateCardType = "0"; this.ViewStateDateType = "0"; this.ViewStateTypeDate = "";
                this.ViewStateReportDate = string.Empty; this.ViewStateToDate = string.Empty;

                break;

            case "1":  // DAILY

                headerText = headerDate + reportDate.Date.ToString("MM/dd/yyyy") + headerText;

                prms.Add("@FromDate", reportDate.Date);
                prms.Add("@ToDate", reportDate.Date.AddDays(1).AddSeconds(-1));
                if (pnlDetail.Visible)
                    prms.Add("@BatchNumber", txtBatchNumber.Text);
                else
                    prms.Add("@BatchNumber", string.IsNullOrEmpty(this.ViewStateBatch) ? null : this.ViewStateBatch);
                prms.Add("@IsDailyBreakDown", IsDailyBreakDown);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsBatchDetails.FilterParameters.Add(prm, null);
                    else
                        odsBatchDetails.FilterParameters.Add(prm, prms[prm].ToString());
                }

                DataTableTotals = DataGridPaging.GetBatchDepositDetailTotals(prms);

                this.grdCCBatchDepositDetail.DataBind();

                batchDetailRows = DataGridPaging.GetBatchDepositDetailPagingCount(prms, PageSize, CurrentPage);

                this.pnlNoRecords.Visible = !(batchDetailRows > 0);
                this.pnlBatchDepositDay.Visible = (batchDetailRows > 0);

                if (pnlNoRecords.Visible)
                {
                    headerText = "";
                }

                lblRecordCount.Text = batchDetailRows.ToString();

                this.pnlBatchDepositMTD.Visible = false;
                this.pnlBatchDepositYTD.Visible = false;

                breadCrumb += "(" + reportDate.Date.ToString("MM/dd/yyyy") + ")";

                if (!string.IsNullOrEmpty(this.ViewStateBatch) && !this.ViewStateBatch.Equals("0"))
                    breadCrumb = breadCrumb.Replace(')', ':') + this.ViewStateBatch + ")";

                break;

            case "2":  // MONTH TO DATE

                headerText = headerDate + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.Date.AddDays(1).AddSeconds(-1));

                this.grdCCBatchDepositMTD.DataSource = DataCCBatchDeposits.GetBatchDepositMTDSummary(prms);
                this.grdCCBatchDepositMTD.DataBind();

                this.CurrentPage = 1;
                this.pnlBatchDepositMTD.Visible = true;
                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";
                break;

            case "3":  // PRIOR MONTH DATE                                        

                reportDate = new DateTime(reportDate.AddMonths(-1).Year, reportDate.AddMonths(-1).Month, 1);
                headerText = headerDate + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.AddMonths(1).Date.AddSeconds(-1));

                this.CurrentPage = 1;
                this.grdCCBatchDepositMTD.DataSource = DataCCBatchDeposits.GetBatchDepositMTDSummary(prms);
                this.grdCCBatchDepositMTD.DataBind();

                this.pnlBatchDepositMTD.Visible = true;
                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";
                break;

            case "4":  // YEAR TO DATE

                headerText = headerDate + "Year " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, 1, 1));
                prms.Add("@ToDate", reportDate.Date.AddDays(1).AddSeconds(-1));

                this.grdCCBatchDepositYTD.DataSource = DataCCBatchDeposits.GetBatchDepositYTD(prms);
                this.grdCCBatchDepositYTD.DataBind();

                this.CurrentPage = 1;
                this.pnlBatchDepositYTD.Visible = true;
                breadCrumb += "(" + reportDate.Year + ")";
                break;

            case "5":  // From/To DATE

                headerText = headerDate + reportDate.Date.ToString("MM/dd/yyyy") + " to " + toDate.Date.ToString("MM/dd/yyyy") + headerText;

                prms.Add("@FromDate", reportDate.Date);
                prms.Add("@ToDate", toDate.Date.AddDays(1).AddSeconds(-1));
                prms.Add("@IsDailyBreakDown", IsDailyBreakDown);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsBatchDetails.FilterParameters.Add(prm, null);
                    else
                        odsBatchDetails.FilterParameters.Add(prm, prms[prm].ToString());
                }

                this.grdCCBatchDepositDetail.DataBind();

                batchDetailRows = DataGridPaging.GetBatchDepositDetailPagingCount(prms, PageSize, CurrentPage);
                this.pnlNoRecords.Visible = !(batchDetailRows > 0);
                this.pnlBatchDepositDay.Visible = (batchDetailRows > 0);
                if (pnlNoRecords.Visible)
                {
                    headerText = "";
                }
                lblRecordCount.Text = batchDetailRows.ToString();
                this.pnlBatchDepositMTD.Visible = false;
                this.pnlBatchDepositYTD.Visible = false;

                breadCrumb += "(" + reportDate.Date.ToString("MM/dd/yyyy") + " to " + toDate.Date.ToString("MM/dd/yyyy") + ")";

                break;

            case "6":  // Prior YEAR TO DATE

                headerText = headerDate + "Year " + Convert.ToString(reportDate.Year - 1) + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year - 1, 1, 1));
                prms.Add("@ToDate", new DateTime(reportDate.Year - 1, 12, 31));

                this.grdCCBatchDepositYTD.DataSource = DataCCBatchDeposits.GetBatchDepositYTD(prms);
                this.grdCCBatchDepositYTD.DataBind();

                this.CurrentPage = 1;
                this.pnlBatchDepositYTD.Visible = true;
                breadCrumb += "(" + Convert.ToString(reportDate.Year - 1) + ")";

                break;

            default:

                headerText += "Unknown";
                break;
        }

        this.lblReportType.Text = headerText;

        this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateDateType, breadCrumb, "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=" + this.ViewStateDateType + "&rd=" + HttpUtility.UrlEncode(this.ViewStateReportDate), this.ViewStateDateType);
    }

    protected void grdCCBatchDepositDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.cbTTLAmount = 0.00M;
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadBatchDepositDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate, this.ViewStateToDate);
    }

    protected void grdCCBatchDepositDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadBatchDepositDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate, this.ViewStateToDate);
    }

    protected void grdCCBatchDepositDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                this.cbTTLAmount = 0.00M;
                break;

            case DataControlRowType.DataRow:

                //LinkButton link1 = ((LinkButton)e.Row.Cells[7].FindControl("btnAmount"));
                Label link1 = ((Label)e.Row.Cells[8].FindControl("btnAmount"));
                link1.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount")).ToString("c");

                this.cbTTLAmount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"));
                if (link1.Text.IndexOf('(') != -1)
                {
                    link1.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    link1.ForeColor = System.Drawing.Color.Green;
                }

                e.Row.Cells[5].Attributes.Add("class", "text");
                e.Row.Cells[6].Attributes.Add("class", "text");

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Grand Totals:";
                e.Row.Cells[8].Text = this.DataTableTotals.ToString("c");
                e.Row.Cells[8].ForeColor = (e.Row.Cells[8].Text.IndexOf('(') != -1) ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                break;

            default:

                break;
        }
    }

    protected void grdCCBatchDepositDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;
        switch (e.CommandName)
        {
            case "Amount":
                if (grdCCBatchDepositDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    lblBatch.Text = grdRow.Cells[2].Text;
                    lblCardType.Text = grdRow.Cells[3].Text;
                    lblTransType.Text = grdRow.Cells[4].Text;
                    lblCardNumber.Text = grdCCBatchDepositDetail.DataKeys[grdRow.RowIndex].Values["CardNo"].ToString();

                    lblDate.Text = grdRow.Cells[1].Text;
                    lblAmount.Text = ((LinkButton)e.CommandSource).Text;
                    window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                break;
            default:
                break;
        }
    }

    protected void grdCCBatchDepositMTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:
                this.mtdTTLCount = 0;
                this.mtdTTLAmount = 0.00M;
                break;

            case DataControlRowType.DataRow:

                HyperLink link1 = null, link2 = null;

                link1 = (HyperLink)e.Row.Cells[0].Controls[0];
                link1.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=1&rd=" + HttpUtility.UrlEncode(link1.Text.Trim());

                link2 = (HyperLink)e.Row.Cells[1].Controls[0];
                link2.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&batch=" + HttpUtility.UrlEncode(link2.Text.Trim()) + "&dt=1&rd=" + HttpUtility.UrlEncode(link1.Text.Trim());

                this.mtdTTLCount += DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Count"));
                this.mtdTTLAmount += DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Amount"));

                if (e.Row.Cells[3].Text.IndexOf('(') != -1)
                {
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Green;
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[2].Text = this.mtdTTLCount.ToString();
                e.Row.Cells[3].Text = this.mtdTTLAmount.ToString("c");
                if (e.Row.Cells[3].Text.IndexOf('(') != -1)
                {
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Green;
                }

                break;

            default:
                break;
        }
    }

    protected void grdCCBatchDepositYTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:
                this.ytdTTLCount = 0;
                this.ytdTTLAmount = 0.00M;
                break;

            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];

                DateTime reportDate = DataLayer.Field2Date(this.ViewStateReportDate);
                reportDate = new DateTime(reportDate.Year, DataLayer.Field2Int(link.Text), 1);
                reportDate = reportDate.AddMonths(1).AddDays(-1);  // required because the month option needs FromDate to ToDate
                if (this.ViewStateDateType == "6")
                {
                    link.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=2&rd=" + HttpUtility.UrlEncode(reportDate.Date.AddYears(-1).ToString("MM/dd/yyyy"));
                }
                else
                {
                    link.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=2&rd=" + HttpUtility.UrlEncode(reportDate.Date.ToString("MM/dd/yyyy"));
                }

                link.Text = this.GetMonthString(DataLayer.Field2Int(link.Text));

                this.ytdTTLCount += DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Count"));
                this.ytdTTLAmount += DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Amount"));

                if (e.Row.Cells[2].Text.IndexOf('(') != -1)
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";
                e.Row.Cells[1].Text = this.ytdTTLCount.ToString();
                e.Row.Cells[2].Text = this.ytdTTLAmount.ToString("c");

                if (e.Row.Cells[2].Text.IndexOf('(') != -1)
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
                }

                break;

            default:

                break;
        }
    }

    private string ViewStateCardType
    {
        get
        {
            return ViewState["ct"].ToString();
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["ct"] = "1"; // this is for invalid ct parameter (defaults to visa)
            }
            else
            {
                if (!DataLayer.IsNumeric(value))
                    ViewState["ct"] = "1"; // this is for invalid dt parameter (defaults to visa)
                else
                    ViewState["ct"] = value;
            }
        }
    }

    private string ViewStateDateType
    {
        get
        {
            return ViewState["dt"].ToString();
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["dt"] = "1"; // this is for invalid dt parameter (defaults to daily)
            }
            else
            {
                if (!DataLayer.IsNumeric(value))
                    ViewState["dt"] = "1"; // this is for invalid dt parameter (defaults to daily)
                else
                    ViewState["dt"] = value;
            }
        }
    }

    private string ViewStateReportDate
    {
        get
        {
            return ViewState["rd"].ToString();
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["rd"] = DateTime.Now.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["rd"] = DateTime.Now.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["rd"] = value;
            }
        }
    }

    private string ViewStateToDate
    {
        get
        {
            return ViewState["td"].ToString();
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["td"] = Convert.ToDateTime(ViewStateReportDate).AddDays(1).AddSeconds(-1);  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["td"] = Convert.ToDateTime(ViewStateReportDate).AddDays(1).AddSeconds(-1);  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["td"] = value;
            }
        }
    }

    private string ViewStateBatch
    {
        get
        {
            if (ViewState["batch"] != null)
                return ViewState["batch"].ToString();
            else
                return "0";
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["batch"] = "0";
            }
            else
            {
                ViewState["batch"] = value;
            }
        }
    }

    private string ViewStateCardTypeName
    {
        get
        {
            if (ViewState["cardtype"] != null)
                return ViewState["cardtype"].ToString();
            else
                return "";
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["cardtype"] = "";
            }
            else
            {
                ViewState["cardtype"] = value;
            }
        }
    }

    private string ViewStateTypeDate
    {
        get
        {
            if (ViewState["DateType"] != null)
                return ViewState["DateType"].ToString();
            else
                return "";
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["DateType"] = "";
            }
            else
            {
                ViewState["DateType"] = value;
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

    protected void btnExpExcelBatchDepositYTD_Click(object sender, EventArgs e)
    {
        ExportBatchDepositYTD.BasicExportData("Batch Deposit " + this.lblReportType.Text.Replace("Report Date:", "").Trim(), grdCCBatchDepositYTD);
    }

    protected void btnExpExcelBatchDepositDay_Click(object sender, EventArgs e, int range)
    {
        string file = string.Empty;

        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link = (HyperLink)stack.Peek();

            if (link.Text.Contains("Search"))
                file = "Batch Deposit from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
            else
                file = "Batch Deposit " + this.lblReportType.Text.Replace("Report Date:", "").Replace("/", "-").Trim();
        }
        if (range == 1)
        {
            if (CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
            {
                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
                return;
            }

            this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
            this.CurrentPage = 1;
        }
        else
        {
            this.PageSize = ExportBatchDepositDay.PageSizeValue;
            this.CurrentPage = grdCCBatchDepositDetail.PageIndex + 1;
        }

        this.LoadBatchDepositDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate, this.ViewStateToDate);
        ExportBatchDepositDay.BasicExportData(file, grdCCBatchDepositDetail, false, 9);
        this.PageSize = ExportBatchDepositDay.PageSizeValue;
    }

    protected void btnExpExcelBatchDepositMTD_Click(object sender, EventArgs e)
    {
        ExportBatchDepositMTD.BasicExportData("Batch Deposit " + this.lblReportType.Text.Replace("Report Date:", "").Trim(), grdCCBatchDepositMTD);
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

    protected void odsBatchDetails_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsBatchDetails.FilterParameters)
        {
            prms.Add(prm.Name, prm.DefaultValue);
        }
        e.InputParameters[0] = prms;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        grdCCBatchDepositDetail.PageIndex = 0;
        this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateDateType, "search", "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=" + this.ViewStateDateType + "&rd=" + HttpUtility.UrlEncode(this.ViewStateReportDate), this.ViewStateDateType);
        this.LoadBatchDepositDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateCardType, ViewStateDateType, ViewStateReportDate, this.ViewStateToDate);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {
        this.CurrentPage = 1;
        this.PageSize = pageSize;
        grdCCBatchDepositDetail.PageIndex = 0;
        this.LoadBatchDepositDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate, this.ViewStateToDate);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        txtBatchNumber.Text = string.Empty;
        ddlTransType.SelectedIndex = -1;
        ddlCardType.SelectedIndex = -1;
        wceTransAmount.Text = string.Empty;
        wteAuthCode.Text = string.Empty;
        tbxLastFour.Text = string.Empty;
        pnlBatchDepositDay.Visible = false;
        pnlNoRecords.Visible = true;
        ExportBatchDepositDay.PageSizeSelectedIndex = 0;
        foreach (ListItem lstItem in ddlTransType.Items)
        {
            lstItem.Selected = true;
        }
    }

    //protected void btnExport_Click(object sender, EventArgs e)
    //{
    //    FormHandler.ExportToPDF(grdCCBatchDepositDetail, false, "ReportTransactionSummary");
    //}
}



