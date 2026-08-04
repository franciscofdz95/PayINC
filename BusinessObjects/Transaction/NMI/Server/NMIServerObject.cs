using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using PaymentXP.BusinessObjects;

namespace PaymentXP.BusinessObjects.NMI
{
    internal static class NMIServerObject
    {
        static NMIServerObject()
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

        public static ResponseCC ExecuteTransaction(CreditCardTransaction ctrans)
        {
            ResponseCC response = null;

            try
            {
                string postdata = NMIServerObject.BuildRequestData(ctrans);
                string responsedata = NMIServerObject.HttpPost(ConfigurationManager.AppSettings.Get("NMIPostUrl"), postdata);
                response = NMIServerObject.ParseResponseData(responsedata);
            }
            catch (Exception)
            {
                response = new ResponseCC();
                response.TransactionID = ctrans.TransID.ToString();
                response.TransactionAmount = ctrans.Amount;
                response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = Constants.RESULTMSG_SYSTEM_ERROR;
                response.ReferenceNumber = ctrans.ReferenceNumber;
            }

            return response;
        }

        public static string CheckTransaction(CreditCardTransaction ctrans)
        {
            string condition = string.Empty;

            try
            {
                string postdata = NMIServerObject.BuildRequestDataCheckAPI(ctrans);
                string responsedata = NMIServerObject.HttpPost(ConfigurationManager.AppSettings.Get("NMIPostUrlAPI"), postdata);
                condition = NMIServerObject.ParseResponseDataCheckAPI(responsedata);
            }
            catch (Exception)
            {
                condition = string.Empty;
            }

            return condition;
        }

        private static string GetTransactionType(TransTypeID type)
        {
            string typename = string.Empty;

            switch (type)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                    typename = "auth";
                    break;
                case TransTypeID.CCReturn:
                    typename = "credit";
                    break;
                case TransTypeID.CCSettle:
                    typename = "capture";
                    break;
                case TransTypeID.CCVoid:
                    typename = "void";
                    break;
            }

            return typename;
        }

        private static string BuildRequestData(CreditCardTransaction ctrans)
        {
            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    sb.AppendFormat("username={0}&", ctrans.Merchant.HostUserName);
                    sb.AppendFormat("password={0}&", ctrans.Merchant.HostPassword);
                    sb.AppendFormat("type={0}&", NMIServerObject.GetTransactionType(ctrans.TransTypeID));
                    sb.AppendFormat("ccnumber={0}&", ctrans.CardNumber);
                    sb.AppendFormat("ccexp={0}&", ctrans.CardExpDateMMYY);
                    sb.AppendFormat("amount={0}&", ctrans.Amount);
                    sb.Append("payment=creditcard&");

                    if (!String.IsNullOrEmpty(ctrans.CardCVV2))
                        sb.AppendFormat("cvv={0}&", ctrans.CardCVV2);

                    if (!String.IsNullOrEmpty(ctrans.CustomerIP))
                        sb.AppendFormat("ipaddress={0}&", ctrans.CustomerIP);

                    if (!String.IsNullOrEmpty(ctrans.BillingFirstName))
                        sb.AppendFormat("firstname={0}&", ctrans.BillingFirstName);

                    if (!String.IsNullOrEmpty(ctrans.BillingLastName))
                        sb.AppendFormat("lastname={0}&", ctrans.BillingLastName);

                    if (!String.IsNullOrEmpty(ctrans.BillingAddress))
                        sb.AppendFormat("address1={0}&", ctrans.BillingAddress);

                    if (!String.IsNullOrEmpty(ctrans.BillingCity))
                        sb.AppendFormat("city={0}&", ctrans.BillingCity);

                    if (!String.IsNullOrEmpty(ctrans.BillingState))
                        sb.AppendFormat("state={0}&", ctrans.BillingState);

                    if (!String.IsNullOrEmpty(ctrans.BillingZip))
                        sb.AppendFormat("zip={0}&", ctrans.BillingZip);

                    if (!String.IsNullOrEmpty(ctrans.BillingCountry))
                        sb.AppendFormat("country={0}&", ctrans.BillingCountry);

                    if (!String.IsNullOrEmpty(ctrans.BillingPhone))
                        sb.AppendFormat("phone={0}&", ctrans.BillingPhone);

                    if (!String.IsNullOrEmpty(ctrans.BillingEmail))
                        sb.AppendFormat("email={0}&", ctrans.BillingEmail);

                    if (!String.IsNullOrEmpty(ctrans.ShippingFirstName))
                        sb.AppendFormat("shipping_firstname={0}&", ctrans.ShippingFirstName);

                    if (!String.IsNullOrEmpty(ctrans.ShippingLastName))
                        sb.AppendFormat("shipping_lastname={0}&", ctrans.ShippingLastName);

                    if (!String.IsNullOrEmpty(ctrans.ShippingAddress))
                        sb.AppendFormat("shipping_address1={0}&", ctrans.ShippingAddress);

                    if (!String.IsNullOrEmpty(ctrans.ShippingAddress2))
                        sb.AppendFormat("shipping_address2={0}&", ctrans.ShippingAddress2);

                    if (!String.IsNullOrEmpty(ctrans.ShippingCity))
                        sb.AppendFormat("shipping_city={0}&", ctrans.ShippingCity);

                    if (!String.IsNullOrEmpty(ctrans.ShippingState))
                        sb.AppendFormat("shipping_state={0}&", ctrans.ShippingState);

                    if (!String.IsNullOrEmpty(ctrans.ShippingZip))
                        sb.AppendFormat("shipping_zip={0}&", ctrans.ShippingZip);

                    if (!String.IsNullOrEmpty(ctrans.ShippingCountry))
                        sb.AppendFormat("shipping_country={0}&", ctrans.ShippingCountry);

                    if (!String.IsNullOrEmpty(ctrans.TrackData1))
                        sb.AppendFormat("track_1={0}&", HttpUtility.UrlEncode(ctrans.TrackData1));

                    if (!String.IsNullOrEmpty(ctrans.TrackData2))
                        sb.AppendFormat("track_2={0}&", HttpUtility.UrlEncode(ctrans.TrackData2));

                    break;

                case TransTypeID.CCSettle:

                    sb.AppendFormat("type={0}&", NMIServerObject.GetTransactionType(ctrans.TransTypeID));
                    sb.AppendFormat("username={0}&", ctrans.Merchant.HostUserName);
                    sb.AppendFormat("password={0}&", ctrans.Merchant.HostPassword);
                    sb.AppendFormat("transactionid={0}&", ctrans.ResponseTransID);
                    sb.AppendFormat("amount={0}&", ctrans.Amount);

                    break;

                case TransTypeID.CCVoid:

                    sb.AppendFormat("type={0}&", NMIServerObject.GetTransactionType(ctrans.TransTypeID));
                    sb.AppendFormat("username={0}&", ctrans.Merchant.HostUserName);
                    sb.AppendFormat("password={0}&", ctrans.Merchant.HostPassword);
                    sb.AppendFormat("transactionid={0}&", ctrans.ResponseTransID);

                    break;

                case TransTypeID.CCRefund:
                case TransTypeID.CCReturn: // this is credit.

                    sb.Append("type=refund&");
                    sb.AppendFormat("username={0}&", ctrans.Merchant.HostUserName);
                    sb.AppendFormat("password={0}&", ctrans.Merchant.HostPassword);
                    sb.AppendFormat("transactionid={0}&", ctrans.ResponseTransID);
                    sb.AppendFormat("amount={0}&", ctrans.Amount);

                    break;

                default:

                    break;
            }

            return sb.ToString();
        }

        private static string BuildRequestDataCheckAPI(CreditCardTransaction ctrans)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat("username={0}&", ctrans.Merchant.HostUserName);
            sb.AppendFormat("password={0}&", ctrans.Merchant.HostPassword);
            sb.AppendFormat("transaction_id={0}&", ctrans.ResponseTransID);

            return sb.ToString();
        }

        private static string HttpPost(string uri, string parameters)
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
                    os.Close();
            }

            try // Get the Response
            {
                WebResponse webResponse = webRequest.GetResponse();

                if (webResponse == null)
                    return null;

                StreamReader sr = new StreamReader(webResponse.GetResponseStream());

                return sr.ReadToEnd().Trim();
            }
            catch (WebException ex)
            {
                throw ex;
            }
        }

        private static ResponseCC ParseResponseData(string responseData)
        {
            ResponseCC response = new ResponseCC();

            if (!string.IsNullOrEmpty(responseData))
            {
                string[] namevaluepair = responseData.Split('&');

                foreach (string namevalue in namevaluepair)
                {
                    string[] pair = namevalue.Split('=');

                    switch (pair[0])
                    {
                        case "response":

                            switch (pair[1])
                            {
                                case "1":
                                    response.StatusID = Constants.RESULT_SUCCESS;
                                    response.ResponseMessage = Constants.RESULTMSG_SUCCESS;
                                    break;
                                case "2":
                                    response.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                    response.ResponseMessage = Constants.RESULTMSG_PROVIDER_DENIAL;
                                    break;
                                default:
                                    response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                    response.ResponseCode = "505";
                                    break;
                            }

                            break;

                        case "responsetext":
                            response.HostMessage = pair[1];
                            break;
                        case "authcode":
                            response.AuthorizationCode = pair[1];
                            break;
                        case "transactionid":
                            response.ResponseTransactionID = pair[1];
                            break;
                        case "avsresponse":
                            response.AVSResponseCode = pair[1];
                            if (!string.IsNullOrEmpty(response.AVSResponseCode))
                                response.AVSResponseMessage = ConfigurationManager.AppSettings.Get("NMI_AVS_" + response.AVSResponseCode.ToUpper());
                            break;
                        case "cvvresponse":
                            response.CVV2ResponseCode = pair[1];
                            if (!string.IsNullOrEmpty(response.CVV2ResponseCode))
                                response.CVV2ResponseCode = ConfigurationManager.AppSettings.Get("NMI_CVV_" + response.CVV2ResponseCode.ToUpper());
                            break;
                        case "orderid":

                            break;
                        case "response_code":
                            response.ResponseCode = pair[1];
                            break;
                        default:

                            break;
                    }
                }
            }
            else
            {
                // system error;
            }


            return response;
        }

        private static string ParseResponseDataCheckAPI(string responseData)
        {
            string condition = string.Empty;

            if (!string.IsNullOrEmpty(responseData))
            {
                XmlDocument doc = new XmlDocument();
                try
                {
                    doc.LoadXml(responseData);

                    XmlElement root = doc.DocumentElement;

                    if (root.HasChildNodes)
                    {
                        XmlNode child = root.FirstChild;

                        XmlElement c = child["condition"];

                        if (c != null)
                            condition = c.InnerText.ToLower();
                    }
                    else
                    {
                        // could not find transaction.
                        condition = " TRANSACTION DOES NOT EXIST";
                    }
                }
                catch (Exception)
                {
                    // system error. not valid xml document
                }
            }
            else
            {
                // system error;
            }

            return condition;
        }

    }
}