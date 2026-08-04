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
using System.Text;
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class frmInvoices : frmBaseDataEntry
{
    private decimal m_SubTotal = 0.0M, m_ShippingCost = 0.0M, m_TaxTotal = 0.0M, m_InvoiceTotal = 0.0M, m_DiscountTotal = 0.0M;

    public IList<InvoiceDetails> invoiceDetails
    {
        get
        {
            if (ViewState["InvoiceDet"] != null)
                return (IList<InvoiceDetails>)ViewState["InvoiceDet"];
            else
                return null;
        }
        set
        {
            ViewState["InvoiceDet"] = value;
        }
    }

    public bool PanelVisible
    {
        get { return pnlPaid.Visible; }
        set { pnlPaid.Visible = value; }
    }

    public string Invoice_ID
    {
        get
        {
            if (ViewState["InvoiceID"] != null)
                return ViewState["InvoiceID"].ToString();
            else
                return string.Empty;
        }
        set { ViewState["InvoiceID"] = value; }
    }

    public bool isReadOnly
    {
        get
        {
            if (ViewState["ReadOnly"] != null)
                return Convert.ToBoolean(ViewState["ReadOnly"]);
            else
                return false;
        }
        set { ViewState["ReadOnly"] = value; }
    }

    override protected void OnInit(EventArgs e)
    {
        WucCustomers1.GridRowCommand += new wucCustomers.GridRowCommandHandler(GridRowCommand);
        WucItems.GridRowCommand += new wucInventory.GridRowCommandHandler(WucItems_GridRowCommand);
        base.OnInit(e);
    }

    void WucItems_GridRowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string uid = str[0];

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@UID", uid);

        InvoiceItem items = data.GetInvoiceItems(prms)[0];

        InvoiceDetails objInvoiceDet = new InvoiceDetails();
        objInvoiceDet.ItemID = items.ItemID;
        objInvoiceDet.Quantity = 1;
        //objInvoiceDet.Tax = items.Tax;
        objInvoiceDet.ShippingCost = items.ShippingCost;
        objInvoiceDet.UnitCost = items.UnitCost;
        objInvoiceDet.Description = items.Description;
        objInvoiceDet.LineTotal = (items.UnitCost * objInvoiceDet.Quantity);

        bool isAdd = false;
        if (invoiceDetails != null)
        {
            if (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID == 0)
                invoiceDetails.Clear();

            for (int i = 0; i < invoiceDetails.Count; i++)
                if (invoiceDetails[i].ItemID == objInvoiceDet.ItemID)
                {
                    isAdd = true;
                    break;
                }
        }
        else
            invoiceDetails = new List<InvoiceDetails>();

        if (!isAdd)
        {
            invoiceDetails.Add(objInvoiceDet);
            UpdateInvoiceDetails(objInvoiceDet);
        }

        BindGrid_InvocieItems();
        WebDialogWindow2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    private void GridRowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string uid = str[0];

        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        prms.Add("@UID", uid);

        Customer cust = facade.GetCustomer(prms);

        CustomerID.Text = cust.CustomerID;
        CustomerName.Text = cust.CustomerName;
        ShippingAddress1.Text = cust.ShippingAddress;
        ShippingAddress2.Text = cust.ShippingAddress2;
        ShippingCity.Text = cust.ShippingCity;
        ShippingCountry.Text = cust.ShippingCountry;
        ShippingState.Text = cust.ShippingState;
        ShippingZip.Text = cust.ShippingZip;
        CustomerEmail.Text = cust.BillingEmail;

        BindGrid_InvocieItems();
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    public void BindGrid_InvocieItems()
    {
        grdInvoice.DataSource = invoiceDetails;
        grdInvoice.DataBind();

        if (invoiceDetails == null)
            invoiceDetails = new List<InvoiceDetails>();

        if (invoiceDetails.Count == 0 || invoiceDetails[0].ItemID == 0)
        {
            EmptyInvoiceDetails();
        }

        pnlGrid.Visible = (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID != 0);
    }

    private void EmptyInvoiceDetails()
    {
        invoiceDetails.Clear();
        invoiceDetails.Add(new InvoiceDetails());
        grdInvoice.DataSource = invoiceDetails;
        grdInvoice.DataBind();

        // Get the total number of columns in the GridView to know what the Column Span should be       
        int columnsCount = grdInvoice.Columns.Count;
        grdInvoice.Rows[0].Cells.Clear();

        // clear all the cells in the row      
        grdInvoice.Rows[0].Cells.Add(new TableCell());

        //add a new blank cell      
        grdInvoice.Rows[0].Cells[0].ColumnSpan = columnsCount;
        grdInvoice.Rows[0].Cells[0].CssClass = "EmptyDataRowStyle";

        //set No Results found to the new added cell       
        grdInvoice.Rows[0].Cells[0].Text = ".....No items for the Invoice....";
        grdInvoice.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
    }

    public void BindGrid_InvoiceID(string invoiceID)
    {
        this.Invoice_ID = invoiceID;
        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        Hashtable prms = new Hashtable();

        prms.Add("@InvoiceID", invoiceID);
        Invoice item = data.lstSearchInvoice(prms);

        FormBinding.BindObjectToControls(item, pnlDetails);
        SentDate.Text = cleanDate(item.SentDate);
        DueDate.Text = cleanDate(item.DueDate);
        CustomerEmail.Text = item.CustomerEmail;
        PaidToDate.Text = item.PaidDate.ToShortDateString();
        Status.Text = ((Invoice.InvoiceStatus)item.StatusID).ToString();
        DiscountAmount.Text = item.DiscountAmount.ToString("c");
        TaxTotal.Text = item.TaxTotal.ToString("c");
        ShippingTotal.Text = item.ShippingTotal.ToString("c");
        //InvoiceNum.Text = item.InvoiceID.ToString();

        if (item.StatusID == (int)Invoice.InvoiceStatus.PAID)
            grdInvoice.Enabled = false;
        else
            grdInvoice.Enabled = true;

        this.invoiceDetails = data.GetInvoiceDetails(prms);
        BindGrid_InvocieItems();
        BindPaymentHistory(invoiceID);
    }

    public bool isSendEmail
    {
        get
        {
            if (ViewState["isEmail"] != null)
                return Convert.ToBoolean(ViewState["isEmail"]);
            else
                return false;
        }
        set { ViewState["isEmail"] = value; }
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
            if (Session[this.Page.ToString() + "CurrentPage"] == null)
                return 1;
            else
                return (int)Session[this.Page.ToString() + "CurrentPage"];
        }
        set { Session[this.Page.ToString() + "CurrentPage"] = value; }
    }

    public int PageSize
    {
        get
        {
            if (Session[this.Page.ToString() + "PageSize"] == null)
                return 10;
            else
                return (int)Session[this.Page.ToString() + "PageSize"];
        }
        set { Session[this.Page.ToString() + "PageSize"] = value; }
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
        get { return odsInvoice.SelectMethod; }
        set { odsInvoice.SelectMethod = value; }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsInvoice.SelectCountMethod; }
        set { odsInvoice.SelectCountMethod = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            LoadInvoiceStatus();

            this.EditMode = false;
            FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

            isReadOnly = !this.EditMode;
            this.Search(true);
            setReadonly();
            if (Request["x"] != null && Request["x"].ToString() == "0")
                this.FormNew();

            WucCustomers1.SetDataSource(new Hashtable(), 10);
        }
        // BindGrid();
        MasterPageTransactions myMasterObj = (MasterPageTransactions)this.Master;
        myMasterObj.SetActiveMenu(WebEnums.eMenu.IXP_ManageInvoice);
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
        grd.DataSourceID = "odsInvoice";
        this.CurrentPage = 1;
        grd.PageSize = this.PageSize = pagesize;
        this.m_Prms = prms;
        BindGrid();
    }

    public void Search(bool IsOnLoad)
    {
        //Populate search fields
        //hash table is use to store parameters which will be passed to the stored procedure

        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();

        if (InvoiceNum.Text != string.Empty)
            prms.Add("@InvoiceID", InvoiceNum.Text);

        if (txtCustomerID.Text != string.Empty)
            prms.Add("@CustomerID", txtCustomerID.Text);

        if (txtCustomerName.Text != string.Empty)
            prms.Add("@CustomerName", txtCustomerName.Text);

        if (SearchBeginDate.Text != string.Empty)
            prms.Add("@FromDate", SearchBeginDate.Text);

        if (SearchEndDate.Text != string.Empty)
            prms.Add("@ToDate", SearchEndDate.Text);

        if (SearchBeginDate.Text != string.Empty || SearchEndDate.Text != string.Empty)
        {
            if (DateType.SelectedIndex == 0)
                prms.Add("@IsInvoice", true);
            else if (DateType.SelectedIndex == 1)
                prms.Add("@IsSent", true);
            else if (DateType.SelectedIndex == 2)
                prms.Add("@IsPaid", true);
            else if (DateType.SelectedIndex == 3)
                prms.Add("@IsDue", true);
        }

        if (StatusID.SelectedIndex > 0)
            prms.Add("@StatusID", StatusID.SelectedValue);

        this.SetDataSource(prms, 10);

        if (grd.Rows.Count == 0)
        {
            this.FormClear();
        }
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
        Invoice item = new Invoice();
        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        Hashtable prms = new Hashtable();
        prms.Add("@InvoiceID", this.RecordID);

        item = data.lstSearchInvoice(prms);

        this.CurrentObject = item;
        FormBinding.BindObjectToControls(item, pnlDetails);
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);

        DiscountPercent.Text = item.DiscountPercent.ToString();
        TaxPercent.Text = item.TaxPercent.ToString();

        this.RecordID = item.InvoiceID.ToString();
        setValues(item.InvoiceID.ToString());
    }

    public override void FormClear()
    {
        FormHandler.ClearAllControls(pnlDetails);
        clearAll();
    }

    public override bool FormSave()
    {
        DataMerchantApp data = new DataMerchantApp();
        Invoice item = null;
        InvoiceDetails objInvoiceDet = null;

        if (this.Adding)
            item = new Invoice();
        else
            item = (Invoice)this.CurrentObject;

        FormBinding.BindControlsToObject(item, pnlDetails);

        item.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);

        bool perform = false;

        if (isSendEmail)
        {
            item.SentDate = DateTime.Now;
            item.StatusID = (int)Invoice.InvoiceStatus.UNPAID;
        }
        else
        {
            item.SentDate = DateTime.Today;
            item.StatusID = (int)Invoice.InvoiceStatus.DRAFT;
        }

        if (TaxPercent.Text != string.Empty)
            item.TaxPercent = Convert.ToDecimal(TaxPercent.Text.Replace("%", "").Replace("$", ""));
        if (DiscountPercent.Text != string.Empty)
            item.DiscountPercent = Convert.ToDecimal(DiscountPercent.Text.Replace("%", "").Replace("$", ""));
        item.SubTotal = Convert.ToDecimal(SubTotal.Text.Replace("$", ""));
        item.DiscountAmount = (item.DiscountPercent * Convert.ToDecimal(SubTotal.Text.Replace("$", ""))) / 100;
        item.TaxTotal = item.TaxPercent
            * (Convert.ToDecimal(SubTotal.Text.Replace("$", "")) -
            item.DiscountAmount) / 100;
        m_ShippingCost = item.ShippingTotal = Convert.ToDecimal(ShippingTotal.Text.Replace("$", ""));
        item.InvoiceTotal = (m_ShippingCost +
            Convert.ToDecimal(item.TaxTotal)
            + Convert.ToDecimal(SubTotal.Text.Replace("$", "")))
            - Convert.ToDecimal(item.DiscountAmount);
        item.CustomerEmail = CustomerEmail.Text;
        item.DeletedDate = DateTime.MinValue;
        item.ArchivedDate = DateTime.MinValue;

        if (this.Adding)
        {
            item.UserCreated = UserSessions.CurrentUser.UserName;

            perform = data.InsertInvoice(item);

            if (perform)
            {
                FormHandler.ClearAllControls(pnlGrid);
                CustomerID.Text = item.CustomerID;
            }
        }
        else
        {
            item.UserUpdated = UserSessions.CurrentUser.UserName;
            item.InvoiceID = Convert.ToInt32(Invoice_ID);

            perform = data.UpdateInvoice(item);
        }

        if (perform)
        {
            if (!this.EditMode && isSendEmail)
                this.ToggleButtons();
            this.EditMode = false;
            this.Adding = false;
            this.Search(false);
            this.RecordID = item.InvoiceID.ToString();

            if (invoiceDetails != null && (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID != 0))
            {
                for (int i = 0; i < invoiceDetails.Count; i++)
                {
                    objInvoiceDet = new InvoiceDetails();
                    objInvoiceDet = invoiceDetails[i];

                    objInvoiceDet.InvoiceID = Convert.ToInt32(this.RecordID);
                    objInvoiceDet.UserCreated = UserSessions.CurrentUser.UserName;
                    data.InsertInvoiceDetails(objInvoiceDet);
                }
            }

            this.ToggleButtons();
            this.FormShow(this.RecordID);

            if (isSendEmail)
            {
                /*email to the customer.*/
                StringBuilder sb = null;
                string subject = string.Empty;

                sb = new StringBuilder();
                string url = ConfigurationManager.AppSettings["HostedPayment"].ToString() + "?InvoiceUID=" + item.InvoiceUID;

                sb.Append("Hello " + item.CustomerName + ",<br/>");
                sb.Append("<p>You have an invoice for " + InvoiceTotal.Text + " due on " + item.DueDate.ToShortDateString() + " from " + UserSessions.CurrentMerchant.BusinessDBAName + ". Please follow the link below to view your invoice and make a payment.<br/>");
                sb.Append("<a href='" + url + "'>View your invoice</a></p><br/>");
                sb.Append("<p>Thank You,<br/>" + UserSessions.CurrentMerchant.BusinessDBAName + "<br/>" + UserSessions.CurrentMerchant.BusinessDBAPhone + "<br/> <a href='mailto:" + UserSessions.CurrentMerchant.BusinessEmailAddress + "'>" + UserSessions.CurrentMerchant.BusinessEmailAddress + "</a><br/>" + UserSessions.CurrentMerchant.BusinessFax + "</p>");

                string To = item.CustomerEmail;
                subject = "Customer Invoice Payment Due from " + UserSessions.CurrentMerchant.BusinessDBAName + ".";
                if (sb.Length > 0)
                {
                    FormHandler.SendEmail(subject, sb.ToString(), sb.ToString(), UserSessions.CurrentMerchant.BusinessEmailAddress, To, "", "", new Hashtable(), UserSessions.CurrentMerchant.MerchantAppUID);
                    Session["InvoiceUID"] = null; Session["InvoiceID"] = Invoice_ID;
                    wucMessage1.AddMessageError("Email is sent successfully.");
                    Response.Redirect("~/FormProfile/frmInvoices.aspx");
                }
            }
            else
            {
                wucMessage1.AddMessageStatus("Invoice saved successfully.");
                Response.Redirect("~/FormProfile/frmInvoices.aspx");
            }
        }
        else
        {
            wucMessage1.AddMessageError("Failed to save the invoice.");
        }

        return perform;
    }

    public override void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
        isReadOnly = !this.EditMode;
        btnSend.Enabled = true;
        setReadonly();
        this.ToggleButtons();
        Status.Text = ((Invoice.InvoiceStatus)Invoice.InvoiceStatus.DRAFT).ToString();
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        blError.Items.Clear();
        foreach (string str in this.Validatefields())
        {
            blError.Items.Add(new ListItem(str));
        }

        return (blError.Items.Count == 0) ? true : false;
    }

    protected IEnumerable<string> Validatefields()
    {
        if (string.IsNullOrEmpty(CustomerID.Text.Trim()))
            yield return "Please enter customerid.";

        if (string.IsNullOrEmpty(DueDate.Text.Trim()))
            yield return "Please enter due date.";


        if (isSendEmail)
        {
            if (string.IsNullOrEmpty(CustomerEmail.Text.Trim()))
                yield return "Customer email address is missing.";

            if ((invoiceDetails == null) || (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID == 0))
                yield return "Please add items to the invoice.";
        }
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        this.ToggleButtons();
        FormShow(this.RecordID);
        this.Adding = false;
    }

    public override void ToggleButtons()
    {
        btnCancel.Enabled = !btnCancel.Enabled;
        btnEdit.Enabled = !btnEdit.Enabled;
        btnNew.Enabled = !btnNew.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnAdd.Enabled = !btnAdd.Enabled;
        btnReset.Enabled = !btnReset.Enabled;
        defaultPanel.Enabled = !defaultPanel.Enabled;
    }

    public void BindGrid()
    {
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

        if (StatusID.SelectedIndex > 0)
            m_Prms.Add("@StatusID", StatusID.SelectedValue);

        lblRecordCount.Text = "Total Records Found: " + DataAccess.DataMerchantAppDao.SearchInvoicesPagingCount(m_Prms, 0, 0).ToString();

        grd.PageSize = this.PageSize;
        grd.PageIndex = this.CurrentPage - 1;
        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
        grd.SelectedIndex = grd.Rows.Count > 0 ? 0 : -1;

        BindGrid_InvocieItems();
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

    private void UpdateInvoiceDetails(InvoiceDetails objInvoiceDet)
    {
        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        if (Invoice_ID == string.Empty)
        {
            for (int i = 0; i < invoiceDetails.Count; i++)
            {
                if (invoiceDetails[i].ItemID == objInvoiceDet.ItemID)
                    invoiceDetails[i] = objInvoiceDet;
            }
        }
        else
        {
            objInvoiceDet.InvoiceID = Convert.ToInt32(Invoice_ID);
            objInvoiceDet.UserCreated = UserSessions.CurrentUser.UserName;

            if (objInvoiceDet.UnitCost > 0.0M && objInvoiceDet.Quantity > 0)
                data.InsertInvoiceDetails(objInvoiceDet);
            Hashtable prms = new Hashtable();
            prms.Add("@InvoiceID", Invoice_ID);
            invoiceDetails = data.GetInvoiceDetails(prms);
        }
    }

    public string cleanDate(DateTime date)
    {
        if (date.Equals(DateTime.MinValue) || date.Equals(DateTime.MaxValue))
            return string.Empty;
        else
            return date.ToShortDateString();
    }

    public void clearAll()
    {
        Invoice_ID = string.Empty;
        invoiceDetails = null;
        InvoiceID.Text = string.Empty;
        InvoiceTotal.Text = string.Empty;
        SubTotal.Text = string.Empty;
        PaidToDate.Text = string.Empty;
        TaxTotal.Text = string.Empty;
        CustomerID.Text = string.Empty;
        CustomerName.Text = string.Empty;
        SentDate.Text = string.Empty;
        ShippingAddress1.Text = string.Empty;
        PONumber.Text = string.Empty;
        CustomInfo1.Text = string.Empty;
        CustomInfo2.Text = string.Empty;
        CustomInfo3.Text = string.Empty;
        DueDate.Text = string.Empty;
        Status.Text = string.Empty;
        CustomerEmail.Text = string.Empty;
        ShippingTotal.Text = string.Empty;
        DiscountPercent.Text = string.Empty;
        TaxPercent.Text = string.Empty;
        ShippingZip.Text = string.Empty;
        ShippingAddress2.Text = string.Empty;
        ShippingCity.Text = string.Empty;
        ShippingCountry.Text = string.Empty;
        ShippingState.Text = string.Empty;
        BindGrid_InvocieItems();
        pnlPayment.Visible = false;
    }

    public void setReadonly()
    {
        // pnlButtons.Visible = !(isReadOnly);
        PONumber.ReadOnly = isReadOnly;
        CustomInfo1.ReadOnly = isReadOnly;
        CustomInfo2.ReadOnly = isReadOnly;
        CustomInfo3.ReadOnly = isReadOnly;
        CustomerEmail.ReadOnly = isReadOnly;
        TaxPercent.ReadOnly = isReadOnly;
        DiscountPercent.ReadOnly = isReadOnly;

        lnkCustomers.Visible = !isReadOnly;
        DueDate.ReadOnly = isReadOnly;
        DueCal.Enabled = !isReadOnly;
        DiscountPercent.ReadOnly = isReadOnly;
        TaxPercent.ReadOnly = isReadOnly;
        DiscountPercent.Attributes.Add("style", "background-color:white;");
        TaxPercent.Attributes.Add("style", "background-color:white;");

        System.Drawing.Color col = System.Drawing.Color.White;

        grdInvoice.Enabled = !isReadOnly;
        if (isReadOnly)
        {
            col = System.Drawing.Color.LightGray;

            DiscountPercent.Attributes.Add("style", "background-color:lightGray;");
            TaxPercent.Attributes.Add("style", "background-color:lightGray;");
        }

        PONumber.BackColor = col;
        CustomInfo1.BackColor = col;
        CustomInfo2.BackColor = col;
        CustomInfo3.BackColor = col;
        CustomerEmail.BackColor = col;
        TaxPercent.BackColor = col;
        DiscountPercent.BackColor = col;
        DueDate.BackColor = col;
        ShippingAddress1.BackColor = col;
        ShippingAddress2.BackColor = col;
        ShippingCity.BackColor = col;
        ShippingCountry.BackColor = col;
        ShippingState.BackColor = col;
        ShippingZip.BackColor = col;
    }

    private void DeleteInvoiceDetails(InvoiceDetails objInvoiceDet)
    {
        DataMerchantApp data = new DataMerchantApp();

        if (Invoice_ID == string.Empty)
        {
            for (int i = 0; i < invoiceDetails.Count; i++)
            {
                if (invoiceDetails[i].ItemID == objInvoiceDet.ItemID)
                {
                    invoiceDetails.RemoveAt(i);
                    break;
                }
            }
        }
        else
        {
            objInvoiceDet.InvoiceID = Convert.ToInt32(Invoice_ID);
            objInvoiceDet.DeletedDate = DateTime.Now.Date;
            objInvoiceDet.UserUpdated = UserSessions.CurrentUser.UserName;

            data.UpdateInvoiceDetails(objInvoiceDet);
            Hashtable prms = new Hashtable();
            prms.Add("@InvoiceID", Invoice_ID);
            invoiceDetails = data.GetInvoiceDetails(prms);
        }
    }

    private void BindPaymentHistory(string invoiceID)
    {
        DataSet ds = new DataSet();
        if (invoiceID != string.Empty)
        {
            ds = DataAccess.DataMerchantAppDao.GetInvoicePaymentHistory(invoiceID);
            grdPayment.DataSource = ds;
        }
        else
            grdPayment.DataSource = null;

        grdPayment.DataBind();
        pnlPayment.Visible = (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0);
    }

    private void setValues(string invoiceID)
    {
        BindGrid_InvoiceID(invoiceID);
        PanelVisible = (Status.Text == Invoice.InvoiceStatus.PAID.ToString());
        isReadOnly = ((PaidToDate.Text != DateTime.MinValue.ToShortDateString() && PaidToDate.Text != string.Empty) || (!this.EditMode));
        btnEdit.Enabled = !(Status.Text == Invoice.InvoiceStatus.PAID.ToString());
        btnSend.Enabled = !(Status.Text == Invoice.InvoiceStatus.PAID.ToString());
        setReadonly();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (grd.Rows.Count == 0 || this.RecordID.Trim() == string.Empty)
        {
            BindGrid_InvocieItems();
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
            FormHandler.SetControlEditMode(pnlDetails, this.EditMode);
            setReadonly();
            lnkCustomers.Visible = false;
            BindGrid();
            BindGrid_InvocieItems();
        }
        else
            this.FormCancel();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.FormNew();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        this.isSendEmail = false;
        if (this.FormDataCheck())
            this.FormSave();
        else
            EmptyInvoiceDetails();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            wucMessage1.AddMessageError(CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE);
            return;
        }

        m_Prms.Clear();
        //FormNew();
        this.FormClear();
        this.CurrentPage = 1;
        grd.PageIndex = 0;
        this.Search(false);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        FormHandler.ClearAllControls(defaultPanel);
        m_Prms.Clear();
        //FormNew();
        SearchBeginDate.Text = string.Empty;
        SearchEndDate.Text = string.Empty;
        DateType.SelectedIndex = -1;
        StatusID.SelectedIndex = 0;

        this.CurrentPage = 1;
        ListHandler.ListFindItem(cboPageSize, "10");
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        grd.SelectedIndex = -1;
        BindGrid();
    }

    protected void lnkCustomers_Click(object sender, EventArgs e)
    {
        WucCustomers1.SetDataSource(new Hashtable(), 10);
        WebDialogWindow1.Modal = true;
        WebDialogWindow1.InitialLocation = Infragistics.Web.UI.LayoutControls.DialogWindowPosition.Centered;
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        BindGrid_InvocieItems();
    }

    protected void odsInvoice_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        grd.PageSize = this.PageSize;
        e.InputParameters[0] = this.m_Prms;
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

                LinkButton lnk1 = ((LinkButton)e.Row.Cells[7].FindControl("lnkDelete"));
                LinkButton lnk2 = ((LinkButton)e.Row.Cells[7].FindControl("lnkArchive"));
                LinkButton lnk3 = ((LinkButton)e.Row.Cells[7].FindControl("lnkEdit"));

                lnk1.CssClass = "boxEnabled";
                lnk2.CssClass = "boxEnabled";
                lnk3.CssClass = "boxEnabled";

                lnk1.Enabled = lnk2.Enabled = lnk3.Enabled = true;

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

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;
        Hashtable prms = new Hashtable();
        DataMerchantApp data = new DataMerchantApp();
        Invoice item = null;

        if (e.CommandSource is LinkButton)
        {
            grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            this.RecordID = ((LinkButton)e.CommandSource).CommandArgument;
            prms.Add("@InvoiceID", this.RecordID);
            item = data.lstSearchInvoice(prms);
            Invoice_ID = item.InvoiceID.ToString();
            grd.SelectedIndex = grdRow.RowIndex;
            clearAll();
        }
        else
            return;

        switch (e.CommandName)
        {
            case "EditInvoice":

                FormShow(this.RecordID);
                grd.SelectedIndex = grdRow.RowIndex;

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
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid();
    }

    protected void InvoiceType_SelectedIndexChanged(object sender, EventArgs e)
    {
        grd.SelectedIndex = -1;
        this.CurrentPage = 1;
        BindGrid();
        if (InvoiceType.SelectedValue == "2")
            btnSend.Enabled = btnEdit.Enabled = false;
    }

    protected void btnSendEmail_Click(object sender, EventArgs e)
    {
        this.isSendEmail = true;
        if (this.FormDataCheck())
            this.FormSave();
        else
            EmptyInvoiceDetails();
    }

    protected void grdInvoice_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        InvoiceDetails objInvoiceDet = new InvoiceDetails();

        objInvoiceDet.ItemID = Convert.ToInt32(grdInvoice.Rows[e.RowIndex].Cells[1].Text);
        objInvoiceDet.Description = ((TextBox)grdInvoice.Rows[e.RowIndex].FindControl("txtDescription")).Text;
        objInvoiceDet.UnitCost = DataLayer.Field2Dec(((TextBox)grdInvoice.Rows[e.RowIndex].FindControl("txtUnitcost")).Text);
        objInvoiceDet.Quantity = DataLayer.Field2Int(((TextBox)grdInvoice.Rows[e.RowIndex].FindControl("txtQuantity")).Text);
        objInvoiceDet.ShippingCost = DataLayer.Field2Dec(((TextBox)grdInvoice.Rows[e.RowIndex].FindControl("txtShipcost")).Text);

        if (objInvoiceDet.Quantity != 0 && objInvoiceDet.UnitCost != 0.0M)
            objInvoiceDet.LineTotal = objInvoiceDet.Quantity * objInvoiceDet.UnitCost;

        UpdateInvoiceDetails(objInvoiceDet);
        grdInvoice.EditIndex = -1;
        BindGrid_InvocieItems();
    }

    protected void grdInvoice_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdInvoice.EditIndex = e.NewEditIndex;
        BindGrid_InvocieItems();
    }

    protected void grdInvoice_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdInvoice.EditIndex = -1;
        BindGrid_InvocieItems();
    }

    protected void grdInvoice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInvoice.PageIndex = e.NewPageIndex;
        BindGrid_InvocieItems();
    }

    protected void grdInvoice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                m_SubTotal = 0.0M;
                m_InvoiceTotal = 0.0M;
                m_ShippingCost = 0.0M;
                m_DiscountTotal = 0.0M;
                m_TaxTotal = 0.0M;

                break;

            case DataControlRowType.DataRow:

                if (grdInvoice.EditIndex != e.Row.RowIndex || grdInvoice.EditIndex == -1)
                {
                    ((LinkButton)e.Row.FindControl("lnkUpdate")).Attributes.Add("style", "display: none;");
                    ((LinkButton)e.Row.FindControl("lnkCancel")).Attributes.Add("style", "display: none;");
                    ((LinkButton)e.Row.FindControl("lnkEdit")).Attributes.Add("style", "display: inline;");
                    ((LinkButton)e.Row.FindControl("lnkDelete")).Attributes.Add("style", "display: inline;");

                    ((Label)e.Row.Cells[3].FindControl("lblUnitCost")).Text = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "UnitCost")).ToString("c2");
                    ((Label)e.Row.Cells[5].FindControl("lblShipCost")).Text = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "ShippingCost")).ToString("c2");
                    ((Label)e.Row.Cells[4].FindControl("lblQuantity")).Text = DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Quantity")).ToString();
                    ((Label)e.Row.Cells[2].FindControl("lblDescription")).Text = DataLayer.Field2Str(DataBinder.Eval(e.Row.DataItem, "Description"));
                }
                else
                {
                    ((LinkButton)e.Row.FindControl("lnkUpdate")).Attributes.Add("style", "display: inline;");
                    ((LinkButton)e.Row.FindControl("lnkCancel")).Attributes.Add("style", "display: inline;");
                    ((LinkButton)e.Row.FindControl("lnkEdit")).Attributes.Add("style", "display: none;");
                    ((LinkButton)e.Row.FindControl("lnkDelete")).Attributes.Add("style", "display: none;");

                    ((TextBox)e.Row.Cells[3].FindControl("txtUnitCost")).Text = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "UnitCost")).ToString("N2");
                    ((TextBox)e.Row.Cells[5].FindControl("txtShipCost")).Text = DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "ShippingCost")).ToString("N2");
                    ((TextBox)e.Row.Cells[4].FindControl("txtQuantity")).Text = DataLayer.Field2Int(DataBinder.Eval(e.Row.DataItem, "Quantity")).ToString();
                    ((TextBox)e.Row.Cells[2].FindControl("txtDescription")).Text = DataLayer.Field2Str(DataBinder.Eval(e.Row.DataItem, "Description"));
                }

                LinkButton lnk1 = ((LinkButton)e.Row.Cells[7].FindControl("lnkEdit"));
                LinkButton lnk2 = ((LinkButton)e.Row.Cells[7].FindControl("lnkDelete"));
                lnk1.CssClass = "boxEnabled";
                lnk2.CssClass = "boxEnabled";
                lnk1.Enabled = lnk2.Enabled = true;

                if (grdInvoice.Enabled == false)
                {
                    lnk1.CssClass = "boxDisabled";
                    lnk2.CssClass = "boxDisabled";
                    lnk1.Enabled = lnk2.Enabled = false;
                }

                m_ShippingCost += DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Shippingcost")) * DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Quantity"));
                m_SubTotal += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Unitcost")) * Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Quantity"));
                e.Row.Cells[6].Text = Convert.ToDecimal(DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Shippingcost")) * DataLayer.Field2Dec(DataBinder.Eval(e.Row.DataItem, "Quantity"))).ToString("c");

                break;

            case DataControlRowType.Footer:

                if (DiscountPercent.Text.Replace("%", "").Trim() != string.Empty && DiscountPercent.Text.Replace("%", "").Trim() != "0")
                    m_DiscountTotal = (Convert.ToDecimal(DiscountPercent.Text.Replace("%", "").Trim()) * m_SubTotal) / 100;

                if (TaxPercent.Text.Replace("%", "").Trim() != string.Empty && TaxPercent.Text.Replace("%", "").Trim() != "0")
                    m_TaxTotal = (Convert.ToDecimal(TaxPercent.Text.Replace("%", "").Trim()) * (m_SubTotal - m_DiscountTotal)) / 100;

                m_InvoiceTotal = (m_SubTotal + m_ShippingCost + m_TaxTotal) - m_DiscountTotal;

                ShippingTotal.Text = m_ShippingCost.ToString("c");
                InvoiceTotal.Text = m_InvoiceTotal.ToString("c");
                DiscountAmount.Text = m_DiscountTotal.ToString("c");
                TaxTotal.Text = m_TaxTotal.ToString("c");
                SubTotal.Text = m_SubTotal.ToString("c");

                break;
        }
    }

    protected void grdInvoice_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        InvoiceDetails objInvoiceDet = new InvoiceDetails();

        objInvoiceDet.ItemID = Convert.ToInt32(grdInvoice.Rows[e.RowIndex].Cells[1].Text);
        objInvoiceDet.Description = ((Label)grdInvoice.Rows[e.RowIndex].FindControl("lblDescription")).Text;
        objInvoiceDet.UnitCost = DataLayer.Field2Dec(((Label)grdInvoice.Rows[e.RowIndex].FindControl("lblUnitcost")).Text.Replace("$", ""));
        objInvoiceDet.Quantity = DataLayer.Field2Int(((Label)grdInvoice.Rows[e.RowIndex].FindControl("lblQuantity")).Text.Replace("$", ""));
        objInvoiceDet.ShippingCost = DataLayer.Field2Dec(((Label)grdInvoice.Rows[e.RowIndex].FindControl("lblShipcost")).Text.Replace("$", ""));
        DeleteInvoiceDetails(objInvoiceDet);
        grdInvoice.EditIndex = -1;
        BindGrid_InvocieItems();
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
