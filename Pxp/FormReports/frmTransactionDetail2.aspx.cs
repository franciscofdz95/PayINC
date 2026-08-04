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

public partial class frmTransactionDetail2 : frmBaseSearch 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            LookupHandler.LoadPaymentMethods(PaymentMethod);
            string type = string.Empty;

            if (Request["Type"] != null)
            {
                type = Request["Type"].ToString();
                ListHandler.ListFindItem(PaymentMethod, type);

                //override save parameter
                SearchParameter prms = new SearchParameter();
                prms.SearchBeginDate = Request["StartDate"].ToString();
                prms.SearchEndDate = Request["EndDate"].ToString();
                prms.PaymentMethod = type;
                this.SearchParameters = prms;                    
            }
            else
            {
                DateTime dt = Convert.ToDateTime(DateTime.Today.ToString("MM/01/yyyy"));
                SearchBeginDate.Text = dt.ToShortDateString();
                SearchEndDate.Text = DateTime.Today.ToShortDateString();
            }

            SearchParameter sp = (SearchParameter)this.SearchParameters;
            if (sp == null)
            {
                if (this.PaymentMethod.SelectedIndex != -1)
                    this.SetPanelStatus();
            }
            else
            {
                if (sp.PaymentMethod == "ACH")
                    LookupHandler.LoadACHStatus(StatusID, true, (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn));
                else
                    LookupHandler.LoadCCStatus(StatusID, true);
            }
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
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);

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

            if (Amount.Text != string.Empty)
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));

            if (StatusID.SelectedIndex > 0)
                prms.Add("@StatusID", StatusID.SelectedItem.Value);

            switch (this.PaymentMethod.SelectedItem.Value)
            {
                case "ACH":
                    if (!(string.IsNullOrEmpty(NextProcessDate.Text)))
                        prms.Add("@NextProcessDate", NextProcessDate.Text);
                    prms.Add("@TransTypeList", "27,37,28,38");

                    this.LoadSales(prms);                    
                    this.LoadCredits(prms);
                    break;

                case "CC":
                    prms.Add("@TransTypeList", "310,312");
                    prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
                    prms.Add("@PageSize", 10);
                    
                    this.LoadCCSales(prms);
                    break;
            }
        }
    }

    private void LoadSales(Hashtable prms)
    {
        grd.SetDataSource(prms,10);
    }

    private void LoadCredits(Hashtable prms)
    {
        prms["@TransTypeList"] = "22,32";
        grd.SetDataSource(prms, 10);    
    }

    private void LoadCCSales(Hashtable prms)
    {
        grd.GridTitle = "Credit Card Sales History";
        grd.SetDataSource(prms, 10);
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        DateTime dt = Convert.ToDateTime(DateTime.Today.ToString("MM/01/yyyy"));
        SearchBeginDate.Text = dt.ToShortDateString();
        SearchEndDate.Text = dt.AddMonths(1).AddDays(-1).ToShortDateString();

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
                lblNextProcessDate.Visible = false;
                NextProcessDate.Visible = false;
                MultiView1.SetActiveView(vwCC);
                break;

            case "ACH":
                lblNextProcessDate.Visible = true;
                NextProcessDate.Visible = true;
                MultiView1.SetActiveView(vwACH);
                break;
        }
    }

    private void SetPanelStatus()
    {
        switch (this.PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                LookupHandler.LoadCCStatus(StatusID, true);
                break;

            case "ACH":
                LookupHandler.LoadACHStatus(StatusID, true, (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn));
                break;
        }
    }

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.SetPanel();
        this.SetPanelStatus();
        this.Search(false);
    }
}
