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
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Collections.Generic;

public partial class wucMerchants : System.Web.UI.UserControl
{
    private decimal m_Amount = 0.00M;

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["m_Prms"];
        }
        set { ViewState["m_Prms"] = value; }
    }

    public int CurrentPage
    {
        get
        {
            if (ViewState["CurrentPage"] == null)
                return 1;
            else
                return (int)ViewState["CurrentPage"];
        }
        set { ViewState["CurrentPage"] = value; }
    }

    public int PageSize
    {
        get
        {
            if (ViewState["PageSize"] == null)
                return 10;
            else
                return (int)ViewState["PageSize"];
        }
        set { ViewState["PageSize"] = value; }
    }

    public SortDirection SortDirectionSearch
    {
        get
        {
            if (ViewState["SortDirectionSearch"] == null)
                return SortDirection.Descending;
            else
                return (SortDirection)ViewState["SortDirectionSearch"];
        }
        set { ViewState["SortDirectionSearch"] = value; }
    }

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

    public string SortOrder
    {
        get
        {
            if (ViewState["SortOrder"] == null)
                return string.Empty;
            else
                return ViewState["SortOrder"].ToString();
        }
        set { ViewState["SortOrder"] = value; }

    }

    public string PostBackURL
    {
        get
        {
            if (ViewState["PostBackURL"] == null)
                return string.Empty;
            else
                return ViewState["PostBackURL"].ToString();
        }
        set { ViewState["PostBackURL"] = value; }
    }

    public string GridTitle
    {
        set { lblGridTitle.Text = value; }
    }

    public string DataSourceSelectMethod
    {
        get { return odsTransactions.SelectMethod; }
        set { odsTransactions.SelectMethod = value; }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsTransactions.SelectCountMethod; }
        set { odsTransactions.SelectCountMethod = value; }
    }

    public Unit GridHeight
    {
        set { grd.Height = value; }
    }

    public GridView Grid
    {
        get { return grd; }
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsTransactions";
        this.CurrentPage = 1;
        this.PageSize = pagesize;
        grd.PageIndex = 0;
        grd.PageSize = pagesize;
        this.m_Prms = prms;
        BindGrid();
    }

    private void BindGrid()
    {
        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize);
        else
            m_Prms["@PageSize"] = this.PageSize;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage;

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "BusinessDBAName");
        else
            m_Prms["@SortOrder"] = this.SortOrder;
        
        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        lblRecordCount.Text = DataGridPaging.GetMerchantsPagingRowCount(m_Prms, 0, 0,this.ID).ToString();

        grd.DataBind();
        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.CurrentPage = 1;
        }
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

		string filename_prefix = "Merchants";

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

		GridViewExportUtil.SetCustomHeaders(grd);

		switch (ddl.SelectedValue.Trim().ToLower())
		{
			case "excel":
				this.IsExport = true;
				GridViewExportUtil.ToggleHiddenFields(grd, true);

				if (ddlRange.SelectedIndex == 0)
				{
					this.BindGrid();
					FormHandler.Export2Excel(filename_prefix + ".xls", grd);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					this.BindGrid();
					FormHandler.Export2Excel(filename_prefix + ".xls", grd);
					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				this.IsExport = false;

				GridViewExportUtil.ToggleHiddenFields(grd, false);

				this.BindGrid();
				break;

			case "csv":

				this.IsExport = true;

				GridViewExportUtil.ToggleHiddenFields(grd, true);


				if (ddlRange.SelectedIndex == 0)
				{
					this.BindGrid();

					FormHandler.Export2CSV(filename_prefix + ".csv", grd);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					this.BindGrid();

					FormHandler.Export2CSV(filename_prefix + ".csv", grd);

					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				this.IsExport = false;

				GridViewExportUtil.ToggleHiddenFields(grd, false);

				this.BindGrid();

				break;

			case "tab":

				this.IsExport = true;
				GridViewExportUtil.ToggleHiddenFields(grd, true);

				if (ddlRange.SelectedIndex == 0)
				{
					this.BindGrid();

					FormHandler.Export2Tab(filename_prefix + ".txt", grd);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;
					this.BindGrid();
					
					FormHandler.Export2Tab(filename_prefix + ".txt", grd);

					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				this.IsExport = false;
				GridViewExportUtil.ToggleHiddenFields(grd, false);

				this.BindGrid();
				break;

			case "pdf":

				this.IsExport = true;

				if (ddlRange.SelectedIndex == 0)
				{
					this.BindGrid();

					FormHandler.ExportToPDF(grd, true, filename_prefix);
				}
				else
				{
					this.CurrentPage = 1;
					int pagesize = this.PageSize;
					this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
					grd.PageSize = this.PageSize;

					this.BindGrid();
					FormHandler.ExportToPDF(grd, true, filename_prefix, 8);
					this.PageSize = pagesize;
					grd.PageSize = this.PageSize;
				}

				this.IsExport = false;
				GridViewExportUtil.ToggleHiddenFields(grd, false);


				this.BindGrid();
				break;

			default:
				// unknown export type!!!
				break;
		}
	}

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkZID = (LinkButton)e.Row.FindControl("lnkZID");
            lnkZID.Text = DataBinder.Eval(e.Row.DataItem, "ID").ToString();
            lnkZID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
        }
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID;
    }

    public void ForwardSingleSignOn(string merchantappuid)
    {
        MerchantFacade facade = new MerchantFacade();
        MerchantApp app = facade.GetMerchantApp(merchantappuid);

        //check to see if user has access to this merchant, if not 
        //redirect them to do not have access page
        bool hasaccess = app.HasViewAccess(LookupHandler.GetMerchantClass(), UserSessions.CurrentUser);

        if (!hasaccess)
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }

        UserSessions.CurrentMerchant = app;

        SetReceiptConfigurationSession(app.ID);

        if (UserSessions.CurrentMerchant.AchID != 0)
            UserSessions.CurrentAchMerchant = DataAccess.DataAchMerchantDao.GetAchMerchant(Convert.ToInt32(UserSessions.CurrentMerchant.ID));

        if (UserSessions.CurrentUser.LogonToken != null) //drop MerchantAppUID so we can switch Merchants
            UserSessions.CurrentUser.LogonToken.MerchantAppUID = Guid.Empty;

        Response.Redirect("~/FormHome/frmDesktop.aspx");
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string merchantappuid = e.CommandArgument.ToString();

        MerchantFacade facade = new MerchantFacade();
        MerchantApp app = facade.GetMerchantApp(merchantappuid);

        //check to see if user has access to this merchant, if not 
        //redirect them to do not have access page
        bool hasaccess = app.HasViewAccess(LookupHandler.GetMerchantClass(), UserSessions.CurrentUser);

        if (!hasaccess)
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }

        //Here we are checking if the currently selected merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
        //new ZID of the merchant along with other required merchant information. Once new ZID is received then login to PXP by refering this 
        //new ZID throughout the application. If merchant not migrated then continue to PXP using the same ZID of Wells.

        MerchantApp newapp = null;
        Hashtable prms = new Hashtable();
        prms.Add("@OldZID", app.ID);
        Hashtable htNewApp = facade.GetMerchantAppNewZID(prms);
        if (htNewApp != null)
        {
            Hashtable prmsAPP = new Hashtable();
            prmsAPP.Add("@UID", htNewApp["UID"].ToString());
            prmsAPP.Add("@ID", htNewApp["NewZID"].ToString());
            newapp = facade.FillMerchantApp(prmsAPP);
        }

        if (newapp != null)
        {
            UserSessions.CurrentMerchant = newapp;
        }
        else
        {
            UserSessions.CurrentMerchant = app;
        }



        SetReceiptConfigurationSession(app.ID);

        if (UserSessions.CurrentMerchant.AchID != 0)
            UserSessions.CurrentAchMerchant = DataAccess.DataAchMerchantDao.GetAchMerchant(Convert.ToInt32(UserSessions.CurrentMerchant.ID));

        Response.Redirect("~/FormHome/frmDesktop.aspx");
    }

    private void SetReceiptConfigurationSession(string id)
    {
        //currently active receipt configuration
        ReceiptConfiguration receiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(id));

        if (receiptConfiguration != null)
        {
            UserSessions.CurrentReceiptConfiguration = receiptConfiguration;
        }
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid();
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
}
