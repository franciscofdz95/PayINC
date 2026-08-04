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
using System.Globalization;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Linq;

public partial class frmACHSummary : frmBaseSearch
{

    public bool IsExport
    {
        get
        {
            if (ViewState["IsExport"] == null)
                return false;
            else
                return (bool)ViewState["IsExport"];
        }
        set { ViewState["IsExport"] = value; }
    }

    public string PostBackURL
    {
        get
        {
            if (ViewState["PostBackURL"] == null)
                return "~/FormReports/frmACHSummary.aspx";
            else
                return ViewState["PostBackURL"].ToString();
        }
        set { ViewState["PostBackURL"] = value; }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetActiveMenu(WebEnums.eMenu.R_DeclineSummary);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        lblGridTitle.Text = "Search Results";
        this.PostBackURL = "~/FormReports/frmACHSummary.aspx";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

            this.Search(true);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return;
        }

        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {

        /*
         * the export process basically takes the form of:
         * 
         * 1) determine what type of file format it is
         * 
         * 2) prep the grid for export ( makes a call to bind)
         * 
         * 3) export to the right format
         * 
         * 4) prep the grid for display (ie, revert the grid back to state before export) (makes another call to bind)
         * 
         * */

        DropDownList ddl = ddlSelectExportFormat;

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        string filename_prefix = "ACH Summary";

        GridViewExportUtil.SetCustomHeaders(grd);

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":
                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.Search(false);
                    FormHandler.Export2Excel(filename_prefix + ".xls", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.Search(false);
                    FormHandler.Export2Excel(filename_prefix + ".xls", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);
                this.Search(false);
                break;

            case "csv":

                this.IsExport = true;

                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.Search(false);
                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.Search(false);
                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);
                this.Search(false);

                break;

            case "tab":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.Search(false);
                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.Search(false);

                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;
                GridViewExportUtil.ToggleHiddenFields(grd, false);
                this.Search(false);
                break;

            case "pdf":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.Search(false);

                    // this strips out the html for the "Grand Total";
                    grd.FooterRow.Cells[7].Text = "";
                    FormHandler.ExportToPDF(grd, true, filename_prefix, 8);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;

                    this.Search(false);
                    FormHandler.ExportToPDF(grd, true, filename_prefix, 8);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;
                GridViewExportUtil.ToggleHiddenFields(grd, false);
                this.Search(false);
                break;

            default:
                // unknown export type!!!
                break;
        }
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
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
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Debit
            oTableCell = new TableCell();
            oTableCell.Text = "Debits";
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

            //Add Credit
            oTableCell = new TableCell();
            oTableCell.Text = "Credits";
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

            //Add Return
            oTableCell = new TableCell();
            oTableCell.Text = "Returns";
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

            //Add Fees
            oTableCell = new TableCell();
            oTableCell.Text = "Fees";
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

            //Add empty
            oTableCell = new TableCell();
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 3;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string Date = e.Row.Cells[0].Text;
            string desc = string.Empty;

            HyperLink lnkDebitCnt = (HyperLink)e.Row.FindControl("DebitCnt");
            lnkDebitCnt.Text = DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Debit Count")).ToString("N0");

            //desc = "Debit Count: " + lnkDebitCnt.Text;
            //if (lnkDebitCnt.Text == "0")
            //    lnkDebitCnt.NavigateUrl = string.Empty;
            //else
            //    lnkDebitCnt.NavigateUrl = "frmBatchTransaction.aspx?Desc=" + desc + "&FromDate=" + Date + "&ToDate=" + Date + "&PostBackURL=" + PostBackURL;


            HyperLink lnkDebitAmt = (HyperLink)e.Row.FindControl("DebitAmt");

            decimal amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Debit Amount"));
            lnkDebitAmt.Text = amt.ToString("n");
            if (amt < 0)
                lnkDebitAmt.ForeColor = System.Drawing.Color.Red;

            //desc = "Debit Total: " + lnkDebitAmt.Text;
            //if (lnkDebitAmt.Text.Replace("$", "") == "0.00")
            //    lnkDebitAmt.NavigateUrl = string.Empty;
            //else
            //    lnkDebitAmt.NavigateUrl = "frmBatchTransaction.aspx?Desc=" + desc + "&FromDate=" + Date + "&ToDate=" + Date + "&PostBackURL=" + PostBackURL;


            HyperLink lnkCreditCnt = (HyperLink)e.Row.FindControl("CreditCnt");
            lnkCreditCnt.Text = DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Credit Count")).ToString("N0");
            //desc = "Credit Count: " + lnkCreditCnt.Text;
            //if (lnkCreditCnt.Text == "0")
            //    lnkCreditCnt.NavigateUrl = string.Empty;
            //else
            //    lnkCreditCnt.NavigateUrl = "frmBatchTransaction.aspx?Desc=" + desc + "&TranstypeID=2&FromDate=" + Date + "&ToDate=" + Date + "&PostBackURL=" + PostBackURL;


            HyperLink lnkCreditAmt = (HyperLink)e.Row.FindControl("CreditAmt");
            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Credit Amount"));
            lnkCreditAmt.Text = amt.ToString("n");
            if (amt < 0)
                lnkCreditAmt.ForeColor = System.Drawing.Color.Red;

            //desc = "Credit Total: " + lnkCreditAmt.Text;
            //if (lnkCreditAmt.Text.Replace("$", "") == "0.00")
            //    lnkCreditAmt.NavigateUrl = string.Empty;
            //else
            //    lnkCreditAmt.NavigateUrl = "frmBatchTransaction.aspx?Desc=" + desc + "&TranstypeID=2&FromDate=" + Date + "&ToDate=" + Date + "&PostBackURL=" + PostBackURL;

            HyperLink lnkReturnCnt = (HyperLink)e.Row.FindControl("ReturnCnt");
            lnkReturnCnt.Text = DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Return Count")).ToString("N0");
            //desc = "Return Count: " + lnkReturnCnt.Text;
            //if (lnkReturnCnt.Text == "0")
            //    lnkReturnCnt.NavigateUrl = string.Empty;
            //else
            //    lnkReturnCnt.NavigateUrl = "frmAchReturns.aspx?Desc=" + desc + "&FromDate=" + Date + "&ToDate=" + Date + "&PostBackURL=" + PostBackURL;

            HyperLink lnkReturnAmt = (HyperLink)e.Row.FindControl("ReturnAmt");

            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Return Amount"));
            lnkReturnAmt.Text = amt.ToString("n");
            if (amt < 0)
                lnkReturnAmt.ForeColor = System.Drawing.Color.Red;

            //desc = "Return Total: " + lnkReturnAmt.Text;
            //if (lnkReturnAmt.Text.Replace("$", "") == "0.00")
            //    lnkReturnAmt.NavigateUrl = string.Empty;
            //else
            //    lnkReturnAmt.NavigateUrl = "frmAchReturns.aspx?Desc=" + desc + "&FromDate=" + Date + "&ToDate=" + Date + "&PostBackURL=" + PostBackURL;

            HyperLink lnkFeeTransAmt = (HyperLink)e.Row.FindControl("FeeTransAmt");
            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Fee Trans Amount"));
            lnkFeeTransAmt.Text = amt.ToString("n");
            if (amt < 0)
                lnkFeeTransAmt.ForeColor = System.Drawing.Color.Red;


            HyperLink lnkFeeReturnAmt = (HyperLink)e.Row.FindControl("FeeReturnAmt");
            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Fee Return Amount"));
            lnkFeeReturnAmt.Text = amt.ToString("n");
            if (amt < 0)
                lnkFeeReturnAmt.ForeColor = System.Drawing.Color.Red;


            HyperLink lnkDeposit = (HyperLink)e.Row.FindControl("Deposit");
            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Deposit Amount"));
            lnkDeposit.Text = amt.ToString("n");
            if (amt < 0)
                lnkDeposit.ForeColor = System.Drawing.Color.Red;

            HyperLink lnkWithdraw = (HyperLink)e.Row.FindControl("Withdraw");
            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Withdraw Amount"));
            lnkWithdraw.Text = amt.ToString("n");
            if (amt < 0)
                lnkWithdraw.ForeColor = System.Drawing.Color.Red;

            HyperLink lnkBalance = (HyperLink)e.Row.FindControl("Balance");
            amt = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Balance"));
            lnkBalance.Text = amt.ToString("n");
            if (amt < 0)
                lnkBalance.ForeColor = System.Drawing.Color.Red;

        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.Search(false);
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        if (e.SortExpression == this.SortOrder)
            ConvertSortDirection(SortDirectionSearch);
        else
            this.SortDirectionSearch = SortDirection.Ascending;
        this.SortOrder = e.SortExpression;
        this.Search(false);
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;
        Hashtable prms = new Hashtable();

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
        }
        else
        {
            //hash table is use to store parameters which will be passed to the stored procedure
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;
        }


        DataSet ds = new DataSet();
        DataView dv = new DataView();
        //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
        MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(UserSessions.CurrentMerchant.ID) || mm.ModifiedZID.Equals(UserSessions.CurrentMerchant.ID)).FirstOrDefault();
        if (CurrentMID != null)
        {
            prms.Add("@FromDate", SearchBeginDate.Text);
            prms.Add("@ToDate", SearchEndDate.Text);
            prms.Add("@OldAchID", CurrentMID.OldAchID);
            prms.Add("@NewAchID", CurrentMID.NewAchID);
            ds = DataGridPaging.GetMIDMigrationACHSummary(prms);
            dv = ds.Tables[0].DefaultView;
        }
        else
        {
            prms.Add("@FromDate", SearchBeginDate.Text);
            prms.Add("@ToDate", SearchEndDate.Text);
            prms.Add("@ACHID", UserSessions.CurrentMerchant.AchID);
            ds = DataGridPaging.GetACHSummary(prms);
            dv = ds.Tables[0].DefaultView;
        }
          
      

        //if (this.SortOrder == string.Empty) { this.SortOrder = "Date"; this.SortDirectionSearch = SortDirection.Ascending; }
        //string sortdir = (this.SortDirectionSearch == SortDirection.Ascending) ? "ASC" : "DESC";

        //dv.Sort = this.SortOrder + " " + sortdir;
        grd.DataSource = dv;
        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;

        lblRecordCount.Text = ds.Tables[0].Rows.Count.ToString();

    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;
        ClearGrid();
        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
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

    private void ConvertSortDirection(SortDirection direction)
    {
        switch (direction)
        {
            case SortDirection.Descending:
                this.SortDirectionSearch = SortDirection.Ascending;
                break;

            default:
                this.SortDirectionSearch = SortDirection.Descending;
                break;
        }
    }


}
