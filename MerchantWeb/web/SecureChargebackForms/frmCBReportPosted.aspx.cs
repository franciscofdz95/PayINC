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
using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.BusinessObjects;

public partial class web_SecureChargebackForms_frmCBReportPosted : frmBaseSearch
{
    private Hashtable vsTotals
    {
        get
        {
            if (ViewState["vsTotals"] != null)
                return (Hashtable)ViewState["vsTotals"];
            else
                return null;
        }
        set
        {
            ViewState["vsTotals"] = value;
        }
    }

    private string ViewStateStartDate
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
                ViewState["sd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["sd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["sd"] = value;
            }
        }
    }

    private string ViewStateEndDate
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
                ViewState["rd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)        
            }
            else
            {
                if (!DataLayer.IsDate(value))
                    ViewState["rd"] = DateTime.Now.AddDays(-1).Date.ToString();  // this is for invalid rd parameter (defaults to day - 1)
                else
                    ViewState["rd"] = value;
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Chargeback;
        this.Master.SetSideMenu = "Chargeback Posted Report";


        if (!Page.IsPostBack)
        {

            // dont worry, this is pulled from the session. it's not fetch from db every time.
            UserSessions.DiCBReasonCodes = LookupTableHandler.GetCBReasonCodesAll();

            this.ddlTimeFrame_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlTimeFrame_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool perform = false;
        switch (ddlDateRange.SelectedValue)
        {
            case "1":
                // last 30 days
                SearchBeginDate.Value = DateTime.Now.AddDays(-30);
                SearchEndDate.Value = DateTime.Now;

                break;

            case "2":
                // last 60 days
                SearchBeginDate.Value = DateTime.Now.AddDays(-60);
                SearchEndDate.Value = DateTime.Now;

                break;

            case "3":
                // last 90 days
                SearchBeginDate.Value = DateTime.Now.AddDays(-90);
                SearchEndDate.Value = DateTime.Now;
                break;

            case "4":
                // last month
                DateTime dtLastMonth = DateTime.Now.AddMonths(-1);
                SearchBeginDate.Value = new DateTime(dtLastMonth.Year, dtLastMonth.Month, 1);
                SearchEndDate.Value = new DateTime(dtLastMonth.Year, dtLastMonth.Month, DateTime.Now.AddDays(DateTime.Now.Day * -1).Day);
                break;

            case "5":
                // month to date
                SearchBeginDate.Value = DateTime.Now.AddDays((DateTime.Now.Day * -1) + 1);
                SearchEndDate.Value = DateTime.Now;
                break;

            case "6":
                // from beginning
                SearchBeginDate.Value = UserSessions.CurrentMerchant.DateCreated;
                SearchEndDate.Value = DateTime.Now;
                break;

        }


    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pnlReport.Visible = true;
        ViewStateEndDate = SearchEndDate.Value.ToString();
        ViewStateStartDate = SearchBeginDate.Value.ToString();

        this.Search(UserSessions.CurrentMerchant.SettlePlatformMid, ViewStateStartDate, ViewStateEndDate);


    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // pull our data
            DataRowView drv = (DataRowView)e.Row.DataItem;

            // set the card type text
            Label lbCardType = (Label)e.Row.FindControl("lblCardType");
            lbCardType.Text = this.CTCodeToString(CommonUtility.Util.if_i(drv["CardTypeID"], 0));

            // set up the reason code

            Label hy2 = (Label)e.Row.FindControl("hypReasonCode");

            if (hy2 != null)
            {
                string cbrc1 = CommonUtility.Util.if_s(drv["CBReasonCode"]);
                //Added by Amit for PXP-4649
                hy2.Text = cbrc1;
                Literal mylit2 = new Literal();
                mylit2.Text = cbrc1;
                hy2.Controls.Add(mylit2);

                if (!string.IsNullOrEmpty(cbrc1) && UserSessions.DiCBReasonCodes != null && UserSessions.DiCBReasonCodes.ContainsKey(cbrc1))
                {
                    Label myl2 = new Label();
                    myl2.Text = UserSessions.DiCBReasonCodes[cbrc1].description;
                    hy2.Controls.Add(myl2);
                }
            }
        }
        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            if (this.vsTotals != null && this.vsTotals.Count > 0)
            {
                Label lbType1CountTotals = (Label)e.Row.FindControl("lblType1CountTotals");
                Label lbType1AmountTotals = (Label)e.Row.FindControl("lblType1AmountTotals");
                Label lbType2CountTotals = (Label)e.Row.FindControl("lblType2CountTotals");
                Label lbType2AmountTotals = (Label)e.Row.FindControl("lblType2AmountTotals");
                Label lbType3CountTotals = (Label)e.Row.FindControl("lblType3CountTotals");
                Label lbType3AmountTotals = (Label)e.Row.FindControl("lblType3AmountTotals");

                lbType1CountTotals.Text = this.vsTotals["Type1CountTotals"].ToString();
                lbType1AmountTotals.Text = string.Format("{0:C}", this.vsTotals["Type1AmountTotals"]);
                lbType2CountTotals.Text = this.vsTotals["Type2CountTotals"].ToString();
                lbType2AmountTotals.Text = string.Format("{0:C}", this.vsTotals["Type2AmountTotals"]);
                lbType3CountTotals.Text = this.vsTotals["Type3CountTotals"].ToString();
                lbType3AmountTotals.Text = string.Format("{0:C}", this.vsTotals["Type3AmountTotals"]);
            }
        }
    }

    private string CTCodeToString(int CardTypeID)
    {
        switch (CardTypeID)
        {
            case 1:
                return "Visa";
            case 2:
                return "MC";
            case 3:
                return "Amex";
            case 4:
                return "Discover";
        }
        return "Unknown";
    }

    protected void Search(string merchant_id, string start_date, string end_date)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@MerchantID", merchant_id);
        prms.Add("@StartDate", start_date);
        prms.Add("@EndDate", end_date);


        DataSet ds = DataCBCase.GetReportChargebackPosted(prms);

        if (ds != null && ds.Tables.Count >= 2)
        {
            this.SetVsTotals(ds.Tables[1]);

            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        pnlRecords1.Visible = GridView1.Rows.Count > 0;
        pnlNoRecords.Visible = GridView1.Rows.Count == 0;

        ds = DataCBCase.GetReportChargebackPostedCardType(prms);

        if (ds != null && ds.Tables.Count >= 2)
        {
            this.SetVsTotals(ds.Tables[1]);

            GridView2.DataSource = ds.Tables[0];
            GridView2.DataBind();
        }

        pnlRecords.Visible = GridView2.Rows.Count > 0;
        pnlNoRecords1.Visible = GridView2.Rows.Count == 0;
    }

    protected void SetVsTotals(DataTable dt)
    {
        if (dt != null && dt.Rows.Count == 1)
        {
            Hashtable ht = new Hashtable();

            ht.Add("Type1CountTotals", dt.Rows[0]["Type1CountTotals"]);
            ht.Add("Type1AmountTotals", dt.Rows[0]["Type1AmountTotals"]);
            ht.Add("Type2CountTotals", dt.Rows[0]["Type2CountTotals"]);
            ht.Add("Type2AmountTotals", dt.Rows[0]["Type2AmountTotals"]);
            ht.Add("Type3CountTotals", dt.Rows[0]["Type3CountTotals"]);
            ht.Add("Type3AmountTotals", dt.Rows[0]["Type3AmountTotals"]);

            this.vsTotals = ht;
        }
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        GridView gv = (GridView)sender;

        int colspan = 0;

        if (gv.ID == "GridView1")
        {
            colspan = 2;
        }
        else if (gv.ID == "GridView2")
        {
            colspan = 1;
        }


        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = null;

            //Add empty
            oTableCell = new TableCell();
            oTableCell.Text = "";
            oTableCell.ColumnSpan = colspan;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //First Chargeback
            oTableCell = new TableCell();
            oTableCell.Text = "First Chargeback";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Reversal
            oTableCell = new TableCell();
            oTableCell.Text = "Reversal";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 4;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Pre Arb
            oTableCell = new TableCell();
            oTableCell.Text = "Pre Arbitration";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 4;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

        }
    }

    protected void btnExport1_Click(object sender, EventArgs e)
    {
        Export(sender, DropDownList1.SelectedValue.Trim().ToLower());
    }
    protected void btnExport2_Click(object sender, EventArgs e)
    {
        Export(sender, ddlSelectExportFormat.SelectedValue.Trim().ToLower());
    }

    protected void Export(object sender, string format)
    {
        string newtext = string.Empty;

        Button lnk = ((Button)sender);
        GridView grd = new GridView();

        if (lnk != null)
        {
            newtext = lnk.CommandName;
            grd = (lnk.CommandName == "By Card Type") ? GridView2 : GridView1;
        }

        string filename_prefix = string.Format("CB Posted Report_{0}_{1}_{2}", newtext,UserSessions.CurrentMerchant.ID.ToString(), CommonUtility.Util.GetDateTimeStamp());

        switch (format.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;
                FormHandler.Export2Xlsx(filename_prefix + ".xlsx", grd);
                this.IsExport = false;
                break;

            case "csv":

                this.IsExport = true;
                FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                this.IsExport = false;
                break;

            case "tab":

                this.IsExport = true;
                FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                this.IsExport = false;
                break;

            case "pdf":

                this.IsExport = true;
                FormHandler.ExportToPDF(grd, true, filename_prefix);
                this.IsExport = false;
                break;
        }
    }

}
