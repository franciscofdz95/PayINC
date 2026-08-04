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

public partial class frmReportRL : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        grdACHSales.GridTitle = "ACH Returned History";

        grdACHSales.ToggleColumnDisplay("Admin");

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);

            if (!FormHandler.CheckUserAccess(clientIp))
            {
                Response.Redirect("~/frmLogin.aspx");
            }

            LookupHandler.LoadReturnReasons(ReasonCode, true);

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

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);
            prms.Add("@TransTypeList", "21,31,26,36");
            prms.Add("@CurrentUser", UserSessions.CurrentUser.UserName.ToUpper());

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

            if (BusinessDBAName.Text != string.Empty)
                prms.Add("@MerchantName", BusinessDBAName.Text);

            if (Amount.Text != string.Empty)
                if (Amount.Text == "0")
                    Amount.Text = string.Empty;
                else
                    prms.Add("@Amount", Convert.ToDecimal(Amount.Text));

            if (ReturnType.SelectedIndex > 0)
                prms.Add("@ReturnType", ReturnType.SelectedItem.Value);

            if (ReasonCode.SelectedIndex > 0)
                prms.Add("@ReasonDesc", ReasonCode.SelectedItem.Value);

            if (UserSessions.CurrentUser.IsAgent)
            {
                prms.Add("@AgentUID", UserSessions.CurrentUser.HookTableKeyUID);
                prms.Add("@MerchantStatusUID", "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8"); //Active
            }

            if (UserSessions.CurrentUser.IsCorporateAccount)
                prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);

            if (MerchantID.Text != string.Empty)
                prms.Add("@MerchantID", MerchantID.Text);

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

        //Hashtable prms2 = (Hashtable)prms.Clone();
        //prms2["@TransTypeList"] = "22,32";
        //grdACHCredit.SetDataSource(prms2, Convert.ToInt32(10));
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
