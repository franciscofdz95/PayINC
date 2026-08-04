using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace pxp
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {

        }

        protected void Session_Start(object sender, EventArgs e)
        {
            if (UserSessions.PL == null)
            {
                //UserSessions.PL = HttpContext.Current.Request.Url.AbsoluteUri;
                UserSessions.PL = Request.ServerVariables["HTTP_HOST"].ToString().ToUpper();
            }

            if (UserSessions.PL != null)
            {
                if (UserSessions.PL.Contains("SECUREDACH"))
                    UserSessions.PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_SECUREDACH;
                else if (UserSessions.PL.Contains("AVANTUS"))
                    UserSessions.PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS;

                if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
                    UserSessions.CurrentPrivateLabel = PaymentXP.DataObjects.DataAccess.DataMerchantAppDao.GetPrivateLabel(UserSessions.PrivateLabelUID);
            }
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            try
            {
                /**/
                //get reference to the source of the exception chain
                Exception ex = Server.GetLastError().GetBaseException();

                if (ex.Message == "File does not exist.")
                {
                    string str = string.Format("{0} {1}", ex.Message, HttpContext.Current.Request.Url.ToString());
                    return;
                }

                string MerchantID = string.Empty;
                if (UserSessions.CurrentMerchant != null)
                    MerchantID = UserSessions.CurrentMerchant.ID;


                string UserName = string.Empty;
                if (UserSessions.CurrentUser != null)
                    UserName = UserSessions.CurrentUser.UserName;

                string error = "VT STANDARD<br>MESSAGE: " + ex.Message +
                  "<br>SERVER: " + HttpContext.Current.Server.MachineName +
                  "<br>TIME: " + DateTime.Now.ToString() +
                  "<br>MERCHANT ID: " + MerchantID +
                  "<br>USER NAME: " + UserName +
                  "<br>BROWSER: " + Request.Browser.Browser +
                  "<br>SOURCE: " + ex.Source +
                  "<br>FORM: " + Request.Form.ToString() +
                  "<br>QUERYSTRING: " + Request.QueryString.ToString() +
                  "<br>TARGETSITE: " + ex.TargetSite +
                  "<br>STACKTRACE: " + ex.StackTrace;


                //Start Code added for PXP-16776
                PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog.InfoFormat("PaymentXP Error: {0}", error);
                //End Code added for PXP-16776


                Server.ClearError();
                Server.Execute("~/frmError.aspx");
            }
            catch (Exception ex)
            {
                Response.Redirect("~/frmError.aspx");
            }
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            WebUtil.ApplicationUserDeviceSession(UserSessions.PortalID);
        }
    }
}