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
using PaymentXP.Facade;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;

public partial class ucontrol_wucLogin : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            if (UserSessions.CurrentUser != null)
            {
                pnlLogin.Visible = false;
                title.Text = " " + UserSessions.CurrentUser.UserName + " !!!";

                if (UserSessions.CurrentMerchant == null)
                {
                    Response.Redirect("~/web/SecureHomeForms/frmSelectMerchant.aspx");
                }
                else
                {
                    Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
                }


            }
            else
                pnlLogin.Visible = true;

            //txtLoginID.Text = "stol";
            //txtPassword.TextMode = TextBoxMode.SingleLine;
            //txtPassword.Text = "Password@2";

            txtLoginID.Text = "10309";
            txtPassword.TextMode = TextBoxMode.SingleLine;
            txtPassword.Text = "Password@2";

            txtLoginID.Text = "12763";
            txtPassword.TextMode = TextBoxMode.SingleLine;
            txtPassword.Text = "World702";


            txtLoginID.Text = "11367";
            txtPassword.TextMode = TextBoxMode.SingleLine;
            txtPassword.Text = "Minhdai1";

            

            //txtLoginID.Text = "10979";
            //txtPassword.TextMode = TextBoxMode.SingleLine;
            //txtPassword.Text = "Password@3";

        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        login(txtLoginID.Text, txtPassword.Text);
    }

    protected void FormDataCheck(object source, ServerValidateEventArgs args)
    {
        UserFacade facade = new UserFacade();
        User user = facade.GetUserLogin(txtLoginID.Text, txtPassword.Text, UserSessions.PortalUID, CommonUtility.WebUtil.GetTrueClientIP(this.Request));
        if (user == null)
            args.IsValid = false;
        else
            UserSessions.CurrentUser = user;
    }

    public void login(string LoginID, string Password)
    {
        if (Page.IsValid)
        {
            Session["LoginID"] = LoginID;
            Session["Password"] = Password;

            if (UserSessions.CurrentUser != null)
            {
                User user = UserSessions.CurrentUser;
                FormsAuthentication.SetAuthCookie(LoginID, false);

                if (user.IsMerchant) // Figure out if user is a merchant
                {
                    DataMerchantApp merchantdao = DataAccess.DataMerchantAppDao;
                    MerchantApp app = merchantdao.GetMerchantApp(user.HookTableKeyUID);
                    UserSessions.CurrentMerchant = app;

                    // pull merchant services.
                    //DataMerchantServices dataMS = new DataMerchantServices();
                    //Hashtable prms = new Hashtable();
                    //prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
                    //UserSessions.CurrentMerchantServices = (List<MerchantServices>)dataMS.GetMerchantServices(prms);

                }

                if (user.PwdChangeDays > 0 && user.PwdChangeDays < 11)
                {
                    Response.Redirect("~/web/SecureAdminForms/frmChangePasswordNotification.aspx?Days=" + user.PwdChangeDays.ToString());
                }
                else if (user.PwdChangeDays <= 0)
                {
                    Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true");
                }
                else
                {
                    if (UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount)
                    {
                        Response.Redirect("~/Web/SecureHomeForms/frmSelectMerchant.aspx");
                    }
                    else
                    {
                        string redir = "~/web/SecureHomeForms/frmHome.aspx";

                        if (CommonUtility.Util.if_s(Request.QueryString["ReturnUrl"]) != "")
                        {
                            // this prevents and infinite loop from happening.
                            if (!Request.QueryString["ReturnUrl"].Contains("frmSelectMerchant"))
                            {
                                // only redirect if it is ticket related.
                                if (Request.QueryString["ReturnUrl"].Contains("SecureTicketForms"))
                                {
                                    redir = Request.QueryString["ReturnUrl"];
                                }
                            }
                        }

                        Response.Redirect(redir);
                    }
                }
            }
        }
    }
}
