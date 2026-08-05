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

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class web_SecureHomeForms_BatchSummary : frmBaseSearch
{
    protected override void OnInit(EventArgs e)
    {

        base.OnInit(e);

        this.batch = CommonUtility.Util.if_s(Request.QueryString["batch"], "0");
        this.fd = CommonUtility.Util.if_s(Request.QueryString["fd"], "0");
        this.td = CommonUtility.Util.if_s(Request.QueryString["td"], "0");
        this.dt = CommonUtility.Util.if_s(Request.QueryString["dt"], "0");

        ExportRetrievalsDay.OnExportRangeClick += new wucExportBar.OnExportRangeClickEventHandler(btnExpExcelRetrievalsDay_Click);
    }

    private string _batch = "";
    public string batch
    {
        set { this._batch = value; }
        get { return this._batch; }
    }

    private string _fd = "";
    public string fd
    {
        set { this._fd = value; }
        get { return this._fd; }
    }

    private string _td = "";
    public string td
    {
        set { this._td = value; }
        get { return this._td; }
    }

    private string _dt = "";
    public string dt
    {
        set { this._dt = value; }
        get { return this._dt; }
    }

    private string breadCrumb = string.Empty;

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
        if (!IsPostBack)
        {
            this.Master.SetTopMenu = Enums.eTopMenu.Reports;

            this.Master.SetSideMenu = "Batch Summary";
            this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
            this.CurrentPage = grdCCBatchSummary.PageIndex + 1;
            //Set the current page
            UserSessions.CurrentPage = "> " + UserSessions.CurrentModule + " > Batch Summary";
            this.ViewStateFromDate = fd;
            this.ViewStateToDate = td;
            this.ViewStateBatch = batch;

            LoadBatchSummary(this.ViewStateFromDate, this.ViewStateToDate, this.ViewStateBatch);
        }
    }

    private void LoadBatchSummary(string fromDate, string toDate, string batch)
    {
        Hashtable prms = new Hashtable();
        breadCrumb = string.Empty;

        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;

        grdCCBatchSummary.PageSize = this.PageSize;
        this.bcBreadCrumbs.SetBreadCrumbHome();

        if (fromDate == "") fromDate = Convert.ToDateTime(wdcFromDate.Value).ToShortDateString();
        if (toDate == "") toDate = Convert.ToDateTime(wdcToDate.Value).ToShortDateString();

        if (!(fromDate.Equals("0")) && !(toDate.Equals("0")))
        {
            if (this.dt == "7")
            {
                wdcFromDate.Value = Convert.ToDateTime(fromDate);
                wdcToDate.Value = Convert.ToDateTime(toDate);
            }

            if (!fromDate.Equals(DateTime.Today.ToShortDateString()) || !toDate.Equals(DateTime.Today.ToShortDateString()))
            {
                if (string.IsNullOrEmpty(batch))
                    batch = "0";
                breadCrumb = "Summary from ( " + Convert.ToDateTime(fromDate).ToShortDateString() + " to " + Convert.ToDateTime(toDate).ToShortDateString() + " )";
                this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, breadCrumb, "~/web/SecureReportForms/frmBatchSummary.aspx?fd=" + HttpUtility.UrlEncode(fromDate) + "&td=" + HttpUtility.UrlEncode(toDate) + "&batch=" + HttpUtility.UrlEncode(batch), this.ViewStateFromDate);

                prms.Add("@PageSize", this.PageSize);
                prms.Add("@CurrentPage", this.CurrentPage);
                prms.Add("@SortOrder", "ReportDate");
                prms.Add("@FromDate", fromDate);
                prms.Add("@ToDate", toDate);
                prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);
                if (!(batch.Equals("0")) || !string.IsNullOrEmpty(batch))
                    prms.Add("@BatchNumber", Convert.ToInt32(batch));
                else
                    batch = "0";

                odsChargeBack.FilterParameters.Clear();
                foreach (string prm in prms.Keys)
                {
                    if (prms[prm] == null)
                        odsChargeBack.FilterParameters.Add(prm, null);
                    else
                        odsChargeBack.FilterParameters.Add(prm, prms[prm].ToString());
                }


                DataTableTotals = DataGridPaging.GetBatchSummaryTotals(prms);

                this.grdCCBatchSummary.DataBind();

                lblRecordCount.Text = DataGridPaging.GetBatchSummaryPagingCount(prms, this.PageSize, this.CurrentPage).ToString();
                this.pnlNoRecords.Visible = !(grdCCBatchSummary.Rows.Count > 0);
                this.pnlBatchSummary.Visible = (grdCCBatchSummary.Rows.Count > 0);

                this.ViewStateFromDate = string.Empty; this.ViewStateToDate = string.Empty;
            }
            else
            {
                this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, "Summary", "~/web/SecureReportForms/frmBatchSummary.aspx?fd=" + HttpUtility.UrlEncode(fromDate) + "&td=" + HttpUtility.UrlEncode(toDate) + "&batch=" + HttpUtility.UrlEncode(batch), this.ViewStateFromDate);
            }
        }
        else
        {
            this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, "Summary", "~/web/SecureReportForms/frmBatchSummary.aspx?fd=" + HttpUtility.UrlEncode(fromDate) + "&td=" + HttpUtility.UrlEncode(toDate) + "&batch=" + HttpUtility.UrlEncode(batch), this.ViewStateFromDate);
        }
    }

    protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        // thank you: http://www.dotnettwitter.com/2010/12/how-to-create-multiple-row-header-and.html

        // Adding a column manually once the header created
        if (e.Row.RowType == DataControlRowType.Header) // If header created
        {
            GridView grdCCBatchSummary22 = (GridView)sender;

            // Creating a Row
            GridViewRow HeaderRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            TableCell HeaderCell = new TableCell();
            HeaderCell.Text = "Report Date";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.RowSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "Batch Number";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.RowSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "Sales";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "Credits";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "Total";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            //Adding the Row at the 0th position (first row) in the Grid
            grdCCBatchSummary22.Controls[0].Controls.AddAt(0, HeaderRow);
        }
    }


    protected void grdCCBatchSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:


                // put all the cells here that you want to span 2 rows
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;

                break;

            case DataControlRowType.DataRow:

                HyperLink link1 = null, link2 = null;

                link1 = (HyperLink)e.Row.Cells[0].Controls[0];
                link1.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?batch=0&ct=6&dt=1&rd=" + HttpUtility.UrlEncode(link1.Text.Trim());

                link2 = (HyperLink)e.Row.Cells[1].Controls[0];
                link2.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?batch=" + HttpUtility.UrlEncode(link2.Text.Trim()) + "&ct=6&dt=1&rd=" + HttpUtility.UrlEncode(link1.Text.Trim());

                this.CurrentPage = 1;

             

                e.Row.Cells[3].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "SalesAmount")) >= 0) ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                e.Row.Cells[5].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "CreditAmount")) >= 0) ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                e.Row.Cells[7].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount")) >= 0) ? System.Drawing.Color.Green : System.Drawing.Color.Red;


                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Grand Totals:";
                e.Row.Cells[7].Text = this.DataTableTotals.ToString("c");
                e.Row.Cells[7].ForeColor = (e.Row.Cells[2].Text.IndexOf('(') != -1) ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                break;

            default:

                break;
        }
    }

    protected void btnExpExcelRetrievalsDay_Click(object sender, EventArgs e, int range)
    {
        string file = string.Empty;
        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link = (HyperLink)stack.Peek();

            file = "Batch Summary from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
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
                this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
                this.CurrentPage = grdCCBatchSummary.PageIndex + 1;
            }

            this.LoadBatchSummary(this.ViewStateFromDate, this.ViewStateToDate, this.ViewStateBatch);
            this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
            ExportRetrievalsDay.BasicExportData(file, grdCCBatchSummary);
        }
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

    private string ViewStateBatch
    {
        get
        {
            if (Session[this.Page.ToString() + "_batch"] != null)
                return Session[this.Page.ToString() + "_batch"].ToString();
            else
                return "0";
        }
        set
        {
            Session[this.Page.ToString() + "_batch"] = value;
        }
    }

    private string ViewStateToDate
    {
        get
        {
            if (Session[this.Page.ToString() + "_td"] != null)
                return Session[this.Page.ToString() + "_td"].ToString();
            else
                return DateTime.Today.ToShortDateString();
        }
        set
        {
            Session[this.Page.ToString() + "_td"] = value;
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pnlBatchSummary.Visible = false;
        this.pnlNoRecords.Visible = true;
        DateTime dt = Convert.ToDateTime(wdcFromDate.Value);
        DateTime ft = Convert.ToDateTime(wdcToDate.Value);
        this.ViewStateFromDate = dt.ToShortDateString();
        this.ViewStateToDate = ft.ToShortDateString();
        this.LoadBatchSummary(dt.ToShortDateString(), ft.ToShortDateString(), txtBatchNumber.Text);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        txtBatchNumber.Text = string.Empty;
        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;
        this.ViewStateFromDate = null;
        this.ViewStateToDate = null;
        ListHandler.ListFindItem(cboPageSize, "50");
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedItem.Value);
        grdCCBatchSummary.PageIndex = 0;
        grdCCBatchSummary.PageSize = this.PageSize;
        this.LoadBatchSummary(this.ViewStateFromDate, this.ViewStateToDate, this.ViewStateBatch);
    }

    protected void grdCCBatchSummary_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCCBatchSummary.PageIndex = e.NewPageIndex;
        this.CurrentPage = e.NewPageIndex + 1;
        LoadBatchSummary(this.ViewStateFromDate, this.ViewStateToDate, this.ViewStateBatch);
    }

    protected void odsChargeBack_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        foreach (Parameter prm in odsChargeBack.FilterParameters)
        {
            if (!prms.ContainsKey(prm))
                prms.Add(prm.Name, prm.DefaultValue);
        }
        e.InputParameters[0] = prms;
    }
}
