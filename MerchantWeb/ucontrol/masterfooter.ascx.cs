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

public partial class masterfooter : System.Web.UI.UserControl
{
    public bool isFooter
    {
        get { if (ViewState["isFooter"] == null) return false; else return Convert.ToBoolean(ViewState["isFooter"]); }
        set { ViewState["isFooter"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        pnlfooter.Visible = isFooter;

        if (UserSessions.CurrentPrivateLabel != null)
        {
            lblCopy.Text = UserSessions.CurrentPrivateLabel.PLFooter;
            lnkTermofUse.NavigateUrl = "~/" + UserSessions.CurrentPrivateLabel.TermofUse;
            lnkPrivacy.NavigateUrl = "~/" + UserSessions.CurrentPrivateLabel.PrivatePolicy;
        }
        else
        {
            lnkTermofUse.NavigateUrl = "~/TermofUse.htm";
            if (UserSessions.CurrentFooterMessage != null)
            {
                lblCopy.Text = String.Format("&copy;" + UserSessions.CurrentFooterMessage.FooterMessage, DateTime.Now.ToString("yyyy"));
            }
        }
    }

    protected void lbtnLogOut_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        Response.Redirect("~/frmLogin.aspx");
    }

}
