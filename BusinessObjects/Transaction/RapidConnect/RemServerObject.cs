using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using PaymentXP.BusinessObjects.Logging;
using Paysafe.RapidConnect.Utility;

namespace PaymentXP.BusinessObjects.RapidConnect
{
    public class RemServerObject : MarshalByRefObject
    {
        private static string filePath = Util.GetConfigFilePath("RapidConnectCofig");
        private static char FS = (char)28;
        private static char GS = (char)29;

        public RemServerObject()
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception exc)
            {

            }
        }

        public string SendRequest(string request)
        {
            RCLogger.RapidConnectLog.InfoFormat("RapidConnect Request String: {0}", MaskData(request));
            
            string postUrl =  Util.GetConfigValue(filePath, "RapidConnectPostUrl");
            RCLogger.RapidConnectLog.InfoFormat("RapidConnect Post URL: {0}", postUrl);
            
            string response = this.HttpPost(postUrl, request);
            RCLogger.RapidConnectLog.InfoFormat("RapidConnect Response String: {0}", response);

            return response;
        }

        private string HttpPost(string uri, string parameters)
        {
            HttpWebRequest webRequest = null;

            try
            {
                #region " Post Request "

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                Uri uriRC = new Uri(uri);

                webRequest = (HttpWebRequest)WebRequest.Create(uriRC);
                webRequest.Method = "POST";

                webRequest.ContentType = "x-Visa-II/x-auth";
                webRequest.ContentLength = parameters.Length;

                byte[] byteArray = Encoding.UTF8.GetBytes(parameters);

                Stream postStream = webRequest.GetRequestStream();
                postStream.Write(byteArray, 0, parameters.Length);
                postStream.Close();

                #endregion
            }
            catch (WebException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred while Sending Request on RapidConnect Post URL, Exception Type:{0}, Exception Message: {1}", ex.GetType(), ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                return null;
            }

            try // Get the Response
            {
                if (webRequest == null)
                {
                    RCLogger.RapidConnectLog.Error("There is an Error in the response received from RapidConnect.");
                    return null;
                }
                else
                {
                    WebResponse webResponse = webRequest.GetResponse();

                    if (webResponse == null)
                        return null;

                    StreamReader sr = new StreamReader(webResponse.GetResponseStream());
                    return sr.ReadToEnd().Trim();
                }
            }
            catch (WebException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred while reading the response from RapidConnect Post URL, Exception Type:{0}, Exception Message: {1}", ex.GetType(),ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                return null;
            }
        }

        private static string MaskData(string request)
        {
            try
            {
                RCLogger.RapidConnectLog.InfoFormat("Transaction Seq Number: {0}", request.Substring(57, 4));

                int index = request.IndexOf(FS);
                string G1 = request.Substring(0, index);
                string CustomerDataFiled = G1.Substring(65, index - 65);
                
                request.Replace(request.Substring(65, index - 65), MaskCustomerDataField(CustomerDataFiled));

                return MaskCVV(request.Substring(0, G1.Length - CustomerDataFiled.Length) + MaskCustomerDataField(CustomerDataFiled) + request.Substring(index));
            }

            catch(Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred while Masking the confidential information: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                return string.Empty;
            }
        }

        private static string MaskCVV(string request)
        {
            try
            {
                int TotalLength = request.Length;
                int PreviousLength = 0;
                bool CVVFound = false;
                string CVVMaskedString = string.Empty;
                string BaseGroupString = String.Empty;

                List<int> GSIndexes = new List<int>();

                //To find the G3V007 we will need to break the string by the group seperators.
                for (int i = request.IndexOf(GS); i > -1; i = request.IndexOf(GS, i + 1))
                {
                    // for loop end when i=-1 (GS not found)
                    GSIndexes.Add(i);
                }

                //The Base string is before the first Index.
                BaseGroupString = request.Substring(0, GSIndexes[0]);

                //Try to find the G3V007 in the groups which we parsed by group seperators.
                foreach (int index in GSIndexes)
                {
                    if (!CVVFound)
                    {
                        string match = request.Substring(PreviousLength, index - PreviousLength);
                        PreviousLength += index - PreviousLength;
                        if (match.Substring(1, 3).Equals("007"))
                        {
                            CVVMaskedString = request.Substring(0, index - 9) + match.Substring(1, 5) + "****" + request.Substring(index, request.Length - (index + 9));
                            CVVFound = true;
                            break;
                        }
                    }
                }

                //sometimes the G3V007 may be the first G3 in the request string, in that case we will need to go back 9 places.
                //G3v007 is a group which is always present we need not owrry about the lenth.
                if (!CVVFound)
                {
                    CVVMaskedString = request.Substring(0, BaseGroupString.Length - 9) + BaseGroupString.Substring(BaseGroupString.Length - 9, 5) + "****" + request.Substring(BaseGroupString.Length, request.Length - BaseGroupString.Length);
                }

                return CVVMaskedString;
            }

            catch(Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred while Masking the CVV {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                
                return string.Empty;
            }
        }

        private static string MaskCustomerDataField(string customerdata)
        {
            try
            {
                if (customerdata.Length > 4)
                {
                    return
                        string.Concat(
                            "".PadLeft(12, '*'),
                            customerdata.Substring(customerdata.Length - 4)
                    );
                }
                else
                {
                    return customerdata;
                }
            }

            catch(Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception has occurred while Masking the CardNumber {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                
                return string.Empty;
            }
        }
    }
}
