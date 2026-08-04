using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using PaymentXP.BusinessObjects.Logging;
using Paysafe.RapidConnect.Utility;

namespace PaymentXP.BusinessObjects.RapidConnect.GatewayProxy
{
   
    class RCClientProxy
    {
        private static string _URL = string.Empty;

        public RCClientProxy(string url)
        {
          
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                _URL = url;
            }
            catch (Exception ex)
            {


            }
        }

        public RCClientProxy()
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            {


            }

        }

        public ResponseCC CallGateWayProxy(CreditCardTransaction transaction)
        {
            ResponseCC response = new ResponseCC();

            try
            {
                string json = ConvertToJson(transaction);

                RCLogger.RapidConnectLog.Info("Calling WebAPI to post the request string...");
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
                    string jsonResponse = result.ToString();
                    response = ConvertToObject(jsonResponse);
                }

                return response;

            }

            catch (Exception exc)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred in API Call, {0}", exc.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", exc.StackTrace);

                return response;
            }
        }
        
        private string ConvertToJson(object obj)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            string json = js.Serialize(obj);
            return json;
        }


        private ResponseCC ConvertToObject(string jsonResponse)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();           
            ResponseCC respObject = js.Deserialize<ResponseCC>(jsonResponse);

            return respObject;
        }

    }
}
