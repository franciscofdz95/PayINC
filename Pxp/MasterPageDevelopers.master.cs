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
public partial class MasterPageDevelopers : System.Web.UI.MasterPage
{
    protected void Page_Init(object sender, EventArgs e)
    {
        LiteralControl lc1 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "scripts/Global.js"));
        LiteralControl lc2 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "js/jquery-3.7.1.min.js"));
        LiteralControl lc4 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "js/jquery-migrate-3.4.0.min.js"));
        LiteralControl lc3 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "jquerycssmenu.js"));

        ph.Controls.Add(lc1);
        ph.Controls.Add(lc2);
        ph.Controls.Add(lc4);
        ph.Controls.Add(lc3);

        if (UserSessions.CurrentPrivateLabel == null)
        {
            WebUtil.FillPrivateLabel();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //<meta http-equiv="refresh" content="1900; url=https://www.paymentxp.com" />
        lnkDevelopers.CssClass = "active";
        lblPageTitle.Text = this.Page.Title;
        lnkLogout.Visible = UserSessions.CurrentUser != null;
        lnkGetPassword.Visible = UserSessions.CurrentUser == null;

        if (UserSessions.CurrentUser != null)
        {
            lnkHome.Text = "Desktop";
        }
        else
        {
            lnkHome.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Login";
        }

        if (UserSessions.CurrentPrivateLabel != null)
        {
            imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentPrivateLabel.PLLogo;
            imgLogo.Visible = true;
            lnkTermofUse.NavigateUrl = UserSessions.CurrentPrivateLabel.TermofUse;
            lnkPrivacy.NavigateUrl = UserSessions.CurrentPrivateLabel.PrivatePolicy;

            if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
                imgLogo.Height = new Unit("63px");
        }

    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        FormsAuthentication.RedirectToLoginPage();
        Session.Abandon();
        //bool pl = UserSessions.CurrentMerchant.PLEnabled;
        //if (pl)
        //{
        //    Response.Redirect("~/frmLogin.aspx?PL=");
        //}
        //else
        //{
        //}



    }
    protected void lnkDesktop_Click(object sender, EventArgs e)
    {
        FormHandler.OpenPage2("Desktop");
    }
    protected void lnkHome_Click(object sender, EventArgs e)
    {
        if (lnkHome.Text == "Desktop")
            Response.Redirect("~/FormHome/frmDesktop.aspx");
        else
            Response.Redirect("~/frmLogin.aspx");
    }
}
