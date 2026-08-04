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
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;

public partial class MasterPageAlerts : System.Web.UI.MasterPage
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

        lblPageTitle.Text = this.Page.Title;
        lnkLogout.Visible = UserSessions.CurrentUser != null;
        lnkGetPassword.Visible = UserSessions.CurrentUser == null;

        if (UserSessions.CurrentPrivateLabel != null)
        {
            imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentPrivateLabel.PLLogo;
            imgLogo.Visible = true;

            if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
                imgLogo.Height = new Unit("63px");
        }

    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        //bool pl = UserSessions.CurrentMerchant.PLEnabled;

        Session.Clear();
        FormsAuthentication.SignOut();
        FormsAuthentication.RedirectToLoginPage();
        Session.Abandon();
        //if (pl)
        //{
        //    Response.Redirect("~/frmLogin.aspx?PL=");
        //}
        //else
        //{
        //    FormsAuthentication.RedirectToLoginPage();
        //}

    }
    protected void lnkDesktop_Click(object sender, EventArgs e)
    {
        FormHandler.OpenPage2("Desktop");
    }
}
