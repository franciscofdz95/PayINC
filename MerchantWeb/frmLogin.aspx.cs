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
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;
using System.Web.UI.DataVisualization.Charting;
using CommonUtility;
using Okta.Sdk.Model;

public partial class frmLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName);

        if (!this.IsPostBack)
        {
            string OktaError = HttpContext.Current.Request.QueryString["Error"];

            if (!string.IsNullOrEmpty(OktaError))
                this.Page.Validators.Add(new CustomValidator()
                {
                    ErrorMessage = OktaError,
                    IsValid = false
                });

            if (Request.Cookies.AllKeys.Contains("okta") && Request.Cookies.AllKeys.Contains(FormsAuthentication.FormsCookieName))
            {
                var isValidOktaLogin = IsValidOktaLogin();

                if (isValidOktaLogin)
                {
                    RedirectToLoginUser();
                    return;
                }
            }

            if (Request.QueryString["relogin"] != null && Request.QueryString["relogin"] == "false")
                Logout();
        }
        TrySingleSignOn();
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        // Niranjan: PXP-2956 User account should be locked after 6 failed attempts.
        FormDataCheck();   
        login(txtLoginID.Text, txtPassword.Text);        
    }

    protected void FormDataCheck()
    {
        UserFacade facade = new UserFacade();

        //Access based on permission enabled for login to Merchant Web Portal instead of merchant account status
        // Niranjan: PXP-2956 User account should be locked after 6 failed attempts.
        PaymentXP.BusinessObjects.User user = facade.GetUserLogin(txtLoginID.Text, txtPassword.Text, UserSessions.PortalUID, CommonUtility.WebUtil.GetTrueClientIP(this.Request));

        //the commented out code below allows access to Merchant Web Portal based on merchant account status
       //User user = facade.GetUserLogin(txtLoginID.Text, txtPassword.Text, UserSessions.PortalUID, Request.UserHostAddress);

        if (user != null)
        { 
            UserSessions.CurrentUser = user;
            UserSessions.PasswordChangeConfig = null;
        }
    }

    private void TrySingleSignOn()
    {
        if (Request.QueryString[PaymentXP.BusinessObjects.Constants.QUERYSTRING_SINGLE_SIGN_ON] == null) { return; }

        try
        {
            string ClientIP = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
            UserSessions.CurrentUser = LogonTokenFacade.GetAuthenticatedUserFromQuerystring(Request.QueryString[PaymentXP.BusinessObjects.Constants.QUERYSTRING_SINGLE_SIGN_ON], this.Request, UserSessions.PortalUID,ClientIP);
            txtLoginID.Text = UserSessions.CurrentUser.UserName; //doing this because ProcessLogin has a dependency on it. may want to take this out. //sabbushi
           ProcessLogin(UserSessions.CurrentUser.UserName);
        }
        catch (System.Exception x)
        {
            string s = x.Message; //TODO: Log this attempt!
        }
    }

    public void login(string LoginID, string Password)
    {        
        if (Page.IsValid)
        {
            Session["LoginID"] = LoginID;
            //Session["Password"] = Password; -- removed by sabbushi

            ProcessLogin(LoginID);
        }
    }

    private void ProcessLogin(string LoginID)
    {
        if (UserSessions.CurrentUser != null)
        {
            PaymentXP.BusinessObjects.User user = UserSessions.CurrentUser;

            if (user.IsMerchant)
                GetCurrentMerchant(user.HookTableKeyUID);

            if (!PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED || !user.IsMFAEnabled)
                ChangePassword(user);
            
            if (user.IsInternal)
            {
                FormsAuthentication.SetAuthCookie(LoginID, false);
                Response.Redirect("~/Web/SecureHomeForms/frmSelectMerchant.aspx");
            }
            else if (user.IsMerchant || user.IsAgent || user.IsCorporateAccount)
            {
                Paysafe.TwoFactorAuth.Client.Tools.Okta2FALog.Instance.InsertTracking2FAUser(UserSessions.PortalUID, user.UserID);
                if (user.IsMFAEnabled && PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
                {
                    try
                    {
                        //get the cookie for the session user
                        var sessionCookieName = CookieName.UserDeviceSession(UserSessions.CurrentUser.UserID, UserSessions.PortalID);
                        var sessionCookie = HttpContext.Current.Request.Cookies[sessionCookieName];
                        //validate in database if cookie session still valid
                        if (sessionCookie != null && LogonTokenFacade.IsValidUserDeviceSession(sessionCookie.Value, UserSessions.PortalID, UserSessions.PortalUID, UserSessions.CurrentUser.UserID, UserSessions.CurrentUser.UID, true)) 
                        {
                            FormsAuthentication.SetAuthCookie(LoginID, false);
                        }
                        else
                        {                            
                            if (sessionCookie != null)
                            {
                                HttpContext.Current.Request.Cookies.Remove(sessionCookieName);
                                WebUtil.DeleteCookie(sessionCookieName);
                                sessionCookie = null;
                            }

                            Okta.Sdk.Model.User oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.GetUser(user.OktaUserID, UserSessions.PortalUID);

                            if (oktaUser == null)
                            {
                                oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.GetUserByUserName(user.UserName, UserSessions.PortalUID);
                            }

                            if(oktaUser == null && !string.IsNullOrEmpty(user.OktaUserID))
                            {
                                PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error($"Fail when try to get okta user {user.OktaUserID}");
                            }

                        UserFacade facade = new UserFacade();
                        if (oktaUser == null)
                        {
                            oktaUser = CreateOktaUser(user, facade.GetRandomPassword(8));
                            facade.UpdateUser(user);
                            LogoutInfo(@"Two-factor authentication is being set-up for your profile. Please attempt to log in again in 5 minutes.");
                            return;
                        }
                  
                        if (SetUpOktaUser(ref user, ref oktaUser))
                        {
                            if (oktaUser != null)
                            {
                                facade.UpdateUser(user);
                                LogoutInfo(@"Two-factor authentication is being set-up for your profile. Please attempt to log in again in 5 minutes.");
                                return;
                            }
                            else
                                return;
                        }

                            if (oktaUser.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_ACTIVE))
                            {
                                UserSessions.CurrentOktaUser = oktaUser;
                                Response.Redirect("~/MFAForms/frmGetVerification.aspx", false);
                                return;
                            }
                            else
                            {
                                txtCustomError.Visible = true;
                                txtCustomError.Text = "User is not active. Please contact Administrator.";
                                this.Page.Validators.Add(new CustomValidator() { ErrorMessage = "Login had an error." });
                                PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error("Okta user " + ((Okta.Sdk.Model.UserProfile)oktaUser.Profile).Login + " is deactive.");
                                return;
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error(ex.Message);
                        throw;
                    }
                        
                }
                else
                    FormsAuthentication.SetAuthCookie(LoginID, false);
                
                RedirectToLoginUser();
            }
        }
        // Niranjan: PXP-2956 User account should be locked after 6 failed attempts.
        //Ali: Remove Alert box for invalid user added added Validation summary for consistance design PXP-6982
        else 
        {
            CustomValidator val = new CustomValidator();
            val.ErrorMessage = @"Invalid login ID or password or your account may be disabled.<br />If you forgot your password, please click 'Reset Password' below.<br />If you need assistance, contact Customer Service at <br />(888) 851-7558.".Replace(Environment.NewLine, "<br />"); ;
            val.IsValid = false;
            this.Page.Validators.Add(val);
            //ToDo we need to verify if attempts are than to 5 and we should deactive user in okta
        }
    }
    public void RedirectToLoginUser()
    {
        if (PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED && UserSessions.CurrentUser.IsMFAEnabled)
            ChangePassword(UserSessions.CurrentUser);

        if (UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount)
        {
            FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
            Response.Redirect("~/Web/SecureHomeForms/frmSelectMerchant.aspx");
        }

        string redir = "~/web/SecureHomeForms/frmHome.aspx";

        if (CommonUtility.Util.if_s(Request.QueryString["ReturnUrl"]) != "")
        {
            // this prevents and infinite loop from happening.
            if (!Request.QueryString["ReturnUrl"].Contains("frmSelectMerchant"))
            {
                // only redirect if it is ticket related.
                if (Request.QueryString["ReturnUrl"].Contains("SecureTicketForms"))
                    redir = Request.QueryString["ReturnUrl"];
            }
        }


        // redirect to splash screen if pending alerts.
        Hashtable prms = new Hashtable();
        prms.Add("@PortalUID", UserSessions.PortalUID);
        prms.Add("@DisplaySplashScreen", 1);
        prms.Add("@UserUID", UserSessions.CurrentUser.UID);
        if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
            prms.Add("@ExcludePrivateLabels", 1);

        IList<MeritusAlert> liA = DataCCBatchDeposits.GetAlerts(prms);

        if (liA != null && liA.Count > 0)
        {
            string splash_key = Guid.NewGuid().ToString().ToUpper();

            // save these values in the session so that it's picked up in splash.aspx.
            // i think this is better than stringing it along in the url.
            Session[splash_key + "_SplashList"] = liA;
            Session[splash_key + "_SplashReturnUrl"] = redir;
            Response.Redirect("~/frmSplash.aspx?UID=" + splash_key);
        }
        else
            Response.Redirect(redir);
    }
    public void ChangePassword(PaymentXP.BusinessObjects.User user)
    {
        if (user.PwdChangeDays > 0 && user.PwdChangeDays < 11)
        {
            FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
            Response.Redirect("~/web/SecureAdminForms/frmChangePasswordNotification.aspx?Days=" + user.PwdChangeDays.ToString());
        }
        else if (user.PwdChangeDays <= 0)
        {
            FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
            PwdChangeConfig pwdChangeConfig = new PwdChangeConfig();
            pwdChangeConfig.PwdChangeDays = true;
            pwdChangeConfig.AdminUser =  UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount; //UserSessions.CurrentUser.IsInternal ||
            UserSessions.PasswordChangeConfig = pwdChangeConfig;

            if (!WebUtil.ValidPwdChange(pwdChangeConfig))
            {
                Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true");
            }
        }
    }
    public bool SetUpOktaUser(ref PaymentXP.BusinessObjects.User user, ref Okta.Sdk.Model.User oktaUser)
    {
        try
        {
            bool logout = false;
            if (!oktaUser.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_ACTIVE))
            {
                oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.SwitchStatusUser(user.OktaUserID, user.HasDBAccess, UserSessions.PortalUID);
                if (oktaUser != null)
                {
                    if (oktaUser.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_ACTIVE))
                        user.IsMFAActive = true;
                    else
                        user.IsMFAActive = false;

                    logout = true;
                }
                else
                {
                    Logout("SwitchStatusUser returned null Username: " + user.UserName, true);
                    return true;
                }
            }

            if (!user.Email.ToUpper().Equals(oktaUser.Profile.Email.ToUpper()))
            {
                Paysafe.TwoFactorAuth.Client.User.Instance.UpdateUser(oktaUser.Id,
                new Okta.Sdk.Model.UpdateUserRequest()
                {
                    Profile = new Okta.Sdk.Model.UserProfile()
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        Login = user.UserName
                    }
                }, UserSessions.PortalUID);
                Paysafe.TwoFactorAuth.Client.Factor.Instance.EnrollActivateEmailFactor(oktaUser.Id, user.Email, UserSessions.PortalUID);
                logout = true;
            }
            return logout;
        }
        catch (Exception exc)
        {
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error("Unable to SetUpOktaUser " + user.UserName + " " + exc.Message);
            throw exc;
        }
    }
    public void Logout(string textLog = null, bool showGenericError = false)
    {
        CommonUtility.WebUtil.Logout();
        if (!string.IsNullOrEmpty(textLog))
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error(textLog);
        if(showGenericError)
            this.Page.Validators.Add(new CustomValidator()
            {
                ErrorMessage = @"Invalid login ID or password or your account may be disabled.<br />If you need assistance, contact Customer Service at <br />(888) 851-7558.".Replace(Environment.NewLine, "<br />"),
                IsValid = false
            });
    }
    public void LogoutInfo(string customMessage)
    {
        CommonUtility.WebUtil.Logout();
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Info(customMessage);
        this.Page.Validators.Add(new CustomValidator() { ErrorMessage = customMessage, IsValid = false });
    }
    public bool IsValidOktaLogin()
    {
        var paysafeUser = UserSessions.CurrentUser;

        if (paysafeUser == null)
        {
            Logout("Paysafe User has not set", true);
            return false;
        }

        if (!paysafeUser.IsMFAEnabled)
        {
            Logout("MFA setting by User isn't available", true);
            return false;
        }

        if (!PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
        {
            Logout("MFA Configuration isn't available", true);
            return false;
        }


        var oktaUser = UserSessions.CurrentOktaUser;
        if (oktaUser == null)
        {
            Logout("Okta User was not set", true);
            return false;
        }

        return true;
    }
    public void GetCurrentMerchant(string hookTableKeyUID)
    {
        DataMerchantApp merchantdao = DataAccess.DataMerchantAppDao;


        MerchantApp app = merchantdao.GetMerchantApp(hookTableKeyUID);

        // Making the change for migrated merchant from Wells to Woodforest. T
        //These merchant will have the newzid in the system. Redirecting merchant with newZid settings.
        Hashtable prms = new Hashtable();
        MerchantApp newapp = null;
        prms.Add("@OldZID", app.ID);
        Hashtable htNewApp = merchantdao.GetMerchantAppNewZID(prms);
        if (htNewApp != null)
        {
            Hashtable prmsAPP = new Hashtable();
            prmsAPP.Add("@UID", htNewApp["UID"].ToString());
            prmsAPP.Add("@ID", htNewApp["NewZID"].ToString());

            newapp = merchantdao.FillMerchantApp(prmsAPP);
        }

        if (newapp != null)
            UserSessions.CurrentMerchant = newapp;
        else
            UserSessions.CurrentMerchant = app;
    }
    private Okta.Sdk.Model.User CreateOktaUser(PaymentXP.BusinessObjects.User user, string oktaPwd)
    {
        txtCustomError.Visible = false;
        Okta.Sdk.Model.User responseUser = null;

        try
        {
            if (user.UID != null && user.UID != "-1" && PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
            {
                Okta.Sdk.Model.PasswordCredential oktaPassword = new Okta.Sdk.Model.PasswordCredential() { Value = oktaPwd };
                Okta.Sdk.Model.CreateUserRequest createUserRequest = new Okta.Sdk.Model.CreateUserRequest()
                {
                    Profile = new Okta.Sdk.Model.UserProfile(),
                    Credentials = new Okta.Sdk.Model.UserCredentials()
                };
                createUserRequest.Profile.FirstName = user.FirstName;
                createUserRequest.Profile.LastName = user.LastName;
                createUserRequest.Profile.Login = user.UserName;
                createUserRequest.Profile.Email = user.Email;
                createUserRequest.Profile.UserType = PaymentXP.BusinessObjects.Constants.OKTA_USERTYPE_MERCHANT;
                createUserRequest.Credentials.Password = oktaPassword;
                createUserRequest.GroupIds = new List<string>() { PaymentXP.BusinessObjects.Constants.MFA_GROUP };

                //Ani: DM-5294
                responseUser = Paysafe.TwoFactorAuth.Client.User.Instance.CreateUser(createUserRequest, portalUID: UserSessions.PortalUID);
                if (responseUser != null)
                {
                    user.IsMFAEnabled = PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED;
                    user.OktaUserID = responseUser.Id;
                    user.OktaPassword = oktaPwd;
                    user.MFAGroupID = PaymentXP.BusinessObjects.Constants.MFA_GROUP;
                    user.IsMFAActive = true;
                }
                else
                {
                    txtCustomError.Visible = true;
                    txtCustomError.Text = "User creation is not successful. Please contact Administrator.";
                } 
            }
            return responseUser;
        }
        catch (Exception exc)
        {
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error("Unable to create okta user " + user.UserName + " " + exc.Message);
            throw exc;
        }
    }
}
