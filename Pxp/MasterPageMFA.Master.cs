using System;
using System.Web;

namespace pxp
{
    public partial class MasterPageMFA : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Validating Users
                var userPaysafe = UserSessions.CurrentUser;
                var userOkta = UserSessions.CurrentOktaUser;

                if (userPaysafe == null)
                    Logout("Paysafe account is not available");
                else if (userOkta == null)
                    Logout("Okta user is not available");

                if (!userPaysafe.HasDBAccess)
                    Logout("User account is disabled");
                else if (!userOkta.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_ACTIVE))
                    Logout("User Okta isn't ACTIVE");

                if (!PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
                    Logout("MFA is not configured for user "+ userOkta.Profile.Login);
                else if (!userPaysafe.IsMFAEnabled)
                    Logout("MFA is disabled for user " + userOkta.Profile.Login);
                //Validating kind of user
                var IsAvailable = false;
                if (userPaysafe.IsAgent || userPaysafe.IsMerchant || userPaysafe.IsCorporateAccount)
                    IsAvailable = true;

                if (!IsAvailable)
                    Logout("User is not authorized");
            }
        }
        public void Logout(string textLog)
        {
            CommonUtility.WebUtil.Logout();
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(this.GetType().Name + " - [PageLoad] " + textLog);
            HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=Error has occurred at Login.");
        }
    }
}