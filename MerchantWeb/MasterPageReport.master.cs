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
using PaymentXP.Facade;
using CommonUtility;

public partial class MasterPageReport : System.Web.UI.MasterPage
{

    public Enums.eTopMenu SetTopMenu
    {
        get { return TopMenu1.SetTopMenu; }
        set { TopMenu1.SetTopMenu = value; }
    }

    public string SetSideMenu
    {
        get { return SideMenu1.SetSideMenu; }
        set { SideMenu1.SetSideMenu = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if (UserSessions.CurrentUser != null && !WebUtil.IsUserActive(UserSessions.CurrentUser.UserName, ePortals.MERCHANT))
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }
        if (HttpContext.Current.UrlContains("SecureAdvancedReportForms") && !UserFacade.ShowAdvancedReporting(UserSessions.CurrentUser, UserSessions.CurrentMerchant, ePortals.MERCHANT))
        {
            Response.Redirect("~/frmNoAccess.aspx");
        }
    }
}