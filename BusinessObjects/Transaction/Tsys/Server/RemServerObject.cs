using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using PaymentXP.BusinessObjects.Logging;
using Tsys1080Log = Tsys.Sierra1080.Logging;

namespace PaymentXP.BusinessObjects.Tsys
{
    public class RemServerObject : MarshalByRefObject
    {
        private static string filePath;
        private static string _TsysPostUrl;
        public static readonly MerchantAuthConfig FullAuthConfig;

        private static char FS = (char)28;
        private static char GS = (char)29;
        public static Tsys1080Log.ILogging _Log = new TsysXPLogging(XPLogger.TsysLog);

        static RemServerObject()
        {
            filePath = "";
            _TsysPostUrl = "";

            try
            {
                filePath = Util.GetConfigFilePath("TsysConfig");
                _TsysPostUrl = LoadConfigValue("TsysPostUrl");
                FullAuthConfig = new MerchantAuthConfig(LoadConfigValue("MerchantIdList"));

                if (FullAuthConfig.IsFullAuth)
                    _Log.Info("G3v067: Full Authorization enabled for ALL MasterCard transactions.");
                else if (FullAuthConfig.HasMerchants)
                    _Log.InfoFormat("G3v067: Full Authorization enabled for {0} merchant(s).", FullAuthConfig.MerchantCount);
                else
                    _Log.Info("G3v067: MerchantIdList is not configured or set to NONE. Default Auth Indicator U will be used.");
            }
            catch (Exception ex)
            {
                if (_Log != null)
                    _Log.ErrorFormat("Failed to initialize RemServerObject config: {0}", ex.Message);
                FullAuthConfig = new MerchantAuthConfig(null);
            }
        }

        private static string LoadConfigValue(string key)
        {
            try
            {
                string value = Util.GetConfigValue(filePath, key) ?? "";
                if (String.IsNullOrWhiteSpace(value))
                    _Log.WarnFormat("{0} is not configured in Tsys config.", key);
                return value;
            }
            catch (Exception ex)
            {
                _Log.ErrorFormat("Failed to load {0} from Tsys config: {1}", key, ex.Message);
                return "";
            }
        }

        public RemServerObject()
        {
            try
            {
                // Niranjan Poldesai 12/06/2017
                // PXP-2987 TLS1.2:  Insight
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception exc)
            {

            }
        }

        public string SendRequest(string request)
        {
            XPLogger.TsysLog.InfoFormat("TAS Request String: {0}", MaskData(request));

            //string postUrl = "https://ssltest2h.tsysacquiring.net/scripts/gateway.dll?transact";
            //string postUrl =  Util.GetConfigValue(filePath, "TsysPostUrl");
            _Log.InfoFormat("Tsys Post URL: {0}", _TsysPostUrl);

            string response = this.HttpPost(_TsysPostUrl, request);
            _Log.InfoFormat("TAS Response String: {0}", response);

            return response;
        }

        private string HttpPost(string uri, string parameters)
        {
            HttpWebRequest webRequest = null;

            try
            {
                #region " Post Request "

                // Fady Massoud 11/28/2017
                // PXP-2979 TLS1.2:  PaymentXP
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                Uri uriTsys = new Uri(uri);

                webRequest = (HttpWebRequest)WebRequest.Create(uriTsys);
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
                _Log.ErrorFormat("An Exception has occurred while Sending Request on Tsys Post URL, Exception Type:{0}, Exception Message: {1}", ex.GetType(), ex.Message);
                _Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                return null;
            }

            try // Get the Response
            {
                if (webRequest == null)
                {
                    _Log.Error("There is an Error in the response received from Tsys.");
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
                _Log.ErrorFormat("An Exception has occurred while reading the response from Tsys Post URL, Exception Type:{0}, Exception Message: {1}", ex.GetType(), ex.Message);
                _Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                return null;
            }
        }

        private static string MaskData(string request)
        {
            try
            {
                _Log.InfoFormat("Transaction Seq Number: {0}", request.Substring(57, 4));
                
                try
                {
                    // Log G3v067 Authorization Indicator if present
                    int g3v067Index = request.LastIndexOf("067");
                    if (g3v067Index > -1 && g3v067Index + 4 <= request.Length)
                        _Log.InfoFormat("G3v067 Authorization Indicator: {0}", request.Substring(g3v067Index + 3, 1));
                }
                catch (Exception)
                {
                    // G3v067 not present in request - skip logging
                }

                int index = request.IndexOf(FS);
                string G1 = request.Substring(0, index);
                string CustomerDataFiled = G1.Substring(65, index - 65);

                request.Replace(request.Substring(65, index - 65), MaskCustomerDataField(CustomerDataFiled));

                return MaskCVV(request.Substring(0, G1.Length - CustomerDataFiled.Length) + MaskCustomerDataField(CustomerDataFiled) + request.Substring(index));
            }

            catch (Exception ex)
            {
                _Log.ErrorFormat("An Exception has occurred while Masking the confidential information: {0}", ex.Message);
                _Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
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

            catch (Exception ex)
            {
                _Log.ErrorFormat("An Exception has occurred while Masking the CVV {0}", ex.Message);
                _Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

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

            catch (Exception ex)
            {
                _Log.ErrorFormat("An Exception has occurred while Masking the CardNumber {0}", ex.Message);
                _Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                return string.Empty;
            }
        }
    }
}
