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

public partial class frmSelectMerchant : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)

    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
            CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Response.Cache.SetCacheability(HttpCacheability.NoCache);

        grdMerchants.GridTitle = "Search Results";
        grdMerchants.DataSourceSelectCountMethod = "GetMerchantsPagingRowCount";
        grdMerchants.DataSourceSelectMethod = "GetMerchantsPaging";

        UserSessions.CurrentURL = Request.RawUrl;
        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            //if (!FormHandler.CheckUserAccess(Request.UserHostAddress))
            //{
            //    Response.Redirect("~/frmLogin.aspx");
            //}

            if (this.SearchParameters != null)
            {
                SearchParameter app = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(app, pnlSearch);
                this.Search(true);
            }
        }

        if (UserSessions.CurrentUser.LogonToken != null)
        {
            if (UserSessions.CurrentUser.LogonToken.MerchantAppUID != Guid.Empty)
            {
                grdMerchants.ForwardSingleSignOn(UserSessions.CurrentUser.LogonToken.MerchantAppUID.ToString(""));
            }
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter app;

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();

        //If procedure is called for the first time pass a dummy parameter to initial the grid

        if (BusinessDBAName.Text != string.Empty)
            prms.Add("@BusinessDBAName", BusinessDBAName.Text);

        if (BusinessLegalName.Text != string.Empty)
            prms.Add("@BusinessLegalName", BusinessLegalName.Text);


        if (BusinessContact.Text != string.Empty)
            prms.Add("@BusinessContact", BusinessContact.Text);

        if (BusinessPhone.Text != string.Empty)
            prms.Add("@BusinessPhone", BusinessPhone.Text);

        if (BusinessFax.Text != string.Empty)
            prms.Add("@BusinessFax", BusinessFax.Text);

        if (AchID.Text != string.Empty)
            prms.Add("@AchID", AchID.Text);

        if (SettlePlatformMid.Text != string.Empty)
            prms.Add("@SettlePlatformMid", SettlePlatformMid.Text);

        if (UserSessions.CurrentUser.IsAgent)
        {
            prms.Add("@AgentUIDSUB", UserSessions.CurrentUser.HookTableKeyUID);
            prms.Add("@StatusUID", "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8"); //Active
            prms.Add("@GatewayAllowACH", 1);
            prms.Add("@GatewayAllowCC", 1); //Active            
        }

        if (UserSessions.CurrentUser.IsInternal)
        {
            prms.Add("@InternalUserUID", UserSessions.CurrentUser.UID);
        }

        if (UserSessions.CurrentUser.IsCorporateAccount)
        {
            prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);
        }

        if (MerchantID.Text != string.Empty)
            prms.Add("@ID", MerchantID.Text);

        app = new SearchParameter();
        FormBinding.BindControlsToObject(app, pnlSearch);
        this.SearchParameters = app;

        grdMerchants.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        FormHandler.ClearAllControls(pnlSearch);
        grdMerchants.ClearGrid();
    }

    protected void btnSelect_Click(object sender, EventArgs e)
    {
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }
}
