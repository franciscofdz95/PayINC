<%@ Application Language="C#" %>
<%@ Import Namespace="System.Diagnostics" %>
<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup
        CBDef.Log.Logging.CBDefenderLog.Info("Insight CBMS+ logging initialized.");
        CBDef.Log.Logging.VerifiLog.Info("Insight Verifi logging initialized.");
        CBDef.Log.Logging.EthocaLog.Info("Insight Ethoca logging initialized.");

    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        try
        {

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

            string error = "MERCHANT WEBSITE<br>MESSAGE: " + ex.Message +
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


            //code changes done for PXP-16775 by koshlendra start  
            PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.InfoFormat("Merchant Website Error:{0}", error);
            //code changes done for PXP-16775 by koshlendra end
        }
        catch
        {

        }
        finally
        {
            // TESTING ONLY, LEAVE Uncommented on production

            //always redirect user to error handler page
            try
            {
                Server.ClearError();
                Server.Execute("~/frmError.aspx");
            }
            catch (Exception ex)
            {
                HttpContext.Current.Response.StatusCode = 300;
                HttpContext.Current.Response.RedirectPermanent("~/frmError.aspx");
            }
        }

    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started
        WebUtil.FillPrivateLabel();
    }


    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }

    void Application_AcquireRequestState(object sender, EventArgs e)
    {
        WebUtil.ApplicationUserDeviceSession(UserSessions.PortalID);
    }

</script>
