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
using System.Linq;
using Infragistics.Web.UI.Framework.Data;

public partial class frmFraudDetail : frmBaseSearch
{
    //private DataSourceControl
    private DataTable dtFraudTypes;
    private bool blnSetClear = false;
    private bool blnSearch = false;
    private bool blnPaging = false;
    private bool blnExport = false;
    private bool blnSorting = false;
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        this.ct = CommonUtility.Util.if_s(Request.QueryString["ct"], "0");
        this.dt = CommonUtility.Util.if_s(Request.QueryString["dt"], "0");
        this.rd = CommonUtility.Util.if_s(Request.QueryString["rd"], "");
        this.td = CommonUtility.Util.if_s(Request.QueryString["td"], "");

        ExportRetrievalsDay.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExpExcelRetrievalsDay_Click);
        ExportRetrievalsDay.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(cboPageSize_SelectedIndexChanged);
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
    //Hashtable htFraudTypes = null;
   
    private void BindFraudTypes()
    {
        dtFraudTypes = new DataTable();
        dtFraudTypes.Columns.Add("FraudTypeID",typeof(System.Int32));
        dtFraudTypes.Columns.Add("FraudDescription",typeof(System.String));
        dtFraudTypes.Rows.Add(-1, "All");
        ddlFraudType.DataSource = dtFraudTypes;
        ddlFraudType.DataTextField = "FraudDescription";
        ddlFraudType.DataValueField = "FraudTypeID";
        ddlFraudType.DataBind();
    }

    private void DisplayByDefault()
    {
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        this.PageSize = ExportRetrievalsDay.PageSizeValue;
        this.ViewStateCardType = Request.QueryString["ct"];
        this.ViewStateDateType = Request.QueryString["dt"];
        this.ViewStateReportDate = Request.QueryString["rd"];
        window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        pnlRetrievalDay.Visible = false;
        pnlNoRecords.Visible = true;
        BindFraudTypes();
        ddlFraudType.SelectedIndex = -1;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Reports;
        this.Master.SetSideMenu = "Fraud Detail";

        if (!IsPostBack)
        {
            lblReportType.Text = "Report Date: " + DateTime.Now.ToString();
            DisplayByDefault();
        }

        //this.LoadFraudDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
        //if (!IsPostBack)
        //{
        //    LoadFraudDetailSerach(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        //    this.BindFraudTypes(blnSetClear);
        //}
    }


    private void LoadFraudDetailSerach(string SettlePlatformMID, string rd)
    {
        string headerText = string.Empty;
        string breadCrumb = string.Empty;
        int retrievalRows = 0;
        string cardType = string.Empty;

        DateTime reportDate = DataLayer.Field2Date(rd);

        Hashtable prms = new Hashtable();
        odsFraudDetail.FilterParameters.Clear();
        this.grdCCFraudDetail.PageSize = this.PageSize;

        prms.Add("@MID", SettlePlatformMID);
        prms.Add("@PageSize", this.PageSize);
        prms.Add("@CurrentPage", this.CurrentPage);

        if (this.SortOrder == string.Empty)
            prms["@SortOrder"] = "FraudPostDate";
        else
            prms["@SortOrder"] = this.SortOrder;

        prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);
        grdCCFraudDetail.PageSize = this.PageSize;

        prms.Add("@CardNoLastFour", string.IsNullOrEmpty(this.txtCardLastFour.Text.Trim()) ? null : this.txtCardLastFour.Text.Trim());
        prms.Add("@FraudAmt", string.IsNullOrEmpty(this.wceFraudAmount.Text.Trim()) ? null : this.wceFraudAmount.Text.Trim());

        if (this.ddlCardType.SelectedIndex == 0 && prms.ContainsKey("@CardTypeList") == false)
            cardType = null;
        else if (this.ddlCardType.SelectedIndex != 0 && prms.ContainsKey("@CardTypeList") == false)
            cardType = this.ddlCardType.SelectedValue;

        if (!blnSearch && !blnPaging && !blnExport && !blnSorting)
        {
            switch (cardType)
            {
                case "0":  // Transaction Search

                    breadCrumb = "Search ";

                    break;

                case "1":  // VISA

                    headerText += " for VISA ";
                    breadCrumb = "VISA ";
                    //prms.Add("@CardTypeList", "1");
                    this.BindFraudTypes(blnSetClear);
                    break;
                case "2":  // MASTERCARD

                    headerText += " for MASTERCARD ";
                    breadCrumb = "MASTERCARD ";
                    //prms.Add("@CardTypeList", "2");
                    this.BindFraudTypes(blnSetClear);
                    break;

                default:   // ALL
                    headerText += " for All Card Types";
                    breadCrumb = "ALL CARD TYPES ";
                    //prms.Add("@CardTypeList", cardType);
                    this.ddlFraudType.SelectedIndex = -1;
                    this.ddlFraudType.DataSource = null;
                    break;
            }
        }

        prms.Add("@CardTypeList", cardType);
        prms.Add("@FromDate", this.wdcFromDate.Value);
        prms.Add("@ToDate", this.wdcToDate.Value);
        if (this.ddlFraudType.SelectedIndex == 0 && prms.ContainsKey("@FraudDescription") == false)
            prms.Add("@FraudDescription", null);
        else if (this.ddlFraudType.SelectedIndex != 0 && prms.ContainsKey("@FraudDescription") == false)
            prms.Add("@FraudDescription", string.IsNullOrEmpty(this.ddlFraudType.SelectedValue.Trim()) ? null : this.ddlFraudType.SelectedValue.Trim());

        prms.Add("@ARN", string.IsNullOrEmpty(this.txtARN.Text.Trim()) ? null : this.txtARN.Text.Trim());
        prms.Add("@CVV2ResponseTypeAuth", string.IsNullOrEmpty(this.txtCVV2.Text.Trim()) ? null : this.txtCVV2.Text.Trim());
        prms.Add("@IssuerCountry", string.IsNullOrEmpty(this.txtCountry.Text.Trim()) ? null : this.txtCountry.Text.Trim());


        foreach (string prm in prms.Keys)
        {
            if (prms[prm] == null)
                odsFraudDetail.FilterParameters.Add(prm, null);
            else
                odsFraudDetail.FilterParameters.Add(prm, prms[prm].ToString());
        }

        DataTableTotals = DataGridPaging.GetFraudDetailTotals(prms);

        this.grdCCFraudDetail.DataBind();

        retrievalRows = DataGridPaging.GetFraudDetailPagingCount(prms, this.PageSize, this.CurrentPage);

        this.pnlRetrievalDay.Visible = (retrievalRows > 0);
        this.pnlNoRecords.Visible = !(retrievalRows > 0);
        if (pnlNoRecords.Visible)
            headerText = "";

        lblRecordCount.Text = retrievalRows.ToString();
        breadCrumb += "(" + reportDate.Date.ToString("MM/dd/yyyy") + ")";

    }

    protected void grdCCFraudDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                e.Row.Cells[1].Attributes.Add("class", "text");
                e.Row.Cells[2].Attributes.Add("class", "text");
               
                Label link1 = ((Label)e.Row.Cells[8].FindControl("btnFraudAmount"));
                link1.Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "FraudAmt")).ToString("c");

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

    protected void grdCCFraudDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        switch (e.CommandName)
        {
            case "FraudAmt":
                if (grdCCFraudDetail != null)
                {
                    grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    lblDate.Text = grdRow.Cells[1].Text;
                    lblPDate.Text = grdRow.Cells[2].Text;
                    lblReqType.Text = grdRow.Cells[4].Text;
                    lblCardType.Text = grdRow.Cells[5].Text;
                    lblCardNumber.Text = grdCCFraudDetail.DataKeys[grdRow.RowIndex].Values["CardNumber"].ToString();
                    lblAmount.Text = ((LinkButton)e.CommandSource).Text;
                    window2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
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
                file = "Fraud Details from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
            else
                file = "Fraud Details Report " + this.lblReportType.Text.Replace("Report Date:", "").Replace("/", "-").Trim();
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
            this.CurrentPage = grdCCFraudDetail.PageIndex + 1;
        }
        blnExport = true;
        this.LoadFraudDetailSerach(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        blnExport = false;
        this.PageSize = ExportRetrievalsDay.PageSizeValue;

        // start DM-5467 by Jorge Perez
        if (this.grdCCFraudDetail != null && this.grdCCFraudDetail.Columns != null)
        {
            var columnToRemove = this.grdCCFraudDetail.Columns.Cast<DataControlField>().FirstOrDefault(c => c is BoundField && ((BoundField)c).DataField == "FraudPostDate");            
            if (columnToRemove != null)
            {
                this.grdCCFraudDetail.Columns.Remove(columnToRemove);
            }
        }
        // end DM-5467

        ExportRetrievalsDay.BasicExportData(file, grdCCFraudDetail);
    }


    protected void grdCCFraudDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        blnPaging = true;
        this.LoadFraudDetailSerach(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        blnPaging = false;
        //this.LoadFraudDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void grdCCFraudDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
       blnSorting = true;
       this.LoadFraudDetailSerach(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
       blnSorting = false;
        //this.LoadFraudDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }

    protected void odsFraudDetail_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsFraudDetail.FilterParameters)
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
        grdCCFraudDetail.PageIndex = 0;
        blnPaging = true;
        this.LoadFraudDetailSerach(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        blnPaging = false;
        //this.LoadFraudDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateCardType, this.ViewStateDateType, this.ViewStateReportDate);
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = ExportRetrievalsDay.PageSizeValue;
        grdCCFraudDetail.PageIndex = 0;
        blnSetClear = false;
        blnSearch = true;
        this.LoadFraudDetailSerach(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateReportDate);
        blnSearch = false;
       
    }

    private void BindFraudTypes(bool Clear)
    {
        Hashtable prms = new Hashtable();
        string cardType = string.Empty;
        if (this.ddlCardType.SelectedIndex != 0 && prms.ContainsKey("@CardTypeList") == false)
            cardType = this.ddlCardType.SelectedValue;

        if (blnSetClear == false)
        {
            switch (cardType)
            {
                case "1":  // VISA

                    prms.Add("@CardTypeList", "1");

                    break;
                case "2":  // MASTERCARD

                    prms.Add("@CardTypeList", "2");

                    break;

                default:   // ALL

                    prms.Add("@CardTypeList", cardType);

                    break;
            }
            DataTable dt =  DataGridPaging.GetFraudTypes(prms);
             
            if (dt != null)
            {
                BindFraudTypes();
                dtFraudTypes.Merge(dt);
                this.ddlFraudType.DataSource = dtFraudTypes;
                this.ddlFraudType.DataBind();
                this.ddlFraudType.DataTextField = "FraudDescription";
                this.ddlFraudType.DataValueField = "FraudTypeID";

            }
            else
            {
                //Hashtable htFraudTypes = new Hashtable();
                //ddlFraudType.DataSource = htFraudTypes;
                //ddlFraudType.DataBind();
            }
        }
        else
        {
            this.ddlFraudType.Items.Clear();
            this.ddlFraudType.SelectedIndex = -1;
        }


    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ResetFieldsToDefault();
        DisplayByDefault();
    }

    private void ResetFieldsToDefault()
    {
        //this.wdcFromDate.Value = DateTime.Now.Date;
        //this.wdcToDate.Value = DateTime.Now.Date;
        this.txtCardLastFour.Text = string.Empty;
        this.ddlCardType.SelectedIndex = -1;
        this.ddlFraudType.SelectedIndex = -1;
        this.ddlFraudType.Items.Clear();
        this.ddlFraudType.DataSource = null;
        this.txtARN.Text = string.Empty;
        this.txtCardLastFour.Text = string.Empty;
        this.txtCountry.Text = string.Empty;
        this.txtCVV2.Text = string.Empty;
        this.wceFraudAmount.Text = string.Empty;
        pnlRetrievalDay.Visible = false;
        pnlNoRecords.Visible = true;
        ExportRetrievalsDay.PageSizeSelectedIndex = 0;
        blnSetClear = true;
    }

    protected void ddlCardType_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.ViewStateCardType = ddlCardType.SelectedValue;
        this.BindFraudTypes(blnSetClear);
    }


}