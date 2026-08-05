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
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using MerchantStatus = PaymentXP.BusinessObjects.Constants;

public partial class frmSelectMerchant : frmBaseSearch
{
    override protected void OnInit(EventArgs e)
    {
        base.OnInit(e);
        grdMerchants.DropdownSelectionChange += new wucMerchants.DropdownSelectionChangeHandler(grdMerchants_DropdownSelectionChange);
    }

    void grdMerchants_DropdownSelectionChange(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        grdMerchants.GridTitle = "Search Results";

        grdMerchants.DataSourceSelectCountMethod = "GetMerchantsPagingRowCount";
        grdMerchants.DataSourceSelectMethod = "GetMerchantsPaging";

        UserSessions.CurrentURL = Request.RawUrl;
        this.Form.DefaultButton = this.btnSearch.UniqueID;


        //user.OfficeAccess = DataUser.GetInstance().GetUserOfficeAccess(user.UserID);

        if (!this.IsPostBack)
        {
            if (!FormHandler.CheckUserAccess(CommonUtility.WebUtil.GetTrueClientIP(this.Request)))
            {
                Session.Clear();
                FormsAuthentication.SignOut();
                //FormsAuthentication.RedirectToLoginPage();
                Response.Redirect("~/frmLogin.aspx");
            }

            if (this.SearchParameters != null)
            {
                SearchParameter app = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(app, pnlSearch);
                this.Search(true);
            }
            else if (UserSessions.CurrentUser.IsCorporateAccount)
                this.Search(true);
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
            prms.Add("@BusinessPhone", BusinessPhone.Text);//CommonUtility.Util.GetNumbersFromString(BusinessPhone.Text));

        if (BusinessDBAPhone.Text != string.Empty)
            prms.Add("@BusinessDBAPhone", BusinessDBAPhone.Text);//CommonUtility.Util.GetNumbersFromString(BusinessDBAPhone.Text));

        if (BusinessFax.Text != string.Empty)
            prms.Add("@BusinessFax", BusinessFax.Text);

        if (UserSessions.CurrentUser.IsAgent)
        {
            prms.Add("@AgentUIDSub", UserSessions.CurrentUser.HookTableKeyUID);


            //eluxa 2013.01.23: applies to agent searches for merchant and allows the agent to see
            //if the merchant has access to merchant web
            prms.Add("@AgentSearch", true);

            string allowedMerchantStatus = string.Join(",",MerchantStatus.QUEUESTATUS_MS_ACTIVE, MerchantStatus.QUEUESTATUS_MS_CANCELLATION, 
                MerchantStatus.QUEUESTATUS_MS_INACTIVE);

            prms.Add("@StatusUIDList", allowedMerchantStatus);
        }

        if (UserSessions.CurrentUser.IsCorporateAccount)
            prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);

        if (UserSessions.CurrentUser.IsInternal)
            prms.Add("@InternalUserUID", UserSessions.CurrentUser.UID);

        if (MerchantID.Text != string.Empty)
            prms.Add("@ID", MerchantID.Text);

        if (AchID.Text != string.Empty)
            prms.Add("@AchID", AchID.Text);

        if (SettlePlatformMid.Text != string.Empty)
            prms.Add("@SettlePlatformMid", SettlePlatformMid.Text);

        List<int> officelist = new List<int>();
        foreach (Office objOffice in UserSessions.CurrentUser.OfficeAccess)
        {
            officelist.Add(objOffice.OfficeID);
        }
        if (officelist.Find((x => x.Equals((int)CommonUtility.Util.Offices.LosAngeles))) != 0)
        {
            prms["@officeID"] = string.Join(",", officelist);
        }


        if (prms.Count > 0)
        {
            app = new SearchParameter();
            FormBinding.BindControlsToObject(app, pnlSearch);
            this.SearchParameters = app;
            grdMerchants.SetDataSource(prms, grdMerchants.PageSize);
        }
        else
        {
            grdMerchants.ClearGrid();
        }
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

    protected void lblLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        FormsAuthentication.RedirectToLoginPage();
    }
}
