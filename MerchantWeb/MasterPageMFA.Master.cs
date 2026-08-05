using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MerchantWeb
{
    public partial class MasterPageMFA : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                //Validating Users
                var userPaysafe = UserSessions.CurrentUser;
                var userOkta = UserSessions.CurrentOktaUser;

                if (userPaysafe == null)
                    Logout("User Paysafe is null");
                else if (userOkta == null)
                    Logout("User Okta is null");

                if (!userPaysafe.HasDBAccess)
                    Logout("User doesn't have access to DB");
                else if (!userOkta.Status.Value.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.OKTA_STATUS_ACTIVE))
                    Logout("User Okta isn't ACTIVE");

                if (!PaymentXP.BusinessObjects.Constants.IS_MFA_ENABLED)
                    Logout("Global Config for MFA isn't available");
                else if (!userPaysafe.IsMFAEnabled)
                    Logout("User attribute IsMFAActive isnt' available");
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
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error(this.GetType().Name + " - [PageLoad] " + textLog);
            HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=Error has occurred at Login.");
        }
    }
}