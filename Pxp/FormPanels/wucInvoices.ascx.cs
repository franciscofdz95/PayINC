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
using System.Text;
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class wucInvoices : System.Web.UI.UserControl
{
    public object SearchParameters
    {
        get
        {
            if (HttpContext.Current.Session[this.Page.ToString() + "_SearchParamters"] == null)
                return null;
            else
                return HttpContext.Current.Session[this.Page.ToString() + "_SearchParamters"];
        }
        set { HttpContext.Current.Session[this.Page.ToString() + "_SearchParamters"] = value; }
    }

    public bool isSearch
    {
        get
        {
            if (ViewState["isSearch"] == null)
                return true;
            else return Convert.ToBoolean(ViewState["isSearch"]);
        }
        set { ViewState["isSearch"] = value; pnlSearch.Visible = value; if(StatusID.Items.Count > 0) StatusID.SelectedIndex = 0; }
    }

    public Hashtable m_Prms
    {
        get
        {
            if (HttpContext.Current.Session[this.Page.ToString() + "_m_Prms"] == null)
                return null;
            else
                return (Hashtable)HttpContext.Current.Session[this.Page.ToString() + "_m_Prms"];
        }
        set { HttpContext.Current.Session[this.Page.ToString() + "_m_Prms"] = value; }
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
                return "InvoiceID";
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
        DateType.SelectedIndex = -1;
        grd.SelectedIndex = -1;
        BindGrid();
    }

    public void BindGrid()
    {
        SearchParameter sp;

        //Populate search fields
        if (this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
        }
        else
        {
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;
        }

        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        if (m_Prms == null)
            m_Prms = new Hashtable();

        if (!m_Prms.ContainsKey("@MerchantID"))
            m_Prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        else
            m_Prms["@MerchantID"] = UserSessions.CurrentMerchant.ID;

        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize);
        else
            m_Prms["@PageSize"] = this.PageSize;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage;

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "InvoiceID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        if (!m_Prms.ContainsKey("@InvoiceType"))
            m_Prms.Add("@InvoiceType", InvoiceType.SelectedValue);
        else
            m_Prms["@InvoiceType"] = InvoiceType.SelectedValue;

        if (m_Prms.ContainsKey("@StatusID"))
            m_Prms.Remove("@StatusID");

        if (isSearch)
        {
            if (StatusID.SelectedIndex > 0)
                m_Prms.Add("@StatusID", StatusID.SelectedValue);
        }

        lblRecordCount.Text = "Total Records Found: " + DataAccess.DataMerchantAppDao.SearchInvoicesPagingCount(m_Prms, 0, 0).ToString();

        grd.PageSize = this.PageSize;
        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;

        if (grd.SelectedIndex == -1)
            grd.SelectedIndex = 0;

        string invoiceID = string.Empty;
        if (grd.Rows.Count > 0 && grd.SelectedIndex > -1)
            invoiceID = grd.Rows[grd.SelectedIndex].Cells[0].Text;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "Total Record(s) Found: 0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    private bool DeleteInvoice(Invoice item)
    {
        DataMerchantApp data = new DataMerchantApp();
        return data.UpdateInvoice(item);
    }

    private bool ArchiveInvoice(Invoice item)
    {
        DataMerchantApp data = new DataMerchantApp();
        return data.UpdateInvoice(item);
    }

    private bool UpdateInvoice(Invoice item)
    {
        DataMerchantApp data = new DataMerchantApp();

        if (InvoiceID.Text.Trim() == string.Empty)
        {
            data.InsertInvoice(item);

            if (item.InvoiceID == -1)
            {
                InvoiceID.Text = "";
                return false;
            }
            else
            {
                InvoiceID.Text = item.InvoiceID.ToString();
                return true;
            }
        }
        else
            return data.UpdateInvoice(item);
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

    public void LoadInvoiceStatus()
    {
        StatusID.Items.Clear();
        foreach (int value in Enum.GetValues(typeof(Invoice.InvoiceStatus)))
        {
            StatusID.Items.Add(new ListItem(Enum.GetName(typeof(Invoice.InvoiceStatus), value), value.ToString()));
        }
        StatusID.Items.Insert(0, "All");
        StatusID.SelectedIndex = 0;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            if (m_Prms == null || m_Prms.Count == 0)
            {
                m_Prms = new Hashtable();
                LoadInvoiceStatus();
                DateType.SelectedIndex = -1;
            }

            this.CurrentPage = 1;
            BindGrid();
        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        grd.SelectedIndex = -1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                LinkButton lnk1 = ((LinkButton)e.Row.Cells[7].FindControl("lnkDelete"));
                LinkButton lnk2 = ((LinkButton)e.Row.Cells[7].FindControl("lnkArchive"));
                LinkButton lnk3 = ((LinkButton)e.Row.Cells[7].FindControl("lnkEdit"));

                lnk1.CssClass = "boxEnabled";
                lnk2.CssClass = "boxEnabled";
                lnk3.CssClass = "boxEnabled";

                lnk1.Enabled = lnk2.Enabled = lnk3.Enabled = true;

                if (isSearch == false)
                {
                    lnk1.CssClass = "boxDisabled";
                    lnk2.CssClass = "boxDisabled";
                }

                if (InvoiceType.SelectedIndex == 1)
                    lnk2.CssClass = "boxDisabled";

                if (InvoiceType.SelectedIndex == 2)
                {
                    lnk1.CssClass = "boxDisabled";
                    lnk2.CssClass = "boxDisabled";
                }

                if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "StatusID")) == (int)Invoice.InvoiceStatus.PAID)
                    lnk1.CssClass = "boxDisabled";

                lnk2.Enabled = (lnk2.CssClass == "boxDisabled") ? false : true;
                lnk1.Enabled = (lnk1.CssClass == "boxDisabled") ? false : true;

                break;
        }
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;
        Hashtable prms = new Hashtable();
        DataMerchantApp data = new DataMerchantApp();
        Invoice item = null;

        if (e.CommandSource is LinkButton)
        {
            grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            prms.Add("@InvoiceID", grdRow.Cells[1].Text);
            item = data.lstSearchInvoice(prms);
            grd.SelectedIndex = grdRow.RowIndex;
        }
        else
            return;

        switch (e.CommandName)
        {
            case "EditInvoice":
                isSearch = false;
                Session["InvoiceUID"] = e.CommandArgument.ToString();
                Response.Redirect("frmAddEditInvoice.aspx");

                break;

            case "DeleteInvoice":

                item.DeletedDate = DateTime.Now;
                item.ArchivedDate = DateTime.MinValue;
                DeleteInvoice(item);
                grd.SelectedIndex = -1;
                BindGrid();
                break;

            case "Archive":

                item.ArchivedDate = DateTime.Now;
                item.DeletedDate = DateTime.MinValue;
                ArchiveInvoice(item);
                grd.SelectedIndex = -1;
                BindGrid();
                break;
        }
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        grd.SelectedIndex = -1;
        this.BindGrid();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        isSearch = false;
        grd.SelectedIndex = -1;
        Response.Redirect("frmAddEditInvoice.aspx?x=", true);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        FormHandler.ClearAllControls(defaultPanel);
        m_Prms.Clear();

        this.SearchParameters = null;
        SearchBeginDate.Text = string.Empty;
        SearchEndDate.Text = string.Empty;
        DateType.SelectedIndex = -1;
        StatusID.SelectedIndex = 0;

        this.CurrentPage = 1;
        grd.PageIndex = 0;
        ListHandler.ListFindItem(cboPageSize, "25");
        grd.PageSize = this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        grd.SelectedIndex = -1;
        BindGrid();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return;
        }

        this.SearchParameters = null;
        m_Prms.Clear();
        this.CurrentPage = 1;
        grd.PageIndex = 0;
        grd.SelectedIndex = -1;

        grd.PageSize = this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        if (InvoiceID.Text != string.Empty)
            m_Prms.Add("@InvoiceID", InvoiceID.Text);

        if (CustomerID.Text != string.Empty)
            m_Prms.Add("@CustomerID", CustomerID.Text);

        if (CustomerName.Text != string.Empty)
            m_Prms.Add("@CustomerName", CustomerName.Text);

        if (SearchBeginDate.Text != string.Empty)
            m_Prms.Add("@FromDate", SearchBeginDate.Text);

        if (SearchEndDate.Text != string.Empty)
            m_Prms.Add("@ToDate", SearchEndDate.Text);

        if (SearchBeginDate.Text != string.Empty && SearchEndDate.Text != string.Empty)
        {
            if (DateType.SelectedIndex == 0)
                m_Prms.Add("@IsInvoice", true);
            else if (DateType.SelectedIndex == 1)
                m_Prms.Add("@IsSent", true);
            else if (DateType.SelectedIndex == 2)
                m_Prms.Add("@IsPaid", true);
            else if (DateType.SelectedIndex == 3)
                m_Prms.Add("@IsDue", true);
        }

        if (StatusID.SelectedIndex > 0)
            m_Prms.Add("@StatusID", StatusID.SelectedValue);

        this.BindGrid();
    }

    protected void InvoiceType_SelectedIndexChanged(object sender, EventArgs e)
    {
        grd.SelectedIndex = -1;
        this.CurrentPage = 1;
        BindGrid();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        grd.PageIndex = 0;
        this.CurrentPage = 1;
        this.PageSize = grd.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        grd.SelectedIndex = -1;
        BindGrid();
    }
}
