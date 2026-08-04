using System;
using System.Collections.Generic;
using System.Collections;
using System.Web.Security;
using System.Web.UI;
using CommonUtility;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class frmChangePassword : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblError.Visible = false;

        if (!this.IsPostBack)
        {
            //DM-7343 Nisha Magnani
            RegularExpressionValidator1.ValidationExpression = ConstantFacade.PasswordRegex;
            RegularExpressionValidator1.ErrorMessage = ConstantFacade.PasswordErrorMessage;
        }
    }

    protected void btnChange_Click(object sender, EventArgs e)
    {
        UserFacade facade = new UserFacade();

        int result = 0;

        result = facade.ChangePassword(UserSessions.CurrentUser.UID, txtOldPassword.Text, txtNewPassword.Text);

        if (result > 0)
        {
            lblError.Text = string.Empty;
            FormHandler.DisplayMessage(this.Page.ClientScript, "Password changed successfully");

            var user = this.GetUser(UserSessions.CurrentUser.UserName);
            if (user.IsMFAEnabled && PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED && !string.IsNullOrEmpty(user.OktaUserID))
            {
                facade.UpdateCloseUserDeviceSession(UserSessions.CurrentUser.UserID, UserSessions.CurrentUser.UID);
                ActivateOktaUser(user);
            }

            //After change password for the first time we need the user to go through 2FA  so we are redirecting to Login.
            CommonUtility.WebUtil.Logout();
            Response.Redirect("~/frmLogin.aspx");
        }
        else
        {
            lblError.Text = Validation.ResetPasswordMessage(result);
            lblError.Visible = true;
        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {                
        if (UserSessions.CurrentUser.PwdChangeDays <= 0)
        {
            CommonUtility.WebUtil.Logout();
            Response.Redirect("~/frmLogin.aspx");
        }
        else
        {
            string url = string.Empty;
            if (Request["PostBackURL"].ToString().Contains("/frmLogin.aspx"))
            {
                CommonUtility.WebUtil.Logout();
                Response.Redirect("/frmLogin.aspx");
            }
            else if (Request.QueryString["PostBackURL"] == null)
                url = string.Empty;
            else
            {
                url = "~/frmError.aspx";

                if (Session["frmChangePassword_PostbackURL"] != null)
                {
                    string SessionValue = Server.UrlDecode(Session["frmChangePassword_PostbackURL"].ToString());
                    string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                    if (SessionValue == QSValue)
                        url = Request.QueryString["PostBackURL"].ToString();
                }
            }

            if (!url.Equals(string.Empty))
                Response.Redirect(url);
        }
    }

    private void ActivateOktaUser(PaymentXP.BusinessObjects.User user)
    {
        try
        {
            var oktaUser = (Paysafe.TwoFactorAuth.Client.User.Instance.GetUser(user.OktaUserID, UserSessions.PortalUID));
            if (oktaUser.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_STAGED))
            {
                bool isResponse = Paysafe.TwoFactorAuth.Client.User.Instance.ActiveUser(oktaUser.Id, UserSessions.PortalUID);
                if (isResponse)
                {
                    user.OktaUserID = oktaUser.Id;
                    user.IsMFAActive = true;
                    UserFacade facade = new UserFacade();
                    facade.UpdateUser(user);
                }
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    private PaymentXP.BusinessObjects.User GetUser(string username)
    {
        Hashtable prms = new Hashtable();
        DataUser data = DataAccess.DataUserDao;
        prms.Add("@UserName", username);
        IList<PaymentXP.BusinessObjects.User> liUser = data.GetUsers(prms);
        return (liUser.Count == 1) ? liUser[0] : null;
    }
}
