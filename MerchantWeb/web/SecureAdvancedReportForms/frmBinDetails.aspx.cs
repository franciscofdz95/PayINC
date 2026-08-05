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

public partial class frmBinDetailsSummary : frmBaseSearch
{
    private DataRow _RowTotals = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "BIN Details Summary";

        if (!IsPostBack)
        {

            // on first load, set the start date to the first day of the month.
            wdcFromDate.Date = DateTime.Now.AddDays((-1 * DateTime.Now.Day) + 1);
            ViewStateStartDate = wdcFromDate.Date.ToShortDateString();
            ViewStateEndDate = wdcEndDate.Date.ToShortDateString();

            if (Request.QueryString["sd"] != null)
                ViewStateStartDate = Request.QueryString["sd"];

            if (Request.QueryString["rd"] != null)
                ViewStateEndDate = Request.QueryString["rd"];

            this.LoadBinDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateStartDate, ViewStateEndDate, string.Empty);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewStateEndDate = wdcEndDate.Value.ToString();
        ViewStateStartDate = wdcFromDate.Value.ToString();
        string bin = tbBin.Text.Trim();
        LoadBinDetail(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateStartDate, ViewStateEndDate, bin);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        wdcFromDate.Date = DateTime.Now.AddDays((-1 * DateTime.Now.Day) + 1);
        wdcEndDate.Value = DateTime.Now.Date;

        tbBin.Text = string.Empty;

        pnlBinDetails.Visible = false;
        pnlNoRecords.Visible = true;        
    }

    private void LoadBinDetail(string SettlePlatformMID, string sd, string rd, string bin)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@StartDate", sd);
        prms.Add("@EndDate", rd);
        prms.Add("@MerchantID", SettlePlatformMID);

        if (!string.IsNullOrEmpty(bin))
        {
            prms.Add("@CardNo", bin);
        }

        // returns 2 tables.
        DataSet ds = DataCCBatchDeposits.GetBinDetailsSummary(prms);

        // filling our info for the second row. this should run before it binds.
        if (ds.Tables.Count == 2 && ds.Tables[1].Rows.Count == 1)
        {
            this._RowTotals = ds.Tables[1].Rows[0];
        }

        grdCCBinDetail.DataSource = ds.Tables[0];
        grdCCBinDetail.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        grdCCBinDetail.DataBind();

        pnlBinDetails.Visible = (grdCCBinDetail.Rows.Count > 0);
        pnlNoRecords.Visible = (grdCCBinDetail.Rows.Count == 0);

        lblRecordCount.Text = "Total Records Found: " + ds.Tables[0].Rows.Count.ToString();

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

    private string ViewStateStartDate
    {
        get
        {
            if (ViewState["sd"] != null)
                return ViewState["sd"].ToString();
            else
                return string.Empty;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["sd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["sd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["sd"] = value;
            }
        }
    }

    private string ViewStateEndDate
    {
        get
        {
            if (ViewState["rd"] != null)
                return ViewState["rd"].ToString();
            else
                return string.Empty;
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

    protected void btnExpExcelBinsDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "BIN Summary from " + this.ViewStateStartDate.Replace("/", "-") + " to " + this.ViewStateEndDate.Replace("/", "-") + ".xls";

        if (rdExport.SelectedValue.Equals("1"))
        {
            grdCCBinDetail.PageSize = 5000;
            grdCCBinDetail.PageIndex = 1;
        }
        else
        {
            grdCCBinDetail.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
            //grdCCBinDetail.PageIndex = grdVisa.PageIndex + 1;
        }


        this.LoadBinDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateStartDate, this.ViewStateEndDate, tbBin.Text.Trim());
        grdCCBinDetail.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        FormHandler.Export2Excel(file, grdCCBinDetail);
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
        grdCCBinDetail.PageIndex = 0;
        this.LoadBinDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateStartDate, this.ViewStateEndDate, this.tbBin.Text.Trim());
    }

    protected void grdCCBinDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                for (int i = 2; i < e.Row.Cells.Count; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                break;

            case DataControlRowType.Footer:

                if (this._RowTotals != null)
                {

                    e.Row.Cells[0].Text = "Grand Totals:";

                    e.Row.Cells[1].Text = this._RowTotals["TotalAuthorizationCount"].ToString();
                    e.Row.Cells[2].Text = string.Format("{0:c}", Convert.ToDecimal(this._RowTotals["AuthorizationAmount"].ToString()));

                    e.Row.Cells[4].Text = this._RowTotals["TotalSaleCount"].ToString();
                    e.Row.Cells[5].Text = string.Format("{0:c}", Convert.ToDecimal(this._RowTotals["TotalSaleAmount"].ToString()));

                    e.Row.Cells[7].Text = this._RowTotals["TotalReturnCount"].ToString();
                    e.Row.Cells[8].Text = string.Format("{0:c}", Convert.ToDecimal(this._RowTotals["ReturnAmount"].ToString()));

                    e.Row.Cells[10].Text = this._RowTotals["TotalDeclineCount"].ToString();
                    e.Row.Cells[11].Text = string.Format("{0:c}", Convert.ToDecimal(this._RowTotals["DeclineAmount"].ToString()));

                    e.Row.Cells[13].Text = this._RowTotals["TotalChargebacksCount"].ToString();
                    e.Row.Cells[14].Text = string.Format("{0:c}", Convert.ToDecimal(this._RowTotals["ChargebacksAmount"].ToString()));

                }
                break;

            default:

                break;
        }
    }

    protected void grdCCBinDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCCBinDetail.PageIndex = e.NewPageIndex;
        this.CurrentPage = e.NewPageIndex + 1;
        this.LoadBinDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateStartDate, this.ViewStateEndDate, this.tbBin.Text.Trim());
    }

    protected void grdCCBinDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.LoadBinDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateStartDate, this.ViewStateEndDate, this.tbBin.Text.Trim());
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

            //Add Auths
            oTableCell = new TableCell();
            oTableCell.Text = "Authorizations";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 3;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Sales
            oTableCell = new TableCell();
            oTableCell.Text = "Sales";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Return
            oTableCell = new TableCell();
            oTableCell.Text = "Returns";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Decline
            oTableCell = new TableCell();
            oTableCell.Text = "Declines";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Chargeback
            oTableCell = new TableCell();
            oTableCell.Text = "Chargebacks";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

}