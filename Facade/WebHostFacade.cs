using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using PaymentXP.BusinessObjects;
using System.Configuration;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.Facade
{
    public class WebHostFacade
    {
        private static string _BaseUrl = null;

        public static string BaseUrl
        {
            get { return _BaseUrl; }
            set { _BaseUrl = value; }
        }

        public static ILogging Log = new Log();

        //stores the current merchant ip white list
        private static List<MerchantIPAccess> _IPAccess = new List<MerchantIPAccess>();

        public static List<MIDModification> _MIDMigrationList = new List<MIDModification>();

        public static List<Compliance> _CRMList = new List<Compliance>();

        //gets the time when the white list was refreshed, we'll use this to refresh
        //the white list so our white list doesn't go stale over a period of time and
        //we don't need to restart app pool to apply new ip entries
        private static DateTime _IPAccessLastRefreshed = DateTime.MinValue;
        private static DateTime _MIDMigrationListLastRefreshed = DateTime.MinValue;
        private static DateTime _CRMListLastRefreshed = DateTime.MinValue;

        //Ani DM-5044
        public static Dictionary<string, string> _secretKeys = new Dictionary<string, string>();

        public static List<MerchantIPAccess> IPAccess
        {
            get
            {
                //if the ip access list is older than a minute, then refresh it
                if (DateTime.Now.Subtract(_IPAccessLastRefreshed).TotalSeconds >= 60)
                {
                    lock (_IPAccess)
                    {
                        _IPAccess = DataMerchantApp.GetInstance().GetIPAccess();
                    }

                    _IPAccessLastRefreshed = DateTime.Now;
                }

                return _IPAccess;
            }
        }

        public static string ExecuteTransaction(HttpRequest request)
        {
            string response = string.Empty;
            CreditCardTransaction trxInfo = null;
            AchTransaction trxInfo2 = null;
            ResponseCC responseCC = new ResponseCC();
            ResponseACH responseACH = new ResponseACH(); ;
            ResponseCustomer responseCust = new ResponseCustomer();

            try
            {
                string transType = request["TransactionType"];

                if (transType != null)
                    transType = transType.ToUpper();


                #region " CreditCard "

                if (transType.StartsWith("CREDITCARD"))
                {
                    try
                    {
                        trxInfo = WebHostFacade.ParseRequest(request);
                    }
                    catch
                    {
                        responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                        responseCC.ResponseCode = "506";
                    }

                    if (trxInfo != null)
                    {
                        trxInfo.SourceApp = "WH";
                        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

                        try
                        {
                            responseCC = facade.AddTransaction(trxInfo);
                        }
                        catch (Exception exc)
                        {
                            responseCC = new ResponseCC();
                        }
                    }

                    response = responseCC.ToString();
                }

                #endregion

                #region " AddCustomerCCCharge "

                if (transType.IndexOf("CUSTOMER") != -1)
                {
                    if (transType.Equals("ADDCUSTOMERCCCHARGE"))
                    {
                        try
                        {
                            trxInfo = WebHostFacade.ParseRequest(request);
                        }
                        catch (Exception exc)
                        {
                            responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            responseCC.ResponseCode = "506";
                        }

                        if (trxInfo != null)
                        {
                            trxInfo.SourceApp = "WH";
                            trxInfo.EntryMode = Constants.ENTRYMODE_MANUAL;

                            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

                            try
                            {
                                responseCC = facade.AddCustomerTransaction(trxInfo);
                            }
                            catch (Exception exc)
                            {
                                responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                responseCC.ResponseCode = "505";
                            }
                            responseCC = trxInfo.TransactionResponse;

                        }

                        response = responseCC.ToString();

                    }
                    else if (transType.Equals("ADDCUSTOMERACHDEBIT") || transType.Equals("ADDCUSTOMERACHCREDIT"))
                    {
                        try
                        {
                            trxInfo2 = WebHostFacade.ParseACHRequest(request);
                        }
                        catch (Exception exc)
                        {
                            responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            responseCC.ResponseCode = "506";
                        }

                        if (trxInfo2 != null)
                        {

                            AchTransactionFacade facade = new AchTransactionFacade();

                            try
                            {
                                trxInfo2.OriginID = 27;
                                trxInfo2.BankAccountType = BankAccountType.Checking;
                                trxInfo2.TransactionResponse.Amount = trxInfo2.Amount;

                                facade.AddCustomerACH(trxInfo2);


                            }
                            catch (Exception exc)
                            {
                                responseACH.Success = 0;
                                responseACH.Message = "INVALID TRANSACTION";
                            }
                            responseACH = trxInfo2.TransactionResponse;

                        }

                        response = responseACH.ToString();

                    }
                }

                #endregion

                #region " ACH "

                if (transType.StartsWith("ACH"))
                {
                    AchTransactionFacade facade = new AchTransactionFacade();
                    try
                    {
                        trxInfo2 = WebHostFacade.ParseACHRequest(request);
                    }
                    catch (Exception exc)
                    {
                        responseACH.Success = 3;
                        responseACH.Message = "Error Parsing Parameters";
                    }

                    if (trxInfo2 != null)
                    {
                        trxInfo2.OriginID = 30;

                        try
                        {
                            switch (transType)
                            {
                                case "ACHDEBIT":
                                case "ACHCREDIT":
                                    //facade.AddTransaction(trxInfo2);
                                    break;
                                case "ACHREFUND":
                                    //facade.CreditTransactionWS(trxInfo2);
                                    break;
                                case "ACHVOID":
                                    //facade.VoidTransaction(trxInfo2);
                                    break;
                            }

                            responseACH = trxInfo2.TransactionResponse;
                        }
                        catch (Exception exc)
                        {
                            responseACH = new ResponseACH();
                        }
                    }

                    response = responseACH.ToString();

                }

                #endregion


            }
            catch (Exception exc)
            {
                responseCC = new ResponseCC();
                response = responseCC.ToString();
            }

            return response;
        }

        private static string GetWebHostType(HttpRequest request)
        {
            if (request["TRANSACTIONTYPE"] != null)
                return request["TRANSACTIONTYPE"].ToString();
            else if (request["X_LOGIN"] != null)
                return "AUTHNET";

            return null;
        }

        public static string ExecuteTransaction2(HttpRequest request, string reqId)
        {
            ResponseCC responseCC = new ResponseCC();
            Transaction trxInfo = null;

            string response = string.Empty;

            Log.InfoFormat("[{0}] Retrieving request type......", reqId);

            string type = WebHostFacade.GetWebHostType(request);

            Log.InfoFormat("[{0}] Request type: {1}", reqId, type);

            if (string.IsNullOrEmpty(type))
            {
                Log.ErrorFormat("[{0}] Invalid Transaction Type", reqId);
                responseCC.ResponseMessage = "Invalid Transaction Type";
                return responseCC.ToString();
            }

            try
            {
                iWebHost wh = WebHostFactory.Get(type, reqId);

                if (wh == null)
                {
                    Log.ErrorFormat("[{0}] Could not instantiate IWebHost", reqId);
                    responseCC = new ResponseCC();
                    response = responseCC.ToString();
                }
                else
                {
                    trxInfo = (Transaction)wh.ParseRequest(request);

                    if (trxInfo.StatusName == "3" 
                        || trxInfo.StatusName == "86"
                        || trxInfo.StatusName == "521")
                    {
                        if (type == "AUTHNET")
                        {
                            AuthNetResponse objANR = new AuthNetResponse(trxInfo);
                            objANR.Response = new ResponseCC();
                            objANR.Response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            objANR.Response.ResponseCode = "506";

                            response = objANR.Parse();
                        }
                        else if(trxInfo.StatusName == "521")
                        {
                            responseCC = new ResponseCC();
                            responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            responseCC.ResponseMessage = "INVALID EMAIL";
                            responseCC.ResponseCode = "521";
                            response = "PostedDate=" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + "&StatusID=" + responseCC.StatusID.ToString() + "&ResponseMessage=" + responseCC.ResponseMessage;

                            Log.ErrorFormat("[{0}] Error validating email: {1}", reqId, response);
                        }
                        else
                        {
                            responseCC = new ResponseCC();
                            responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            responseCC.ResponseMessage = "ERROR PARSING PARAMETERS";
                            response = "PostedDate=" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + "&StatusID=" + responseCC.StatusID.ToString() + "&ResponseMessage=" + responseCC.ResponseMessage;

                            Log.ErrorFormat("[{0}] Error parsing parameters: {1}", reqId, response);
                        }
                    }
                    else
                    {
                        trxInfo.MerchantIP = CommonUtility.WebUtil.GetTrueClientIP(request);
                        trxInfo.SSLProtocol = CommonUtility.WebUtil.GetSSLProtocol(request);
                        trxInfo.SSLCipher = CommonUtility.WebUtil.GetSSLCipher(request);
                        trxInfo.AkamaiSessionID = CommonUtility.WebUtil.GetAkamaiSessionID(request);

                        int merchantId;

                        bool access = true;

                        //there's this bug that happens in this line of code above: trxInfo = (Transaction)wh.ParseRequest(request);
                        //basically MerchantID is stored as an int in the Customer object and is stored as a string in the Transaction
                        //object, so when we cast the object as Transaction from Customer, we lose the MerchantID value and it gets
                        //set to null. man we gotta practice type safety! since i can't change the data type of MerchantID to string
                        //to fix this issue (it should really be an int), i have to deploy this stupid hack to check for the object type
                        //and then assign the MerchantID by recasting object back to Customer object...arggggg!!!!!!!!
                        if (trxInfo.GetType().Name == "Customer")
                        {
                            Customer obj = (Customer)trxInfo;
                            trxInfo.MerchantID = obj.MerchantID.ToString();
                        }

                        trxInfo.IsRecurring = CommonUtility.Util.if_s(request.Params["IsRecurring"],"") == "1" ? true : false;
                        if(int.TryParse(trxInfo.MerchantID, out merchantId))
                            access = ValidateIPAccess(merchantId, trxInfo.MerchantIP);

                        if (access)
                            response = wh.ExecuteTransaction(trxInfo);
                        else
                            throw new Exception("Unauthorized access");
                    }
                }
            }
            catch (Exception exc)
            {
                responseCC = new ResponseCC();
                response = responseCC.ToString();
            }

            return response;
        }

        public static CreditCardTransaction ParseRequest(HttpRequest request)
        {
            CreditCardTransaction trxInfo = null;

            if (request != null)
            {
                string TransactionType = request["TransactionType"];
                if (TransactionType != null)
                    TransactionType = TransactionType.ToUpper();

                TransTypeID transType = WebHostFacade.GetTransType(TransactionType);

                if (transType != TransTypeID.None)
                {
                    trxInfo = new CreditCardTransaction();

                    trxInfo.TransTypeID = transType;

                    trxInfo.MerchantID = WebHostFacade.GetStringValue(request["MerchantID"]);
                    trxInfo.MerchantKey = WebHostFacade.GetStringValue(request["MerchantKey"]);
                    trxInfo.CardNumber = WebHostFacade.GetStringValue(request["CardNumber"]);
                    trxInfo.CardExpDateMMYY = WebHostFacade.GetStringValue(request["ExpirationDateMMYY"]);
                    trxInfo.CardCVV2 = WebHostFacade.GetStringValue(request["CVV2"]);
                    trxInfo.Amount = WebHostFacade.GetDecimalValue(request["TransactionAmount"]);
                    //trxInfo.PartialAmount = WebHostFacade.GetDecimalValue(request["PartialAmount"]);
                    trxInfo.BillingFirstName = WebHostFacade.GetStringValue(request["BillingNameFirst"]);
                    trxInfo.BillingLastName = WebHostFacade.GetStringValue(request["BillingNameLast"]);
                    trxInfo.CustomerName = WebHostFacade.GetStringValue(request["BillingFullName"]);
                    trxInfo.BillingAddress = WebHostFacade.GetStringValue(request["BillingAddress"]);
                    trxInfo.BillingZip = WebHostFacade.GetStringValue(request["BillingZipCode"]);
                    trxInfo.BillingCity = WebHostFacade.GetStringValue(request["BillingCity"]);
                    trxInfo.BillingState = WebHostFacade.GetStringValue(request["BillingState"]);
                    trxInfo.BillingEmail = WebHostFacade.GetStringValue(request["EmailAddress"]);
                    trxInfo.BillingPhone = WebHostFacade.GetStringValue(request["PhoneNumber"]);
                    trxInfo.BillingCountry = WebHostFacade.GetStringValue(request["BillingCountry"]);
                    trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress1"]);
                    trxInfo.ShippingAddress2 = WebHostFacade.GetStringValue(request["ShippingAddress2"]);
                    trxInfo.ShippingCity = WebHostFacade.GetStringValue(request["ShippingCity"]);
                    trxInfo.ShippingState = WebHostFacade.GetStringValue(request["ShippingState"]);
                    trxInfo.ShippingZip = WebHostFacade.GetStringValue(request["ShippingZipCode"]);
                    trxInfo.ShippingCountry = WebHostFacade.GetStringValue(request["ShippingCountry"]);
                    trxInfo.CustomerIP = WebHostFacade.GetStringValue(request["ClientIPAddress"]);
                    trxInfo.ClerkID = WebHostFacade.GetStringValue(request["ClerkID"]);
                    trxInfo.ReferenceNumber = WebHostFacade.GetStringValue(request["ReferenceNumber"]);
                    trxInfo.CustomInfo1 = WebHostFacade.GetStringValue(request["CustomInfo1"]);
                    trxInfo.CustomInfo2 = WebHostFacade.GetStringValue(request["CustomInfo2"]);
                    trxInfo.CustomInfo3 = WebHostFacade.GetStringValue(request["CustomInfo3"]);
                    trxInfo.CustomInfo4 = WebHostFacade.GetStringValue(request["CustomInfo4"]);
                    trxInfo.CustomInfo5 = WebHostFacade.GetStringValue(request["CustomInfo5"]);
                    trxInfo.CustomInfo6 = WebHostFacade.GetStringValue(request["CustomInfo6"]);
                    trxInfo.CustomInfo7 = WebHostFacade.GetStringValue(request["CustomInfo7"]);
                    trxInfo.CustomInfo8 = WebHostFacade.GetStringValue(request["CustomInfo8"]);
                    trxInfo.CustomInfo9 = WebHostFacade.GetStringValue(request["CustomInfo9"]);
                    trxInfo.CustomInfo10 = WebHostFacade.GetStringValue(request["CustomInfo10"]);
                    trxInfo.CustomInfo11 = WebHostFacade.GetStringValue(request["CustomInfo11"]);
                    trxInfo.CustomInfo12 = WebHostFacade.GetStringValue(request["CustomInfo12"]);
                    trxInfo.CustomInfo13 = WebHostFacade.GetStringValue(request["CustomInfo13"]);
                    trxInfo.CustomInfo14 = WebHostFacade.GetStringValue(request["CustomInfo14"]);
                    trxInfo.CustomInfo15 = WebHostFacade.GetStringValue(request["CustomInfo15"]);
                    trxInfo.CustomInfo16 = WebHostFacade.GetStringValue(request["CustomInfo16"]);
                    trxInfo.CustomInfo17 = WebHostFacade.GetStringValue(request["CustomInfo17"]);
                    trxInfo.CustomInfo18 = WebHostFacade.GetStringValue(request["CustomInfo18"]);
                    trxInfo.CustomInfo19 = WebHostFacade.GetStringValue(request["CustomInfo19"]);
                    trxInfo.CustomInfo20 = WebHostFacade.GetStringValue(request["CustomInfo20"]);

                    // Fady Massoud
                    // Stored Credential
                    trxInfo.IsRecurring = CommonUtility.Util.if_b(request["IsRecurring"], false);
                    trxInfo.RecurID = CommonUtility.Util.if_l(request["RecurID"], 0);

                    trxInfo.PaymentMemo = WebHostFacade.GetStringValue(request["PaymentMemo"]);
                    trxInfo.TransID = WebHostFacade.GetLongValue(request["TransactionID"]);
                    trxInfo.CustomerID = WebHostFacade.GetStringValue(request["CustomerID"]);

                    // 2009-11-29 Level 2 Transactions
                    trxInfo.PurchaseCode = WebHostFacade.GetStringValue(request["PurchaseCode"]);
                    trxInfo.TaxAmount = WebHostFacade.GetStringValue(request["TaxAmount"]);
                    trxInfo.TaxIndicator = WebHostFacade.GetStringValue(request["TaxIndicator"]);
                    trxInfo.ShipToPostalCode = WebHostFacade.GetStringValue(request["ShipToPostalCode"]);
                    trxInfo.ShipFromPostalCode = WebHostFacade.GetStringValue(request["ShipFromPostalCode"]);
                    trxInfo.DutyAmount = WebHostFacade.GetStringValue(request["DutyAmount"]);
                    trxInfo.DiscountAmount = WebHostFacade.GetStringValue(request["DiscountAmount"]);
                    trxInfo.ProductDesc = WebHostFacade.GetStringValue(request["ProductDescription"]);

                    trxInfo.URLReferrer = WebHostFacade.GetStringValue(request["URLReferrer"]);
                    trxInfo.HostIPAddress = WebHostFacade.GetStringValue(request["HostIPAddress"]);

                }
            }

            return trxInfo;
        }

        public static AchTransaction ParseACHRequest(HttpRequest request)
        {
            AchTransaction trxInfo = new AchTransaction();
            string transType = null;

            if (request != null)
            {
                // TransTypeID transType = WebHostFacade.GetTransType(request.Form.Get("TransactionType"));

                transType = request["TransactionType"];
                if (transType != null)
                    transType = transType.ToUpper();


                if (transType != null)
                {


                    switch (transType)
                    {
                        case "ACHDEBIT":
                        case "ADDCUSTOMERACHDEBIT":
                            trxInfo.TransactionType = TransactionType.Sale;
                            break;
                        case "ACHCREDIT":
                        case "ADDCUSTOMERACHCREDIT":
                            trxInfo.TransactionType = TransactionType.Refund;
                            break;
                    }

                    trxInfo.MerchantID = WebHostFacade.GetStringValue(request["MerchantID"]);
                    trxInfo.MerchantKey = WebHostFacade.GetStringValue(request["MerchantKey"]);
                    trxInfo.ReferenceNumber = WebHostFacade.GetStringValue(request["ReferenceNumber"]);
                    trxInfo.TransactionResponse.ReferenceNumber = WebHostFacade.GetStringValue(request["ReferenceNumber"]);
                    trxInfo.TransactionResponse.Amount = WebHostFacade.GetDecimalValue(request["Amount"]);
                    trxInfo.TransactionResponse.TransID = WebHostFacade.GetStringValue(request["TransID"]);

                    trxInfo.Amount = WebHostFacade.GetDecimalValue(request["Amount"]);
                    trxInfo.RoutingNumber = WebHostFacade.GetStringValue(request["RoutingNumber"]);
                    trxInfo.AccountNumber = WebHostFacade.GetStringValue(request["AccountNumber"]);
                    trxInfo.AccountName = WebHostFacade.GetStringValue(request["AccountName"]);
                    trxInfo.BankAccountType = (BankAccountType)WebHostFacade.GetIntValue(request["BankAccountType"]);
                    trxInfo.Description = WebHostFacade.GetStringValue(request["Description"]);
                    trxInfo.CheckNumber = WebHostFacade.GetStringValue(request["CheckNumber"]);
                    trxInfo.CheckType = (CheckType)WebHostFacade.GetIntValue(request["ACHCheckType"]);
                    trxInfo.NextProcessDate = DataHandler.ParseMMDDYYDate(request["ProcessDate"]);
                    trxInfo.CustomerID = WebHostFacade.GetStringValue(request["CustomerID"]);
                    trxInfo.TransID = WebHostFacade.GetLongValue(request["TransID"]);

                    if (request["CreditAmount"] != null)
                        trxInfo.Amount = WebHostFacade.GetDecimalValue(request["CreditAmount"]);
                }
            }

            return trxInfo;
        }

        public static TransTypeID GetTransType(string transType)
        {
            switch (transType)
            {

                case "CREDITCARDAUTHORIZATION": return TransTypeID.CCAuthorize;
                case "CREDITCARDSETTLE": return TransTypeID.CCSettle;
                case "CREDITCARDCAPTURE": return TransTypeID.CCSettle; //overloaded type for settle
                case "CREDITCARDCAPTUREONLY": return TransTypeID.CCCaptureOnly;
                case "CREDITCARDCHARGE":
                case "CCCharge": return TransTypeID.CCCharge;
                case "CREDITCARDCREDIT": return TransTypeID.CCReturn;
                case "CREDITCARDCREDITBLIND": return TransTypeID.CCReturnBlind;
                case "CREDITCARDVOID": return TransTypeID.CCVoid;
                case "CREDITCARDREBILL": return TransTypeID.CCRebill;
                case "CREDITCARDRECURRINGCHARGE": return TransTypeID.CCChargeRecurring;
                case "CREDITCARDRECURRINGUPDATE": return TransTypeID.CCChargeRecurringUpdate;
                case "GETCREDITCARDTRANSACTION": return TransTypeID.GetCCTransaction;
                case "CREDITCARDADJUST": return TransTypeID.CCAdjust;
                case "CREDITCARDCLOSEBATCH": return TransTypeID.CCCloseBatch;
                case "CREDITCARDRELEASE": return TransTypeID.CCRelease;
                case "CREDITCARDCREDITREVERSAL": return TransTypeID.CCCreditReversal;

                //case "CREDITCARDPARTIALREVERSAL": return TransTypeID.CCAuthorizePartial;    //This Transaction Type is used for Reversal and renaming should be considered
                //case "CREDITCARDPARTIALAUTH": return TransTypeID.CCAuthorize;   //Use this for Partial Auth Transactions

                case "ADDCUSTOMERCCCHARGE": return TransTypeID.AddCustomerCCCharge;
                case "CREDITCARDHOSTED": return TransTypeID.CCCharge;
                case "HOSTCOMMUNICATIONTEST": return TransTypeID.CCCommTest;
                case "ACHCHECKINGHOSTED": return TransTypeID.ACHCheckingDebit;
                case "ACHSAVINGSHOSTED": return TransTypeID.ACHSavingsDebit;
                case "ADDCUSTOMER": return TransTypeID.AddCustomer;
                case "UPDATECUSTOMER": return TransTypeID.UpdateCustomer;
                case "GETCUSTOMER": return TransTypeID.GetCustomer;
                case "CUSTOMERHOSTED": return TransTypeID.CustomerHosted;
                case "GETMERCHANTPROFILE": return TransTypeID.GetMerchantProfile;

                case "PAYPALORDER": return TransTypeID.PayPalOrder;
                case "PAYPALSALE": return TransTypeID.PayPalSale;
                case "PAYPALAUTH": return TransTypeID.PayPalAuth;
                case "PAYPALCREDIT": return TransTypeID.PayPalCredit;
                case "PAYPALVOID": return TransTypeID.PayPalVoid;
                case "PAYPALCAPTURE": return TransTypeID.PayPalCapture;
                case "PAYPALREBILL": return TransTypeID.PayPalRebill;
                case "ADDCUSTOMERPAYPALCHARGE": return TransTypeID.AddCustomerPayPalCharge;
                case "PAYPALGET": return TransTypeID.PayPalGet;
                case "PAYPALDO": return TransTypeID.PayPalDo;

                default:
                    return TransTypeID.None;
            }

        }

        public static long GetLongValue(string name)
        {
            return string.IsNullOrEmpty(name) ? 0 : long.Parse(name.Trim());
        }

        public static int GetIntValue(string name)
        {
            return string.IsNullOrEmpty(name) ? 0 : int.Parse(name.Trim());
        }

        public static int GetIntSafeValue(string value)
        {
            try
            {
                int i = Int32.Parse(value);

                return i;
            }
            catch
            {
                return 0;
            }
        }

        public static string GetStringValue(string name)
        {
            return string.IsNullOrEmpty(name) ? string.Empty : name.Trim();
        }

        public static decimal GetDecimalValue(string name)
        {
            return string.IsNullOrEmpty(name) ? 0.00M : Decimal.Parse(name.Trim());
        }

        public static decimal GetMoneyValue(string value)
        {
            return string.IsNullOrEmpty(value) ? 0.00M : Decimal.Round(Decimal.Parse(value.Trim()), 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// the fingerprint is generated from the MD5 of the string: MerchantID^MerchantKey^Timestamp^CustomerID
        /// </summary>
        /// <param name="fingerprint"></param>
        /// <param name="merchant_id"></param>
        /// <param name="merchant_key">make sure its all UPPERCASE!</param>
        /// <param name="timestamp">epoch time in seconds. should be a 10 digit number</param>
        /// <param name="customer_id"></param>
        /// <returns></returns>
        public static bool ValidateFingerprintCustomer(string fingerprint, string merchant_id, string merchant_key, string timestamp, string customer_id)
        {
            bool ret = false;

            if (!string.IsNullOrEmpty(fingerprint)
                && !string.IsNullOrEmpty(merchant_id)
                && !string.IsNullOrEmpty(timestamp)
                && !string.IsNullOrEmpty(customer_id)
                )
            {
                // validate fingerprint

                string calculated_hash = CommonUtility.Security.getMd5Hash(string.Format("{0}^{1}^{2}^{3}",
                    merchant_id,
                    merchant_key.ToUpper().Trim(),
                    timestamp,
                    customer_id
                    ));

                if (calculated_hash == fingerprint)
                {
                    DateTime objDate = CommonUtility.Util.GetUTCDateTime(timestamp);

                    // must fall within a 2 hour window
                    if (DateTime.UtcNow.AddHours(-2) < objDate && DateTime.UtcNow.AddHours(2) > objDate)
                    {
                        ret = true;
                    }

                }

            }

            return ret;
        }

        private static bool ValidateIPAccess(int zid, string ip)
        {
            //figure out if merchant's ip is white listed. this solution is a little different.
            //we need to return true and say the merchant is white listed if the merchant
            //does not have any white listed entries in the white list collection. we need to do
            //this to keep the solution backwards compatible for existing merchants that do not 
            //have white listed IP addresses
            List<MerchantIPAccess> access = IPAccess.Where<MerchantIPAccess>(p => p.ZID == zid).ToList<MerchantIPAccess>();

            if (access.Count > 0)
            {
                //white list has been enabled for this merchant, so now we check to see if the source ip address
                //is white listed within our database
                foreach (MerchantIPAccess ipAccess in access)
                {
                    if (ip.Contains(ipAccess.IPAddress.Replace("*", "")))
                    {
                        return true;
                    }
                }

                return false;
            }

            return true;
        }



        public static List<MIDModification> MIDMigrationList
        {
            get
            {
                //if the MID migration list is older than 5 minutes, then refresh it
                if (DateTime.Now.Subtract(_MIDMigrationListLastRefreshed).TotalMinutes >= 5)
                {
                    lock (_MIDMigrationList)
                    {
                        _MIDMigrationList = MerchantFacade.GetMIDMigrations();
                    }

                    _MIDMigrationListLastRefreshed = DateTime.Now;
                }

                return _MIDMigrationList;
            }

        }

        public static List<Compliance> CRMList
        {
            get
            {
                //if the CRM list is older than 1 minutes, then refresh it
                if (DateTime.Now.Subtract(_CRMListLastRefreshed).TotalMinutes >= 1)
                {
                    lock (_CRMList)
                    {
                        _CRMList = MerchantFacade.GetCRMList();
                    }

                    _CRMListLastRefreshed = DateTime.Now;
                }

                return _CRMList;
            }
 
        }

        //Ani DM-5044
        public static Dictionary<string, string> SecretKeys
        {
            get
            {
                if (_secretKeys.Count <= 0)
                {
                    _secretKeys = MerchantFacade.GetSecretKeyList();
                }
                return _secretKeys;
            }
        }

    }
}