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

public partial class MasterPageTicket : System.Web.UI.MasterPage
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
        if (!WebUtil.ValidPwdChange(UserSessions.PasswordChangeConfig))
        {
            Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true");
        }
    }
}
