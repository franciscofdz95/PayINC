using Newtonsoft.Json;
using Paysafe.TwoFactorAuth.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MerchantWeb.MFAForms
{
    public partial class frmSendEmail : System.Web.UI.Page
    {
        List<Okta.Sdk.Model.UserFactor> factors = new List<Okta.Sdk.Model.UserFactor>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                factors = (List<Okta.Sdk.Model.UserFactor>)HttpContext.Current.Session["Factors"];
                Okta.Sdk.Model.EmailUserFactor oktaFactor = (Okta.Sdk.Model.EmailUserFactor)factors.FirstOrDefault(x => x.FactorType.Value.Equals("email"));
                lblEmail.Text = oktaFactor.Profile.Email;
                lblEmail.Font.Bold = true;
            }
        }
        protected void btnSendEmail_Click(object sender, EventArgs e)
        {
            PaymentXP.BusinessObjects.User user = (PaymentXP.BusinessObjects.User)HttpContext.Current.Session["CurrentUser"];
            factors = (List<Okta.Sdk.Model.UserFactor>)HttpContext.Current.Session["Factors"];
            Okta.Sdk.Model.EmailUserFactor oktaFactor = (Okta.Sdk.Model.EmailUserFactor)factors.FirstOrDefault(x => x.FactorType.Value.Equals("email"));
            if (Factor.Instance.SendMail(user.OktaUserID, oktaFactor.Id, UserSessions.PortalUID))
                Response.Redirect("~/MFAForms/frmConfirmationCode.aspx");
            else
                Logout("Unable to send Email. Please try again or contact support.");
        }
        public void Logout(string textLog)
        {
            CommonUtility.WebUtil.Logout();
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error(this.GetType().Name + " - [frmSendEmail] " + textLog);
            HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=" + textLog, false);
        }
    }
}