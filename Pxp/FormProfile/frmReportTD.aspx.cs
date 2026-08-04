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

public partial class frmReportTD : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        grdACHSales.GridTitle = "ACH History";
        grdCCSales.GridTitle = "Credit Card History";

        grdACHSales.DataSourceSelectCountMethod = "GetACHTransactionsPagingRowCount";
        grdACHSales.DataSourceSelectMethod = "GetACHTransactionsPaging";

        grdCCSales.DataSourceSelectCountMethod = "GetCCTransactionsPagingRowCount";
        grdCCSales.DataSourceSelectMethod = "GetCCTransactionsPaging";

        grdCCSales.ToggleColumnDisplay("Admin");
        grdACHSales.ToggleColumnDisplay("Admin");

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);

            if (!FormHandler.CheckUserAccess(clientIp))
                Response.Redirect("~/frmLogin.aspx");

            DateTime today = DateTime.Today;

            SearchBeginDate.Text = today.ToString("MM/01/yyyy");
            SearchEndDate.Text = today.ToString("MM/dd/yyyy");

            SearchParameter sp = (SearchParameter)this.SearchParameters;
            if (sp != null)
            {
                ListHandler.ListFindItem(PaymentMethod, sp.PaymentMethod); 

                if (sp.PaymentMethod == "ACH")
                    LookupHandler.LoadACHStatus(StatusID, true, (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsInternal));
                else
                    LookupHandler.LoadCCStatus(StatusID, true);

                    //Added code by Ashessh for PXP-8911
                    LookupHandler.LoadResponseMessage(ResponseMessage, true);
            }

            if (this.PaymentMethod.SelectedIndex != -1)
                this.SetPanelPaymentType();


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
            ListHandler.SetListSelectedItemValues(TransTypeList, sp.TransTypeList);
        }

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            this.SetPanel();

            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            sp.TransTypeList = ListHandler.GetListSelectedItemValues(TransTypeList);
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

            if (AccountNoLastFour.Text != string.Empty)
                prms.Add("@AccountNoLastFour", AccountNoLastFour.Text);

            if (BusinessDBAName.Text != string.Empty)
                prms.Add("@MerchantName", BusinessDBAName.Text);

            if (MerchantID.Text != string.Empty)
                prms.Add("@MerchantID", MerchantID.Text);

            if (UserSessions.CurrentUser.IsCorporateAccount)
                prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);

            if (RecurID.Text != string.Empty)
                prms.Add("@RecurringPaymentID", RecurID.Text);

            prms.Add("@TransTypeList", ListHandler.GetListSelectedItemValues(TransTypeList));
            prms.Add("@CurrentUser", UserSessions.CurrentUser.UserName.ToUpper());

           

            switch (this.PaymentMethod.SelectedItem.Value)
            {
                case "ACH":
                    if (UserSessions.CurrentUser.IsAgent)
                    {
                        prms.Add("@AgentUID", UserSessions.CurrentUser.HookTableKeyUID);
                        prms.Add("@MerchantStatusUID", "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8"); //Active
                    }

                    if (NextProcessDate.Text != string.Empty)
                        prms.Add("@NextProcessDate", NextProcessDate.Text);

                    //prms.Add("@TransTypeList", "22,32,27,37,28,38");

                    this.LoadSales(prms);
                    //this.LoadCredits(prms);
                    break;

                case "CC":
                    if (UserSessions.CurrentUser.IsAgent)
                    {
                        prms.Add("@AgentUID", UserSessions.CurrentUser.HookTableKeyUID);
                        prms.Add("@StatusUID", "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8"); //Active
                        prms.Add("@GatewayAllowACH", 1);
                        prms.Add("@GatewayAllowCC", 1); //Active            
                    }

                    if (ClerkID.Text != string.Empty)
                        prms.Add("@ClerkID", ClerkID.Text);

                    //Added code by Ashessh for PXP-8911
                    if (ResponseMessage.SelectedIndex > 0)
                        prms.Add("@ResponseCode", ResponseMessage.SelectedItem.Value);

                    //prms.Add("@TransTypeList", "314,326,310,312");
                    prms.Add("@PageSize", 10);

                    this.LoadCCSales(prms);
                    //this.LoadCCCredits(prms);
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

        DateTime today = DateTime.Today;

        SearchBeginDate.Text = today.ToString("MM/01/yyyy");
        SearchEndDate.Text = today.ToString("MM/dd/yyyy");

        grdACHSales.ClearGrid();
        grdCCSales.ClearGrid();

        this.SetPanel();
        this.SetPanelPaymentType();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //validate search parameters
        if(ValidateSearch())
        {
            this.SearchParameters = new SearchParameter();
            this.Search(false);
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    private void SetPanel()
    {
        lblNextProcessDate.Visible = PaymentMethod.SelectedItem.Value == "ACH";
        NextProcessDate.Visible = PaymentMethod.SelectedItem.Value == "ACH";
        imgNextProcessDate.Visible = PaymentMethod.SelectedItem.Value == "ACH";

        lblClerkID.Visible = PaymentMethod.SelectedItem.Value == "CC";
        ClerkID.Visible = PaymentMethod.SelectedItem.Value == "CC";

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

    private void SetPanelPaymentType()
    {
        switch (this.PaymentMethod.SelectedItem.Value)
        {
            case "CC":
                LookupHandler.LoadCCStatus(StatusID, true);
                LookupHandler.LoadCCTransTypeIDs(TransTypeList);
                //Added code by Ashessh for PXP-8911
                LookupHandler.LoadResponseMessage(ResponseMessage, true);
                trResponseMsg.Visible = true;
                break;

            case "ACH":
                trResponseMsg.Visible = false;
                LookupHandler.LoadACHStatus(StatusID, true, (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsInternal));
                LookupHandler.LoadACHTransTypeIDs(TransTypeList);
                break;
        }
    }

    private bool ValidateSearch()
    {
        //check to see if user entered from and to date
        DateTime fromDate;
        DateTime toDate;

        if (!string.IsNullOrWhiteSpace(this.SearchBeginDate.Text) && DateTime.TryParse(SearchBeginDate.Text, out fromDate))
        {
            //a valid begin search date was provided, now check if the end date was specified correctly
            if(!DateTime.TryParse(this.SearchEndDate.Text, out toDate))
            {
                //invalid search end date was supplied or user did not enter end date
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = "End Date must be provided";

                return false;
            }

            //check to see if the date range is within 90 days
            TimeSpan ts = toDate.Subtract(fromDate);

            if(ts.Days > 90)
            {
                //if the diff is greater than 90 days, then we have an error
                this.lblNote.Style.Add("font-weight", "bold");
                return false;
            }

            //obviously the begin date can;t be later than the end date so we'll check for it
            if(fromDate.CompareTo(toDate) > 0)
            {
                //begin date is greater than end date
                this.DateRangeValidator.IsValid = false;
                this.DateRangeValidator.ErrorMessage = "The begin date cannot be greater than the end date";
                return false;
            }
        }

        return true;
    }

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.SetPanel();
        this.SetPanelPaymentType();
        this.Search(false);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
