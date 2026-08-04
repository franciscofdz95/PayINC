using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.IO;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using CommonUtility;

public class WebUtil
{
    public WebUtil()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    /// <summary>
    /// returns the current url for the page.
    /// </summary>
    /// <returns></returns>
    public static string GetMyUrl()
    {
        string real_script_name = WebUtil.GetRealScriptName();

        return string.Format("{0}{1}{2}"
                , WebUtil.GetBaseUrl().TrimEnd(new char[] { '/' })
                , real_script_name
                , (CommonUtility.Util.if_s(HttpContext.Current.Request.ServerVariables["QUERY_STRING"], "") == "")
                        ? ""
                        : "?" + HttpContext.Current.Request.ServerVariables["QUERY_STRING"]
                );
    }

    public static string GetMyPage()
    {
        return Path.GetFileName(HttpContext.Current.Request.Path).Replace(".aspx", "").ToUpper();
    }
    /// <summary>
    /// gets the current URL with query string modifications
    /// </summary>
    /// <param name="diParams"></param>
    /// <param name="IsOverwrite"></param>
    /// <returns></returns>
    public static string GetMyUrl(Dictionary<string, string> diParams, bool PurgeExisting)
    {
        string q = "";

        if (PurgeExisting == true)
        {
            if (diParams.Count > 0)
            {
                q = CommonUtility.Util.DictToUrl(diParams);
            }
        }
        else
        {
            // no purging. we just overwrite

            // get current query string.
            Dictionary<string, string> di = CommonUtility.Util.UrlToDict(HttpContext.Current.Request.ServerVariables["QUERY_STRING"]);

            // set new values from params
            foreach (KeyValuePair<string, string> kvp in diParams)
            {
                di[kvp.Key] = kvp.Value;
            }

            q = CommonUtility.Util.DictToUrl(di);
        }

        string real_script_name = WebUtil.GetRealScriptName();

        return string.Format("{0}{1}{2}"
                , WebUtil.GetBaseUrl().TrimEnd(new char[] { '/' })
                , real_script_name
                , (q == "") ? "" : "?" + q
                );
    }

    public static string GetMyUrl(string UrlParams)
    {
        string q = UrlParams.Trim();

        string real_script_name = WebUtil.GetRealScriptName();

        return string.Format("{0}{1}{2}"
                , WebUtil.GetBaseUrl().TrimEnd(new char[] { '/' })
                , real_script_name
                , (q == "") ? "" : "?" + q
                );
    }

    public static string GetRealScriptName()
    {
        string default_scriptname = HttpContext.Current.Request.ServerVariables["SCRIPT_NAME"];

        string sc = HttpContext.Current.Request.ServerVariables["SCRIPT_NAME"];

        if (HttpContext.Current.Request.ApplicationPath != "/")
        {
            if (sc.ToUpper().StartsWith(HttpContext.Current.Request.ApplicationPath.ToUpper()))
            {
                default_scriptname = sc.Remove(0, HttpContext.Current.Request.ApplicationPath.Length);

            }
        }

        return default_scriptname;
    }

    /// <summary>
    /// gets the current base url of the web application. always returns a trailing slash.
    /// </summary>
    /// <returns></returns>
    public static string GetBaseUrl()
    {
        // for instance:
        //      http://localhost:55296/ZeusWeb/testing.aspx ->  http://localhost:55296/ZeusWeb/
        //      http://dev.zeus/testing.aspx ->                 http://dev.zeus/

        string key_name = "MPS.GetBaseUrl";

        if (HttpContext.Current == null)
        {
            throw new Exception("This function requires HttpContext.Current");
        }

        if (!(HttpContext.Current.Items[key_name] != null
                && HttpContext.Current.Items.Contains(key_name) == true
                && HttpContext.Current.Items[key_name].ToString() != ""))
        {
            string protocol = WebUtil.GetProtocol();

            string application = HttpContext.Current.Request.ApplicationPath;

            if (!application.EndsWith("/"))
            {
                application += "/";
            }

            // if session is being passed thru the url, then we need to keep the SessionID.
            // see: http://msdn.microsoft.com/en-us/library/system.web.httpresponse.applyapppathmodifier.aspx
            application = HttpContext.Current.Response.ApplyAppPathModifier(application);

            HttpContext.Current.Items[key_name] = String.Format("{0}{1}{2}", protocol, HttpContext.Current.Request.ServerVariables["HTTP_HOST"], application);
        }

        return HttpContext.Current.Items[key_name].ToString();


    }

    /// <summary>
    /// are we using http or https?
    /// </summary>
    /// <returns></returns>
    public static string GetProtocol()
    {
        return (Convert.ToInt32(HttpContext.Current.Request.ServerVariables["SERVER_PORT_SECURE"]) == 1) ? "https://" : "http://";
    }

    public static bool IsMacOS(string userAgent)
    {
        bool ret = false;

        try
        {
            var osInfo = userAgent.Split(new Char[] { '(', ')' })[1];
            ret = osInfo.Contains("Mac_PowerPC") || osInfo.Contains("Macintosh");
        }
        catch
        {
            ret = false;
        }

        return ret;
    }

    public static void FillPrivateLabel()
    {
        string hostheader = HttpContext.Current.Request.ServerVariables["HTTP_HOST"].ToString().ToUpper();
        UserSessions.PL = hostheader;

        // PXP-10181 RThakur Dynamic Footer Message
        UserSessions.CurrentFooterMessage = null;
        UserSessions.CurrentFooterMessage = DataApp.Instance.GetPortalFooterMessage(4);

        //UserSessions.PL = "amcard";

        if (UserSessions.PL != null)
        {
            UserSessions.CurrentPrivateLabel = PaymentXP.DataObjects.DataAccess.DataMerchantAppDao.GetPrivateLabelByUrl(UserSessions.PL.ToUpper());

            if (UserSessions.CurrentPrivateLabel != null)
                UserSessions.PrivateLabelUID = UserSessions.CurrentPrivateLabel.UID;
        }
    }


    public static bool ValidPwdChange(PwdChangeConfig pwdConfig, out string url)
    {
        if (pwdConfig != null && pwdConfig.PwdChangeDays)
        {
            if (!pwdConfig.AdminUser && pwdConfig.AutoReviewParam != string.Empty)
            {
                url = "~/FormProfile/frmChangePassword.aspx" + pwdConfig.AutoReviewParam;
                return false;
            }

            else if (!pwdConfig.AdminUser && pwdConfig.ReviewParam != "")
            {
                url = "~/FormProfile/frmChangePassword.aspx" + pwdConfig.ReviewParam;
                return false;
            }
            else
            {
                url = "~/FormProfile/frmChangePassword.aspx?Redirect=true";
                return false;
            }
        }
        url = string.Empty;
        return true;
    }

    public static void ApplicationUserDeviceSession(int portalId)
    {
        //get the cookie deviceid
        var deviceIdCookie = HttpContext.Current.Request.Cookies[CookieName.DeviceId];
        if (deviceIdCookie == null || string.IsNullOrEmpty(deviceIdCookie.Value))
        {
            //generate a new unique deviceid
            Crypto crypto = new Crypto();
            var value = crypto.Encrypt(DateTime.Now.Ticks + Guid.NewGuid().ToString());

            deviceIdCookie = new HttpCookie(CookieName.DeviceId, value)
            {
                Expires = DateTime.Now.AddYears(100)
            };

            HttpContext.Current.Response.Cookies.Add(deviceIdCookie);
        }

        UserSessions.DeviceId = deviceIdCookie.Value;

        //get the current user
        if (UserSessions.CurrentUser != null)
        {
            //get the cookie for the session user
            var sessionCookieName = CookieName.UserDeviceSession(UserSessions.CurrentUser.UserID, portalId);
            var sessionCookie = HttpContext.Current.Request.Cookies[sessionCookieName];

            //validate in database if cookie session still valid
            if (sessionCookie != null && !LogonTokenFacade.IsValidUserDeviceSession(sessionCookie.Value, UserSessions.PortalID, UserSessions.PortalUID, UserSessions.CurrentUser.UserID, UserSessions.CurrentUser.UID, false))
            {
                //logout
                UserSessions.CurrentUser = null;
                FormsAuthentication.SignOut();
                DeleteCookie(sessionCookieName);
                HttpContext.Current.Response.Redirect("~/frmLogin.aspx");
            }
        }
    }

    public static void DeleteCookie(string cookieName)
    {
        var cookie = new HttpCookie(cookieName)
        {
            Expires = DateTime.Now.AddDays(-1)
        };
        HttpContext.Current.Response.Cookies.Add(cookie);
    }
}