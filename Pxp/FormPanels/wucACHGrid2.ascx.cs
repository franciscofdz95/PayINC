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
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Linq;

public partial class wucACHGrid2 : System.Web.UI.UserControl
{

    public bool AccessReviewTransaction
    {
        get { return FormHandler.getPageAccess("~/frmReview.aspx"); }
    }

    private bool _AccessPostCredit = true;

    public bool AccessPostCredit
    {
        get { return _AccessPostCredit; }
        set { _AccessPostCredit = value; }
    }

    private bool _AccessPostsale = true;

    public bool AccessPostsale
    {
        get { return this._AccessPostsale; }
        set { this._AccessPostsale = value; }
    }

    private bool _VoidTransaction = true;

    public bool VoidTransaction
    {
        get { return this._VoidTransaction; }
        set { _VoidTransaction = value; }
    }

    private decimal m_Amount = 0.00M;

    private bool _ShowAccountColumn = true;

    public bool ShowAccountColumn
    {
        get { return this._ShowAccountColumn; }
        set { this._ShowAccountColumn = value; }
    }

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
                grd.Columns[16].Visible = true;
                grd.Columns[17].Visible = true;

                grd.Columns[8].Visible = false;

                this._DisplayType = type.ToLower().Trim();

                break;
        }

    }

    private enum eGridType : int
    {
        NOTSET = 0,
        GetACHTransactions = 1,
        GetACHTransVoidCredit = 2,
        GetACHReviewTransactions = 3,
    }

    private eGridType _GridType
    {
        get { return (eGridType)ViewState["vsGridType"]; }
        set { ViewState["vsGridType"] = Convert.ToInt32(value); }
    }

    public string DataSourceSelectMethod
    {
        get { return odsTransactions.SelectMethod; }
        set
        {
            odsTransactions.SelectMethod = value;
            switch (value)
            {
                case "GetACHTransactionsPaging":
                    this._GridType = eGridType.GetACHTransactions;
                    break;

                case "GetACHTransVoidCreditPaging":
                    this._GridType = eGridType.GetACHTransVoidCredit;
                    break;

                case "GetACHReviewTransactionsPaging":
                    this._GridType = eGridType.GetACHReviewTransactions;
                    break;

                default:
                    this._GridType = eGridType.NOTSET;
                    break;
            }
        }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsTransactions.SelectCountMethod; }
        set { odsTransactions.SelectCountMethod = value; }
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

        if (this.DataSourceSelectCountMethod.ToUpper() == "GetACHTransactionsPagingRowCount".ToUpper())
            lblRecordCount.Text = DataGridPaging.GetACHTransactionsPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        else if (this.DataSourceSelectCountMethod.ToUpper() == "GetACHReviewTransactionsPagingRowCount".ToUpper())
            lblRecordCount.Text = DataGridPaging.GetACHReviewTransactionsPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        else
            lblRecordCount.Text = DataGridPaging.GetACHTransVoidCreditPagingRowCount(m_Prms, 0, 0, this.ID).ToString();

        // show/hide account column based on preference.
        grd.Columns[5].Visible = this.ShowAccountColumn;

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
        this.pnlTransaction.TransactionOverridden += new wucTransactionACHReadOnly.ActionPerformed(pnlTransaction_TransactionOverridden);

        if (!this.IsPostBack)
        {
            this.CurrentPage = 1;
        }
    }

    private void DoVoid(string tranid, string zid)
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        facade.VoidTransaction(Convert.ToInt64(tranid),zid);
    }

    private void DoRelease(string tranid, string zid)
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        AchTransaction trans = facade.GetAchTransaction(zid, Convert.ToInt64(tranid));
        facade.ReleaseTransaction(trans);
    }

    private void DoOverride(string tranid, string zid)
    {
        DataAchTransaction.GetInstance().OverrideTransactionStatus(zid, Convert.ToInt64(tranid), int.Parse(UserSessions.CurrentUser.UserID));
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
            string transtype = DataBinder.Eval(e.Row.DataItem, "Trans Type").ToString();
            decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));

            if (transtype.Substring(1, 1) == "2")
                amt = amt * -1;

            e.Row.Cells[7].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", amt);

            if (amt < 0)
                e.Row.Cells[7].ForeColor = System.Drawing.Color.Red;

            this.m_Amount += amt;
            //this.m_Amount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));


            DataRowView drv = (DataRowView)e.Row.DataItem;

            HyperLink hypBN = (HyperLink)e.Row.FindControl("hypBillingName");

            if (this.IsExport)
            {
                hypBN.Text = drv["Account Name"].ToString().Trim();

                // if "NameOnAccount" does not exists, then default to customer name.
                if (hypBN.Text == string.Empty)
                {
                    hypBN.Text = drv["CustomerName"].ToString().Trim();
                }

                hypBN.CssClass = "fakea";

            }
            else
            {
                hypBN.Text = drv["Account Name"].ToString().Trim();

                // if "NameOnAccount" does not exists, then default to customer name.
                if (hypBN.Text == string.Empty)
                {
                    hypBN.Text = drv["CustomerName"].ToString().Trim();
                }

                string cust = "";
                if (drv["CustomerID"].ToString() != "")
                {
                    // the reason we are using the customerid instead of the customerUID (preferred) is because the UID is not
                    // passed in with the query. and it add it in would require another join, which would make it 
                    // unnecesarily expensive.
                    hypBN.NavigateUrl = string.Format("~/FormProfile/frmCustomers.aspx?x=1&CustomerID={0}",
                        Server.UrlEncode(drv["CustomerID"].ToString())
                        );

                    hypBN.CssClass = "reala";

                    if (drv["CustomerID"].ToString().Trim() != hypBN.Text.Trim())
                    {
                        cust = "<br />(" + drv["CustomerID"].ToString() + ")";
                    }
                }
                else
                {
                    hypBN.CssClass = "fakea";
                }
                hypBN.Text = string.Format("{0}{1}", hypBN.Text, cust);
            }


            string action = DataBinder.Eval(e.Row.DataItem, "Action").ToString();
            string rntcnt = DataBinder.Eval(e.Row.DataItem, "TotalReturnCount").ToString();

            LinkButton lnkTransID = (LinkButton)e.Row.FindControl("lnkTransID");
            lnkTransID.Text = DataBinder.Eval(e.Row.DataItem, "TransID").ToString();
            lnkTransID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
            lnkTransID.ToolTip = "Customer ID: " + DataBinder.Eval(e.Row.DataItem, "CustomerID").ToString() + "\n" +
                     "Customer Name: " + DataBinder.Eval(e.Row.DataItem, "CustomerName").ToString();



            LinkButton lnk = (LinkButton)e.Row.FindControl("lnk1");
            LinkButton lnk2 = (LinkButton)e.Row.FindControl("lnk2");

            lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
            lnk2.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();

            lnk.CssClass = "boxEnabled";
            lnk2.CssClass = "boxEnabled";

            lnk.Visible = false;
            lnk2.Visible = false;


            switch (action)
            {
                case "C":
                    lnk.Text = "Credit";
                    //lnk.Visible = true;
                    lnk.Visible = this.AccessPostCredit; //check if user has access to PostCredit page

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowCredits)
                    {
                        lnk.Enabled = true;
                        lnk.CssClass = "boxEnabled";
                        lnk.OnClientClick = "return confirm('Do you want to credit this transaction? Click OK to continue to the next screen.');";
                    }
                    else
                    {
                        lnk.CssClass = "boxDisabled";
                        lnk.Enabled = false;
                    }

                    break;

                case "R":
                    if (rntcnt != "0")
                        lnk.Text = "Resubmit (" + rntcnt + ")";
                    else
                        lnk.Text = "Resubmit";

                    lnk.Visible = true;

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                    {
                        lnk.Enabled = true;
                        lnk.CssClass = "boxEnabled";
                        lnk.OnClientClick = "return confirm('Do you want to resubmit this transaction? Click OK to continue to the next screen.');";
                    }
                    else
                    {
                        lnk.Enabled = false;
                        lnk.CssClass = "boxDisabled";
                    }

                    break;

                case "V":
                    lnk.Text = "Void";
                    //lnk.Visible = true;
                    lnk.Visible = this.VoidTransaction; //check if user has access to VoidTransaction page

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                    {
                        lnk.Enabled = true;
                        lnk.CssClass = "boxEnabled";
                        lnk.OnClientClick = "return confirm('Do you want to void this transaction? Click OK to void transaction.');";
                    }
                    else
                    {
                        lnk.Enabled = false;
                        lnk.CssClass = "boxDisabled";
                    }

                    break;

                case "G":
                    lnk.Text = "Void";
                    //lnk.Visible = true;
                    lnk.Visible = this.VoidTransaction; //check if user has access to VoidTransaction page

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                    {
                        lnk.Enabled = true;
                        lnk.CssClass = "boxEnabled";
                        lnk.OnClientClick = "return confirm('Do you want to void this transaction? Click OK to void transaction.');";
                    }
                    else
                    {
                        lnk.Enabled = false;
                        lnk.CssClass = "boxDisabled";
                    }

                    lnk2.Text = "Release";
                    //lnk.Visible = true;
                    lnk2.Visible = this.VoidTransaction; //check if user has access to VoidTransaction page

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                    {
                        lnk2.Enabled = true;
                        lnk2.CssClass = "boxEnabled";
                        lnk2.OnClientClick = "return confirm('Do you want to release this transaction? Click OK to release transaction.');";
                    }
                    else
                    {
                        lnk2.Enabled = false;
                        lnk2.CssClass = "boxDisabled";
                    }

                    break;

                case "O":

                    //DateTime transDate = CommonUtility.Util.if_date(DataBinder.Eval(e.Row.DataItem, "Trans Date").ToString(), DateTime.MinValue);
                    //TimeSpan span = DateTime.Today - transDate;
                    //int days = transDate != DateTime.MinValue ? span.Days:0;
                    int days = 0;

                    lnk.Text = "Override";
                    lnk.Visible = this.AccessReviewTransaction && (days >= 0 && days <= Constants.OVERRIDE_RETURN_DAYS); //check if user has access to VoidTransaction page

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn)
                    {
                        lnk.Enabled = true;
                        lnk.CssClass = "boxEnabled";
                        lnk.OnClientClick = "return confirm('Do you want to override this transaction? Click OK to override transaction.');";
                    }
                    else
                    {
                        lnk.Enabled = false;
                        lnk.CssClass = "boxDisabled";
                    }

                    break;

                default:
                    lnk.CssClass = "boxDisabled";
                    lnk.BorderStyle = BorderStyle.None;
                    lnk.BorderWidth = new Unit("0px");
                    lnk.BackColor = System.Drawing.Color.Transparent;
                    lnk.Text = action == string.Empty ? "N/A" : action.Trim();
                    lnk.Enabled = false;
                    lnk.ToolTip = action;
                    lnk.Width = new Unit("100%");
                    lnk.Visible = true;
                    //btn.Width = new Unit("");
                    break;
            }

            HyperLink hyAN = (HyperLink)e.Row.FindControl("hypAccountNumber");
            if (CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "[Recur ID]"), 0) > 0)
            {
                // transaction was created out of a recurring schedule.

                hyAN.CssClass = "reala";
                hyAN.ToolTip = "Transaction was a result of Recurring Payment ID: " + DataBinder.Eval(e.Row.DataItem, "[Recur ID]").ToString();
                hyAN.NavigateUrl = string.Format("~/FormTransaction/frmPostRecurring.aspx?EditMode={0}&TransTypeID={1}&TransID={2}"
                        , "true"
                        , DataBinder.Eval(e.Row.DataItem, "[Trans Type]").ToString()
                        , DataBinder.Eval(e.Row.DataItem, "[Recur ID]").ToString()
                        );

            }
            else
            {
                hyAN.CssClass = "fakea";
            }


        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Page Total:";


            e.Row.Cells[7].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", this.m_Amount); //this.m_Amount.ToString("c");

            e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;

            decimal grand_total = 0.00M;

            if (this.DataSourceSelectCountMethod.ToUpper() == "GetACHTransactionsPagingRowCount".ToUpper())
            {
                grand_total = Convert.ToDecimal(DataGridPaging.GetACHTransactionsPagingRowTotal(m_Prms, 0, 0, this.ID));
            }
            else
            {
                grand_total = Convert.ToDecimal(DataGridPaging.GetACHTransVoidCreditPagingRowTotal(m_Prms, 0, 0, this.ID));
            }

            if (string.Format("{0:#,##0.00;(#,##0.00);0.00}", grand_total) != e.Row.Cells[7].Text)
            {
                int colspan = 6;
                if (!this._ShowAccountColumn)
                {
                    --colspan;
                }
                e.Row.Cells[8].Text = "</td><tr class='footer'><td>Grand Total:</td><td colspan='" + colspan + "'></td><td style='text-align:right;'>" + string.Format("{0:#,##0.00;(#,##0.00);0.00}", grand_total) + "</td><td>";
            }
        }


    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID; //controlID
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string tranID = str[0];

        string zid = str[1];
        string merchantappuid = str[2];

       
     //Here we are checking if the current merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
     //new ZID of the merchant along with other required merchant information. Once new ZID is received then login to PXP by refering this 
     //new ZID throughout the application. If merchant not migrated then continue to PXP using the same ZID of Wells.

             MerchantApp newapp = null;
             MerchantFacade facade2 = new MerchantFacade();
             Hashtable prms = new Hashtable();
             prms.Add("@OldZID", zid);
             Hashtable htNewApp = facade2.GetMerchantAppNewZID(prms);
             if (htNewApp != null)
             {
                 Hashtable prmsAPP = new Hashtable();
                 prmsAPP.Add("@UID", htNewApp["UID"].ToString());
                 prmsAPP.Add("@ID", htNewApp["NewZID"].ToString());
                 newapp = facade2.FillMerchantApp(prmsAPP);
             }

             if (newapp != null)
             {
                 FormHandler.SetCurrentMerchant(newapp.MerchantAppUID);
             }
             else
             {
                 FormHandler.SetCurrentMerchant(merchantappuid);
             }

        if (e.CommandName == "TransID")
        {
            AchTransactionFacade facade = new AchTransactionFacade();
            AchTransaction trans = facade.GetAchTransaction(zid, Convert.ToInt64(tranID));

            pnlTransaction.FormShow(trans);

            dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

            return;
        }

        if (lnk.Text.ToUpper().Contains("RESUBMIT"))
        {
            Session["frmAchResubmit_PostBackURL"] = this.PostBackURL;
            Response.Redirect("~/FormReports/frmAchResubmit.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
        }
        else
        {
            switch (lnk.Text.Trim().ToUpper())
            {
                case "VOID":
                    this.DoVoid(tranID, zid);
                    break;

                case "RELEASE":
                    this.DoRelease(tranID, zid);
                    break;

                case "OVERRIDE":
                    this.DoOverride(tranID, zid);
                    break;

                case "RESUBMIT":
                    Session["frmAchResubmit_PostBackURL"] = this.PostBackURL;
                    Response.Redirect("~/FormReports/frmAchResubmit.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                    break;

                case "CREDIT":
                    Session["frmAchRefund_PostBackURL"] = this.PostBackURL;
                    Response.Redirect("~/FormReports/frmAchRefund.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                    return;
            }
        }


        this.BindGrid();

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

    protected void btnExport_Click(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)ddlSelectExportFormat;

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        bool is_mac = WebUtil.IsMacOS(Request.UserAgent);

        string filename_prefix = "ACH_Transactions";

        GridViewExportUtil.SetCustomHeaders(grd);

        string export_type = ddl.SelectedValue.Trim().ToLower();

        // if you're using a mac, send out the xlsx format.
        if (export_type == "excel" && is_mac)
        {
            export_type = "excelxlsx";
        }

        switch (export_type)
        {
            case "excel":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, false);
                }

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Excel(filename_prefix + ".xls", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    FormHandler.Export2Excel(filename_prefix + ".xls", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);


                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, true);
                }

                this.BindGrid();
                break;

            case "excelxlsx":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, false);
                }

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();

                    GridViewExportUtil.PrepareGridView(grd);
                    GridViewExportUtil.ExportV2(filename_prefix + ".xlsx", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();

                    GridViewExportUtil.PrepareGridView(grd);
                    GridViewExportUtil.ExportV2(filename_prefix + ".xlsx", grd);

                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);


                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, true);
                }

                this.BindGrid();
                break;

            case "csv":

                this.IsExport = true;

                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, false);
                }

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    if (this._GridType == eGridType.GetACHTransVoidCredit)
                    {
                        FormHandler.Export2CSV(filename_prefix + ".csv", grd, 0, 18);
                    }
                    else
                    {
                        FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    if (this._GridType == eGridType.GetACHTransVoidCredit)
                    {
                        FormHandler.Export2CSV(filename_prefix + ".csv", grd, 0, 18);
                    }
                    else
                    {
                        FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                    }
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, true);
                }

                this.BindGrid();

                break;

            case "tab":

                this.IsExport = true;

                GridViewExportUtil.ToggleHiddenFields(grd, true);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, false);
                }

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    if (this._GridType == eGridType.GetACHTransVoidCredit)
                    {
                        FormHandler.Export2Tab(filename_prefix + ".txt", grd, 0, 18);
                    }
                    else
                    {
                        FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    if (this._GridType == eGridType.GetACHTransVoidCredit)
                    {
                        FormHandler.Export2Tab(filename_prefix + ".txt", grd, 0, 18);
                    }
                    else
                    {
                        FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                    }
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, true);
                }

                this.BindGrid();

                break;

            case "pdf":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, false);

                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, false);
                }

                if (ddlRange.SelectedIndex == 0)
                {

                    this.BindGrid();
                    // this strips out the html for the "Grand Total";
                    grd.FooterRow.Cells[8].Text = "";
                    FormHandler.ExportToPDF(grd, true, filename_prefix, 9);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();

                    // this strips out the html for the "Grand Total";
                    grd.FooterRow.Cells[8].Text = "";
                    FormHandler.ExportToPDF(grd, true, filename_prefix, 9);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;
                GridViewExportUtil.ToggleHiddenFields(grd, false);
                if (this._GridType == eGridType.GetACHTransVoidCredit)
                {
                    GridViewExportUtil.SetVisibleGridColumns(grd, 19, true);
                }
                this.BindGrid();

                break;

        }

    }

    private void pnlTransaction_TransactionOverridden()
    {
        this.BindGrid();
        this.dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

}
