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

public partial class frmChargebackMonitor : frmBaseSearch
{

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageReport)this.Master).SetSideMenu = "Chargeback Monitor";

        if (!IsPostBack)
        {
            //Set the current page

            LoadDate();
            txtTarget.Text = "1.00";
            this.ViewStateFromDate = Request.QueryString["fd"];
            LoadBatchSummary(this.ViewStateFromDate, this.ViewStateMerchant);
        }
    }

    private void LoadBatchSummary(string fromDate, string SettlePlatformMid)
    {
        Hashtable prms = new Hashtable();
        pnlVisa.Visible = false;
        pnlMC.Visible = false;

        if (!(fromDate.Equals("0")))
        {
            if (!fromDate.Equals(DateTime.Today.ToShortDateString()))
            {

                Hashtable prms2 = new Hashtable();
                prms2.Add("@Date", fromDate);
                prms2.Add("@MID", SettlePlatformMid);                         

                DataSet ds1 = DataCCBatchDeposits.GetChargebackMonitorV2(prms2);

                grdV.DataSource = ds1.Tables[0];
                grdV.DataBind();
                pnlVisa.Visible = (grdV.Rows.Count > 0) ? true : false;

                grdM.DataSource = ds1.Tables[1];
                grdM.DataBind();
                pnlMC.Visible = (grdM.Rows.Count > 0) ? true : false;
            }
        }
    }

    protected void grdVisa_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                break;

            case DataControlRowType.DataRow:

                //forecastmaxcbcnt = forecastsalescnt*targetsalesratio
                //Average Additional Sales Needed Per Day = ((ForecastCBCnt/Convert(float,TargetRatioGoal)) - TransCnt)/Convert(float,DaysLeft)
                //Additional Sales Needed by Month End = (ForecastCBCnt/Convert(float,TargetRatioGoal)) - TransCnt

                break;
            case DataControlRowType.Footer:


                break;

            default:

                break;
        }
    }

    protected void btnExpExcelRetrievalsDay_Click(object sender, EventArgs e)
    {
        //string file = string.Empty;
        //file = "Visa Chargeback from " + this.ViewStateFromDate.Trim().Replace("/", "-") + ".xls";
        //FormHandler.Export2Excel(file, grdVisa);
    }

    protected void btnExp_Click(object sender, EventArgs e)
    {
        //string file = string.Empty;
        //file = "Mastercard Chargeback from " + this.ViewStateFromDate.Trim().Replace("/", "-") + ".xls";
        //FormHandler.Export2Excel(file, grdMC);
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

    private void LoadDate()
    {
        DateTime dt = DateTime.Today.AddDays(-1);

        int i = 1;
        ddpRun.Items.Clear();

        while (i < 13)
        {
            string month = dt.Month.ToString();
            string year = dt.Year.ToString();
            ddpRun.Items.Add(new ListItem(month + "/" + year, month + "/" + year));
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
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

        DateTime dt = Convert.ToDateTime(ddpRun.SelectedValue.Insert(ddpRun.SelectedValue.IndexOf('/') + 1, "1/"));
        this.ViewStateFromDate = dt.ToShortDateString();

        int day = DateTime.Today.Day;
        if ((dt.Year - DateTime.Today.Year < 0) || (dt.Month < DateTime.Today.Month))
            day = DateTime.DaysInMonth(dt.Year, dt.Month);

        lblText.Text = "The month of <b>" + ddpRun.SelectedItem.Text + "</b> is " +
           (Convert.ToDecimal(Convert.ToDecimal(day) * 100) / DateTime.DaysInMonth(dt.Year, dt.Month)).ToString("0.00")
                        + "% complete as of today, <b>" + DateTime.Today.ToShortDateString() + "</b>.<br/>Total Days in Selected Month <b>" +
                        DateTime.DaysInMonth(dt.Year, dt.Month) + "</b>.<br/>Days Left in Selected Month <b>" +
                        Convert.ToString(DateTime.DaysInMonth(dt.Year, dt.Month) - day) + "</b>.";


        lblText.Text = string.Format(@"<br />
                The month of <b>{0}</b> is {1}% complete as of today, <b>{2}</b>.<br/>
                Total Days in Selected Month <b>{3}</b>.<br/>
                Days Left in Selected Month <b>{4}</b>.<br />
                <br />
                "
            , ddpRun.SelectedItem.Text
            , (Convert.ToDecimal(Convert.ToDecimal(day) * 100) / DateTime.DaysInMonth(dt.Year, dt.Month)).ToString("0.00")
            , DateTime.Today.ToShortDateString()
            , DateTime.DaysInMonth(dt.Year, dt.Month)
            , Convert.ToString(DateTime.DaysInMonth(dt.Year, dt.Month) - day)
            );

        this.LoadBatchSummary(dt.ToShortDateString(), UserSessions.CurrentMerchant.SettlePlatformMid);

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ddpRun.SelectedIndex = 0;
        pnlVisa.Visible = false;
        pnlMC.Visible = false;

        lblText.Text = string.Empty;

        this.ViewStateFromDate = null;
        txtTarget.Text = "0.01";
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Current Month
            oTableCell = new TableCell();
            oTableCell.Text = "Current";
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

            //Add Forecast
            oTableCell = new TableCell();
            oTableCell.Text = "Forecast";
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

            //Add Monthend Goals
            oTableCell = new TableCell();
            oTableCell.Text = "Month End Goals";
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

    protected void grd1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Current Month
            oTableCell = new TableCell();
            oTableCell.Text = "Current";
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

            //Add Forecast
            oTableCell = new TableCell();
            oTableCell.Text = "Forecast";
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

            //Add Monthend Goals
            oTableCell = new TableCell();
            oTableCell.Text = "Projected Goals";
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

    protected void grdV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            double dTarget = Convert.ToDouble(txtTarget.Text.Trim('%'))/100;

            string[] arrDate = ddpRun.SelectedValue.Split(new char[] { '/' });

            DateTime dtD = DateTime.Parse(string.Format("{0}/1/{1}", arrDate[0], arrDate[1]));

            int total_days_in_month = dtD.AddMonths(1).AddDays(-1).Day;

            int current_day_in_month = 0;

            if (DateTime.Now.AddDays(DateTime.Now.Day * -1 + 1).ToShortDateString() == dtD.ToShortDateString())
            {
                // current month is selected.
                current_day_in_month = DateTime.Now.AddDays(-1).Day;
            }
            else
            {
                // past month
                current_day_in_month = total_days_in_month;
            }


            int VisaCurrentSales = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "VisaCurrentSales"), 0);
            int VisaCurrentCB = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "VisaCurrentCB"), 0);

            ///////////////// CB Ratio
            Label lbCBRatio = (Label)e.Row.FindControl("lblCBRatio");
            lbCBRatio.Text = GetTotalPercentageString(GetRatio(VisaCurrentCB, VisaCurrentSales));

            ///////////////// Month End Forecast: Sales Count
            Label lbMEFSalesCount = (Label)e.Row.FindControl("lblMEFSalesCount");
            double dMEFSalesCount = GetRatio((total_days_in_month * VisaCurrentSales), current_day_in_month);
            lbMEFSalesCount.Text = (Convert.ToInt32(dMEFSalesCount)).ToString("#,##0");

            ///////////////// Month End Forecast: CB Count
            Label lbMEFCBCount = (Label)e.Row.FindControl("lblMEFCBCount");
            double dMEFCBCount = GetRatio((total_days_in_month * VisaCurrentCB), current_day_in_month);
            lbMEFCBCount.Text = (Convert.ToInt32(dMEFCBCount)).ToString("#,##0");

            ///////////////// Month End Target (Ver. 1) Max CB Count: 
            Label lbMET1MaxCBCnt = (Label)e.Row.FindControl("lblMET1MaxCBCnt");
            lbMET1MaxCBCnt.Text = (Convert.ToInt32(dTarget * dMEFSalesCount)).ToString("#,##0");

            ///////////////// Month End Target (Ver. 1) CB Ratio: 
            Label lbMET1CBRatio = (Label)e.Row.FindControl("lblMET1CBRatio");
            lbMET1CBRatio.Text = (dTarget * 100).ToString("#0.00");

            ///////////////// Month End Target (Ver. 2) Min Sales Cnt: 
            Label lbMET2MinSalesCnt = (Label)e.Row.FindControl("lblMET2MinSalesCnt");
            lbMET2MinSalesCnt.Text = (Convert.ToInt32(dMEFCBCount / dTarget)).ToString("#,##0");

            ///////////////// Month End Target (Ver. 2) CB Ratio: 
            Label lbMET2CBRatio = (Label)e.Row.FindControl("lblMET2CBRatio");
            lbMET2CBRatio.Text = (dTarget * 100).ToString("#0.00");

        }


    }

    protected void grdV_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Current Month
            oTableCell = new TableCell();
            oTableCell.Text = "MTD";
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

            //Add Forecast
            oTableCell = new TableCell();
            oTableCell.Text = "Month End Forecast";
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

            //Add Monthend Goals
            oTableCell = new TableCell();
            oTableCell.Text = "Month End Target<br />(Ver 1)";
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


            oTableCell = new TableCell();
            oTableCell.Text = "Month End Target<br />(Ver 2)";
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

    protected void grdM_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add empty
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 2;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Current Month
            oTableCell = new TableCell();
            oTableCell.Text = "MTD";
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

            //Add Forecast
            oTableCell = new TableCell();
            oTableCell.Text = "Month End Forecast";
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

            //Add Monthend Goals
            oTableCell = new TableCell();
            oTableCell.Text = "Month End Target";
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


            oTableCell = new TableCell();
            oTableCell.Text = "Next Month End Target";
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

    protected void grdM_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            double dTarget = Convert.ToDouble(txtTarget.Text.Trim('%'))/100;

            string[] arrDate = ddpRun.SelectedValue.Split(new char[] { '/' });

            DateTime dtD = DateTime.Parse(string.Format("{0}/1/{1}", arrDate[0], arrDate[1]));

            int total_days_in_month = dtD.AddMonths(1).AddDays(-1).Day;

            int current_day_in_month = 0;

            if (DateTime.Now.AddDays(DateTime.Now.Day * -1 + 1).ToShortDateString() == dtD.ToShortDateString())
            {
                // current month is selected.
                current_day_in_month = DateTime.Now.Day;
            }
            else
            {
                // past month
                current_day_in_month = total_days_in_month;
            }

            int MCCurrentSales = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "MCCurrentSales"), 0);
            int MCCurrentCB = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "MCCurrentCB"), 0);
            int MCPriorSales = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "MCPriorSales"), 0);

            ///////////////// Prior Sales Count

            Label lbPriorSalesCount = (Label)e.Row.FindControl("lblPriorSalesCount");
            lbPriorSalesCount.Text = MCPriorSales.ToString("#,##0");

            ///////////////// CB Ratio
            Label lbCBRatio = (Label)e.Row.FindControl("lblCBRatio");
            lbCBRatio.Text = GetTotalPercentageString(GetRatio(MCCurrentCB, MCPriorSales));


            ///////////////// Month End Forecast: Sales Count
            Label lbMEFSalesCount = (Label)e.Row.FindControl("lblMEFSalesCount");
            double dMEFSalesCount = GetRatio((total_days_in_month * MCCurrentSales), current_day_in_month);
            lbMEFSalesCount.Text = (Convert.ToInt32(dMEFSalesCount)).ToString("#,##0");

            ///////////////// Month End Forecast: CB Count
            Label lbMEFCBCount = (Label)e.Row.FindControl("lblMEFCBCount");
            double dMEFCBCount = GetRatio((total_days_in_month * MCCurrentCB), current_day_in_month);
            lbMEFCBCount.Text = (Convert.ToInt32(dMEFCBCount)).ToString("#,##0");

            ///////////////// Month End Forecast: CB Ratio
            Label lbMEFCBRatio = (Label)e.Row.FindControl("lblMEFCBRatio");

            if (MCPriorSales == 0)
            {
                lbMEFCBRatio.Text = GetTotalPercentageString(0);
            }
            else
            {
                lbMEFCBRatio.Text = GetTotalPercentageString((dMEFCBCount / MCPriorSales) * 1);
            }

            ///////////////// Month End Target: Max CB Cnt
            Label lbMETMaxCBCnt = (Label)e.Row.FindControl("lblMETMaxCBCnt");
            lbMETMaxCBCnt.Text = (Convert.ToInt32(dTarget * MCPriorSales)).ToString("#,##0");

            ///////////////// Month End Target: Max CB Ratio
            Label lbMETCBRatio = (Label)e.Row.FindControl("lblMETCBRatio");
            lbMETCBRatio.Text = (dTarget * 100).ToString("#0.00");

            ///////////////// Next Month End Target: Max CB Cnt
            Label lbNextMETMaxCBCnt = (Label)e.Row.FindControl("lblNextMETMaxCBCnt");
            lbNextMETMaxCBCnt.Text = (Convert.ToInt32(dTarget * dMEFSalesCount)).ToString("#,##0");

            ///////////////// Next Month End Target: CB Ratio
            Label lbNextMETCBRatio = (Label)e.Row.FindControl("lblNextMETCBRatio");
            lbNextMETCBRatio.Text = (dTarget * 100).ToString("#0.00");


        }


    }

    private static double GetRatio(int sum, int total)
    {
        if (total > 0)
            return (((double)sum / total));
        else return 0;
    }

    private static string GetTotalPercentageString(double total)
    {
        return string.Format("{0:0.00%}", total);
    }
}
