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
public partial class wucCustomers : System.Web.UI.UserControl
{
    public delegate void GridRowCommandHandler(object sender, GridViewCommandEventArgs e);
    public event GridRowCommandHandler GridRowCommand;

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
                return SortDirection.Ascending;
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

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[20].Visible = true;
                grd.Columns[21].Visible = true;

                grd.Columns[7].Visible = false;
                grd.Columns[8].Visible = false;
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
        if (!m_Prms.ContainsKey("@MerchantAppUID"))
            m_Prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        else
            m_Prms["@MerchantAppUID"] = UserSessions.CurrentMerchant.MerchantAppUID;

        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize);
        else
            m_Prms["@PageSize"] = this.PageSize;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage;

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "CustomerID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        lblRecordCount.Text = "Total Records Found: " + DataGridPaging.GetCustomersPagingRowCount(m_Prms, 0, 0,this.ID).ToString();

        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "Total Record(s) Found: 0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            if (m_Prms == null)
                m_Prms = new Hashtable();
            lblGridTitle.Text = "Customer Search";
            this.CurrentPage = 1;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        m_Prms.Clear();

        this.CurrentPage = 1;
        grd.PageIndex = 0;
        if (txtCustomerID.Text.Trim() != string.Empty)
        {
            m_Prms.Add("@CustomerID", txtCustomerID.Text);
            m_Prms.Add("@CustomerIDOperator", CustomerIDOperator.SelectedItem.Value);
        }

        if (txtCustomerName.Text.Trim() != string.Empty)
        {
            m_Prms.Add("@CustomerName", txtCustomerName.Text);
            m_Prms.Add("@CustomerNameOperator", CustomerNameOperator.SelectedItem.Value);
        }

        if (txtCardNumber.Text.Trim() != string.Empty)
            m_Prms.Add("@CardNumber", txtCardNumber.Text);

        if (txtAccountNumber.Text.Trim() != string.Empty)
            m_Prms.Add("@AccountNumber", txtAccountNumber.Text);


        this.BindGrid();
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
            LinkButton lnkUID = (LinkButton)e.Row.FindControl("lnkUID");
            lnkUID.Text = "Select";
            lnkUID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "UID").ToString();
        }
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (this.GridRowCommand != null)
        {
            this.GridRowCommand(grd, e);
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

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        grd.Columns[9].Visible = true;
        grd.Columns[10].Visible = true;
        grd.Columns[11].Visible = true;
        grd.Columns[12].Visible = true;
        grd.Columns[13].Visible = true;
        grd.Columns[14].Visible = true;
        grd.Columns[15].Visible = true;
        grd.Columns[16].Visible = true;
        grd.Columns[17].Visible = true;
        grd.Columns[18].Visible = true;
        grd.Columns[19].Visible = true;
        this.BindGrid();

        FormHandler.Export2Excel("Credit Card Transactions.xls", grd);
        grd.Columns[9].Visible = false;
        grd.Columns[10].Visible = false;
        grd.Columns[11].Visible = false;
        grd.Columns[12].Visible = false;
        grd.Columns[13].Visible = false;
        grd.Columns[14].Visible = false;
        grd.Columns[15].Visible = false;
        grd.Columns[16].Visible = false;
        grd.Columns[17].Visible = false;
        grd.Columns[18].Visible = false;
        grd.Columns[19].Visible = false;
        this.BindGrid();
    }

    protected void btnPDF_Click(object sender, EventArgs e)
    {
        FormHandler.ExportToPDF(grd, true, "Credit CardTransactions");
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtCustomerID.Text = string.Empty;
        txtCustomerName.Text = string.Empty;
        CustomerIDOperator.SelectedIndex = 0;
        CustomerNameOperator.SelectedIndex = 0;
        txtCardNumber.Text = string.Empty;
        txtAccountNumber.Text = string.Empty;

    }
}
