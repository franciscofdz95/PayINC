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

public partial class frmChargebackDetail : frmBaseSearch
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

        ExportChargebackDay.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExpExcelChargebackDay_Click);
        ExportChargebackDay.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(cboPageSize_SelectedIndexChanged);
        ExportChargebackMTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelChargebackMTD_Click);
        ExportChargebackYTD.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelChargebackYTD_Click);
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
        this.Master.SetSideMenu = "Chargeback Detail";

        if (!this.IsPostBack)
        {
            UserSessions.CurrentPage = "> " + UserSessions.CurrentModule + " > Charge Back Details";
            this.ViewStateCardType = this.ct;
            this.ViewStateDateType = this.dt;
            this.ViewStateReportDate = this.rd;
            this.ViewStateToDate = this.td;

            this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
        }

        this.PageSize = ExportChargebackDay.PageSizeValue;
        window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        grdCCChargebackDetail.PageIndex = 0;
        this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void odsChargeBack_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsChargeBack.FilterParameters)
        {
            prms.Add(prm.Name, prm.DefaultValue);
        }
        e.InputParameters[0] = prms;
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {
        this.CurrentPage = 1;
        this.PageSize = pageSize;
        grdCCChargebackDetail.PageIndex = 0;
        this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        wteAuthCode.Text = string.Empty;
        tbxLastFour.Text = string.Empty;
        wceTransAmount.Text = string.Empty;
        this.ddlCardType.SelectedIndex = 0;
        this.ddlTransType.SelectedIndex = 0;
        this.ddlCBType.SelectedIndex = 0;
        pnlChargebackDay.Visible = false;
        pnlNoRecords.Visible = true;
        //Code changes done for PXP-15076 by koshlendra Start
        this.CaseNumber.Text = string.Empty;
        this.ReferenceNumber.Text = string.Empty;
        //Code changes done for PXP-15076 by koshlendra End
        ExportChargebackDay.PageSizeSelectedIndex = 0;


    }

    protected void grdCCChargebackDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                e.Row.Cells[2].Attributes.Add("class", "text");
                e.Row.Cells[3].Attributes.Add("class", "text");

                Label link1 = ((Label)e.Row.Cells[9].FindControl("btnAmount"));
                decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "CBAmount"));

                // explaination: the data we get from first data is generally all postive amounts, unless it is a reversal.
                // since we want to keep the amounts in perspective of the merchant, we "reverse" it for type 1 and type 3
                // so show that money was removed from their account.
                if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CBType")) == 1 || Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CBType")) == 3)
                {
                    amt = amt * -1;
                }

                link1.ForeColor = (amt < 0) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
                link1.Text = amt.ToString("c");

                Label myCN = (Label)e.Row.FindControl("lblCardNumber");

                if (myCN != null)
                {
                    if (myCN.Text.Length > 4)
                    {
                        myCN.Text = string.Format("....{0}", myCN.Text.Substring(myCN.Text.Length - 4, 4));
                    }
                }

                Literal liCard = (Literal)e.Row.FindControl("litCard");

                string card_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CardTypeID"));

                if (card_type != "0")
                {
                    liCard.Text = string.Format("<div style='background-image:url({1}images/vmad.jpg)' class='cardlogo LOGO{0}'></div>", card_type, WebUtil.GetBaseUrl());
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Grand Totals:";
                e.Row.Cells[9].Text = this.DataTableTotals.ToString("c");
                e.Row.Cells[9].ForeColor = (e.Row.Cells[9].Text.IndexOf('(') != -1) ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                break;

            default:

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
                if (grdCCChargebackDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    lblCaseNumber.Text = grdRow.Cells[2].Text;
                    lblCardType.Text = grdRow.Cells[4].Text;
                    lblTransType.Text = grdRow.Cells[5].Text;
                    lblCardNumber.Text = grdCCChargebackDetail.DataKeys[grdRow.RowIndex].Values["CardNo"].ToString();
                    lblChargebackType.Text = grdRow.Cells[7].Text;
                    lblDate.Text = grdRow.Cells[1].Text;
                    lblAmount.Text = ((LinkButton)e.CommandSource).Text;
                    window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                break;


            default:
                break;
        }
    }

    protected void grdCCChargebackDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void grdCCChargebackMTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];
                link.NavigateUrl = "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=1&rd=" + HttpUtility.UrlEncode(link.Text.Trim());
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

    protected void grdCCChargebackYTD_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                HyperLink link = null;

                link = (HyperLink)e.Row.Cells[0].Controls[0];

                DateTime reportDate = DataLayer.Field2Date(this.ViewStateReportDate);
                reportDate = new DateTime(reportDate.Year, DataLayer.Field2Int(link.Text), 1);
                reportDate = reportDate.AddMonths(1).AddDays(-1);  // required because the month option needs FromDate to ToDate

                //DM-4173
                var param_dt = 2;
                if (!string.IsNullOrEmpty(ViewStateDateType) && ViewStateDateType == "6")
                {
                    param_dt = 3;
                    reportDate = reportDate.AddYears(-1).AddMonths(1);  // required because the month option needs FromDate to ToDate
                }
                //DM-4173

                link.NavigateUrl = "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=" + param_dt + "&rd=" + HttpUtility.UrlEncode(reportDate.Date.ToString("MM/dd/yyyy"));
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

    protected void grdCCChargebackDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void btnExpExcelChargebackDay_Click(object sender, EventArgs e, int range)
    {
        string file = string.Empty;

        ToggleHiddenFields(grdCCChargebackDetail, true);

        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link = (HyperLink)stack.Peek();

            if (link.Text.Contains("Search"))
                file = "Chargebacks from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
            else
                file = "Chargebacks " + this.lblReportType.Text.Replace("Report Date:", "").Replace("/", "-").Trim();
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
            this.PageSize = ExportChargebackDay.PageSizeValue;
            this.CurrentPage = grdCCChargebackDetail.PageIndex + 1;
        }
        this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
        this.PageSize = ExportChargebackDay.PageSizeValue;
        ExportChargebackDay.BasicExportData(file, this.grdCCChargebackDetail);

        ToggleHiddenFields(grdCCChargebackDetail, false);
    }

    protected void ToggleHiddenFields(GridView myGrd, bool display)
    {
        foreach (DataControlField col in myGrd.Columns)
        {
            if (col.ItemStyle.CssClass == "togglehiddenfields")
            {
                col.Visible = display;
            }
            else if (col.ItemStyle.CssClass == "togglehidefields")
            {
                col.Visible = !display;
            }
        }
    }

    protected void btnExpExcelChargebackMTD_Click(object sender, EventArgs e)
    {
        ExportChargebackMTD.BasicExportData("Chargebacks " + this.lblReportType.Text.Replace("Report Date:", "").Trim(), this.grdCCChargebackMTD);
    }

    protected void btnExpExcelChargebackYTD_Click(object sender, EventArgs e)
    {
        ExportChargebackYTD.BasicExportData("Chargebacks " + this.lblReportType.Text.Replace("Report Date:", "").Trim(), this.grdCCChargebackYTD);
    }

    private void LoadChargebackDetail(string SettlePlatformMID, string ct, string dt, string rd)
    {
        string headerText = string.Empty;
        string breadCrumb = string.Empty;
        int chargeBackRows = 0;

        DateTime reportDate = DataLayer.Field2Date(rd);

        Hashtable prms = new Hashtable();
        odsChargeBack.FilterParameters.Clear();
        this.grdCCChargebackDetail.PageSize = this.PageSize;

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
            this.grdCCChargebackDetail.PageSize = this.PageSize;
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
                prms.Add("@CBType", "1");

                break;
            case "2":  // MASTERCARD

                headerText += " for MASTERCARD ";
                breadCrumb = "MASTERCARD ";
                prms.Add("@CardTypeList", "2");
                prms.Add("@CBType", "1");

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
                prms.Add("@ShowDataRDR", this.chkRDR.Checked);   // DM-3536 - Ariel M. Garcia 
                prms.Add("@AuthCode", string.IsNullOrEmpty(this.wteAuthCode.Text.Trim()) ? null : this.wteAuthCode.Text.Trim());
                prms.Add("@CardNoLastFour", string.IsNullOrEmpty(this.tbxLastFour.Text.Trim()) ? null : this.tbxLastFour.Text.Trim());
                prms.Add("@CBAmount", string.IsNullOrEmpty(this.wceTransAmount.Text.Trim()) ? null : this.wceTransAmount.Text.Trim());
                //Code changes done for PXP-15076 by koshlendra Start
                prms.Add("@CBSequenceNumber", string.IsNullOrEmpty(this.CaseNumber.Text.Trim()) ? null : this.CaseNumber.Text.Trim());
                prms.Add("@ReferenceNumber", string.IsNullOrEmpty(this.ReferenceNumber.Text.Trim()) ? null : this.ReferenceNumber.Text.Trim());
                //Code changes done for PXP-15076 by koshlendra End
                if (this.ddlCardType.SelectedIndex != 0 && prms.ContainsKey("@CardTypeList") == false)
                    prms.Add("@CardTypeList", this.ddlCardType.SelectedValue);

                if (this.ddlTransType.SelectedIndex != 0)
                    prms.Add("@CBTransType", this.ddlTransType.SelectedValue);

                if (this.ddlCBType.SelectedIndex != 0)
                    prms.Add("@CBType", this.ddlCBType.SelectedValue);

                prms.Add("@FromDate", Convert.ToDateTime(this.wdcFromDate.Value));
                prms.Add("@ToDate", Convert.ToDateTime(this.wdcToDate.Value));

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsChargeBack.FilterParameters.Add(prm, null);
                    else
                        odsChargeBack.FilterParameters.Add(prm, prms[prm].ToString());
                }

                DataTableTotals = DataGridPaging.GetChargebackDetailTotals(prms);

                this.grdCCChargebackDetail.DataBind();

                chargeBackRows = DataGridPaging.GetChargebackDetailPagingCount(prms, this.PageSize, this.CurrentPage);

                this.pnlNoRecords.Visible = !(chargeBackRows > 0);
                this.pnlChargebackDay.Visible = (chargeBackRows > 0);

                if (this.pnlNoRecords.Visible)
                    headerText = "";

                lblRecordCount.Text = chargeBackRows.ToString();

                this.pnlChargebackMTD.Visible = false;
                this.pnlChargebackYTD.Visible = false;

                this.bcBreadCrumbs.SetBreadCrumbHome();

                this.ViewStateCardType = "0"; this.ViewStateDateType = "0";
                this.ViewStateReportDate = wdcFromDate.Value.ToString(); this.ViewStateToDate = wdcToDate.Value.ToString();

                break;

            case "1":  // DAILY

                headerText = "Report Date: " + reportDate.Date.ToString("MM/dd/yyyy") + headerText;

                prms.Add("@ShowDataRDR", this.chkRDR.Checked);   // DM-3536 - Ariel M. Garcia 
                prms.Add("@FromDate", reportDate.Date);
                prms.Add("@ToDate", reportDate.Date);

                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsChargeBack.FilterParameters.Add(prm, null);
                    else
                        odsChargeBack.FilterParameters.Add(prm, prms[prm].ToString());
                }

                DataTableTotals = DataGridPaging.GetChargebackDetailTotals(prms);

                this.grdCCChargebackDetail.DataBind();

                chargeBackRows = DataGridPaging.GetChargebackDetailPagingCount(prms, this.PageSize, this.CurrentPage);

                this.pnlNoRecords.Visible = !(chargeBackRows > 0);
                this.pnlChargebackDay.Visible = (chargeBackRows > 0);

                if (this.pnlNoRecords.Visible)
                    headerText = "";

                lblRecordCount.Text = chargeBackRows.ToString();
                breadCrumb += "(" + reportDate.Date.ToString("MM/dd/yyyy") + ")";
                break;

            case "2":  // MONTH TO DATE

                headerText = "Report Date: " + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.Date);

                this.grdCCChargebackMTD.DataSource = DataCCChargeback.GetChargebackMTD(prms);
                this.grdCCChargebackMTD.DataBind();

                this.CurrentPage = 1;
                this.pnlChargebackMTD.Visible = true;

                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";
                break;

            case "3":  // PRIOR MONTH DATE                                        

                reportDate = new DateTime(reportDate.AddMonths(-1).Year, reportDate.AddMonths(-1).Month, 1);
                headerText = "Report Date: " + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, reportDate.Month, 1));
                prms.Add("@ToDate", reportDate.AddMonths(1).AddDays(-1).Date);

                this.grdCCChargebackMTD.DataSource = DataCCChargeback.GetChargebackMTD(prms);
                this.grdCCChargebackMTD.DataBind();

                this.CurrentPage = 1;
                this.pnlChargebackMTD.Visible = true;

                breadCrumb += "(" + this.GetMonthString(reportDate.Month) + " " + reportDate.Year + ")";
                break;

            case "4":  // YEAR TO DATE

                headerText = "Report Date: Year " + reportDate.Year + headerText;

                prms.Add("@FromDate", new DateTime(reportDate.Year, 1, 1));
                prms.Add("@ToDate", reportDate);

                this.grdCCChargebackYTD.DataSource = DataCCChargeback.GetChargebackYTD(prms);
                this.grdCCChargebackYTD.DataBind();

                this.CurrentPage = 1;
                this.pnlChargebackYTD.Visible = true;

                breadCrumb += "(" + reportDate.Year + ")";
                break;

            //DM-4173
            case "6":  // PRIOR YEAR DATE                                        

                reportDate = new DateTime(reportDate.AddYears(-1).Year, 1, 1);
                headerText = "Report Date: Year " + reportDate.Year + " " + headerText;

                prms.Add("@FromDate", reportDate);
                prms.Add("@ToDate", reportDate.AddYears(1));

                this.grdCCChargebackYTD.DataSource = DataCCChargeback.GetChargebackYTD(prms);
                this.grdCCChargebackYTD.DataBind();

                this.CurrentPage = 1;
                this.pnlChargebackYTD.Visible = true;

                breadCrumb += "(" + reportDate.Year + ")";
                break;
            //DM-4173

            default:
                headerText += "Unknown";
                break;
        }

        this.lblReportType.Text = headerText;

        this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateDateType, breadCrumb, "~/web/SecureReportForms/frmChargebackDetail.aspx?ct=" + HttpUtility.UrlEncode(this.ViewStateCardType) + "&dt=" +
                      this.ViewStateDateType + "&rd=" + HttpUtility.UrlEncode(this.ViewStateReportDate), this.ViewStateDateType);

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

    //public override void VerifyRenderingInServerForm(Control control)
    //{
    //    /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
    //       server control at run time. */
    //}

}