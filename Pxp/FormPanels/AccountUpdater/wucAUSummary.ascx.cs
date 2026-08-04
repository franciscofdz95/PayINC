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

public partial class wucAUSummary : System.Web.UI.UserControl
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

    public string ExportType
    {
        get
        {
            if (ViewState["ExportType"] == null)
                return string.Empty;
            else
                return (string)ViewState["ExportType"];
        }
        set { ViewState["ExportType"] = value; }
    }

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

    public string GridTitle
    {
        set { lblGridTitle.Text = value; }
    }

    public string ColumnName0
    {
        set { grd.HeaderRow.Cells[0].Text = value; }
    }

    private enum eTokenSource : int
    {
        NOTSET = 0,
        TransactionToken = 1,
        RecurringRulesToken = 2,
        CustomerVaultToken = 3,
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

        lblRecordCount.Text = DataGridPaging.GetAUSummaryPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        
        grd.DataBind();

        pnlExport.Visible = grd.Rows.Count > 0;

    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "0";
        grd.DataSource = null;
        grd.DataBind();
        pnlExport.Visible = grd.Rows.Count > 0;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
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
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                 Literal liCard = (Literal)e.Row.FindControl("litCard");
                 Literal liCard1 = (Literal)e.Row.FindControl("litCard1");

                string card_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CardTypeID"));

                if (card_type != "0")
                {
                    if(liCard != null)
                        liCard.Text = string.Format("<div style='background-image:url({1}images/vmad.jpg)' class='cardlogo LOGO{0}'></div>", card_type, WebUtil.GetBaseUrl());

                    if(liCard1 != null)
                        liCard1.Text = string.Format("<div style='background-image:url({1}images/vmad.jpg)' class='cardlogo LOGO{0}'></div>", card_type, WebUtil.GetBaseUrl());

                }

                break;

            case DataControlRowType.Footer:

                break;

        } //end switch
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        if (e.CommandName == "View")
        {
            int paymenttokenID = CommonUtility.Util.if_i(e.CommandArgument,0);
            Hashtable prm = new Hashtable();
            prm.Add("@PaymentTokenID", DataLayer.Int2Field (paymenttokenID));
            grdSummary.SetDataSource(prm, 10);
            dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

            return;
        }

        BindGrid();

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

    protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[3].Attributes.Add("class", "text");
            e.Row.Cells[4].Attributes.Add("class", "text");
        }
    }

    protected void grdCC_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add Today
            oTableCell = new TableCell();
            oTableCell.Text = "";
            oTableCell.CssClass = "mps-grid-heading";
            oTableCell.ColumnSpan = 6;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);


            //Add Today
            //oTableCell = new TableCell();
            //oTableCell.Text = "Recovery";
            //oTableCell.Font.Bold = true;
            //oTableCell.CssClass = "mps-grid-heading";
            //oTableCell.ColumnSpan = 2;
            //oTableCell.HorizontalAlign = HorizontalAlign.Center;
            //oGridViewRow.Cells.Add(oTableCell);

            //oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);


        }
    }

}
