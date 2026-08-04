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

public partial class frmReportBS : frmBaseSearch 
{ 
    protected void Page_Load(object sender, EventArgs e)
    {
        grdBatches.GridTitle = "Search Results";
        grdBatches.ToggleColumnDisplay("Admin");
        grdBatches.PostBackURL = "~/FormProfile/frmReportBS.aspx";

        if (PaymentMethod.SelectedItem.Value == "CC")
        {
            grdBatches.DataSourceSelectMethod = "GetCCBatchesPaging";
            grdBatches.DataSourceSelectCountMethod = "GetCCBatchesPagingRowCount";

        }
        else
        {
            grdBatches.DataSourceSelectMethod = "GetAchBatchesPaging";
            grdBatches.DataSourceSelectCountMethod = "GetAchBatchesPagingRowCount";
        }

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);

            if (!FormHandler.CheckUserAccess(clientIp))
            {
                Response.Redirect("~/frmLogin.aspx");
            }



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
            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;
            
            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);
            prms.Add("@CurrentUser", UserSessions.CurrentUser.UserName.ToUpper());

            if (MerchantID.Text != string.Empty)
                prms.Add("@MerchantID", MerchantID.Text);

            if (BusinessDBAName.Text != string.Empty)
                prms.Add("@MerchantName", BusinessDBAName.Text);

            if (UserSessions.CurrentUser.IsCorporateAccount)
                prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);


            if (UserSessions.CurrentUser.IsAgent)
            {
                prms.Add("@AgentUID", UserSessions.CurrentUser.HookTableKeyUID);
                prms.Add("@MerchantStatusUID", "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8"); //Active
            }

            grdBatches.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
        }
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

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
