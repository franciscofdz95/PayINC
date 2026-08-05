using Newtonsoft.Json;
using Paysafe.TwoFactorAuth.Client;
using System;
using System.Collections.Generic;
using System.Web;

namespace MerchantWeb.MFAForms
{
    public partial class frmGetVerification : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
                GetVerification();
        }
        public void GetVerification()
        {
            PaymentXP.BusinessObjects.User user = (PaymentXP.BusinessObjects.User)HttpContext.Current.Session["CurrentUser"];
            if (user != null)
            {
                List<Okta.Sdk.Model.UserFactor> factors = Factor.Instance.GetFactorsByUser(user.OktaUserID, UserSessions.PortalUID);
                if (factors != null)
                {
                    HttpContext.Current.Session["User"] = user;
                    HttpContext.Current.Session["Factors"] = factors;

                    if (factors.Count > 0)
                    {
                        if (factors.Count == 1 && factors[0].FactorType.Value == "email")
                        {
                            Response.Redirect("~/MFAForms/frmSendEmail.aspx");
                        }
                        else
                        {
                            foreach (Okta.Sdk.Model.UserFactor factor in factors)
                            {
                                //switch (factor.FactorType.Value)
                                //{
                                //    case "call": //Software one-time passcode (OTP) sent using voice call to a registered phone number
                                //        if (factor.Status.Value.Equals(Paysafe.TwoFactorAuth.Constant.ACTIVE))
                                //            pnlPhone.Visible = true;
                                //        break;
                                //    case "email": //Software OTP sent using email
                                //        pnlEmail.Visible = true;
                                //        break;
                                //    case "push": //Out-of-band verification using push notification to a device and transaction verification with digital signature
                                //        if (factor.Status.Value.Equals(Paysafe.TwoFactorAuth.Constant.ACTIVE))
                                //            pnlOktaVerify.Visible = true;
                                //        break;
                                //    case "question": //Out-of-band verification using push notification to a device and transaction verification with digital signatur

                                //        break;
                                //    case "sms": //Software OTP sent using SMS to a registered phone number

                                //        break;
                                //    case "token:hardware": //Hardware OTP device

                                //        break;
                                //    case "token:hotp": //A custom TOTP (opens new window) factor that uses an extension of the HMAC-based one-time passcode (HOTP) algorithm

                                //        break;
                                //    case "token:software:totp": //Software time-based one-time passcode (TOTP)

                                //        break;
                                //    case "token": //Software time-based one-time passcode (TOTP)

                                //        break;
                                //    case "u2f": //Hardware Universal 2nd Factor (U2F) device

                                //        break;
                                //    case "web": //HTML inline frame (iframe) for embedding verification from a third party

                                //        break;
                                //    case "webauthn": //Hardware WebAuthn device

                                //        break;
                                //}
                            }

                        }
                    }
                    else
                    {
                        Logout("Unable to login. Please contact support");
                    }
                }
                else
                {
                    Logout("Unable to login. Please contact support");
                }
            }
            else
            {
                Logout("Unable to login. Please contact support");
            }
        }
        public void Logout(string textLog)
        {
            CommonUtility.WebUtil.Logout();
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error(this.GetType().Name + " - [frmGetVerification] " + textLog);
            HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=" + textLog, false);
        }

        protected void btnSendEmail_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MFAForms/frmSendEmail.aspx");
        }
        protected void btnOktaVerify_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MFAForms/frmSendEmail.aspx");
        }
        protected void btnPhone_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MFAForms/frmSendEmail.aspx");
        }
        protected void lnkSignIn_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/frmLogin.aspx");
        }
    }
}