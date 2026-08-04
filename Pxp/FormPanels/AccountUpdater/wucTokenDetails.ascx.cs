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

public partial class wucTokenDetails : System.Web.UI.UserControl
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

        lblRecordCount.Text = DataGridPaging.GetAUTokenDetailsPagingRowCount(m_Prms, 0, 0, this.ID).ToString();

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

                //e.Row.Cells[3].Attributes.Add("class", "text");

                LinkButton lnkSourceID = (LinkButton)e.Row.FindControl("lnkSourceID");
                lnkSourceID.Text = DataBinder.Eval(e.Row.DataItem, "SourceObjectID").ToString();
                lnkSourceID.ToolTip = DataBinder.Eval(e.Row.DataItem, "SourceObjectID").ToString();

                // truncate text so that it does not overflow.
                lnkSourceID.Text = CommonUtility.Util.TruncateText(lnkSourceID.Text, 9);

                lnkSourceID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "SourceID").ToString();

                HyperLink hypBN = (HyperLink)e.Row.FindControl("hypAccountName");

                if (hypBN != null)
                {
                    hypBN.Text = DataBinder.Eval(e.Row.DataItem, "AccountName").ToString();
                    hypBN.CssClass = "fakea";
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

        Hashtable prms = new Hashtable();
        CreditCardTransaction trans = null;
        CreditCardTransactionFacade cfacade = null;

        dvTrans.Style["display"] = "none";
        dvRecurring.Style["display"] = "none";
        dvCustomer.Style["display"] = "none";

        string tranID = lnk.Text;

        if (e.CommandName == "SourceID")
        {

            switch (DataLayer.Field2IntSafe(e.CommandArgument))
            {
                case (int)eTokenSource.TransactionToken:

                    if (!string.IsNullOrEmpty(tranID))
                    {
                        cfacade = new CreditCardTransactionFacade();
                        prms = new Hashtable();
                        prms.Add("@TransID", Convert.ToInt64(tranID));

                        trans = cfacade.GetCCTransaction(prms);

                        if (trans == null)
                        {
                            return;
                        }

                        if (trans != null)
                        {
                            if (trans.GatewayModeUID.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.GATEWAY_MODE_TEST))
                                divTestMode.Visible = true;

                            pnlTransaction.FormShow(trans);

                            Button lnkAddToCV = ((Button)pnlTransaction.FindControl("lnkAddToCV"));
                            Button lnkRecurring = ((Button)pnlTransaction.FindControl("lnkRecurring"));

                            if(lnkAddToCV != null)
                                lnkAddToCV.Visible = true;

                            if(lnkRecurring != null)
                                lnkRecurring.Visible = true;
                        }

                    }

                    dvTrans.Style["display"] = "inline";
                    dlgTransaction.Header.CaptionText = "Credit Card Transaction";
                    dlgTransaction.Height = new Unit(670);

                    break;

                case (int)eTokenSource.RecurringRulesToken:

                    cfacade = new CreditCardTransactionFacade();
                    trans = cfacade.GetCCRecurringTransaction(UserSessions.CurrentMerchant.ID, CommonUtility.Util.if_l(tranID, 0));

                    if (trans == null)
                    {
                        return;
                    }

                    if (trans != null)
                    {
                        FormBinding.BindObjectToControls(trans, pnlRecurringTransaction);

                        if(((HiddenField)pnlRecurringTransaction.FindControl("CardTokenID")) != null)
                            ((HiddenField)pnlRecurringTransaction.FindControl("CardTokenID")).Value = trans.PaymentTokenID.ToString();
                        
                        pnlRecurringTransaction.SetScheduleObj(trans.Schedule);

                        TextBox Amount = (TextBox)FormBinding.FindFormControl(pnlRecurringTransaction, "Amount");
                        Amount.Text = "$" + Math.Round(trans.Amount, 2).ToString();

                        TextBox status = (TextBox)FormBinding.FindFormControl(pnlRecurringTransaction, "StatusName");
                        status.Text = trans.StatusName;

                        if (trans.StatusID == 0)
                            status.ForeColor = System.Drawing.Color.Green;
                        else
                            status.ForeColor = System.Drawing.Color.Red;
                                                
                        HyperLink lnkReceipt = (HyperLink)FormBinding.FindFormControl(pnlRecurringTransaction, "lnkReceipt");
                        if (lnkReceipt != null)
                            lnkReceipt.NavigateUrl = "~/FormTransaction/frmRecurringCCReceipt.aspx?RecurID=" + trans.TransID.ToString();
                    }

                    dvRecurring.Style["display"] = "inline";
                    dlgTransaction.Header.CaptionText = "Recurring Credit Card Transaction";
                    dlgTransaction.Height = new Unit(600);

                    break;

                case (int)eTokenSource.CustomerVaultToken:

                    MerchantFacade facade = new MerchantFacade();
                    prms = new Hashtable();
                    prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
                    prms.Add("@CustomerID", tranID);

                    Customer cust = facade.GetCustomer(prms);
                    FormPanels_wucMessage WucMessage1 = ((FormPanels_wucMessage)pnlCustomerVault.FindControl("WucMessage1"));

                    if (cust == null)
                    {
                        return;
                    }

                    if (cust != null)
                    {
                        // a special case: in the past, if neither of these fields were fileld out, the
                        // encrypter would leave "*****" for the account number.
                        if (!(cust.AccountNumber == "" && cust.AccountNumberMask == "*****"))
                        {
                            if (!MerchantFacade.HasValidEncryptedNumber(cust.AccountNumber, cust.AccountNumberMask) && WucMessage1 != null)
                            {
                                WucMessage1.AddMessageError("ERROR: Invalid Account Number. Please Re-enter Account Number for CustomerID: " + cust.CustomerID);
                            }
                        }

                        // a speical case: in the past, if neiver of these fields were filled out, then
                        // encroypter would leave "******" for the card number. // note there are 6 stars, not 5.
                        if (!(cust.CardNumberMask == "******" && cust.CardNumber == ""))
                        {
                            if (!MerchantFacade.HasValidEncryptedNumber(cust.CardNumber, cust.CardNumberMask) && WucMessage1 != null)
                            {
                                WucMessage1.AddMessageError("ERROR: Invalid Credit Card Number. Please Re-enter Credit Card Number for CustomerID: " + cust.CustomerID);
                            }
                        }

                        if (cust.RoutingNumber.Trim() == "" ^ cust.AccountNumber.Trim() == "" && WucMessage1 != null)
                        {
                            if (cust.RoutingNumber.Trim() == "")
                            {
                                WucMessage1.AddMessageError("WARNING: Account number entered but Routing number is blank");
                            }
                            else
                            {
                                WucMessage1.AddMessageError("WARNING: Routing number entered but Account number is blank");
                            }
                        }

                        if (cust.CardNumber.Trim() == "" ^ cust.CardExpDate.Trim() == "" && WucMessage1 != null)
                        {
                            if (cust.CardNumber.Trim() == "")
                            {
                                WucMessage1.AddMessageError("WARNING: Card Expiration Date was entered, but Card Number is blank");
                            }
                            else
                            {
                                WucMessage1.AddMessageError("WARNING: Card Number was entered, but Card Expiration Date is blank");
                            }
                        }

                        pnlCustomerVault.EditMode = false;

                        if(((HiddenField)pnlCustomerVault.FindControl("CardTokenID")) != null)
                            ((HiddenField)pnlCustomerVault.FindControl("CardTokenID")).Value = cust.PaymentTokenID.ToString();
                        
                        pnlCustomerVault.FormShow(cust.UID);
                        btnNewTransaction.CommandArgument = cust.CustomerID;
                        btnAddNewRecurring.CommandArgument = cust.CustomerID;

                    }

                    dvCustomer.Style["display"] = "inline";
                    dlgTransaction.Header.CaptionText = "Customer Information";
                    dlgTransaction.Height = new Unit(650);


                    break;

                case (int)eTokenSource.NOTSET:

                    FormHandler.DisplayMessage(Page.ClientScript, "Invalid Source.");

                    break;
            }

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

    protected void btnNewTransaction_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;
        string customer_id = Server.UrlEncode(b.CommandArgument);
        Response.Redirect(string.Format("~/FormTransaction/frmPostSale.aspx?TransTypeID=312&CustomerID={0}", customer_id));
    }

    protected void btnAddNewRecurring_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;
        string customer_id = Server.UrlEncode(b.CommandArgument);
        Response.Redirect(string.Format("~/FormTransaction/frmPostRecurring.aspx?TransTypeID=312&CustomerID={0}", customer_id));
    }


    protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[3].Attributes.Add("class", "text");
            e.Row.Cells[4].Attributes.Add("class", "text");
        }
    }

}
