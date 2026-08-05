using PaymentXP.DataObjects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class frmBatchDepositDetails : frmBaseSearch
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        this.dt = CommonUtility.Util.if_s(Request.QueryString["dt"], "0");
        this.fromDate = CommonUtility.Util.if_s(Request.QueryString["rd"], "");
        this.toDate = CommonUtility.Util.if_s(Request.QueryString["td"], "");


        ExportBatchDepositDetailsReport.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExportBatchDepositDetailsReport_Click);        
        ExportBatchDepositDetailsReport.OnPageSizeChanged += new wucExportBar.OnPageSizeChangedEventHandler(cboPageSize_SelectedIndexChanged);
    }

    private string _dt = "";
    public string dt
    {
        set { this._dt = value; }
        get { return this._dt; }
    }

    private string _rd = "";
    public string fromDate
    {
        set { this._rd = value; }
        get { return this._rd; }
    }

    private string _td = "";
    public string toDate
    {
        set { this._td = value; }
        get { return this._td; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
        this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Reports;
        this.Master.SetSideMenu = "Batch Deposit Details";
        this.PageSize = ExportBatchDepositDetailsReport.PageSizeValue;
        grdBatchDepositDetails.PageSize = this.PageSize;

        if (!this.IsPostBack)
        {
            if (dt == "7")
            {
                wdcFromDate.Value = fromDate;
                wdcToDate.Value = toDate;
                this.LoadBatchDepositDetails(UserSessions.CurrentMerchant.SettlePlatformMid, fromDate, toDate);
            }
        }
    }

    protected void grdBatchDepositDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:
                e.Row.Cells[4].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "SubmittedAmount")) > 0) ? System.Drawing.Color.Black : System.Drawing.Color.Red;
                e.Row.Cells[5].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Discount")) > 0) ? System.Drawing.Color.Black : System.Drawing.Color.Red;
                e.Row.Cells[6].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AdjustmentAmount")) > 0) ? System.Drawing.Color.Black : System.Drawing.Color.Red;
                e.Row.Cells[7].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ReservesAmount")) > 0) ? System.Drawing.Color.Black : System.Drawing.Color.Red;
                e.Row.Cells[8].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "DepositAmount")) > 0) ? System.Drawing.Color.Black : System.Drawing.Color.Red;
                break;

            default:

                break;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.LoadBatchDepositDetails(UserSessions.CurrentMerchant.SettlePlatformMid, this.wdcFromDate.Text, this.wdcToDate.Text);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcToDate.Value = DateTime.Now.Date;
        this.wdcFromDate.Value = DateTime.Now.Date;
        pnlNoRecords.Visible = true;
        pnlBatchDepositDetails.Visible = false;
    }

    protected void btnExportBatchDepositDetailsReport_Click(object sender, EventArgs e, int range)
    {
        string file = "Batch Deposit Details Report " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");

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
            this.PageSize = Convert.ToInt32(ExportBatchDepositDetailsReport.PageSizeValue);
            this.CurrentPage = grdBatchDepositDetails.PageIndex + 1;
        }


        grdBatchDepositDetails.PageSize = this.PageSize;
        this.LoadBatchDepositDetails(UserSessions.CurrentMerchant.SettlePlatformMid, this.wdcFromDate.Text, this.wdcToDate.Text);
        ExportBatchDepositDetailsReport.BasicExportData(file, grdBatchDepositDetails);
        
        this.PageSize = Convert.ToInt32(ExportBatchDepositDetailsReport.PageSizeValue);
        grdBatchDepositDetails.PageSize = this.PageSize;
    }

    private void LoadBatchDepositDetails(string merchantID, string fromDate, string toDate)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@StartDate", fromDate);
        prms.Add("@EndDate", toDate);
        prms.Add("@MID", merchantID);
        prms.Add("@PageSize", this.PageSize);
        prms.Add("@CurrentPage", this.CurrentPage);

        odsBatchDepositDetails.FilterParameters.Clear();
        foreach (string prm in prms.Keys)
        {
            if (prms[prm] == null)
                odsBatchDepositDetails.FilterParameters.Add(prm, null);
            else
                odsBatchDepositDetails.FilterParameters.Add(prm, prms[prm].ToString());
        }

        this.grdBatchDepositDetails.DataBind();

        this.lblRecordCount.Text = DataGridPaging.GetDepositDetailsPagingCount(prms, this.PageSize, this.CurrentPage).ToString();

        bool hasRows = grdBatchDepositDetails.Rows.Count > 0;

        pnlNoRecords.Visible = !hasRows;
        pnlBatchDepositDetails.Visible = hasRows;
    }

    protected void PageSize_SelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {        
        this.CurrentPage = 1;
        this.PageSize = pageSize;
        this.LoadBatchDepositDetails(UserSessions.CurrentMerchant.SettlePlatformMid, this.wdcFromDate.Text, this.wdcToDate.Text);
    }
    protected void grdBatchDepositDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBatchDepositDetails.PageIndex = e.NewPageIndex;
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadBatchDepositDetails(UserSessions.CurrentMerchant.SettlePlatformMid, this.wdcFromDate.Text, this.wdcToDate.Text);
    }
    protected void odsBatchDepositDetails_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsBatchDepositDetails.FilterParameters)
        {
            if (!prms.ContainsKey(prm))
                prms.Add(prm.Name, prm.DefaultValue);
        }
        e.InputParameters["prms"] = prms;
    }
    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e, int pageSize)
    {
        this.CurrentPage = 1;
        this.PageSize = pageSize;
        grdBatchDepositDetails.PageSize = this.PageSize;
        grdBatchDepositDetails.PageIndex = 0;
        this.LoadBatchDepositDetails(UserSessions.CurrentMerchant.SettlePlatformMid, this.wdcFromDate.Text, this.wdcToDate.Text);
    }
}

   