using CommonUtility;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System;
using System.Collections.Generic;
using System.Collections;
using System.Web.Security;

public partial class frmChangePassword : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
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

        int Rows = facade.ChangePassword (UserSessions.CurrentUser.UID,txtOldPassword.Text, txtNewPassword.Text);

        if (Rows > 0)
        {
            lblError.Text = string.Empty;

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

        // Do not allow users after the password expiry to have a session active.
        // This condition is for merchants who are not in  MS Active, MS Conducted welcome call, MS - Scheduled welcome call
        else if (Rows == -88)
        {
            lblError.Text = "Invalid ID or password.  Please try again.";
            lblError.Visible = true;
            Session.Clear();
            FormsAuthentication.SignOut();
        }
        else
        {
            lblError.Text = Validation.ResetPasswordMessage(Rows);
            lblError.Visible = true;

            // We should not allow users who gave invalid password and the password was already expired.
            //Signout that user as any body can login and hack after a password is expired.
            if (UserSessions.CurrentUser.PwdChangeDays <= 0)
            {
                Session.Clear();
                FormsAuthentication.SignOut();
            }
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
            if(Request["PostBackURL"].ToString().Contains("/frmLogin.aspx"))
                CommonUtility.WebUtil.Logout();

            Response.Redirect(Request["PostBackURL"].ToString());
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
