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
public partial class MasterPageNews : System.Web.UI.MasterPage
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
        if (UserSessions.CurrentPrivateLabel != null)
        {
            imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentPrivateLabel.PLLogo;
            imgLogo.Visible = true;

            if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
            {
                imgLogo.Height = new Unit("63px");
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmSecuredACHPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmSecuredACHTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS.ToUpper())
            {
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmAmcardPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmAmcardTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_BLUEDOG.ToUpper())
            {
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmBlueDogPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmBlueDogTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_MCALLISTER.ToUpper())
            {
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmMcAllisterPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmMcAllisterTermsOfUse.aspx";
            }
        }

        Hashtable prms = new Hashtable();
        prms.Add("@PortalUID", UserSessions.PortalUID);
        prms.Add("@PageSize", 9999);
        prms.Add("@SortOrder", "NewsDate");
        prms.Add("@CurrentPage", 1);
        prms.Add("@SortDirection", 1);
        prms.Add("@OnlyShowActive", 1);

        IList<MeritusNews> list = DataMeritusNews.GetInstance().GetMeritusNews_Paging(prms);

        rptNewsItems.DataSource = list;
        rptNewsItems.DataBind();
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
