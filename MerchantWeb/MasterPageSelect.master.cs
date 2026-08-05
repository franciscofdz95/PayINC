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

using PaymentXP.BusinessObjects;
using System.Collections.Generic;
using PaymentXP.DataObjects;

public partial class MasterPageSelect : System.Web.UI.MasterPage
{

    public string SetSideMenu
    {
        get { return SideMenu2.SetSideMenu; }
        set { SideMenu2.SetSideMenu = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (UserSessions.CurrentUser.IsCorporateAccount)
        {
            SideMenu2.Visible = UserSessions.CurrentUser.IsCorporateAccount;
            SideMenu2.ShowReports = true;
            SideMenu2.ShowLinks = true;
            SideMenu2.ShowMerchants = true;
        }
        else if (UserSessions.CurrentUser.IsInternal)
        {
            SideMenu2.ShowMerchants = true;
        }

        this.HandleChargebackVisibility();
       
        if (!this.IsPostBack)
        {

        }
        if (UserSessions.CurrentPrivateLabel != null)
        {
            FormHandler.HideOrDisablePrivateLabelControlInsight(this.Page);
        }
    }

    protected void lbtnLogOut_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        Response.Redirect("~/frmLogin.aspx");
    }

    private void HandleChargebackVisibility()
    {
        // chargeback admin menu should only be shown to internal users!! it is not an admin feature for our merchants

        if (UserSessions.CurrentUser.IsInternal == true
                && CommonUtility.Util.if_b(ConfigurationManager.AppSettings["EnableAdminCBMS"], false))
        {
            SideMenu2.ShowChargeback = true;
        }
        else
        {
            SideMenu2.ShowChargeback = false;
        }
    }

    public List<string> GetMIDList()
    {
        List<string> liMID = new List<string>();

        if (UserSessions.CurrentUser != null
                && UserSessions.CurrentUser.IsCorporateAccount
                && !string.IsNullOrEmpty(UserSessions.CurrentUser.HookTableKeyUID))
        {

            Hashtable ht = new Hashtable();

            ht.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);
            ht.Add("@CurrentPage", 1);
            ht.Add("@SortOrder", "BusinessDBAName");
            ht.Add("@PageSize", 10);
            ht.Add("@SortDirection", 1);

            DataSet ds = DataMerchantAppPaging.GetMerchantAppsPaging(ht);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                liMID = new List<string>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string mid = CommonUtility.Util.if_s(dr["SettlePlatformMID"]);

                    if (!string.IsNullOrEmpty(mid))
                    {
                        //liMID.Add("'" + mid + "'");
                        liMID.Add(mid);
                    }
                }
            }

        }

        return liMID;
    }

}
