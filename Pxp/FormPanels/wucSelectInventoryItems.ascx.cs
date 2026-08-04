using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class wucInventory : System.Web.UI.UserControl
{
    public delegate void GridRowCommandHandler(object sender, GridViewCommandEventArgs e);
    public event GridRowCommandHandler GridRowCommand;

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
        set { ViewState["isSearch"] = value; pnlSearch.Visible = value; }
    }

    public bool isSelect
    {
        get
        {
            if (ViewState["Select"] != null)
                return Convert.ToBoolean(ViewState["Select"]);
            else
                return true;
        }
        set
        {
            ViewState["Select"] = value;
        }
    }

    public bool isSelectVisible
    {
        get
        {
            if (ViewState["SelectVisible"] != null)
                return Convert.ToBoolean(ViewState["SelectVisible"]);
            else
                return true;
        }
        set
        {
            ViewState["SelectVisible"] = value;
        }
    }

    public string Item_ID
    {
        get
        {
            if (ViewState["ItemID"] == null)
                return string.Empty;
            else
                return ViewState["ItemID"].ToString();
        }
        set { ViewState["ItemID"] = value; }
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

    public int CurrentPage1
    {
        get
        {
            if (ViewState["CurrentPage1"] == null)
                return 1;
            else
                return (int)ViewState["CurrentPage1"];
        }
        set { ViewState["CurrentPage1"] = value; }
    }

    public int PageSize1
    {
        get
        {
            if (ViewState["PageSize1"] == null)
                return 10;
            else
                return (int)ViewState["PageSize1"];
        }
        set { ViewState["PageSize"] = value; }
    }

    public SortDirection SortDirectionSearch1
    {
        get
        {
            if (ViewState["SortDirectionSearch1"] == null)
                return SortDirection.Descending;
            else
                return (SortDirection)ViewState["SortDirectionSearch1"];
        }
        set { ViewState["SortDirectionSearch1"] = value; }

    }

    public string SortOrder1
    {
        get
        {
            if (ViewState["SortOrder1"] == null)
                return string.Empty;
            else
                return ViewState["SortOrder1"].ToString();
        }
        set { ViewState["SortOrder1"] = value; }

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
        get { return odsitems.SelectMethod; }
        set { odsitems.SelectMethod = value; }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsitems.SelectCountMethod; }
        set { odsitems.SelectCountMethod = value; }
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsitems";
        this.CurrentPage1 = 1;
        this.PageSize1 = pagesize;
        grd.PageIndex = 0;
        grd.PageSize = pagesize;
        this.m_Prms = prms;
        BindGrid();
    }

    private void BindGrid()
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
        this.PageSize1 = Convert.ToInt32(cboPageSize.SelectedValue);

        if (!m_Prms.ContainsKey("@FromDate") && SearchBeginDate.Text != string.Empty)
            m_Prms.Add("@FromDate", SearchBeginDate.Text);

        if (!m_Prms.ContainsKey("@ToDate") && SearchEndDate.Text != string.Empty)
            m_Prms.Add("@ToDate", SearchEndDate.Text);

        if (!m_Prms.ContainsKey("@MerchantID"))
            m_Prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        else
            m_Prms["@MerchantID"] = UserSessions.CurrentMerchant.ID;

        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize1);
        else
            m_Prms["@PageSize"] = this.PageSize1;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage1);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage1;

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "ItemID");
        else
            m_Prms["@SortOrder"] = this.SortOrder1;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch1);

        if (!m_Prms.ContainsKey("@ItemType") && ItemType.SelectedIndex > -1)
            m_Prms.Add("@ItemType", ItemType.SelectedValue);

        lblRecordCount.Text = "Total Records Found: " + DataGridPaging.GetItemsPagingRowCount(m_Prms, 0, 0).ToString();

        grd.PageSize = this.PageSize1;
        grd.PageIndex = this.CurrentPage1 - 1;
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
            if (m_Prms == null || m_Prms.Count == 0)
            {
                m_Prms = new Hashtable();
                SearchBeginDate.Text = string.Empty;
                SearchEndDate.Text = string.Empty;
            }

            this.CurrentPage1 = 1;
            BindGrid();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            WucMessage1.AddMessageError(CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE);
            return;
        }

        m_Prms.Clear();
        this.SearchParameters = null;

        this.CurrentPage1 = 1;
        grd.PageIndex = 0;

        if (ItemID.Text.Trim() != string.Empty)
            m_Prms.Add("@ItemID", ItemID.Text);

        if (ItemName.Text.Trim() != string.Empty)
            m_Prms.Add("@ItemName", ItemName.Text);

        if (MinPrice.Text.Trim() != string.Empty)
            m_Prms.Add("@MinPrice", MinPrice.Text.Replace("$", ""));

        if (MaxPrice.Text.Trim() != string.Empty)
            m_Prms.Add("@MaxPrice", MaxPrice.Text.Replace("$", ""));

        m_Prms.Add("@ItemType", ItemType.SelectedValue);

        this.BindGrid();
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage1 = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string str = string.Empty;

        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[1].Visible = isSelectVisible;
            e.Row.Cells[0].Visible = !isSelectVisible;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUID = (LinkButton)e.Row.FindControl("lnkUID");
            lnkUID.Text = "Select";
            lnkUID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "UID").ToString();
            lnkUID.Enabled = true;

            LinkButton lnk1 = ((LinkButton)e.Row.Cells[7].FindControl("lnkDisable"));
            LinkButton lnk2 = ((LinkButton)e.Row.Cells[7].FindControl("lnkDelete"));
            lnk1.CssClass = "boxEnabled";
            lnk2.CssClass = "boxEnabled";

            if (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Active")))
                str = "Disable";
            else
            {
                str = "Enable";
                lnkUID.Enabled = false;
            }

            lnk1.CommandName = str;
            lnk1.Text = str;
            lnk1.ToolTip = str;

            lnkUID.Enabled = isSelect;
            e.Row.Cells[1].Visible = isSelectVisible;
            e.Row.Cells[0].Visible = (isSelectVisible != true);

            if (isSearch == false || (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Deleted")) == true))
            {
                lnk1.CssClass = "boxDisabled";
                lnk2.CssClass = "boxDisabled";
            }

            lnkUID.Enabled = (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Deleted")) == false);

            lnk2.Enabled = (lnk2.CssClass == "boxDisabled") ? false : true;
            lnk1.Enabled = (lnk1.CssClass == "boxDisabled") ? false : true;
        }
    }

    protected void odsitems_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;
        Hashtable prms = new Hashtable();
        DataMerchantApp data = new DataMerchantApp();
        InvoiceItem item = null;
        if (e.CommandSource is LinkButton)
        {
            grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            prms.Add("@ItemID", grdRow.Cells[2].Text);
            item = data.GetInvoiceItems(prms)[0];
            grd.SelectedIndex = grdRow.RowIndex;
            Item_ID = item.ItemID.ToString();
        }
        else
            return;

        switch (e.CommandName)
        {
            case "EditItem":

                Session["ItemUID"] = item.ItemUID;
                Response.Redirect("frmAddEditInventoryItems.aspx");
                break;

            case "DeleteItem":

                item.Deleted = true;
                item.Active = true;
                data.UpdateInvoiceInventory(item);
                ListHandler.ListFindItem(ItemType, "2");

                if (m_Prms.ContainsKey("@ItemType"))
                    m_Prms.Remove("@ItemType");
                m_Prms.Add("@ItemType", ItemType.SelectedIndex);

                this.CurrentPage1 = 1;
                BindGrid();
                grd.SelectedIndex = -1;
                break;

            case "Disable":

                item.Active = false;
                item.Deleted = false;
                data.UpdateInvoiceInventory(item);

                ListHandler.ListFindItem(ItemType, "1");
                if (m_Prms.ContainsKey("@ItemType"))
                    m_Prms.Remove("@ItemType");
                m_Prms.Add("@ItemType", ItemType.SelectedIndex);

                this.CurrentPage1 = 1;
                BindGrid();
                grd.SelectedIndex = -1;
                break;

            case "Enable":

                item.Active = true;
                item.Deleted = false;

                data.UpdateInvoiceInventory(item);

                ListHandler.ListFindItem(ItemType, "0");
                if (m_Prms.ContainsKey("@ItemType"))
                    m_Prms.Remove("@ItemType");
                m_Prms.Add("@ItemType", ItemType.SelectedIndex);

                this.CurrentPage1 = 1;
                BindGrid();
                grd.SelectedIndex = -1;
                break;

            case "Select":

                if (this.GridRowCommand != null)
                {
                    this.GridRowCommand(grd, e);
                }
                break;
        }
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage1 = 1;
        this.SortOrder1 = e.SortExpression;
        this.SortDirectionSearch1 = e.SortDirection;
        this.BindGrid();
    }

    private int ConvertSortDirectionToSql(SortDirection direction)
    {
        int newSortDirection;

        switch (direction)
        {
            case SortDirection.Descending:
                newSortDirection = 1;
                this.SortDirectionSearch1 = SortDirection.Descending;
                break;

            default:
                newSortDirection = 0;
                this.SortDirectionSearch1 = SortDirection.Ascending;
                break;
        }

        return newSortDirection;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        m_Prms.Clear();
        this.SearchParameters = null;
        this.CurrentPage1 = 1;
        grd.PageIndex = 0;

        SearchBeginDate.Text = string.Empty;
        SearchEndDate.Text = string.Empty;
        MinPrice.Text = "";
        MaxPrice.Text = "";
        ItemID.Text = "";
        ItemName.Text = "";

        BindGrid();
        grd.SelectedIndex = -1;
    }

    protected void ItemType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!m_Prms.ContainsKey("@ItemType"))
            m_Prms.Add("@ItemType", ItemType.SelectedValue);
        else
            m_Prms["@ItemType"] = ItemType.SelectedValue;

        this.CurrentPage1 = 1;
        BindGrid();
        grd.SelectedIndex = -1;
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        grd.PageIndex = 0;
        this.CurrentPage1 = 1;
        this.PageSize1 = grd.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        grd.SelectedIndex = -1;
        BindGrid();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("frmAddEditInventoryItems.aspx?x=", true);
    }

}
