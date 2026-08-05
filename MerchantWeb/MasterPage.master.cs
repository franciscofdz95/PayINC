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

using Infragistics.WebUI.WebDataInput;
using PaymentXP.BusinessObjects;

public partial class MasterPage : frmBaseMaster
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
    public ucontrol_TopMenu TopMenu
    {
        get { return TopMenu1; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //validate if user is active
        if (UserSessions.CurrentUser != null && !WebUtil.IsUserActive(UserSessions.CurrentUser.UserName, ePortals.MERCHANT))
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }
        else if (!WebUtil.ValidPwdChange(UserSessions.PasswordChangeConfig))
        {
            Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true");
        }
        Page.Header.DataBind();

        if (UserSessions.CurrentPrivateLabel != null)
        {
            FormHandler.HideOrDisablePrivateLabelControlInsight(this.Page);
        }
    }
}
