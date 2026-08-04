using CommonUtility;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using Paysafe.TwoFactorAuth.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace pxp.FormMFA
{
    public partial class frmConfirmationCode : System.Web.UI.Page
    {
        List<Okta.Sdk.Model.UserFactor> factors = new List<Okta.Sdk.Model.UserFactor>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                //cbKeepLogin.Text = $"Do not ask OTP for {PaymentXP.BusinessObjects.Constants.OKTA_TOKEN_PERSISTENCE_PERIOD} {PaymentXP.BusinessObjects.Constants.OKTA_TOKEN_PERSISTENCE_PERIOD_INTERVAL}";
                PaymentXP.BusinessObjects.User user = (PaymentXP.BusinessObjects.User)HttpContext.Current.Session["CurrentUser"];

                factors = (List<Okta.Sdk.Model.UserFactor>)HttpContext.Current.Session["Factors"];

                Okta.Sdk.Model.EmailUserFactor oktaFactor = (Okta.Sdk.Model.EmailUserFactor)factors.FirstOrDefault(x => x.FactorType.Value.Equals("email"));
                lblEmail.Text = oktaFactor.Profile.Email;
                lblEmail.Font.Bold = true;
            }
        }

        protected void btnSendAgain_Click(object sender, EventArgs e)
        {
            PaymentXP.BusinessObjects.User user = (PaymentXP.BusinessObjects.User)HttpContext.Current.Session["CurrentUser"];
            factors = (List<Okta.Sdk.Model.UserFactor>)HttpContext.Current.Session["Factors"];
            Okta.Sdk.Model.EmailUserFactor oktaFactor = (Okta.Sdk.Model.EmailUserFactor)factors.FirstOrDefault(x => x.FactorType.Value.Equals("email"));
            if (Factor.Instance.SendMail(user.OktaUserID, oktaFactor.Id, UserSessions.PortalUID))
                Response.Redirect("~/FormMFA/frmConfirmationCode.aspx");
        }

        protected void btnVerifyCode_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCode.Text))
                {
                    pnlError.Visible = true;
                    this.Page.Validators.Add(new CustomValidator() { ErrorMessage = "Textbox is empty", IsValid = false });
                }
                else
                {
                    PaymentXP.BusinessObjects.User user = (PaymentXP.BusinessObjects.User)HttpContext.Current.Session["CurrentUser"];
                    List<Okta.Sdk.Model.UserFactor> factors = (List<Okta.Sdk.Model.UserFactor>)HttpContext.Current.Session["Factors"];
                    Okta.Sdk.Model.EmailUserFactor oktaFactor = (Okta.Sdk.Model.EmailUserFactor)factors.FirstOrDefault(x => x.FactorType.Value.Equals("email"));
                    bool response = Factor.Instance.VerifyOTP(user.OktaUserID, oktaFactor.Id, txtCode.Text, UserSessions.PortalUID);

                    UserFacade facade = new UserFacade();
                    user.HasDBAccess = facade.UpdateLoginAttempts(user.UID, user.UserName, PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP, user.HasDBAccess, CommonUtility.WebUtil.GetTrueClientIP(this.Request), response);

                    Okta.Sdk.Model.User oktaUser = Paysafe.TwoFactorAuth.Client.User.Instance.GetUser(user.OktaUserID, UserSessions.PortalUID);
                    if (!user.HasDBAccess || oktaUser.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_LOCKED_OUT))
                    {
                        Logout("Your account is locked due to too many invalid login attempts. Please reset your password to unlock your account.");
                        return;
                    }

                    if (response)
                    {
                        Crypto crypto = new Crypto();
                        var value = crypto.Encrypt(user.OktaUserID);

                        Response.Cookies["okta"].Value = value;
                        string sessionCookieName = CookieName.UserDeviceSession(UserSessions.CurrentUser.UserID, UserSessions.PortalID);
                        FormsAuthentication.SetAuthCookie(user.UserName, false);
                        if (cbKeepLogin.Checked)
                        {
                            var sessionValue = crypto.Encrypt(user.OktaUserID + DateTime.Now.Ticks + Guid.NewGuid().ToString());
                            var sessionExpireDate = DateTime.Now.AddYears(1);
                            var sessionCookie = new HttpCookie(sessionCookieName, sessionValue)
                            {
                                Expires = sessionExpireDate
                            };
                            Response.Cookies.Add(sessionCookie);
                            facade.InsertUserDeviceSession(UserSessions.PortalID, UserSessions.PortalUID, user.UserID, user.UID, UserSessions.DeviceId, sessionCookie.Value, HttpContext.Current.Request.UserAgent, sessionExpireDate);
                        }
                        else
                        {
                            var sessionCookie = HttpContext.Current.Request.Cookies[sessionCookieName];
                            if (sessionCookie != null)
                            {
                                WebUtil.DeleteCookie(sessionCookieName);
                            }
                        }
                        Response.Redirect("~/frmLogin.aspx", false);
                    }
                    else
                    {
                        pnlError.Visible = true;
                        this.Page.Validators.Add(new CustomValidator() { ErrorMessage = "Please enter a valid code.", IsValid = false });
                        this.Page.Validators.Add(new CustomValidator() { ErrorMessage = "Your account will be locked after numerous failed login attempts.", IsValid = false });
                    }
                }
            }
            catch (Exception ex)
            {
                PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(this.GetType().Name + " - [frmConfirmationCode] " + ex.Message);
                HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=" + "Error has occurred try Login again.");
            }
        }
        public void Logout(string textLog)
        {
            CommonUtility.WebUtil.Logout();
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(this.GetType().Name + " - [frmConfirmationCode] " + textLog);
            HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=" + textLog, false);
        }
    }
}