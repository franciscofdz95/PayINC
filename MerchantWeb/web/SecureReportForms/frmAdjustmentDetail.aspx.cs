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
using System.Data.SqlClient;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;

public partial class web_SecureHomeForms_frmAdjustmentDetail : frmBaseSearch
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
        this.rd = CommonUtility.Util.if_s(Request.QueryString["rd"], "0");
        this.td = CommonUtility.Util.if_s(Request.QueryString["td"], "0");

        ExportAdjustmentDay.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExpExcelAdjustmentDay_Click);
        ExportAdjustmentDay.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(cboPageSize_SelectedIndexChanged);
        ExportAdjustmentMTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelAdjustmentMTD_Click);
        ExportAdjustmentYTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelAdjustmentYTD_Click);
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


    public Dictionary<string,decimal> diTableTotals
    {
        get
        {
            if (ViewState["DataTable"] != null)
                return (Dictionary<string, decimal>)ViewState["DataTable"];
            else
                return null;
        }
        set
        {
            ViewState["DataTable"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Reports;
        this.Master.SetSideMenu = "Adjustment Detail";

        if (!this.IsPostBack)
        {
            UserSessions.CurrentPage = "> " + UserSessions.CurrentModule + " > Adjustment Details";
        }
        this.PageSize = ExportAdjustmentDay.PageSizeValue;
        this.ViewStateCardType = ct;
        this.ViewStateDateType = dt;
        this.ViewStateReportDate = rd;
        this.ViewStateToDate = td;

        window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        this.LoadAdjustmentDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    private void LoadAdjustmentDetail(string SettlePlatformMID, string ct, string dt, string rd)
    {
        string headerText = string.Empty;
        string breadCrumb = string.Empty;
        int totalRows = 0;

        DateTime reportDate = DataLayer.Field2Date(rd);

        Hashtable prms = new Hashtable();
        odsAdjustment.FilterParameters.Clear();
        this.grdCCAdjustmentDetail.PageSize = this.PageSize;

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
        }

        if (!ct.Equals("0"))
            pnlDetail.Visible = false;

        switch (ct)
        {
            case "0":  // Transaction Search

                breadCrumb = "Search ";

                break;

            case "20":  // Other Credits

                headerText += " for Other Credits ";
                breadCrumb = "Adjustments ";

                break;

            default:   // ALL

                break;
        }

        if (dt == "7")
        {
            pnlDetail.Visible = true;
            wdcFromDate.Value = this.ViewStateReportDate;
            wdcToDate.Value = this.ViewStateToDate;

            headerText = "";
        }

        string amt = string.Empty;
        switch (dt)
        {
            case "0": // Transaction Search                
            case "7":

                if (this.wceAmount.Text.Trim().IndexOf('(') != -1)
                {
                    amt = this.wceAmount.Text.Replace('(', '-');
                    amt = amt.Replace(')', ' ');
                }
                else
                {
                    amt = this.wceAmount.Text;
                }

                prms.Add("@Amount", string.IsNullOrEmpty(amt.Trim()) ? null : amt.Trim());
                amt = string.Empty;
                if (this.wceNetAmount.Text.Trim().IndexOf('(') != -1)
                {
                    amt = this.wceNetAmount.Text.Replace('(', '-');
                    amt = amt.Replace(')', ' ');
                }
                else
                    amt = this.wceNetAmount.Text;
                prms.Add("@NetAmount", string.IsNullOrEmpty(amt.Trim()) ? null : amt.Trim());
                prms.Add("@FromDate", this.wdcFromDate.Value.ToString());
                prms.Add("@ToDate", this.wdcToDate.Value.ToString());

                if (ReferenceNumber.Text != string.Empty)
                    prms.Add("@ReferenceID", ReferenceNumber.Text);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsAdjustment.FilterParameters.Add(prm, null);
                    else
                        odsAdjustment.FilterParameters.Add(prm, prms[prm].ToString());
                }

                diTableTotals = DataGridPaging.GetAdjustmentDetailTotals(prms); 

                this.grdCCAdjustmentDetail.DataBind();

                totalRows = DataGridPaging.GetAdjustmentDetailPagingCount(prms, PageSize, CurrentPage);
                pnlNoRecords.Visible = !(totalRows > 0);
                pnlAdjustmentDay.Visible = (totalRows > 0);

                if (pnlNoRecords.Visible)
                    headerText = " ";
                lblRecordCount.Text = totalRows.ToString();

                this.pnlAdjustmentMTD.Visible = false;
                this.pnlAdjustmentYTD.Visible = false;
                this.bcBreadCrumbs.SetBreadCrumbHome();

                this.ViewStateCardType = "0"; this.ViewStateDateType = "0";
                this.ViewStateReportDate = string.Empty; this.ViewStateToDate = string.Empty;

                break;

            case "1":  // DAILY

                headerText = "Report Date: " + reportDate.Date.ToString("MM/dd/yyyy") + headerText;

                prms.Add("@FromDate", reportDate.Date);
                prms.Add("@ToDate", reportDate.Date);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsAdjustment.FilterParameters.Add(prm, null);
                    else
                        odsAdjustment.FilterParameters.Add(prm, prms[prm].ToString());
                }

                diTableTotals = DataGridPaging.GetAdjustmentDetailTotals(prms);

                this.grdCCAdjustmentDetail.DataBind();

                totalRows = DataGridPaging.GetAdjustmentDetailPagingCount(prms, PageSize, CurrentPage);

                pnlNoRecords.Visible = !(totalRows > 0);
                pnlAdjustmentDay.Visible = (totalRows > 0);
                if (pnlNoRecords.Visible)
                    headerText = " ";

                lblRecordCount.Text = totalRows.ToString();
                breadCrumb += "(" + reportDate.Date.ToString("MM/dd/yyyy") + ")";

                break;

            case "2":  // MONTH TO DATE

                headerText = "Report Date: " + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.Date);

                this.grdCCAdjustmentMTD.DataSource = DataCCBatchDeposits.GetAdjustmentMTD(prms);
                this.grdCCAdjustmentMTD.DataBind();

                this.CurrentPage = 1;
                this.pnlAdjustmentMTD.Visible = true;
                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";
                break;

            case "3":  // PRIOR MONTH DATE                                        

                reportDate = new DateTime(reportDate.AddMonths(-1).Year, reportDate.AddMonths(-1).Month, 1);
                headerText = "Report Date: " + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.AddMonths(1).AddDays(-1).Date);

                this.grdCCAdjustmentMTD.DataSource = DataCCBatchDeposits.GetAdjustmentMTD(prms);
                this.grdCCAdjustmentMTD.DataBind();

                this.CurrentPage = 1;
                this.pnlAdjustmentMTD.Visible = true;
                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";
                break;

            case "4":  // YEAR TO DATE

                headerText = "Report Date: Year " + reportDate.Year + headerText;
                prms.Add("@FromDate", new DateTime(reportDate.Year, 1, 1));
                prms.Add("@ToDate", reportDate);

                this.grdCCAdjustmentYTD.DataSource = DataCCBatchDeposits.GetAdjustmentYTD(prms);
                this.grdCCAdjustmentYTD.DataBind();
                this.CurrentPage = 1;
                this.pnlAdjustmentYTD.Visible = true;
                breadCrumb += "(" + reportDate.Year + ")";
                break;

            default:

                headerText += "Unknown";
                break;
        }

        this.lblReportType.Text = headerText;

        this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateDateType, breadCrumb, "~/web/SecureReportForms/frmAdjustmentDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=" + this.ViewStateDateType + "&rd=" + HttpUtility.UrlEncode(this.ViewStateReportDate), this.ViewStateDateType);
    }

    private object ConvertSortDirectionToSql(SortDirection direction)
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

    protected void grdCCAdjustmentDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                e.Row.Cells[11].Attributes.Add("class", "text");

                Label link1 = ((Label)e.Row.Cells[6].FindControl("btnAmount"));
                link1.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "NetAmount")).ToString("c");

                if (link1.Text.IndexOf('(') != -1)
                {
                    link1.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    link1.ForeColor = System.Drawing.Color.Green;
                }

                for (int i = 1; i < e.Row.Cells.Count - 1; i++)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Green;
                    }
                }

                break;

            case DataControlRowType.Footer:

                //e.Row.Cells[0].Text = "Totals:";
                //e.Row.Cells[1].Text = this.cbTTLAmount.ToString("c");
                //e.Row.Cells[2].Text = this.cbTTLRtnAmount.ToString("c");
                //e.Row.Cells[3].Text = this.cbTTLPmtAmount.ToString("c");
                //e.Row.Cells[4].Text = this.cbTTLPPDAmount.ToString("c");
                //e.Row.Cells[5].Text = this.cbTTLDiscAmount.ToString("c");
                //e.Row.Cells[6].Text = this.cbTTLNetAmount.ToString("c");

                if (this.diTableTotals != null && this.diTableTotals.Count > 0)
                {
                    e.Row.Cells[0].Text = "Grand Totals:";

                    e.Row.Cells[1].Text = diTableTotals["TotalAmount"].ToString("c");
                    e.Row.Cells[2].Text = diTableTotals["TotalReturnAmount"].ToString("c");
                    e.Row.Cells[3].Text = diTableTotals["TotalPaymentsAmount"].ToString("c");
                    e.Row.Cells[4].Text = diTableTotals["TotalPrepaidDiscount"].ToString("c");
                    e.Row.Cells[5].Text = diTableTotals["TotalDiscountAmount"].ToString("c");
                    e.Row.Cells[6].Text = diTableTotals["TotalNetAmount"].ToString("c");
                    
                }

                for (int i = 1; i < e.Row.Cells.Count - 1; i++)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Green;
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void grdCCAdjustmentDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;
        switch (e.CommandName)
        {
            case "Amount":
                if (grdCCAdjustmentDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    lblCardNumber.Text = grdCCAdjustmentDetail.DataKeys[grdRow.RowIndex].Values["CardNo"].ToString();
                    lblAdjType.Text = grdCCAdjustmentDetail.DataKeys[grdRow.RowIndex].Values["AdjustmentType"].ToString();
                    lblMerType.Text = grdCCAdjustmentDetail.DataKeys[grdRow.RowIndex].Values["Merchant"].ToString();
                    lblReferenceNumber.Text = grdCCAdjustmentDetail.DataKeys[grdRow.RowIndex].Values["BatchLocation"].ToString();
                    lblRetAmount.Text = grdRow.Cells[2].Text;
                    lblPayAmount.Text = grdRow.Cells[3].Text;
                    lblDiscount.Text = grdRow.Cells[4].Text;
                    lblDisAmount.Text = grdRow.Cells[5].Text;
                    lblAmount.Text = grdRow.Cells[1].Text;
                    lblDate.Text = grdRow.Cells[0].Text;
                    lblNetAmount.Text = ((LinkButton)e.CommandSource).Text;
                    window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                break;
            default:
                break;
        }
    }

    protected void grdCCAdjustmentMTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];
                link.NavigateUrl = "~/web/SecureReportForms/frmAdjustmentDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=1&rd=" + HttpUtility.UrlEncode(link.Text.Trim());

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

    protected void grdCCAdjustmentYTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];

                DateTime reportDate = DataLayer.Field2Date(this.ViewStateReportDate);
                reportDate = new DateTime(reportDate.Year, DataLayer.Field2Int(link.Text), 1);
                reportDate = reportDate.AddMonths(1).AddDays(-1);  // required because the month option needs FromDate to ToDate               
                link.NavigateUrl = "~/web/SecureReportForms/frmAdjustmentDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=2&rd=" + HttpUtility.UrlEncode(reportDate.Date.ToString("MM/dd/yyyy"));
                link.Text = this.GetMonthString(DataLayer.Field2Int(link.Text));

                this.ytdTTLCount += DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Count"));
                this.ytdTTLAmount += DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "NetAmount"));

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
                ViewState["td"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["td"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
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

    protected void btnExpExcelAdjustmentDay_Click(object sender, EventArgs e, int range)
    {
        string file = string.Empty;

        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link = (HyperLink)stack.Peek();

            if (link.Text.Contains("Search"))
                file = "Adjustment Detail from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
            else
                file = "Adjustment Detail " + this.lblReportType.Text.Replace("Report Date:", "").Replace("/", "-").Trim();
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
            this.PageSize = ExportAdjustmentDay.PageSizeValue;
            this.CurrentPage = grdCCAdjustmentDetail.PageIndex + 1;
        }
        this.LoadAdjustmentDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
        this.PageSize = ExportAdjustmentDay.PageSizeValue;
        ExportAdjustmentDay.BasicExportData(file, this.grdCCAdjustmentDetail);
    }

    protected void btnExpExcelAdjustmentMTD_Click(object sender, EventArgs e)
    {
        ExportAdjustmentMTD.BasicExportData("Adjustment Detail " + this.lblReportType.Text.Replace("Report Date:", "").Trim(), this.grdCCAdjustmentMTD);
    }

    protected void btnExpExcelAdjustmentYTD_Click(object sender, EventArgs e)
    {
        ExportAdjustmentYTD.BasicExportData("Adjustment Detail " + this.lblReportType.Text.Replace("Report Date:", "").Trim(), this.grdCCAdjustmentYTD);
    }

    protected void grdCCAdjustmentDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadAdjustmentDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void grdCCAdjustmentDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadAdjustmentDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void odsAdjustment_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsAdjustment.FilterParameters)
        {
            prms.Add(prm.Name, prm.DefaultValue);
        }
        e.InputParameters[0] = prms;
    }

    protected void btnSearch_CLick(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        grdCCAdjustmentDetail.PageIndex = 0;
        this.LoadAdjustmentDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateCardType, ViewStateDateType, ViewStateReportDate);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {
        this.CurrentPage = 1;
        this.PageSize = pageSize;
        grdCCAdjustmentDetail.PageIndex = 0;
        this.LoadAdjustmentDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wceAmount.Text = string.Empty;
        this.wceNetAmount.Text = string.Empty;
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        ReferenceNumber.Text = string.Empty;
        pnlAdjustmentDay.Visible = false;
        pnlNoRecords.Visible = true;
        ExportAdjustmentDay.PageSizeSelectedIndex = 0;
    }
}

