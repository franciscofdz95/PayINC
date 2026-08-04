using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using pxp.geti.eftchecks.getigateway;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI.WebControls;

public partial class frmLogin : System.Web.UI.Page
{
    private bool adminUser;
    private string autoReviewParam = string.Empty;
    private string reviewParam = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        //SFTPHandler sftp = new SFTPHandler();
        //ArrayList ar = sftp.ListDirectory("10.10.80.22", "mps", "Meritus@1901", @"\Usr\mapp\");

        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
            CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //this.Form.DefaultFocus = txtLoginID.UniqueID;
        //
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
                    adminUser = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount;
                    RedirectToLoginUser();
                    return;
                }
            }

            if (System.Environment.MachineName.ToLower() == "dd-stol")
            {
                //txtLoginID.Text = "stol";
                //txtPassword.TextMode = TextBoxMode.SingleLine;
                //txtPassword.Text = "Password@9";

                txtLoginID.Text = "10979";
                txtPassword.TextMode = TextBoxMode.SingleLine;
                txtPassword.Text = "Password@3";
            }

            this.LoadNews();
            this.LoadAlerts();

            TrySingleSignOn();
        }

    }

    public void LoadNews()
    {
        if (UserSessions.MeritusNews == null)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@PortalUID", UserSessions.PortalUID);
            if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
            {
                prms.Add("@ExcludePrivateLabels", 1);
            }
            UserSessions.MeritusNews = DataCCBatchDeposits.GetNews(prms);
        }

    }
    public void LoadAlerts()
    {
        if (UserSessions.MeritusAlerts == null)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@PortalUID", UserSessions.PortalUID);
            if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
            {
                prms.Add("@ExcludePrivateLabels", 1);
            }
            UserSessions.MeritusAlerts = DataCCBatchDeposits.GetAlerts(prms);
        }

    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        Login();
    }

    private void TrySingleSignOn()
    {
        if (Request.QueryString[PaymentXP.BusinessObjects.Constants.QUERYSTRING_SINGLE_SIGN_ON] == null) { return; }

        try
        {
            PaymentXP.BusinessObjects.User user = LogonTokenFacade.GetAuthenticatedUserFromQuerystring(Request.QueryString[PaymentXP.BusinessObjects.Constants.QUERYSTRING_SINGLE_SIGN_ON], this.Request, UserSessions.PortalUID);

            if (user == null)
            {
                throw new Exception("Could not get user from query string");
            }

            txtLoginID.Text = user.UserName; //doing this because ProcessLogin has a dependency on it. may want to take this out. //sabbushi

            ProcessLogin(user);

        }
        catch (System.Exception x)
        {
            string s = x.Message;
            //TODO: Log this attempt!
        }
    }

    private void Login()
    {
        if (!String.IsNullOrEmpty(txtPassword.Text) && !String.IsNullOrEmpty(txtLoginID.Text))
        {
            UserFacade facade = new UserFacade();
            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
            PaymentXP.BusinessObjects.User user = facade.GetUserLogin(txtLoginID.Text, txtPassword.Text, UserSessions.PortalUID, clientIp);
            ProcessLogin(user);
        }
        else
        {
            //Update Design for PXP-6983 by Anuj Kumar 
            CustomValidator val = new CustomValidator();
            val.ErrorMessage = @"Invalid login ID or password or your account may be disabled.<br />If you need assistance, contact Customer Service at <br />(888) 851-7558.".Replace(Environment.NewLine, "<br />");
            val.IsValid = false;
            this.Page.Validators.Add(val);
        }
    }

    private void ProcessLogin(PaymentXP.BusinessObjects.User user)
    {
        if (user == null)
        {
            //Update Design for PXP-6983 by Anuj Kumar 
            CustomValidator val = new CustomValidator();
            val.ErrorMessage = @"Invalid login ID or password or your account may be disabled.<br />If you forgot your password, please click 'Forgot Password' below.<br />If you need assistance, contact Customer Service at <br />(888) 851-7558.".Replace(Environment.NewLine, "<br />");
            val.IsValid = false;
            this.Page.Validators.Add(val);
        }
        else
        {
            //if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
            //{
            //    UserSessions.CurrentPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(UserSessions.PrivateLabelUID);
            //}

            UserSessions.CurrentUser = user;
            UserSessions.PasswordChangeConfig = null;

            //this.GetFormPermissions(user);

            //string cookieName = FormsAuthentication.FormsCookieName.ToString();
            //HttpCookie MyCookie = Context.Request.Cookies[cookieName];
            //if (!MyCookie.Secure)
            //    MyCookie.Secure = true;
            if (UserSessions.CurrentUser.IsMerchant)
                GetCurrentMerchant();
            //Display customer statements for customer login
            if (UserSessions.CurrentUser.CustomerUID != string.Empty)
            {
                MerchantFacade custFacade = new MerchantFacade();
                Hashtable prms = new Hashtable();
                prms.Add("UID", UserSessions.CurrentUser.CustomerUID);
                Customer cust = custFacade.GetCustomer(prms);
                FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
                Response.Redirect("~/FormReports/frmCustomerStatementExternal.aspx?CustomerID=" + cust.CustomerID + "&CustomerName=" + cust.CustomerName);
                return;
            }

            ValidateParameters();

            if (!PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED || !user.IsMFAEnabled)
                ChangePassword(user);

            if (UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsMerchant || UserSessions.CurrentUser.IsCorporateAccount)
            {
                Paysafe.TwoFactorAuth.Client.Tools.Okta2FALog.Instance.InsertTracking2FAUser(UserSessions.PortalUID, user.UserID);
                if (UserSessions.CurrentUser.IsMFAEnabled && Constants.IS_MFA_ENABLED)
                {
                    try
                    {
                        //get the cookie for the session user
                        var sessionCookieName = CookieName.UserDeviceSession(UserSessions.CurrentUser.UserID, UserSessions.PortalID);
                        var sessionCookie = HttpContext.Current.Request.Cookies[sessionCookieName];
                        //validate in database if cookie session still valid
                        if (sessionCookie != null && LogonTokenFacade.IsValidUserDeviceSession(sessionCookie.Value, UserSessions.PortalID, UserSessions.PortalUID, UserSessions.CurrentUser.UserID, UserSessions.CurrentUser.UID, true))
                        {
                            FormsAuthentication.SetAuthCookie(txtLoginID.Text, false);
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

                            if (oktaUser == null && !string.IsNullOrEmpty(user.OktaUserID))
                            {
                                PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error($"Fail when try to get okta user {user.OktaUserID}");
                            }

                            UserFacade facade = new UserFacade();

                        if (oktaUser == null)
                        {
                            //DM-5434 Emanuel
                            //3. When an active user having its IsMFAEnabled flag set to TRUE and no Okta user exists, tries to login,
                            //create his Okta user, redirect the user to the Login page and display a message saying "Please try to login again in 5 minutes.".
                            oktaUser = CreateOktaUser(user, facade.GetRandomPassword(8));
                            facade.UpdateUser(user);
                             Logout(textLog: @"Two-factor authentication is being set-up for your profile. Please attempt to log in again in 5 minutes.", showGenericError:false,showMessage: @"Two-factor authentication is being set-up for your profile. Please attempt to log in again in 5 minutes.");
                            return;
                        }

                        //DM-5434 Emanuel
                        //4. When an active user is trying to login but its Okta user's status is different than ACTIVE,
                        //send a request to make it ACTIVE and update the Okta user's email to the user's email if they are not matching,
                        //then redirect the user to the Login page and display a message saying "Please try to login again in 5 minutes.".
                        //DM-5434 Emanuel
                        //5. Make it so that when updating a user's information,
                        //if the Okta user exists, update the Okta user's information regardless of the IsMFAEnabled flag value.
                        if (SetUpOktaUser(ref user, ref oktaUser))
                        {                            
                            if (oktaUser != null)
                            {
                                facade.UpdateUser(user);
                                Logout(textLog: @"Two-factor authentication is being set-up for your profile. Please attempt to log in again in 5 minutes.", showGenericError: false, showMessage: @"Two-factor authentication is being set-up for your profile. Please attempt to log in again in 5 minutes.");
                                return;
                            }
                            else
                            {
                                string ErrorMessage = @"Invalid login ID or password or your account may be disabled.<br />If you need assistance, contact Customer Service at <br />(888) 851-7558.".Replace(Environment.NewLine, "<br />");
                                Logout(textLog: @"Error trying to Set Up Okta User." + user.UserName, showGenericError: false, showMessage: ErrorMessage);
                                return;
                            }
                        }
                        

                            if (oktaUser.Status.Value.ToUpper().Equals(Constants.OKTA_STATUS_ACTIVE))
                            {
                                UserSessions.CurrentOktaUser = oktaUser;
                                Response.Redirect("~/FormMFA/frmGetVerification.aspx", false);
                                return;
                            }
                            else
                            {
                                txtCustomError.Visible = true;
                                txtCustomError.Text = "User is not active. Please contact Administrator.";
                                this.Page.Validators.Add(new CustomValidator() { ErrorMessage = "Login error." });
                                PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error("Okta user " + ((Okta.Sdk.Model.UserProfile)oktaUser.Profile).Login + " is deactive.");
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(ex.Message);
                        throw;
                    }
                }
            }


            FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
            RedirectToLoginUser();
        }
    }

    protected override void OnPreRenderComplete(EventArgs e)
    {
        base.OnPreRenderComplete(e);
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
    }

    public bool IsValidTicketUrl(string return_url)
    {

        bool ret = false;

        // only redirect if it is ticket related.
        if (return_url.Contains("SecureTicketForms"))
        {
            ret = true;
        }

        return ret;
    }

    private void AddNewReceiptConfiguration(int zid)
    {

        ReceiptConfiguration form_receiptConfiguration = new ReceiptConfiguration();

        form_receiptConfiguration = CreditCardTransactionFacade.GetDefaultReceiptConfiguration();

        DataReceiptConfiguration.InsertReceiptConfiguration
                                                        (
                                                            zid,
                                                            form_receiptConfiguration.EnableCopyToCustomer,
                                                            form_receiptConfiguration.EnableCopyToMerchant,
                                                            form_receiptConfiguration.EnableVoidToCustomer,
                                                            form_receiptConfiguration.EnableVoidToMerchant,
                                                            form_receiptConfiguration.EnableCreditToCustomer,
                                                            form_receiptConfiguration.EnableCreditToMerchant,
                                                            form_receiptConfiguration.EnableDeclinedToCustomer,
                                                            form_receiptConfiguration.EnableDeclinedToMerchant,
                                                            form_receiptConfiguration.IncludeSignatureLine,
                                                            int.Parse(UserSessions.CurrentUser.UserID),
                                                            form_receiptConfiguration.EmailHeader,
                                                            form_receiptConfiguration.EmailFooter,
                                                            form_receiptConfiguration.MerchantEmailCsvTo,
                                                            form_receiptConfiguration.MerchantEmailCsvCc,
                                                            form_receiptConfiguration.MerchantEmailCsvBcc,
                                                            false
                                                        );

        // read again.
        UserSessions.CurrentReceiptConfiguration = PaymentXP.DataObjects.DataReceiptConfiguration.GetActiveReceiptConfiguration(zid);
    }
    public bool IsValidOktaLogin()
    {
        var paysafeUser = UserSessions.CurrentUser;

        if (paysafeUser == null)
        {
            Logout("Paysafe account is not active", true);
            return false;
        }

        if (!paysafeUser.IsMFAEnabled)
        {
            Logout("MFA is disabled for user " + paysafeUser.ToFullNameString(), true);
            return false;
        }

        if (!Constants.IS_MFA_ENABLED)
        {
            Logout("MFA is not configured for user " + paysafeUser.ToFullNameString(), true);
            return false;
        }


        var oktaUser = UserSessions.CurrentOktaUser;
        if (oktaUser == null)
        {
            Logout("Okta user is not configured", true);
            return false;
        }

        return true;
    }

    public void ChangePassword(PaymentXP.BusinessObjects.User user)
    {
        if (user.PwdChangeDays > 0 && user.PwdChangeDays < 11)
        {
            FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
            Response.Redirect("~/FormProfile/frmChangePasswordNotification.aspx?Days=" + user.PwdChangeDays.ToString());
        }
        else if (user.PwdChangeDays <= 0)
        {
            FormsAuthentication.SetAuthCookie(UserSessions.CurrentUser.UserName, false);
            PwdChangeConfig pwdChangeConfig = new PwdChangeConfig();
            pwdChangeConfig.PwdChangeDays = true;
            pwdChangeConfig.AdminUser = adminUser;
            pwdChangeConfig.AutoReviewParam = autoReviewParam;
            pwdChangeConfig.ReviewParam = reviewParam;
            UserSessions.PasswordChangeConfig = pwdChangeConfig;

            if (!WebUtil.ValidPwdChange(pwdChangeConfig, out string url))
                Response.Redirect(url);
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
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error("Unable to SetUpOktaUser " + user.UserName + " " + exc.Message);
            throw exc;
        }
    }

    public void Logout(string textLog = null, bool showGenericError = false, string showMessage = "")
    {
        CommonUtility.WebUtil.Logout();
        if (!string.IsNullOrEmpty(textLog))
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(textLog);
        if (showGenericError)
            this.Page.Validators.Add(new CustomValidator()
            {
                ErrorMessage = @"Invalid login ID or password or your account may be disabled.<br />If you need assistance, contact Customer Service at <br />(888) 851-7558.".Replace(Environment.NewLine, "<br />"),
                IsValid = false
            });
        else if(showMessage != string.Empty)
            this.Page.Validators.Add(new CustomValidator()
            {
                ErrorMessage = showMessage + @"<br />",
                IsValid = false
            });
    }

    public void RedirectToLoginUser()
    {
        if (PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED && UserSessions.CurrentUser.IsMFAEnabled)
            ChangePassword(UserSessions.CurrentUser);

        if (adminUser)
        {
            Response.Redirect("~/FormProfile/frmSelectMerchant.aspx");
        }
        else
        {
            //Response.Redirect("~/FormHome/frmDesktop.aspx");
            string redir = "~/FormHome/frmDesktop.aspx";

            if (!string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["LoginToPostSalePageListCSV"]))
            {
                List<string> liZID = CommonUtility.Util.Explode(ConfigurationManager.AppSettings["LoginToPostSalePageListCSV"], new char[] { ',', ';' });

                if (liZID != null && liZID.Count > 0 && liZID.Contains(UserSessions.CurrentUser.UserName))
                {
                    redir = "~/FormTransaction/frmPostSale.aspx";
                }
            }

            if (CommonUtility.Util.if_s(Request.QueryString["ReturnUrl"]) != "")
            {
                if (!Request.QueryString["ReturnUrl"].ToLower().Contains("frmselectmerchant"))// this prevents and infinite loop from happening.
                {
                    // this prevents and infinite loop from happening.
                    if (this.IsValidTicketUrl(Request.QueryString["ReturnUrl"]))
                    {
                        redir = Request.QueryString["ReturnUrl"];
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(autoReviewParam))
                Response.Redirect("~/FormReports/frmTransactionDetail.aspx" + autoReviewParam);
            else if (!string.IsNullOrWhiteSpace(reviewParam))
                Response.Redirect("~/FormTransaction/frmReview.aspx" + reviewParam);

            // redirect to splash screen if pending alerts.
            Hashtable prms = new Hashtable();
            prms.Add("@PortalUID", UserSessions.PortalUID);
            prms.Add("@DisplaySplashScreen", 1);
            prms.Add("@UserUID", UserSessions.CurrentUser.UID);

            if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
            {
                prms.Add("@ExcludePrivateLabels", 1);
            }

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
            {
                Response.Redirect(redir);
            }
        }
    }
    public void ValidateParameters()
    {
        adminUser = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount;
        autoReviewParam = "";
        reviewParam = "";

        //redirect to transaction details if merchant clicked on an email link to view transactions
        if (!adminUser && CommonUtility.Util.if_s(Request.QueryString["AR"]) != "")
        {
            string date = Request.QueryString["AR"].ToString();

            DateTime resultDate;

            //redirect to trans detail only if we have a valid date for AR [AutoReview] parameter
            if (DateTime.TryParseExact(date, "yyyyMMddHHmmss", new CultureInfo("en-US"), DateTimeStyles.None, out resultDate))
            {
                autoReviewParam = "?AR=" + date;
            }
        }
        else if (!adminUser && CommonUtility.Util.if_s(Request.QueryString["DR"]) != "")
        {
            string date = Request.QueryString["DR"].ToString();

            DateTime resultDate;

            //redirect to trans detail only if we have a valid date for AR [AutoReview] parameter
            if (DateTime.TryParseExact(date, "yyyyMMdd", new CultureInfo("en-US"), DateTimeStyles.None, out resultDate))
            {
                reviewParam = "?DR=" + date;
            }
        }
        else if (!adminUser && CommonUtility.Util.if_s(Request.QueryString["TR"]) != "")
        {
            string date = Request.QueryString["TR"].ToString();

            DateTime resultDate;

            //redirect to trans detail only if we have a valid date for AR [AutoReview] parameter
            if (DateTime.TryParseExact(date, "yyyyMMdd", new CultureInfo("en-US"), DateTimeStyles.None, out resultDate))
            {
                reviewParam = "?TR=" + date;
            }
        }
    }
    public void GetCurrentMerchant()
    {
        MerchantFacade facade2 = new MerchantFacade();
        MerchantApp app;
        MerchantApp newapp = null;
        app = facade2.GetMerchantApp(UserSessions.CurrentUser.HookTableKeyUID);

        //Here we are checking if the current merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
        //new ZID of the merchant along with other required merchant information. Once new ZID is received then login to PXP by refering this 
        //new ZID throughout the application. If merchant not migrated then continue to PXP using the same ZID of Wells.

        Hashtable prms = new Hashtable();
        prms.Add("@OldZID", app.ID);
        Hashtable htNewApp = facade2.GetMerchantAppNewZID(prms);
        if (htNewApp != null)
        {
            Hashtable prmsAPP = new Hashtable();
            prmsAPP.Add("@UID", htNewApp["UID"].ToString());
            prmsAPP.Add("@ID", htNewApp["NewZID"].ToString());
            newapp = facade2.FillMerchantApp(prmsAPP);
        }

        if (newapp != null)
        {
            UserSessions.CurrentMerchant = newapp;
        }
        else
        {
            UserSessions.CurrentMerchant = app;
        }

        //Add code by Anuj Kumar for PXP-8625
        if (UserSessions.CurrentMerchant.IsNutraMerchant)
        {
            CustomValidator val = new CustomValidator();
            val.ErrorMessage = @"Please log into your Paysafe Continuity portal to process.";
            val.IsValid = false;
            this.Page.Validators.Add(val);
            return;
        }
        switch (app.StatusUID.ToUpper())
        {
            //case "F5F18138-D977-40BA-AB8C-415ABB4A0760": //CS - Schedule Welcome Call
            case "7C4F0BB4-3E7F-4644-8734-263256BE5AC1": //CS - Conducted Welcome Call
                facade2.UpdateAppStatus(app.MerchantAppUID, "36DB0F43-47CF-4F9B-BE79-B56A691DD8B8", "System");
                break;
        }

        if (UserSessions.CurrentMerchant.AchID != 0)
            UserSessions.CurrentAchMerchant = DataAccess.DataAchMerchantDao.GetAchMerchant(Convert.ToInt32(UserSessions.CurrentMerchant.ID));

        //currently active receipt configuration
        UserSessions.CurrentReceiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(UserSessions.CurrentMerchant.ID));

        if (UserSessions.CurrentReceiptConfiguration == null)
        {
            // no receipt configuration found? create a new one.
            this.AddNewReceiptConfiguration(Convert.ToInt32(app.ID));
        }

        /*Log into GETI 5934890Q10000 */
        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.GatewayAllowC21)
        {
            try
            {
                string username = string.Empty;
                string currentpwd = string.Empty;
                string newpwd = string.Empty;

                username = UserSessions.CurrentMerchant.HostUserName;
                currentpwd = UserSessions.CurrentMerchant.HostPassword;

                if (currentpwd.Length == 8)
                    newpwd = "5934890Q10000";
                else
                    newpwd = currentpwd.Substring(0, 8) + (Convert.ToInt32(currentpwd.Substring(8, 5)) + 1).ToString();

                RemoteAccess myRemoteAccess = new RemoteAccess();
                myRemoteAccess.Url = "https://getigateway.eftchecks.com/webservices/remoteaccess.asmx";
                //string error = myRemoteAccess.TestChangePassword("MeritusCert", "Mr33REf9rf!", "MTest", "5934890Q10001", "5934890Q10002");

                //string error = myRemoteAccess.TestChangePassword("MeritusCert", "Mr33REf9rf!", username, currentpwd, newpwd);
                //UserSessions.GETIToken = myRemoteAccess.TestLogin("MeritusCert", "Mr33REf9rf!", username, newpwd);
                string mUserName = ConfigurationManager.AppSettings["mUserName"];
                string mPassword = ConfigurationManager.AppSettings["mPassword"];
                string error = myRemoteAccess.ChangePassword(mUserName, mPassword, username, currentpwd, newpwd);
                UserSessions.GETIToken = myRemoteAccess.Login(mUserName, mPassword, username, newpwd);

                Hashtable prms2 = new Hashtable();
                prms2.Add("@HostPassword", newpwd);
                prms2.Add("@MerchantAppID", UserSessions.CurrentMerchant.ID);
                int rows = DataAccess.DataMerchantAppDao.UpdateHostPassword(prms2);
            }
            catch
            {
            }
        }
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
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error("Unable to create okta user " + user.UserName + " " + exc.Message);
            throw exc;
        }
    }
}
