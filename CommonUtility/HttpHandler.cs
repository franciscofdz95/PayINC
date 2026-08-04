using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Linq;
using System.Web.UI.DataVisualization.Charting;

namespace CommonUtility
{
    public class HttpHandler
    {
        static Crypto crypto = new Crypto();
        public HttpHandler()
        {
            try
            {
                // Fady Massoud 11/14/2017
                // PXP-2980 TLS1.2:  Webhost
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception exc)
            {

            }
        }

        public static string HttpPost(string uri, string parameters, Dictionary<string, string> diHeaders, string PostOrGet, string content_type)
        {

            WebRequest webRequest = WebRequest.Create(uri);

            if (string.IsNullOrEmpty(content_type))
            {
                webRequest.ContentType = "application/x-www-form-urlencoded";
            }
            else
            {
                webRequest.ContentType = content_type;
            }

            if (CommonUtility.Util.if_s(PostOrGet).ToLower() == "post")
            {
                webRequest.Method = "POST";
            }
            else
            {
                webRequest.Method = "GET";
            }


            if (diHeaders != null && diHeaders.Count > 0)
            {
                foreach (KeyValuePair<string, string> kvp in diHeaders)
                {
                    webRequest.Headers.Add(kvp.Key, kvp.Value);
                }
            }

            byte[] bytes = Encoding.ASCII.GetBytes(parameters);

            Stream os = null;

            try // Send the Post
            {
                webRequest.ContentLength = bytes.Length;   // Count bytes to send
                os = webRequest.GetRequestStream();
                os.Write(bytes, 0, bytes.Length);          // Send it
            }
            catch (WebException ex)
            {
                throw ex;
            }
            finally
            {
                if (os != null)
                {
                    os.Close();
                }
            }

            try // Get the Response
            {
                WebResponse webResponse = webRequest.GetResponse();

                if (webResponse == null)
                {
                    return null;
                }

                StreamReader sr = new StreamReader(webResponse.GetResponseStream());

                return sr.ReadToEnd().Trim();
            }
            catch (WebException ex)
            {
                throw ex;
            }
        }

        public static string HttpPost(string uri, string parameters, Dictionary<string, string> diHeaders, string PostOrGet)
        {
            return HttpPost(uri, parameters, diHeaders, PostOrGet, null);
        }

        public static string HttpPost(string uri, string parameters, Dictionary<string, string> diHeaders)
        {
            return HttpPost(uri, parameters, diHeaders, "POST", null);
        }

        public static string HttpPost(string uri, string parameters)
        {
            return HttpPost(uri, parameters, null, "POST", null);
        }

        public static byte[] HttpPostGetBinary(string uri, string parameters, Dictionary<string, string> diHeaders, string PostOrGet, string content_type)
        {
            WebRequest webRequest = WebRequest.Create(uri);

            if (string.IsNullOrEmpty(content_type))
            {
                webRequest.ContentType = "application/x-www-form-urlencoded";
            }
            else
            {
                webRequest.ContentType = content_type;
            }

            if (CommonUtility.Util.if_s(PostOrGet).ToLower() == "post")
            {
                webRequest.Method = "POST";
            }
            else
            {
                webRequest.Method = "GET";
            }


            if (diHeaders != null && diHeaders.Count > 0)
            {
                foreach (KeyValuePair<string, string> kvp in diHeaders)
                {
                    webRequest.Headers.Add(kvp.Key, kvp.Value);
                }
            }

            byte[] bytes = Encoding.ASCII.GetBytes(parameters);

            Stream os = null;

            try // Send the Post
            {
                webRequest.ContentLength = bytes.Length;   // Count bytes to send

                if (webRequest.Method == "POST")
                {
                    os = webRequest.GetRequestStream();
                    os.Write(bytes, 0, bytes.Length);          // Send it
                }
            }
            catch (WebException ex)
            {
                throw ex;
            }
            finally
            {
                if (os != null)
                {
                    os.Close();
                }
            }

            try // Get the Response
            {
                WebResponse webResponse = webRequest.GetResponse();

                if (webResponse == null)
                {
                    return null;
                }


                return ReadFully(webResponse.GetResponseStream());

            }
            catch (WebException ex)
            {
                throw ex;
            }
        }


        public static byte[] ReadFully(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }

        public enum eRestVerb
        {
            GET,
            POST,
            PUT,
            DELETE
        }

        //public enum eRestContentType
        //{
        //    APPLICATION_X_WWW_FORM_URLENCODED,
        //    APPLICATION_XML,
        //    APPLICATION_JSON,
        //    MULTIPART_FORM_DATA,
        //    TEXT_HTML,
        //    TEXT_PLAIN
        //}



        public static string RestCommand(string uri, string parameters, Dictionary<string, string> diHeaders, eRestVerb eVerb, string content_type)
        {

            string result = "";

            HttpWebRequest webRequest = WebRequest.Create(uri) as HttpWebRequest;

            webRequest.Accept = content_type; // VERY IMPORTANT!!!
            webRequest.Method = eVerb.ToString();

            AddHeaders(webRequest, diHeaders);

            if (webRequest.Method == "GET")
            {
                webRequest.Credentials = CredentialCache.DefaultCredentials;

                using (HttpWebResponse resp = webRequest.GetResponse() as HttpWebResponse)
                {
                    StreamReader reader = new StreamReader(resp.GetResponseStream());
                    result = reader.ReadToEnd();
                }
            }
            else
            {
                byte[] bytes = Encoding.UTF8.GetBytes(parameters);

                webRequest.ContentLength = bytes.Length;
                webRequest.ContentType = CommonUtility.Util.if_s(content_type, "application/x-www-form-urlencoded");

                using (Stream post = webRequest.GetRequestStream())
                {
                    post.Write(bytes, 0, bytes.Length);
                }

                try
                {
                    using (var response = (HttpWebResponse)webRequest.GetResponse())
                    {
                        StreamReader reader = new StreamReader(response.GetResponseStream());
                        result = reader.ReadToEnd();

                    }
                }
                catch //(Exception ex)
                {

                }
            }

            return result;

        }
        public static HttpCookie CreateOrUpdateCookieToken(string name, string value, DateTimeIntervalType interval = DateTimeIntervalType.Days, int period = 1, bool showExpirationCookie = false, bool encryptName = false)
        {
            DateTime? expirationDate = null;
            string token = Security.CreateTokenData(value, period: period, interval: interval);
            if (showExpirationCookie)
                expirationDate = DateTimeUtil.AddDate(period, interval, DateTime.UtcNow);

            return CreateCookie(name, token, encryptName: encryptName, expirationDate: expirationDate);
        }
        public static string[] GetCookieToken(HttpCookieCollection cookies, string name, bool encryptName = false)
        {
            string cookieName = encryptName ? crypto.Encrypt(name) : name;

            string cookieValue = string.Empty;
            if (cookies.AllKeys.Contains(cookieName))
                cookieValue = cookies[cookieName].Value;

            return string.IsNullOrEmpty(cookieValue) ? new string[0] : Security.GetTokenValue(cookieValue);
        }
        public static void DeleteCookie(HttpRequest Request, string name, bool encryptName = false)
        {
            string cookieName = encryptName ? crypto.Encrypt(name) : name;

            if (Request.Cookies.AllKeys.Contains(cookieName))
                Request.Cookies.Remove(cookieName);
        }
        public static HttpCookie CreateCookie(string name, string value, bool encryptName = false, bool encryptValue = false, DateTime? expirationDate = null)
        {
            string cookieName = encryptName ? crypto.Encrypt(name) : name;
            string cookieValue = encryptValue ? crypto.Encrypt(value) : value;
            var cookie = new HttpCookie(cookieName, cookieValue) 
            { 
                Expires = expirationDate == null ? new DateTime() : (DateTime)expirationDate
            };
            return cookie;
        }
        public static string GetCookieValue(HttpCookieCollection cookies, string name, bool encryptName = false, bool encryptValue = false)
        {
            string cookieName = encryptName ? crypto.Encrypt(name) : name;

            string cookieValue = string.Empty;
            if (cookies.AllKeys.Contains(cookieName))
            {
                var value = cookies[cookieName].Value;

                if (encryptValue && !string.IsNullOrEmpty(value))
                    cookieValue = crypto.Decrypt(cookieValue);
                else 
                    cookieValue = value;
            }

            return cookieValue;
        }
        private static void AddHeaders(WebRequest webRequest, Dictionary<string, string> diHeaders)
        {
            if (webRequest != null && diHeaders != null && diHeaders.Count > 0)
            {
                foreach (KeyValuePair<string, string> kvp in diHeaders)
                {
                    //the cases below are restricted headers while the default case are 
                    //allowable headers for WebRequest
                    switch (kvp.Key.Trim().ToLower())
                    {
                        case "accept":
                            break;

                        case "connection":
                            break;

                        case "content-length":
                            webRequest.ContentLength = Convert.ToInt64(kvp.Value);
                            break;

                        case "content-type":
                            webRequest.ContentType = kvp.Value;
                            break;

                        case "date":
                            break;

                        case "expect":
                            break;

                        case "host":
                            break;

                        case "if-modified-since":
                            break;

                        case "proxy-connection":
                            break;

                        case "range":
                            break;

                        case "referer":
                            break;

                        case "transfer-encoding":
                            break;

                        case "user-agent":
                            break;

                        default:
                            webRequest.Headers.Add(kvp.Key, kvp.Value);
                            break;
                    }
                }
            }

        }
        public static string GetQueryStringFromObject(object obj)
        {
            string queryString = string.Empty;
            var attributes = obj.GetType().GetProperties();
            foreach (var prop in attributes)
            {
                var value = prop.GetValue(obj);
                string valueString = value == null ? string.Empty : value.ToString();
                if (!string.IsNullOrEmpty(valueString))
                {
                    if (string.IsNullOrEmpty(queryString))
                        queryString += $"{prop.Name}={valueString}";
                    else
                        queryString += $"&{prop.Name}={valueString}";
                }
            }
            return queryString;
        }
    }


}
