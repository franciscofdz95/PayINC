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
using System.Globalization;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmBatchSummary : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetActiveMenu(WebEnums.eMenu.R_BatchSummary);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
            LookupHandler.LoadPaymentMethods(PaymentMethod);
        }

        grdBatches.GridTitle = "Search Results";

        grdBatches.ViewButton.Visible = true;

        if (PaymentMethod.SelectedItem.Value == "CC")
        {
            grdBatches.DataSourceSelectMethod = "GetCCBatchesPaging";
            grdBatches.DataSourceSelectCountMethod = "GetCCBatchesPagingRowCount";

        }
        else if (PaymentMethod.SelectedItem.Value == "PayPal")
        {
            grdBatches.DataSourceSelectMethod = "GetPayPalBatchesPaging";
            grdBatches.DataSourceSelectCountMethod = "GetPayPalBatchesPagingRowCount";
        }
        else
        {
            grdBatches.DataSourceSelectMethod = "GetAchBatchesPaging";
            grdBatches.DataSourceSelectCountMethod = "GetAchBatchesPagingRowCount";
        }

        grdBatches.PostBackURL = "~/FormReports/frmBatchSummary.aspx";


        this.Form.DefaultButton = this.btnSearch.UniqueID;
        if (!this.IsPostBack)
        {

            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

            if (Request["BeginDate"] != null && Request["EndDate"] != null)
            {
                this.SearchParameters = new SearchParameter();
                SearchBeginDate.Text = Convert.ToDateTime(Request["BeginDate"]).ToShortDateString();
                SearchEndDate.Text = Convert.ToDateTime(Request["EndDate"]).ToShortDateString();
                this.Search(false);
            }
            else
            {
                this.SearchParameters = null;
                this.Search(true);
            }

        }
    }

    private void ShowOpenBatch()
    {
        WucOpenCCBatch1.Visible = false;
        WucOpenACHBatch1.Visible = false;
        switch (PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                WucOpenCCBatch1.Visible = true;
                break;
            case "PayPal":
                break;
            default:
                WucOpenACHBatch1.Visible = true;
                break;
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);

            if (PaymentMethod.SelectedItem.Value == "CC")
            {
                grdBatches.DataSourceSelectMethod = "GetCCBatchesPaging";
                grdBatches.DataSourceSelectCountMethod = "GetCCBatchesPagingRowCount";

            }
            else if (PaymentMethod.SelectedItem.Value == "PayPal")
            {
                grdBatches.DataSourceSelectMethod = "GetPayPalBatchesPaging";
                grdBatches.DataSourceSelectCountMethod = "GetPayPalBatchesPagingRowCount";
            }
            else
            {
                grdBatches.DataSourceSelectMethod = "GetAchBatchesPaging";
                grdBatches.DataSourceSelectCountMethod = "GetAchBatchesPagingRowCount";
            }
        }

        //hash table is use to store parameters which will be passed to the stored procedure

        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {

            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            grdBatches.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
        }

        ShowOpenBatch();

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return;
        }

        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;
        grdBatches.ClearGrid();
        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
