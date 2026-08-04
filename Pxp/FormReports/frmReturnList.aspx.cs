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
using System.Linq;

public partial class frmReturnList : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //((HyperLink)this.Master.FindControl("lnkReturnList")).CssClass = "active";

        this.Master.SetActiveMenu(WebEnums.eMenu.R_ACHReturnList );
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        grdACHSales.GridTitle = "ACH Returned History";

        grdACHSales.PostBackURL = "~/FormReports/frmReturnList.aspx";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            if (!UserSessions.CurrentMerchant.GatewayAllowACH)
                Response.Redirect("~/frmErrorNoAccess.aspx");

            LookupHandler.LoadReturnReasons(ReasonCode, true);

            if (Request["Type"] != null)
            {
                //override save parameter
                SearchParameter prms = new SearchParameter();
                prms.SearchBeginDate = Request["StartDate"].ToString();
                prms.SearchEndDate = Request["EndDate"].ToString();
                this.SearchParameters = prms;
            }
            else
            {
                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            }
            this.Search(true);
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
        }

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);
            prms.Add("@TransTypeList", "21,31,26,36");

            //Save search fields in session variable
            if (TransID.Text != string.Empty)
                if (TransID.Text == "0")
                    TransID.Text = string.Empty;
                else
                    prms.Add("@TransID", Convert.ToInt64(TransID.Text));

            if (CustomerID.Text.Trim() != string.Empty)
                prms.Add("@CustomerID", CustomerID.Text);

            if (CustomerName.Text.Trim() != string.Empty)
                prms.Add("@CustomerName", CustomerName.Text);

            if (AccountNumber.Text != string.Empty)
                prms.Add("@AccountNo", AccountNumber.Text);

            if (AccountName.Text != string.Empty)
                prms.Add("@AccountName", AccountName.Text);

            if (ReferenceNumber.Text != string.Empty)
                prms.Add("@RefID", ReferenceNumber.Text);

            if (AccountNoLastFour.Text != string.Empty)
                prms.Add("@AccountNoLastFour", AccountNoLastFour.Text);

            if (Amount.Text != string.Empty)
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));

            if (ReturnType.SelectedIndex > 0)
                prms.Add("@ReturnType", ReturnType.SelectedItem.Value);

            if (ReasonCode.SelectedIndex > 0)
                prms.Add("@ReasonDesc", ReasonCode.SelectedItem.Value);

            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
            MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(prms["@MerchantID"].ToString()) || mm.ModifiedZID.Equals(prms["@MerchantID"].ToString())).FirstOrDefault();
            if (CurrentMID != null)
            {
                prms.Add("@OldAchID", CurrentMID.OldAchID);
                prms.Add("@NewAchID", CurrentMID.NewAchID);
                prms.Add("@NewZID", CurrentMID.ModifiedZID);
                prms.Add("@OldZID", CurrentMID.OriginalZID);
                prms.Add("@isMIDMigration", 1);
            }
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            this.LoadSales(prms);
            //this.LoadCredits(prms);
        }
    }

    private void LoadSales(Hashtable prms)
    {
        grdACHSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));

    }

    //private void LoadCredits(Hashtable prms)
    //{
    //    Hashtable prms2 = (Hashtable)prms.Clone();
    //    prms2["@TransTypeList"] = "21,31";
    //    grdACHCredit.SetDataSource(prms2, Convert.ToInt32(10));
    //}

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

    private void DoVoid(string tranid)
    {
        try
        {
            AchTransactionFacade facade = new AchTransactionFacade();
            facade.VoidTransaction(Convert.ToInt64(tranid));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

        grdACHSales.ClearGrid();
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
