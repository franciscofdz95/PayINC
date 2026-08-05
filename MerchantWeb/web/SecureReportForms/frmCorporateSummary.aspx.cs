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
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;

public partial class frmCorporateSummary : frmBaseSearch
{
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

    protected void Page_Load(object sender, EventArgs e)
    {
        ((MasterPageReport)(this.Master)).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)(this.Master)).SetSideMenu = "Corporate Summary";

        Response.Cache.SetCacheability(HttpCacheability.NoCache);

        odsTransactions.SelectCountMethod = "GetCorporateSummaryPagingRowCount";
        odsTransactions.SelectMethod = "GetCorporateSummaryPaging";

        UserSessions.CurrentURL = Request.RawUrl;
        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            if (!FormHandler.CheckUserAccess(CommonUtility.WebUtil.GetTrueClientIP(this.Request)))
            {
                Response.Redirect("~/frmLogin.aspx");
            }

            DateTime working_date = DateTime.Now;

            if (working_date.Day == 1)
            {
                wdcFromDate.Value = working_date;
            }
            else
            {
                wdcFromDate.Value = working_date.AddDays(-1 * working_date.Day + 1);
            }
            wdcToDate.Value = DateTime.Today;
   
            if (UserSessions.CurrentUser.IsCorporateAccount)
                LookupTableHandler.LoadMerchantMIDs(SettlePlatformMid, UserSessions.CurrentUser.HookTableKeyUID, true);
            else if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == "CABA4669-7C78-484E-988B-DBCEAA5FC026")
                LookupTableHandler.LoadMerchantMIDs(SettlePlatformMid, UserSessions.CurrentMerchant.MerchantAppUID, true);

            if (this.SearchParameters != null)
            {
                SearchParameter app = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(app, pnlSearch);
                this.Search(true);
            }
            else if (UserSessions.CurrentUser.IsCorporateAccount || UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == "CABA4669-7C78-484E-988B-DBCEAA5FC026")
                this.Search(true);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter app;

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();

        //If procedure is called for the first time pass a dummy parameter to initial the grid

        if (wdcFromDate.Value != null)
            prms.Add("@StartDate", wdcFromDate.Value);

        if (wdcToDate.Value != null)
            prms.Add("@EndDate", wdcToDate.Value);

        if (UserSessions.CurrentUser.IsAgent)
        {
            prms.Add("@AgentUIDSub", UserSessions.CurrentUser.HookTableKeyUID);
            prms.Add("@StatusUID", "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8"); //Active
        }

        if (UserSessions.CurrentUser.IsCorporateAccount)
            prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);
        else if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == "CABA4669-7C78-484E-988B-DBCEAA5FC026")
            prms.Add("@ParentUID", UserSessions.CurrentMerchant.MerchantAppUID);

        if (SettlePlatformMid.SelectedIndex > 0)
            prms.Add("@SettlePlatformMid", SettlePlatformMid.SelectedValue);

        if (prms.Count > 0)
        {
            app = new SearchParameter();
            FormBinding.BindControlsToObject(app, pnlSearch);
            this.SearchParameters = app;
            this.SetDataSource(prms, this.PageSize);
        }
        else
        {
            this.ClearGrid();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.ClearGrid();

        DateTime working_date = DateTime.Now;

        if (working_date.Day == 1)
        {
            wdcFromDate.Value = working_date;
        }
        else
        {
            wdcFromDate.Value = working_date.AddDays(-1 * working_date.Day + 1);
        }
        wdcToDate.Value = DateTime.Today;
    }

    protected void btnSelect_Click(object sender, EventArgs e)
    {
    }

    protected void lblLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        FormsAuthentication.RedirectToLoginPage();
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
            //LinkButton lnkZID = (LinkButton)e.Row.FindControl("lnkZID");
            //lnkZID.Text = DataBinder.Eval(e.Row.DataItem, "ID").ToString();
            //lnkZID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "ID").ToString();
        }
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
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

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        this.Search(false);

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

        lblRecordCount.Text = "Total Records Found: " + DataGridPaging.GetCorporateSummaryPagingRowCount(m_Prms, 0, 0).ToString();
        grd.DataBind();
        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "Total Record(s) Found: 0";
        grd.Columns.Clear();
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
        cboPageSize.SelectedIndex = 0;
        this.PageSize = 10;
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

    protected void btnExpExcel_Click(object sender, EventArgs e)
    {     
        if (rdExport.SelectedValue.Equals("1"))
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
            this.CurrentPage = grd.PageIndex + 1;
        }

        BindGrid();
        FormHandler.Export2Excel("Corporate Summary.xls", grd);
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
    }
}
