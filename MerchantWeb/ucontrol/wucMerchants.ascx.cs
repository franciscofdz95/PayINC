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
    public delegate void DropdownSelectionChangeHandler(object sender, EventArgs e);
    public event DropdownSelectionChangeHandler DropdownSelectionChange;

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

    public string WidthGrid
    {
        get
        {
            if (ViewState["WidthGrid"] == null)
                return string.Empty;
            else
                return ViewState["WidthGrid"].ToString();
        }
        set { ViewState["WidthGrid"] = value; }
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

        lblRecordCount.Text = "Total Records Found: " + DataGridPaging.GetMerchantsPagingRowCount(m_Prms, 0, 0).ToString();
        grd.DataBind();
        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "Total Record(s) Found: 0";

        //fixes the Reset bug in frmSelectMerchants.aspx page where if the user clicks the Reset button
        //and then submits a query, total results count gets returned but the table results do not.
        //looks like grd.Columns.Clear() caused this bug.
        grd.DataSource = null;
        grd.DataBind();
        //grd.Columns.Clear();
        
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
        cboPageSize.SelectedIndex = 0;
        this.PageSize = 10;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.CurrentPage = 1;

            if (string.IsNullOrEmpty(this.WidthGrid))
            {
                this.WidthGrid = "760px";
            }

            fsMerchant.Attributes.Add("style", string.Format("width:{0}", this.WidthGrid));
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
    }

    public void ForwardSingleSignOn(string merchantappuid)
    {
        MerchantFacade facade = new MerchantFacade();
        MerchantApp app = facade.GetMerchantApp(merchantappuid);

        //check to see if user has access to this merchant, if not 
        //redirect them to do not have access page
        bool hasaccess = app.HasViewAccess(LookupTableHandler.GetMerchantClass(), UserSessions.CurrentUser);

        if (!hasaccess)
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }

     //   UserSessions.CurrentMerchant = app;

        SettMigratedMerchantApp(app);



        // pull merchant services.
        //DataMerchantServices dataMS = new DataMerchantServices();
        //Hashtable prms = new Hashtable();
        //prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        //UserSessions.CurrentMerchantServices = (List<MerchantServices>)dataMS.GetMerchantServices(prms);

        
        
        if (UserSessions.CurrentUser.LogonToken != null) //drop MerchantAppUID so user can switch Merchants
            UserSessions.CurrentUser.LogonToken.MerchantAppUID = Guid.Empty;

        Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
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
        bool hasaccess = app.HasViewAccess(LookupTableHandler.GetMerchantClass(), UserSessions.CurrentUser);

        if (!hasaccess)
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }

         SettMigratedMerchantApp(app);
         // UserSessions.CurrentMerchant = app;
                       
                 

        //// pull merchant services.
        //DataMerchantServices dataMS = new DataMerchantServices();
        //Hashtable prms = new Hashtable();
        //prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        //UserSessions.CurrentMerchantServices = (List<MerchantServices>)dataMS.GetMerchantServices(prms);


        //// determine if we're using Chargeback Management System.
        //MerchantServices objMS = UserSessions.CurrentMerchantServices.Find(delegate(MerchantServices p)
        //{
        //    return p.MerchantServiceID.ToUpper().Trim() == CBCase.MERCHANT_SERVICES_CBMS_UID.ToUpper().Trim() && p.Checked == true;
        //});

        //if (objMS != null && objMS.MerchantServiceID.ToUpper() == CBCase.MERCHANT_SERVICES_CBMS_UID.ToUpper())
        //{
        //    UserSessions.UseCBMS = true;
        //}
        //else
        //{
        //    UserSessions.UseCBMS = false;
        //}

        //// testing
        //UserSessions.UseCBMS = false;


        // GMA logic implementation
        DataMerchantApp objMerchant = new DataMerchantApp();    
        bool Validation =  objMerchant.GMAValidationCheck(UserSessions.CurrentUser, UserSessions.CurrentMerchant);

        if (!Validation)
        {
               HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }
        else
        {
             Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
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

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        if (this.DropdownSelectionChange != null)
        {
            this.DropdownSelectionChange(sender, e);
        }
    }
    // Added the function to get the migrated merchnat information.;
    public void SettMigratedMerchantApp(MerchantApp app)
    {

        // Making the change for migrated merchant from Wells to Woodforest. T
        //These merchant will have the newzid in the system. Redirecting merchant with newZid settings.
        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();
        MerchantApp newapp = null;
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
        
   
    }
}
