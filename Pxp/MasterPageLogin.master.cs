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
using PaymentXP.DataObjects;

public partial class MasterPageLogin : System.Web.UI.MasterPage
{
    protected void Page_Init(object sender, EventArgs e)
    {
        LiteralControl lc1 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "scripts/Global.js"));
        LiteralControl lc2 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "js/jquery-3.7.1.min.js"));
        LiteralControl lc4 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "js/jquery-migrate-3.4.0.min.js"));
        LiteralControl lc3 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "jquerycssmenu.js"));

        string css_template = string.Format("<link href='{0}{{0}}' type='text/css' rel='stylesheet' />", WebUtil.GetBaseUrl());

        ph.Controls.Add(new LiteralControl(string.Format(css_template, "css/normalize.css")));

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
        if (UserSessions.CurrentFooterMessage != null)
        {
            footerMessage.InnerText = String.Format(UserSessions.CurrentFooterMessage.FooterMessage, DateTime.Now.ToString("yyyy"));
        }
        if (UserSessions.CurrentPrivateLabel != null)
        {
            PrivateLabel PL = UserSessions.CurrentPrivateLabel;

            imgLogo.ImageUrl = "~/PrivateLabel/" + PL.PLLogo;
            imgLogo.Visible = true;

            if (PL.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
            {
                hypPrivacy.NavigateUrl = "~/NotLoggedIn/frmSecuredACHPrivacyPolicy.aspx";
                hypTerms.NavigateUrl = "~/NotLoggedIn/frmSecuredACHTermsOfUse.aspx";
            }
            else if (PL.UID.ToUpper() == PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS.ToUpper())
            {
                hypPrivacy.NavigateUrl = "~/NotLoggedIn/frmAmcardPrivacyPolicy.aspx";
                hypTerms.NavigateUrl = "~/NotLoggedIn/frmAmcardTermsOfUse.aspx";
            }
            else if (PL.UID.ToUpper() == PrivateLabel.PRIVATELABEL_BLUEDOG.ToUpper())
            {
                hypPrivacy.NavigateUrl = "~/NotLoggedIn/frmBlueDogPrivacyPolicy.aspx";
                hypTerms.NavigateUrl = "~/NotLoggedIn/frmBlueDogTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_MCALLISTER.ToUpper())
            {
                hypPrivacy.NavigateUrl = "~/NotLoggedIn/frmMcAllisterPrivacyPolicy.aspx";
                hypTerms.NavigateUrl = "~/NotLoggedIn/frmMcAllisterTermsOfUse.aspx";
            }

        }

        if (!this.IsPostBack && CommonUtility.Util.if_s(Request.QueryString["timeout"]) == "1")
            WucMessage1.AddMessageError("For security reasons, you have been logged out due to inactivity. Please log in again.");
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
