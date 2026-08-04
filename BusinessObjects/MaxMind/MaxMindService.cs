using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.XPath;

namespace PaymentXP.BusinessObjects
{
    public class MaxMindService
    {
        string m_URL = string.Empty;

        public MaxMindService(string url)
        {
            try
            {
                // Fady Massoud 11/14/2017
                // PXP-2980 TLS1.2:  Webhost
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                m_URL = (url.Length <= 0) ? "https://minfraud1.maxmind.com/app/ccv2r?" : url;
            }
            catch (Exception exc)
            {

            }
        }

        public MaxMindResponse CheckTransaction(MaxMindRequest request)
        {
            MaxMindResponse response = new MaxMindResponse();

            string postdata = this.BuildRequestData(request);

            string httpresp = this.HttpPost(this.m_URL, postdata);

            string[] strArray = httpresp.Split(new char[] { ';' });

            Dictionary<string, string> dic = new Dictionary<string, string>();

            foreach (string str in strArray)
            {
                string[] kvp = str.Split(new char[] { '=' });
                dic.Add(kvp[0], kvp[1]);
            }


            string value;

            if (!string.IsNullOrEmpty(httpresp))
                response.mmResponse = httpresp;

            if (dic.TryGetValue("countryMatch", out value))
                response.countryMatch = ConvertResult(value);

            dic.TryGetValue("countryCode", out response.countryCode);

            if (dic.TryGetValue("highRiskCountry", out value))
                response.highRiskCountry = ConvertResult(value);

            if (dic.TryGetValue("distance", out value))
                response.distance = Convert2Int(value);

            dic.TryGetValue("ip_region", out response.ip_region);
            dic.TryGetValue("ip_city", out response.ip_city);

            if (dic.TryGetValue("ip_latitude", out value))
                response.ip_latitude = Convert2Dec(value);

            if (dic.TryGetValue("ip_longitude", out value))
                response.ip_longitude = Convert2Dec(value);

            dic.TryGetValue("ip_isp", out response.ip_isp);
            dic.TryGetValue("ip_org", out response.ip_org);

            if (dic.TryGetValue("anonymousProxy", out value))
                response.anonymousProxy = ConvertResult(value);

            if (dic.TryGetValue("proxyScore", out value))
                response.proxyScore = Convert2Dec(value);

            if (dic.TryGetValue("isTransProxy", out value))
                response.isTransProxy = ConvertResult(value);

            if (dic.TryGetValue("freeMail", out value))
                response.freeMail = ConvertResult(value);

            if (dic.TryGetValue("carderEmail", out value))
                response.carderEmail = ConvertResult(value);

            if (dic.TryGetValue("highRiskUsername", out value))
                response.highRiskUsername = ConvertResult(value);

            if (dic.TryGetValue("highRiskPassword", out value))
                response.highRiskPassword = ConvertResult(value);

            if (dic.TryGetValue("binMatch", out value))
                response.binMatch = ConvertResult(value);

            dic.TryGetValue("binCountry", out response.binCountry);

            if (dic.TryGetValue("binNameMatch", out value))
                response.binNameMatch = ConvertResult(value);

            dic.TryGetValue("binName", out response.binName);

            if (dic.TryGetValue("binPhoneMatch", out value))
                response.binPhoneMatch = ConvertResult(value);

            dic.TryGetValue("binPhone", out response.binPhone);

            if (dic.TryGetValue("custPhoneInBillingLoc", out value))
                response.custPhoneInBillingLoc = ConvertResult(value);

            if (dic.TryGetValue("shipForward", out value))
                response.shipForward = ConvertResult(value);

            if (dic.TryGetValue("cityPostalMatch", out value))
                response.cityPostalMatch = ConvertResult(value);

            if (dic.TryGetValue("shipCityPostalMatch", out value))
                response.shipCityPostalMatch = ConvertResult(value);

            if (dic.TryGetValue("score", out value))
                response.score = Convert2Dec(value);

            dic.TryGetValue("explanation", out response.explanation);

            if (dic.TryGetValue("riskScore", out value))
                response.riskScore = Convert2Dec(value);

            dic.TryGetValue("queriesRemaining", out response.queriesRemaining);
            dic.TryGetValue("maxmindID", out response.maxmindID);
            dic.TryGetValue("err", out response.err);

            return response;
        }

        private int Convert2Int(string result)
        {
            int i = -1;

            if (!string.IsNullOrEmpty(result))
                i = Convert.ToInt32(result);


            return i;
        }

        private decimal Convert2Dec(string result)
        {
            decimal d = -1;

            if (!string.IsNullOrEmpty(result))
                d = Convert.ToDecimal(result);


            return d;
        }

        private int ConvertResult(string result)
        {
            int i = -1;

            switch (result.ToUpper())
            {
                case "NO":
                    i = 0;
                    break;
                case "YES":
                    i = 1;
                    break;
                case "NOTFOUND":
                    i = 2;
                    break;
                case "NA":
                    i = 3;
                    break;
            }

            return i;
        }

        private string BuildRequestData(MaxMindRequest request)
        {
            StringBuilder sb = new StringBuilder();

            //required fields
            sb.Append("license_key="); sb.Append(ConfigurationManager.AppSettings["license_key"]); sb.Append("&");
            sb.Append("i="); sb.Append(request.i); sb.Append("&");
            sb.Append("city="); sb.Append(request.city); sb.Append("&");
            sb.Append("region="); sb.Append(request.region); sb.Append("&");
            sb.Append("postal="); sb.Append(request.postal); sb.Append("&");
            sb.Append("country="); sb.Append(request.country); sb.Append("&");

            //optional fields
            if (!String.IsNullOrEmpty(request.domain))
            { sb.Append("domain="); sb.Append(request.domain); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.bin))
            { sb.Append("bin="); sb.Append(request.bin); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.binName))
            { sb.Append("binName="); sb.Append(request.binName); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.binPhone))
            { sb.Append("binPhone="); sb.Append(request.binPhone); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.custPhone))
            { sb.Append("custPhone="); sb.Append(request.custPhone); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.requested_type))
            { sb.Append("requested_type="); sb.Append(request.requested_type); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.forwardedIP))
            { sb.Append("forwardedIP="); sb.Append(request.forwardedIP); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.emailMD5))
            { sb.Append("emailMD5="); sb.Append(request.emailMD5); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.usernameMD5))
            { sb.Append("usernameMD5="); sb.Append(request.usernameMD5); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.passwordMD5))
            { sb.Append("passwordMD5="); sb.Append(request.passwordMD5); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.shipAddr))
            { sb.Append("shipAddr="); sb.Append(request.shipAddr); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.shipCity))
            { sb.Append("shipCity="); sb.Append(request.shipCity); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.shipRegion))
            { sb.Append("shipRegion="); sb.Append(request.shipRegion); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.shipPostal))
            { sb.Append("shipPostal="); sb.Append(request.shipPostal); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.shipCountry))
            { sb.Append("shipCountry="); sb.Append(request.shipCountry); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.txnID))
            { sb.Append("txnID="); sb.Append(request.txnID); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.sessionID))
            { sb.Append("sessionID="); sb.Append(request.sessionID); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.user_agent))
            { sb.Append("user_agent="); sb.Append(request.user_agent); sb.Append("&"); }

            if (!String.IsNullOrEmpty(request.accept_language))
            { sb.Append("accept_language="); sb.Append(request.accept_language); sb.Append("&"); }




            return sb.ToString();
        }

        private string HttpPost(string uri, string parameters)
        {
            WebRequest webRequest = WebRequest.Create(uri);
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.Method = "POST";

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
    }
}
