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

public partial class wucTokenTransSummary : System.Web.UI.UserControl
{

    public string PaymentTokenID
    {
        get
        {
            if (ViewState["PaymentTokenID"] == null)
                return string.Empty;
            else
                return (string)ViewState["PaymentTokenID"];
        }
        set { ViewState["PaymentTokenID"] = value; }
    }

    public bool IsExport
    {
        get
        {
            if (ViewState["Token_IsExport"] == null)
                return false;
            else
                return (bool)ViewState["Token_IsExport"];
        }
        set { ViewState["Token_IsExport"] = value; }
    }

    public string ExportType
    {
        get
        {
            if (ViewState["Token_ExportType"] == null)
                return string.Empty;
            else
                return (string)ViewState["Token_ExportType"];
        }
        set { ViewState["Token_ExportType"] = value; }
    }

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["Token_m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["Token_m_Prms"];
        }
        set { ViewState["Token_m_Prms"] = value; }
    }

    public int CurrentPage
    {
        get
        {
            if (ViewState["Token_CurrentPage"] == null)
                return 1;
            else
                return (int)ViewState["Token_CurrentPage"];
        }
        set { ViewState["Token_CurrentPage"] = value; }
    }

    public int PageSize
    {
        get
        {
            if (ViewState["Token_PageSize"] == null)
                return 10;
            else
                return (int)ViewState["Token_PageSize"];
        }
        set { ViewState["Token_PageSize"] = value; }
    }

    public SortDirection SortDirectionSearch
    {
        get
        {
            if (ViewState["Token_SortDirectionSearch"] == null)
                return SortDirection.Descending;
            else
                return (SortDirection)ViewState["Token_SortDirectionSearch"];
        }
        set { ViewState["Token_SortDirectionSearch"] = value; }
    }

    public string SortOrder
    {
        get
        {
            if (ViewState["Token_SortOrder"] == null)
                return string.Empty;
            else
                return ViewState["Token_SortOrder"].ToString();
        }
        set { ViewState["Token_SortOrder"] = value; }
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

    public void ToggleColumnDisplay(string type)
    {
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsTransactions";
        this.CurrentPage = 1;
        this.PageSize = pagesize;
        grd.PageIndex = 0;
        grd.PageSize = pagesize;
        ListHandler.ListFindItem(cboPageSize, pagesize.ToString());
        if (this.m_Prms == null) this.m_Prms = new Hashtable();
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
            m_Prms.Add("@SortOrder", "SourceObjectID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);
        
        m_Prms["@MerchantID"] = UserSessions.CurrentMerchant.ID;

        lblRecordCount.Text = DataGridPaging.GetAUTransDetailsPagingRowCount(m_Prms, 0, 0, this.ID).ToString();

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
        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.btnExportNew);

        if (!this.IsPostBack)
        {
            this.CurrentPage = 1;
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
            DataRowView drv = (DataRowView)e.Row.DataItem;
            Label hypBN = (Label)e.Row.FindControl("hypBillingName");
            if (this.IsExport)
            {

                hypBN.Text = drv["BillingName"].ToString();
                //hypBN.CssClass = "fakea";
            }
            else
            {
                string cust = "";
                if (drv["CustomerID"].ToString() != "")
                {

                    // the reason we are using the customerid instead of the customerUID (preferred) is because the UID is not
                    // passed in with the query. and it add it in would require another join, which would make it 
                    // unnecesarily expensive.
                    //hypBN.NavigateUrl = string.Format("~/FormProfile/frmCustomers.aspx?x=1&CustomerID={0}",
                    //Server.UrlEncode(drv["CustomerID"].ToString())
                    //);

                    //  hypBN.CssClass = "reala";

                    // if customername and customerid is different, then display customerid in parens.
                    if (drv["CustomerID"].ToString().Trim() != drv["BillingName"].ToString().Trim())
                    {
                        cust = "<br />(" + drv["CustomerID"].ToString() + ")";
                    }

                }

                hypBN.Text = string.Format("{0}{1}", drv["BillingName"].ToString(), cust);
            }


            Label lnkTransID = (Label)e.Row.FindControl("lnkTransID");
            lnkTransID.Text = DataBinder.Eval(e.Row.DataItem, "TransID").ToString(); lnkTransID.ToolTip = "Customer ID: " + DataBinder.Eval(e.Row.DataItem, "CustomerID").ToString() + "\n" +
                                  "Customer Name: " + DataBinder.Eval(e.Row.DataItem, "CustomerName").ToString();

        }

    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID;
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

    protected void btnExportNew_Click(object sender, EventArgs e)
    {

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        bool is_mac = WebUtil.IsMacOS(Request.UserAgent);

        DropDownList ddl = ddlSelectExportFormat;

        gvExport.DataSource = odsTransactions;

        string filename_prefix = "Update XP Summary Report";

        string export_type = ddl.SelectedValue.Trim().ToLower();


        // if you're using a mac, send out the xlsx format.
        if (export_type == "excel" && is_mac)
        {
            export_type = "excelxlsx";
        }

        switch (export_type)
        {
            case "excel":

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", gvExport);
                }

                break;


            case "excelxlsx":

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();

                    GridViewExportUtil.PrepareGridView(gvExport);
                    GridViewExportUtil.ExportV2(filename_prefix + ".xlsx", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();

                    GridViewExportUtil.PrepareGridView(gvExport);
                    GridViewExportUtil.ExportV2(filename_prefix + ".xlsx", gvExport);
                }
                break;

            case "csv":


                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport);

                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport);
                }

                break;

            case "tab":

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport);
                }
                break;

            case "pdf":

                this.ExportType = "pdf";

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    this.ExportType = "";
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, -1);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;

                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    this.ExportType = "";
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, -1);
                }
                break;

            default:
                // unknown export type!!!
                break;


        }

    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.PageSize = CommonUtility.Util.if_i(cboPageSize.SelectedValue, 0);
        this.CurrentPage = 1;
        SetDataSource(m_Prms, this.PageSize);
    }
    
}
