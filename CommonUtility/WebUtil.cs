using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;

namespace CommonUtility
{
    public class WebUtil
    {

        /// <summary>
        /// PXP-16577 Fady Massoud 03-31-2021
        /// Prevent Host Header Attack - Password Reset Poisoning
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentBaseURL()
        {
            return ConfigurationManager.AppSettings["BaseURL"] != null ? ConfigurationManager.AppSettings["BaseURL"].ToString() : string.Empty;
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
        ///  PXP-16577 Fady Massoud 03-31-2021
        ///  Prevent Host Header Attack - Password Reset Poisoning
        /// </summary>
        /// <returns></returns>
        public static string GetConfigBaseURL()
        {
            string _return = string.Empty;
            try
            {
                string protocol = HttpContext.Current.Request.Url.Scheme + Uri.SchemeDelimiter;

                string application = HttpContext.Current.Request.ApplicationPath;

                if (!application.EndsWith("/"))
                {
                    application += "/";
                }

                // if session is being passed thru the url, then we need to keep the SessionID.
                // see: http://msdn.microsoft.com/en-us/library/system.web.httpresponse.applyapppathmodifier.aspx
                application = HttpContext.Current.Response.ApplyAppPathModifier(application);

                _return = String.Format("{0}{1}{2}", protocol, GetCurrentBaseURL(), application);
            }
            catch { }
            return _return;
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


        /// <summary>
        /// this method gets the client ip address by first checking the True-Client-IP http header
        /// to see if the client's request was forwarded by a proxy or in our case Akamai (DDoS mitigator).
        /// if there's no ip address specified in True-Client-IP, then fall back to HTTP_X_FORWARDED_FOR or REMOTE_ADDR to
        /// get the client's ip address
        /// </summary>
        /// <param name="c">the HttpRequest</param>
        /// <returns></returns>
        public static string GetTrueClientIP(HttpRequest Request)
        {
            //first account for nulls, if we have any nulls then return an empty string


            if (Request == null)
                return "";

            if (Request.ServerVariables == null)
                return "";

            try
            {
                string ips = Request.ServerVariables["True-Client-IP"];
                if (!string.IsNullOrEmpty(ips))
                {
                    return ips;
                }

                ips = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (!string.IsNullOrEmpty(ips))
                {
                    return ips.Split(',')[0];
                }



                ips = Request.ServerVariables["REMOTE_ADDR"];
                if (!string.IsNullOrEmpty(ips))
                {
                    return ips;
                }
            }
            catch
            {
                //there shouldn't be an exception within the try block.
                //i'm just playing it safe and suppressing the exception
                //so we don;t break production code. we'll return an
                //empty string if this method can't find an ip address
                //or if for some unforeseen reason the try throws an exception
            }

            return "";

        }

        public static string GetSSLProtocol(HttpRequest Request)
        {
            //first account for nulls, if we have any nulls then return an empty string


            if (Request == null)
                return "";

            if (Request.ServerVariables == null)
                return "";

            try
            {
                string sslProtocol = Request.ServerVariables["EdgeConnect-SSL-Protocol"];
                if (!string.IsNullOrEmpty(sslProtocol))
                {
                    return sslProtocol;
                }

            }
            catch
            {
                //there shouldn't be an exception within the try block.
                //i'm just playing it safe and suppressing the exception
                //so we don;t break production code. we'll return an
                //empty string if this method can't find a protocal on transaction address
                //or if for some unforeseen reason the try throws an exception
            }

            return "";

        }

        public static string GetSSLCipher(HttpRequest Request)
        {
            //first account for nulls, if we have any nulls then return an empty string


            if (Request == null)
                return "";

            if (Request.ServerVariables == null)
                return "";

            try
            {
                string sslCipher = Request.ServerVariables["EdgeConnect-SSL-Cipher"];
                if (!string.IsNullOrEmpty(sslCipher))
                {
                    return sslCipher;
                }

            }
            catch
            {
                //there shouldn't be an exception within the try block.
                //i'm just playing it safe and suppressing the exception
                //so we don;t break production code. we'll return an
                //empty string if this method can't find a cipher on transaction 
                //or if for some unforeseen reason the try throws an exception
            }

            return "";

        }

        public static string GetAkamaiSessionID(HttpRequest Request)
        {
            //first account for nulls, if we have any nulls then return an empty string


            if (Request == null)
                return "";

            if (Request.ServerVariables == null)
                return "";

            try
            {
                string akamaiSessionID = Request.ServerVariables["X-EdgeConnect-Session-Id"];
                if (!string.IsNullOrEmpty(akamaiSessionID))
                {
                    return akamaiSessionID;
                }

            }
            catch
            {
                //there shouldn't be an exception within the try block.
                //i'm just playing it safe and suppressing the exception
                //so we don;t break production code. we'll return an
                //empty string if this method can't find a akamai session ID on transaction 
                //or if for some unforeseen reason the try throws an exception
            }

            return "";

        }

        /// <summary>
        /// this method gets the client ip address by first checking the HTTP_X_FORWARDED_FOR http header
        /// to see if the client's request was forwarded by a proxy or in our case Akamai (DDoS mitigator).
        /// if there's no ip address specified in HTTP_X_FORWARDED_FOR, then fall back to REMOTE_ADDR to
        /// get the client's ip address
        /// </summary>
        /// <param name="c">the current httpcontext</param>
        /// <returns></returns>
        public static string GetClientIP(HttpContext c)
        {
            //first account for nulls, if we have any nulls then return an empty string
            if (c == null)
                return "";

            if (c.Request == null)
                return "";

            if (c.Request.ServerVariables == null)
                return "";

            try
            {
                string ips = c.Request.ServerVariables["True-Client-IP"];
                if (!string.IsNullOrEmpty(ips))
                {
                    return ips;
                }

                ips = c.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

                if (!string.IsNullOrEmpty(ips))
                {
                    return ips.Split(',')[0];
                }

                ips = c.Request.ServerVariables["REMOTE_ADDR"];

                if (!string.IsNullOrEmpty(ips))
                {
                    return ips;
                }
            }
            catch
            {
                //there shouldn't be an exception within the try block.
                //i'm just playing it safe and suppressing the exception
                //so we don;t break production code. we'll return an
                //empty string if this method can't find an ip address
                //or if for some unforeseen reason the try throws an exception
            }

            return "";

        }

        public static void Logout()
        {
            HttpContext.Current.Session.Clear();
            FormsAuthentication.SignOut();
            if (HttpContext.Current.Request.Cookies["okta"] != null)
            {
                HttpContext.Current.Response.Cookies["okta"].Expires = DateTime.Now.AddDays(-1);
            }
        }

        private static string _BIGipCookie = string.Empty;

        /// <summary>
        /// Retrieves a single name from Request.Cookies
        /// </summary>
        public static string BIGipName
        {
            get
            {
                if (_BIGipCookie.Equals(string.Empty))
                {
                    string[] cookies = HttpContext.Current.Request.Cookies.AllKeys;
                    foreach (string keyName in cookies)
                        if (keyName.Contains("BIGip"))
                        {
                            HttpCookie cookie = HttpContext.Current.Request.Cookies[keyName];
                            if (cookie != null)
                                if (!String.IsNullOrEmpty(cookie.Name))
                                {
                                    _BIGipCookie = Uri.UnescapeDataString(cookie.Name);
                                    return _BIGipCookie;
                                }
                        }
                    return string.Empty;
                }
                else
                    return _BIGipCookie;
            }

        }

        /// <summary>
        /// Retrieves a single value from Request.Cookies
        /// </summary>
        public static string GetFromCookie(string cookieName, string keyName)
        {
            HttpCookie cookie = HttpContext.Current.Request.Cookies[cookieName];
            if (cookie != null)
            {
                string val = (!String.IsNullOrEmpty(keyName)) ? cookie[keyName] : cookie.Value;
                if (!String.IsNullOrEmpty(val)) return Uri.UnescapeDataString(val);
            }
            return string.Empty;
        }
    }
}
