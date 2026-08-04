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


public partial class wucTransLevelDataGrid : System.Web.UI.UserControl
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

    public string DataSourceSelectMethod
    {
        get { return odsTransactions.SelectMethod; }
        set
        {
            odsTransactions.SelectMethod = value;
        }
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

    private string _DisplayType = "";

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[17].Visible = true;
                grd.Columns[18].Visible = true;

                grd.Columns[7].Visible = false;
                grd.Columns[8].Visible = false;

                this._DisplayType = type.ToLower().Trim();
                break;
        }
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
            m_Prms.Add("@SortOrder", "TRANSID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;

        lblRecordCount.Text = DataGridPaging.GetLevelDataTransPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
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
        Session["frmAddLevelData_PostBackURL"] = "~/FormTransaction/frmLevelDataTrans.aspx";
        
        if (!this.IsPostBack)
        {
            this.CurrentPage = 1;
        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        m_Amount = 0;
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                Literal liCard = (Literal)e.Row.FindControl("litCard");

                string card_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CardTypeID"));

                string trans_date = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "TransDate"));

                DateTime dtTransDate = DateTime.MinValue;
                if (CommonUtility.Util.IsValidDateTime(trans_date))
                {
                    dtTransDate = DateTime.Parse(trans_date);
                }

                int status_id = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "StatusID"), -1); // don't use 0. it signifies success.

                if (card_type != "0")
                {
                    liCard.Text = string.Format("<div style='background-image:url({1}images/vmad.jpg)' class='cardlogo LOGO{0}'></div>", card_type, WebUtil.GetBaseUrl());
                }

                string transtype = DataBinder.Eval(e.Row.DataItem, "TransTypeID").ToString();
                decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"));

                if (transtype == "314" || transtype == "326" || transtype == "414")
                {
                    amt = amt * -1;
                }

                e.Row.Cells[4].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", amt);

                HtmlTable objHT = (HtmlTable)e.Row.FindControl("tbCard");
                objHT.Visible = true;

                if (amt < 0)
                    e.Row.Cells[4].ForeColor = System.Drawing.Color.Red;

                this.m_Amount += amt;

                DataRowView drv = (DataRowView)e.Row.DataItem;

                HyperLink hypBN = (HyperLink)e.Row.FindControl("hypBillingName");

                if (hypBN != null)
                {
                    if (this.IsExport)
                    {
                        hypBN.Text = drv["BillingName"].ToString();
                        hypBN.CssClass = "fakea";
                    }
                    else
                    {
                        string cust = "";
                        if (drv["CustomerID"] != null && drv["CustomerID"].ToString() != "")
                        {

                            // the reason we are using the customerid instead of the customerUID (preferred) is because the UID is not
                            // passed in with the query. and it add it in would require another join, which would make it 
                            // unnecesarily expensive.
                            hypBN.NavigateUrl = string.Format("~/FormProfile/frmCustomers.aspx?x=1&CustomerID={0}",
                                Server.UrlEncode(drv["CustomerID"].ToString())
                                );

                            hypBN.CssClass = "reala";

                            // if customername and customerid is different, then display customerid in parens.
                            if (drv["CustomerID"].ToString().Trim() != drv["BillingName"].ToString().Trim())
                            {
                                cust = "<br />(" + drv["CustomerID"].ToString() + ")";
                            }

                        }
                        else
                        {
                            hypBN.CssClass = "fakea";
                        }

                        hypBN.Text = string.Format("{0}{1}", drv["BillingName"].ToString(), cust);
                    }

                }


                HyperLink hyAN = (HyperLink)e.Row.FindControl("hypAccountNumber");
                Label lbAN = (Label)e.Row.FindControl("lblAccountNumber");
                if (CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "RecurringPaymentID").ToString(), 0) > 0
                    && transtype == "312"  // sale
                    )
                {
                    // transaction was created out of a recurring schedule.


                    hyAN.CssClass = "reala";
                    hyAN.ToolTip = "Transaction was a result of Recurring Payment ID: " + DataBinder.Eval(e.Row.DataItem, "RecurringPaymentID").ToString();
                    hyAN.NavigateUrl = string.Format("~/FormTransaction/frmPostRecurring.aspx?EditMode={0}&TransTypeID={1}&TransID={2}"
                            , "true"
                            , DataBinder.Eval(e.Row.DataItem, "TransTypeID").ToString()
                            , DataBinder.Eval(e.Row.DataItem, "RecurringPaymentID").ToString()
                            );

                    hyAN.Visible = true;
                    lbAN.Visible = false;

                }
                else
                {
                    hyAN.Visible = false;
                    lbAN.Visible = true;
                }
                break;

            case DataControlRowType.Footer:
                break;

        } //end switch
    }

    protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int refnum_index = 7;
        int authcode_index = 54;

        e.Row.Cells[refnum_index].Attributes.Add("class", "text");
        e.Row.Cells[authcode_index].Attributes.Add("class", "text");

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string transtype = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TransTypeID"));

            Label lbAmount = (Label)e.Row.FindControl("Label1");

            if (transtype == "314" || transtype == "326" || transtype == "414")
            {
                this.m_Amount += (-1 * Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount")));
                lbAmount.Text = string.Format("{0:F2}", (-1 * Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"))));
            }
            else
            {
                this.m_Amount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"));
            }

        }

    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID;
    }

    private void DecrementCurrentPage()
    {
        string page = WebUtil.GetMyPage();
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;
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

    protected void grd_DataBinding(object sender, EventArgs e)
    {
        this.m_Amount = 0;


    }

    protected void gvExport_DataBinding(object sender, EventArgs e)
    {
        this.m_Amount = 0;
    }

    protected void btnExportNew_Click(object sender, EventArgs e)
    {
        bool is_mac = WebUtil.IsMacOS(Request.UserAgent);

        GridViewExportUtil.SetCustomHeaders(gvExport);

        DropDownList ddl = ddlSelectExportFormat;

        gvExport.DataSource = odsTransactions;

        string filename_prefix = "CreditCardTransactions";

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
                    int pagesize = this.PageSize;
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
                    int pagesize = this.PageSize;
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
                    int pagesize = this.PageSize;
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
                    int pagesize = this.PageSize;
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
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, 8);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;

                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    this.ExportType = "";
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, 8);
                }
                break;

            default:
                // unknown export type!!!
                break;
        }

    }

}
