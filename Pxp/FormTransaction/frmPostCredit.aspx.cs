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

public partial class frmPostCredit : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //((HyperLink)this.Master.FindControl("lnkCredit")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.VT_PostCredit);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        grdACHSales.GridTitle = "ACH Sales History";
        grdCCSales.GridTitle = "Credit Card Sales History";

        grdACHSales.DataSourceSelectCountMethod = "GetACHTransVoidCreditPagingRowCount";
        grdACHSales.DataSourceSelectMethod = "GetACHTransVoidCreditPaging";


        grdCCSales.DataSourceSelectCountMethod = "GetCCTransVoidCreditPagingRowCount";
        grdCCSales.DataSourceSelectMethod = "GetCCTransVoidCreditPaging";

        grdACHSales.PostBackURL = "~/FormTransaction/frmPostCredit.aspx";
        grdCCSales.PostBackURL = "~/FormTransaction/frmPostCredit.aspx";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            LookupHandler.LoadPaymentMethods(PaymentMethod);

            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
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

        this.SetPanel();

        //hash table is use to store parameters which will be passed to the stored procedure
        if (this.SearchParameters != null)
        {
            Hashtable prms = new Hashtable();

            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);

            if (TransID.Text != string.Empty)
            {
                if (TransID.Text == "0")
                    TransID.Text = string.Empty;
                else
                    prms.Add("@TransID", Convert.ToInt64(TransID.Text));
            }

            if (AccountNumber.Text != string.Empty)
                prms.Add("@AccountNo", AccountNumber.Text);

            if (AccountName.Text != string.Empty)
                prms.Add("@AccountName", AccountName.Text);

            if (ReferenceNumber.Text != string.Empty)
                prms.Add("@RefID", ReferenceNumber.Text);

            if (AccountNoLastFour.Text != string.Empty)
                prms.Add("@AccountNoLastFour", AccountNoLastFour.Text);

            if (CustomerID.Text.Trim() != string.Empty)
                prms.Add("@CustomerID", CustomerID.Text);

            if (CustomerName.Text.Trim() != string.Empty)
                prms.Add("@CustomerName", CustomerName.Text);

            if (Amount.Text != string.Empty)
            {
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));
            }

            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            switch (this.PaymentMethod.SelectedItem.Value)
            {
                case "ACH":
                    prms.Add("@TransTypeList", "27,37");
                    prms.Add("@StatusID", 4); //Closed

                    //Save search fields in session variable
                    this.LoadSales(prms);
                    break;

                case "CC":
                    prms.Add("@TransTypeList", "310,312,331");
                    prms.Add("@StatusID", Convert.ToInt16(0));
                    prms.Add("@Action", "C");

                    this.LoadCCSales(prms);
                    break;
                case "PayPal":
                    prms.Add("@TransTypeList", "410,412");
                    prms.Add("@StatusID", Convert.ToInt16(0));
                    prms.Add("@Action", "C");

                    this.LoadCCSales(prms);
                    break;
            }
        }
    }

    private void LoadSales(Hashtable prms)
    {
        grdACHSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void LoadCCSales(Hashtable prms)
    {
        grdCCSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;
        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

        grdACHSales.ClearGrid();
        grdCCSales.ClearGrid();
        this.SetPanel();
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

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    private void SetPanel()
    {
        switch (this.PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                MultiView1.SetActiveView(vwCC);
                break;

            case "ACH":
                MultiView1.SetActiveView(vwACH);
                break;
        }
    }

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.SetPanel();
        this.Search(false);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
