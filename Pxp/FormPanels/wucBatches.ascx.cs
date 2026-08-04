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

public partial class wucBatches : System.Web.UI.UserControl
{
    private decimal m_Debit = 0.00M;
    private int m_DebitCount = 0;
    private decimal m_Credit = 0.00M;
    private int m_CreditCount = 0;
    private decimal m_Total = 0;

    private decimal[] m_Amount = new decimal[18];
    private int[] m_Count = new int[18];

    public DataSet dtTotals
    {
        get { return (DataSet)Session["Totals"]; }
        set { Session["Totals"] = value; }
    }

    public Button ViewButton
    {
        get { return btnView; }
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

    public Hashtable Prms1
    {
        get
        {
            if (ViewState["Prms1"] == null)
                return null;
            else
                return (Hashtable)ViewState["Prms1"];
        }
        set { ViewState["Prms1"] = value; }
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

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        WebTab1.InstantiateTemplates();
        EnsureChildControls();
    }

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[6].Visible = true; // status
                grd.Columns[7].Visible = true; // zid
                this._DisplayType = type.ToLower().Trim();

                break;
        }

    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsTransactions";
        this.CurrentPage = 1;
        this.PageSize = pagesize;
        grd.PageSize = pagesize;
        this.m_Prms = prms;
        this.Prms1 = prms;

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
            m_Prms.Add("@SortOrder", "Posted Date");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        if (this.DataSourceSelectMethod.ToUpper() == "GetCCBatchesPaging".ToUpper())
        {
            lblRecordCount.Text = DataGridPaging.GetCCBatchesPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        }
        else if (this.DataSourceSelectMethod.ToUpper() == "GetPayPalBatchesPaging".ToUpper())
        {
            lblRecordCount.Text = DataGridPaging.GetPayPalBatchesPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        }
        else
        {
            lblRecordCount.Text = DataGridPaging.GetAchBatchesPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        }


        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    private void BindGrid1()
    {
        
        DataSet ds = new DataSet();

        if (Prms1.ContainsKey("@PageSize"))
            Prms1.Remove("@PageSize");

        if (Prms1.ContainsKey("@CurrentPage"))
            Prms1.Remove("@CurrentPage");

        if (Prms1.ContainsKey("@SortOrder"))
            Prms1.Remove("@SortOrder");

        if (Prms1.ContainsKey("@SortDirection"))
            Prms1.Remove("@SortDirection");

        ds = DataCCBatchDeposits.GetPxpDailySummary(Prms1);
        dtTotals = DataCCBatchDeposits.GetPxpDailySummaryTotal(Prms1);

        grdSummary.DataSource = ds.Tables[0].DefaultView;
        grdSummary.DataBind();

        grdSummary1.DataSource = ds.Tables[1].DefaultView;
        grdSummary1.DataBind();

        lblSummary.Text = "Total Records Found: " + grdSummary.Rows.Count.ToString();
        lblSummary1.Text = "Total Records Found: " + grdSummary1.Rows.Count.ToString();
        
        Panel1.Visible = grdSummary.Rows.Count > 0;
        Panel2.Visible = grdSummary1.Rows.Count > 0;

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
        if (e.Row.RowType == DataControlRowType.Header)
        {
            this.m_Debit = 0.00M;
            this.m_DebitCount = 0;
            this.m_Credit = 0.00M;
            this.m_CreditCount = 0;
            this.m_Total = 0;
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            this.m_Debit += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Debit"));
            this.m_DebitCount += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Debit Count"));
            this.m_Credit += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Credit"));
            this.m_CreditCount += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Credit Count"));
            this.m_Total += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Daily Total"));


            string posteddate = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "Posted Date")).ToString("MM/dd/yyy");
            LinkButton lnkPostedDate = (LinkButton)e.Row.FindControl("lnkPostedDate");
            lnkPostedDate.Text = posteddate;
            lnkPostedDate.CommandArgument = string.Format("{0},{1},{2},{3}",
                    DataBinder.Eval(e.Row.DataItem, "BatchID").ToString(),
                    DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString(),
                    posteddate,
                    DataBinder.Eval(e.Row.DataItem, "Merchant ID").ToString());  
        }


        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Totals:";
            e.Row.Cells[1].Text = this.m_Debit.ToString("n");
            e.Row.Cells[2].Text = this.m_DebitCount.ToString();
            e.Row.Cells[3].Text = this.m_Credit.ToString("n");
            e.Row.Cells[4].Text = this.m_CreditCount.ToString();
            e.Row.Cells[5].Text = this.m_Total.ToString("n");

            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
            e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
            e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Right;
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;

            decimal grand_total = 0.00M;
            decimal debit_total = 0.00M;
            decimal credit_total = 0.00M;
            DataTable dt = null;

            if (this.DataSourceSelectMethod.ToUpper() == "GetCCBatchesPaging".ToUpper())
            {
                dt = DataGridPaging.GetCCBatchesPagingRowTotal(m_Prms, 0, 0, this.ID);
            }
            else if (this.DataSourceSelectMethod.ToUpper() == "GetPayPalBatchesPaging".ToUpper())
            {
                dt = DataGridPaging.GetPayPalBatchesPagingRowTotal(m_Prms, 0, 0, this.ID);
            }
            else
            {
                dt = DataGridPaging.GetAchBatchesPagingRowTotal(m_Prms, 0, 0, this.ID);
            }

            if (dt != null && dt.Rows.Count == 1)
            {
                grand_total = Convert.ToDecimal(CommonUtility.Util.if_s(dt.Rows[0]["total"], "0"));
                debit_total = Convert.ToDecimal(CommonUtility.Util.if_s(dt.Rows[0]["totaldebit"], "0"));
                credit_total = Convert.ToDecimal(CommonUtility.Util.if_s(dt.Rows[0]["totalcredit"], "0"));
            }


            int end_index = 6;

            if (this._DisplayType.ToLower() == "admin")
            {
                end_index = 7;
            }

            e.Row.Cells[end_index].Text = string.Format(@"
                    </td>
                    <tr class='footer'>
                        <td>Grand Totals:</td>
                        <td style='text-align:right'>{0:#,##0.00;(#,##0.00);0.00}</td>
                        <td></td>
                        <td style='text-align:right'>{1:#,##0.00;(#,##0.00);0.00}</td>
                        <td></td>
                        <td style='text-align:right'>{2:#,##0.00;(#,##0.00);0.00}</td>
                        <td>{3}",
                debit_total,
                credit_total,
                grand_total,
                (this._DisplayType.ToLower() == "admin") ? "</td><td>" : ""
                );

            //}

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
        string batchid = str[0];
        string merchantappuid = str[1];
        string batchdate = str[2];
        string MerchantZID = str[3];

        //Here we are checking if the current merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
        //new ZID of the merchant along with other required merchant information. Once new ZID is received then login to PXP by refering this 
        //new ZID throughout the application. If merchant not migrated then continue to PXP using the same ZID of Wells.

        MerchantApp newapp = null;
        MerchantFacade facade2 = new MerchantFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@OldZID", MerchantZID);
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
            //PXP-12475
            MerchantZID = newapp.ID;
        }
        else
        {
            FormHandler.SetCurrentMerchant(merchantappuid);
        }

        if (this.DataSourceSelectMethod.ToUpper() == "GetAchBatchesPaging".ToUpper())
        {
            Session["frmBatchTransaction_PostbackURL"] = this.PostBackURL;
            Response.Redirect("~/FormReports/frmBatchTransaction.aspx?BatchID=" + batchid + "&PostBackURL=" + this.PostBackURL + "&MerchantID=" + MerchantZID);
        }
        else if (this.DataSourceSelectMethod.ToUpper() == "GetPayPalBatchesPaging".ToUpper())
        {
            Session["frmBatchTransactionCC_PostbackURL"] = this.PostBackURL;
            Response.Redirect("~/FormReports/frmBatchTransactionCC.aspx?PayPalDate=" + batchdate + "&PostBackURL=" + this.PostBackURL);
        }
        else
        {
            Session["frmBatchTransactionCC_PostbackURL"] = this.PostBackURL;
            Response.Redirect("~/FormReports/frmBatchTransactionCC.aspx?BatchID=" + batchid + "&PostBackURL=" + this.PostBackURL + "&MerchantID=" + MerchantZID);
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

    protected void btnExport_Click(object sender, EventArgs e)
    {
        DropDownList ddl = ddlSelectExportFormat;

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;
                //ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    FormHandler.Export2Excel("Batches.xls", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    FormHandler.Export2Excel("Batches.xls", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                //ToggleHiddenFields(grd, false);

                this.BindGrid();
                break;

            case "csv":

                this.IsExport = true;
                //ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();

                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2CSV("Batches.csv", grd, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2CSV("Batches.csv", grd);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2CSV("Batches.csv", grd, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2CSV("Batches.csv", grd);
                    }

                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                //ToggleHiddenFields(grd, false);
                this.BindGrid();
                break;

            case "tab":

                this.IsExport = true;
                //ToggleHiddenFields(grd, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2Tab("Batches.txt", grd, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2Tab("Batches.txt", grd);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2Tab("Batches.txt", grd, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2Tab("Batches.txt", grd);
                    }
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                //ToggleHiddenFields(grd, false);

                this.BindGrid();
                break;

            case "pdf":

                this.IsExport = true;


                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();

                    // this strips out the html for the "Grand Total";
                    grd.FooterRow.Cells[6].Text = "";
                    FormHandler.ExportToPDF(grd, true, "Batches", 7);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();

                    grd.FooterRow.Cells[6].Text = "";
                    FormHandler.ExportToPDF(grd, true, "Batches", 7);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                this.BindGrid();
                break;
        }
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        BindGrid1();
        dlgBatches.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }

    protected void grd1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int i = 0;

        if (e.Row.RowType == DataControlRowType.Header)
        {
            for (i = 0; i < 18; i++)
            {
                m_Amount[i] = 0.0M;
                m_Count[i] = 0;
            }

        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((GridView)sender).ID == "grdSummary")
            {
                for (i = 1; i < 19; i++)
                    m_Amount[i - 1] += Convert.ToDecimal(e.Row.Cells[i].Text.Replace("$", ""));
            }
            else
            {
                for (i = 1; i < 19; i++)
                    m_Count[i - 1] += Convert.ToInt32(e.Row.Cells[i].Text.Replace(",", ""));
            }

            string posteddate = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "Date")).ToString("MM/dd/yyy");
            LinkButton lnkPostedDate = (LinkButton)e.Row.FindControl("lnkPostedDate");
            lnkPostedDate.Text = posteddate;
            lnkPostedDate.CommandArgument = string.Format("{0},{1}",
                    DataBinder.Eval(e.Row.DataItem, "BatchID").ToString(),
                    posteddate);
        }


        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Totals:";

            for (i = 1; i < 19; i++)
            {
                if (((GridView)sender).ID == "grdSummary")
                {
                    e.Row.Cells[i].Text = this.m_Amount[i - 1].ToString("c");
                }
                else
                {
                    e.Row.Cells[i].Text = this.m_Count[i - 1].ToString("n0");
                }

                e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Right;
            }

            string str = string.Empty;
            DataTable dt = new DataTable();

            if (((GridView)sender).ID == "grdSummary")
            {
                dt = dtTotals.Tables[0];

                if (dt != null && dt.Rows.Count == 1)
                {
                    for (i = 0; i < 18; i++)
                    {
                        str += string.Format(@"<td style='text-align:right'>{0:#,##0.00;(#,##0.00);0.00}</td>", m_Amount[i]);
                    }
                }
            }
            else
            {
                dt = dtTotals.Tables[1];

                if (dt != null && dt.Rows.Count == 1)
                {
                    for (i = 0; i < 18; i++)
                    {
                        str += string.Format(@"<td style='text-align:right'>{0:#,##0;(#,##0);0}</td>", m_Count[i]);
                    }
                }
            }

            e.Row.Cells[18].Text += string.Format(@"
                    </td>
                    <tr class='footer'>
                        <td align='left'>Grand Totals:</td>"
                       + str
               );
        }
    }

    protected void grd1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Visa
            oTableCell = new TableCell();
            oTableCell.Text = "Visa";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 3;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;

            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add MasterCard
            oTableCell = new TableCell();
            oTableCell.Text = "MasterCard";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amex
            oTableCell = new TableCell();
            oTableCell.Text = "Amex";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add Discover
            oTableCell = new TableCell();
            oTableCell.Text = "Discover";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add Other
            oTableCell = new TableCell();
            oTableCell.Text = "Other";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);


            ////Add Total
            oTableCell = new TableCell();
            oTableCell.Text = "Total";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 3;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    protected void btnExp_Click(object sender, EventArgs e)
    {
        DropDownList ddl = DropDownList2;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;

                if (DropDownList1.SelectedIndex == 0)
                {
                    this.BindGrid1();
                    FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();
                    FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                this.BindGrid1();
                break;

            case "csv":

                this.IsExport = true;

                if (DropDownList1.SelectedIndex == 0)
                {
                    this.BindGrid1();

                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary);
                    }

                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                this.BindGrid1();
                break;

            case "tab":

                this.IsExport = true;

                if (DropDownList1.SelectedIndex == 0)
                {
                    this.BindGrid1();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary);
                    }
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                this.BindGrid1();
                break;

            case "pdf":

                this.IsExport = true;


                if (DropDownList1.SelectedIndex == 0)
                {
                    this.BindGrid1();

                    // this strips out the html for the "Grand Total";
                    grd.FooterRow.Cells[6].Text = "";
                    FormHandler.ExportToPDF(grdSummary, true, "PxpDailySummary", 7);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();

                    grd.FooterRow.Cells[6].Text = "";
                    FormHandler.ExportToPDF(grdSummary, true, "PxpDailySummary", 7);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                this.BindGrid1();
                break;
        }
    }

    protected void btnExport1_Click(object sender, EventArgs e)
    {
        DropDownList ddl = DropDownList4;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;

                if (DropDownList3.SelectedIndex == 0)
                {
                    this.BindGrid1();
                    FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary1);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();
                    FormHandler.Export2Excel("PxpDailySummary.xls", grdSummary1);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                this.BindGrid1();
                break;

            case "csv":

                this.IsExport = true;

                if (DropDownList3.SelectedIndex == 0)
                {
                    this.BindGrid1();

                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary1, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary1);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary1, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2CSV("PxpDailySummary.cvs", grdSummary1);
                    }

                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                this.BindGrid1();
                break;

            case "tab":

                this.IsExport = true;
                //ToggleHiddenFields(grd, true);

                if (DropDownList3.SelectedIndex == 0)
                {
                    this.BindGrid1();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary1, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary1);
                    }
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();
                    if (this._DisplayType.ToLower() != "admin")
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary1, 0, 7);
                    }
                    else
                    {
                        FormHandler.Export2Tab("PxpDailySummary.txt", grdSummary1);
                    }
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                //ToggleHiddenFields(grd, false);

                this.BindGrid1();
                break;

            case "pdf":

                this.IsExport = true;


                if (DropDownList3.SelectedIndex == 0)
                {
                    this.BindGrid1();

                    // this strips out the html for the "Grand Total";
                    grd.FooterRow.Cells[6].Text = "";
                    FormHandler.ExportToPDF(grdSummary1, true, "PxpDailySummary", 7);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    this.BindGrid1();

                    grd.FooterRow.Cells[6].Text = "";
                    FormHandler.ExportToPDF(grdSummary1, true, "PxpDailySummary", 7);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                this.IsExport = false;

                this.BindGrid1();
                break;
        }
    }

    protected void grd1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        ((GridView)sender).PageIndex = e.NewPageIndex;
        this.BindGrid1();
    }

    protected void cboSummary_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.BindGrid();
    }

    protected void grd1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string batchid = str[0];
        string batchdate = str[1];

        dlgBatches.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

        Session["frmBatchSummary_PostBackURL"] = this.PostBackURL;
        Response.Redirect("~/FormReports/frmBatchSummary.aspx?BeginDate=" + batchdate + "&EndDate=" + batchdate + "&PostBackURL=" + this.PostBackURL);

    }

}
