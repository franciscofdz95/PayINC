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

public partial class wucACHReturnGrid2 : System.Web.UI.UserControl
{
    private decimal m_Amount = 0.00M;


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

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[18].Visible = true;
                grd.Columns[19].Visible = true;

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

        lblRecordCount.Text = DataGridPaging.GetACHReturnsPagingRowCount(m_Prms, 0, 0, this.ID).ToString();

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

    private void DoVoid(string tranid)
    {
        try
        {
            AchTransactionFacade facade = new AchTransactionFacade();
            facade.VoidTransaction(Convert.ToInt64(tranid));
        }
        catch (Exception ex)
        {
            throw ex;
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
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string transtype = DataBinder.Eval(e.Row.DataItem, "Trans Type").ToString();
            decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));

            if (transtype.Substring(1, 1) == "1")
                amt = amt * -1;

            e.Row.Cells[6].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", amt);

            if (amt < 0)
                e.Row.Cells[6].ForeColor = System.Drawing.Color.Red;

            this.m_Amount += amt;

            //this.m_Amount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));
            string action = DataBinder.Eval(e.Row.DataItem, "Action").ToString();
            string rntcnt = DataBinder.Eval(e.Row.DataItem, "TotalReturnCount").ToString();

            LinkButton lnkTransID = (LinkButton)e.Row.FindControl("lnkTransID");
            lnkTransID.Text = DataBinder.Eval(e.Row.DataItem, "TransID").ToString();
            lnkTransID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "ReturnID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();

            LinkButton lnk = (LinkButton)e.Row.FindControl("lnk1");
            LinkButton lnk2 = (LinkButton)e.Row.FindControl("lnk2");

            lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "ReturnID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
            lnk2.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "ReturnID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();

            lnk.CssClass = "boxEnabled";
            lnk2.CssClass = "boxEnabled";

            lnk.Visible = false;
            lnk2.Visible = false;

            switch (action)
            {
                case "C":
                    lnk.Text = "Correction";
                    lnk.OnClientClick = "return confirm('Do you want to view the corrections for this transaction?');";
                    lnk.Visible = true;
                    break;

                case "R":
                    if (rntcnt != "0")                        
                        lnk.Text = "Resubmit (" + rntcnt  + ")";                   
                    else
                        lnk.Text = "Resubmit";  

                    lnk.OnClientClick = "return confirm('Do you want to resubmit this transaction?');";
                    lnk.Visible = true;
                    break;

                case "V":
                    lnk.Text = "Void";
                    lnk.OnClientClick = "return confirm('Do you want to void this transaction?');";
                    lnk.Visible = true;
                    break;

                default:
                    lnk.CssClass = "boxDisabled";
                    lnk.BorderStyle = BorderStyle.None;
                    lnk.BorderWidth = new Unit("0px");
                    lnk.BackColor = System.Drawing.Color.Transparent;
                    lnk.Text = action == string.Empty ? "N/A" : action;
                    lnk.Enabled = false;
                    lnk.ToolTip = action;
                    lnk.Width = new Unit("100%");
                    lnk.Visible = true;
                    break;
            }
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Total:";
            e.Row.Cells[6].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", this.m_Amount); //this.m_Amount.ToString("c");
            e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
        }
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

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string tranID = str[0];

        string returnID = str[1];
        string zid = str[2];
        string merchantappuid = str[3];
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
            AchTransaction trans = facade.GetAchReturn(zid, Convert.ToInt64(returnID));
            FormBinding.BindObjectToControls(trans, pnlTransaction);

            Label Amount = (Label)FormBinding.FindFormControl(pnlTransaction, "Amount");
            Amount.Text = Math.Round(trans.Amount, 2).ToString();
            Label lblPaymentType = (Label)FormBinding.FindFormControl(pnlTransaction, "PaymentType");
            Label lblBankAccountType = (Label)FormBinding.FindFormControl(pnlTransaction, "BankAccountType");


            if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(0, 1) == "2")
                lblBankAccountType.Text = "Checking";
            else
                lblBankAccountType.Text = "Savings";

            if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(1, 1) == "2")
                lblPaymentType.Text = "Credit";
            else
                lblPaymentType.Text = "Sale";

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
            switch (lnk.Text)
            {
                case "Correction":
                    Session["frmAchCorrections_PostBackURL"] = this.PostBackURL;
                    Response.Redirect("~/FormReports/frmAchCorrections.aspx?ReturnID=" + returnID + "&PostBackURL=" + this.PostBackURL);
                    break;

                case "Void":
                    this.DoVoid(tranID);
                    break;


                case "Credit":
                    Session["frmAchRefund_PostBackURL"] = this.PostBackURL;
                    Response.Redirect("~/FormReports/frmAchRefund.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                    break;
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

    protected void ToggleHiddenFields(GridView myGrd, bool display)
    {
        foreach (DataControlField col in myGrd.Columns)
        {
            if (col.ItemStyle.CssClass == "togglehiddenfields")
                col.Visible = display;
        }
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

        string filename_prefix = "ACH_Return_List";

        GridViewExportUtil.SetCustomHeaders(grd);

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, true);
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

                this.BindGrid();
                break;

            case "csv":

                this.IsExport = true;

                GridViewExportUtil.ToggleHiddenFields(grd, true);
                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();

                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);

                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);
                this.BindGrid();

                break;

            case "tab":

                this.IsExport = true;

                GridViewExportUtil.ToggleHiddenFields(grd, true);
                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();

                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);

                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                GridViewExportUtil.ToggleHiddenFields(grd, false);
                this.BindGrid();

                break;

            case "pdf":

                this.IsExport = true;
                GridViewExportUtil.ToggleHiddenFields(grd, false);
                GridViewExportUtil.SetVisibleGridColumns(grd, 9, false);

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

                GridViewExportUtil.SetVisibleGridColumns(grd, 9, true);
                GridViewExportUtil.ToggleHiddenFields(grd, false);

                this.BindGrid();

                break;

        }

    }

}
