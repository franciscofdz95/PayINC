using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

using PaymentXP.DenariiAPI.net.denariisystems;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DenariiAPI
{
    public class DenariiSystems
    {
        public void Authorization_TEST()
        {
            // dummy test card
            DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
            DenariiPayResponse response = service.CreditCardAuthorize(30000, 1, "test1@3#", DenariiPayCardType.VISA, "4547010707341237", "1212", "123", "", "Firstname", "Lastname", "", "Santa Ana", "CA", "90210", "USA", "", 10.00d, 0, "", "", "", "", "", "", null);

            string test = "test";
        }

        public void Settle_TEST(long transactionID, string authCode, double amount)
        {            
            string sSubscriptionID = "9536";

            IPGProperty sequence = new IPGProperty();
            sequence.m_sKey = "Sequence";
            sequence.m_sValue = "R";

            IPGProperty[] ipgs = null;                

            if (string.IsNullOrEmpty(sSubscriptionID))
            {
                ipgs = new IPGProperty[] { sequence };
            }
            else
            {                    
                IPGProperty subscription = new IPGProperty();
                subscription.m_sKey = "RB_SUBSCRIBER_ID";
                subscription.m_sValue = sSubscriptionID;

                ipgs = new IPGProperty[] { sequence, subscription };
            }

            DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
        }

        public void Refund_TEST(int mid, int tid, string pw, int cardtypeID, string sSubscriptionID, string cardno, double amount, long responseTransID, string currency)
        {
            IPGProperty sequence = new IPGProperty();
            sequence.m_sKey = "Sequence";
            sequence.m_sValue = "R";

            IPGProperty[] ipgs = null;

            if (string.IsNullOrEmpty(sSubscriptionID))
            {
                ipgs = new IPGProperty[] { sequence };
            }
            else
            {
                IPGProperty subscription = new IPGProperty();
                subscription.m_sKey = "RB_SUBSCRIBER_ID";
                subscription.m_sValue = sSubscriptionID;

                ipgs = new IPGProperty[] { sequence, subscription };
            }

            DenariiPayCardType cardtype = DenariiPayCardType.Unknown;

            switch (cardtypeID)
            {
                case 4: cardtype = DenariiPayCardType.VISA; break;
                case 5: cardtype = DenariiPayCardType.MasterCard; break;
            }

            if (cardtype != DenariiPayCardType.Unknown)
            {
                DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
                DenariiPayResponse response = service.CreditCardRefund(mid, tid, pw, cardtype, cardno, amount, responseTransID, currency, ipgs);
            }

            string s = "";
        }

        public void Void_TEST()
        {
            string sSubscriptionID = "8446";

            IPGProperty sequence = new IPGProperty();
            sequence.m_sKey = "Sequence";
            sequence.m_sValue = "R";

            IPGProperty[] ipgs = null;

            if (string.IsNullOrEmpty(sSubscriptionID))
            {
                ipgs = new IPGProperty[] { sequence };
            }
            else
            {
                IPGProperty subscription = new IPGProperty();
                subscription.m_sKey = "RB_SUBSCRIBER_ID";
                subscription.m_sValue = sSubscriptionID;

                ipgs = new IPGProperty[] { sequence, subscription };
            }

            DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
            DenariiPayResponse response = service.CreditCardVoidSale(30022, 1, "S7b@91", DenariiPayCardType.VISA, "4217661476284583", 2.50, 380451, "f78ff390be54015ff412a21f2cf6f90257f7f835", "USD", ipgs);

            string s = "";
        }

        // authorization
        public DenariiResponse Authorization(DenariiRequest request)
        {
            DenariiResponse ccResponse = null;

            try
            {
                DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
                service.Url = ConfigurationManager.AppSettings.Get("DenariiPostUrl");
                
                IPGProperty sequence = new IPGProperty();
                sequence.m_sKey = "Sequence";
                sequence.m_sValue = "I";

                IPGProperty[] ipgs = null;

                //request.sSubscriptionID = "5";

                if (string.IsNullOrEmpty(request.sSubscriptionID))
                {
                    ipgs = new IPGProperty[] { sequence };
                }
                else
                {
                    sequence.m_sValue = "R";

                    IPGProperty subscription = new IPGProperty();
                    subscription.m_sKey = "RB_SUBSCRIBER_ID";
                    subscription.m_sValue = request.sSubscriptionID;

                    ipgs = new IPGProperty[] { sequence, subscription };
                }

                DenariiPayResponse response;

                switch (request.sClassification)
                {
                    case "08":  // MOTO

                        response = service.CreditCardSale(  request.nMerchantId,
                                                            request.nTerminalId,
                                                            request.sPasscode,
                                                            this.GetCardType(request.sCardNo),
                                                            request.sCardNo,
                                                            request.sExpirationDateYYMM,
                                                            request.sCCV2,
                                                            request.sEmail,
                                                            request.sFirstName,
                                                            request.sLastName,
                                                            request.sAddress,
                                                            request.sCity,
                                                            request.sState,
                                                            request.sZipCode,
                                                            request.sCountry,
                                                            request.sPhone,
                                                            request.nAmount,
                                                            request.nPreviousReferenceTransactionId,
                                                            request.sPreviousAuthorizationId,
                                                            request.sVerificationReferenceId,
                                                            request.sPin,
                                                            request.sText1,
                                                            request.sText2,
                                                            request.sCurrencyCode,
                                                            ipgs);

                        break;

                    default:                        

                        response = service.CreditCardAuthorize(request.nMerchantId,
                                                                request.nTerminalId,
                                                                request.sPasscode,
                                                                this.GetCardType(request.sCardNo),
                                                                request.sCardNo,
                                                                request.sExpirationDateYYMM,
                                                                request.sCCV2,
                                                                request.sEmail,
                                                                request.sFirstName,
                                                                request.sLastName,
                                                                request.sAddress,
                                                                request.sCity,
                                                                request.sState,
                                                                request.sZipCode,
                                                                request.sCountry,
                                                                request.sPhone,
                                                                request.nAmount,                                                                
                                                                request.nPreviousReferenceTransactionId,
                                                                request.sPreviousAuthorizationId,
                                                                request.sVerificationReferenceId,
                                                                request.sPin,
                                                                request.sText1,
                                                                request.sText2,
                                                                request.sCurrencyCode,
                                                                ipgs);

                        break;
                }

                ccResponse = this.BuildResponse(response, request);                   
            }
            catch (Exception ex)
            {
                //ccResponse = new DenariiResponse();
                //ccResponse.m_bSuccess = false;                
            }

            return ccResponse;
        }

        // settle
        public DenariiResponse Settle(DenariiRequest request)
        {
            DenariiResponse ccResponse = null;

            try
            {
                DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
                service.Url = ConfigurationManager.AppSettings.Get("DenariiPostUrl");

                IPGProperty sequence = new IPGProperty();
                sequence.m_sKey = "Sequence";
                sequence.m_sValue = "R";

                IPGProperty[] ipgs = null;

                //request.sSubscriptionID = "5";

                if (string.IsNullOrEmpty(request.sSubscriptionID))
                {
                    ipgs = new IPGProperty[] { sequence };
                }
                else
                {                    
                    IPGProperty subscription = new IPGProperty();
                    subscription.m_sKey = "RB_SUBSCRIBER_ID";
                    subscription.m_sValue = request.sSubscriptionID;

                    ipgs = new IPGProperty[] { sequence, subscription };
                }

                DenariiPayResponse response;

                switch (request.sClassification)
                {
                    case "08":  // MOTO

                        // dummy response the transaction has already been 
                        // settled since the initial transaction was a sale/charge.
                        response = new DenariiPayResponse();
                        response.m_bSuccess = true;
                        response.m_nResponseCode = 0;
                        response.m_Properties = new IPGProperty[0];

                        

                        break;

                    default:

                        response = service.CreditCardConfirmation(request.nMerchantId,
                                                                                request.nTerminalId,
                                                                                request.sPasscode,
                                                                                this.GetCardType(request.sCardNo),
                                                                                request.sCardNo,
                                                                                request.sExpirationDateYYMM,
                                                                                request.sCCV2,
                                                                                request.sEmail,
                                                                                request.sFirstName,
                                                                                request.sLastName,
                                                                                request.sAddress,
                                                                                request.sCity,
                                                                                request.sState,
                                                                                request.sZipCode,
                                                                                request.sCountry,
                                                                                request.sPhone,
                                                                                request.nAmount,
                                                                                request.nPreviousReferenceTransactionId,
                                                                                request.sPreviousAuthorizationId,
                                                                                request.sVerificationReferenceId,
                                                                                request.sPin,
                                                                                request.sText1,
                                                                                request.sText2,
                                                                                request.sCurrencyCode,
                                                                                ipgs);

                        break;

                }                

                ccResponse = this.BuildResponse(response, request);

            }
            catch (Exception ex)
            {
                //ccResponse = new DenariiResponse();
                //ccResponse.m_bSuccess = false;
            }

            return ccResponse;
        }

        // return        
        public DenariiResponse Return(DenariiRequest request)
        {
            DenariiResponse ccResponse = null;

            try
            {
                DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
                service.Url = ConfigurationManager.AppSettings.Get("DenariiPostUrl");

                DenariiPayResponse response = service.CreditCardRefund(request.nMerchantId,
                                                                            request.nTerminalId,
                                                                            request.sPasscode,
                                                                            this.GetCardType(request.sCardNo),
                                                                            request.sCardNo,                                                                            
                                                                            request.nAmount,
                                                                            request.nPreviousReferenceTransactionId,                                                                            
                                                                            request.sCurrencyCode,
                                                                            null);

                ccResponse = this.BuildResponse(response, request);

            }
            catch (Exception ex)
            {
                //ccResponse = new DenariiResponse();
                //ccResponse.m_bSuccess = false;
            }

            return ccResponse;            
        }

        // void
        public DenariiResponse Void(DenariiRequest request)
        {
            DenariiResponse ccResponse = null;

            try
            {
                DenariiPayWebServiceVersion23 service = new DenariiPayWebServiceVersion23();
                service.Url = ConfigurationManager.AppSettings.Get("DenariiPostUrl");

                DenariiPayResponse response = service.CreditCardVoidSale(request.nMerchantId,
                                                                            request.nTerminalId,
                                                                            request.sPasscode,
                                                                            this.GetCardType(request.sCardNo),
                                                                            request.sCardNo,
                                                                            request.nAmount,
                                                                            request.nPreviousReferenceTransactionId,
                                                                            request.sPreviousAuthorizationId,                                                                            
                                                                            request.sCurrencyCode,
                                                                            null);

                ccResponse = this.BuildResponse(response, request);

            }
            catch (Exception ex)
            {
                //ccResponse = new DenariiResponse();
                //ccResponse.m_bSuccess = false;
            }

            return ccResponse;    
        }

        private DenariiResponse BuildResponse(DenariiPayResponse response, DenariiRequest request)
        {
            DenariiResponse responseCC = new DenariiResponse();

            responseCC.m_bSuccess = response.m_bSuccess;
            responseCC.m_nAmount = response.m_nAmount;
            responseCC.m_nReferenceTransactionId = response.m_nReferenceTransactionId;
            responseCC.m_nResponseCode = response.m_nResponseCode;
            responseCC.m_nTransactionId = response.m_nTransactionId;
            responseCC.m_sAddress = response.m_sAddress;
            responseCC.m_sAuthorizationCode = response.m_sAuthorizationCode;
            responseCC.m_sCity = response.m_sCity;
            responseCC.m_sCountry = response.m_sCountry;
            responseCC.m_sExplanation = response.m_sExplanation;
            responseCC.m_sName = response.m_sName;
            responseCC.m_sResponseText = response.m_sResponseText;
            responseCC.m_sState = response.m_sState;
            responseCC.m_sZipcode = response.m_sZipcode;

            // retrieve sSubscriptionID from the request
            responseCC.m_SubscriptionID = request.sSubscriptionID;

            for (int i = 0; i < response.m_Properties.Length; i++)
            {
                if (response.m_Properties[i].m_sKey.ToUpper() == "RB_SUBSCRIBER_ID")
                {
                    // override sSubscriptionID from the response
                    // this should be the same as the request
                    responseCC.m_SubscriptionID = response.m_Properties[i].m_sValue;
                    break;
                }
            }

            #region " LOG RESPONSE FROM PAGO "
            try
            {
                CommonUtility.Logger.LogDebug(
                    this.GetValue("                                   m_bSuccess", response.m_bSuccess) + 
                    this.GetValue("m_nAmount", response.m_nAmount) + 
                    this.GetValue("m_nReferenceTransactionId", response.m_nReferenceTransactionId) + 
                    this.GetValue("m_nResponseCode", response.m_nResponseCode) + 
                    this.GetValue("m_nTransactionId", response.m_nTransactionId) + 
                    this.GetValue("m_sAddress", response.m_sAddress) + 
                    this.GetValue("m_sAuthorizationCode", response.m_sAuthorizationCode) + 
                    this.GetValue("m_sCity", response.m_sCity) + 
                    this.GetValue("m_sCountry", response.m_sCountry) +
                    this.GetValue("m_sExplanation", response.m_sExplanation) +
                    this.GetValue("m_sName", response.m_sName) +
                    this.GetValue("m_sResponseText", response.m_sResponseText) +
                    this.GetValue("m_sState", response.m_sState) +
                    this.GetValue("m_sZipcode", response.m_sZipcode)                    
                    );
            }
            catch
            {

            }
            #endregion

            return responseCC;
        }

        private string GetValue(string key, object value)
        {
            try
            {
                if (value == null)
                    return key + "=" + string.Empty + "&";

                return key + "=" + value.ToString() + "&";
            }
            catch
            {

            }

            return key + "=" + string.Empty + "&";
        }

        private DenariiPayCardType GetCardType(string cardNumber)
        {            
            // does not support diners/jcb cards

            if (cardNumber.Substring(0, 1) == "4" && cardNumber.Length == 16)
                return DenariiPayCardType.VISA;
            if (cardNumber.Substring(0, 1) == "5" && cardNumber.Length == 16)
                return DenariiPayCardType.MasterCard;
            if (cardNumber.Substring(0, 2) == "36" && cardNumber.Length == 16)
                return DenariiPayCardType.MasterCard;
            //if (cardNumber.Substring(0, 1) == "3" && cardNumber.Length == 14)
            //    return DenariiPayCardType.Diners;
            if (cardNumber.Substring(0, 1) == "3" && cardNumber.Length == 15)
                return DenariiPayCardType.AmericanExpress;
            //if (cardNumber.Substring(0, 1) == "3" && cardNumber.Length == 16)
            //    return DenariiPayCardType.JCB;
            if (cardNumber.Substring(0, 1) == "6" && cardNumber.Length == 16)
                return DenariiPayCardType.Discover;

            return DenariiPayCardType.Unknown;
        }

        public static bool IsAllowedCurrency(string merchantID, string currency, int type)
        {
            List<string> currencies = DenariiSystems.GetAllowedCurrencies(merchantID, type);

            return currencies.Contains(currency.ToUpper());
        }

        private static List<string> GetAllowedCurrencies(string merchantID, int type)
        {
            List<string> currencies = new List<string>();

            try
            {                
                SqlCommand cmd = new SqlCommand();                
                cmd.CommandText = "sp_SelectAllowCurrenciesCSV";
                cmd.CommandType = CommandType.StoredProcedure;

                //@merchant_id int = null
                //@currency_code  char(3) = null    
                //@EnableAuth bit = null
                //@EnableSettle bit = null

                cmd.Parameters.Add(new SqlParameter("@merchantid", merchantID));

                if(type == 1)
                    cmd.Parameters.Add(new SqlParameter("@EnableSettle", true));
                else
                    cmd.Parameters.Add(new SqlParameter("@EnableAuth", true));

                SqlDataReader dr = DenariiSystems.GetDataReader(cmd, DenariiSystems.ConnectStringTransDB());

                while (dr.Read())
                {
                    if (!currencies.Contains(dr["Code"].ToString().ToUpper()))
                        currencies.Add(dr["Code"].ToString().ToUpper());
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                currencies = new List<string>();
            }

            return currencies;
        }

        private static SqlDataReader GetDataReader(SqlCommand cmd, string ConnectionString)
        {
            SqlDataReader dr;

            try
            {
                cmd.CommandTimeout = 1000;
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.Connection.Open();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (SqlException e)
            {
                throw e;
            }
            return dr;

        }

        private static string ConnectStringTransDB()
        {
            CommonUtility.Crypto crypto = new CommonUtility.Crypto();
            string conn = string.Empty;
            conn = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
            conn += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
            conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
            conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";            
            return conn;
        }
    }
}
