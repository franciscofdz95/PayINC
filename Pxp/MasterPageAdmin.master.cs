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

public partial class MasterPageAdmin : frmBaseMaster
{
    protected void Page_Init(object sender, EventArgs e)
    {
        string url = string.Empty;
        if (!WebUtil.ValidPwdChange(UserSessions.PasswordChangeConfig, out url))
            Response.Redirect(url);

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

        if (UserSessions.CurrentMerchant != null)
        {
            HyperLink1.NavigateUrl = "~/FormHome/frmDesktop.aspx";
        }
        else
        {
            HyperLink1.NavigateUrl = "~/FormProfile/frmSelectMerchant.aspx";
        }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        //<meta http-equiv="refresh" content="1900; url=https://www.paymentxp.com" />
        lblPageTitle.Text = this.Page.Title;

		if(UserSessions.CurrentMerchant != null)
			divTestMode.Visible = UserSessions.CurrentMerchant.GatewayModeUID.ToUpper() == "28956535-8AA8-41BC-A4C6-E5442FCAA63A";

        //cphHeader.Controls.Add(lc1);
        //cphHeader.Controls.Add(lc2);
        ////cphHeader.Controls.Add(lc3);

        //if (UserSessions.CurrentMerchant == null)
        //{
        //    pnlMenu.Enabled = false;
        //}
        //else
        //{
        //    pnlMenu.Enabled = true;


        //    if (UserSessions.CurrentMerchant.PLEnabled)
        //    {
        //        imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentMerchant.PLLogo;
        //        imgLogo.Height = new Unit("63px");
        //    }


        //    string title = "Welcome! " + UserSessions.CurrentMerchant.BusinessDBAName  + "  |  ";
        //    title += "ZID: " + UserSessions.CurrentMerchant.ID + "&nbsp;&nbsp;";
        //    lblTitle.Text = title;


        //    //string title = "ZID: " + UserSessions.CurrentMerchant.ID + "<br>";
        //    //title += "<strong>" + UserSessions.CurrentMerchant.BusinessDBAName + "</strong><br>";
        //    //title += UserSessions.CurrentMerchant.BusinessAddress + ", " + UserSessions.CurrentMerchant.BusinessCity + ", " + UserSessions.CurrentMerchant.BusinessState + UserSessions.CurrentMerchant.BusinessZip + "<br>";
        //    //title += UserSessions.CurrentMerchant.BusinessDBAPhone;
        //    //lblTitle.Text = title;


        //    lnkSelectMerchant.Visible = !(UserSessions.CurrentUser.IsMerchant && !UserSessions.CurrentUser.IsCorporateAccount);

            
        //}

        if (UserSessions.CurrentPrivateLabel != null)
        {
            imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentPrivateLabel.PLLogo;
            imgLogo.Visible = true;

            if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
                imgLogo.Height = new Unit("63px");
        }

        lnkAddUserCorporate.Visible = UserSessions.CurrentUser.IsCorporateAccount;

    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        //bool pl = false;
        
        //if (UserSessions.CurrentMerchant != null)
        //    pl = UserSessions.CurrentMerchant.PLEnabled;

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
