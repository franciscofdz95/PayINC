using System;
using System.IO;
using System.Text;
using System.Net;
using System.Security.Cryptography;
using System.Collections;
using System.Xml;
using System.Configuration;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace PaymentXP.BusinessObjects
{
    public class Util
    {
        #region "public method"

        public Util()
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

        #region "static string GetConfigFilePath"
        public static string GetConfigFilePath(string payProcessorName)
        {
            string configFile = @"c:\ProcessorConfiguration\Meritus.config";
            string strDefaultPath = "";       

            XmlDocument configXml = new XmlDocument();

            XmlTextReader configXmlReader = new XmlTextReader(configFile);
            configXml.Load(configXmlReader);
            configXmlReader.Close();

            XmlNodeList configNodes = configXml.GetElementsByTagName("appSettings");
            IDictionary settings = null;
            foreach (XmlNode configNode in configNodes)
            {
                if (configNode.LocalName == "appSettings")
                {
                    DictionarySectionHandler handler = new DictionarySectionHandler();
                    settings = (IDictionary)handler.Create(null, null, configNode);
                }
            }

            if (settings.Contains(payProcessorName))
                strDefaultPath = (string)settings[payProcessorName];

            return strDefaultPath;
        }
        #endregion

        #region "static string GetConfigValue"
        public static string GetConfigValue(string filePath, string key)
        {
            string result = "";

            XmlDocument configXml = new XmlDocument();
            string configFile = filePath;

            XmlTextReader configXmlReader = new XmlTextReader(configFile);
            configXml.Load(configXmlReader);
            configXmlReader.Close();

            XmlNodeList configNodes = configXml.GetElementsByTagName("appSettings");
            IDictionary settings = null;
            foreach (XmlNode configNode in configNodes)
            {
                if (configNode.LocalName == "appSettings")
                {
                    DictionarySectionHandler handler = new DictionarySectionHandler();
                    settings = (IDictionary)handler.Create(null, null, configNode);
                }
            }

            if (settings.Contains(key))
                result = (string)settings[key];

            return result;
        }
        #endregion

        #region "string GetSHA1Sum"
        public string GetSHA1Sum(string str)
        {
            //First we need to convert the string into bytes, which means using a text encoder.
            //Encoder enc = System.Text.Encoding.Unicode.GetEncoder();
            //Encoder enc = System.Text.Encoding.UTF8.GetEncoder();
            //Encoder enc = System.Text.Encoding.UTF7.GetEncoder();
            Encoder enc = System.Text.Encoding.ASCII.GetEncoder();

            // Create a buffer large enough to hold the string
            // byte[] unicodeText = new byte[str.Length * 2];
            byte[] unicodeText = new byte[str.Length];

            enc.GetBytes(str.ToCharArray(), 0, str.Length, unicodeText, 0, true);

            // Now that we have a byte array we can ask the CSP to hash it
            SHA1 sha1 = new SHA1CryptoServiceProvider();

            byte[] result = sha1.ComputeHash(unicodeText);

            // Build the final string by converting each byte into hex and appending it to a StringBuilder
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < result.Length; i++)
            {
                sb.Append(result[i].ToString("X2"));
            }

            string line = sb.ToString();
            string hash = "";

            for (int i = 0; i < line.Length; i++)
            {
                if (char.IsDigit(line[i]))
                    hash += line[i];
                else
                    hash += char.ToLower(line[i]);
            }

            return hash;
        }
        #endregion

        #region "string GetMd5Sum"
        public string GetMd5Sum(string str)
        {
            //First we need to convert the string into bytes, which means using a text encoder.
            //Encoder enc = System.Text.Encoding.Unicode.GetEncoder();
            //Encoder enc = System.Text.Encoding.UTF8.GetEncoder();
            //Encoder enc = System.Text.Encoding.UTF7.GetEncoder();
            Encoder enc = System.Text.Encoding.ASCII.GetEncoder();

            // Create a buffer large enough to hold the string
            // byte[] unicodeText = new byte[str.Length * 2];
            byte[] unicodeText = new byte[str.Length];

            enc.GetBytes(str.ToCharArray(), 0, str.Length, unicodeText, 0, true);

            // Now that we have a byte array we can ask the CSP to hash it
            MD5 md5 = new MD5CryptoServiceProvider();

            byte[] result = md5.ComputeHash(unicodeText);

            // Build the final string by converting each byte into hex and appending it to a StringBuilder
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < result.Length; i++)
            {
                sb.Append(result[i].ToString("X2"));
            }

            string line = sb.ToString();
            string hash = "";

            for (int i = 0; i < line.Length; i++)
            {
                if (char.IsDigit(line[i]))
                    hash += line[i];
                else
                    hash += char.ToLower(line[i]);
            }

            return hash;
        }
        #endregion

        #region "string GetCardType"
        public string GetCardType(string strCardNumber)
        {
            string strReturn = "";
            if (strCardNumber.Substring(0, 1) == "4" && strCardNumber.Length == 16)
                strReturn = "Visa";
            if (strCardNumber.Substring(0, 1) == "5" && strCardNumber.Length == 16)
                strReturn = "MC";
            if (strCardNumber.Substring(0, 2) == "36" && strCardNumber.Length == 16)
                strReturn = "MC";
            if (strCardNumber.Substring(0, 1) == "3" && strCardNumber.Length == 14)
                strReturn = "DINERS";
            if (strCardNumber.Substring(0, 1) == "3" && strCardNumber.Length == 15)
                strReturn = "AMEX";
            if (strCardNumber.Substring(0, 1) == "3" && strCardNumber.Length == 16)
                strReturn = "JCB";
            if (strCardNumber.Substring(0, 1) == "6" && strCardNumber.Length == 16)
                strReturn = "DSCV";

            return strReturn;
        }
        #endregion

        public static CardType GetCardType2(string strCardNumber)
        {
            if (string.IsNullOrEmpty(strCardNumber))
                return CardType.Unknown;

            if (strCardNumber.Length >= 1)
            {
                if (strCardNumber.Substring(0, 1) == "4" && strCardNumber.Length == 16)
                    return CardType.CT_306_VISA_04_16;
                if (strCardNumber.Substring(0, 1) == "5" && strCardNumber.Length == 16)
                    return CardType.CT_305_MasterCard_05_16;
                if (strCardNumber.Substring(0, 1) == "2" && strCardNumber.Length == 16)
                    return CardType.CT_315_MasterCard_07_16;
                if (strCardNumber.Substring(0, 2) == "36" && strCardNumber.Length == 16)
                    return CardType.CT_305_MasterCard_36_16;
                if (strCardNumber.Substring(0, 1) == "3" && strCardNumber.Length == 14)
                    return CardType.CT_310_Diners_03_14;
                if (strCardNumber.Substring(0, 1) == "3" && strCardNumber.Length == 15)
                    return CardType.CT_307_AMEX_03_15;
                if (strCardNumber.Substring(0, 1) == "3" && strCardNumber.Length == 16)
                    return CardType.CT_309_JCB_03_16;
                if (strCardNumber.Substring(0, 1) == "6" && strCardNumber.Length == 16)
                    return CardType.CT_302_Discover_06_16;
            }

            return CardType.Unknown;
        }

        //DM-6032 Raul Vazquez 
        public static string ConvertCardType(CardType cardTypeId)
        {
            string cardtype = string.Empty;
            switch (Convert.ToInt32(cardTypeId).ToString())
            {
                case "306":
                    cardtype = "VISA";
                    break;
                case "305":
                case "315":
                case "3051":
                    cardtype = "MASTERCARD";
                    break;
                case "307":
                    cardtype = "AMEX";
                    break;
                case "310":                   
                case "309":                    
                case "302":
                    cardtype = "DISCOVER";
                    break;
            }
            return cardtype;
        }

        #region "string MaskAccountNumber"
        public string MaskAccountNumber(string account_no)
        {
            string strRet = "";

            strRet = account_no.Substring(0, 4);
            for (int i = 0; i < account_no.Length - 8; i++)
                strRet = strRet + "*";

            strRet = strRet + account_no.Substring(account_no.Length - 4);

            return strRet;
        }
        #endregion

        #region "string MaskTrackOrPinData"
        public string MaskTrackOrPinData(string strdata)
        {
            string strRet = "";
            for (int i = 0; i < strdata.Length; i++)
                strRet = strRet + "*";

            return strRet;
        }
        #endregion
       
        //Use this method to display the email address on the front end.
        //Show first two and last chars on user and host.
        #region "string MaskEmailAddress"
        public string MaskEmailAddress(string EmailID)
        {
            MailAddress addr = new MailAddress(EmailID);
            string username = addr.User;
            string domain = addr.Host;
            String regex = null;
            string maskedoutput = null;

            
            if (CommonUtility.Util.IsValidEmail(EmailID))
            {
                //In all cases below only first and last char in domain name is displayed.
                //If the Domain name is less than 2 chars we display the whole domain.

                //If the username is less than 2 chars. Do not show anything.
                if (username.Length <= 2)
                {
                    regex = @"(.{1}).+(.{1}(?:\..{2,3}){1,2})";
                    string CharStr1 = "***";
                    String replace = "$1" + CharStr1 + "$2";
                    maskedoutput = "***@" + Regex.Replace(domain, regex, replace);
                }

                //If the username is greater than 5 show first two and last two and replace middle part with *
                else if (username.Length > 5)
                {
                    regex = @"(.{2}).+(.{2})+@(.{1}).+(.{1}(?:\..{2,3}){1,2})";
                    string CharStr1 = "***";
                    String replace = "$1" + CharStr1 + "$2@$3" + CharStr1 + "$4";
                    maskedoutput = Regex.Replace(EmailID, regex, replace);
                }

                //All other cases show first and last char in username and replace with * in the middle
                else
                {
                    regex = @"(.{1}).+(.{1})+@(.{1}).+(.{1}(?:\..{2,3}){1,2})";
                    string CharStr1 = "***";
                    String replace = "$1" + CharStr1 + "$2@$3" + CharStr1 + "$4";
                    maskedoutput = Regex.Replace(EmailID, regex, replace);
                }
            }

            return maskedoutput;
            
        }
        #endregion

        #region "string MaskCVVNumber"
        public string MaskCVVNumber(string strCVV)
        {
            string strRet = strCVV.Substring(0, 1);
            for (int i = 0; i < strCVV.Length - 1; i++)
                strRet = strRet + "*";

            return strRet;
        }
        #endregion

        #region "string MaskAcquirerTraceData"
        public string MaskAcquirerTraceData(string data)
        {
            string strRet = "";
            int cvv_pos = data.IndexOf("10004", 0, data.Length);

            if (data.Length < 10) //CVV2 Data only
            {
                strRet = data.Substring(0, 5);
                for (int i = 0; i < 3; i++)
                    strRet = strRet + "*";
            }
            else if (data.Substring(0, 5) == "10004") //CVV + other data
            {
                strRet = data.Substring(0, 5);
                for (int i = 0; i < 4; i++)
                    strRet += "*";

                strRet += data.Substring(9, data.Length - 9);
            }
            else if (cvv_pos > 0) //other data + CVV + other data
            {
                strRet = data.Substring(0, cvv_pos + 5);
                for (int i = 0; i < 4; i++)
                    strRet += "*";

                strRet += data.Substring(cvv_pos + 9, data.Length - (cvv_pos + 9));
            }
            else
                strRet = data;

            return strRet;
        }
        #endregion

        #region "HttpWebResponse SendRequest"
        public HttpWebResponse SendRequest(HTTPRequestType type, string url, string postData)
        {
            ASCIIEncoding encode = new ASCIIEncoding();
            byte[] data = encode.GetBytes(postData);

            HttpWebRequest request = null;
            HttpWebResponse response = null;

            try
            {
                switch (type)
                {
                    case HTTPRequestType.POST:
                        request = (HttpWebRequest)WebRequest.Create(url);

                        request.Method = "POST";
                        request.ContentType = "application/x-www-form-urlencoded";
                        request.ContentLength = data.Length;

                        Stream stream = request.GetRequestStream();

                        stream.Write(data, 0, data.Length);
                        stream.Close();

                        break;

                    case HTTPRequestType.GET:
                        request = (HttpWebRequest)WebRequest.Create(url + "?" + postData);

                        request.Method = "GET";
                        request.ContentType = "application/x-www-form-urlencoded";

                        break;
                }

                response = (HttpWebResponse)request.GetResponse();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                request = null;
            }

            return response;
        }
        #endregion

        #region "string ProcessResponse"
        public string ProcessResponse(HttpWebResponse response)
        {
            string strResponse = "";

            try
            {
                StreamReader sr = new StreamReader(response.GetResponseStream());
                strResponse = sr.ReadToEnd().Trim();
                response.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return strResponse;
        }
        #endregion

        #region "string HostResponseTime"
        public string HostResponseTime(DateTime start)
        {
            string strHostTime = "";

            TimeSpan ts = DateTime.Now.Subtract(start);
            if (ts.Hours != 0)
                strHostTime += ts.Hours.ToString() + " hours, ";

            if (ts.Minutes != 0)
                strHostTime += ts.Minutes.ToString() + " minutes and ";

            if (ts.Seconds != 0)
                strHostTime += ts.Seconds.ToString() + " seconds";
            else
                strHostTime += ts.Milliseconds.ToString() + " milliseconds";

            return strHostTime;
        }
        #endregion

        #region "TrxResult FailedResponseFormat"
        public ResponseCC FailedResponseFormat(int iResultCode, string strHostMsg, ResponseCC result)
        {
            switch (iResultCode)
            {
                //credit card
                case Constant.RESULT_INVALID_INPUT_DATA:
                    result.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                    result.ResponseCode = Constant.RESULT_INVALID_INPUT_DATA.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_INVALID_INPUT_DATA;
                    result.HostMessage = Constant.RESULTMSG_INVALID_INPUT_DATA;
                    break;
                case Constant.RESULT_VELOCITY_CHECK_ERROR:
                    result.StatusID = Constant.RESULT_VELOCITY_CHECK_ERROR;
                    result.ResponseCode = Constant.RESULT_VELOCITY_CHECK_ERROR.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_VELOCITY_CHECK_ERROR;
                    result.HostMessage = strHostMsg;
                    break;
                case Constant.RESULT_INVALID_TRANSACTION:
                    result.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                    result.ResponseCode = Constant.RESULT_INVALID_TRANSACTION.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_INVALID_TRANSACTION;
                    break;
                case Constant.RESULT_INVALID_TERMINAL:
                    result.StatusID = Constant.RESULT_INVALID_TERMINAL;
                    result.ResponseCode = Constant.RESULT_INVALID_TERMINAL.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_INVALID_TERMINAL;
                    break;
                case Constant.RESULT_DISABLED_ACCOUNT:
                    result.StatusID = Constant.RESULT_DISABLED_ACCOUNT;
                    result.ResponseCode = Constant.RESULT_DISABLED_ACCOUNT.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_DISABLED_ACCOUNT;
                    break;
                case Constant.RESULT_INVALID_ACCOUNT:
                    result.StatusID = Constant.RESULT_INVALID_ACCOUNT;
                    result.ResponseCode = Constant.RESULT_INVALID_ACCOUNT.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_INVALID_ACCOUNT;
                    break;
                case Constant.RESULT_SYSTEM_ERROR:
                    result.StatusID = Constant.RESULT_SYSTEM_ERROR;
                    result.ResponseCode = Constant.RESULT_SYSTEM_ERROR.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_SYSTEM_ERROR;
                    break;

                //StoreValue, LoyaltyCard
                case Constant.TERMINAL_STATUS_DISABLED:
                    result.StatusID = Constant.RESULT_CANCELLED_TERMINAL;
                    result.ResponseCode = Constant.RESULT_CANCELLED_TERMINAL.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_CANCELLED_TERMINAL;
                    break;
                case Constant.RESULT_INVALID_CLERK:
                    result.StatusID = Constant.RESULT_INVALID_CLERK;
                    result.ResponseCode = Constant.RESULT_INVALID_CLERK.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_INVALID_CLERK;
                    break;
                case Constant.RESULT_NOT_AUTHORIZED:
                    result.StatusID = Constant.RESULT_NOT_AUTHORIZED;
                    result.ResponseCode = Constant.RESULT_NOT_AUTHORIZED.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_NOT_AUTHORIZED;
                    break;
                case Constant.RESULT_MAX_VALUE_EXCEEDED:
                    result.StatusID = Constant.RESULT_MAX_VALUE_EXCEEDED;
                    result.ResponseCode = Constant.RESULT_MAX_VALUE_EXCEEDED.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_MAX_VALUE_EXCEEDED;
                    break;
                case Constant.RESULT_CARD_NOT_ACTIVE:
                    result.StatusID = Constant.RESULT_CARD_NOT_ACTIVE;
                    result.ResponseCode = Constant.RESULT_CARD_NOT_ACTIVE.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_CARD_NOT_ACTIVE;
                    break;
                case Constant.RESULT_INSUFFICIENT_FUNDS:
                    result.StatusID = Constant.RESULT_INSUFFICIENT_FUNDS;
                    result.ResponseCode = Constant.RESULT_INSUFFICIENT_FUNDS.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_INSUFFICIENT_FUNDS;
                    break;
                case Constant.RESULT_CARD_ALREADY_ACTIVE:
                    result.StatusID = Constant.RESULT_CARD_ALREADY_ACTIVE;
                    result.ResponseCode = Constant.RESULT_CARD_ALREADY_ACTIVE.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_CARD_ALREADY_ACTIVE;
                    break;
                case Constant.RESULT_LOYALTY_NOT_ENABLED:
                    result.StatusID = Constant.RESULT_LOYALTY_NOT_ENABLED;
                    result.ResponseCode = Constant.RESULT_LOYALTY_NOT_ENABLED.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_LOYALTY_NOT_ENABLED;
                    break;
                case Constant.RESULT_LOYALTY_INVALID_VOID_REQUEST:
                    result.StatusID = Constant.RESULT_LOYALTY_INVALID_VOID_REQUEST;
                    result.ResponseCode = Constant.RESULT_LOYALTY_INVALID_VOID_REQUEST.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_LOYALTY_INVALID_VOID_REQUEST;
                    break;
                case Constant.RESULT_LOYALTY_INVALID_REDEEM_REQUEST:
                    result.StatusID = Constant.RESULT_LOYALTY_INVALID_REDEEM_REQUEST;
                    result.ResponseCode = Constant.RESULT_LOYALTY_INVALID_REDEEM_REQUEST.ToString();
                    result.ResponseMessage = Constant.RESULTMSG_LOYALTY_INVALID_REDEEM_REQUEST;
                    break;
            }
            return result;
        }
        #endregion

        #region "int GetMerchantIDByTerminalID"
        public int GetMerchantIDByTerminalID(string terminalid)
        {
            //int merchant_id;
            //switch (terminalid.Length)
            //{
            //    case 13:
            //    case 14:
            //        merchant_id = int.Parse(terminalid.Substring(0, 9));
            //        break;
            //    case 10:
            //        merchant_id = int.Parse(terminalid.Substring(0, 6));
            //        break;
            //    default:
            //        merchant_id = int.Parse(terminalid);
            //        break;
            //}
            //return merchant_id;
            return Int32.Parse(terminalid.Substring(0, 5));
        }
        #endregion

        #region "string GetTermNoByTerminalID"
        public string GetTermNoByTerminalID(string terminalid)
        {
            //string term_no;
            //switch (terminalid.Length)
            //{
            //    case 13:
            //        term_no = terminalid.Substring(9, 4);
            //        break;
            //    case 14:
            //        term_no = terminalid.Substring(9, 5);
            //        break;
            //    case 10:
            //        term_no = terminalid.Substring(6, 4);
            //        break;
            //    default:
            //        term_no = terminalid;
            //        break;
            //}
            //return term_no;
            
            return terminalid.Substring(5,4);
        }
        #endregion

        #region "bool IsNumeric"
        public bool IsNumeric(string stringValue)
        {
            if (stringValue.Trim().Length > 0)
            {
                for (int i = 0; i < stringValue.Length; i++)
                {
                    if (stringValue[i] > '9' || stringValue[i] < '0')
                    {
                        return false;
                    }
                }
                return true;
            }
            else
                return false;
        }
        #endregion

        #endregion
    }
}
