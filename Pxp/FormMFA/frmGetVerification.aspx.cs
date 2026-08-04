using Paysafe.TwoFactorAuth.Client;
using System;
using System.Collections.Generic;
using System.Web;

namespace pxp.FormMFA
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
                            Response.Redirect("~/FormMFA/frmSendEmail.aspx");
                            return;
                        }
                        else
                            Logout("Unable to login. Please contact support");
                    }
                    else
                        Logout("Unable to login. Please contact support");
                }
                else
                    Logout("Unable to login. Please contact support");
            }
            Logout("Unable to login. Please contact support");
        }
        public void Logout(string textLog)
        {
            CommonUtility.WebUtil.Logout();
            PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.Error(this.GetType().Name + " - [frmGetVerification] " + textLog);
            HttpContext.Current.Response.Redirect("~/frmLogin.aspx?Error=" + textLog, false);
        }
        protected void btnSendEmail_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/FormMFA/frmSendEmail.aspx");
        }
        protected void btnOktaVerify_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/FormMFA/frmSendEmail.aspx");
        }
        protected void btnPhone_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/FormMFA/frmSendEmail.aspx");
        }
        protected void lnkSignIn_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/frmLogin.aspx");
        }
    }
}