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
using System.Text.RegularExpressions;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Text;
using System.Collections.Generic;

public partial class frmInventoryItems : frmBaseDataEntry
{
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
        get { return odsitems.SelectMethod; }
        set { odsitems.SelectMethod = value; }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsitems.SelectCountMethod; }
        set { odsitems.SelectCountMethod = value; }
    }

    protected IEnumerable<string> Validatefields()
    {
        if (string.IsNullOrEmpty(Name.Text.Trim()))
        {
            yield return "Please enter name.";
        }

        if (string.IsNullOrEmpty(UnitCost.Text.Trim()))
        {
            yield return "Please enter unit cost.";
        }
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

    public Unit GridHeight
    {
        set { grd.Height = value; }
    }

    public GridView Grid
    {
        get { return grd; }
    }

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override void FormShow(string ID)
    {
        InvoiceItem item = new InvoiceItem();
        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        Hashtable prms = new Hashtable();
        prms.Add("@UID", this.RecordID);

        item = data.GetInvoiceItem(prms);

        this.CurrentObject = item;
        FormBinding.BindObjectToControls(item, pnlItems);
        FormHandler.SetControlEditMode(pnlItems, this.EditMode);

        this.RecordID = item.ItemUID;
    }

    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlItems);
        clearAll();
    }

    public override bool FormSave()
    {
        DataMerchantApp data = new DataMerchantApp();
        InvoiceItem item = null;

        if (this.Adding)
            item = new InvoiceItem();
        else
            item = (InvoiceItem)this.CurrentObject;

        FormBinding.BindControlsToObject(item, pnlItems);
        item.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);

        bool perform = false;

        if (this.Adding)
        {
            item.UserCreated = UserSessions.CurrentUser.UserName;
            item.DateCreated = DateTime.Now;

            perform = data.InsertInvoiceInventory(item);
        }
        else
        {
            item.UserUpdated = UserSessions.CurrentUser.UserName;
            item.DateUpdated = DateTime.Now;
            item.ItemID = Convert.ToInt32(Item_ID);

            perform = data.UpdateInvoiceInventory(item);
        }

        if (perform)
        {
            this.EditMode = false;
            this.Adding = false;
            this.Search(false);
            this.RecordID = item.ItemUID;
            this.ToggleButtons();
            this.FormShow(this.RecordID);
            wucMessage1.AddMessageStatus("Your item has been saved to your inventory.");
            Response.Redirect("~/FormProfile/frmInventoryItems.aspx");
        }
        else
        {
            wucMessage1.AddMessageError("Failed to save the item.");
            Response.Redirect("~/FormProfile/frmInventoryItems.aspx");
        }

        return perform;
    }

    public override void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        FormHandler.SetControlEditMode(pnlItems, this.EditMode);
        this.ToggleButtons();
        Active.Checked = true;
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        foreach (string str in this.Validatefields())
        {
            blError.Items.Add(new ListItem(str));
        }

        return (blError.Items.Count == 0) ? true : false;
    }

    public override void FormCancel()
    {
        this.EditMode = false;

        FormShow(this.RecordID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        btnCancel.Enabled = !btnCancel.Enabled;
        btnNew.Enabled = !btnNew.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnReset.Enabled = !btnReset.Enabled;
        defaultPanel.Enabled = !defaultPanel.Enabled;

        if (ItemType.SelectedValue != "2")
            btnEdit.Enabled = !btnEdit.Enabled;
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsitems";
        this.CurrentPage = 1;
        this.PageSize = pagesize;
        grd.PageSize = pagesize;
        this.m_Prms = prms;
        BindGrid();
    }

    public void Search(bool IsOnLoad)
    {
        //Populate search fields
        //hash table is use to store parameters which will be passed to the stored procedure

        Hashtable prms = new Hashtable();

        if (txtItemID.Text.Trim() != string.Empty)
            prms.Add("@ItemID", txtItemID.Text);

        if (ItemName.Text.Trim() != string.Empty)
            prms.Add("@ItemName", ItemName.Text);

        if (MinPrice.Text.Trim() != string.Empty)
            prms.Add("@MinPrice", MinPrice.Text.Replace("$", "").Replace(",", ""));

        if (MaxPrice.Text.Trim() != string.Empty)
            prms.Add("@MaxPrice", MaxPrice.Text.Replace("$", "").Replace(",", ""));

        prms.Add("@ItemType", ItemType.SelectedValue);

        this.SetDataSource(prms, 10);

        if (grd.Rows.Count == 0)
        {
            this.FormClear();
        }
    }

    public void BindGrid()
    {
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        if (m_Prms == null)
            m_Prms = new Hashtable();

        if (!m_Prms.ContainsKey("@FromDate") && SearchBeginDate.Text != string.Empty)
            m_Prms.Add("@FromDate", SearchBeginDate.Text);

        if (!m_Prms.ContainsKey("@ToDate") && SearchEndDate.Text != string.Empty)
            m_Prms.Add("@ToDate", SearchEndDate.Text);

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
            m_Prms.Add("@SortOrder", "ItemID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        if (!m_Prms.ContainsKey("@ItemType") && ItemType.SelectedIndex > -1)
            m_Prms.Add("@ItemType", ItemType.SelectedValue);

        lblRecordCount.Text = "Total Records Found: " + DataGridPaging.GetItemsPagingRowCount(m_Prms, 0, 0).ToString();

        grd.PageSize = this.PageSize;
        grd.PageIndex = this.CurrentPage - 1;
        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;

        if (grd.Rows.Count == 0)
            grd.SelectedIndex = -1;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "Total Record(s) Found: 0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    private void clearAll()
    {
        FormHandler.ClearAllControls(pnlItems);
        ItemID.Text = "";
    }

    private void BindValues(string ItemUID)
    {
        Hashtable prms = new Hashtable();
        DataMerchantApp data = new DataMerchantApp();
        InvoiceItem item = new InvoiceItem();

        if (ItemUID != string.Empty)
            prms.Add("@UID", ItemUID);
        else if (Item_ID != string.Empty)
            prms.Add("@ItemID", Item_ID);
        if (prms.Count > 0)
        {
            IList<InvoiceItem> items = data.GetInvoiceItems(prms);
            if (items.Count > 0)
                item = items[0];
            Item_ID = item.ItemID.ToString();
            Session["ItemID"] = Item_ID;
            FormBinding.BindObjectToControls(item, pnlItems);
        }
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

    protected void Page_Load(object sender, EventArgs e)
    {
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            this.EditMode = false;
            FormHandler.SetControlEditMode(pnlItems, this.EditMode);

            this.Search(true);
            if (Request["x"] != null && Request["x"].ToString() == "0")
                this.FormNew();
        }

        MasterPageTransactions myMasterObj = (MasterPageTransactions)this.Master;
        myMasterObj.SetActiveMenu(WebEnums.eMenu.IXP_ManageInventory);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (grd.Rows.Count == 0 || this.RecordID.Trim() == string.Empty)
        {
            BindValues("");
            return;
        }

        this.EditMode = true;
        this.FormShow(this.RecordID);
        this.ToggleButtons();
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (this.RecordID.Equals(string.Empty))
        {
            this.EditMode = false;
            this.FormClear();
            this.ToggleButtons();
            FormHandler.SetControlEditMode(pnlItems, this.EditMode);
            BindValues("");
        }
        else
            this.FormCancel();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
            this.FormSave();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            wucMessage1.AddMessageError(CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE);
            return;
        }

        m_Prms.Clear();

        this.CurrentPage = 1;
        grd.PageIndex = 0;
        this.Search(false);
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.FormNew();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        m_Prms.Clear();
        this.CurrentPage = 1;
        grd.PageIndex = 0;

        SearchBeginDate.Text = string.Empty;
        SearchEndDate.Text = string.Empty;
        MinPrice.Text = "";
        MaxPrice.Text = "";
        txtItemID.Text = "";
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

        this.CurrentPage = 1;
        BindGrid();
        grd.SelectedIndex = -1;
        btnEdit.Enabled = !(ItemType.SelectedValue == "2");
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        grd.PageIndex = 0;
        this.CurrentPage = 1;
        this.PageSize = grd.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        grd.SelectedIndex = -1;
        BindGrid();
    }

    protected void odsitems_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string str = string.Empty;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnk1 = ((LinkButton)e.Row.Cells[0].FindControl("lnkDisable"));
            LinkButton lnk2 = ((LinkButton)e.Row.Cells[0].FindControl("lnkDelete"));
            lnk1.CssClass = "boxEnabled";
            lnk2.CssClass = "boxEnabled";

            if (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Active")))
                str = "Disable";
            else
                str = "Enable";

            lnk1.CommandName = str;
            lnk1.Text = str;
            lnk1.ToolTip = str;

            if (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Deleted")) == true)
            {
                lnk1.CssClass = "boxDisabled";
                lnk2.CssClass = "boxDisabled";
            }

            lnk2.Enabled = (lnk2.CssClass == "boxDisabled") ? false : true;
            lnk1.Enabled = (lnk1.CssClass == "boxDisabled") ? false : true;
        }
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
            this.RecordID = ((LinkButton)e.CommandSource).CommandArgument;
            prms.Add("@UID", this.RecordID);
            item = data.GetInvoiceItems(prms)[0];
            grd.SelectedIndex = grdRow.RowIndex;
            Item_ID = item.ItemID.ToString();
            clearAll();
        }
        else
            return;

        switch (e.CommandName)
        {
            case "EditItem":

                FormShow(this.RecordID);
                grd.SelectedIndex = grdRow.RowIndex;

                break;

            case "DeleteItem":

                item.Deleted = true;
                item.Active = true;
                data.UpdateInvoiceInventory(item);
                this.CurrentPage = 1;
                BindGrid();
                grd.SelectedIndex = -1;
                break;

            case "Disable":

                item.Active = false;
                item.Deleted = false;
                data.UpdateInvoiceInventory(item);
                this.CurrentPage = 1;
                BindGrid();
                grd.SelectedIndex = -1;
                break;

            case "Enable":

                item.Active = true;
                item.Deleted = false;

                data.UpdateInvoiceInventory(item);
                this.CurrentPage = 1;
                BindGrid();
                grd.SelectedIndex = -1;
                break;
        }
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid();
    }
}
