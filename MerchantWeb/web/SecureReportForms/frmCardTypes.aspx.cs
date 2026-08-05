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

public partial class web_SecureReportForms_CardTypes : frmBaseSearch
{

    private string breadCrumb = string.Empty;


    private int _total_sale_count = 0;
    private decimal _total_sale_amount = 0m;

    private int _total_credit_count = 0;
    private decimal _total_credit_amount = 0m;

    private int _total_count = 0;
    private decimal _total_amount = 0m;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        ExportRetrievalsDay.OnExportClick += new wucExportBar.OnExportClickEventHandler(btnExpExcelRetrievalsDay_Click);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        if (!IsPostBack)
        {
            this.Master.SetTopMenu = Enums.eTopMenu.Reports;

            this.Master.SetSideMenu = "Card Types";

            //Set the current page
            UserSessions.CurrentPage = "> " + UserSessions.CurrentModule + " > Card Types";
            this.ViewStateFromDate = Request.QueryString["fd"];
            this.ViewStateToDate = Request.QueryString["td"];
            wdcFromDate.Value = this.ViewStateFromDate;
            wdcToDate.Value = this.ViewStateToDate;

            LoadBatchSummary(this.ViewStateFromDate, this.ViewStateToDate);
        }
    }

    private void LoadBatchSummary(string fromDate, string toDate)
    {
        Hashtable prms = new Hashtable();
        breadCrumb = string.Empty;

        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;

        this.bcBreadCrumbs.SetBreadCrumbHome();

        if (!(fromDate.Equals("0")) && !(toDate.Equals("0")))
        {
            if (!fromDate.Equals(DateTime.Today.ToShortDateString()) || !toDate.Equals(DateTime.Today.ToShortDateString()))
            {
                breadCrumb = "Summary from ( " + Convert.ToDateTime(fromDate).ToShortDateString() + " to " + Convert.ToDateTime(toDate).ToShortDateString() + " )";
                this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, breadCrumb, "~/web/SecureReportForms/frmCardTypes.aspx?fd=" + HttpUtility.UrlEncode(fromDate) + "&td=" + HttpUtility.UrlEncode(toDate), this.ViewStateFromDate);

                prms.Add("@BeginDate", fromDate);
                prms.Add("@EndDate", toDate);
                prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);

                this.grdCCBatchSummary.DataSource = DataCCBatchDeposits.GetBatchSummary_CardTypes(prms);
                this.grdCCBatchSummary.DataBind();

                this.pnlNoRecords.Visible = !(grdCCBatchSummary.Rows.Count > 0);
                this.pnlBatchSummary.Visible = (grdCCBatchSummary.Rows.Count > 0);
            }
            else
            {
                this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, "Summary", "~/web/SecureReportForms/frmCardTypes.aspx?fd=" + HttpUtility.UrlEncode(fromDate) + "&td=" + HttpUtility.UrlEncode(toDate), this.ViewStateFromDate);
            }
        }
        else
        {
            this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, "Summary", "~/web/SecureReportForms/frmCardTypes.aspx?fd=" + HttpUtility.UrlEncode(fromDate) + "&td=" + HttpUtility.UrlEncode(toDate), this.ViewStateFromDate);
        }
    }

    protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        // thank you: http://www.dotnettwitter.com/2010/12/how-to-create-multiple-row-header-and.html

        // Adding a column manually once the header created
        if (e.Row.RowType == DataControlRowType.Header) // If header created
        {
            GridView grdCCBatchSummary22 = (GridView)sender;

            // Creating a Row
            GridViewRow HeaderRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            TableCell HeaderCell = new TableCell();
            HeaderCell.Text = "Card Type";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.RowSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);


            HeaderCell = new TableCell();
            HeaderCell.Text = "Sales";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "Credits";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "Total";
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2; // For merging first, second row cells to one
            HeaderCell.CssClass = "HeaderStyle";
            HeaderRow.Cells.Add(HeaderCell);

            ////Adding Year Column
            //HeaderCell = new TableCell();
            //HeaderCell.Text = "ZID";
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            //HeaderCell.RowSpan = 2; // For merging first, second row cells to one
            //HeaderCell.CssClass = "HeaderStyle";
            //HeaderRow.Cells.Add(HeaderCell);

            ////Adding Period Column
            //HeaderCell = new TableCell();
            //HeaderCell.Text = "DBAName";
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            //HeaderCell.RowSpan = 2;
            //HeaderCell.CssClass = "HeaderStyle";
            //HeaderRow.Cells.Add(HeaderCell);

            ////Adding Revenue Column
            //HeaderCell = new TableCell();
            //HeaderCell.Text = "Divert";
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            //HeaderCell.ColumnSpan = 4;
            //HeaderCell.CssClass = "HeaderStyle";
            //HeaderRow.Cells.Add(HeaderCell);

            ////Adding Revenue Column
            //HeaderCell = new TableCell();
            //HeaderCell.Text = "Reserve";
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            //HeaderCell.ColumnSpan = 4;
            //HeaderCell.CssClass = "HeaderStyle";
            //HeaderRow.Cells.Add(HeaderCell);

            //HeaderCell = new TableCell();
            //HeaderCell.Text = "Balance";
            //HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            //HeaderCell.RowSpan = 2;
            //HeaderCell.CssClass = "HeaderStyle";
            //HeaderRow.Cells.Add(HeaderCell);

            //Adding the Row at the 0th position (first row) in the Grid
            grdCCBatchSummary22.Controls[0].Controls.AddAt(0, HeaderRow);
        }
    }

    protected void grdCCBatchSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:


                // put all the cells here that you want to span 2 rows
                e.Row.Cells[0].Visible = false;

                break;

            case DataControlRowType.DataRow:



                string cardTypeID = grdCCBatchSummary.DataKeys[e.Row.RowIndex].Values[0].ToString();
                HyperLink link1 = null;

                link1 = (HyperLink)e.Row.Cells[0].Controls[0];
                link1.NavigateUrl = "~/web/SecureReportForms/frmBatchDepositDetail.aspx?ct=" + HttpUtility.UrlEncode(cardTypeID) + "&dt=5&rd=" + wdcFromDate.Text + "&td=" + wdcToDate.Text + "&cardtype=" + HttpUtility.UrlEncode(link1.Text);


                //if (e.Row.Cells[2].Text.IndexOf('(') != -1)
                //{
                //    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
                //}

                //if (e.Row.Cells[4].Text.IndexOf('(') != -1)
                //{
                //    e.Row.Cells[4].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    e.Row.Cells[4].ForeColor = System.Drawing.Color.Green;
                //}


                //if (e.Row.Cells[6].Text.IndexOf('(') != -1)
                //{
                //    e.Row.Cells[6].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    e.Row.Cells[6].ForeColor = System.Drawing.Color.Green;
                //}

                e.Row.Cells[2].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AmountSales")) >= 0) ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                e.Row.Cells[4].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "AmountCredits")) >= 0) ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                e.Row.Cells[6].ForeColor = (Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount")) >= 0) ? System.Drawing.Color.Green : System.Drawing.Color.Red;


                _total_sale_count = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TotalCountSales"));
                _total_sale_amount = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TotalAmountSales"));
                _total_credit_count = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TotalCountCredits"));
                _total_credit_amount = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TotalAmountCredits"));
                _total_count = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TotalCount"));
                _total_amount = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TotalAmount"));

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Totals:";

                e.Row.Cells[1].Text = _total_sale_count.ToString();
                e.Row.Cells[2].Text = string.Format("{0:C}", _total_sale_amount);
                e.Row.Cells[3].Text = _total_credit_count.ToString();
                e.Row.Cells[4].Text = string.Format("{0:C}", _total_credit_amount);
                e.Row.Cells[5].Text = _total_count.ToString();
                e.Row.Cells[6].Text = string.Format("{0:C}", _total_amount);


                //e.Row.Cells[2].Text = this.mtdTTLAmount.ToString("c");

                //if (e.Row.Cells[2].Text.IndexOf('(') != -1)
                //{
                //    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
                //}

                break;

            default:

                break;
        }
    }

    protected void btnExpExcelRetrievalsDay_Click(object sender, EventArgs e)
    {
        string file = string.Empty;

        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];
            HyperLink link = (HyperLink)stack.Peek();

            file = "Card Types Summary from " + this.wdcFromDate.Text.Trim().Replace("/", "-") + " to " + this.wdcToDate.Text.Trim().Replace("/", "-");
            ExportRetrievalsDay.BasicExportData(file, grdCCBatchSummary);
        }
    }

    private string ViewStateFromDate
    {
        get
        {
            if (Session[this.Page.ToString() + "_fd"] != null)
                return Session[this.Page.ToString() + "_fd"].ToString();
            else
                return DateTime.Today.ToShortDateString();
        }
        set
        {
            Session[this.Page.ToString() + "_fd"] = value;
        }
    }

    private string ViewStateToDate
    {
        get
        {
            if (Session[this.Page.ToString() + "_td"] != null)
                return Session[this.Page.ToString() + "_td"].ToString();
            else
                return DateTime.Today.ToShortDateString();
        }
        set
        {
            Session[this.Page.ToString() + "_td"] = value;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pnlBatchSummary.Visible = false;
        this.pnlNoRecords.Visible = true;
        DateTime dt = Convert.ToDateTime(wdcFromDate.Value);
        DateTime ft = Convert.ToDateTime(wdcToDate.Value);
        this.ViewStateFromDate = dt.ToShortDateString();
        this.ViewStateToDate = ft.ToShortDateString();

        this.LoadBatchSummary(dt.ToShortDateString(), ft.ToShortDateString());
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.wdcFromDate.Value = DateTime.Now.Date;
        this.wdcToDate.Value = DateTime.Now.Date;
        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;
        this.ViewStateFromDate = null;
        this.ViewStateToDate = null;
    }

    protected void odsChargeBack_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();

        foreach (Parameter prm in odsChargeBack.FilterParameters)
        {
            if (!prms.ContainsKey(prm))
                prms.Add(prm.Name, prm.DefaultValue);
        }

        e.InputParameters[0] = prms;
    }

}
