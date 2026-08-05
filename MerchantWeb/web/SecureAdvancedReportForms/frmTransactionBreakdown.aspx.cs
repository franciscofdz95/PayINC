using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.Facade;

public partial class frmTransactionBreakdown : frmBaseSearch
{
    decimal[] Total = new decimal[19];
    int m = 0;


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

    public DataTable DataTableTotals
    {
        get
        {
            if (Session["DataTable"] != null)
                return (DataTable)Session["DataTable"];
            else
                return null;
        }
        set
        {
            Session["DataTable"] = value;
        }
    }

    private string ViewStateMerchant
    {
        get
        {
            if (Session[this.Page.ToString() + "_merchant"] != null)
                return Session[this.Page.ToString() + "_merchant"].ToString();
            else
                return UserSessions.CurrentMerchant.SettlePlatformMid;
        }
    }

    private string ViewStateFromDate
    {
        get
        {
            if (ViewState["sd"] != null)
                return ViewState["sd"].ToString();
            else
                return string.Empty;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["sd"] = DateTime.Now.AddDays((DateTime.Today.Day * -1) + 1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["sd"] = DateTime.Now.AddDays((DateTime.Today.Day * -1) + 1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["sd"] = value;
            }
        }
    }

    private string ViewStateToDate
    {
        get
        {
            if (ViewState["rd"] != null)
                return ViewState["rd"].ToString();
            else
                return string.Empty;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                ViewState["rd"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["rd"] = DateTime.Now.Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["rd"] = value;
            }
        }
    }

    private Dictionary<string, string> DiAVS
    {
        get
        {
            if (this.ViewState["DiAVS"] == null)
            {
                return null;
            }
            else
            {
                return (Dictionary<string, string>)this.ViewState["DiAVS"];
            }
        }
        set
        {
            this.ViewState["DiAVS"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "Transaction Breakdown";

        if (!IsPostBack)
        {
            //LoadDate();
            this.DiAVS = LookupTableHandler.LoadAVSResponseCodes();

            // on first load, set the start date to the first day of the month.
            wdcFromDate.Date = DateTime.Now.AddDays((-1 * DateTime.Now.Day) + 1);
            ViewStateFromDate = wdcFromDate.Date.ToShortDateString();
            ViewStateToDate = wdcEndDate.Date.ToShortDateString();


            if (Request.QueryString["rd"] != null)
            {
                this.ViewStateFromDate = Request.QueryString["rd"];
            }

            if (Request.QueryString["td"] != null)
            {
                this.ViewStateToDate = Request.QueryString["td"];
            }

            pnlAmount.Visible = false;
            pnlNoRecordsAmount.Visible = true;

            pnlAVS.Visible = false;
            pnlNoRecordsAVS.Visible = true;


            TabControl.Visible = false;

            if (this.SearchParameters != null && !this.Page.IsPostBack)
            {

                pnlAmount.Visible = true;
                pnlNoRecordsAmount.Visible = false;


                pnlAVS.Visible = true;
                pnlNoRecordsAVS.Visible = false;


                SearchParameter app = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(app, pnlDetail);

                this.btnSearch_Click(null, null);
            }

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewStateToDate = wdcEndDate.Value.ToString();
        ViewStateFromDate = wdcFromDate.Value.ToString();

        SearchParameter app = new SearchParameter();
        FormBinding.BindControlsToObject(app, pnlDetail);
        this.SearchParameters = app;

        // handle grand totals
        Hashtable prmsTotal = new Hashtable();

        prmsTotal.Add("@FromDate", this.ViewStateFromDate);
        prmsTotal.Add("@EndDate", this.ViewStateToDate);

        if (UserSessions.CurrentMerchant != null)
        {
            prmsTotal.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
        }

        DataTableTotals = DataCCBatchDeposits.GetTransactionBreakdownTotals(prmsTotal);

        TabControl.Visible = true;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
        this.BindGrid1();
        this.BindGrid2();
    }

    private void BindGrid1()
    {
        Hashtable prms = new Hashtable();

        //prms.Add("@Date", this.ViewStateReportDate);
        prms.Add("@FromDate", this.ViewStateFromDate);
        prms.Add("@EndDate", this.ViewStateToDate);

        if (UserSessions.CurrentMerchant != null)
        {
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
        }

        // avs
        GridView1.DataSource = DataGridPaging.GetTransactionBreakdownAVS(prms, this.PageSize, this.CurrentPage);
        GridView1.DataBind();

        bool has_rows = (GridView1.Rows.Count > 0) ? true : false;
        pnlAVS.Visible = has_rows;
        pnlNoRecordsAVS.Visible = !has_rows;

    }

    private void BindGrid2()
    {
        // handle datagrid

        Hashtable prms = new Hashtable();

        prms.Add("@FromDate", this.ViewStateFromDate);
        prms.Add("@EndDate", this.ViewStateToDate);

        if (UserSessions.CurrentMerchant != null)
        {
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
        }
        prms.Add("@PageSize", this.PageSize);
        prms.Add("@CurrentPage", this.CurrentPage);
        prms.Add("@SortOrder", "TransAmount");
        prms.Add("@SortDirection", 0);

        GridView2.PageIndex = this.CurrentPage - 1;
        GridView2.PageSize = this.PageSize;

        this.m_Prms = prms;

        int row_count = DataGridPaging.GetTransactionBreakdownAmountPagingCount(prms, this.PageSize, this.CurrentPage);

        lblRecordCount.Text = row_count.ToString();

        this.GridView2.DataBind();

        bool has_rows = (row_count > 0) ? true : false;
        pnlAmount.Visible = has_rows;
        pnlNoRecordsAmount.Visible = !has_rows;

    }

    // do we need this?
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    protected void btnExpExcel1_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Transaction Breakdown By AVS from " + this.ViewStateFromDate.Replace("/", "-") + " to " + this.ViewStateToDate.Replace("/", "-") + ".xls";

        FormHandler.Export2Excel(file, GridView1);
    }

    protected void btnExpExcel2_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        file = "Transaction Breakdown By Transaction Amount from " + this.ViewStateFromDate.Replace("/", "-") + " to " + this.ViewStateToDate.Replace("/", "-") + ".xls";

        if (rdExport.SelectedValue.Equals("1"))
        {
            if (CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
            {
                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
                return;
            }

            this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
            this.CurrentPage = 1;
        }
        else
        {
            this.PageSize = GridView2.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);
            this.CurrentPage = GridView2.PageIndex + 1;
        }


        BindGrid2();
        this.PageSize = GridView2.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        FormHandler.Export2Excel(file, GridView2);
    }

    protected void grd_Sorting1(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid1();
    }

    protected void grd_Sorting2(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid2();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        wdcFromDate.Date = DateTime.Now.AddDays((-1 * DateTime.Now.Day) + 1);
        wdcEndDate.Value = DateTime.Now.Date;

        pnlAVS.Visible = false;
        pnlAmount.Visible = false;
        TabControl.Visible = false;

        this.SearchParameters = null;
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();
            int Columnspan = 5;

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Count
            oTableCell = new TableCell();
            oTableCell.Text = "Count";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = Columnspan;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Amount
            oTableCell = new TableCell();
            oTableCell.Text = "Amount";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = Columnspan;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add Percentage
            oTableCell = new TableCell();
            oTableCell.Text = "Count Percentage";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = Columnspan;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

    private string GetMonthString(int month)
    {
        switch (month)
        {
            case 1: return "January";
            case 2: return "February";
            case 3: return "March";
            case 4: return "April";
            case 5: return "May";
            case 6: return "June";
            case 7: return "July";
            case 8: return "August";
            case 9: return "September";
            case 10: return "October";
            case 11: return "November";
            case 12: return "December";
            default: return "Unknown";
        }
    }

    //private void LoadDate()
    //{
    //    DateTime dt = DateTime.Today.AddDays(-1);

    //    int i = 1;
    //    SearchBeginDate.Items.Clear();

    //    while (i < 13)
    //    {
    //        string month = dt.Month.ToString();
    //        string year = dt.Year.ToString();
    //        SearchBeginDate.Items.Add(new ListItem(month + "/" + year, month + "/" + year));
    //        dt = dt.AddMonths(-1);
    //        i++;
    //    }

    //    if (!(string.IsNullOrEmpty(ViewStateReportDate)))
    //    {
    //        dt = Convert.ToDateTime(ViewStateReportDate);
    //        ListHandler.ListFindItem(SearchBeginDate, dt.Month.ToString() + "/" + dt.Year.ToString());
    //    }
    //    else
    //        SearchBeginDate.SelectedIndex = 0;

    //    ViewStateReportDate = SearchBeginDate.SelectedValue.Insert(SearchBeginDate.SelectedValue.IndexOf('/') + 1, "1/");
    //}

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        int cnt = ((GridView)sender).Columns.Count;
        GridView grd = (GridView)sender;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                for (m = 0; m < cnt; m++)
                { Total[m] = 0.0M; }

                break;

            case DataControlRowType.DataRow:

                for (m = 1; m < cnt; m++)
                {

                    Total[m] += Decimal.Parse(e.Row.Cells[m].Text.Replace("$", "").Replace("(", "").Replace(")", "").Replace("%", ""));
                }

                for (int i = 0; i < cnt; i = i + 1)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                }

                Label hy2 = (Label)e.Row.FindControl("lblAvsResultID");

                if (hy2 != null)
                {
                    string orig_avs = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "Avs"), "None");

                    if (this.DiAVS != null && this.DiAVS.ContainsKey(orig_avs))
                    {

                        Literal mylit2 = new Literal();
                        mylit2.Text = orig_avs;
                        hy2.Controls.Add(mylit2);

                        Label myl2 = new Label();
                        myl2.Text = this.DiAVS[orig_avs];
                        hy2.Controls.Add(myl2);
                    }
                    else
                    {
                        Literal mylit2 = new Literal();
                        mylit2.Text = "None";
                        hy2.Controls.Add(mylit2);

                        Label myl2 = new Label();
                        myl2.Text = "No AVS Code Detected";
                        hy2.Controls.Add(myl2);
                    }


                }
                /////////////////////////////////////

                // calculate the V/MC (Both) column:

                //int countV = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "VisaCount"));
                //int countMC = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MCCount"));

                //decimal amountV = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "VisaAmount"));
                //decimal amountMC = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MCAmount"));

                //decimal percentV = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "VisaPercent"));
                //decimal percentMC = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "MCPercent"));

                //Label lblBothCount = (Label)e.Row.FindControl("lblBothCount");
                //Label L1 = (Label)e.Row.FindControl("Label1");

                //Label lblBothAmount = (Label)e.Row.FindControl("lblBothAmount");
                //Label lblBothPercentage = (Label)e.Row.FindControl("lblBothPercentage");

                //if (L1 != null)
                //{
                //    L1.Text = string.Format("{0}", Convert.ToString(countV + countMC));
                //}

                break;

            case DataControlRowType.Footer:

                if (cnt > 0)
                {

                    if (this.DataTableTotals != null && this.DataTableTotals.Rows.Count > 0)
                    {
                        e.Row.Cells[0].Text = "Grand Totals:";
                        for (int j = 0; j < 18; j++)
                        {
                            if (j >= 0 && j < 5)
                            {
                                e.Row.Cells[j + 1].Text = Convert.ToString(this.DataTableTotals.Rows[0][j]);

                            }
                            else if (j >= 5 && j < 10)
                            {
                                e.Row.Cells[j + 1].Text = Convert.ToDecimal(this.DataTableTotals.Rows[0][j]).ToString("c");

                            }
                            else if (j >= 10 && j < 15)
                            {
                                e.Row.Cells[j + 1].Text = Convert.ToDecimal(Convert.ToDecimal(this.DataTableTotals.Rows[0][j]) * 100).ToString("#0.00") + "%";

                            }

                            // if (m >= 1 && m <= 6)
                            //        e.Row.Cells[m].Text = Convert.ToInt32(Total[m]).ToString();
                            //    else if (m > 6 && m <= 12)
                            //        e.Row.Cells[m].Text = Convert.ToDecimal(Total[m]).ToString("c");
                            //    else
                            //    {
                            //        e.Row.Cells[m].Text = Convert.ToDecimal(Total[m]).ToString("#0.00");
                            //        e.Row.Cells[m].Text = e.Row.Cells[m].Text + '%';
                            //    }

                        }
                    }

                }


                break;
        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView2.PageIndex = e.NewPageIndex;
        this.CurrentPage = e.NewPageIndex + 1;
        this.m_Prms["@CurrentPage"] = e.NewPageIndex + 1;
        this.BindGrid2();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        GridView2.PageIndex = 0;

        DropDownList ddl = (DropDownList)pnlAmount.FindControl("cboPageSize");

        if (ddl != null)
        {
            this.m_Prms["@PageSize"] = Convert.ToInt32(ddl.SelectedValue);
            this.PageSize = Convert.ToInt32(ddl.SelectedValue);

            GridView2.PageSize = Convert.ToInt32(ddl.SelectedValue);
            this.SetDataSource(this.m_Prms, GridView2.PageSize);
        }
    }

    protected void ods_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = m_Prms;
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        this.m_Prms = prms;
        GridView2.DataSourceID = "ObjectDataSource2";
        BindGrid2();
    }
}