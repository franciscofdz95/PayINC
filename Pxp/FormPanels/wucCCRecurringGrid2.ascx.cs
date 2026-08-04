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
using CommonUtility;

public partial class wucCCRecurringGrid2 : System.Web.UI.UserControl
{
    private bool _AccessPostRecurring = true;

    public bool AccessPostRecurring
    {
        get { return this._AccessPostRecurring; }
        set { this._AccessPostRecurring = value; }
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

    private string _DisplayType = "";

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[20].Visible = true;
                grd.Columns[21].Visible = true;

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
            m_Prms.Add("@SortOrder", "Recur_ID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        lblRecordCount.Text = DataGridPaging.GetCCRecurringPagingRowCount(m_Prms, 0, 0, this.ID).ToString();

        // show/hide account column based on preference.
        grd.Columns[4].Visible = this.ShowAccountColumn;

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
        m_Amount = 0;
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = this.AccessPostRecurring; //check if user has access to Postrecurring page.
        }
        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
           
            Literal liCard = (Literal)e.Row.FindControl("litCard");
            Label lbCCNumMask = (Label)e.Row.FindControl("lblCCNumMask");
            string card_type = "0";
            if (lbCCNumMask.Text.StartsWith("4")) // visa
            {
                card_type = "306";
            }
            else if (lbCCNumMask.Text.StartsWith("3")) // amex
            {
                card_type = "307";
            }
            else if (lbCCNumMask.Text.StartsWith("5")) // mc
            {
                card_type = "305";
            }
            else if (lbCCNumMask.Text.StartsWith("6")) // disc
            {
                card_type = "302";
            }
            if (lbCCNumMask.Text.StartsWith("2")) // visa
            {
                card_type = "315";
            }

            if (card_type != "0")
            {
                liCard.Text = string.Format("<div class='cardlogo LOGO{0}'></div>", card_type);
            }

            string transtype = DataBinder.Eval(e.Row.DataItem, "TransTypeID").ToString();
            decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));

            if (transtype == "314" || transtype == "326")
                amt = amt * -1;

            e.Row.Cells[5].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", amt);

            if (amt < 0)
                e.Row.Cells[5].ForeColor = System.Drawing.Color.Red;


            this.m_Amount += amt;

            DataRowView drv = (DataRowView)e.Row.DataItem;

            HyperLink hypBN = (HyperLink)e.Row.FindControl("hypName");
            Label lbCCNM = (Label)e.Row.FindControl("lblCCNumMask");

            if (this.IsExport)
            {
                lbCCNM.Text = drv["CCNumMask"].ToString();
                hypBN.Text = drv["Name"].ToString();
            }
            else
            {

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

                    // if customername and customerid is different, then display customerid in parens.
                    if (drv["CustomerID"].ToString().Trim() != drv["Name"].ToString().Trim())
                    {
                        cust = "<br />(" + drv["CustomerID"].ToString() + ")";
                    }

                }
                else
                {
                    hypBN.CssClass = "fakea";
                }
                hypBN.Text = string.Format("{0}{1}", drv["Name"].ToString(), cust);
            }

            LinkButton lnkTransID = (LinkButton)e.Row.FindControl("lnkTransID");
            lnkTransID.Text = DataBinder.Eval(e.Row.DataItem, "Recur_ID").ToString();
            lnkTransID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "Recur_ID").ToString();
            lnkTransID.ToolTip = "Customer ID: " + DataBinder.Eval(e.Row.DataItem, "CustomerID").ToString() + "\n" +
                                 "Customer Name: " + DataBinder.Eval(e.Row.DataItem, "Name").ToString();



            LinkButton lnk = (LinkButton)e.Row.FindControl("lnk1");
            lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "Recur_ID").ToString();

            bool isenabled = false;

            isenabled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsEnabled"));
            Literal ltlNextCharge = (Literal)e.Row.FindControl("ltlNextCharge");

            if (isenabled)
            {
                if (DataBinder.Eval(e.Row.DataItem, "ScheduleDate") != DBNull.Value)
                    ltlNextCharge.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "ScheduleDate")).ToString("MM/dd/yy");

                lnk.Text = "Disable";
                lnk.CssClass = "fxpslideron";
                lnk.OnClientClick = "return confirm('Do you want to disable this recurring transaction?');";
            }
            else
            {
                ltlNextCharge.Visible = false;

                lnk.Text = "Enable";
                lnk.CssClass = "fxpslideroff";
                lnk.OnClientClick = "return confirm('Do you want to enable this recurring transaction?');";
            }

            e.Row.Cells[1].Attributes.Add("class", "text"); //ID
            e.Row.Cells[10].Attributes.Add("class", "text"); //Expiration DAte
            e.Row.Cells[0].Visible = this.AccessPostRecurring; //check if user has access to Postrecuring page.

        }
        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Visible = this.AccessPostRecurring; //check if user has access to Postrecuring page.

            if (e.Row.Cells[0].Visible)
                e.Row.Cells[0].Text = "Total:";
            else
                e.Row.Cells[1].Text = "Total:";

            e.Row.Cells[5].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", this.m_Amount); //this.m_Amount.ToString("c");
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
        }

    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;

    }

    private void UpdateStatus(string recurid, bool IsEnabled)
    {
        try
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            facade.UpdateRecurringStatus(Convert.ToInt64(recurid), IsEnabled);

            string differences = Formatting.GetLogItemFormatted("Enable", Convert.ToString(!IsEnabled), Convert.ToString(IsEnabled));
            DataUser.GetInstance().InsertChangeLog(UserSessions.CurrentMerchant.BusinessDBAName, UserSessions.CurrentUser.UserName, null, recurid, "RecurringCC", differences, Constants.PORTAL_PAYMENTXP);

            this.DataBind();

            int rows = DataGridPaging.GetCCRecurringPagingRowCount(m_Prms, 0, 0, this.ID);

            if (rows == 0)
                Response.Redirect("~/FormReports/frmRecurringDetail.aspx");
            else
                lblRecordCount.Text = rows.ToString();

            pnlRecords.Visible = grd.Rows.Count > 0;
            pnlNoRecords.Visible = grd.Rows.Count == 0;

        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string recurID = str[0];


        switch (lnk.Text)
        {
            case "Disable":

                this.UpdateStatus(recurID, false);

                break;

            case "Enable":
            default:

                string redir = string.Format("{0}FormTransaction/frmPostRecurring.aspx?EditMode=True&TransTypeID=312&TransID={1}", WebUtil.GetBaseUrl(), recurID);
                if (!string.IsNullOrEmpty(this.PostBackURL))
                {
                    Session["frmPostRecurring_PostBackURL"] = this.PostBackURL;
                    redir += "&PostBackUrl=" + Server.UrlEncode(this.PostBackURL);
                }
                Response.Redirect(redir);

                break;

        }

        //if (this.GridRowCommand != null)
        //{
        //    this.GridRowCommand(grd, e);
        //}

        //string zid = str[1];
        //string merchantappuid = str[2];

        //FormHandler.SetCurrentMerchant(merchantappuid);

        //if (e.CommandName == "TransID")
        //{
        //    CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        //    CreditCardTransaction trans = facade.GetCCTransaction(zid, Convert.ToInt64(tranID));

        //    if (trans == null)
        //    {
        //        return;
        //    }
        //    FormBinding.BindObjectToControls(trans, pnlTransaction);

        //    TextBox Amount = (TextBox)FormBinding.FindFormControl(pnlTransaction, "Amount");
        //    Amount.Text = "$" + Math.Round(trans.Amount, 2).ToString();

        //    TextBox status = (TextBox)FormBinding.FindFormControl(pnlTransaction, "StatusName");


        //    status.Text = trans.StatusName;
        //    if (trans.StatusID == 0)
        //        status.ForeColor = System.Drawing.Color.Green;
        //    else
        //        status.ForeColor = System.Drawing.Color.Red;

        //    HyperLink lnkReceipt = (HyperLink)FormBinding.FindFormControl(pnlTransaction, "lnkReceipt");
        //    lnkReceipt.NavigateUrl = "~/FormTransaction/frmCCReceipt.aspx?TransID=" + trans.TransID.ToString();


        //    dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //    return;
        //}

        //switch (lnk.Text)
        //{
        //    case "Void":
        //        this.DoVoid(tranID);
        //        break;
        //    case "Resubmit":
        //        Response.Redirect("~/FormReports/frmAchResubmit.aspx?TransID=" + tranID + "&PostBackURL=frmTransactionDetail.aspx");
        //        break;
        //    case "Credit":
        //        Response.Redirect("~/FormReports/frmCCRefund.aspx?TransID=" + tranID + "&PostBackURL=frmTransactionDetail.aspx");
        //        break;
        //    case "Capture":
        //        this.DoSettle(tranID);
        //        break;
        //}

        //this.BindGrid();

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

    protected void ToggleHiddenFields(GridView myGrd, bool display)
    {
        foreach (DataControlField col in myGrd.Columns)
        {
            if (col.ItemStyle.CssClass == "togglehiddenfields")
                col.Visible = display;
            else if (col.ItemStyle.CssClass == "togglevisiblefields")
                col.Visible = !display;
        }
    }

    protected void grd_DataBinding(object sender, EventArgs e)
    {
        this.m_Amount = 0;
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        DropDownList ddl = ddlSelectExportFormat;

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        string filename_prefix = "CreditCardRecurringTransactions";
        int export_limit = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;

        GridViewExportUtil.SetCustomHeaders(gvExport);
        
        gvExport.DataSource = odsTransactions;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", gvExport);
                }

                break;

            case "csv":

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport);

                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport);
                }

                break;

            case "tab":

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport);
                }
                break;

            case "pdf":

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix,10);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;

                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix,10);
                }
              
                break;

            default:
                // unknown export type!!!
                break;

        }
    }

    protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = this.AccessPostRecurring; //check if user has access to Postrecurring page.
        }
        else if (e.Row.RowType == DataControlRowType.DataRow)
        {

            string transtype = DataBinder.Eval(e.Row.DataItem, "TransTypeID").ToString();
            decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));

            if (transtype == "314" || transtype == "326")
                amt = amt * -1;

            e.Row.Cells[5].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", amt);

            if (amt < 0)
                e.Row.Cells[5].ForeColor = System.Drawing.Color.Red;


            this.m_Amount += amt;


            LinkButton lnk = (LinkButton)e.Row.FindControl("lnk1");
            lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "Recur_ID").ToString();

            bool isenabled = false;

            isenabled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsEnabled"));
            //Literal ltlNextCharge = (Literal)e.Row.FindControl("ltlNextCharge");

            if (isenabled)
            {
                if (DataBinder.Eval(e.Row.DataItem, "ScheduleDate") != DBNull.Value)
                    e.Row.Cells[9].Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "ScheduleDate")).ToString("MM/dd/yy");

                lnk.Text = "Disable";
            }
            else
            {
                 e.Row.Cells[9].Text = "";

                lnk.Text = "Enable";
            }

            e.Row.Cells[1].Attributes.Add("class", "text"); //ID
            e.Row.Cells[10].Attributes.Add("class", "text"); //Expiration DAte
            e.Row.Cells[0].Visible = this.AccessPostRecurring; //check if user has access to Postrecuring page.

        }
        else if (e.Row.RowType == DataControlRowType.Footer && gvExport.ShowFooter == true)
        {
            e.Row.Cells[0].Visible = this.AccessPostRecurring; //check if user has access to Postrecuring page.

            if (e.Row.Cells[0].Visible)
                e.Row.Cells[0].Text = "Total:";
            else
                e.Row.Cells[1].Text = "Total:";

            e.Row.Cells[5].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", this.m_Amount); //this.m_Amount.ToString("c");
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
        }

    }

    protected void gvExport_DataBinding(object sender, EventArgs e)
    {
        this.m_Amount = 0;
    }


}
