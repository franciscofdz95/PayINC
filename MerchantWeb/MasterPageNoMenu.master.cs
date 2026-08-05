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

public partial class MasterPageNoMenu : System.Web.UI.MasterPage
{
    public Enums.eTopMenu SetTopMenu
    {
        get { return TopMenu1.SetTopMenu; }
        set { TopMenu1.SetTopMenu = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            //if (Session["SelectAgent"] != null)
            //{
            //    Masterheader1.isUserVisible = true; 
            //}
        }
        //validate if user is active
        if (HttpContext.Current.Request != null 
            && !HttpContext.Current.Request.Url.Authority.ToString().Contains("frmNoAccess.aspx")
            && UserSessions.CurrentUser != null
            && !WebUtil.IsUserActive(UserSessions.CurrentUser.UserName, ePortals.MERCHANT))
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }
        else if (!WebUtil.ValidPwdChange(UserSessions.PasswordChangeConfig))
        {
            Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true");
        }
    }

    protected void lbtnLogOut_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        //FormsAuthentication.RedirectToLoginPage();
        Response.Redirect("~/frmLogin.aspx");
    }

    protected void ContentPlaceHolder1_Unload(object sender, EventArgs e)
    {
        //Session["SelectAgent"] = null;
    }
}
