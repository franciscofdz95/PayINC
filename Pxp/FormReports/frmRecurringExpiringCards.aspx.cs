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

public partial class frmRecurringExpiringCards : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //((HyperLink)this.Master.FindControl("lnkExpiringCards")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.R_ExpiringCards);

        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        odsTransactions.SelectMethod = "GetExpiringCardsPaging";
        odsTransactions.SelectCountMethod = "GetExpiringCardsPagingRowCount";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            this.Search(true);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
        }

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters == null)
        {
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;
        }

        grd.PageSize = this.PageSize;
        grd.PageIndex = this.CurrentPage - 1;
        grd.DataBind();

        pnlDetail.Visible = grd.Rows.Count > 0;
        pnlNoData.Visible = grd.Rows.Count == 0;
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        Search(false);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.SearchParameters = null;
        this.CurrentPage = 1;
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        this.Search(false);
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        DateTime dt = DateTime.Today.AddDays((DateTime.Today.Day * -1) + 1);

        prms.Add("@PageSize", this.PageSize);
        prms.Add("@CurrentPage", this.CurrentPage);
        if (this.SortOrder == "")
            this.SortOrder = "ExpMMYY";

        prms.Add("@SortOrder", this.SortOrder);
        prms.Add("@SortDirection", this.ConvertSortDirectionToSql(this.SortDirectionSearch));

        prms.Add("@IsEnabled", 1);
        prms.Add("@ActiveSchedule_Date", DateTime.Today);
        prms.Add("@CardExpDate", dt.AddMonths(Convert.ToInt32(cboMonths.SelectedItem.Value)));
        prms.Add("@HasCardExpDate", "");
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        if (cboMonths.SelectedValue == "0")
            prms.Add("@IsExpired", true);
        else
            prms.Add("@IsExpired", false);

        e.InputParameters[0] = prms;
        e.InputParameters[3] = this.ID;

        lblRecordCount.Text = "Total Records Found: " + DataGridPaging.GetExpiringCardsPagingRowCount(prms, 0, 0, this.ID).ToString();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            LinkButton lnkTransID = (LinkButton)e.Row.FindControl("lnkTransID");

            bool isCust = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsCustomer"));

            if (isCust)
                lnkTransID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "CustomerID").ToString();
            else
                lnkTransID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "RecurID").ToString();


            e.Row.Cells[1].Attributes.Add("class", "text");
            e.Row.Cells[1].Attributes.Add("title", Server.HtmlDecode(e.Row.Cells[1].Text));
            e.Row.Cells[1].Text = "<div style='width:100px;overflow:hidden;white-space:nowrap;text-overflow:ellipsis;'><NOBR>" + Server.HtmlDecode(e.Row.Cells[1].Text) + "</NOBR></div>";

        }
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        switch (e.CommandName)
        {
            case "Select":

                GridViewRow grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                bool isCust = Convert.ToBoolean(grd.DataKeys[grdRow.RowIndex].Values["IsCustomer"]);

                string recurID = e.CommandArgument.ToString();

                if (isCust)
                    Response.Redirect("~/FormProfile/frmCustomers.aspx?x=1&CustomerID=" + recurID);
                else
                {
                    Session["frmPostRecurring_PostbackURL"] = "~/FormReports/frmRecurringExpiringCards.aspx";
                    Response.Redirect("~/FormTransaction/frmPostRecurring.aspx?EditMode=True&TransTypeID=312&TransID=" + recurID + "&PostBackURL=~/FormReports/frmRecurringExpiringCards.aspx");
                }

                break;
        }
    }



    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.Search(false);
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

		string filename_prefix = "ExpiringCards";

		GridViewExportUtil.SetCustomHeaders(grd);

		switch (ddl.SelectedValue.Trim().ToLower())
		{
			case "excel":
				GridViewExportUtil.ToggleHiddenFields(grd, true);

				if (ddlRange.SelectedIndex == 0)
				{
					grd.DataBind();
					FormHandler.Export2Excel(filename_prefix + ".xls", grd);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					grd.DataBind();
					FormHandler.Export2Excel(filename_prefix + ".xls", grd);
					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				GridViewExportUtil.ToggleHiddenFields(grd, false);

				grd.DataBind();
				break;

			case "csv":

				GridViewExportUtil.ToggleHiddenFields(grd, true);


				if (ddlRange.SelectedIndex == 0)
				{
					grd.DataBind();

					FormHandler.Export2CSV(filename_prefix + ".csv", grd);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					grd.DataBind();
					FormHandler.Export2CSV(filename_prefix + ".csv", grd);
					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				GridViewExportUtil.ToggleHiddenFields(grd, false);

				grd.DataBind();

				break;

			case "tab":

				GridViewExportUtil.ToggleHiddenFields(grd, true);

				if (ddlRange.SelectedIndex == 0)
				{
					grd.DataBind();

					FormHandler.Export2Tab(filename_prefix + ".txt", grd);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					grd.DataBind();
					FormHandler.Export2Tab(filename_prefix + ".txt", grd);
					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				GridViewExportUtil.ToggleHiddenFields(grd, false);

				grd.DataBind();
				break;

			case "pdf":
				if (ddlRange.SelectedIndex == 0)
				{
					grd.DataBind();
					FormHandler.ExportToPDF(grd, true, filename_prefix, 9);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					grd.DataBind();
					FormHandler.ExportToPDF(grd, true, filename_prefix, 9);
					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}



				grd.DataBind();
				break;

			default:
				// unknown export type!!!
				break;
		}
    }

    protected void ToggleHiddenFields(GridView myGrd, bool display)
    {
        foreach (DataControlField col in myGrd.Columns)
        {
            if (col.ItemStyle.CssClass == "togglehiddenfields")
            {
                col.Visible = display;
            }
        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        Search(false);
    }
}
