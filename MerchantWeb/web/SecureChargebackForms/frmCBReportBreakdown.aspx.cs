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

public partial class web_SecureChargebackForms_frmCBReportBreakdown : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            this.ddlTimeFrame_SelectedIndexChanged(null, null);
            this.btnFilter_Click(null, null);

        }
    }

    protected void cbFilterDates_CheckedChanged(object sender, EventArgs e)
    {
        Hashtable prmsV = new Hashtable();
        prmsV.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
        prmsV.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));
        WucCBBreakdownVisa.SetDataSource(prmsV);

        Hashtable prmsM = new Hashtable();
        prmsM.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
        prmsM.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));
        WucCBBreakdownMaster.SetDataSource(prmsM);

        Hashtable prmsD = new Hashtable();
        prmsD.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
        prmsD.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));
        WucCBBreakdownDiscover.SetDataSource(prmsD);
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        Hashtable prmsV = new Hashtable();
        prmsV.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
        prmsV.Add("@CardTypeID", 1); // 1 for visa
        prmsV.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
        prmsV.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));
        WucCBBreakdownVisa.SetDataSource(prmsV);

        Hashtable prmsM = new Hashtable();
        prmsM.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
        prmsM.Add("@CardTypeID", 2); // 2 for MC
        prmsM.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
        prmsM.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));
        WucCBBreakdownMaster.SetDataSource(prmsM);

        Hashtable prmsD = new Hashtable();
        prmsD.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
        prmsD.Add("@CardTypeID", 4); // 4 for D
        prmsD.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
        prmsD.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));
        WucCBBreakdownDiscover.SetDataSource(prmsD);
    }

    protected void ddlTimeFrame_SelectedIndexChanged(object sender, EventArgs e)
    {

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
}
