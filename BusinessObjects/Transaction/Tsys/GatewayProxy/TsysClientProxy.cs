using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using PaymentXP.BusinessObjects.Logging;

namespace Tsys.GatewayProxy
{
    class RequestObject
    {
        public RequestObject(string req)
        {
            this.Request = req;
        }

        public string Request;
    }

    class TsysClientProxy
    {
        private static string _URL = string.Empty;

        public TsysClientProxy(string url)
        {
          
            try
            {
                // Amit 12/06/2017
                // PXP-2986 TLS1.2:  Apex-Agent Portal
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                _URL = url;
            }
            catch (Exception ex)
            {


            }
        }

        public TsysClientProxy()
        {
            try
            {
                // Amit 12/06/2017
                // PXP-2986 TLS1.2:  Apex-Agent Portal
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            {


            }

        }

        public string CallGateWayProxy(string request)
        {
            string response = string.Empty;
            try
            {
                RequestObject reqobj = new RequestObject(Base64Encode(request));
                string json = ConvertToJSON(reqobj);

                XPLogger.TsysLog.Info("Calling WebAPI to post the request string...");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(_URL);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    response = result.ToString();
                }

                return Base64Decode(response);
            }

            catch (Exception exc)
            {
                XPLogger.TsysLog.ErrorFormat("An Exception has occurred in API Call, {0}", exc.Message);
                XPLogger.TsysLog.ErrorFormat("Stack Trace: {0}", exc.StackTrace);

                return response;
            }
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        private static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private Stream GenerateStreamFromString(string s)
        {
            MemoryStream stream = new MemoryStream();
            StreamWriter writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        private string ConvertToJSON(object obj)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            string json = js.Serialize(obj);
            return json;
        }
    }
}
