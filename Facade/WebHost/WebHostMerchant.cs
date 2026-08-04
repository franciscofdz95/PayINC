using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Collections;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects.Logging;
using System.Linq;


namespace PaymentXP.Facade
{
    public class WebHostMerchant : WebHost
    {
        public static ILogging Log = new Log();

        public WebHostMerchant()
        {

        }

        public WebHostMerchant(string reqId)
        {
            this._RequestID = reqId;
        }

        public object MobileParseRequest(HttpRequest request, string MerchantKey, TransTypeID transType)
        {
            Customer cust = new Customer();
             
            try
            {
                if (request != null)
                {
                    string req = WebHost.MaskTransData(request.Form);

                    if (string.IsNullOrEmpty(req))
                        req = WebHost.MaskTransData(request.QueryString);

                    Log.InfoFormat("[{0}] Parsing merchant request: {1}", this._RequestID, req);

                    // string transType = CommonUtility.Util.if_s(request["TransactionType"]).ToUpper();

                    Log.InfoFormat("[{0}] Transaction type: {1}", this._RequestID, transType.ToString());

                    if (!string.IsNullOrEmpty(transType.ToString()))
                    {

                        string customer_id = CommonUtility.Util.if_s(request["CustomerID"]);
                        int merchant_id = CommonUtility.Util.if_i(request["MerchantID"], 0);
                        string merchant_key = CommonUtility.Util.if_s(request["MerchantKey"]);
                        merchant_key = String.IsNullOrEmpty(merchant_key) ? MerchantKey : merchant_key;

                        //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
                        MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(merchant_id.ToString()) && mm.OriginalMerchantKey.ToUpper().Equals(merchant_key.ToUpper())).FirstOrDefault();

                        if (CurrentMID != null)
                        {
                            merchant_id = Convert.ToInt32(CurrentMID.ModifiedZID);
                            merchant_key = CurrentMID.ModifiedMerchantKey;
                        }
                        
                        if (transType == TransTypeID.UpdateCustomer && !string.IsNullOrEmpty(customer_id) && merchant_id > 0)
                        {
                            Log.InfoFormat("[{0}] Retrieving Customer ID [{1}] for ZID [{2}]......", this._RequestID, customer_id, merchant_id);

                            // merchantid and customerid passed in, so we try an get the customer
                            cust = DataMerchantApp.GetInstance().GetCustomer(merchant_id.ToString(), customer_id);

                            if (cust == null)
                            {
                                // customer could not be found, so we treat as new
                                cust = new Customer();

                                Log.InfoFormat("[{0}] New Customer ID [{1}].", this._RequestID, customer_id);
                            }
                            else
                            {
                                Log.InfoFormat("[{0}] Customer ID [{1}] retrieved.", this._RequestID, customer_id);
                            }
                        }
                        cust.MerchantID = merchant_id;
                        cust.CustomerID = customer_id;
                        cust.TransTypeID = transType;
                        cust.MerchantKey = merchant_key;

                        //cust.CustomerName = CommonUtility.Util.if_s(request["CustomerName"], cust.CustomerName);
                        cust.BillingLastName = CommonUtility.Util.if_s(request["MLastName"], cust.BillingLastName);
                        cust.BillingFirstName = CommonUtility.Util.if_s(request["MFirstName"], cust.BillingFirstName);
                        cust.BillingAddress = CommonUtility.Util.if_s(request["MAddress"], cust.BillingAddress);
                        cust.BillingCity = CommonUtility.Util.if_s(request["MCity"], cust.BillingCity);
                        cust.BillingState = CommonUtility.Util.if_s(request["MState"], cust.BillingState);
                        cust.BillingZip = CommonUtility.Util.if_s(request["MZip"], cust.BillingZip);
                        cust.BillingCountry = "US";//CommonUtility.Util.if_s(request["Country"], cust.BillingCountry);
                        //cust.BillingPhone = CommonUtility.Util.if_s(request["Phone"], cust.BillingPhone);
                        //cust.BillingFax = CommonUtility.Util.if_s(request["Fax"], cust.BillingFax);
                        //cust.BillingEmail = CommonUtility.Util.if_s(request["Email"], cust.BillingEmail);
                        //cust.BankName = CommonUtility.Util.if_s(request["BankName"], cust.BankName);
                        //cust.AccountName = CommonUtility.Util.if_s(request["AccountName"], cust.AccountName);
                        //cust.AccountNumber = CommonUtility.Util.if_s(request["AccountNumber"], cust.AccountNumber);
                        //cust.RoutingNumber = CommonUtility.Util.if_s(request["RoutingNumber"], cust.RoutingNumber);
                        cust.CardNumber = CommonUtility.Util.if_s(request["MCardNumber"], cust.CardNumber);
                        cust.CardExpDate = CommonUtility.Util.if_s(request["MCardExpDate"], cust.CardExpDate);
                       
                        cust.MerchantID = merchant_id;
                        //cust.BankAccountType = CommonUtility.Util.if_s(request["BankAccountType"], cust.BankAccountType);
                        //cust.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"], cust.CustomerIP);
                        
                        //cust.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"], cust.ShippingAddress);
                        //cust.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"], cust.ShippingAddress2);
                        //cust.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"], cust.ShippingCity);
                        //cust.ShippingState = CommonUtility.Util.if_s(request["ShippingState"], cust.ShippingState);
                        //cust.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"], cust.ShippingZip);
                        //cust.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"], cust.ShippingCountry);

                        cust.TransID = CommonUtility.Util.if_l(request["TransactionID"], cust.TransID);

                        long paymentTokenId;

                        string token = CommonUtility.Util.if_s(request["Token"], "");

                        if (CommonUtility.Util.IsValidGuid(token))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from memory......", this._RequestID, token);

                            // first try, pull from static object
                            Token aT = DataToken.GetTokenFromMemory(token);

                            // second try, pull from database
                            if (aT == null)
                            {
                                Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from database......", this._RequestID, token);

                                aT = DataToken.SelectToken(token);

                                if (aT != null)
                                {
                                    Log.InfoFormat("[{0}] Token ID [{1}] retrieved from database.", this._RequestID, token);
                                    DataToken.GetTokens().Add(aT.TokenUID, aT);
                                }
                                else
                                {
                                    Log.ErrorFormat("[{0}] Cannot find Token ID [{1}].", this._RequestID, token);
                                }
                            }

                            if (aT != null && aT.IsValid)
                            {
                                switch (cust.TransTypeID)
                                {
                                    case TransTypeID.AddCustomer:
                                    case TransTypeID.UpdateCustomer:
                                        cust.AccountNumber = aT.AccountNumber ?? cust.AccountNumber;
                                        cust.RoutingNumber = aT.RoutingNumber ?? cust.RoutingNumber;
                                        cust.CardExpDate = aT.CardExpDate ?? cust.CardExpDate;
                                        cust.CardNumber = aT.CardNumber ?? cust.CardNumber;
                                        cust.CardNumberMask = aT.CardNumberMask ?? cust.CardNumberMask;

                                        if (!string.IsNullOrWhiteSpace(aT.CustomerID))
                                        {
                                            cust.CustomerID = aT.CustomerID;
                                        }

                                        break;

                                    case TransTypeID.CustomerHosted:
                                        cust.CustomerID = aT.CustomerID;
                                        break;
                                }
                            }
                            else
                            {
                                cust.AccountNumber = "";
                                cust.RoutingNumber = "";
                                cust.CardExpDate = "";
                                cust.CardNumber = "";
                                cust.CardNumberMask = "";
                                cust.CustomerID = "";

                                // error with token
                                cust.StatusName = "3";

                                Log.ErrorFormat("[{0}] Specified Token ID [{1}] is not valid.", this._RequestID, token);
                            }
                        }
                        else if (long.TryParse(token, out paymentTokenId))
                        {
                            Log.InfoFormat("[{0}] Retrieving Payment Token ID [{1}]......", this._RequestID, paymentTokenId);

                            IPaymentToken ptoken = DataPaymentToken.PaymentTokens[paymentTokenId];

                            if (ptoken.IsAccessible(merchant_id))
                            {
                                cust.CardNumber = ptoken.CardNumber;
                                cust.CardNumberMask = ptoken.CardNumberMask;
                                cust.PaymentTokenID = paymentTokenId;

                                Log.InfoFormat("[{0}] Payment Token ID [{1}] assigned to customer credit card info.", this._RequestID, paymentTokenId);
                            }
                            else
                            {
                                Log.ErrorFormat("[{0}] Merchant does not have access to Payment Token ID [{1}].", this._RequestID, paymentTokenId);
                            }
                        }

                        // a transactionid is passed in, then we allow overriding the cardnumber and expdate with that transid when adding a new customer.
                        if (cust.TransTypeID == TransTypeID.AddCustomer)
                        {
                            // note: this does not do any extra checking on TransactionID or AchID. basically, whether that transaction
                            // succeeded or failed, it will still write to the customer vault. useful for doing zero auths because they return a statusid of 19.
                            if (cust.TransID > 0)
                            {
                                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

                                Log.InfoFormat("[{0}] Retrieving credit card trans ID [{1}] for customer......", this._RequestID, cust.TransID);

                                CreditCardTransaction cc = facade.GetCCTransaction(cust.MerchantID.ToString(), cust.TransID);

                                if (cc != null
                                    && !string.IsNullOrEmpty(cc.CardNumber)
                                    && !string.IsNullOrEmpty(cc.CardExpDateMMYY))
                                {
                                    cust.CardExpDate = cc.CardExpDateMMYY;
                                    cust.CardNumber = cc.CardNumber;
                                    cust.PaymentTokenID = cc.PaymentTokenID;

                                    Log.InfoFormat("[{0}] Customer credit card info assigned from credit card trans ID [{1}].", this._RequestID, cust.TransID);
                                }
                                else
                                {
                                    Log.ErrorFormat("[{0}] Could not find credit card trans ID [{1}] for customer.", this._RequestID, cust.TransID);
                                }
                            }

                            // works with ACHID too!
                            long ach_id = CommonUtility.Util.if_l(request["AchID"], 0);
                            if (ach_id > 0)
                            {
                                Log.InfoFormat("[{0}] Retrieving ACH trans ID [{1}] for customer......", this._RequestID, ach_id);

                                AchTransactionFacade facadeach = new AchTransactionFacade();
                                AchTransaction objAch = facadeach.GetAchTransaction(cust.MerchantID.ToString(), ach_id);

                                if (objAch != null
                                    && !string.IsNullOrEmpty(objAch.AccountNumber)
                                    && !string.IsNullOrEmpty(objAch.RoutingNumber)
                                    )
                                {
                                    cust.AccountNumber = objAch.AccountNumber;
                                    cust.RoutingNumber = objAch.RoutingNumber;

                                    Log.InfoFormat("[{0}] Customer ACH info assigned from ACH trans ID [{1}].", this._RequestID, ach_id);
                                }
                                else
                                {
                                    Log.ErrorFormat("[{0}] Could not find ACH trans ID [{1}] for customer.", this._RequestID, ach_id);
                                }
                            }
                        }
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Invalid Merchant transaction type.", this._RequestID);
                    }
                }
                else
                {
                    Log.ErrorFormat("[{0}] Merchant Request is null. How?", this._RequestID);
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostMerchant.ParseRequest: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                Transaction trxInfo = new Transaction();
                cust.StatusName = "3";
                return trxInfo;
            }

            return cust;
        }

        public override object ParseRequest(HttpRequest request)
        {
            Customer cust = new Customer();

            try
            {
                if (request != null)
                {
                    string req = WebHost.MaskTransData(request.Form);

                    if (string.IsNullOrEmpty(req))
                        req = WebHost.MaskTransData(request.QueryString);

                    Log.InfoFormat("[{0}] Parsing merchant request: {1}", this._RequestID, req);

                    string transType = CommonUtility.Util.if_s(request["TransactionType"]).ToUpper();

                    Log.InfoFormat("[{0}] Transaction type: {1}", this._RequestID, transType);

                    if (!string.IsNullOrEmpty(transType))
                    {

                        string customer_id = CommonUtility.Util.if_s(request["CustomerID"]);
                        int merchant_id = CommonUtility.Util.if_i(request["MerchantID"], 0);
                        string merchant_key = CommonUtility.Util.if_s(request["MerchantKey"]);

                        //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
                        MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(merchant_id.ToString()) && mm.OriginalMerchantKey.ToUpper().Equals(merchant_key.ToUpper())).FirstOrDefault();

                        if (CurrentMID != null)
                        {
                            merchant_id = Convert.ToInt32(CurrentMID.ModifiedZID);
                            merchant_key = CurrentMID.ModifiedMerchantKey;
                        }


                        cust.MerchantID = merchant_id;
                        cust.CustomerID = customer_id;
                        cust.TransTypeID = WebHostFacade.GetTransType(transType);


                        if (cust.TransTypeID == TransTypeID.UpdateCustomer && !string.IsNullOrEmpty(customer_id) && merchant_id > 0)
                        {
                            Log.InfoFormat("[{0}] Retrieving Customer ID [{1}] for ZID [{2}]......", this._RequestID, customer_id, merchant_id);

                            // merchantid and customerid passed in, so we try an get the customer
                            cust = DataMerchantApp.GetInstance().GetCustomer(merchant_id.ToString(), customer_id);

                            if (cust == null)
                            {
                                // customer could not be found, so we treat as new
                                cust = new Customer();

                                Log.InfoFormat("[{0}] Could not retrieve Customer ID [{1}].", this._RequestID, customer_id);
                            }
                            else
                            {
                                Log.InfoFormat("[{0}] Customer ID [{1}] retrieved.", this._RequestID, customer_id);
                            }
                        }

                        // KEEP original transtype. (this gets lost from the code above).
                        cust.TransTypeID = WebHostFacade.GetTransType(transType);

                        cust.CustomerName = CommonUtility.Util.if_s(request["CustomerName"], cust.CustomerName);
                        cust.BillingLastName = CommonUtility.Util.if_s(request["LastName"], cust.BillingLastName);
                        cust.BillingFirstName = CommonUtility.Util.if_s(request["FirstName"], cust.BillingFirstName);
                        cust.BillingAddress = CommonUtility.Util.if_s(request["Address"], cust.BillingAddress);
                        cust.BillingCity = CommonUtility.Util.if_s(request["City"], cust.BillingCity);
                        cust.BillingState = CommonUtility.Util.if_s(request["State"], cust.BillingState);
                        cust.BillingZip = CommonUtility.Util.if_s(request["Zip"], cust.BillingZip);
                        cust.BillingCountry = CommonUtility.Util.if_s(request["Country"], cust.BillingCountry);
                        cust.BillingPhone = CommonUtility.Util.if_s(request["Phone"], cust.BillingPhone);
                        cust.BillingFax = CommonUtility.Util.if_s(request["Fax"], cust.BillingFax);
                        cust.BillingEmail = CommonUtility.Util.if_s(request["Email"], cust.BillingEmail);
                        cust.BankName = CommonUtility.Util.if_s(request["BankName"], cust.BankName);
                        cust.AccountName = CommonUtility.Util.if_s(request["AccountName"], cust.AccountName);
                        cust.AccountNumber = CommonUtility.Util.if_s(request["AccountNumber"], cust.AccountNumber);
                        cust.RoutingNumber = CommonUtility.Util.if_s(request["RoutingNumber"], cust.RoutingNumber);
                        cust.CardNumber = CommonUtility.Util.if_s(request["CardNumber"], cust.CardNumber);
                        cust.CardExpDate = CommonUtility.Util.if_s(request["CardExpirationDate"], cust.CardExpDate);
                        if (CurrentMID != null)
                        {
                            cust.MerchantKey = merchant_key;
                        }

                        else
                        {
                            cust.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"], cust.MerchantKey);
                        }
                        cust.MerchantID = merchant_id;
                        cust.BankAccountType = CommonUtility.Util.if_s(request["BankAccountType"], cust.BankAccountType);
                        cust.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"], cust.CustomerIP);
                        cust.CustomInfo1 = CommonUtility.Util.if_s(request["CustomInfo1"], cust.CustomInfo1);
                        cust.CustomInfo2 = CommonUtility.Util.if_s(request["CustomInfo2"], cust.CustomInfo2);
                        cust.CustomInfo3 = CommonUtility.Util.if_s(request["CustomInfo3"], cust.CustomInfo3);
                        cust.CustomInfo4 = CommonUtility.Util.if_s(request["CustomInfo4"], cust.CustomInfo4);
                        cust.CustomInfo5 = CommonUtility.Util.if_s(request["CustomInfo5"], cust.CustomInfo5);
                        cust.CustomInfo6 = CommonUtility.Util.if_s(request["CustomInfo6"], cust.CustomInfo6);
                        cust.CustomInfo7 = CommonUtility.Util.if_s(request["CustomInfo7"], cust.CustomInfo7);
                        cust.CustomInfo8 = CommonUtility.Util.if_s(request["CustomInfo8"], cust.CustomInfo8);
                        cust.CustomInfo9 = CommonUtility.Util.if_s(request["CustomInfo9"], cust.CustomInfo9);
                        cust.CustomInfo10 = CommonUtility.Util.if_s(request["CustomInfo10"], cust.CustomInfo10);
                        cust.CustomInfo11 = CommonUtility.Util.if_s(request["CustomInfo11"], cust.CustomInfo11);
                        cust.CustomInfo12 = CommonUtility.Util.if_s(request["CustomInfo12"], cust.CustomInfo12);
                        cust.CustomInfo13 = CommonUtility.Util.if_s(request["CustomInfo13"], cust.CustomInfo13);
                        cust.CustomInfo14 = CommonUtility.Util.if_s(request["CustomInfo14"], cust.CustomInfo14);
                        cust.CustomInfo15 = CommonUtility.Util.if_s(request["CustomInfo15"], cust.CustomInfo15);
                        cust.CustomInfo16 = CommonUtility.Util.if_s(request["CustomInfo16"], cust.CustomInfo16);
                        cust.CustomInfo17 = CommonUtility.Util.if_s(request["CustomInfo17"], cust.CustomInfo17);
                        cust.CustomInfo18 = CommonUtility.Util.if_s(request["CustomInfo18"], cust.CustomInfo18);
                        cust.CustomInfo19 = CommonUtility.Util.if_s(request["CustomInfo19"], cust.CustomInfo19);
                        cust.CustomInfo20 = CommonUtility.Util.if_s(request["CustomInfo20"], cust.CustomInfo20);
                        cust.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"], cust.ShippingAddress);
                        cust.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"], cust.ShippingAddress2);
                        cust.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"], cust.ShippingCity);
                        cust.ShippingState = CommonUtility.Util.if_s(request["ShippingState"], cust.ShippingState);
                        cust.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"], cust.ShippingZip);
                        cust.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"], cust.ShippingCountry);

                        cust.TransID = CommonUtility.Util.if_l(request["TransactionID"], cust.TransID);

                        long paymentTokenId;

                        string token = CommonUtility.Util.if_s(request["Token"], "");

                        if (CommonUtility.Util.IsValidGuid(token))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from memory......", this._RequestID, token);

                            // first try, pull from static object
                            Token aT = DataToken.GetTokenFromMemory(token);

                            // second try, pull from database
                            if (aT == null)
                            {
                                Log.InfoFormat("[{0}] Retrieving Token ID [{1}] from database......", this._RequestID, token);

                                aT = DataToken.SelectToken(token);

                                if (aT != null)
                                {
                                    Log.InfoFormat("[{0}] Token ID [{1}] retrieved from database.", this._RequestID, token);
                                    DataToken.GetTokens().Add(aT.TokenUID, aT);
                                }
                                else
                                {
                                    Log.ErrorFormat("[{0}] Cannot find Token ID [{1}].", this._RequestID, token);
                                }
                            }

                            if (aT != null && aT.IsValid)
                            {
                                switch (cust.TransTypeID)
                                {
                                    case TransTypeID.AddCustomer:
                                    case TransTypeID.UpdateCustomer:
                                        cust.AccountNumber = aT.AccountNumber ?? cust.AccountNumber;
                                        cust.RoutingNumber = aT.RoutingNumber ?? cust.RoutingNumber;
                                        cust.CardExpDate = aT.CardExpDate ?? cust.CardExpDate;
                                        cust.CardNumber = aT.CardNumber ?? cust.CardNumber;
                                        cust.CardNumberMask = aT.CardNumberMask ?? cust.CardNumberMask;

                                        if (!string.IsNullOrWhiteSpace(aT.CustomerID))
                                        {
                                            cust.CustomerID = aT.CustomerID;
                                        }

                                        break;

                                    case TransTypeID.CustomerHosted:
                                        cust.CustomerID = aT.CustomerID;
                                        break;
                                }
                            }
                            else
                            {
                                cust.AccountNumber = "";
                                cust.RoutingNumber = "";
                                cust.CardExpDate = "";
                                cust.CardNumber = "";
                                cust.CardNumberMask = "";
                                cust.CustomerID = "";

                                // error with token
                                cust.StatusName = "3";

                                Log.ErrorFormat("[{0}] Specified Token ID [{1}] is not valid.", this._RequestID, token);
                            }
                        }
                        else if (long.TryParse(token, out paymentTokenId))
                        {
                            Log.InfoFormat("[{0}] Retrieving Payment Token ID [{1}]......", this._RequestID, paymentTokenId);

                            IPaymentToken ptoken = DataPaymentToken.PaymentTokens[paymentTokenId];

                            if (ptoken.IsAccessible(merchant_id))
                            {
                                cust.CardNumber = ptoken.CardNumber;
                                cust.CardNumberMask = ptoken.CardNumberMask;
                                cust.PaymentTokenID = paymentTokenId;

                                Log.InfoFormat("[{0}] Payment Token ID [{1}] assigned to customer credit card info.", this._RequestID, paymentTokenId);
                            }
                            else
                            {
                                Log.ErrorFormat("[{0}] Merchant does not have access to Payment Token ID [{1}].", this._RequestID, paymentTokenId);
                            }
                        }

                        // a transactionid is passed in, then we allow overriding the cardnumber and expdate with that transid when adding a new customer.
                        if (cust.TransTypeID == TransTypeID.AddCustomer)
                        {
                            // note: this does not do any extra checking on TransactionID or AchID. basically, whether that transaction
                            // succeeded or failed, it will still write to the customer vault. useful for doing zero auths because they return a statusid of 19.
                            if (cust.TransID > 0)
                            {
                                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

                                Log.InfoFormat("[{0}] Retrieving credit card trans ID [{1}] for customer......", this._RequestID, cust.TransID);

                                CreditCardTransaction cc = facade.GetCCTransaction(cust.MerchantID.ToString(), cust.TransID);

                                if (cc != null
                                    && !string.IsNullOrEmpty(cc.CardNumber)
                                    && !string.IsNullOrEmpty(cc.CardExpDateMMYY))
                                {
                                    cust.CardExpDate = cc.CardExpDateMMYY;
                                    cust.CardNumber = cc.CardNumber;
                                    cust.PaymentTokenID = cc.PaymentTokenID;

                                    Log.InfoFormat("[{0}] Customer credit card info assigned from credit card trans ID [{1}].", this._RequestID, cust.TransID);
                                }
                                else
                                {
                                    Log.ErrorFormat("[{0}] Could not find credit card trans ID [{1}] for customer.", this._RequestID, cust.TransID);
                                }
                            }

                            // works with ACHID too!
                            long ach_id = CommonUtility.Util.if_l(request["AchID"], 0);
                            if (ach_id > 0)
                            {
                                Log.InfoFormat("[{0}] Retrieving ACH trans ID [{1}] for customer......", this._RequestID, ach_id);

                                AchTransactionFacade facadeach = new AchTransactionFacade();
                                AchTransaction objAch = facadeach.GetAchTransaction(cust.MerchantID.ToString(), ach_id);

                                if (objAch != null
                                    && !string.IsNullOrEmpty(objAch.AccountNumber)
                                    && !string.IsNullOrEmpty(objAch.RoutingNumber)
                                    )
                                {
                                    cust.AccountNumber = objAch.AccountNumber;
                                    cust.RoutingNumber = objAch.RoutingNumber;

                                    Log.InfoFormat("[{0}] Customer ACH info assigned from ACH trans ID [{1}].", this._RequestID, ach_id);
                                }
                                else
                                {
                                    Log.ErrorFormat("[{0}] Could not find ACH trans ID [{1}] for customer.", this._RequestID, ach_id);
                                }
                            }
                        }
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Invalid Merchant transaction type.", this._RequestID);
                    }
                }
                else
                {
                    Log.ErrorFormat("[{0}] Merchant Request is null. How?", this._RequestID);
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostMerchant.ParseRequest: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                Transaction trxInfo = new Transaction();
                cust.StatusName = "3";
                return trxInfo;
            }

            return cust;
        }

        public override string ExecuteTransaction(Transaction request)
        {
            ResponseCustomer responseCust = null;

            Log.InfoFormat("[{0}] Serializing Merchant request......", this._RequestID);

            Customer cust = (Customer)request;

            if (cust != null)
            {
                try
                {
                    MerchantFacade facade = new MerchantFacade();

                    Log.InfoFormat("[{0}] Executing {1}......", this._RequestID, cust.TransTypeID);

                    string id = cust.MerchantID.ToString();
                    string key = cust.MerchantKey;

                    switch (cust.TransTypeID)
                    {
                        case TransTypeID.AddCustomer:
                            facade.InsertCustomer(id, key, cust);
                            break;
                        case TransTypeID.GetCustomer:
                            cust = facade.GetCustomerWS(id, key, cust);
                            break;
                        default:
                            facade.UpdateCustomer(id, key, cust);
                            break;
                    }

                    if (cust.Response.Success == 1) //good transaction
                    {
                        // refresh our object from the Database.
                        cust = facade.GetCustomerWS(id, key, cust.CustomerID);

                        cust.Response.CardNumber = DataLayer.Right("    " + cust.CardNumberMask, 4);
                        cust.Response.CustomerName = cust.CustomerName;
                        cust.Response.BillingFirstName = cust.BillingFirstName;
                        cust.Response.BillingLastName = cust.BillingLastName;
                        cust.Response.BillingAddress = cust.BillingAddress;
                        cust.Response.BillingCity = cust.BillingCity;
                        cust.Response.BillingState = cust.BillingState;
                        cust.Response.BillingZip = cust.BillingZip;
                        cust.Response.BillingCountry = cust.BillingCountry;
                        cust.Response.BillingPhone = cust.BillingPhone;
                        cust.Response.BillingFax = cust.BillingFax;
                        cust.Response.BillingEmail = cust.BillingEmail;
                        cust.Response.ShippingAddress1 = cust.ShippingAddress;
                        cust.Response.ShippingAddress2 = cust.ShippingAddress2;
                        cust.Response.ShippingCity = cust.ShippingCity;
                        cust.Response.ShippingState = cust.ShippingState;
                        cust.Response.ShippingZip = cust.ShippingZip;
                        cust.Response.BankName = cust.BankName;
                        cust.Response.AccountName = cust.AccountName;
                        cust.Response.RoutingNumber = cust.RoutingNumber;
                        cust.Response.AccountNumber = DataLayer.Right("    " + cust.AccountNumberMask, 4);
                        cust.Response.CardExpDate = cust.CardExpDate;
                        cust.Response.BankAccountType = cust.BankAccountType;
                        cust.Response.CustomerID = cust.CustomerID;

                        cust.Response.AvailablePaymentTypes = this.GetAvailablePaymentTypes(cust);
                    }


                    responseCust = cust.Response;

                    Log.InfoFormat("[{0}] {1} response: {2}", this._RequestID, cust.TransTypeID, responseCust.ToString());
                }
                catch (Exception ex)
                {
                    Log.ErrorFormat("[{0}] A {1} was thrown in WebHostMerchant.ExecuteTransaction: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                    Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                    responseCust = new ResponseCustomer();
                }
            }
            else
            {
                Log.ErrorFormat("[{0}] Failed to serialize Merchant Request", this._RequestID);
            }

            return responseCust.ToString();
        }

        private string GetAvailablePaymentTypes(Customer c)
        {
            string available_types = "";

            if (c.AccountNumberMask != "*****")
            {
                available_types += "A";
            }

            if (c.CardNumberMask != "******")
            {
                available_types += "C";
            }

            if (!string.IsNullOrEmpty(c.PayPalEmail)
                && CommonUtility.Util.IsValidEmail(c.PayPalEmail)
                && !string.IsNullOrEmpty(c.PayPalBillingID)
                && c.PayPalBillingID.Length > 5)
            {
                available_types += "P";
            }

            return available_types;
        }

    }
}
