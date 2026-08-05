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

public partial class web_SecureChargebackForms_frmChargebackResults : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Chargeback;
        this.Master.SetSideMenu = "Case Results";

        this.PreRender += new EventHandler(web_SecureChargebackForms_frmChargebackResults_PreRender);
    }

    protected void web_SecureChargebackForms_frmChargebackResults_PreRender(object sender, EventArgs e)
    {
        lblWon.Text = string.Format("({0})", WucCBQueueWon.GetTotals);
        lblLost.Text = string.Format("({0})", WucCBQueueLost.GetTotals);
        lblAccepted.Text = string.Format("({0})", WucCBQueueAccepted.GetTotals);
        lblRetrievalResolved.Text = string.Format("({0})", WucCBQueueRetrievalResolved.GetTotals);
        lblChargebackIssued.Text = string.Format("({0})", WucCBQueueChargebackIssued.GetTotals);
        lblRetrievalsAccepted.Text = string.Format("({0})", WucCBRetrievalsAccepted.GetTotals);
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        if (ValidateSearch()) //DM-3800 Emanuel
        {
            Hashtable prms = new Hashtable();

            prms.Add("@FromDate", Convert.ToDateTime(SearchBeginDate.Value));
            prms.Add("@ToDate", Convert.ToDateTime(SearchEndDate.Value));

            prms.Add("@DateSearchBy", "ReportDate");

            WucCBQueueWon.SetDataSource(prms);
            WucCBQueueLost.SetDataSource(prms);
            WucCBQueueAccepted.SetDataSource(prms);
            WucCBQueueRetrievalResolved.SetDataSource(prms);
            WucCBQueueChargebackIssued.SetDataSource(prms);
            WucCBRetrievalsAccepted.SetDataSource(prms);

        }
    }

    private bool ValidateSearch()
    {
        //check to see if user entered from date
        DateTime fromDate;
        DateTime toDate;

        if (!string.IsNullOrWhiteSpace(this.SearchBeginDate.Value.ToString()) && DateTime.TryParse(SearchBeginDate.Value.ToString(), out fromDate))
        {
            //a valid begin search date was provided, now check if the end date was specified correctly
            if (!DateTime.TryParse(this.SearchEndDate.Text, out toDate))
            {
                //invalid search end date was supplied or user did not enter end date
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = "End Date must be provided";

                return false;
            }

            //check to see if the date range is within 90 days
            TimeSpan ts = toDate.Subtract(fromDate);

            if (ts.Days > 90)
            {
                //if the diff is greater than 90 days, then we have an error
                this.lblNote.Style.Add("font-weight", "bold");

                return false;
            }

            //obviously the begin date can;t be later than the end date so we'll check for it
            if (fromDate.CompareTo(toDate) > 0)
            {
                //begin date is greater than end date
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = "The begin date cannot be greater than the end date";
                return false;
            }
        }

        return true;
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
        }

    }
}
