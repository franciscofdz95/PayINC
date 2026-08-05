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
using PaymentXP.BusinessObjects;
using System.Text;
using System.Collections.Generic;

public partial class web_SecureChargebackForms_frmCBReportSummaryUniversal : frmBaseSearch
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
        this.Master.SetSideMenu = "Chargeback Code Summary";

        if (!Page.IsPostBack)
        {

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

            HyperLink hy2 = (HyperLink)e.Row.FindControl("hypUniversalDescription");

            string old_text = hy2.Text;

            if (UserSessions.DiCBUniversal == null)
            {
                UserSessions.DiCBUniversal = LookupTableHandler.GetCBUniversal();
            }

            if (old_text == "")
            {
                hy2.Text = "Uncategorized";
            }
            else if (UserSessions.DiCBUniversal.ContainsKey(old_text))
            {
                Literal mylit2 = new Literal();
                mylit2.Text = old_text;
                hy2.Controls.Add(mylit2);

                Label myl2 = new Label();
                myl2.Text = this.FormatCBUniversal(UserSessions.DiCBUniversal[old_text]);

                hy2.Controls.Add(myl2);
            }

        }
        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            if (this.vsTotals != null && this.vsTotals.Count > 0)
            {
                Label lbCountTotals = (Label)e.Row.FindControl("lblCountTotals");
                Label lbAmountTotals = (Label)e.Row.FindControl("lblAmountTotals");
                Label lbPerCountTotals = (Label)e.Row.FindControl("lblPerCountTotals");
                Label lbPerAmountTotals = (Label)e.Row.FindControl("lblPerAmountTotals");

                lbCountTotals.Text = this.vsTotals["TotalCount"].ToString();
                lbAmountTotals.Text = string.Format("{0:C}", this.vsTotals["TotalAmount"]);
                lbPerAmountTotals.Text = string.Format("{0:0.00%}", this.vsTotals["TotalPerAmount"]);
                lbPerCountTotals.Text = string.Format("{0:0.00%}", this.vsTotals["TotalPerCount"]);
            }
        }
    }

    private string FormatCBUniversal(List<CBReasonCodes> li)
    {
        string ret = "";

        if (li != null)
        {
            StringBuilder sb = new StringBuilder();

            foreach (CBReasonCodes cb in li)
            {
                sb.Append(string.Format("<li>{0} - {1}</li>", cb.id, cb.description));
            }

            ret = "<ul>" + sb.ToString() + "</ul>";
        }

        return ret;
    }

    private string CTCodeToString(int CardTypeID)
    {
        switch (CardTypeID)
        {
            case 1:
                return "Visa";
            case 2:
                return "Mastercard";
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


        DataSet ds = DataCBCase.GetReportChargebackSummaryUniversal(prms);

        if (ds != null && ds.Tables.Count >= 2)
        {
            this.SetVsTotals(ds.Tables[1]);

            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        pnlReport.Visible = GridView1.Rows.Count > 0;
        pnlNoRecords.Visible = GridView1.Rows.Count == 0;
    }

    protected void SetVsTotals(DataTable dt)
    {
        if (dt != null && dt.Rows.Count == 1)
        {
            Hashtable ht = new Hashtable();

            ht.Add("TotalCount", dt.Rows[0]["TotalCount"]);
            ht.Add("TotalAmount", dt.Rows[0]["TotalAmount"]);
            ht.Add("TotalPerCount", dt.Rows[0]["TotalPerCount"]);
            ht.Add("TotalPerAmount", dt.Rows[0]["TotalPerAmount"]);

            this.vsTotals = ht;
        }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)ddlSelectExportFormat;
        string filename_prefix = string.Format("CB Posted Report_{0}_{1}", UserSessions.CurrentMerchant.ID.ToString(), CommonUtility.Util.GetDateTimeStamp());

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":

                this.IsExport = true;
                FormHandler.Export2Xlsx(filename_prefix + ".xlsx", GridView1);
                this.IsExport = false;
                break;

            case "csv":

                this.IsExport = true;
                FormHandler.Export2CSV(filename_prefix + ".csv", GridView1);
                this.IsExport = false;
                break;

            case "tab":

                this.IsExport = true;
                FormHandler.Export2Tab(filename_prefix + ".txt", GridView1);
                this.IsExport = false;
                break;

            case "pdf":

                this.IsExport = true;
                //FormHandler.ExportToPDF(GridView1, true, filename_prefix, this.column_hide_after_inclusive);
                FormHandler.ExportToPDF(GridView1, true, filename_prefix);
                this.IsExport = false;
                break;
        }
    }

}
