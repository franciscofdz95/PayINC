using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.XPath;

namespace PaymentXP.BusinessObjects.SecurePay
{
    class SecurePayServerObject
    {
        public SecurePayServerObject()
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
                string postdata = SecurePayServerObject.BuildRequestData(ctrans);
                string responsedata = SecurePayServerObject.HttpPost(ConfigurationManager.AppSettings.Get("SecurePayPostUrl"), postdata);

                response = SecurePayServerObject.ParseResponseData(responsedata);
            }
            catch (Exception ex)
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

        private static string BuildRequestData(CreditCardTransaction ctrans)
        {
            StringBuilder sb = new StringBuilder();

            #region " Required Fields "

            sb.Append("Amount=");
            sb.Append(ctrans.Amount.ToString("#.#0"));
            sb.Append("&");

            sb.Append("Email=");
            sb.Append(ctrans.BillingEmail);
            sb.Append("&");

            //sb.Append("Merch_ID=70080&"); //sb.Append(ctrans.Merchant.HostUserName); sb.Append("&");
            //36827
            //8Gf8UgF3yuJ98P6E
            sb.Append("Merch_ID=");
            sb.Append(ctrans.Merchant.HostUserName);
            //sb.Append("36827"); 
            sb.Append("&");

            sb.Append("TransKey=");
            sb.Append(ctrans.Merchant.HostPassword);
            //sb.Append("8Gf8UgF3yuJ98P6E");
            sb.Append("&");

            sb.Append("Tr_Type=");
            sb.Append(SecurePayServerObject.GetTransactionType(ctrans.TransTypeID));
            sb.Append("&");

            sb.Append("CC_Method=DataEntry&");

            sb.Append("Name=");
            sb.Append(ctrans.BillingFirstName);
            //sb.Append(" "); 
            sb.Append(ctrans.BillingLastName);
            sb.Append("&");

            sb.Append("CC_Number=");
            sb.Append(ctrans.CardNumber);
            sb.Append("&");

            sb.Append("Month=");
            sb.Append(ctrans.CardExpDateMMYY.Substring(0, 2));
            sb.Append("&");

            sb.Append("Year=");
            sb.Append(ctrans.CardExpDateMMYY.Substring(2, 2));
            sb.Append("&");

            sb.Append("Street=");
            sb.Append(ctrans.BillingAddress.Replace(" ", ""));
            sb.Append("&");

            sb.Append("City=");
            sb.Append(ctrans.BillingCity);
            sb.Append("&");

            sb.Append("State=");
            sb.Append(ctrans.BillingState);
            sb.Append("&");

            sb.Append("Zip=");
            sb.Append(ctrans.BillingZip);
            sb.Append("&");

            sb.Append("AVSREQ=");
            sb.Append("0");
            sb.Append("&");


            #endregion

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    break;

                case TransTypeID.CCReturn: // this is credit.

                    break;

                case TransTypeID.CCSettle:

                    #region " Required Fields "

                    //sb.Append("ApprovNumber=");
                    sb.Append("App_Num=");
                    sb.Append(ctrans.AuthCode);
                    sb.Append("&");



                    #endregion

                    break;

                case TransTypeID.CCVoid:

                    #region " Required Fields "

                    sb.Append("VoidRecNum");
                    sb.Append(ctrans.ResponseTransID);
                    sb.Append("&");

                    #endregion

                    break;

                default:

                    break;
            }

            return sb.ToString();
        }

        private static string GetTransactionType(TransTypeID type)
        {
            string typename = string.Empty;

            switch (type)
            {
                case TransTypeID.CCAuthorize:
                    typename = "PREAUTH";
                    break;
                case TransTypeID.CCCharge:
                    typename = "SALE";
                    break;
                case TransTypeID.CCReturn:
                    typename = "CREDIT";
                    break;
                case TransTypeID.CCSettle:
                    typename = "FORCE";
                    break;
                case TransTypeID.CCVoid:
                    typename = "VOID";
                    break;
            }

            return typename;
        }

        private static ResponseCC ParseResponseData(string responseData)
        {
            ResponseCC response = new ResponseCC();

            if (!string.IsNullOrEmpty(responseData))
            {
                string[] namevaluepair = responseData.Split(',');

                if (namevaluepair.Length >= 5)
                {
                    if (!string.IsNullOrEmpty(namevaluepair[0]))
                    {
                        if (namevaluepair[0].ToUpper().Trim() == "Y")
                        {
                            response.StatusID = Constant.RESULT_SUCCESS;
                            response.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                            response.AuthorizationCode = namevaluepair[1];
                            response.ResponseTransactionID = namevaluepair[4];
                        }
                        else
                        {
                            response.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                            response.ResponseMessage = namevaluepair[2];
                        }
                    }

                    response.AVSResponseCode = namevaluepair[3];
                    if (!string.IsNullOrEmpty(response.AVSResponseCode))
                    {
                        string avsMessage = ConfigurationManager.AppSettings.Get("SecurePay_AVS_" + response.AVSResponseCode.ToUpper());
                        response.AVSResponseMessage = string.IsNullOrEmpty(avsMessage) ? string.Empty : avsMessage;
                    }
                }
                else
                {

                }
            }
            else
            {
                // system error;
            }


            return response;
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