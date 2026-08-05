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

public partial class frmRetrivalDetail : frmBaseSearch
{
    private int mtdTTLCount = 0;
    private decimal mtdTTLAmount = 0.00M;
    private int ytdTTLCount = 0;
    private decimal ytdTTLAmount = 0.00M;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        this.ct = CommonUtility.Util.if_s(Request.QueryString["ct"], "0");
        this.dt = CommonUtility.Util.if_s(Request.QueryString["dt"], "0");
        this.rd = CommonUtility.Util.if_s(Request.QueryString["rd"], "");
        this.td = CommonUtility.Util.if_s(Request.QueryString["td"], "");

        ExportRetrievalsDay.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExpExcelRetrievalsDay_Click);
        ExportRetrievalsDay.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(btnExpExcelRetrievalsDay_Click);
        ExportRetrievalsMTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelRetrievalsMTD_Click);
        ExportRetrievalsYTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelRetrievalsYTD_Click);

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
        this.Master.SetSideMenu = "Retrieval Detail";

        this.PageSize = ExportRetrievalsDay.PageSizeValue;
        this.ViewStateCardType = Request.QueryString["ct"];
        this.ViewStateDateType = Request.QueryString["dt"];
        this.ViewStateReportDate = Request.QueryString["rd"];

        window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

        this.LoadRetrievalDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = ExportRetrievalsDay.PageSizeValue;
        grdCCRetrievalDetail.PageIndex = 0;
        this.LoadRetrievalDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    private void LoadRetrievalDetail(string SettlePlatformMID, string ct, string dt, string rd)
    {
        string headerText = string.Empty;
        string breadCrumb = string.Empty;
        int retrievalRows = 0;

        DateTime reportDate = DataLayer.Field2Date(rd);

        Hashtable prms = new Hashtable();
        odsRetrieval.FilterParameters.Clear();
        this.grdCCRetrievalDetail.PageSize = this.PageSize;

        prms.Add("@MID", SettlePlatformMID);

        if (dt.Equals("0") || dt.Equals("1") || dt.Equals("7"))
        {
            prms.Add("@PageSize", this.PageSize);
            prms.Add("@CurrentPage", this.CurrentPage);

            if (this.SortOrder == string.Empty)
                prms["@SortOrder"] = "ReportDate";
            else
                prms["@SortOrder"] = this.SortOrder;

            prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);
            grdCCRetrievalDetail.PageSize = this.PageSize;
        }

        if (!ct.Equals("0"))
            pnlDetail.Visible = false;

        switch (ct)
        {
            case "0":  // Transaction Search

                breadCrumb = "Search ";

                break;

            case "1":  // VISA

                headerText += " for VISA ";
                breadCrumb = "VISA ";
                prms.Add("@CardTypeList", "1");

                break;
            case "2":  // MASTERCARD

                headerText += " for MASTERCARD ";
                breadCrumb = "MASTERCARD ";
                prms.Add("@CardTypeList", "2");

                break;
            case "3":  // AMEX

                headerText += " for AMEX ";
                breadCrumb = "AMEX ";
                prms.Add("@CardTypeList", "3");

                break;
            default:   // ALL

                headerText += " for All Card Types";
                breadCrumb = "ALL CARD TYPES ";
                prms.Add("@CardTypeList", ct);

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
        }

        switch (dt)
        {
            case "0": // Transaction Search                
            case "7":

                prms.Add("@CardNoLastFour", string.IsNullOrEmpty(this.tbxLastFour.Text.Trim()) ? null : this.tbxLastFour.Text.Trim());
                prms.Add("@Amount", string.IsNullOrEmpty(this.wceTransAmount.Text.Trim()) ? null : this.wceTransAmount.Text.Trim());

                if (this.ddlCardType.SelectedIndex != 0 && prms.ContainsKey("@CardTypeList") == false)
                    prms.Add("@CardTypeList", this.ddlCardType.SelectedValue);

                prms.Add("@FromDate", this.wdcFromDate.Value.ToString());
                prms.Add("@ToDate", this.wdcToDate.Value.ToString());

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsRetrieval.FilterParameters.Add(prm, null);
                    else
                        odsRetrieval.FilterParameters.Add(prm, prms[prm].ToString());
                }

                DataTableTotals = DataGridPaging.GetRetrievalDetailTotals(prms);

                this.grdCCRetrievalDetail.DataBind();

                retrievalRows = DataGridPaging.GetRetrievalDetailPagingCount(prms, this.PageSize, this.CurrentPage);

                this.pnlRetrievalDay.Visible = (retrievalRows > 0);
                this.pnlNoRecords.Visible = !(retrievalRows > 0);
                if (pnlNoRecords.Visible)
                    headerText = "";

                lblRecordCount.Text = retrievalRows.ToString();

                this.pnlRetrievalMTD.Visible = false;
                this.pnlRetrievalYTD.Visible = false;

                this.bcBreadCrumbs.SetBreadCrumbHome();

                this.ViewStateCardType = "0"; this.ViewStateDateType = "0"; this.ViewStateReportDate = string.Empty; this.ViewStateToDate = string.Empty;

                break;

            case "1":  // DAILY

                headerText = "Report Date: " + reportDate.Date.ToString("MM/dd/yyyy") + headerText;

                prms.Add("@FromDate", reportDate.Date);
                prms.Add("@ToDate", reportDate.Date);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsRetrieval.FilterParameters.Add(prm, null);
                    else
                        odsRetrieval.FilterParameters.Add(prm, prms[prm].ToString());
                }

                DataTableTotals = DataGridPaging.GetRetrievalDetailTotals(prms);

                this.grdCCRetrievalDetail.DataBind();

                retrievalRows = DataGridPaging.GetRetrievalDetailPagingCount(prms, this.PageSize, this.CurrentPage);

                this.pnlRetrievalDay.Visible = (retrievalRows > 0);
                this.pnlNoRecords.Visible = !(retrievalRows > 0);
                if (pnlNoRecords.Visible)
                    headerText = "";

                lblRecordCount.Text = retrievalRows.ToString();
                breadCrumb += "(" + reportDate.Date.ToString("MM/dd/yyyy") + ")";

                break;

            case "2":  // MONTH TO DATE

                headerText = "Report Date: " + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.Date);

                this.grdCCRetrievalMTD.DataSource = DataCCRetrievals.GetRetrievalMTD(prms);
                this.grdCCRetrievalMTD.DataBind();

                this.pnlRetrievalMTD.Visible = true;

                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";

                break;

            case "3":  // PRIOR MONTH DATE                                        

                reportDate = new DateTime(reportDate.AddMonths(-1).Year, reportDate.AddMonths(-1).Month, 1);
                headerText = "Report Date: " + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.AddMonths(1).AddDays(-1).Date);

                this.grdCCRetrievalMTD.DataSource = DataCCRetrievals.GetRetrievalMTD(prms);
                this.grdCCRetrievalMTD.DataBind();

                this.pnlRetrievalMTD.Visible = true;

                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";

                break;

            case "4":  // YEAR TO DATE

                headerText = "Report Date: Year " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, 1, 1));
                prms.Add("@ToDate", reportDate);

                this.grdCCRetrievalYTD.DataSource = DataCCRetrievals.GetRetrievalYTD(prms);
                this.grdCCRetrievalYTD.DataBind();

                this.pnlRetrievalYTD.Visible = true;

                breadCrumb += "(" + reportDate.Year + ")";

                break;

            default:

                headerText += "Unknown";
                break;
        }

        this.lblReportType.Text = headerText;

        this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateDateType, breadCrumb, "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=" +
                      this.ViewStateDateType + "&rd=" + HttpUtility.UrlEncode(this.ViewStateReportDate), this.ViewStateDateType);
    }

    protected void grdCCRetrievalDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                e.Row.Cells[3].Attributes.Add("class", "text");

                Label link1 = ((Label)e.Row.Cells[8].FindControl("btnAmount"));
                link1.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount")).ToString("c");

                if (link1.Text.IndexOf('(') != -1)
                {
                    link1.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    link1.ForeColor = System.Drawing.Color.Green;
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Grand Totals:";
                e.Row.Cells[7].Text = this.DataTableTotals.ToString("c");
                e.Row.Cells[7].ForeColor = (e.Row.Cells[7].Text.IndexOf('(') != -1) ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                break;

            default:

                break;
        }
    }

    protected void grdCCRetrievalDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "Amount":
                if (grdCCRetrievalDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    lblDate.Text = grdRow.Cells[1].Text;
                    lblPDate.Text = grdRow.Cells[2].Text;
                    lblReqType.Text = grdRow.Cells[4].Text;
                    lblCardType.Text = grdRow.Cells[5].Text;
                    lblCardNumber.Text = grdCCRetrievalDetail.DataKeys[grdRow.RowIndex].Values["CardNo"].ToString();
                    lblAmount.Text = ((LinkButton)e.CommandSource).Text;
                    window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                break;
            default:
                break;
        }
    }

    protected void grdCCRetrievalMTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];
                link.NavigateUrl = "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=1&rd=" + HttpUtility.UrlEncode(link.Text.Trim());
                this.CurrentPage = 1;

                this.mtdTTLCount += DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Count"));
                this.mtdTTLAmount += DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Amount"));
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
                e.Row.Cells[1].Text = this.mtdTTLCount.ToString();
                e.Row.Cells[2].Text = this.mtdTTLAmount.ToString("c");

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

    protected void grdCCRetrievalYTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];

                DateTime reportDate = DataLayer.Field2Date(this.ViewStateReportDate);
                reportDate = new DateTime(reportDate.Year, DataLayer.Field2Int(link.Text), 1);
                reportDate = reportDate.AddMonths(1).AddDays(-1);  // required because the month option needs FromDate to ToDate
                this.CurrentPage = 1;
                link.NavigateUrl = "~/web/SecureReportForms/frmRetrievalDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=2&rd=" + HttpUtility.UrlEncode(reportDate.Date.ToString("MM/dd/yyyy"));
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
            if (ViewState["rd"] != null)
                return ViewState["rd"].ToString();
            else
                return DateTime.Now.Date.ToString();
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

    private string ViewStateToDate
    {
        get
        {
            if (ViewState["td"] != null)
                return ViewState["td"].ToString();
            else
                return DateTime.Now.Date.ToString();
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["td"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["td"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["td"] = value;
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

    protected void btnExpExcelRetrievalsDay_Click(object sender, EventArgs e, int range)
    {
        string file = string.Empty;

        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link = (HyperLink)stack.Peek();

            if (link.Text.Contains("Search"))
                file = "Retrievals from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-") + ".xls";
            else
                file = "Retrievals " + this.lblReportType.Text.Replace("Report Date:", "").Replace("/", "-").Trim() + ".xls";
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
            this.PageSize = ExportRetrievalsDay.PageSizeValue;
            this.CurrentPage = grdCCRetrievalDetail.PageIndex + 1;
        }

        this.LoadRetrievalDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
        this.PageSize = ExportRetrievalsDay.PageSizeValue;

        ExportRetrievalsDay.BasicExportData(file, grdCCRetrievalDetail);
    }

    protected void btnExpExcelRetrievalsMTD_Click(object sender, EventArgs e)
    {
        FormHandler.Export2Excel("Retrievals " + this.lblReportType.Text.Replace("Report Date:", "").Trim() + ".xls", grdCCRetrievalMTD);

    }

    protected void btnExpExcelRetrievalsYTD_Click(object sender, EventArgs e)
    {
        FormHandler.Export2Excel("Retrievals " + this.lblReportType.Text.Replace("Report Date:", "").Trim() + ".xls", grdCCRetrievalYTD);
    }

    protected void grdCCRetrievalDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadRetrievalDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void grdCCRetrievalDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadRetrievalDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void odsRetrieval_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsRetrieval.FilterParameters)
        {
            prms.Add(prm.Name, prm.DefaultValue);
        }
        e.InputParameters[0] = prms;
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

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {
        this.CurrentPage = 1;
        this.PageSize = pageSize;
        grdCCRetrievalDetail.PageIndex = 0;
        this.LoadRetrievalDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        tbxLastFour.Text = string.Empty;
        ddlCardType.SelectedIndex = 0;
        wceTransAmount.Text = string.Empty;
        pnlRetrievalDay.Visible = false;
        pnlNoRecords.Visible = true;
        ExportRetrievalsDay.PageSizeSelectedIndex = 0;
    }
}