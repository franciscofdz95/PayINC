using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using System.Runtime.Remoting;



namespace PaymentXP.BusinessObjects.Tsys
{
    public class TsysServerObject_L3
    {
        const char stx = (char)2;
        const char etx = (char)3;
        const char fs = (char)28;
        const char gs = (char)29;
        const char sp = (char)32;
        const string SPACE = " ";
        const char SPACEC = ' ';
        const string ZERO = "0";
        const char ZEROC = '0';

        public static ResponseCC ExecuteTransactionwithResponse(CreditCardTransaction ctrans, ResponseCC oldresponse, ref string postdata, ref string responsedata)
        {
            ResponseCC response = null;

            try
            {
                postdata = TsysServerObject_L3.BuildRequestData(ctrans, oldresponse);

                // WINDOWS SERVICE HOSTING OF REMOTE OBJECTS
                string CLIENT_URL = ctrans.Merchant.PostAddress1;

                if (ctrans.Merchant.PostAddressActive == 2)
                    CLIENT_URL = ctrans.Merchant.PostAddress2;

                RemServerObject remServerObject = null;

                //if (CLIENT_URL.StartsWith("TCP"))
                //    remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), CLIENT_URL);
                //else
                //    remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), CLIENT_URL);

                //FOR TESTING ONLY
                remServerObject = new RemServerObject();

                responsedata = remServerObject.SendRequest(postdata);

                response = TsysServerObject_L3.ParseResponseData(ctrans, responsedata);

                switch (response.StatusID)
                {
                    case Constants.RESULT_INSUFFICIENT_FUNDS:  // do a full reversal on a Partially Approved Auth Transaction.

                        response.ResponseCode = response.StatusID.ToString();
                        response.HostMessage = response.ResponseMessage;

                        System.Threading.Thread.Sleep(1000);

                        ctrans.TransTypeID = TransTypeID.CCAuthorizePartial;
                        string postdata2 = TsysServerObject_L3.BuildRequestData(ctrans, response);
                        string responsedata2 = remServerObject.SendRequest(postdata2);

                        ResponseCC reversalResponse = TsysServerObject_L3.ParseResponseData(ctrans, responsedata2);

                        break;

                    default:

                        break;
                }
            }
            catch (Exception exc)
            {
                string error = "TsysServerObject_L3.ExecuteTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;


                CommonUtility.Email.SendEmail("ERROR STATUS - TSYS SERVER OBJECT", error, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);

                SetPostAddressActive(ctrans.Merchant.AuthPlatformUID, ctrans.Merchant.PostAddressActive);

                response = new ResponseCC();
                response.TransactionID = ctrans.TransID.ToString();
                response.TransactionAmount = ctrans.Amount;
                response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = Constants.RESULTMSG_SYSTEM_ERROR;
                response.ReferenceNumber = ctrans.ReferenceNumber;
            }

            return response;
        }

        public static ResponseCC ExecuteTransaction(CreditCardTransaction ctrans)
        {
            ResponseCC response = null;

            try
            {
                string postdata = TsysServerObject_L3.BuildRequestData(ctrans, null);

                // WINDOWS SERVICE HOSTING OF REMOTE OBJECTS
                string CLIENT_URL = ctrans.Merchant.PostAddress1;

                if (ctrans.Merchant.PostAddressActive == 2)
                    CLIENT_URL = ctrans.Merchant.PostAddress2;

                RemServerObject remServerObject = null;

                if (CLIENT_URL.StartsWith("TCP"))
                    remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), CLIENT_URL);
                else
                    remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), CLIENT_URL);

                // FOR TESTING ONLY
                //remServerObject = new RemServerObject();                

                string responsedata = remServerObject.SendRequest(postdata);

                response = TsysServerObject_L3.ParseResponseData(ctrans, responsedata);

                switch (response.StatusID)
                {
                    case Constants.RESULT_INSUFFICIENT_FUNDS:  // do a full reversal on a Partially Approved Auth Transaction.

                        response.ResponseCode = response.StatusID.ToString();
                        response.HostMessage = response.ResponseMessage;

                        System.Threading.Thread.Sleep(1000);

                        ctrans.TransTypeID = TransTypeID.CCAuthorizePartial;
                        string postdata2 = TsysServerObject_L3.BuildRequestData(ctrans, response);
                        string responsedata2 = remServerObject.SendRequest(postdata2);

                        ResponseCC reversalResponse = TsysServerObject_L3.ParseResponseData(ctrans, responsedata2);

                        break;

                    default:

                        break;
                }
            }
            catch (Exception exc)
            {
                string error = "TsysServerObject_L3.ExecuteTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;


                CommonUtility.Email.SendEmail("ERROR STATUS - TSYS SERVER OBJECT", error, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);

                SetPostAddressActive(ctrans.Merchant.AuthPlatformUID, ctrans.Merchant.PostAddressActive);

                response = new ResponseCC();
                response.TransactionID = ctrans.TransID.ToString();
                response.TransactionAmount = ctrans.Amount;
                response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = Constants.RESULTMSG_SYSTEM_ERROR;
                response.ReferenceNumber = ctrans.ReferenceNumber;
            }

            return response;
        }
        
        public static ResponseCC ExecuteTransaction(CreditCardTransaction ctrans, ref string postData, ref string rawResponse)
        {
            ResponseCC response = null;

            try
            {
                postData = TsysServerObject_L3.BuildRequestData(ctrans, null);

                // WINDOWS SERVICE HOSTING OF REMOTE OBJECTS
                string CLIENT_URL = ctrans.Merchant.PostAddress1;

                if (ctrans.Merchant.PostAddressActive == 2)
                    CLIENT_URL = ctrans.Merchant.PostAddress2;

                RemServerObject remServerObject = null;

                //if (CLIENT_URL.StartsWith("TCP"))
                //    remServerObject = (RemServerObject)Activator.GetObject(typeof(RemServerObject), CLIENT_URL);
                //else
                //    remServerObject = (RemServerObject)RemotingServices.Connect(typeof(RemServerObject), CLIENT_URL);

                //FOR TESTING ONLY
                remServerObject = new RemServerObject();

                rawResponse = remServerObject.SendRequest(postData);

                response = TsysServerObject_L3.ParseResponseData(ctrans, rawResponse);

                switch (response.StatusID)
                {
                    case Constants.RESULT_INSUFFICIENT_FUNDS:  // do a full reversal on a Partially Approved Auth Transaction.

                        response.ResponseCode = response.StatusID.ToString();
                        response.HostMessage = response.ResponseMessage;

                        System.Threading.Thread.Sleep(1000);

                        ctrans.TransTypeID = TransTypeID.CCAuthorizePartial;
                        string postdata2 = TsysServerObject_L3.BuildRequestData(ctrans, response);
                        string responsedata2 = remServerObject.SendRequest(postdata2);

                        ResponseCC reversalResponse = TsysServerObject_L3.ParseResponseData(ctrans, responsedata2);

                        break;

                    default:

                        break;
                }
            }
            catch (Exception exc)
            {
                string error = "TsysServerObject_L3.ExecuteTransaction -> Cannot obtain remote object. " + exc.Message + " - " + exc.StackTrace;


                CommonUtility.Email.SendEmail("ERROR STATUS - TSYS SERVER OBJECT", error, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);

                SetPostAddressActive(ctrans.Merchant.AuthPlatformUID, ctrans.Merchant.PostAddressActive);

                response = new ResponseCC();
                response.TransactionID = ctrans.TransID.ToString();
                response.TransactionAmount = ctrans.Amount;
                response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = Constants.RESULTMSG_SYSTEM_ERROR;
                response.ReferenceNumber = ctrans.ReferenceNumber;
            }

            return response;
        }

        private static void SetPostAddressActive(string AuthPlatformUID, int currentPostAddressActive)
        {
            //return;
            int postAddressActive = 1;

            if (currentPostAddressActive == 1)
                postAddressActive = 2;

            try
            {

                int rowsAffected = UpdatePostAddressActive(AuthPlatformUID, postAddressActive);

                string error = string.Empty;

                if (rowsAffected <= 0)
                    error = "PostAddressActive: Unable to switch to " + postAddressActive.ToString() + ".";
                else
                    error = "PostAddressActive: Switch to " + postAddressActive.ToString() + " successfully.";

                CommonUtility.Email.SendEmail("ERROR STATUS - TSYS SERVER OBJECT", error, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
            }
            catch (Exception ex)
            {
                CommonUtility.Email.SendEmail("ERROR STATUS - TSYS SERVER OBJECT", "SetPostAddressActive() failed: " + ex.Message, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
            }
        }

        private static int UpdatePostAddressActive(string AuthPlatformUID, int PostAddress)
        {
            int rowsAffected = 0;

            System.Data.SqlClient.SqlConnection conn = null;

            try
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new System.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();

                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_UpdatePlatformsPostAddressActive";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@AuthPlatformUID", AuthPlatformUID));
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@PostAddressActive", PostAddress));

                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (System.Data.SqlClient.SqlException exc)
            {
                rowsAffected = -1;
            }
            finally
            {
                if (conn != null)
                {
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        conn.Close();
                        conn = null;
                    }
                }
            }

            return rowsAffected;
        }

        private static string BuildRequestData(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;

            #region " Dummy Values For Certification "
            /*
            switch (ctrans.CustomInfo1.Trim().ToUpper())
            {
                case "RETAIL":

                    ctrans.Merchant.Classification = "00";

                    break;

                case "MOTO":

                    ctrans.Merchant.Classification = "08";

                    break;

                case "ECOMMERCE":

                    ctrans.Merchant.Classification = "59";

                    break;
            }
            */
            #endregion

            switch (ctrans.Merchant.Classification)
            {

                case "00":  // RETAIL

                    if (ctrans.Merchant.L2L3Data && ctrans.L2L3Qualified)
                    {
                        request = TsysServerObject_L3.BuildRetailL3Request(ctrans, response);
                    }
                    else
                    {
                        request = TsysServerObject_L3.BuildRetailRequest(ctrans, response);
                    }

                    break;

                case "08":  // MOTO

                    if (ctrans.Merchant.L2L3Data && ctrans.L2L3Qualified)
                    {
                        request = TsysServerObject_L3.BuildMotoL3Request(ctrans, response);
                    }
                    else
                    {
                        request = TsysServerObject_L3.BuildMotoRequest(ctrans, response);
                    }

                    break;

                default:    // ECOMMERCE

                    if (ctrans.Merchant.L2L3Data && ctrans.L2L3Qualified)
                    {
                        request = TsysServerObject_L3.BuildECommerceL3Request(ctrans, response);
                    }
                    else
                    {
                        request = TsysServerObject_L3.BuildECommerceRequest(ctrans, response);
                    }

                    break;

            }

            return request;
        }

        private static string BuildECommerceRequest(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;

            #region " Merchant Required Fields "

            string acquirerBIN = ctrans.Merchant.Tsys_AcquirerBin;
            string storeNumber = ctrans.Merchant.Tsys_StoreNumber.PadLeft(4, ZEROC);
            string developerID = "001521";
            string versionID = "B222";

            string merchantNumber = ctrans.Merchant.Tsys_MerchantNumber.PadLeft(12, ZEROC);
            string terminalNumber = ctrans.Merchant.Tsys_TerminalNumber;
            string categoryCode = ctrans.Merchant.SicCode;

            string tid = string.Empty;

            if (ctrans.TransID == 0)
                tid = ctrans.OriginalTransID.ToString();
            else
                tid = ctrans.TransID.ToString();

            tid = tid.PadLeft(4, '0');
            tid = tid.Substring(tid.Length - 4, 4);

            ctrans.BillingCountry = "840";
            ctrans.Currency = "840";

            string merchantName = ctrans.Merchant.BusinessDBAName;
            merchantName = merchantName.Length > 25 ? merchantName.ToUpper().Substring(0, 25) : merchantName.ToUpper().PadRight(25, SPACEC);

            string csPhoneNumber = ctrans.Merchant.BusinessDBAPhone.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
            csPhoneNumber = csPhoneNumber.Length > 4 ? csPhoneNumber.Insert(3, "-") : csPhoneNumber.PadRight(13, SPACEC);
            csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

            string merchantState = ctrans.Merchant.BusinessState.Length > 2 ? ctrans.Merchant.BusinessState.Substring(0, 2).ToUpper() : ctrans.Merchant.BusinessState.PadRight(2, SPACEC);

            #endregion

            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    #region
                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                                             // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                                             // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);                                 // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);                           // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                                            // Language Indicator = English
                    sb.Append("708");                                           // Time Zone Differential = PST
                    sb.Append(categoryCode);                                    // Merchant Category Code
                    sb.Append("Y");                                             // Requested ACI
                    sb.Append(tid);                                             // Transaction Sequence Number (Last Four of Meritus Transaction ID)

                    if (ctrans.Amount > 0.00m)
                    {
                        sb.Append("56");                                        // Transaction Code = Card Not Present
                        sb.Append("N");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }
                    else
                    {
                        sb.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)
                        sb.Append("@");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }

                    sb.Append("@");                                             // Account Data Source = No Card Reader                    
                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);
                    sb.Append(fs);

                    // BUILD AVS DATA HERE:                                  
                    if (!string.IsNullOrEmpty(ctrans.BillingAddress))
                    {
                        string address = ctrans.BillingAddress.Replace(" ", "");
                        address = address.Length > 23 ? address.Substring(0, 23) : address;

                        sb.Append(address);
                    }

                    sb.Append(SPACE);

                    string merchantZip = ctrans.BillingZip.Length > 5 ? ctrans.BillingZip.Substring(0, 5) : ctrans.BillingZip;
                    sb.Append(merchantZip);

                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(ctrans.Amount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));
                    sb.Append(BuildGroupIIIVersion014("7", true));                     // THIS IF FOR ECOMMERCE
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    sb.Append(BuildGroupIIIVersion034(false));

                    sb.Append(etx);

                    char LRC = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC;
                    #endregion

                    break;

                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCVoid:

                    if (response == null)
                    {
                        response = new ResponseCC();
                        response.TransactionAmount = ctrans.Amount;
                        response.Table14Data = ctrans.Table14Response;
                        response.AuthorizationCode = ctrans.AuthCode;
                        response.MerchantData = ctrans.MerchantData;
                        response.ResponseTransactionID = ctrans.ResponseTransID;
                        response.AuthorizationCharID = ctrans.AuthCharID;
                    }

                    #region
                    //string request = "D4." + acquirerBIN + merchantNumber + storeNumber + terminalNumber + "CR84084092705    007085999Y" + tid + "56N@" + cardNumber + fs + expDate + fs + fs + "8320           85284         " + fs + fs + "100" + fs + fs + fs + "MERITUS PAYMENT SOLUTIONSSANTA ANA    CA" + fs + fs + fs + "0148" + gs + "020" + developerID + versionID + fs + fs + (char)3;

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                   // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                   // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);       // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry); // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                  // Language Indicator = English
                    sb.Append("708");                 // Time Zone Differential = PST
                    sb.Append(categoryCode);          // Merchant Category Code

                    string aci = string.IsNullOrEmpty(response.AuthorizationCharID) ? " " : response.AuthorizationCharID;
                    aci = aci.Substring(0, 1);
                    sb.Append(aci);                   // Returned ACI: value returned in original authorization response                                                            

                    sb.Append(tid);
                    sb.Append("59");                  // Transaction Code = Card Not Present
                    sb.Append("N");                   // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    sb.Append("@");                   // Account Data Source = No Card Reader

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(response.TransactionAmount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);

                    sb.Append(response.Table14Data);

                    sb.Append(fs);

                    sb.Append(response.AuthorizationCode);

                    string[] merchantData = response.MerchantData.Split('|');

                    if (merchantData.Length == 2)
                    {
                        //5|041212181332
                        //  012345678901

                        sb.Append(merchantData[1].Substring(0, 6));
                        sb.Append(merchantData[1].Substring(6, 6));
                    }
                    else
                    {
                        sb.Append(DateTime.Now.ToString("MMddyy"));
                        sb.Append(DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0'));
                    }

                    sb.Append(response.ResponseTransactionID);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, false));

                    //sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    //sb.Append(BuildGroupIIIVersion033(false));
                    //sb.Append(fs);
                    //sb.Append(fs);

                    sb.Append(etx);

                    char LRC2 = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC2;

                    #endregion

                    break;

                default:

                    break;
            }

            return request;
        }

        private static string BuildMotoRequest(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;
            string TransactionCode = string.Empty;

            #region " Merchant Required Fields "

            string acquirerBIN = ctrans.Merchant.Tsys_AcquirerBin;
            string storeNumber = ctrans.Merchant.Tsys_StoreNumber.PadLeft(4, ZEROC);
            string developerID = "001521";
            string versionID = "B222";

            string merchantNumber = ctrans.Merchant.Tsys_MerchantNumber.PadLeft(12, ZEROC);
            string terminalNumber = ctrans.Merchant.Tsys_TerminalNumber;
            string categoryCode = ctrans.Merchant.SicCode;

            string tid = ctrans.TransID.ToString().Substring(ctrans.TransID.ToString().Length - 4, 4);

            ctrans.BillingCountry = "840";
            ctrans.Currency = "840";

            string merchantName = ctrans.Merchant.BusinessDBAName.ToUpper();
            merchantName = merchantName.Length > 25 ? merchantName.Substring(0, 25) : merchantName.PadRight(25, SPACEC);

            string csPhoneNumber = ctrans.Merchant.BusinessDBAPhone.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
            csPhoneNumber = csPhoneNumber.Length > 4 ? csPhoneNumber.Insert(3, "-") : csPhoneNumber.PadRight(13, SPACEC);
            csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

            string merchantState = ctrans.Merchant.BusinessState.Length > 2 ? ctrans.Merchant.BusinessState.Substring(0, 2).ToUpper() : ctrans.Merchant.BusinessState.PadRight(2, SPACEC);

            #endregion

            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    #region
                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                                             // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                                             // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);                                 // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);                           // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                                            // Language Indicator = English
                    sb.Append("708");                                           // Time Zone Differential = PST
                    sb.Append(categoryCode);                                    // Merchant Category Code
                    sb.Append("Y");                                             // Requested ACI
                    sb.Append(tid);                                             // Transaction Sequence Number (Last Four of Meritus Transaction ID)                                          

                    if (ctrans.Amount > 0.00m)
                    {
                        sb.Append("56");                                        // Transaction Code = Card Not Present
                        sb.Append("N");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }
                    else
                    {
                        sb.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)
                        sb.Append("@");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }

                    sb.Append("@");                                             // Account Data Source = No Card Reader
                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);
                    sb.Append(fs);

                    // BUILD AVS DATA HERE:                                  
                    if (!string.IsNullOrEmpty(ctrans.BillingAddress))
                    {
                        string address = ctrans.BillingAddress.Replace(" ", "");
                        address = address.Length > 23 ? address.Substring(0, 23) : address;

                        sb.Append(address);

                        sb.Append(SPACE);
                    }

                    string merchantZip = ctrans.BillingZip.Length > 5 ? ctrans.BillingZip.Substring(0, 5) : ctrans.BillingZip;
                    sb.Append(merchantZip);

                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(ctrans.Amount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    switch (ctrans.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            sb.Append(BuildGroupIIIVersion001(true));

                            break;

                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:

                            sb.Append(BuildGroupIIIVersion001(true));

                            break;

                        default:

                            break;
                    }

                    sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));
                    sb.Append(BuildGroupIIIVersion014("1", true));                     // THIS IF FOR MOTO   
                    //sb.Append(BuildGroupIIIVersion022(true));
                    //sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));
                    sb.Append(BuildGroupIIIVersion034(true));
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, false));

                    sb.Append(etx);

                    //sb = new StringBuilder();
                    //sb.Append("D4.999995");
                    //sb.Append(etx);

                    char LRC = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC;
                    #endregion

                    break;

                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCVoid:

                    if (response == null)
                    {
                        response = new ResponseCC();
                        response.TransactionAmount = ctrans.Amount;
                        response.Table14Data = ctrans.Table14Response;
                        response.AuthorizationCode = ctrans.AuthCode;
                        response.MerchantData = ctrans.MerchantData;
                        response.ResponseTransactionID = ctrans.ResponseTransID;
                        response.AuthorizationCharID = ctrans.AuthCharID;
                    }

                    #region
                    //string request = "D4." + acquirerBIN + merchantNumber + storeNumber + terminalNumber + "CR84084092705    007085999Y" + tid + "56N@" + cardNumber + fs + expDate + fs + fs + "8320           85284         " + fs + fs + "100" + fs + fs + fs + "MERITUS PAYMENT SOLUTIONSSANTA ANA    CA" + fs + fs + fs + "0148" + gs + "020" + developerID + versionID + fs + fs + (char)3;

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                         // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                         // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);             // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);       // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                        // Language Indicator = English
                    sb.Append("708");                       // Time Zone Differential = PST
                    sb.Append(categoryCode);                // Merchant Category Code

                    string aci = string.IsNullOrEmpty(response.AuthorizationCharID) ? " " : response.AuthorizationCharID;
                    aci = aci.Substring(0, 1);
                    sb.Append(aci);                   // Returned ACI: value returned in original authorization response                                        

                    sb.Append(tid);
                    sb.Append("59");                        // Transaction Code = Card Not Present
                    sb.Append("N");                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    sb.Append("@");                         // Account Data Source = No Card Reader

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(response.TransactionAmount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);

                    sb.Append(response.Table14Data);

                    sb.Append(fs);

                    sb.Append(response.AuthorizationCode);

                    string[] merchantData = response.MerchantData.Split('|');

                    if (merchantData.Length == 2)
                    {
                        sb.Append(merchantData[1].Substring(0, 6));
                        sb.Append(merchantData[1].Substring(6, 6));
                    }
                    else
                    {
                        sb.Append(DateTime.Now.ToString("MMddyy"));
                        sb.Append(DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0'));
                    }

                    sb.Append(response.ResponseTransactionID);
                    sb.Append(fs);

                    //sb.Append(BuildGroupIIIVersion033(ctrans.CardType, true));
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, false));

                    sb.Append(etx);

                    char LRC2 = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC2;

                    #endregion

                    break;

                default:

                    break;
            }

            return request;
        }

        private static string BuildRetailRequest(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;

            #region " Merchant Required Fields "

            string acquirerBIN = ctrans.Merchant.Tsys_AcquirerBin;
            string storeNumber = ctrans.Merchant.Tsys_StoreNumber.PadLeft(4, ZEROC);
            string developerID = "001521";
            string versionID = "B222";

            string merchantNumber = ctrans.Merchant.Tsys_MerchantNumber.PadLeft(12, ZEROC);
            string terminalNumber = ctrans.Merchant.Tsys_TerminalNumber;
            string categoryCode = ctrans.Merchant.SicCode;

            string tid = ctrans.TransID.ToString().Substring(ctrans.TransID.ToString().Length - 4, 4);

            ctrans.BillingCountry = "840";
            ctrans.Currency = "840";

            string merchantName = ctrans.Merchant.BusinessDBAName.ToUpper();
            merchantName = merchantName.Length > 25 ? merchantName.Substring(0, 25) : merchantName.PadRight(25, SPACEC);

            string csPhoneNumber = ctrans.Merchant.BusinessDBAPhone.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
            csPhoneNumber = csPhoneNumber.Length > 4 ? csPhoneNumber.Insert(3, "-") : csPhoneNumber.PadRight(13, SPACEC);
            csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

            string merchantState = ctrans.Merchant.BusinessState.Length > 2 ? ctrans.Merchant.BusinessState.Substring(0, 2).ToUpper() : ctrans.Merchant.BusinessState.PadRight(2, SPACEC);

            #endregion

            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    #region
                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                                             // Device Code = Reserved For Third Party Developers Q
                    sb.Append("R");                                             // Industry Code = Retail R
                    sb.Append(ctrans.Currency);                                 // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);                           // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                                            // Language Indicator = English
                    sb.Append("708");                                           // Time Zone Differential = PST
                    sb.Append(categoryCode);                                    // Merchant Category Code
                    sb.Append("Y");                                             // Requested ACI
                    sb.Append(tid);                                             // Transaction Sequence Number (Last Four of Meritus Transaction ID)

                    if (ctrans.Amount > 0.00m)
                        sb.Append("54");                                         // Transaction Code = 54 must be used on all Card Present Purchases, whether the account number is captured from a mag stripe read or manually entered.
                    else
                        sb.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)

                    if (string.IsNullOrEmpty(ctrans.TrackData2))                // keyed transaction
                    {
                        if (ctrans.Amount > 0.00m)
                            sb.Append("M");                                     // Cardholder ID Code = Card Present: Unable to read Mag stripe, sending Address Verification Data
                        else
                            sb.Append("@");

                        sb.Append("T");                                         // Account Data Source = T - Keyed/Track 2 Capable                        
                        sb.Append(ctrans.CardNumber);
                        sb.Append(fs);
                        sb.Append(ctrans.CardExpDateMMYY);
                        sb.Append(fs);
                        sb.Append(fs);

                        // BUILD AVS DATA HERE:                                  
                        if (!string.IsNullOrWhiteSpace(ctrans.BillingAddress))
                        {
                            string address = ctrans.BillingAddress.Replace(" ", "");
                            address = address.Length > 23 ? address.Substring(0, 23) : address;

                            sb.Append(address);

                            sb.Append(SPACE);
                        }

                        string merchantZip = ctrans.BillingZip.Length > 5 ? ctrans.BillingZip.Substring(0, 5) : ctrans.BillingZip;
                        sb.Append(merchantZip);

                    }
                    else                                                        // swiped transaction
                    {
                        sb.Append("@");                                         // Cardholder ID Code = Cardholder Signature - No PIN pad available
                        sb.Append("D");                                         // Account Data Source = Full magnetic stripe read and transmit, Track two

                        // ENTER TRACK 2 DATA HERE
                        sb.Append(ctrans.TrackData2);

                        sb.Append(fs);
                    }

                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(ctrans.Amount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    if (string.IsNullOrEmpty(ctrans.TrackData2))                       // keyed transaction
                        sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));

                    sb.Append(BuildGroupIIIVersion034(true));
                    //sb.Append(BuildGroupIIIVersion022(true));
                    //sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, false));

                    sb.Append(etx);

                    char LRC = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC;
                    #endregion

                    break;

                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCVoid:

                    if (response == null)
                    {
                        response = new ResponseCC();
                        response.TransactionAmount = ctrans.Amount;
                        response.Table14Data = ctrans.Table14Response;
                        response.AuthorizationCode = ctrans.AuthCode;
                        response.MerchantData = ctrans.MerchantData;
                        response.ResponseTransactionID = ctrans.ResponseTransID;
                        response.AuthorizationCharID = ctrans.AuthCharID;
                    }

                    #region
                    //string request = "D4." + acquirerBIN + merchantNumber + storeNumber + terminalNumber + "CR84084092705    007085999Y" + tid + "56N@" + cardNumber + fs + expDate + fs + fs + "8320           85284         " + fs + fs + "100" + fs + fs + fs + "MERITUS PAYMENT SOLUTIONSSANTA ANA    CA" + fs + fs + fs + "0148" + gs + "020" + developerID + versionID + fs + fs + (char)3;

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                   // Device Code = Reserved For Third Party Developers Q
                    sb.Append("R");                   // Industry Code = Retail R
                    sb.Append(ctrans.Currency);       // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry); // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                  // Language Indicator = English
                    sb.Append("708");                 // Time Zone Differential = PST
                    sb.Append(categoryCode);          // Merchant Category Code

                    string aci = string.IsNullOrEmpty(response.AuthorizationCharID) ? " " : response.AuthorizationCharID;
                    aci = aci.Substring(0, 1);
                    sb.Append(aci);                   // Returned ACI: value returned in original authorization response                                        

                    sb.Append(tid);
                    sb.Append("59");                  // Transaction Code = Card Not Present

                    if (ctrans.EntryMode == 301)      // swiped transaction
                    {
                        sb.Append("@");               // Cardholder ID Code = Cardholder Signature - No PIN pad available
                        sb.Append("D");               // Account Data Source = Full magnetic stripe read and transmit, Track two
                    }
                    else                              // keyed transaction
                    {
                        sb.Append("@");               // Cardholder ID Code = Card Present: Unable to read Mag stripe, sending Address Verification Data
                        sb.Append("T");               // Account Data Source = T - Keyed/Track 2 Capable                        
                    }

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(response.TransactionAmount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);

                    sb.Append(response.Table14Data);

                    sb.Append(fs);

                    sb.Append(response.AuthorizationCode);

                    string[] merchantData = response.MerchantData.Split('|');

                    if (merchantData.Length == 2)
                    {
                        //5|041212181332
                        //  012345678901

                        sb.Append(merchantData[1].Substring(0, 6));
                        sb.Append(merchantData[1].Substring(6, 6));
                    }
                    else
                    {
                        sb.Append(DateTime.Now.ToString("MMddyy"));
                        sb.Append(DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0'));
                    }

                    sb.Append(response.ResponseTransactionID);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, false));

                    sb.Append(etx);

                    char LRC2 = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC2;

                    #endregion

                    break;

                default:

                    break;
            }

            return request;
        }

        private static string BuildGroupIIIVersion000(bool includeGS)
        {
            if (includeGS)
                return "000" + gs;

            return "000";
        }

        private static string BuildGroupIIIVersion001(bool includeGS)
        {
            if (includeGS)
                return "001" + "!010" + gs;

            return "001" + "!010";
        }

        private static string BuildGroupIIIVersion007(string cvv, bool includeGS)
        {
            string data = string.Empty;

            if (string.IsNullOrEmpty(cvv))
            {
                data = ZERO + ZERO + SPACE + SPACE + SPACE + SPACE;
            }
            else
            {
                if (cvv == "000")
                {
                    // Verification Code is present but illegible
                    data = "21" + SPACEC + SPACEC + SPACEC + SPACEC;
                }
                else
                {
                    // Verification code is present / Response code and the Verification Code result code should be returned
                    data = "11" + cvv.PadLeft(4, SPACEC);
                }
            }

            if (includeGS)
                return "007" + data + gs;

            return "007" + data;
        }

        private static string BuildGroupIIIVersion014(string indicator, bool includeGS)
        {
            if (includeGS)
                return "014" + indicator + gs;

            return "014" + indicator;
        }

        private static string BuildGroupIIIVersion020(string developerID, string versionID, bool includeGS)
        {
            if (includeGS)
                return "020" + developerID + versionID + fs + fs + gs;

            return "020" + developerID + versionID + fs + fs;
        }

        private static string BuildGroupIIIVersion022(bool includeGS)
        {
            if (includeGS)
                return "022" + gs;

            return "022";
        }

        private static string BuildGroupIIIVersion026(CardType cardType, bool includeGS)
        {
            string flag = "A";

            //switch (cardType)
            //{
            //    case CardType.CT_302_Discover_06_16:
            //        flag = "D";
            //        break;
            //}

            if (includeGS)
                return "026" + flag + fs + gs;

            return "026" + flag + fs;
        }

        private static string BuildGroupIIIVersion028(string zip, bool includeGS)
        {
            if (includeGS)
                return "028" + "AXITDCE" + sp + "24CFFROST@EMAILADDRESS.COMCH" + sp + "14PHX.QW.AOL.COMHBT46MOZILLA/4.0" + sp + "(COMPATIBLE;" + sp + "MSIE 5.0;" + sp + "WINDOWS" + sp + "95)STC03840SM" + sp + "0202MPS08TKDC315U127.142.005.056602555121200" + gs;

            return "028" + zip + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs;
        }

        private static string BuildGroupIIIVersion029(string zip, bool includeGS)
        {
            string billingAddress = "54321" + fs + "123 FRONT STREET" + fs + fs + fs + fs + "JOHN" + fs + "SMITH" + fs + "3213214321" + fs + fs + fs + fs + fs + fs + fs + fs + fs;

            if (!string.IsNullOrWhiteSpace(zip))
                billingAddress = zip + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs + fs;

            if (includeGS)
                return "029" + billingAddress + gs;

            return "029" + billingAddress;

        }

        private static string BuildGroupIIIVersion033(CardType cardType, bool includeGS)
        {
            switch (cardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:

                    if (includeGS)
                        return "033" + "34" + gs;

                    return "033" + "17";

                default:

                    return string.Empty;
            }
        }

        /// <summary>
        /// Build POS DATA for Auth
        /// </summary>
        /// <param name="ctrans"></param>
        /// <param name="entryMode"></param>
        /// <param name="includeGS"></param>
        /// <param name="isCardPresent"></param>
        /// <returns></returns>
        private static string BuildGroupIIIVersion027(CreditCardTransaction ctrans, int entryMode, bool includeGS, bool isCardPresent)
        {

            string s1 = "B"; //Subfield 1: Terminal data - card data input capability
            string s2 = "0"; //Subfield 2: terminal data - cardholder authentication capability
            string s3 = "0"; //Subfield 3: terminal data - card capture capability
            string s4 = "1"; //Subfield 4: terminal operating environment
            string s5 = "0"; //Subfield 5: cardholder present data
            string s6 = "1"; //Subfield 6: card present data
            string s7 = "2"; //Subfield 7: card data - input mode
            string s8 = "0"; //Subfield 8: cardholder authentication method
            string s9 = "0"; //Subfield 9: cardholder authentication entity
            string s10 = "1"; //Subfield 10: card data output capability
            string s11 = "1"; //Subfield 11: terminal data output capability
            string s12 = "0"; //Subfield 12: PIN capture capability

            //Manual entry
            if (entryMode == Constants.ENTRYMODE_MANUAL) // Keyed
            {
                s4 = "1";
                s7 = "6";
                s8 = "0";
                s9 = "0";
            }

            if (!isCardPresent)
            {
                s5 = "1"; //card not present
                s6 = "0"; //card not present
            }

            string flag = s1 + s2 + s3 + s4 + s5 + s6 + s7 + s8 + s9 + s10 + s11 + s12;

            if (includeGS)
                return "027" + flag + gs;

            return "027" + flag;
        }

        private static string BuildGroupIIIVersion034(bool includeGS)
        {
            if (includeGS)
                return "034" + gs;

            return "034";
        }

        private static string BuildGroupIIIVersion048(bool includeGS)
        {
            if (includeGS)
                return "048" + gs;

            return "048";
        }

        private static string BuildGroupIIIVersion049(bool includeGS)
        {
            if (includeGS)
                return "049" + fs + gs;

            return "049" + fs;
        }

        private static string BuildGroupIIIVersion061(bool includeGS)
        {
            if (includeGS)
                return "061" + gs;

            return "061";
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

        private static ResponseCC ParseResponseData(CreditCardTransaction ctrans, string responseData)
        {
            ResponseCC response = new ResponseCC();

            try
            {
                if (string.IsNullOrEmpty(responseData))
                {
                    // throw system error in here.
                    throw new Exception("INVALID HOST RESPONSE");
                }
                else
                {
                    if (responseData.Length >= 3)  // responseData must be at least 3 characters => <STX><ETX><LRC>  // <STX><BLAH><BLAH><BLAH><ETX><LRC>
                    {
                        char stx = (char)2;
                        char etx = (char)3;
                        char fs = (char)28;
                        char gs = (char)29;

                        // calculate LRC here:
                        char LRC = Convert.ToChar(CalculateLRC(responseData.Substring(1, responseData.Length - 2)));

                        if (LRC == responseData[responseData.Length - 1])
                        {
                            if (responseData[0] == stx && responseData[responseData.Length - 2] == etx) // find the stx/etx
                            {
                                string buffer = responseData.Substring(1, responseData.Length - 3);

                                int[] bitLengths = new int[20] { 1, 1, 1, 1, 4, 4, 1, 4, 2, 6, 6, 6, 16, 1, 12, 1, 15, 1, 4, 1 };

                                int currentIndex = 0;

                                for (int i = 0; i < bitLengths.Length; i++)
                                {
                                    #region " Group I Response "
                                    switch (i)
                                    {
                                        case 3:
                                            // ***field 03 Returned ACI (4.115): Transactions..AuthCharID (required for settlement)
                                            response.AuthorizationCharID = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 6:
                                            // ***field 06 Authorization Source Code (4.26) : Transactions..MerchantData (required for settlement)
                                            response.MerchantData = buffer.Substring(currentIndex, bitLengths[i]);
                                            // can we save this field into Transactions..MerchantData, don't know which field to save this into????
                                            break;
                                        case 7:
                                            // ***field 07 Transaction Sequence Number      (4.145): Transactions..TransID (just save to db)
                                            string seqNumberResponse = buffer.Substring(currentIndex, bitLengths[i]);

                                            string tid = string.Empty;

                                            if (ctrans.TransID == 0)
                                                tid = ctrans.OriginalTransID.ToString();
                                            else
                                                tid = ctrans.TransID.ToString();

                                            if (seqNumberResponse == tid.Substring(tid.Length - seqNumberResponse.Length))  // found match
                                            {
                                                response.TransactionID = tid;
                                            }
                                            else
                                            {
                                                // we received a response that does not correspond to
                                                // the current CreditCardTransaction ctrans.
                                            }

                                            break;

                                        case 8:
                                            // ***field 08 Response Code (4.113): Transactions..ResponseCode (required for settlement)
                                            response.ResponseCode = buffer.Substring(currentIndex, bitLengths[i]);

                                            response.StatusID = 19;
                                            response.ResponseMessage = Constants.RESULTMSG_PROVIDER_DENIAL;

                                            //if (response.ResponseCode == "00" || response.ResponseCode == "10")
                                            if (response.ResponseCode == "00" || response.ResponseCode == "85") // tsys 1080eis page130/page73
                                            {
                                                if (ctrans.OriginalTransTypeID == TransTypeID.None || ctrans.TransTypeID == TransTypeID.CCVoid)
                                                {
                                                    response.StatusID = 0;
                                                    response.ResponseMessage = Constants.RESULTMSG_SUCCESS;
                                                }
                                            }

                                            break;
                                        case 9:
                                            // ***field 09 Approval Code (4.21) : Transactions..AuthCode (required for settlement)
                                            response.AuthorizationCode = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;

                                        case 10:    // DateTime: MMDDYY
                                            // ***field 10 Local Transaction Date (4.87) : Transactions..MerchantData (required for settlement) - need to append
                                            response.MerchantData += "|" + buffer.Substring(currentIndex, bitLengths[i]);
                                            break;

                                        case 11:    // DateTime: HHMMSS
                                            // ***field 11 Local Transaction Time (4.88) : Transactions..MerchantData (required for settlement) - need to append
                                            response.MerchantData += buffer.Substring(currentIndex, bitLengths[i]);
                                            break;

                                        case 12:
                                            // ***field 12 Authorization Response Text (4.25) : Transactions..HostMsg (just save to db)
                                            response.HostMessage = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 13:
                                            // ***field 13 AVS Result Code (4.10) : Transactions..ResponseAVSCode (required for settlement)
                                            response.AVSResponseCode = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 14:
                                            // ***field 14 Retrieval Reference Number (4.114): Transactions..ResponseTransID (required for settlement)
                                            response.ResponseTransactionID = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 15:
                                            // ***field 15 Mkt. Specific Data Identifier (4.89) : Transactions..MarketSpecData (just save to db)
                                            response.MarketSpecData = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 16:
                                            // ***field 16 Transaction Identifier           (4.144): Transactions..Table14Response (required for settlement) If “MAV” is in positions 5-7 of this field, the transaction should not be submitted for capture.
                                            // THIS FIELD CAN EITHER HAVE A LENGTH OF 0 OR 15
                                            if (buffer[currentIndex] == fs) // <FS> field separator   
                                            {
                                                currentIndex++;     // advance the index
                                                bitLengths[i] = 0;  // since no data bitLengths for this position is 0
                                            }
                                            else
                                            {
                                                response.Table14Data = buffer.Substring(currentIndex, bitLengths[i]);
                                            }

                                            break;
                                        case 18:
                                            // ***field 18 Validation Code (4.150): Transactions..ValidationCode (required for settlement)
                                            if (buffer[currentIndex] == fs) // <FS> field separator                                        
                                            {
                                                currentIndex++;     // advance the index
                                                bitLengths[i] = 0;  // since no data bitLengths for this position is 0
                                            }
                                            else
                                            {
                                                response.ValidationCode = buffer.Substring(currentIndex, bitLengths[i]);
                                            }
                                            break;
                                        default:

                                            break;
                                    }
                                    #endregion

                                    currentIndex += bitLengths[i];
                                }

                                if (buffer.Length - currentIndex > 0)  // we stil have data left in the buffer, it must be GroupIII Data                     
                                    TsysServerObject_L3.ParseGroupIIIData(ctrans, response, buffer.Substring(currentIndex));
                            }
                            else
                            {
                                throw new Exception("TRANSACTION NOT COMPLETE");
                            }
                        }
                        else
                        {
                            throw new Exception("COULD NOT MATCH TRANSACTION");
                        }
                    }
                    else
                    {
                        throw new Exception("INVALID HOST RESPONSE");
                    }
                }

                #region " TESTING ONLY FOR FULL REVERSAL "
                /*
                switch (ctrans.CustomInfo1.Trim().ToUpper())
                {
                    case "RETAIL":

                        if (ctrans.CardType == CardType.CT_302_Discover_06_16 && ctrans.Amount == 4.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            ctrans.Amount = ctrans.Amount;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        if ((ctrans.CardType == CardType.CT_305_MasterCard_05_16 || ctrans.CardType == CardType.CT_305_MasterCard_36_16) && ctrans.Amount == 3.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        break;

                    case "MOTO":

                        if ((ctrans.CardType == CardType.CT_306_VISA_04_16) && ctrans.Amount == 32.49M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        if ((ctrans.CardType == CardType.CT_310_Diners_03_14) && ctrans.Amount == 6.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        if ((ctrans.CardType == CardType.CT_305_MasterCard_36_16 || ctrans.CardType == CardType.CT_305_MasterCard_05_16) && ctrans.Amount == 7.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }
                        
                        break;

                    case "ECOMMERCE":

                        

                        break;
                }            
                */
                #endregion
            }
            catch (Exception ex)
            {
                // THROW SYSTEM ERROR IN HERE. LRC DOES NOT MATCH
                response = new ResponseCC();
                response.TransactionID = ctrans.TransID.ToString();
                response.TransactionAmount = ctrans.Amount;
                response.StatusID = Constants.RESULT_INVALID_RESPONSE_DATA;
                response.ResponseMessage = ex.Message; // Constants.RESULTMSG_INVALID_RESPONSE_DATA;
                response.ReferenceNumber = ctrans.ReferenceNumber;
            }
            finally
            {

            }

            return response;
        }

        private static byte CalculateLRC(byte[] ba, int offset, int length)
        {
            byte lrc = 0x0; for (int i = offset; i < length; i++)
                lrc ^= ba[i]; return lrc;
        }

        private static byte CalculateLRC(string s, int offset, int length)
        {
            byte[] b = Encoding.ASCII.GetBytes(s);
            byte l = CalculateLRC(b, offset, length); return l;
        }

        private static byte CalculateLRC(string s)
        {
            byte l = CalculateLRC(s, 0, s.Length);
            return l;
        }

        private static void ParseGroupIIIData(CreditCardTransaction ctrans, ResponseCC responseCC, string data)
        {
            if (!string.IsNullOrEmpty(data) && responseCC != null)
            {
                char fs = (char)28;
                char gs = (char)29;

                string[] groups = data.Split(gs);

                for (int i = 0; i < groups.Length; i++)
                {
                    if (groups[i].Length >= 3)
                    {
                        string version = groups[i].Substring(0, 3);

                        int[] bitLengths = null;
                        int currentIndex = 0;

                        switch (version)
                        {
                            case "007":  // CVV

                                #region " CVV "

                                bitLengths = new int[2] { 3, 1 };

                                for (int j = 0; j < bitLengths.Length; j++)
                                {
                                    if (groups[i].Length >= (currentIndex + bitLengths[j]))
                                    {
                                        switch (j)
                                        {
                                            case 1:

                                                responseCC.CVV2ResponseCode = groups[i].Substring(currentIndex, bitLengths[j]);

                                                break;

                                            default:

                                                break;
                                        }
                                    }

                                    currentIndex += bitLengths[j];
                                }

                                #endregion

                                break;

                            case "014":  // MOTO/ECOMMERCE

                                #region " MOTO/ECOMMERCE "

                                // DOES NOT HAVE ADDITIONAL FIELDS BUT 014

                                #endregion

                                break;

                            case "020":  // DEVELOPER INFORMATION

                                #region " DEVELOPER INFORMATION "

                                // DOES NOT HAVE ADDITIONAL FIELDS BUT 020

                                #endregion

                                break;

                            case "022":  // ADDITIONAL AMOUNTS

                                #region " ADDITIONAL AMOUNTS 0220010840C000000000555 "

                                string[] fields = groups[i].Split(fs);

                                bitLengths = new int[21] { 3, 2, 2, 3, 1, 12, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };

                                string accountType = string.Empty;
                                string amountType = string.Empty;
                                string currencyCode = string.Empty;
                                string amountSign = string.Empty;
                                string amount = string.Empty;

                                int index = 0;

                                for (int j = 0; j < fields.Length; j++)
                                {
                                    switch (j)
                                    {
                                        case 0:

                                            if (fields[j].Length > 3)
                                            {
                                                accountType = fields[j].Substring(3, 2);
                                            }

                                            break;
                                        case 1:
                                            amountType = fields[j];
                                            break;
                                        case 2:
                                            currencyCode = fields[j];
                                            break;
                                        case 3:
                                            amountSign = fields[j];
                                            break;
                                        case 4:
                                            amount = fields[j];

                                            if (!string.IsNullOrEmpty(amount))
                                            {
                                                decimal settledAmount = Decimal.Parse(amount) / 100;

                                                // 2012-11-18 DO NOT SUPPORT PARTIAL AUTHORIZATION
                                                //if (ctrans.Amount != settledAmount)
                                                //{
                                                responseCC.StatusID = Constant.RESULT_INSUFFICIENT_FUNDS;
                                                responseCC.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                                                responseCC.TransactionAmount = settledAmount;
                                                //}
                                            }

                                            break;
                                        default:
                                            index++;
                                            break;
                                    }

                                    index += fields[j].Length;
                                }

                                currentIndex += index;

                                #endregion

                                break;

                            case "026":  // PRODUCT PARTICIPATION GROUP

                                string test2 = string.Empty;

                                break;

                            case "034":  // CARD LEVEL RESULTS

                                #region " CARD LEVEL RESULTS "

                                try
                                {
                                    bitLengths = new int[3] { 3, 2, 1 };

                                    //dummy test
                                    //groups[i] = "034" + fs;

                                    for (int j = 0; j < bitLengths.Length; j++)
                                    {
                                        //if (groups[i].Length >= (currentIndex + bitLengths[j]))
                                        //{
                                        switch (j)
                                        {
                                            case 1:

                                                if (groups[i][currentIndex] == fs)  // does not contain card level results ie. card level results length == 0
                                                    responseCC.CAVVResponseMessage = string.Empty;
                                                else  // contains card level results.        
                                                    //responseCC.CAVVResponseMessage = "AB"; // groups[i].Substring(currentIndex, bitLengths[j]);
                                                    responseCC.CAVVResponseMessage = groups[i].Substring(currentIndex, bitLengths[j] + 1);
                                                break;

                                            default:

                                                break;
                                        }
                                        //}

                                        currentIndex += bitLengths[j];
                                    }
                                }
                                catch
                                {

                                }

                                #endregion

                                break;

                            // ADD ADDITIONAL GROUPIII DATA GROUPS HERE
                        }
                    }
                }
            }
        }

        /// <summary>
        /// New methods used to build request for Level 3 transactions.
        /// </summary>
        /// <param name="ctrans"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private static string BuildECommerceL3Request(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;

            #region " Merchant Required Fields "

            string acquirerBIN = ctrans.Merchant.Tsys_AcquirerBin;
            string storeNumber = ctrans.Merchant.Tsys_StoreNumber.PadLeft(4, ZEROC);
            string developerID = "001521";
            string versionID = "B222";

            string merchantNumber = ctrans.Merchant.Tsys_MerchantNumber.PadLeft(12, ZEROC);
            string terminalNumber = ctrans.Merchant.Tsys_TerminalNumber;
            string categoryCode = ctrans.Merchant.SicCode;

            string tid = string.Empty;

            if (ctrans.TransID == 0)
                tid = ctrans.OriginalTransID.ToString();
            else
                tid = ctrans.TransID.ToString();

            tid = tid.PadLeft(4, '0');
            tid = tid.Substring(tid.Length - 4, 4);

            ctrans.BillingCountry = "840";
            ctrans.Currency = "840";

            string merchantName = ctrans.Merchant.BusinessDBAName;
            merchantName = merchantName.Length > 25 ? merchantName.ToUpper().Substring(0, 25) : merchantName.ToUpper().PadRight(25, SPACEC);

            string csPhoneNumber = ctrans.Merchant.BusinessDBAPhone.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
            csPhoneNumber = csPhoneNumber.Length > 4 ? csPhoneNumber.Insert(3, "-") : csPhoneNumber.PadRight(13, SPACEC);
            csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

            string merchantState = ctrans.Merchant.BusinessState.Length > 2 ? ctrans.Merchant.BusinessState.Substring(0, 2).ToUpper() : ctrans.Merchant.BusinessState.PadRight(2, SPACEC);

            #endregion

            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    #region

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                                             // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                                             // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);                                 // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);                           // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                                            // Language Indicator = English
                    sb.Append("708");                                           // Time Zone Differential = PST
                    sb.Append(categoryCode);                                    // Merchant Category Code
                    // sb.Append("Y");                                             // Requested ACI

                    if (ctrans.TransTypeID == TransTypeID.CCChargeRecurring)
                        sb.Append("R");                                             // Requested ACI
                    else
                        sb.Append("Y");                                             // Requested ACI

                    sb.Append(tid);                                             // Transaction Sequence Number (Last Four of Meritus Transaction ID)

                    if (ctrans.Amount > 0.00m)
                    {
                        sb.Append("56");                                        // Transaction Code = Card Not Present
                        sb.Append("N");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }
                    else
                    {
                        sb.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)
                        sb.Append("@");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }

                    //sb.Append("@");                                             // Account Data Source = No Card Reader
                    sb.Append("T");
                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);
                    sb.Append(fs);

                    // BUILD AVS DATA HERE:                                  
                    if (!string.IsNullOrEmpty(ctrans.BillingAddress))
                    {
                        string address = ctrans.BillingAddress.Replace(" ", "");
                        address = address.Length > 23 ? address.Substring(0, 23) : address;

                        sb.Append(address);
                    }

                    sb.Append(SPACE);

                    string merchantZip = ctrans.BillingZip.Length > 5 ? ctrans.BillingZip.Substring(0, 5) : ctrans.BillingZip;
                    sb.Append(merchantZip);

                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(ctrans.Amount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    sb.Append(BuildGroupIIIVersion022(true));
                    sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));
                    sb.Append(BuildGroupIIIVersion014("7", true));                     // THIS IF FOR ECOMMERCE

                    switch (ctrans.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            sb.Append(BuildGroupIIIVersion001(true));
                            //sb.Append(BuildGroupIIIVersion017(true,false)); -- TO DO
                            sb.Append(BuildGroupIIIVersion034(true));
                            sb.Append(BuildGroupIIIVersion061(true));

                            break;

                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:

                            sb.Append(BuildGroupIIIVersion001(true));
                            //sb.Append(BuildGroupIIIVersion019(true, ctrans, false));

                            break;

                        case CardType.CT_307_AMEX_03_15:

                            //TO DO
                            //sb.Append(BuildGroupIIIVersion028(ctrans.BillingZip, true));
                            //sb.Append(BuildGroupIIIVersion029(ctrans.BillingZip, true));
                            //sb.Append(BuildGroupIIIVersion048(true));

                            break;

                        default:

                            break;
                    }

                    sb.Append(BuildGroupIIIVersion027(ctrans, ctrans.EntryMode, false, false));

                    sb.Append(etx);


                    char LRC = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC;
                    #endregion

                    break;

                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCVoid:

                    if (response == null)
                    {
                        response = new ResponseCC();
                        response.TransactionAmount = ctrans.Amount;
                        response.Table14Data = ctrans.Table14Response;
                        response.AuthorizationCode = ctrans.AuthCode;
                        response.MerchantData = ctrans.MerchantData;
                        response.ResponseTransactionID = ctrans.ResponseTransID;
                        response.AuthorizationCharID = ctrans.AuthCharID;
                    }

                    #region
                    //string request = "D4." + acquirerBIN + merchantNumber + storeNumber + terminalNumber + "CR84084092705    007085999Y" + tid + "56N@" + cardNumber + fs + expDate + fs + fs + "8320           85284         " + fs + fs + "100" + fs + fs + fs + "MERITUS PAYMENT SOLUTIONSSANTA ANA    CA" + fs + fs + fs + "0148" + gs + "020" + developerID + versionID + fs + fs + (char)3;

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                   // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                   // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);       // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry); // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                  // Language Indicator = English
                    sb.Append("708");                 // Time Zone Differential = PST
                    sb.Append(categoryCode);          // Merchant Category Code

                    string aci = string.IsNullOrEmpty(response.AuthorizationCharID) ? " " : response.AuthorizationCharID;
                    aci = aci.Substring(0, 1);
                    sb.Append(aci);                   // Returned ACI: value returned in original authorization response                                                            

                    sb.Append(tid);
                    sb.Append("59");                  // Transaction Code = Card Not Present
                    sb.Append("N");                   // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    sb.Append("@");                   // Account Data Source = No Card Reader

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(response.TransactionAmount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);

                    sb.Append(response.Table14Data);

                    sb.Append(fs);

                    sb.Append(response.AuthorizationCode);

                    string[] merchantData = response.MerchantData.Split('|');

                    if (merchantData.Length == 2)
                    {
                        //5|041212181332
                        //  012345678901

                        sb.Append(merchantData[1].Substring(0, 6));
                        sb.Append(merchantData[1].Substring(6, 6));
                    }
                    else
                    {
                        sb.Append(DateTime.Now.ToString("MMddyy"));
                        sb.Append(DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0'));
                    }

                    sb.Append(response.ResponseTransactionID);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    if (ctrans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        sb.Append(BuildGroupIIIVersion034(true));
                        sb.Append(BuildGroupIIIVersion061(true));
                    }

                    sb.Append(BuildGroupIIIVersion027(ctrans, ctrans.EntryMode, false, false));

                    sb.Append(etx);

                    char LRC2 = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC2;

                    #endregion

                    break;

                default:

                    break;
            }

            return request;
        }

        private static string BuildMotoL3Request(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;
            string TransactionCode = string.Empty;

            #region " Merchant Required Fields "

            string acquirerBIN = ctrans.Merchant.Tsys_AcquirerBin;
            string storeNumber = ctrans.Merchant.Tsys_StoreNumber.PadLeft(4, ZEROC);
            string developerID = "001521";
            string versionID = "B222";

            string merchantNumber = ctrans.Merchant.Tsys_MerchantNumber.PadLeft(12, ZEROC);
            string terminalNumber = ctrans.Merchant.Tsys_TerminalNumber;
            string categoryCode = ctrans.Merchant.SicCode;

            string tid = ctrans.TransID.ToString().Substring(ctrans.TransID.ToString().Length - 4, 4);

            ctrans.BillingCountry = "840";
            ctrans.Currency = "840";

            string merchantName = ctrans.Merchant.BusinessDBAName.ToUpper();
            merchantName = merchantName.Length > 25 ? merchantName.Substring(0, 25) : merchantName.PadRight(25, SPACEC);

            string csPhoneNumber = ctrans.Merchant.BusinessDBAPhone.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
            csPhoneNumber = csPhoneNumber.Length > 4 ? csPhoneNumber.Insert(3, "-") : csPhoneNumber.PadRight(13, SPACEC);
            csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

            string merchantState = ctrans.Merchant.BusinessState.Length > 2 ? ctrans.Merchant.BusinessState.Substring(0, 2).ToUpper() : ctrans.Merchant.BusinessState.PadRight(2, SPACEC);

            #endregion

            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    #region
                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                                             // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                                             // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);                                 // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);                           // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                                            // Language Indicator = English
                    sb.Append("708");                                           // Time Zone Differential = PST
                    sb.Append(categoryCode);                                    // Merchant Category Code
                    sb.Append("Y");                                             // Requested ACI
                    sb.Append(tid);                                             // Transaction Sequence Number (Last Four of Meritus Transaction ID)                                          

                    if (ctrans.Amount > 0.00m)
                    {
                        sb.Append("56");                                        // Transaction Code = Card Not Present
                        sb.Append("N");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }
                    else
                    {
                        sb.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)
                        sb.Append("@");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    }

                    //sb.Append("@");                                             // Account Data Source = No Card Reader
                    sb.Append("T");                                             // Account Data Source = Manually Keyed

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);
                    sb.Append(fs);

                    // BUILD AVS DATA HERE:                                  
                    if (!string.IsNullOrEmpty(ctrans.BillingAddress))
                    {
                        string address = ctrans.BillingAddress.Replace(" ", "");
                        address = address.Length > 23 ? address.Substring(0, 23) : address;

                        sb.Append(address);

                        sb.Append(SPACE);
                    }

                    string merchantZip = ctrans.BillingZip.Length > 5 ? ctrans.BillingZip.Substring(0, 5) : ctrans.BillingZip;
                    sb.Append(merchantZip);

                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(ctrans.Amount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    switch (ctrans.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            sb.Append(BuildGroupIIIVersion001(true));

                            break;

                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:

                            sb.Append(BuildGroupIIIVersion001(true));

                            break;

                        default:

                            break;
                    }

                    sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));
                    sb.Append(BuildGroupIIIVersion014("1", true));                     // THIS IF FOR MOTO                       
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    sb.Append(BuildGroupIIIVersion022(true));
                    sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));

                    switch (ctrans.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            sb.Append(BuildGroupIIIVersion034(true));
                            sb.Append(BuildGroupIIIVersion061(true));

                            break;

                        case CardType.CT_307_AMEX_03_15:

                            //TO DO
                            //sb.Append(BuildGroupIIIVersion028(ctrans.BillingZip, true));
                            //sb.Append(BuildGroupIIIVersion029(ctrans.BillingZip, true));

                            break;
                    }

                    sb.Append(BuildGroupIIIVersion027(ctrans, ctrans.EntryMode, false, false));

                    sb.Append(etx);
                    char LRC = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC;
                    #endregion

                    break;

                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCVoid:

                    if (response == null)
                    {
                        response = new ResponseCC();
                        response.TransactionAmount = ctrans.Amount;
                        response.Table14Data = ctrans.Table14Response;
                        response.AuthorizationCode = ctrans.AuthCode;
                        response.MerchantData = ctrans.MerchantData;
                        response.ResponseTransactionID = ctrans.ResponseTransID;
                        response.AuthorizationCharID = ctrans.AuthCharID;
                    }

                    #region
                    //string request = "D4." + acquirerBIN + merchantNumber + storeNumber + terminalNumber + "CR84084092705    007085999Y" + tid + "56N@" + cardNumber + fs + expDate + fs + fs + "8320           85284         " + fs + fs + "100" + fs + fs + fs + "MERITUS PAYMENT SOLUTIONSSANTA ANA    CA" + fs + fs + fs + "0148" + gs + "020" + developerID + versionID + fs + fs + (char)3;

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                         // Device Code = Reserved For Third Party Developers Q
                    sb.Append("D");                         // Industry Code = Direct Marketing D
                    sb.Append(ctrans.Currency);             // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);       // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                        // Language Indicator = English
                    sb.Append("708");                       // Time Zone Differential = PST
                    sb.Append(categoryCode);                // Merchant Category Code

                    string aci = string.IsNullOrEmpty(response.AuthorizationCharID) ? " " : response.AuthorizationCharID;
                    aci = aci.Substring(0, 1);
                    sb.Append(aci);                   // Returned ACI: value returned in original authorization response                                        

                    sb.Append(tid);
                    sb.Append("59");                        // Transaction Code = Card Not Present
                    sb.Append("N");                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
                    //sb.Append("@");                         // Account Data Source = No Card Reader
                    sb.Append("T");                                         //Account data source code = Manually keyed, terminal has no card reading capability

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(response.TransactionAmount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);

                    sb.Append(response.Table14Data);

                    sb.Append(fs);

                    sb.Append(response.AuthorizationCode);

                    string[] merchantData = response.MerchantData.Split('|');

                    if (merchantData.Length == 2)
                    {
                        sb.Append(merchantData[1].Substring(0, 6));
                        sb.Append(merchantData[1].Substring(6, 6));
                    }
                    else
                    {
                        sb.Append(DateTime.Now.ToString("MMddyy"));
                        sb.Append(DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0'));
                    }

                    sb.Append(response.ResponseTransactionID);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));
                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    sb.Append(BuildGroupIIIVersion022(true));
                    sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));

                    if (ctrans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        sb.Append(BuildGroupIIIVersion034(true));
                        sb.Append(BuildGroupIIIVersion061(true));
                    }

                    sb.Append(BuildGroupIIIVersion027(ctrans, ctrans.EntryMode, false, false));

                    sb.Append(etx);

                    char LRC2 = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC2;

                    #endregion

                    break;

                default:

                    break;
            }

            return request;
        }

        private static string BuildRetailL3Request(CreditCardTransaction ctrans, ResponseCC response)
        {
            string request = string.Empty;

            #region " Merchant Required Fields "

            string acquirerBIN = ctrans.Merchant.Tsys_AcquirerBin;
            string storeNumber = ctrans.Merchant.Tsys_StoreNumber.PadLeft(4, ZEROC);
            string developerID = "001521";
            string versionID = "B222";

            string merchantNumber = ctrans.Merchant.Tsys_MerchantNumber.PadLeft(12, ZEROC);
            string terminalNumber = ctrans.Merchant.Tsys_TerminalNumber;
            string categoryCode = ctrans.Merchant.SicCode;

            string tid = ctrans.TransID.ToString().Substring(ctrans.TransID.ToString().Length - 4, 4);

            ctrans.BillingCountry = "840";
            ctrans.Currency = "840";

            string merchantName = ctrans.Merchant.BusinessDBAName.ToUpper();
            merchantName = merchantName.Length > 25 ? merchantName.Substring(0, 25) : merchantName.PadRight(25, SPACEC);

            string csPhoneNumber = ctrans.Merchant.BusinessDBAPhone.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
            csPhoneNumber = csPhoneNumber.Length > 4 ? csPhoneNumber.Insert(3, "-") : csPhoneNumber.PadRight(13, SPACEC);
            csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

            string merchantState = ctrans.Merchant.BusinessState.Length > 2 ? ctrans.Merchant.BusinessState.Substring(0, 2).ToUpper() : ctrans.Merchant.BusinessState.PadRight(2, SPACEC);

            #endregion

            StringBuilder sb = new StringBuilder();

            switch (ctrans.TransTypeID)
            {
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:

                    #region
                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                                             // Device Code = Reserved For Third Party Developers Q
                    sb.Append("R");                                             // Industry Code = Retail R
                    sb.Append(ctrans.Currency);                                 // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry);                           // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                                            // Language Indicator = English
                    sb.Append("708");                                           // Time Zone Differential = PST
                    sb.Append(categoryCode);                                    // Merchant Category Code
                    sb.Append("Y");                                             // Requested ACI
                    sb.Append(tid);                                             // Transaction Sequence Number (Last Four of Meritus Transaction ID)

                    if (ctrans.Amount > 0.00m)
                        sb.Append("54");                                         // Transaction Code = 54 must be used on all Card Present Purchases, whether the account number is captured from a mag stripe read or manually entered.
                    else
                        sb.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)

                    if (string.IsNullOrEmpty(ctrans.TrackData2))                // keyed transaction
                    {
                        if (ctrans.Amount > 0.00m)
                            sb.Append("M");                                     // Cardholder ID Code = Card Present: Unable to read Mag stripe, sending Address Verification Data
                        else
                            sb.Append("@");

                        sb.Append("T");                                         // Account Data Source = T - Keyed/Track 2 Capable                        
                        sb.Append(ctrans.CardNumber);
                        sb.Append(fs);
                        sb.Append(ctrans.CardExpDateMMYY);
                        sb.Append(fs);
                        sb.Append(fs);

                        // BUILD AVS DATA HERE:                                  
                        if (!string.IsNullOrWhiteSpace(ctrans.BillingAddress))
                        {
                            string address = ctrans.BillingAddress.Replace(" ", "");
                            address = address.Length > 23 ? address.Substring(0, 23) : address;

                            sb.Append(address);

                            sb.Append(SPACE);
                        }

                        string merchantZip = ctrans.BillingZip.Length > 5 ? ctrans.BillingZip.Substring(0, 5) : ctrans.BillingZip;
                        sb.Append(merchantZip);

                    }
                    else                                                        // swiped transaction
                    {
                        sb.Append("@");                                         // Cardholder ID Code = Cardholder Signature - No PIN pad available
                        sb.Append("D");                                         // Account Data Source = Full magnetic stripe read and transmit, Track two

                        // ENTER TRACK 2 DATA HERE
                        sb.Append(ctrans.TrackData2);

                        sb.Append(fs);
                    }

                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(ctrans.Amount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    switch (ctrans.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            sb.Append(BuildGroupIIIVersion001(true));

                            break;

                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:

                            sb.Append(BuildGroupIIIVersion001(true));

                            break;

                        case CardType.CT_307_AMEX_03_15:

                            //TO DO
                            //sb.Append(BuildGroupIIIVersion028(ctrans.BillingZip, true));
                            //sb.Append(BuildGroupIIIVersion029(ctrans.BillingZip, true));

                            break;

                        default:

                            break;
                    }

                    if (string.IsNullOrEmpty(ctrans.TrackData2))                       // keyed transaction
                        sb.Append(BuildGroupIIIVersion007(ctrans.CardCVV2, true));

                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    sb.Append(BuildGroupIIIVersion022(true));
                    sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));

                    if (ctrans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        sb.Append(BuildGroupIIIVersion034(true));
                        sb.Append(BuildGroupIIIVersion061(true));
                    }

                    sb.Append(BuildGroupIIIVersion027(ctrans, ctrans.EntryMode, false, true));

                    sb.Append(etx);

                    char LRC = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC;
                    #endregion

                    break;

                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCVoid:

                    if (response == null)
                    {
                        response = new ResponseCC();
                        response.TransactionAmount = ctrans.Amount;
                        response.Table14Data = ctrans.Table14Response;
                        response.AuthorizationCode = ctrans.AuthCode;
                        response.MerchantData = ctrans.MerchantData;
                        response.ResponseTransactionID = ctrans.ResponseTransID;
                        response.AuthorizationCharID = ctrans.AuthCharID;
                    }

                    #region
                    //string request = "D4." + acquirerBIN + merchantNumber + storeNumber + terminalNumber + "CR84084092705    007085999Y" + tid + "56N@" + cardNumber + fs + expDate + fs + fs + "8320           85284         " + fs + fs + "100" + fs + fs + fs + "MERITUS PAYMENT SOLUTIONSSANTA ANA    CA" + fs + fs + fs + "0148" + gs + "020" + developerID + versionID + fs + fs + (char)3;

                    sb.Append("D4.");
                    sb.Append(acquirerBIN);
                    sb.Append(merchantNumber);
                    sb.Append(storeNumber);
                    sb.Append(terminalNumber);
                    sb.Append("Q");                   // Device Code = Reserved For Third Party Developers Q
                    sb.Append("R");                   // Industry Code = Retail R
                    sb.Append(ctrans.Currency);       // Currency Code = 840 US Dollars
                    sb.Append(ctrans.BillingCountry); // County Code = 840 US
                    sb.Append(ctrans.Merchant.BusinessZip.PadRight(9, SPACEC));
                    sb.Append("00");                  // Language Indicator = English
                    sb.Append("708");                 // Time Zone Differential = PST
                    sb.Append(categoryCode);          // Merchant Category Code

                    string aci = string.IsNullOrEmpty(response.AuthorizationCharID) ? " " : response.AuthorizationCharID;
                    aci = aci.Substring(0, 1);
                    sb.Append(aci);                   // Returned ACI: value returned in original authorization response                                        

                    sb.Append(tid);
                    sb.Append("59");                  // Transaction Code = Card Not Present

                    if (ctrans.EntryMode == 301)      // swiped transaction
                    {
                        sb.Append("@");               // Cardholder ID Code = Cardholder Signature - No PIN pad available
                        sb.Append("D");               // Account Data Source = Full magnetic stripe read and transmit, Track two
                    }
                    else                              // keyed transaction
                    {
                        sb.Append("@");               // Cardholder ID Code = Card Present: Unable to read Mag stripe, sending Address Verification Data
                        sb.Append("T");               // Account Data Source = T - Keyed/Track 2 Capable                        
                    }

                    sb.Append(ctrans.CardNumber);
                    sb.Append(fs);
                    sb.Append(ctrans.CardExpDateMMYY);
                    sb.Append(fs);

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(String.Format("{0:0.##}", (Decimal.Round(response.TransactionAmount, 2) * 100)));

                    sb.Append(fs);
                    sb.Append(fs);
                    sb.Append(fs);

                    sb.Append(merchantName);
                    sb.Append(csPhoneNumber);
                    sb.Append(merchantState);

                    sb.Append(fs);

                    sb.Append(response.Table14Data);

                    sb.Append(fs);

                    sb.Append(response.AuthorizationCode);

                    string[] merchantData = response.MerchantData.Split('|');

                    if (merchantData.Length == 2)
                    {
                        sb.Append(merchantData[1].Substring(0, 6));
                        sb.Append(merchantData[1].Substring(6, 6));
                    }
                    else
                    {
                        sb.Append(DateTime.Now.ToString("MMddyy"));
                        sb.Append(DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0'));
                    }

                    sb.Append(response.ResponseTransactionID);
                    sb.Append(fs);

                    sb.Append(BuildGroupIIIVersion020(developerID, versionID, true));
                    sb.Append(BuildGroupIIIVersion022(true));
                    sb.Append(BuildGroupIIIVersion026(ctrans.CardType, true));

                    if (ctrans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        sb.Append(BuildGroupIIIVersion034(true));
                        sb.Append(BuildGroupIIIVersion061(true));
                    }

                    sb.Append(BuildGroupIIIVersion027(ctrans, ctrans.EntryMode, false, true));

                    sb.Append(etx);

                    char LRC2 = Convert.ToChar((CalculateLRC(sb.ToString())));

                    request = stx + sb.ToString() + LRC2;

                    #endregion

                    break;

                default:

                    break;
            }

            return request;
        }
    }
}