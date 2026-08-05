using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data.SqlClient;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

public partial class frmBreakdownSummary : frmBaseSearch
{
    #region " Breakdown Summary Total "

    private int[] cntTotal = new int[8];
    private decimal[] amtTotal = new decimal[8];

    public int ColumnCnt
    {
        set { ViewState["Cnt"] = value; }
        get
        {
            if (ViewState["Cnt"] != null)
                return 0;
            else
                return Convert.ToInt32(ViewState["Cnt"]);
        }
    }

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Master.SetTopMenu = Enums.eTopMenu.Reports;
        Master.SetSideMenu = "Daily Breakdown";

        if (!IsPostBack)
        {
            CurrentPage = grdBreakdownSummary.PageIndex + 1;

            //Set the current page
            UserSessions.CurrentPage = "> " + UserSessions.CurrentModule + " > Daily Breakdown Summary";
            ViewStateFromDate = Request.QueryString["fd"];
            ViewStateToDate = Request.QueryString["td"];
            LoadDate();
            LoadBreakdownSummary(ViewStateFromDate, ViewStateToDate);
        }
    }

    #region " Breakdown Summary "

    private void LoadDate()
    {
        DateTime dt = DateTime.Today.AddDays(-1);

        int i = 1;
        ddpRun.Items.Clear();

        while (i < 13)
        {
            string month = dt.Month.ToString();
            string year = dt.Year.ToString();
            ddpRun.Items.Add(new System.Web.UI.WebControls.ListItem(month + "/" + year, month + "/" + year));
            dt = dt.AddMonths(-1);
            i++;
        }

        if (!(string.IsNullOrEmpty(ViewStateFromDate)))
        {
            dt = Convert.ToDateTime(ViewStateFromDate);
            ListHandler.ListFindItem(ddpRun, dt.Month.ToString() + "/" + dt.Year.ToString());
        }
        else
            ddpRun.SelectedIndex = 0;

        ViewStateFromDate = ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/");
        ViewStateToDate = Convert.ToDateTime(ViewStateFromDate).AddMonths(1).AddDays(-1).ToShortDateString();
    }

    private void LoadBreakdownSummary(string FromDate, string ToDate)
    {
        Hashtable prms = new Hashtable();
        string breadCrumb = string.Empty;

        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;

        this.bcBreadCrumbs.SetBreadCrumbHome();

        if (!(FromDate.Equals("0")) && !(ToDate.Equals("0")))
        {
            if (!FromDate.Equals(DateTime.Today.ToShortDateString()) || !ToDate.Equals(DateTime.Today.ToShortDateString()))
            {
                breadCrumb = "Summary from ( " + Convert.ToDateTime(FromDate).ToShortDateString() + " to " + Convert.ToDateTime(ToDate).ToShortDateString() + " )";
                this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, breadCrumb, "~/web/SecureReportForms/frmBreakdownSummary.aspx?fd=" + HttpUtility.UrlEncode(FromDate) + "&td=" + HttpUtility.UrlEncode(ToDate), this.ViewStateFromDate);
                prms.Add("@Date", FromDate);
                prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);

                if (UserSessions.CurrentMerchant.AchID > 1)
                    prms.Add("@AchID", UserSessions.CurrentMerchant.AchID);

                grdBreakdownSummary.DataSource = DataCCBatchDeposits.GetDailyBreakdownSummary(prms);
                this.grdBreakdownSummary.DataBind();

                this.pnlNoRecords.Visible = !(grdBreakdownSummary.Rows.Count > 0);
                this.pnlBatchSummary.Visible = (grdBreakdownSummary.Rows.Count > 0);

                this.ColumnCnt = grdBreakdownSummary.Columns.Count;
            }
            else
            {
                this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, "Summary", "~/web/SecureReportForms/frmBreakdownSummary.aspx?fd=" + HttpUtility.UrlEncode(FromDate) + "&td=" + HttpUtility.UrlEncode(ToDate), this.ViewStateFromDate);
            }
        }
        else
        {
            this.bcBreadCrumbs.SetBreadCrumb(this.ViewStateFromDate, "Summary", "~/web/SecureReportForms/frmBreakdownSummary.aspx?fd=" + HttpUtility.UrlEncode(FromDate) + "&td=" + HttpUtility.UrlEncode(ToDate), this.ViewStateFromDate);
        }
    }

    private string ViewStateFromDate
    {
        get
        {
            if (Session[Page.ToString() + "_fd"] != null)
                return Session[Page.ToString() + "_fd"].ToString();
            else
                return DateTime.Today.ToShortDateString();
        }
        set
        {
            Session[Page.ToString() + "_fd"] = value;
        }
    }

    private string ViewStateToDate
    {
        get
        {
            if (Session[Page.ToString() + "_td"] != null)
                return Session[Page.ToString() + "_td"].ToString();
            else
                return DateTime.Today.ToShortDateString();
        }
        set
        {
            Session[Page.ToString() + "_td"] = value;
        }
    }

    private int ConvertSortDirectionToSql(SortDirection direction)
    {
        int newSortDirection;

        switch (direction)
        {
            case SortDirection.Descending:
                newSortDirection = 1;
                SortDirectionSearch = SortDirection.Descending;
                break;

            default:
                newSortDirection = 0;
                SortDirectionSearch = SortDirection.Ascending;
                break;
        }

        return newSortDirection;
    }

    protected void grdBreakdownSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string url = string.Empty;

        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                for (int k = 0; k < 8; k++)
                {
                    cntTotal[k] = 0;
                    amtTotal[k] = 0.00M;
                }

                break;

            case DataControlRowType.DataRow:

                HyperLink link = null;

                // Visa
                link = (HyperLink)e.Row.Cells[1].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) != 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=1&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[2].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=1&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // Mastercard
                link = (HyperLink)e.Row.Cells[3].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) != 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=2&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[4].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=2&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // Amex
                link = (HyperLink)e.Row.Cells[5].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) != 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=3&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[6].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=3&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                // Discover
                link = (HyperLink)e.Row.Cells[7].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) > 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=4&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[8].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=4&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                // Debit
                link = (HyperLink)e.Row.Cells[9].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) != 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=5&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[10].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=5&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                //Adjustments
                link = (HyperLink)e.Row.Cells[11].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) != 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=20&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[12].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=20&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                //ACH
                link = (HyperLink)e.Row.Cells[13].Controls[0];
                link.NavigateUrl = DataLayer.Field2Int(link.Text.Replace(",", "")) != 0 ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=21&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;

                link = (HyperLink)e.Row.Cells[14].Controls[0];
                link.NavigateUrl = DataLayer.Field2Dec(link.Text.Replace("$", "").Replace(",", "")) != 0.00M ? Constants.m_BatchDepositURL + "IsDailyBreakDown=1&ct=21&dt=1&rd=" + HttpUtility.UrlEncode(Convert.ToDateTime(e.Row.Cells[0].Text).Date.ToString("MM/dd/yyyy")) + "&datetype=transDate" : string.Empty;
                link.ForeColor = link.NavigateUrl == string.Empty ? Constants.m_LinkNoData : Constants.m_LinkData;
                link.Enabled = link.NavigateUrl != string.Empty;


                //Total
                link = (HyperLink)e.Row.Cells[15].Controls[0];
                link.ForeColor = Constants.m_LinkNoData;
                link.Font.Underline = false;
                link.NavigateUrl = string.Empty;

                link = (HyperLink)e.Row.Cells[16].Controls[0];
                link.ForeColor = Constants.m_LinkNoData;
                link.Font.Underline = false;
                link.NavigateUrl = string.Empty;

                //Sum of the rows
                for (int j = 0, m = 1, n = 2; j < 8; j++)
                {
                    cntTotal[j] += Convert.ToInt32(((HyperLink)e.Row.Cells[m].Controls[0]).Text.Replace(",", ""));
                    amtTotal[j] += Convert.ToDecimal(((HyperLink)e.Row.Cells[n].Controls[0]).Text.Replace("(", "-").Replace(")", "").Replace("$", "").Replace(",", ""));
                    m = m + 2; n = n + 2;
                }

                for (int i = 2; i < this.ColumnCnt; i = i + 2)
                {
                    HyperLink link1 = ((HyperLink)e.Row.Cells[i].Controls[0]);
                    if (link1.Text.IndexOf('(') != -1)
                    {
                        link1.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        link1.ForeColor = System.Drawing.Color.Green;
                    }
                }

                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Total: ";

                for (int j = 0, m = 1, n = 2; j < 8; j++)
                {
                    e.Row.Cells[m].Text = cntTotal[j].ToString();
                    e.Row.Cells[n].Text = amtTotal[j].ToString("c");
                    m = m + 2; n = n + 2;
                }

                for (int i = 2; i < this.ColumnCnt; i = i + 2)
                {
                    if (e.Row.Cells[i].Text.IndexOf('(') != -1)
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        e.Row.Cells[i].ForeColor = System.Drawing.Color.Green;
                    }
                }

                break;

            default:

                break;
        }
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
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
            oTableCell.ColumnSpan = 2;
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
            oTableCell.ColumnSpan = 2;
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
            oTableCell.ColumnSpan = 2;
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
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add Debit
            oTableCell = new TableCell();
            oTableCell.Text = "Debit";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add Adjustments
            oTableCell = new TableCell();
            oTableCell.Text = "Adjustments";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            ////Add ACH
            oTableCell = new TableCell();
            oTableCell.Text = "ACH";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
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
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }

    protected void btnExportBatchDeposit_Click(object sender, EventArgs e)
    {
        string file = string.Empty;
        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link = (HyperLink)stack.Peek();
            string[] date = ddpRun.SelectedItem.Text.Split('/');
            DateTime FromDate = new DateTime(Convert.ToInt32(date[1]), Convert.ToInt32(date[0]), 1);
            DateTime ToDate = FromDate.AddMonths(1).AddDays(-1);
            file = "Daily Breakdown Summary from " + FromDate.ToShortDateString().Trim().Replace("/", "-") + " to " + ToDate.ToShortDateString().Trim().Replace("/", "-") + ".xls";
            LoadBreakdownSummary(ViewStateFromDate, ViewStateToDate);
            FormHandler.Export2Excel(file, grdBreakdownSummary);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;
        string[] date = ddpRun.SelectedItem.Text.Split('/');
        DateTime dt = new DateTime(Convert.ToInt32(date[1]), Convert.ToInt32(date[0]), 1);
        DateTime ft = dt.AddMonths(1).AddDays(-1);
        ViewStateFromDate = dt.ToShortDateString();
        ViewStateToDate = ft.ToShortDateString();
        LoadBreakdownSummary(dt.ToShortDateString(), ft.ToShortDateString());
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ddpRun.SelectedIndex = 0;
        pnlBatchSummary.Visible = false;
        pnlNoRecords.Visible = true;
        ViewStateFromDate = null;
        ViewStateToDate = null;
    }

    protected void ddpRun_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime dt = Convert.ToDateTime(ddpRun.SelectedItem.Text.Insert(ddpRun.SelectedItem.Text.IndexOf('/'), "/1"));
        LoadBreakdownSummary(dt.ToShortDateString(), dt.AddMonths(1).ToShortDateString());
    }

    //protected void btnPrint_Click(object sender, EventArgs e)
    //{
    //    FormHandler.ExportToPDF(grdBreakdownSummary, false, "Daily Breakdown Report");

    //    string finalhtml = "";

    //        try
    //        {

    //            string final_address_billing = "";
    //            string final_address_shipping = "";

    //            if (receiptConfiguration == null)
    //            {
    //                receiptConfiguration = GetDefaultReceiptConfiguration();
    //            }

    //            // construct our template dictionary
    //            Dictionary<string, string> di = new Dictionary<string, string>();
    //            di["phLogo"] = this.BuildImage(merchantApp, eRM);
    //            di["phHeader"] = this.BuildHeader(receiptConfiguration, merchantApp, eRM);
    //            di["phMerchantInfo"] = this.BuildAddressMerchant(merchantApp, eRM);
    //            di["phList"] = this.BuildBody(creditCardTransaction, merchantApp, eRM, ref final_address_billing, ref final_address_shipping);
    //            di["phBillingAddress"] = this.BuildAddressBilling(final_address_billing, eRM);
    //            di["phShippingAddress"] = this.BuildAddressShipping(final_address_shipping, eRM);
    //            di["phSignature"] = this.BuildSignature(receiptConfiguration, eRM);
    //            di["phFooter"] = this.BuildFooter(receiptConfiguration, eRM);

    //            // init our template object, and fill.
    //            CommonUtility.Template t = new Template();
    //            MPSEmailTemplate Template = null;
    //            switch (eRM)
    //            {
    //                case eReceiptMedium.StandardPaper:
    //                    Template = DataMPSEmailTemplate.Instance.GetTemplate("ReceiptConfigurationStandard");
    //                    break;

    //                case eReceiptMedium.ThermalPaper:
    //                    Template = DataMPSEmailTemplate.Instance.GetTemplate("ReceiptConfigurationThermal");
    //                    break;

    //                default:  // email
    //                    Template = DataMPSEmailTemplate.Instance.GetTemplate("ReceiptConfiguration");
    //                    break;
    //            }


    //            t.getTemplateAndFill_FromString(Template.Content, di, ref finalhtml);

    //        }
    //        catch (Exception ex)
    //        {
    //            string zid = "";

    //            if (merchantApp != null)
    //            {
    //                zid = merchantApp.ID;
    //            }

    //            CommonUtility.Email.SendEmail("Receipt Generation Error", "ZID: " + zid + " Message:" + ex.Message, "admin@merituspayment.com", "developers@merituspayment.com");
    //        }

    //        return finalhtml;
    //}

    //private string BuildImage()
    //{
    //    string path = String.Format("https://www.merituspayment.com/merchants/images/logo.jpg");

    //    if (path != string.Empty && File.Exists(path))      
    //    {            
    //            return string.Format("<span class='myimage'><img alt=\"logo\" width=\"140pt\" src=\"{0}\" /></span>", path);
    //    }

    //    return "";
    //}

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        FormHandler.ExportToPDFWithLogo(grdBreakdownSummary, false, "Daily Breakdown Report",-1,UserSessions.CurrentMerchant);        
    }

    #endregion

}