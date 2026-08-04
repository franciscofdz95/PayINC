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

public partial class frmPresetHistory : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetActiveMenu(WebEnums.eMenu.AP_PresetHistory);

        if (!UserSessions.CurrentMerchant.GatewayAllowACH)
            Response.Redirect("~/frmErrorNoAccess.aspx");

        grdACHSales.GridTitle = "ACH Sales History";
        grdACHCredit.GridTitle = "ACH Credits History";

        grdACHSales.DataSourceSelectCountMethod = "GetACHTransactionsPagingRowCount";
        grdACHSales.DataSourceSelectMethod = "GetACHTransactionsPaging";
        grdACHCredit.DataSourceSelectCountMethod = "GetACHTransactionsPagingRowCount";
        grdACHCredit.DataSourceSelectMethod = "GetACHTransactionsPaging";

        if (!this.IsPostBack)
        {
            DateTime dt = Convert.ToDateTime(DateTime.Today.ToString("MM/01/yyyy"));
            SearchBeginDate.Text = dt.ToShortDateString();
            SearchEndDate.Text = dt.AddMonths(1).AddDays(-1).ToShortDateString();

            this.SetPanel();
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

            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);
            prms.Add("@TransTypeList", "27,37,28,38");

            //Save search fields in session variable
            if (TransID.Text != string.Empty)
                if (TransID.Text == "0")
                    TransID.Text = string.Empty;
                else
                    prms.Add("@TransID", Convert.ToInt64(TransID.Text));

            if (AccountNumber.Text != string.Empty)
                prms.Add("@AccountNo", AccountNumber.Text);

            if (AccountName.Text != string.Empty)
                prms.Add("@AccountName", AccountName.Text);

            if (ReferenceNumber.Text != string.Empty)
                prms.Add("@RefID", ReferenceNumber.Text);

            if (Amount.Text != string.Empty)
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));

            if (StatusID.SelectedIndex > 0)
                prms.Add("@StatusID", StatusID.SelectedItem.Value);

            if (AccountNoLastFour.Text != string.Empty)
                prms.Add("@AccountNoLastFour", AccountNoLastFour.Text);

            if (CustomerID.Text.Trim() != string.Empty)
                prms.Add("@CustomerID", CustomerID.Text);

            if (CustomerName.Text.Trim() != string.Empty)
                prms.Add("@CustomerName", CustomerName.Text);

            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            this.LoadSales(prms);
            this.LoadCredits(prms);
        }
    }

    private void LoadSales(Hashtable prms)
    {
        grdACHSales.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void LoadCredits(Hashtable prms)
    {
        Hashtable prms2 = (Hashtable)prms.Clone();
        prms2["@TransTypeList"] = "22,32";
        grdACHCredit.SetDataSource(prms2, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;
        DateTime dt = Convert.ToDateTime(DateTime.Today.ToString("MM/01/yyyy"));
        SearchBeginDate.Text = dt.ToShortDateString();
        SearchEndDate.Text = dt.AddMonths(1).AddDays(-1).ToShortDateString();

        grdACHSales.ClearGrid();
        grdACHCredit.ClearGrid();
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
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
