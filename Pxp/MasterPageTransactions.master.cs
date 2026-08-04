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
using PaymentXP.Facade;

public partial class MasterPageTransactions : frmBaseMaster
{

    bool reader_flag = false;

    public bool PinPadFlag = false;

    public void SetActiveMenu(WebEnums.eMenu eM)
    {

        WucMainMenu1.SetActiveMenu(eM);
    }

    public void DrawMenu()
    {
        WucMainMenu1.DrawMenu();
    }

    public Panel pnlMenu
    {
        get { return WucMainMenu1.pnlMenu; }
        set { WucMainMenu1.pnlMenu = value; }
    }


    //public Panel MenuPanel
    //{
    //    get { return pnlMenu; }
    //}

    public bool ReaderFlag
    {
        set
        {
            reader_flag = value;

        }
        get
        {
            return reader_flag;
        }
    }

    public string MYSCRIPTS = "";

    protected void Page_Init(object sender, EventArgs e)
    {
        string url = string.Empty;
        if (!WebUtil.ValidPwdChange(UserSessions.PasswordChangeConfig, out url))
            Response.Redirect(url);

        if (Session["lnkMenu1"] == null)
            Session["lnkMenu1"] = "EXPAND";

        string script_template = string.Format("<script type='text/javascript' src='{0}{{0}}'></script>", WebUtil.GetBaseUrl());
        string css_template = string.Format("<link href='{0}{{0}}' type='text/css' rel='stylesheet' />", WebUtil.GetBaseUrl());

        // TODO: this is always a good idea, but it breaks too many things. add when you have time.
        //ph.Controls.Add(new LiteralControl(string.Format(css_template, "css/normalize.css")));
        //ph.Controls.Add(new LiteralControl(string.Format(css_template, "css/reset.css")));

        //ph.Controls.Add(new LiteralControl(string.Format(css_template, "css/bootstrap.css")));


        ph.Controls.Add(new LiteralControl(string.Format(script_template, "scripts/Global.js")));
         //PXP-12078 start by Sanidhya Kumar
        ph.Controls.Add(new LiteralControl(string.Format(script_template, "js/jquery-3.7.1.min.js")));
        ph.Controls.Add(new LiteralControl(string.Format(script_template, "js/jquery-migrate-3.4.0.min.js")));
        // PXP-12078 End by Sanidhya Kumar
        ph.Controls.Add(new LiteralControl(string.Format(script_template, "jquerycssmenu.js")));
        ph.Controls.Add(new LiteralControl(string.Format(script_template, "scripts/jquery.cookie.js")));
        ph.Controls.Add(new LiteralControl(string.Format(script_template, "scripts/jquery.toggle_heading.js")));

        // turn of the swiper code unless it's explicity turned off my page.
        this.ReaderFlag = false;

        // we always include these libraries if the swiper is turned on.
        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.VTCardSwiper)
        {
            ph.Controls.Add(new LiteralControl(string.Format(script_template, "scripts/events.js")));
            ph.Controls.Add(new LiteralControl(string.Format(script_template, "scripts/CCParser.js")));
        }


        if (UserSessions.CurrentPrivateLabel == null)
        {
            WebUtil.FillPrivateLabel();
        }

        //if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.LevelDataSettings == null)
        //{
        //    LevelDataFields objLevelDataFields = DataAccess.DataMerchantAppDao.GetMerchantLevelSettings(UserSessions.CurrentMerchant.ID);
        //    UserSessions.CurrentMerchant.LevelDataSettings = objLevelDataFields;
        //}
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        lblPageTitle.Text = this.Page.Title;

        if (UserSessions.CurrentMerchant != null)
        {
            divTestMode.Visible = UserSessions.CurrentMerchant.GatewayModeUID.ToUpper() == "28956535-8AA8-41BC-A4C6-E5442FCAA63A";
        }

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

        if (UserSessions.CurrentMerchant != null)
        {
            lnkSelectMerchant.Visible = !(UserSessions.CurrentUser.IsMerchant && !UserSessions.CurrentUser.IsCorporateAccount);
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

