using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Reflection;

public partial class wucAddEditInvoice : System.Web.UI.UserControl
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

        BindGrid();
        WebDialogWindow2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        Session["InvoiceID"] = null;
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

        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    public void BindGrid()
    {
        grdInvoice.DataSource = invoiceDetails;
        grdInvoice.DataBind();

        if (invoiceDetails == null)
            invoiceDetails = new List<InvoiceDetails>();

        if (invoiceDetails.Count == 0 || invoiceDetails[0].ItemID == 0)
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

        pnlGrid.Visible = (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID != 0);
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

        if (item.StatusID == (int)Invoice.InvoiceStatus.PAID)
            grdInvoice.Enabled = false;
        else
            grdInvoice.Enabled = true;

        this.invoiceDetails = data.GetInvoiceDetails(prms);
        BindGrid();
        BindPaymentHistory(invoiceID);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        setReadonly();

        if (!this.IsPostBack)
        {
            if (Request["x"] != null)
                Session["InvoiceUID"] = null;
            if (Session["InvoiceUID"] != null)
            {
                Hashtable prms = new Hashtable();
                prms.Add("@UID", Session["InvoiceUID"].ToString());
                Invoice objInvoice = DataAccess.DataMerchantAppDao.lstSearchInvoice(prms);
                Invoice_ID = objInvoice.InvoiceID.ToString();
                setValues(Invoice_ID);
                Session["InvoiceID"] = Invoice_ID;
            }

            WucCustomers1.SetDataSource(new Hashtable(), 10);
            WucItems.SetDataSource(new Hashtable(), 10);
        }
        if (invoiceDetails == null || (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID == 0))
            BindGrid();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataMerchantApp data = new DataMerchantApp();
        Invoice objInvoice = new Invoice();
        InvoiceDetails objInvoiceDet = null;
        bool save = false;

        if (Session["InvoiceUID"] != null || Session["InvoiceID"] == null)
        {
            if (Invoice_ID != string.Empty)
            {
                Hashtable prms = new Hashtable();
                prms.Add("@InvoiceID", Invoice_ID);
                objInvoice = data.lstSearchInvoice(prms);
            }

            FormBinding.BindControlsToObject(objInvoice, pnlDetails);

            //objInvoice.SentDate = DateTime.Today;
            objInvoice.SubTotal = Convert.ToDecimal(SubTotal.Text.Replace("$", ""));
            objInvoice.DiscountAmount = (Convert.ToDecimal(DiscountPercent.Text.Replace("$", "")) * Convert.ToDecimal(SubTotal.Text.Replace("$", ""))) / 100;
            objInvoice.TaxTotal = (Convert.ToDecimal(TaxPercent.Text.Replace("$", "")) * Convert.ToDecimal(SubTotal.Text.Replace("$", "")) - Convert.ToDecimal(DiscountAmount.Text.Replace("$", ""))) / 100;
            m_ShippingCost = objInvoice.ShippingTotal = Convert.ToDecimal(ShippingTotal.Text.Replace("$", ""));
            objInvoice.InvoiceTotal = (m_ShippingCost + Convert.ToDecimal(TaxTotal.Text.Replace("$", "")) + Convert.ToDecimal(SubTotal.Text.Replace("$", ""))) - Convert.ToDecimal(DiscountAmount.Text.Replace("$", ""));
            objInvoice.CustomerEmail = CustomerEmail.Text;

            objInvoice.DeletedDate = DateTime.MinValue;
            objInvoice.ArchivedDate = DateTime.MinValue;
            objInvoice.SentDate = DateTime.MinValue;

            if (Invoice_ID == string.Empty)
            {
                objInvoice.UserCreated = UserSessions.CurrentUser.UserName;
                objInvoice.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);
                objInvoice.StatusID = (int)Invoice.InvoiceStatus.DRAFT;

                save = data.InsertInvoice(objInvoice);
                Invoice_ID = objInvoice.InvoiceID.ToString();
            }
            else
            {
                objInvoice.UserUpdated = UserSessions.CurrentUser.UserName;
                objInvoice.InvoiceID = Convert.ToInt32(Invoice_ID);
                objInvoice.StatusID = (int)Invoice.InvoiceStatus.DRAFT;

                save = data.UpdateInvoice(objInvoice);
            }

            if (save)
            {
                if (invoiceDetails != null && (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID != 0))
                {
                    for (int i = 0; i < invoiceDetails.Count; i++)
                    {
                        objInvoiceDet = new InvoiceDetails();
                        objInvoiceDet = invoiceDetails[i];

                        objInvoiceDet.InvoiceID = Convert.ToInt32(Invoice_ID);
                        objInvoiceDet.UserCreated = UserSessions.CurrentUser.UserName;
                        data.InsertInvoiceDetails(objInvoiceDet);
                    }
                }

                FormHandler.DisplayMessage(Page.ClientScript, "Draft saved successfully.");
            }
            else
                FormHandler.DisplayMessage(Page.ClientScript, "Draft failed.");
            Session["InvoiceUID"] = null; Session["InvoiceID"] = Invoice_ID;
        }
        clearAll();
    }

    protected void btnSendEmail_Click(object sender, EventArgs e)
    {
        DataMerchantApp data = new DataMerchantApp();
        Invoice objInvoice = new Invoice();
        InvoiceDetails objInvoiceDet = null;
        Hashtable prms = new Hashtable();
        bool rows = false;

        if (Session["InvoiceUID"] != null || Session["InvoiceID"] == null)
        {
            objInvoice.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);

            if ((invoiceDetails == null) || (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID == 0))
            {
                FormHandler.DisplayMessage(Page.ClientScript, "Please add items to the invoice.");
                return;
            }

            if (Invoice_ID != string.Empty)
            {
                prms.Clear();
                prms.Add("@InvoiceID", Invoice_ID);
                objInvoice = data.lstSearchInvoice(prms);
                objInvoice.InvoiceID = Convert.ToInt32(Invoice_ID);
            }

            if (Invoice_ID == string.Empty)
            {
                if (CustomerEmail.Text == string.Empty)
                {
                    FormHandler.DisplayMessage(Page.ClientScript, "Customer Email Address is missing.");
                    return;
                }
            }


            FormBinding.BindControlsToObject(objInvoice, pnlDetails);

            objInvoice.SentDate = DateTime.Today;
            objInvoice.SubTotal = Convert.ToDecimal(SubTotal.Text.Replace("$", ""));
            objInvoice.DiscountAmount = (Convert.ToDecimal(DiscountPercent.Text.Replace("$", "")) * Convert.ToDecimal(SubTotal.Text.Replace("$", ""))) / 100;
            objInvoice.TaxTotal = (Convert.ToDecimal(TaxPercent.Text.Replace("$", "")) * Convert.ToDecimal(SubTotal.Text.Replace("$", "")) - Convert.ToDecimal(DiscountAmount.Text.Replace("$", ""))) / 100;
            m_ShippingCost = objInvoice.ShippingTotal = Convert.ToDecimal(ShippingTotal.Text.Replace("$", ""));
            objInvoice.InvoiceTotal = (m_ShippingCost + Convert.ToDecimal(TaxTotal.Text.Replace("$", "")) + Convert.ToDecimal(SubTotal.Text.Replace("$", ""))) - Convert.ToDecimal(DiscountAmount.Text.Replace("$", ""));
            objInvoice.StatusID = (int)Invoice.InvoiceStatus.UNPAID;
            objInvoice.CustomerEmail = CustomerEmail.Text;

            objInvoice.DeletedDate = DateTime.MinValue;
            objInvoice.ArchivedDate = DateTime.MinValue;

            if (Invoice_ID == string.Empty)
            {
                objInvoice.UserCreated = UserSessions.CurrentUser.UserName;
                rows = data.InsertInvoice(objInvoice);
            }
            else
            {
                objInvoice.UserUpdated = UserSessions.CurrentUser.UserName;
                rows = data.UpdateInvoice(objInvoice);
            }

            if (rows)
            {
                if (invoiceDetails != null && (invoiceDetails.Count > 0 && invoiceDetails[0].ItemID != 0))
                {
                    for (int i = 0; i < invoiceDetails.Count; i++)
                    {
                        objInvoiceDet = new InvoiceDetails();
                        invoiceDetails[i].InvoiceID = objInvoice.InvoiceID;
                        invoiceDetails[i].UserCreated = UserSessions.CurrentUser.UserName;
                        objInvoiceDet = invoiceDetails[i];

                        data.InsertInvoiceDetails(objInvoiceDet);
                    }
                }

                /*email to the customer.*/
                StringBuilder sb = null;
                string subject = string.Empty;

                sb = new StringBuilder();
                string url = ConfigurationManager.AppSettings["HostedPayment"].ToString() + "?InvoiceUID=" + objInvoice.InvoiceUID;

                sb.Append("Hello " + objInvoice.CustomerName + ",<br/>");
                sb.Append("<p>You have an invoice for " + InvoiceTotal.Text + " due on " + objInvoice.DueDate.ToShortDateString() + " from " + UserSessions.CurrentMerchant.BusinessDBAName + ". Please follow the link below to view your invoice and make a payment.<br/>");
                sb.Append("<a href='" + url + "'>View your invoice</a></p><br/>");
                sb.Append("<p>Thank You,<br/>" + UserSessions.CurrentMerchant.BusinessDBAName + "<br/>" + UserSessions.CurrentMerchant.BusinessDBAPhone + "<br/> <a href='mailto:" + UserSessions.CurrentMerchant.BusinessEmailAddress + "'>" + UserSessions.CurrentMerchant.BusinessEmailAddress + "</a><br/>" + UserSessions.CurrentMerchant.BusinessFax + "</p>");

                string To = objInvoice.CustomerEmail;
                subject = "Customer Invoice Payment Due from " + UserSessions.CurrentMerchant.BusinessDBAName + ".";
                if (sb.Length > 0)
                {
                    FormHandler.SendEmail(subject, sb.ToString(), sb.ToString(), UserSessions.CurrentMerchant.BusinessEmailAddress, To, "", "", new Hashtable(), UserSessions.CurrentMerchant.MerchantAppUID);
                    Session["InvoiceUID"] = null; Session["InvoiceID"] = Invoice_ID;
                    FormHandler.DisplayMessage(Page.ClientScript, "Email is sent successfully.");
                }
            }
        }
        clearAll();
    }

    protected void lnkCustomers_Click(object sender, EventArgs e)
    {
        WebDialogWindow1.Modal = true;
        WebDialogWindow1.InitialLocation = Infragistics.Web.UI.LayoutControls.DialogWindowPosition.Centered;
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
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
        BindGrid();
    }

    protected void grdInvoice_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdInvoice.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void grdInvoice_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdInvoice.EditIndex = -1;
        BindGrid();
    }

    protected void grdInvoice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInvoice.PageIndex = e.NewPageIndex;
        BindGrid();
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

                if (DiscountPercent.Text.Trim() != string.Empty && DiscountPercent.Text.Trim() != "0")
                    m_DiscountTotal = (Convert.ToDecimal(DiscountPercent.Text.Trim()) * m_SubTotal) / 100;

                if (TaxPercent.Text.Trim() != string.Empty && TaxPercent.Text.Trim() != "0")
                    m_TaxTotal = (Convert.ToDecimal(TaxPercent.Text.Trim()) * (m_SubTotal - m_DiscountTotal)) / 100;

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
        BindGrid();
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
        BindGrid();
        pnlPayment.Visible = false;
    }

    public void setReadonly()
    {
        pnlButtons.Visible = !(isReadOnly);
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
        isReadOnly = (PaidToDate.Text != DateTime.MinValue.ToShortDateString() && PaidToDate.Text != string.Empty);
        setReadonly();
    }
}
