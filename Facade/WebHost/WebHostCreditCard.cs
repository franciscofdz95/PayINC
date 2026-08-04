using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Configuration;
using MagReader;
using PaymentXP.BusinessObjects.Logging;
using System.Linq;
using CommonUtility;

namespace PaymentXP.Facade
{
    public class WebHostCreditCard : WebHost
    {
        public static ILogging Log = new Log();
        private MIDModification CurrentMID;
        CommonUtility.Crypto crypto = new CommonUtility.Crypto();

        public WebHostCreditCard()
        {

        }

        public WebHostCreditCard(string reqId)
        {
            this._RequestID = reqId;
        }

        public override object ParseRequest(HttpRequest request)
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trxInfo = new CreditCardTransaction();
            trxInfo.SSLProtocol = CommonUtility.WebUtil.GetSSLProtocol(request);
            trxInfo.SSLCipher = CommonUtility.WebUtil.GetSSLCipher(request);
            trxInfo.AkamaiSessionID = CommonUtility.WebUtil.GetAkamaiSessionID(request);

            try
            {
                if (request != null)
                {
                    long paymentTokenID;

                    string req = WebHost.MaskTransData(request.Form);

                    if (string.IsNullOrEmpty(req))
                        req = WebHost.MaskTransData(request.QueryString);

                    Log.InfoFormat("[{0}] Parsing credit card request: {1}", this._RequestID, req);


                    string TransactionType = request["TransactionType"];

                    if (TransactionType != null)
                        TransactionType = TransactionType.ToUpper();

                    Log.InfoFormat("[{0}] Transaction type: {1}", this._RequestID, TransactionType);

                    TransTypeID transType = WebHostFacade.GetTransType(TransactionType);

                    //eluxa 2013/08/27: setting the SendEmail property to true by default since WH does not
                    //have a checkbox for sending email to the customer. setting SendEmail to true mimics
                    //PXP behavior in the Post Sale form where the send email checkbox is checked by default
                    trxInfo.SendEmail = true;

                    // trxInfo.SecretKey = CommonUtility.Util.if_s(request["SecretKey"], trxInfo.SecretKey);
                    //Ani DM-5044
                    if(WebHostFacade.SecretKeys.Values.Contains(CommonUtility.Util.if_s(request["SecretKey"]).ToUpper()))
                    {
                        trxInfo.SecretKeyMatch = "Y";
                    }


                    if (transType == TransTypeID.CCChargeRecurringUpdate)
                    {
                        string merchantId = CommonUtility.Util.if_s(request["MerchantID"]);
                        long recurId = CommonUtility.Util.if_l(request["RecurID"], 0);

                        string merchantkey = CommonUtility.Util.if_s(request["MerchantKey"]);

                        //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
                        MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(merchantId) && mm.OriginalMerchantKey.ToUpper().Equals(merchantkey.ToUpper())).FirstOrDefault();
                        if (CurrentMID != null)
                        {
                            merchantId = CurrentMID.ModifiedZID;
                        }

                        Log.InfoFormat("[{0}] Retrieving Recur ID [{1}] for ZID [{2}]......", this._RequestID, recurId, merchantId);

                        trxInfo = DataCreditCardTransaction.GetInstance().GetCCRecurringTransaction(merchantId, recurId);

                        if (trxInfo == null)
                        {
                            // could not find transaction
                            Log.ErrorFormat("[{0}] Invalid Recur ID [{1}]", this._RequestID, recurId);
                            throw new Exception("Invalid RecurID");
                        }

                        Log.InfoFormat("[{0}] Recur ID [{1}] retrieved.", this._RequestID, recurId);

                        trxInfo.TransTypeID = transType;

                        trxInfo.MerchantID = CommonUtility.Util.if_s(request["MerchantID"], trxInfo.MerchantID);
                        trxInfo.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"], trxInfo.MerchantKey);
                        trxInfo.RecurID = CommonUtility.Util.if_l(request["RecurID"], trxInfo.RecurID);
                        trxInfo.CardNumber = CommonUtility.Util.if_s(request["CardNumber"], trxInfo.CardNumber);
                        trxInfo.CardExpDateMMYY = CommonUtility.Util.if_s(request["ExpirationDateMMYY"], trxInfo.CardExpDateMMYY);
                        trxInfo.CardCVV2 = CommonUtility.Util.if_s(request["CVV2"], trxInfo.CardCVV2);

                        // init to null. required.
                        string pToken = null;

                        bool isIDTechEncrypted = false;
                        bool isPulledFromMemory = false;

                        // this field reads raw data from an IDTech encrypted swiper. it will attempt to decrypt it, and then return a token.
                        // this field will override any token value that is passed in
                        if (!string.IsNullOrEmpty(CommonUtility.Util.if_s(request["EncryptedCardNumber"])))
                        {
                            Log.InfoFormat("[{0}] Encrypted card number passed, retrieving token from ID tech......", this._RequestID);

                            pToken = this.GetTokenFromIDTech(CommonUtility.Util.if_s(request["EncryptedCardNumber"]), CommonUtility.Util.if_i(trxInfo.MerchantID, 0), request);

                            if (!string.IsNullOrEmpty(pToken))
                            {
                                isIDTechEncrypted = true;
                            }

                            Log.InfoFormat("[{0}] Token retrieved for ID Tech: {1}", this._RequestID, isIDTechEncrypted);
                        }

                        trxInfo.Amount = CommonUtility.Util.if_dec(request["TransactionAmount"], trxInfo.Amount);                        
                        trxInfo.BillingFirstName = CommonUtility.Util.if_s(request["BillingNameFirst"], trxInfo.BillingFirstName);
                        trxInfo.BillingLastName = CommonUtility.Util.if_s(request["BillingNameLast"], trxInfo.BillingLastName);
                        trxInfo.CustomerName = CommonUtility.Util.if_s(request["BillingFullName"], trxInfo.CustomerName);
                        trxInfo.BillingAddress = CommonUtility.Util.if_s(request["BillingAddress"], trxInfo.BillingAddress);
                        trxInfo.BillingZip = CommonUtility.Util.if_s(request["BillingZipCode"], trxInfo.BillingZip);
                        trxInfo.BillingCity = CommonUtility.Util.if_s(request["BillingCity"], trxInfo.BillingCity);
                        trxInfo.BillingState = CommonUtility.Util.if_s(request["BillingState"], trxInfo.BillingState);
                        //trxInfo.BillingState = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["BillingState"], trxInfo.BillingState)) ? CommonUtility.Util.if_s(request["BillingState"], trxInfo.BillingState).Substring(0, 2) : "";
                        var billingEmail = CommonUtility.Util.if_s(request["EmailAddress"], trxInfo.BillingEmail);
                        var statusName = string.Empty;

                        if (!string.IsNullOrEmpty(billingEmail))
                        {
                            CommonUtility.Util.ValidateBillingEmail(ref billingEmail, ref req, ref statusName);
                            trxInfo.StatusName = statusName;
                        }
                        
                        trxInfo.BillingEmail = billingEmail;
                        trxInfo.BillingPhone = CommonUtility.Util.if_s(request["PhoneNumber"], trxInfo.BillingPhone);
                        trxInfo.BillingCountry = CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry);
                        //trxInfo.BillingCountry = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry)) ? CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry).Substring(0, 2) : "";
                        trxInfo.BillingFax = CommonUtility.Util.if_s(request["FaxNumber"], trxInfo.BillingFax);

                        trxInfo.ShippingFirstName = CommonUtility.Util.if_s(request["ShippingNameFirst"], trxInfo.ShippingFirstName);
                        trxInfo.ShippingLastName = CommonUtility.Util.if_s(request["ShippingNameLast"], trxInfo.ShippingLastName);

                        trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress"], trxInfo.ShippingAddress);

                        if (string.IsNullOrEmpty(trxInfo.ShippingAddress))
                        {
                            trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"], trxInfo.ShippingAddress);
                        }

                        trxInfo.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"], trxInfo.ShippingAddress2);
                        trxInfo.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"], trxInfo.ShippingCity);
                        trxInfo.ShippingState = CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState);
                        //trxInfo.ShippingState = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState)) ? CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState).Substring(0, 2) : "";
                        trxInfo.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"], trxInfo.ShippingZip);
                        trxInfo.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry);
                        //trxInfo.ShippingCountry = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry)) ? CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry).Substring(0, 2) : "";
                        trxInfo.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"], trxInfo.CustomerIP);
                        trxInfo.ClerkID = CommonUtility.Util.if_s(request["ClerkID"], trxInfo.ClerkID);
                        trxInfo.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"], trxInfo.ReferenceNumber);

                        trxInfo.CustomInfo1 = CommonUtility.Util.if_s(request["CustomInfo1"], trxInfo.CustomInfo1);
                        trxInfo.CustomInfo2 = CommonUtility.Util.if_s(request["CustomInfo2"], trxInfo.CustomInfo2);
                        trxInfo.CustomInfo3 = CommonUtility.Util.if_s(request["CustomInfo3"], trxInfo.CustomInfo3);
                        trxInfo.CustomInfo4 = CommonUtility.Util.if_s(request["CustomInfo4"], trxInfo.CustomInfo4);
                        trxInfo.CustomInfo5 = CommonUtility.Util.if_s(request["CustomInfo5"], trxInfo.CustomInfo5);
                        trxInfo.CustomInfo6 = CommonUtility.Util.if_s(request["CustomInfo6"], trxInfo.CustomInfo6);
                        trxInfo.CustomInfo7 = CommonUtility.Util.if_s(request["CustomInfo7"], trxInfo.CustomInfo7);
                        trxInfo.CustomInfo8 = CommonUtility.Util.if_s(request["CustomInfo8"], trxInfo.CustomInfo8);
                        trxInfo.CustomInfo9 = CommonUtility.Util.if_s(request["CustomInfo9"], trxInfo.CustomInfo9);
                        trxInfo.CustomInfo10 = CommonUtility.Util.if_s(request["CustomInfo10"], trxInfo.CustomInfo10);
                        trxInfo.CustomInfo11 = CommonUtility.Util.if_s(request["CustomInfo11"], trxInfo.CustomInfo11);
                        trxInfo.CustomInfo12 = CommonUtility.Util.if_s(request["CustomInfo12"], trxInfo.CustomInfo12);
                        trxInfo.CustomInfo13 = CommonUtility.Util.if_s(request["CustomInfo13"], trxInfo.CustomInfo13);
                        trxInfo.CustomInfo14 = CommonUtility.Util.if_s(request["CustomInfo14"], trxInfo.CustomInfo14);
                        trxInfo.CustomInfo15 = CommonUtility.Util.if_s(request["CustomInfo15"], trxInfo.CustomInfo15);
                        trxInfo.CustomInfo16 = CommonUtility.Util.if_s(request["CustomInfo16"], trxInfo.CustomInfo16);
                        trxInfo.CustomInfo17 = CommonUtility.Util.if_s(request["CustomInfo17"], trxInfo.CustomInfo17);
                        trxInfo.CustomInfo18 = CommonUtility.Util.if_s(request["CustomInfo18"], trxInfo.CustomInfo18);
                        trxInfo.CustomInfo19 = CommonUtility.Util.if_s(request["CustomInfo19"], trxInfo.CustomInfo19);
                        trxInfo.CustomInfo20 = CommonUtility.Util.if_s(request["CustomInfo20"], trxInfo.CustomInfo20);

                        trxInfo.PaymentMemo = CommonUtility.Util.if_s(request["PaymentMemo"], trxInfo.PaymentMemo);
                        trxInfo.TransID = CommonUtility.Util.if_l(request["TransactionID"], trxInfo.TransID);
                        trxInfo.CustomerID = CommonUtility.Util.if_s(request["CustomerID"], trxInfo.CustomerID);

                        trxInfo.Currency = CommonUtility.Util.if_s(request["Currency"], trxInfo.Currency);

                        // 2009-11-29 Level 2 Transactions
                        trxInfo.PurchaseCode = CommonUtility.Util.if_s(request["PurchaseCode"], trxInfo.PurchaseCode);
                        trxInfo.TaxAmount = CommonUtility.Util.if_s(request["TaxAmount"], trxInfo.TaxAmount);
                        trxInfo.TaxIndicator = CommonUtility.Util.if_s(request["TaxIndicator"], trxInfo.TaxIndicator);
                        trxInfo.ShipToPostalCode = CommonUtility.Util.if_s(request["ShipToPostalCode"], trxInfo.ShipToPostalCode);
                        trxInfo.ShipFromPostalCode = CommonUtility.Util.if_s(request["ShipFromPostalCode"], trxInfo.ShipFromPostalCode);
                        trxInfo.DutyAmount = CommonUtility.Util.if_s(request["DutyAmount"], trxInfo.DutyAmount);
                        trxInfo.DiscountAmount = CommonUtility.Util.if_s(request["DiscountAmount"], trxInfo.DiscountAmount);
                        trxInfo.ProductDesc = CommonUtility.Util.if_s(request["ProductDescription"], trxInfo.ProductDesc);

                        trxInfo.URLReferrer = CommonUtility.Util.if_s(request["URLReferrer"], trxInfo.URLReferrer);
                        trxInfo.HostIPAddress = CommonUtility.Util.if_s(request["HostIPAddress"], trxInfo.HostIPAddress);
                        trxInfo.IovationBlackBox = CommonUtility.Util.if_s(request["EncryptedDevice"], trxInfo.IovationBlackBox);

                        trxInfo.Signature = CommonUtility.Util.if_s(request["Signature"], trxInfo.Signature);
                        trxInfo.Partner = CommonUtility.Util.if_s(request["Partner"], trxInfo.Partner);
                        trxInfo.AuthCode = CommonUtility.Util.if_s(request["AuthCode"], trxInfo.AuthCode);
                        trxInfo.DynamicDescriptor = CommonUtility.Util.if_s(request["Descriptor"], trxInfo.DynamicDescriptor);
                        trxInfo.VendorID = CommonUtility.Util.if_s(request["VendorID"], trxInfo.VendorID);

                        trxInfo.BillingMethod = (CommonUtility.Util.if_s(request["BillingMethod"], trxInfo.BillingMethod)).ToUpper();//pxp-14763 by koshlenda//PXP-9303 anuj
                        trxInfo.ProviderName = CommonUtility.Util.if_s(request["ProviderName"], trxInfo.ProviderName);
                        trxInfo.IsRecurring = CommonUtility.Util.if_b(request["IsRecurring"], trxInfo.IsRecurring); //PXP-8039 RThakur
                        trxInfo.IsTokenUsed = CommonUtility.Util.if_b(request["IsTokenUsed"], trxInfo.IsTokenUsed);

                        trxInfo.SecretKey = CommonUtility.Util.if_s(request["SecretKey"], trxInfo.SecretKey);

                        // trxInfo.SecretKey = CommonUtility.Util.if_s(request["SecretKey"], trxInfo.SecretKey);
                        //Ani DM-5044
                        if (WebHostFacade.SecretKeys.Values.Contains(CommonUtility.Util.if_s(request["SecretKey"]).ToUpper()))
                        {
                            trxInfo.SecretKeyMatch = "Y";
                        }

                        // if pToken is not null, then we're going to use that in favor of the Token that is passed in.
                        pToken = pToken ?? CommonUtility.Util.if_s(request["Token"]);

                        if (!string.IsNullOrEmpty(pToken))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}]......", this._RequestID, pToken);

                            if (long.TryParse(pToken, out paymentTokenID))
                            {
                                trxInfo.PaymentTokenID = paymentTokenID;

                                IPaymentToken token = DataPaymentToken.PaymentTokens[paymentTokenID];

                                Log.InfoFormat("[{0}] Retrieving Payment Token retrieved.", this._RequestID);

                                //check to see if merchant has access to token
                                if (token.IsAccessible(int.Parse(trxInfo.MerchantID)))
                                {
                                    trxInfo.CardNumber = token.CardNumber;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Merchant [ZID={1}] does not have access to Payment Token ID [{2}].", this._RequestID, trxInfo.MerchantID, paymentTokenID);
                                }
                            }
                            else
                            {
                                Token token = DataToken.GetTokenFromMemory(pToken);

                                if (token == null)
                                {
                                    // token not pulled from memory.
                                    isPulledFromMemory = false;

                                    token = DataToken.SelectToken(pToken);

                                    if (token != null)
                                        DataToken.GetTokens().Add(token.TokenUID, token);
                                }
                                else
                                {
                                    isPulledFromMemory = true;
                                }

                                Log.InfoFormat("[{0}] Token pulled from memory: {1}", this._RequestID, isPulledFromMemory);

                                if (token != null && token.IsValid)
                                {
                                    trxInfo.Token = token;
                                    trxInfo.MerchantID = token.MerchantID.ToString(); // why do we pull the merchantid from the token?

                                    if (isIDTechEncrypted && isPulledFromMemory && !string.IsNullOrEmpty(token.TrackData))
                                    {
                                        trxInfo.CardNumber = token.TrackData;
                                    }
                                    else
                                    {
                                        trxInfo.CardNumber = token.CardNumber;
                                    }

                                    trxInfo.CardExpDateMMYY = token.CardExpDate;
                                    trxInfo.CardCVV2 = token.CardCVV;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Token [{1}] not valid.", this._RequestID, pToken);

                                    // ERROR!!!!!!
                                    trxInfo.StatusName = "3";
                                }
                            }
                        }

                        if (trxInfo.Schedule != null)
                        {

                            // existing schedule
                            if (!string.IsNullOrWhiteSpace(request["StartDate"]))
                            {
                                trxInfo.Schedule.StartDate = this.GetWHDate("StartDate");
                            }

                            if (!string.IsNullOrWhiteSpace(request["EndDate"]))
                            {
                                trxInfo.Schedule.EndDate = this.GetWHDate("EndDate");
                            }

                            if (!string.IsNullOrWhiteSpace(request["OccurenceOption"]))
                            {
                                trxInfo.Schedule.OccurenceOption = (OccurenceOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["OccurenceOption"], 0, 2), (int)trxInfo.Schedule.OccurenceOption);
                            }

                            // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                            //             to be compatible the webhost will accept both as parameters
                            if (!string.IsNullOrWhiteSpace(request["MontlyOption"]))
                            {
                                trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MontlyOption"], 0, 2), (int)trxInfo.Schedule.MontlyOption);
                            }

                            if (trxInfo.Schedule.MontlyOption == MontlyOptions.None && !string.IsNullOrWhiteSpace(request["MonthlyOption"]))
                            {
                                trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthlyOption"], 0, 2), (int)trxInfo.Schedule.MontlyOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["WeekOption"]))
                            {
                                trxInfo.Schedule.WeekOption = (WeekOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekOption"], 0, 5), (int)trxInfo.Schedule.WeekOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["WeekdayOption"]))
                            {
                                trxInfo.Schedule.WeekdayOption = (WeekdayOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekdayOption"], 0, 7), (int)trxInfo.Schedule.WeekdayOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["MonthOfYearOption"]))
                            {
                                trxInfo.Schedule.MonthOfYearOption = (MonthOfYearOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthOfYearOption"], 0, 12), (int)trxInfo.Schedule.MonthOfYearOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["DayOfMonthOption"]))
                            {
                                trxInfo.Schedule.DayOfMonthOption = (DayOfMonthOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["DayOfMonthOption"], 0, 31), (int)trxInfo.Schedule.DayOfMonthOption);
                            }
                            if (!string.IsNullOrWhiteSpace(request["IsEnabled"]))
                            {
                                trxInfo.Schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], trxInfo.Schedule.IsEnabled);
                            }
                        }
                    }
                    else if (transType != TransTypeID.None)
                    {
                        trxInfo.TransTypeID = transType;
                        trxInfo.MerchantID = WebHostFacade.GetStringValue(request["MerchantID"]);
                        trxInfo.MerchantKey = WebHostFacade.GetStringValue(request["MerchantKey"]);
                        trxInfo.CardNumber = WebHostFacade.GetStringValue(request["CardNumber"]);
                        trxInfo.CardExpDateMMYY = WebHostFacade.GetStringValue(request["ExpirationDateMMYY"]);
                        trxInfo.CardCVV2 = WebHostFacade.GetStringValue(request["CVV2"]);

                        // init to null. required.
                        string pToken = null;

                        bool isIDTechEncrypted = false;
                        bool isPulledFromMemory = false;

                        // this field reads raw data from an IDTech encrypted swiper. it will attempt to decrypt it, and then return a token.
                        // this field will override any token value that is passed in
                        if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["EncryptedCardNumber"])))
                        {
                            Log.InfoFormat("[{0}] Encrypted card number passed, retrieving token from ID tech......", this._RequestID);

                            pToken = this.GetTokenFromIDTech(WebHostFacade.GetStringValue(request["EncryptedCardNumber"]), CommonUtility.Util.if_i(trxInfo.MerchantID, 0), request);

                            if (!string.IsNullOrEmpty(pToken))
                            {
                                isIDTechEncrypted = true;
                            }

                            Log.InfoFormat("[{0}] Token retrieved for ID Tech: {1}", this._RequestID, isIDTechEncrypted);
                        }

                        trxInfo.Amount = WebHostFacade.GetMoneyValue(request["TransactionAmount"]);
                        //trxInfo.PartialAmount = WebHostFacade.GetMoneyValue(request["PartialAmount"]);
                        trxInfo.BillingFirstName = WebHostFacade.GetStringValue(request["BillingNameFirst"]);
                        trxInfo.BillingLastName = WebHostFacade.GetStringValue(request["BillingNameLast"]);
                        trxInfo.CustomerName = WebHostFacade.GetStringValue(request["BillingFullName"]);
                        trxInfo.BillingAddress = WebHostFacade.GetStringValue(request["BillingAddress"]);
                        trxInfo.BillingZip = WebHostFacade.GetStringValue(request["BillingZipCode"]);
                        trxInfo.BillingCity = WebHostFacade.GetStringValue(request["BillingCity"]);
                        trxInfo.BillingState = WebHostFacade.GetStringValue(request["BillingState"]);
                        //trxInfo.BillingState = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["BillingState"], trxInfo.BillingState)) ? CommonUtility.Util.if_s(request["BillingState"], trxInfo.BillingState).Substring(0, 2) : "";
                        var billingEmail = CommonUtility.Util.if_s(request["EmailAddress"], trxInfo.BillingEmail);
                        var statusName = string.Empty;

                        if (!string.IsNullOrEmpty(billingEmail))
                        {
                            CommonUtility.Util.ValidateBillingEmail(ref billingEmail, ref req, ref statusName);
                            trxInfo.StatusName = statusName;
                        }
                        
                        trxInfo.BillingEmail = billingEmail;
                        trxInfo.BillingPhone = WebHostFacade.GetStringValue(request["PhoneNumber"]);
                        trxInfo.BillingCountry = WebHostFacade.GetStringValue(request["BillingCountry"]);
                        //trxInfo.BillingCountry = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry)) ? CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry).Substring(0, 2) : "";
                        trxInfo.BillingFax = WebHostFacade.GetStringValue(request["FaxNumber"]);

                        trxInfo.ShippingFirstName = WebHostFacade.GetStringValue(request["ShippingNameFirst"]);
                        trxInfo.ShippingLastName = WebHostFacade.GetStringValue(request["ShippingNameLast"]);

                        trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress"]);

                        if (string.IsNullOrEmpty(trxInfo.ShippingAddress))
                        {
                            trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress1"]);
                        }

                        trxInfo.ShippingAddress2 = WebHostFacade.GetStringValue(request["ShippingAddress2"]);
                        trxInfo.ShippingCity = WebHostFacade.GetStringValue(request["ShippingCity"]);
                        trxInfo.ShippingState = WebHostFacade.GetStringValue(request["ShippingState"]);
                        //trxInfo.ShippingState = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState)) ? CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState).Substring(0, 2) : "";
                        trxInfo.ShippingZip = WebHostFacade.GetStringValue(request["ShippingZipCode"]);
                        trxInfo.ShippingCountry = WebHostFacade.GetStringValue(request["ShippingCountry"]);
                        //trxInfo.ShippingCountry = !string.IsNullOrEmpty(CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry)) ? CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry).Substring(0, 2) : "";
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

                        trxInfo.PaymentMemo = WebHostFacade.GetStringValue(request["PaymentMemo"]);
                        trxInfo.TransID = WebHostFacade.GetLongValue(request["TransactionID"]);
                        trxInfo.CustomerID = WebHostFacade.GetStringValue(request["CustomerID"]);

                        if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["Currency"])))
                            trxInfo.Currency = WebHostFacade.GetStringValue(request["Currency"]);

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
                        trxInfo.IovationBlackBox = WebHostFacade.GetStringValue(request["EncryptedDevice"]);

                        trxInfo.Signature = WebHostFacade.GetStringValue(request["Signature"]);
                        trxInfo.Partner = WebHostFacade.GetStringValue(request["Partner"]);
                        trxInfo.AuthCode = WebHostFacade.GetStringValue(request["AuthCode"]);
                        trxInfo.DynamicDescriptor = CommonUtility.Util.if_s(request["Descriptor"], trxInfo.DynamicDescriptor);
                        //Code added by Amit for APPSUPPORT-8297
                        trxInfo.VendorID = CommonUtility.Util.if_s(request["VendorID"], trxInfo.VendorID);
                        trxInfo.BillingMethod = (CommonUtility.Util.if_s(request["BillingMethod"], trxInfo.BillingMethod)).ToUpper();//pxp-14763 koshlendra //PXP-9303 anuj
                        trxInfo.ProviderName = CommonUtility.Util.if_s(request["ProviderName"], trxInfo.ProviderName);
                        trxInfo.SecretKey = CommonUtility.Util.if_s(request["SecretKey"], trxInfo.SecretKey);

                        //Ani DM-5044
                        if (WebHostFacade.SecretKeys.Values.Contains(CommonUtility.Util.if_s(request["SecretKey"]).ToUpper()))
                        {
                            trxInfo.SecretKeyMatch = "Y";
                        }

                        //added by Chandra for PXP-8428
                        trxInfo.IsTokenUsed = CommonUtility.Util.if_b(request["IsTokenUsed"], trxInfo.IsTokenUsed);

                        // if pToken is not null, then we're going to use that in favor of the Token that is passed in.
                        pToken = pToken ?? WebHostFacade.GetStringValue(request["Token"]);

                        if (!string.IsNullOrEmpty(pToken))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}]......", this._RequestID, pToken);

                            if (long.TryParse(pToken, out paymentTokenID))
                            {
                                trxInfo.PaymentTokenID = paymentTokenID;

                                Log.InfoFormat("[{0}] Retrieving Payment Token retrieved.", this._RequestID);
                            }
                            else
                            {
                                Token token = null;

                                token = DataToken.GetTokenFromMemory(pToken);

                                if (token == null)
                                {
                                    // token not pulled from memory.
                                    isPulledFromMemory = false;

                                    token = DataToken.SelectToken(pToken);

                                    if (token != null)
                                        DataToken.GetTokens().Add(token.TokenUID, token);
                                }
                                else
                                {
                                    isPulledFromMemory = true;
                                }

                                Log.InfoFormat("[{0}] Token pulled from memory: {1}", this._RequestID, isPulledFromMemory);

                                if (token != null && token.IsValid)
                                {
                                    trxInfo.Token = token;
                                    trxInfo.MerchantID = token.MerchantID.ToString();

                                    if (isIDTechEncrypted && isPulledFromMemory && !string.IsNullOrEmpty(token.TrackData))
                                    {
                                        trxInfo.CardNumber = token.TrackData;

                                        Log.InfoFormat("[{0}] Using Track data from ID tech.", this._RequestID);
                                    }
                                    else
                                    {
                                        trxInfo.CardNumber = token.CardNumber;
                                    }

                                    trxInfo.CardExpDateMMYY = token.CardExpDate;
                                    trxInfo.CardCVV2 = token.CardCVV;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Token [{1}] not valid.", this._RequestID, pToken);

                                    // ERROR!!!!!!
                                    trxInfo.StatusName = "3";
                                }
                            }

                        }

                        #region " set schedule date here "

                        Schedule schedule = new Schedule();

                        schedule.StartDate = this.GetWHDate("StartDate");

                        schedule.EndDate = this.GetWHDate("EndDate");

                        schedule.OccurenceOption = (OccurenceOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["OccurenceOption"]), 0, 2);

                        // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                        //             to be compatible the webhost will accept both as parameters
                        schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MontlyOption"]), 0, 2);

                        if (schedule.MontlyOption == MontlyOptions.None)
                            schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthlyOption"]), 0, 2);


                        schedule.WeekOption = (WeekOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekOption"]), 0, 5);
                        schedule.WeekdayOption = (WeekdayOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekdayOption"]), 0, 7);
                        schedule.MonthOfYearOption = (MonthOfYearOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthOfYearOption"]), 0, 12);
                        schedule.DayOfMonthOption = (DayOfMonthOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["DayOfMonthOption"]), 0, 31);


                        // on default, enable the schedule to TRUE if nothing is passed in.
                        schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], true);

                        #endregion

                        trxInfo.Schedule = schedule;

                        trxInfo.BillToMerchantID = CommonUtility.Util.if_i(request["BillToMerchantID"], 0);
                        trxInfo.BillToMerchantKey = CommonUtility.Util.if_s(request["BillToMerchantKey"]);

                        // used for AddCustomerCCCharge. default is false.
                        trxInfo.PerformAuth = CommonUtility.Util.if_b(request["PerformAuth"], false);


                        trxInfo.AllowAccountUpdater = CommonUtility.Util.if_b(request["AllowAccountUpdater"], false);

                        trxInfo.EncodeResponse = CommonUtility.Util.if_b(request["EncodeResponse"], false);

                        bool isRecurring = CommonUtility.Util.if_b(request["IsRecurring"], false);
                        Log.InfoFormat("[{0}] IsRecurring: {1}", this._RequestID, isRecurring);

                        //Use recurring indictor only for Plexus for now.
                        if (String.Equals(trxInfo.MerchantID, ConfigurationManager.AppSettings["PlexusTsysMerchantID"]) && isRecurring)
                        {
                            trxInfo.IsRecurring = true;
                        }
                        else
                        {
                            trxInfo.IsRecurring = isRecurring;
                        }

                        //code added for PXP-10619
                        trxInfo.InitialTransactionID = CommonUtility.Util.if_s(request["InitialTransactionId"], trxInfo.InitialTransactionID);
                        trxInfo.InitiatedBy = CommonUtility.Util.if_s(request["InitiatedBy"], trxInfo.InitiatedBy);
                        trxInfo.StoredCredentialsIndicator = CommonUtility.Util.if_s(request["StoredCredentialIndicator"], trxInfo.StoredCredentialsIndicator);
                        trxInfo.ScheduleIndicator = CommonUtility.Util.if_s(request["ScheduleIndicator"], trxInfo.ScheduleIndicator);
                        trxInfo.MarketSegment = CommonUtility.Util.if_s(request["MarketSegment"], trxInfo.MarketSegment);

                        if (string.IsNullOrEmpty(trxInfo.InitiatedBy) && string.IsNullOrEmpty(trxInfo.StoredCredentialsIndicator) && string.IsNullOrEmpty(trxInfo.ScheduleIndicator) && string.IsNullOrEmpty(trxInfo.MarketSegment))
                            trxInfo.ValidateStoredCredential = false;
                        else
                            trxInfo.ValidateStoredCredential = true;

                        //end code added for PXP-10619

                        //Code added for PXP-14473
                        trxInfo.SubscriptionCancelUrl = WebHostFacade.GetStringValue(request["SubscriptionCancelUrl"]);
                        trxInfo.GatewayTransID = WebHostFacade.GetStringValue(request["GatewayTransID"]);
                        trxInfo.GatewayTrialTransID = WebHostFacade.GetStringValue(request["GatewayTrialTransID"]);
                        trxInfo.CRMSubscriptionId = WebHostFacade.GetStringValue(request["CRMSubscriptionId"]);
                        trxInfo.CRMOrderID = WebHostFacade.GetStringValue(request["CRMOrderID"]);
                        if (!string.IsNullOrWhiteSpace(request["CRMSubscriptionStartDate"]))
                            trxInfo.CRMSubscriptionStartDate = CommonUtility.Util.if_date(request["CRMSubscriptionStartDate"], DateTime.MinValue);
                        
                        trxInfo.CRMSubscriptionAmount = WebHostFacade.GetMoneyValue(request["CRMSubscriptionAmount"]);

                        if (!string.IsNullOrWhiteSpace(request["CRMSubscriptionSecondaryBillingDate"]))
                            trxInfo.CRMSubscriptionSecondaryBillingDate = CommonUtility.Util.if_date(request["CRMSubscriptionSecondaryBillingDate"], DateTime.MinValue);

                        trxInfo.CRMSubscriptionUnitCost = WebHostFacade.GetMoneyValue(request["CRMSubscriptionUnitCost"]);
                        trxInfo.CRMSubscriptionItemQuantity = WebHostFacade.GetStringValue(request["CRMSubscriptionItemQuantity"]);

                        if (!string.IsNullOrWhiteSpace(request["CRMSubscriptionTrialStartDate"]))
                            trxInfo.CRMSubscriptionTrialStartDate = CommonUtility.Util.if_date(request["CRMSubscriptionTrialStartDate"], DateTime.MinValue);

                        if (!string.IsNullOrWhiteSpace(request["CRMSubscriptionTrialEndDate"]))
                            trxInfo.CRMSubscriptionTrialEndDate = CommonUtility.Util.if_date(request["CRMSubscriptionTrialEndDate"], DateTime.MinValue);
                        //end code added for PXP-14473
                        //PXP-15135-Ani
                        trxInfo.CRMBillingModel = WebHostFacade.GetStringValue(request["CRMBillingModel"]).ToUpper();
                        //End PXP-15135 - Ani

                        //Start Code PXP-16274
                        // Fady Massoud 02-18-2021
                        if (!string.IsNullOrWhiteSpace(request["CRMSubscriptionProductDesc"]))
                            trxInfo.CRMSubscriptionProductDesc = CommonUtility.Util.if_s(request["CRMSubscriptionProductDesc"], 255);
                        //End Code PXP-16274

                        //DM-4102
                        trxInfo.SubscriptionAmtFixed = CommonUtility.Util.if_b(request["SubscriptionAmtFixed"], false);
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Invalid Credit Card transaction type.", this._RequestID);
                    }
                    try
                    {
                        //Abarua PXP-8038 Save Credit card request and Response to DB from Webhost
                        facade.InsertTransactionRequestResponse(this._RequestID, CommonUtility.Util.if_s(request["MerchantID"]), req);
                    }
                    catch (Exception)
                    {

                    }
                }
                else
                {
                    Log.ErrorFormat("[{0}] Credit Card Request is null. How?", this._RequestID);
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.ParseRequest: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                trxInfo.StatusName = "86";  // Error Parsing Parameters                
            }

            return trxInfo;
        }

        // Fady Massoud 11/20/2017
        // PXP-3015 Pentest Finding #2 & #7  # Manipulations using Transaction IDs Using the same techniques described in that finding ( finding #2 ), a customer could perform a transaction using CreditCardHosted and record the associated MerchantID,             
        public object ParseRequest(HttpRequest request, string MerchantKey)
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trxInfo = new CreditCardTransaction();
            trxInfo.SSLProtocol = CommonUtility.WebUtil.GetSSLProtocol(request);
            trxInfo.SSLCipher = CommonUtility.WebUtil.GetSSLCipher(request);
            trxInfo.AkamaiSessionID = CommonUtility.WebUtil.GetAkamaiSessionID(request);

            try
            {
                if (request != null)
                {
                    long paymentTokenID;

                    string req = WebHost.MaskTransData(request.Form);

                    if (string.IsNullOrEmpty(req))
                        req = WebHost.MaskTransData(request.QueryString);

                    Log.InfoFormat("[{0}] Parsing credit card request: {1}", this._RequestID, req);

                    string TransactionType = request["TransactionType"];

                    if (TransactionType != null)
                        TransactionType = TransactionType.ToUpper();

                    Log.InfoFormat("[{0}] Transaction type: {1}", this._RequestID, TransactionType);

                    TransTypeID transType = WebHostFacade.GetTransType(TransactionType);

                    //eluxa 2013/08/27: setting the SendEmail property to true by default since WH does not
                    //have a checkbox for sending email to the customer. setting SendEmail to true mimics
                    //PXP behavior in the Post Sale form where the send email checkbox is checked by default
                    trxInfo.SendEmail = true;

                    if (transType == TransTypeID.CCChargeRecurringUpdate)
                    {
                        string merchantId = CommonUtility.Util.if_s(request["MerchantID"]);
                        long recurId = CommonUtility.Util.if_l(request["RecurID"], 0);

                        // Fady Massoud 11/20/2017
                        // PXP-3015 Pentest Finding #2 & #7
                        //string merchantkey = CommonUtility.Util.if_s(request["MerchantKey"]);                        

                        //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
                        MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(merchantId) && mm.OriginalMerchantKey.ToUpper().Equals(MerchantKey.ToUpper())).FirstOrDefault();
                        if (CurrentMID != null)
                        {
                            merchantId = CurrentMID.ModifiedZID;
                        }

                        Log.InfoFormat("[{0}] Retrieving Recur ID [{1}] for ZID [{2}]......", this._RequestID, recurId, merchantId);

                        trxInfo = DataCreditCardTransaction.GetInstance().GetCCRecurringTransaction(merchantId, recurId);

                        if (trxInfo == null)
                        {
                            // could not find transaction
                            Log.ErrorFormat("[{0}] Invalid Recur ID [{1}]", this._RequestID, recurId);
                            throw new Exception("Invalid RecurID");
                        }

                        Log.InfoFormat("[{0}] Recur ID [{1}] retrieved.", this._RequestID, recurId);

                        trxInfo.TransTypeID = transType;

                        trxInfo.MerchantID = CommonUtility.Util.if_s(request["MerchantID"], trxInfo.MerchantID);
                        // Fady Massoud 11/20/2017
                        // PXP-3015 Pentest Finding #2 & #7
                        //trxInfo.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"], trxInfo.MerchantKey);
                        trxInfo.MerchantKey = CommonUtility.Util.if_s(MerchantKey, trxInfo.MerchantKey);

                        trxInfo.RecurID = CommonUtility.Util.if_l(request["RecurID"], trxInfo.RecurID);
                        trxInfo.CardNumber = CommonUtility.Util.if_s(request["CardNumber"], trxInfo.CardNumber);
                        trxInfo.CardExpDateMMYY = CommonUtility.Util.if_s(request["ExpirationDateMMYY"], trxInfo.CardExpDateMMYY);
                        trxInfo.CardCVV2 = CommonUtility.Util.if_s(request["CVV2"], trxInfo.CardCVV2);

                        // init to null. required.
                        string pToken = null;

                        bool isIDTechEncrypted = false;
                        bool isPulledFromMemory = false;

                        // this field reads raw data from an IDTech encrypted swiper. it will attempt to decrypt it, and then return a token.
                        // this field will override any token value that is passed in
                        if (!string.IsNullOrEmpty(CommonUtility.Util.if_s(request["EncryptedCardNumber"])))
                        {
                            Log.InfoFormat("[{0}] Encrypted card number passed, retrieving token from ID tech......", this._RequestID);

                            pToken = this.GetTokenFromIDTech(CommonUtility.Util.if_s(request["EncryptedCardNumber"]), CommonUtility.Util.if_i(trxInfo.MerchantID, 0), request);

                            if (!string.IsNullOrEmpty(pToken))
                            {
                                isIDTechEncrypted = true;
                            }

                            Log.InfoFormat("[{0}] Token retrieved for ID Tech: {1}", this._RequestID, isIDTechEncrypted);
                        }

                        trxInfo.Amount = CommonUtility.Util.if_dec(request["TransactionAmount"], trxInfo.Amount);
                        trxInfo.BillingFirstName = CommonUtility.Util.if_s(request["BillingNameFirst"], trxInfo.BillingFirstName);
                        trxInfo.BillingLastName = CommonUtility.Util.if_s(request["BillingNameLast"], trxInfo.BillingLastName);
                        trxInfo.CustomerName = CommonUtility.Util.if_s(request["BillingFullName"], trxInfo.CustomerName);
                        trxInfo.BillingAddress = CommonUtility.Util.if_s(request["BillingAddress"], trxInfo.BillingAddress);
                        trxInfo.BillingZip = CommonUtility.Util.if_s(request["BillingZipCode"], trxInfo.BillingZip);
                        trxInfo.BillingCity = CommonUtility.Util.if_s(request["BillingCity"], trxInfo.BillingCity);
                        trxInfo.BillingState = CommonUtility.Util.if_s(request["BillingState"], trxInfo.BillingState);
                        trxInfo.BillingEmail = CommonUtility.Util.if_s(request["EmailAddress"], trxInfo.BillingEmail);
                        trxInfo.BillingPhone = CommonUtility.Util.if_s(request["PhoneNumber"], trxInfo.BillingPhone);
                        trxInfo.BillingCountry = CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry);
                        trxInfo.BillingFax = CommonUtility.Util.if_s(request["FaxNumber"], trxInfo.BillingFax);

                        trxInfo.ShippingFirstName = CommonUtility.Util.if_s(request["ShippingNameFirst"], trxInfo.ShippingFirstName);
                        trxInfo.ShippingLastName = CommonUtility.Util.if_s(request["ShippingNameLast"], trxInfo.ShippingLastName);

                        trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress"], trxInfo.ShippingAddress);

                        if (string.IsNullOrEmpty(trxInfo.ShippingAddress))
                        {
                            trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"], trxInfo.ShippingAddress);
                        }

                        trxInfo.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"], trxInfo.ShippingAddress2);
                        trxInfo.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"], trxInfo.ShippingCity);
                        trxInfo.ShippingState = CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState);
                        trxInfo.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"], trxInfo.ShippingZip);
                        trxInfo.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry);
                        trxInfo.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"], trxInfo.CustomerIP);
                        trxInfo.ClerkID = CommonUtility.Util.if_s(request["ClerkID"], trxInfo.ClerkID);
                        trxInfo.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"], trxInfo.ReferenceNumber);

                        trxInfo.CustomInfo1 = CommonUtility.Util.if_s(request["CustomInfo1"], trxInfo.CustomInfo1);
                        trxInfo.CustomInfo2 = CommonUtility.Util.if_s(request["CustomInfo2"], trxInfo.CustomInfo2);
                        trxInfo.CustomInfo3 = CommonUtility.Util.if_s(request["CustomInfo3"], trxInfo.CustomInfo3);
                        trxInfo.CustomInfo4 = CommonUtility.Util.if_s(request["CustomInfo4"], trxInfo.CustomInfo4);
                        trxInfo.CustomInfo5 = CommonUtility.Util.if_s(request["CustomInfo5"], trxInfo.CustomInfo5);
                        trxInfo.CustomInfo6 = CommonUtility.Util.if_s(request["CustomInfo6"], trxInfo.CustomInfo6);
                        trxInfo.CustomInfo7 = CommonUtility.Util.if_s(request["CustomInfo7"], trxInfo.CustomInfo7);
                        trxInfo.CustomInfo8 = CommonUtility.Util.if_s(request["CustomInfo8"], trxInfo.CustomInfo8);
                        trxInfo.CustomInfo9 = CommonUtility.Util.if_s(request["CustomInfo9"], trxInfo.CustomInfo9);
                        trxInfo.CustomInfo10 = CommonUtility.Util.if_s(request["CustomInfo10"], trxInfo.CustomInfo10);
                        trxInfo.CustomInfo11 = CommonUtility.Util.if_s(request["CustomInfo11"], trxInfo.CustomInfo11);
                        trxInfo.CustomInfo12 = CommonUtility.Util.if_s(request["CustomInfo12"], trxInfo.CustomInfo12);
                        trxInfo.CustomInfo13 = CommonUtility.Util.if_s(request["CustomInfo13"], trxInfo.CustomInfo13);
                        trxInfo.CustomInfo14 = CommonUtility.Util.if_s(request["CustomInfo14"], trxInfo.CustomInfo14);
                        trxInfo.CustomInfo15 = CommonUtility.Util.if_s(request["CustomInfo15"], trxInfo.CustomInfo15);
                        trxInfo.CustomInfo16 = CommonUtility.Util.if_s(request["CustomInfo16"], trxInfo.CustomInfo16);
                        trxInfo.CustomInfo17 = CommonUtility.Util.if_s(request["CustomInfo17"], trxInfo.CustomInfo17);
                        trxInfo.CustomInfo18 = CommonUtility.Util.if_s(request["CustomInfo18"], trxInfo.CustomInfo18);
                        trxInfo.CustomInfo19 = CommonUtility.Util.if_s(request["CustomInfo19"], trxInfo.CustomInfo19);
                        trxInfo.CustomInfo20 = CommonUtility.Util.if_s(request["CustomInfo20"], trxInfo.CustomInfo20);

                        trxInfo.PaymentMemo = CommonUtility.Util.if_s(request["PaymentMemo"], trxInfo.PaymentMemo);
                        trxInfo.TransID = CommonUtility.Util.if_l(request["TransactionID"], trxInfo.TransID);
                        trxInfo.CustomerID = CommonUtility.Util.if_s(request["CustomerID"], trxInfo.CustomerID);

                        trxInfo.Currency = CommonUtility.Util.if_s(request["Currency"], trxInfo.Currency);

                        // 2009-11-29 Level 2 Transactions
                        trxInfo.PurchaseCode = CommonUtility.Util.if_s(request["PurchaseCode"], trxInfo.PurchaseCode);
                        trxInfo.TaxAmount = CommonUtility.Util.if_s(request["TaxAmount"], trxInfo.TaxAmount);
                        trxInfo.TaxIndicator = CommonUtility.Util.if_s(request["TaxIndicator"], trxInfo.TaxIndicator);
                        trxInfo.ShipToPostalCode = CommonUtility.Util.if_s(request["ShipToPostalCode"], trxInfo.ShipToPostalCode);
                        trxInfo.ShipFromPostalCode = CommonUtility.Util.if_s(request["ShipFromPostalCode"], trxInfo.ShipFromPostalCode);
                        trxInfo.DutyAmount = CommonUtility.Util.if_s(request["DutyAmount"], trxInfo.DutyAmount);
                        trxInfo.DiscountAmount = CommonUtility.Util.if_s(request["DiscountAmount"], trxInfo.DiscountAmount);
                        trxInfo.ProductDesc = CommonUtility.Util.if_s(request["ProductDescription"], trxInfo.ProductDesc);

                        trxInfo.URLReferrer = CommonUtility.Util.if_s(request["URLReferrer"], trxInfo.URLReferrer);
                        trxInfo.HostIPAddress = CommonUtility.Util.if_s(request["HostIPAddress"], trxInfo.HostIPAddress);
                        trxInfo.IovationBlackBox = CommonUtility.Util.if_s(request["EncryptedDevice"], trxInfo.IovationBlackBox);

                        trxInfo.Signature = CommonUtility.Util.if_s(request["Signature"], trxInfo.Signature);
                        trxInfo.Partner = CommonUtility.Util.if_s(request["Partner"], trxInfo.Partner);
                        trxInfo.AuthCode = CommonUtility.Util.if_s(request["AuthCode"], trxInfo.AuthCode);
                        trxInfo.DynamicDescriptor = CommonUtility.Util.if_s(request["Descriptor"], trxInfo.DynamicDescriptor);

                        // if pToken is not null, then we're going to use that in favor of the Token that is passed in.
                        pToken = pToken ?? CommonUtility.Util.if_s(request["Token"]);

                        if (!string.IsNullOrEmpty(pToken))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}]......", this._RequestID, pToken);

                            if (long.TryParse(pToken, out paymentTokenID))
                            {
                                trxInfo.PaymentTokenID = paymentTokenID;

                                IPaymentToken token = DataPaymentToken.PaymentTokens[paymentTokenID];

                                Log.InfoFormat("[{0}] Retrieving Payment Token retrieved.", this._RequestID);

                                //check to see if merchant has access to token
                                if (token.IsAccessible(int.Parse(trxInfo.MerchantID)))
                                {
                                    trxInfo.CardNumber = token.CardNumber;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Merchant [ZID={1}] does not have access to Payment Token ID [{2}].", this._RequestID, trxInfo.MerchantID, paymentTokenID);
                                }
                            }
                            else
                            {
                                Token token = DataToken.GetTokenFromMemory(pToken);

                                if (token == null)
                                {
                                    // token not pulled from memory.
                                    isPulledFromMemory = false;

                                    token = DataToken.SelectToken(pToken);

                                    if (token != null)
                                        DataToken.GetTokens().Add(token.TokenUID, token);
                                }
                                else
                                {
                                    isPulledFromMemory = true;
                                }

                                Log.InfoFormat("[{0}] Token pulled from memory: {1}", this._RequestID, isPulledFromMemory);

                                if (token != null && token.IsValid)
                                {
                                    trxInfo.Token = token;
                                    trxInfo.MerchantID = token.MerchantID.ToString(); // why do we pull the merchantid from the token?

                                    if (isIDTechEncrypted && isPulledFromMemory && !string.IsNullOrEmpty(token.TrackData))
                                    {
                                        trxInfo.CardNumber = token.TrackData;
                                    }
                                    else
                                    {
                                        trxInfo.CardNumber = token.CardNumber;
                                    }

                                    trxInfo.CardExpDateMMYY = token.CardExpDate;
                                    trxInfo.CardCVV2 = token.CardCVV;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Token [{1}] not valid.", this._RequestID, pToken);

                                    // ERROR!!!!!!
                                    trxInfo.StatusName = "3";
                                }
                            }
                        }

                        if (trxInfo.Schedule != null)
                        {

                            // existing schedule
                            if (!string.IsNullOrWhiteSpace(request["StartDate"]))
                            {
                                trxInfo.Schedule.StartDate = this.GetWHDate("StartDate");
                            }

                            if (!string.IsNullOrWhiteSpace(request["EndDate"]))
                            {
                                trxInfo.Schedule.EndDate = this.GetWHDate("EndDate");
                            }

                            if (!string.IsNullOrWhiteSpace(request["OccurenceOption"]))
                            {
                                trxInfo.Schedule.OccurenceOption = (OccurenceOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["OccurenceOption"], 0, 2), (int)trxInfo.Schedule.OccurenceOption);
                            }

                            // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                            //             to be compatible the webhost will accept both as parameters
                            if (!string.IsNullOrWhiteSpace(request["MontlyOption"]))
                            {
                                trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MontlyOption"], 0, 2), (int)trxInfo.Schedule.MontlyOption);
                            }

                            if (trxInfo.Schedule.MontlyOption == MontlyOptions.None && !string.IsNullOrWhiteSpace(request["MonthlyOption"]))
                            {
                                trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthlyOption"], 0, 2), (int)trxInfo.Schedule.MontlyOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["WeekOption"]))
                            {
                                trxInfo.Schedule.WeekOption = (WeekOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekOption"], 0, 5), (int)trxInfo.Schedule.WeekOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["WeekdayOption"]))
                            {
                                trxInfo.Schedule.WeekdayOption = (WeekdayOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekdayOption"], 0, 7), (int)trxInfo.Schedule.WeekdayOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["MonthOfYearOption"]))
                            {
                                trxInfo.Schedule.MonthOfYearOption = (MonthOfYearOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthOfYearOption"], 0, 12), (int)trxInfo.Schedule.MonthOfYearOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["DayOfMonthOption"]))
                            {
                                trxInfo.Schedule.DayOfMonthOption = (DayOfMonthOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["DayOfMonthOption"], 0, 31), (int)trxInfo.Schedule.DayOfMonthOption);
                            }
                            if (!string.IsNullOrWhiteSpace(request["IsEnabled"]))
                            {
                                trxInfo.Schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], trxInfo.Schedule.IsEnabled);
                            }
                        }
                    }
                    else if (transType != TransTypeID.None)
                    {
                        trxInfo.TransTypeID = transType;
                        trxInfo.MerchantID = WebHostFacade.GetStringValue(request["MerchantID"]);
                        // Fady Massoud 11/20/2017
                        // PXP-3015 Pentest Finding #2 & #7
                        //trxInfo.MerchantKey = WebHostFacade.GetStringValue(request["MerchantKey"]);
                        trxInfo.MerchantKey = WebHostFacade.GetStringValue(MerchantKey);

                        trxInfo.CardNumber = WebHostFacade.GetStringValue(request["CardNumber"]);
                        trxInfo.CardExpDateMMYY = WebHostFacade.GetStringValue(request["ExpirationDateMMYY"]);
                        trxInfo.CardCVV2 = WebHostFacade.GetStringValue(request["CVV2"]);

                        // init to null. required.
                        string pToken = null;

                        bool isIDTechEncrypted = false;
                        bool isPulledFromMemory = false;

                        // this field reads raw data from an IDTech encrypted swiper. it will attempt to decrypt it, and then return a token.
                        // this field will override any token value that is passed in
                        if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["EncryptedCardNumber"])))
                        {
                            Log.InfoFormat("[{0}] Encrypted card number passed, retrieving token from ID tech......", this._RequestID);

                            pToken = this.GetTokenFromIDTech(WebHostFacade.GetStringValue(request["EncryptedCardNumber"]), CommonUtility.Util.if_i(trxInfo.MerchantID, 0), request);

                            if (!string.IsNullOrEmpty(pToken))
                            {
                                isIDTechEncrypted = true;
                            }

                            Log.InfoFormat("[{0}] Token retrieved for ID Tech: {1}", this._RequestID, isIDTechEncrypted);
                        }

                        trxInfo.Amount = WebHostFacade.GetMoneyValue(request["TransactionAmount"]);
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
                        trxInfo.BillingFax = WebHostFacade.GetStringValue(request["FaxNumber"]);

                        trxInfo.ShippingFirstName = WebHostFacade.GetStringValue(request["ShippingNameFirst"]);
                        trxInfo.ShippingLastName = WebHostFacade.GetStringValue(request["ShippingNameLast"]);

                        trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress"]);

                        if (string.IsNullOrEmpty(trxInfo.ShippingAddress))
                        {
                            trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress1"]);
                        }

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

                        trxInfo.PaymentMemo = WebHostFacade.GetStringValue(request["PaymentMemo"]);
                        trxInfo.TransID = WebHostFacade.GetLongValue(request["TransactionID"]);
                        trxInfo.CustomerID = WebHostFacade.GetStringValue(request["CustomerID"]);

                        if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["Currency"])))
                            trxInfo.Currency = WebHostFacade.GetStringValue(request["Currency"]);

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
                        trxInfo.IovationBlackBox = WebHostFacade.GetStringValue(request["EncryptedDevice"]);

                        trxInfo.Signature = WebHostFacade.GetStringValue(request["Signature"]);
                        trxInfo.Partner = WebHostFacade.GetStringValue(request["Partner"]);
                        trxInfo.AuthCode = WebHostFacade.GetStringValue(request["AuthCode"]);
                        trxInfo.DynamicDescriptor = CommonUtility.Util.if_s(request["Descriptor"], trxInfo.DynamicDescriptor);

                        // if pToken is not null, then we're going to use that in favor of the Token that is passed in.
                        pToken = pToken ?? WebHostFacade.GetStringValue(request["Token"]);

                        if (!string.IsNullOrEmpty(pToken))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}]......", this._RequestID, pToken);

                            if (long.TryParse(pToken, out paymentTokenID))
                            {
                                trxInfo.PaymentTokenID = paymentTokenID;

                                Log.InfoFormat("[{0}] Retrieving Payment Token retrieved.", this._RequestID);
                            }
                            else
                            {
                                Token token = null;

                                token = DataToken.GetTokenFromMemory(pToken);

                                if (token == null)
                                {
                                    // token not pulled from memory.
                                    isPulledFromMemory = false;

                                    token = DataToken.SelectToken(pToken);

                                    if (token != null)
                                        DataToken.GetTokens().Add(token.TokenUID, token);
                                }
                                else
                                {
                                    isPulledFromMemory = true;
                                }

                                Log.InfoFormat("[{0}] Token pulled from memory: {1}", this._RequestID, isPulledFromMemory);

                                if (token != null && token.IsValid)
                                {
                                    trxInfo.Token = token;
                                    trxInfo.MerchantID = token.MerchantID.ToString();

                                    if (isIDTechEncrypted && isPulledFromMemory && !string.IsNullOrEmpty(token.TrackData))
                                    {
                                        trxInfo.CardNumber = token.TrackData;

                                        Log.InfoFormat("[{0}] Using Track data from ID tech.", this._RequestID);
                                    }
                                    else
                                    {
                                        trxInfo.CardNumber = token.CardNumber;
                                    }

                                    trxInfo.CardExpDateMMYY = token.CardExpDate;
                                    trxInfo.CardCVV2 = token.CardCVV;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Token [{1}] not valid.", this._RequestID, pToken);

                                    // ERROR!!!!!!
                                    trxInfo.StatusName = "3";
                                }
                            }

                        }

                        #region " set schedule date here "

                        Schedule schedule = new Schedule();

                        schedule.StartDate = this.GetWHDate("StartDate");

                        schedule.EndDate = this.GetWHDate("EndDate");

                        schedule.OccurenceOption = (OccurenceOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["OccurenceOption"]), 0, 2);

                        // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                        //             to be compatible the webhost will accept both as parameters
                        schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MontlyOption"]), 0, 2);

                        if (schedule.MontlyOption == MontlyOptions.None)
                            schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthlyOption"]), 0, 2);


                        schedule.WeekOption = (WeekOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekOption"]), 0, 5);
                        schedule.WeekdayOption = (WeekdayOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekdayOption"]), 0, 7);
                        schedule.MonthOfYearOption = (MonthOfYearOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthOfYearOption"]), 0, 12);
                        schedule.DayOfMonthOption = (DayOfMonthOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["DayOfMonthOption"]), 0, 31);


                        // on default, enable the schedule to TRUE if nothing is passed in.
                        schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], true);

                        #endregion

                        trxInfo.Schedule = schedule;

                        trxInfo.BillToMerchantID = CommonUtility.Util.if_i(request["BillToMerchantID"], 0);
                        trxInfo.BillToMerchantKey = CommonUtility.Util.if_s(request["BillToMerchantKey"]);

                        // used for AddCustomerCCCharge. default is false.
                        trxInfo.PerformAuth = CommonUtility.Util.if_b(request["PerformAuth"], false);


                        trxInfo.AllowAccountUpdater = CommonUtility.Util.if_b(request["AllowAccountUpdater"], false);

                        trxInfo.EncodeResponse = CommonUtility.Util.if_b(request["EncodeResponse"], false);

                        bool isRecurring = CommonUtility.Util.if_b(request["IsRecurring"], false);
                        Log.InfoFormat("[{0}] IsRecurring: {1}", this._RequestID, isRecurring);

                        //Use recurring indictor only for Plexus for now.
                        if (String.Equals(trxInfo.MerchantID, ConfigurationManager.AppSettings["PlexusTsysMerchantID"]) && isRecurring)
                        {
                            trxInfo.IsRecurring = true;
                        }
                        else
                        {
                            trxInfo.IsRecurring = false;
                        }
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Invalid Credit Card transaction type.", this._RequestID);
                    }
                    try
                    {
                        //Abarua PXP-8038 Save Credit card request and Response to DB from Webhost
                        facade.InsertTransactionRequestResponse(this._RequestID, CommonUtility.Util.if_s(request["MerchantID"]), req);
                    }
                    catch (Exception)
                    {

                    }
                }
                else
                {
                    Log.ErrorFormat("[{0}] Credit Card Request is null. How?", this._RequestID);
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.ParseRequest: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                trxInfo.StatusName = "86";  // Error Parsing Parameters                
            }

            return trxInfo;
        }

        #region Mobile Parse


        //If Session is False
        // From Mobile Page Request Attribute Names are different
        public object MobileParseRequest(HttpRequest request, string MerchantKey, TransTypeID _transType)
        {
            CreditCardTransaction trxInfo = new CreditCardTransaction();
            trxInfo.SSLProtocol = CommonUtility.WebUtil.GetSSLProtocol(request);
            trxInfo.SSLCipher = CommonUtility.WebUtil.GetSSLCipher(request);
            trxInfo.AkamaiSessionID = CommonUtility.WebUtil.GetAkamaiSessionID(request);

            try
            {
                if (request != null)
                {
                    long paymentTokenID;

                    string req = WebHost.MaskTransData(request.Form);

                    if (string.IsNullOrEmpty(req))
                        req = WebHost.MaskTransData(request.QueryString);

                    Log.InfoFormat("[{0}] Parsing credit card request: {1}", this._RequestID, req);

                    string TransactionType = request["TransactionType"];
                    TransactionType = String.IsNullOrEmpty(TransactionType) ? _transType.ToString() : TransactionType;


                    Log.InfoFormat("[{0}] Transaction type: {1}", this._RequestID, TransactionType);

                    TransTypeID transType = WebHostFacade.GetTransType(TransactionType);

                    // Fady Massoud 11/20/2017
                    // PXP-3015 Pentest Finding #2 & #7
                    string merchantkey = CommonUtility.Util.if_s(request["MerchantKey"]);
                    merchantkey = String.IsNullOrEmpty(merchantkey) ? MerchantKey : merchantkey;


                    //eluxa 2013/08/27: setting the SendEmail property to true by default since WH does not
                    //have a checkbox for sending email to the customer. setting SendEmail to true mimics
                    //PXP behavior in the Post Sale form where the send email checkbox is checked by default
                    trxInfo.SendEmail = true;

                    if (transType == TransTypeID.CCChargeRecurringUpdate)
                    {
                        string merchantId = CommonUtility.Util.if_s(request["MerchantID"]);
                        long recurId = CommonUtility.Util.if_l(request["RecurID"], 0);

                        //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
                        MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(merchantId) && mm.OriginalMerchantKey.ToUpper().Equals(MerchantKey.ToUpper())).FirstOrDefault();
                        if (CurrentMID != null)
                        {
                            merchantId = CurrentMID.ModifiedZID;
                        }

                        Log.InfoFormat("[{0}] Retrieving Recur ID [{1}] for ZID [{2}]......", this._RequestID, recurId, merchantId);

                        trxInfo = DataCreditCardTransaction.GetInstance().GetCCRecurringTransaction(merchantId, recurId);

                        if (trxInfo == null)
                        {
                            // could not find transaction
                            Log.ErrorFormat("[{0}] Invalid Recur ID [{1}]", this._RequestID, recurId);
                            throw new Exception("Invalid RecurID");
                        }

                        Log.InfoFormat("[{0}] Recur ID [{1}] retrieved.", this._RequestID, recurId);

                        trxInfo.TransTypeID = transType;

                        trxInfo.MerchantID = CommonUtility.Util.if_s(request["MerchantID"], trxInfo.MerchantID);
                        // Fady Massoud 11/20/2017
                        // PXP-3015 Pentest Finding #2 & #7
                        //trxInfo.MerchantKey = CommonUtility.Util.if_s(request["MerchantKey"], trxInfo.MerchantKey);
                        trxInfo.MerchantKey = CommonUtility.Util.if_s(merchantkey, trxInfo.MerchantKey);

                        trxInfo.RecurID = CommonUtility.Util.if_l(request["RecurID"], trxInfo.RecurID);
                        trxInfo.CardNumber = CommonUtility.Util.if_s(request["MCardNumber"], trxInfo.CardNumber);
                        trxInfo.CardExpDateMMYY = CommonUtility.Util.if_s(request["MCardExpDate"], trxInfo.CardExpDateMMYY);
                        trxInfo.CardCVV2 = CommonUtility.Util.if_s(request["MCVV"], trxInfo.CardCVV2);

                        // init to null. required.
                        string pToken = null;

                        bool isIDTechEncrypted = false;
                        bool isPulledFromMemory = false;

                        // this field reads raw data from an IDTech encrypted swiper. it will attempt to decrypt it, and then return a token.
                        // this field will override any token value that is passed in
                        if (!string.IsNullOrEmpty(CommonUtility.Util.if_s(request["EncryptedCardNumber"])))
                        {
                            Log.InfoFormat("[{0}] Encrypted card number passed, retrieving token from ID tech......", this._RequestID);

                            pToken = this.GetTokenFromIDTech(CommonUtility.Util.if_s(request["EncryptedCardNumber"]), CommonUtility.Util.if_i(trxInfo.MerchantID, 0), request);

                            if (!string.IsNullOrEmpty(pToken))
                            {
                                isIDTechEncrypted = true;
                            }

                            Log.InfoFormat("[{0}] Token retrieved for ID Tech: {1}", this._RequestID, isIDTechEncrypted);
                        }

                        trxInfo.Amount = CommonUtility.Util.if_dec(request["Amount"], trxInfo.Amount);
                        trxInfo.BillingFirstName = CommonUtility.Util.if_s(request["MFirstName"], trxInfo.BillingFirstName);
                        trxInfo.BillingLastName = CommonUtility.Util.if_s(request["MlastName"], trxInfo.BillingLastName);
                        trxInfo.CustomerName = CommonUtility.Util.if_s(request["BillingFullName"], trxInfo.CustomerName);
                        trxInfo.BillingAddress = CommonUtility.Util.if_s(request["MAddress"], trxInfo.BillingAddress);
                        trxInfo.BillingZip = CommonUtility.Util.if_s(request["MZip"], trxInfo.BillingZip);
                        trxInfo.BillingCity = CommonUtility.Util.if_s(request["MCity"], trxInfo.BillingCity);
                        trxInfo.BillingState = CommonUtility.Util.if_s(request["MState"], trxInfo.BillingState);
                        trxInfo.BillingEmail = CommonUtility.Util.if_s(request["EmailAddress"], trxInfo.BillingEmail);
                        trxInfo.BillingPhone = CommonUtility.Util.if_s(request["PhoneNumber"], trxInfo.BillingPhone);
                        trxInfo.BillingCountry = CommonUtility.Util.if_s(request["BillingCountry"], trxInfo.BillingCountry);
                        trxInfo.BillingFax = CommonUtility.Util.if_s(request["FaxNumber"], trxInfo.BillingFax);

                        trxInfo.ShippingFirstName = CommonUtility.Util.if_s(request["ShippingNameFirst"], trxInfo.ShippingFirstName);
                        trxInfo.ShippingLastName = CommonUtility.Util.if_s(request["ShippingNameLast"], trxInfo.ShippingLastName);

                        trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress"], trxInfo.ShippingAddress);

                        if (string.IsNullOrEmpty(trxInfo.ShippingAddress))
                        {
                            trxInfo.ShippingAddress = CommonUtility.Util.if_s(request["ShippingAddress1"], trxInfo.ShippingAddress);
                        }

                        trxInfo.ShippingAddress2 = CommonUtility.Util.if_s(request["ShippingAddress2"], trxInfo.ShippingAddress2);
                        trxInfo.ShippingCity = CommonUtility.Util.if_s(request["ShippingCity"], trxInfo.ShippingCity);
                        trxInfo.ShippingState = CommonUtility.Util.if_s(request["ShippingState"], trxInfo.ShippingState);
                        trxInfo.ShippingZip = CommonUtility.Util.if_s(request["ShippingZipCode"], trxInfo.ShippingZip);
                        trxInfo.ShippingCountry = CommonUtility.Util.if_s(request["ShippingCountry"], trxInfo.ShippingCountry);
                        trxInfo.CustomerIP = CommonUtility.Util.if_s(request["ClientIPAddress"], trxInfo.CustomerIP);
                        trxInfo.ClerkID = CommonUtility.Util.if_s(request["ClerkID"], trxInfo.ClerkID);
                        trxInfo.ReferenceNumber = CommonUtility.Util.if_s(request["ReferenceNumber"], trxInfo.ReferenceNumber);

                        trxInfo.PaymentMemo = CommonUtility.Util.if_s(request["PaymentMemo"], trxInfo.PaymentMemo);
                        trxInfo.TransID = CommonUtility.Util.if_l(request["TransactionID"], trxInfo.TransID);
                        trxInfo.CustomerID = CommonUtility.Util.if_s(request["CustomerID"], trxInfo.CustomerID);

                        trxInfo.Currency = CommonUtility.Util.if_s(request["Currency"], trxInfo.Currency);

                        // 2009-11-29 Level 2 Transactions
                        trxInfo.PurchaseCode = CommonUtility.Util.if_s(request["PurchaseCode"], trxInfo.PurchaseCode);
                        trxInfo.TaxAmount = CommonUtility.Util.if_s(request["TaxAmount"], trxInfo.TaxAmount);
                        trxInfo.TaxIndicator = CommonUtility.Util.if_s(request["TaxIndicator"], trxInfo.TaxIndicator);
                        trxInfo.ShipToPostalCode = CommonUtility.Util.if_s(request["ShipToPostalCode"], trxInfo.ShipToPostalCode);
                        trxInfo.ShipFromPostalCode = CommonUtility.Util.if_s(request["ShipFromPostalCode"], trxInfo.ShipFromPostalCode);
                        trxInfo.DutyAmount = CommonUtility.Util.if_s(request["DutyAmount"], trxInfo.DutyAmount);
                        trxInfo.DiscountAmount = CommonUtility.Util.if_s(request["DiscountAmount"], trxInfo.DiscountAmount);
                        trxInfo.ProductDesc = CommonUtility.Util.if_s(request["ProductDescription"], trxInfo.ProductDesc);

                        trxInfo.URLReferrer = CommonUtility.Util.if_s(request["URLReferrer"], trxInfo.URLReferrer);
                        trxInfo.HostIPAddress = CommonUtility.Util.if_s(request["HostIPAddress"], trxInfo.HostIPAddress);
                        trxInfo.IovationBlackBox = CommonUtility.Util.if_s(request["EncryptedDevice"], trxInfo.IovationBlackBox);

                        trxInfo.Signature = CommonUtility.Util.if_s(request["Signature"], trxInfo.Signature);
                        trxInfo.Partner = CommonUtility.Util.if_s(request["Partner"], trxInfo.Partner);
                        trxInfo.AuthCode = CommonUtility.Util.if_s(request["AuthCode"], trxInfo.AuthCode);
                        trxInfo.DynamicDescriptor = CommonUtility.Util.if_s(request["Descriptor"], trxInfo.DynamicDescriptor);

                        // if pToken is not null, then we're going to use that in favor of the Token that is passed in.
                        pToken = pToken ?? CommonUtility.Util.if_s(request["Token"]);

                        if (!string.IsNullOrEmpty(pToken))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}]......", this._RequestID, pToken);

                            if (long.TryParse(pToken, out paymentTokenID))
                            {
                                trxInfo.PaymentTokenID = paymentTokenID;

                                IPaymentToken token = DataPaymentToken.PaymentTokens[paymentTokenID];

                                Log.InfoFormat("[{0}] Retrieving Payment Token retrieved.", this._RequestID);

                                //check to see if merchant has access to token
                                if (token.IsAccessible(int.Parse(trxInfo.MerchantID)))
                                {
                                    trxInfo.CardNumber = token.CardNumber;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Merchant [ZID={1}] does not have access to Payment Token ID [{2}].", this._RequestID, trxInfo.MerchantID, paymentTokenID);
                                }
                            }
                            else
                            {
                                Token token = DataToken.GetTokenFromMemory(pToken);

                                if (token == null)
                                {
                                    // token not pulled from memory.
                                    isPulledFromMemory = false;

                                    token = DataToken.SelectToken(pToken);

                                    if (token != null)
                                        DataToken.GetTokens().Add(token.TokenUID, token);
                                }
                                else
                                {
                                    isPulledFromMemory = true;
                                }

                                Log.InfoFormat("[{0}] Token pulled from memory: {1}", this._RequestID, isPulledFromMemory);

                                if (token != null && token.IsValid)
                                {
                                    trxInfo.Token = token;
                                    trxInfo.MerchantID = token.MerchantID.ToString(); // why do we pull the merchantid from the token?

                                    if (isIDTechEncrypted && isPulledFromMemory && !string.IsNullOrEmpty(token.TrackData))
                                    {
                                        trxInfo.CardNumber = token.TrackData;
                                    }
                                    else
                                    {
                                        trxInfo.CardNumber = token.CardNumber;
                                    }

                                    trxInfo.CardExpDateMMYY = token.CardExpDate;
                                    trxInfo.CardCVV2 = token.CardCVV;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Token [{1}] not valid.", this._RequestID, pToken);

                                    // ERROR!!!!!!
                                    trxInfo.StatusName = "3";
                                }
                            }
                        }

                        if (trxInfo.Schedule != null)
                        {

                            // existing schedule
                            if (!string.IsNullOrWhiteSpace(request["StartDate"]))
                            {
                                trxInfo.Schedule.StartDate = this.GetWHDate("StartDate");
                            }

                            if (!string.IsNullOrWhiteSpace(request["EndDate"]))
                            {
                                trxInfo.Schedule.EndDate = this.GetWHDate("EndDate");
                            }

                            if (!string.IsNullOrWhiteSpace(request["OccurenceOption"]))
                            {
                                trxInfo.Schedule.OccurenceOption = (OccurenceOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["OccurenceOption"], 0, 2), (int)trxInfo.Schedule.OccurenceOption);
                            }

                            // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                            //             to be compatible the webhost will accept both as parameters
                            if (!string.IsNullOrWhiteSpace(request["MontlyOption"]))
                            {
                                trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MontlyOption"], 0, 2), (int)trxInfo.Schedule.MontlyOption);
                            }

                            if (trxInfo.Schedule.MontlyOption == MontlyOptions.None && !string.IsNullOrWhiteSpace(request["MonthlyOption"]))
                            {
                                trxInfo.Schedule.MontlyOption = (MontlyOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthlyOption"], 0, 2), (int)trxInfo.Schedule.MontlyOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["WeekOption"]))
                            {
                                trxInfo.Schedule.WeekOption = (WeekOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekOption"], 0, 5), (int)trxInfo.Schedule.WeekOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["WeekdayOption"]))
                            {
                                trxInfo.Schedule.WeekdayOption = (WeekdayOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["WeekdayOption"], 0, 7), (int)trxInfo.Schedule.WeekdayOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["MonthOfYearOption"]))
                            {
                                trxInfo.Schedule.MonthOfYearOption = (MonthOfYearOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["MonthOfYearOption"], 0, 12), (int)trxInfo.Schedule.MonthOfYearOption);
                            }

                            if (!string.IsNullOrWhiteSpace(request["DayOfMonthOption"]))
                            {
                                trxInfo.Schedule.DayOfMonthOption = (DayOfMonthOptions)CommonUtility.Util.if_i(Schedule.IntSafe(request["DayOfMonthOption"], 0, 31), (int)trxInfo.Schedule.DayOfMonthOption);
                            }
                            if (!string.IsNullOrWhiteSpace(request["IsEnabled"]))
                            {
                                trxInfo.Schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], trxInfo.Schedule.IsEnabled);
                            }
                        }
                    }
                    else if (transType != TransTypeID.None)
                    {
                        trxInfo.TransTypeID = transType;
                        trxInfo.MerchantID = WebHostFacade.GetStringValue(request["MerchantID"]);

                        // Fady Massoud 11/20/2017
                        // PXP-3015 Pentest Finding #2 & #7                        
                        trxInfo.MerchantKey = merchantkey;


                        trxInfo.CardNumber = WebHostFacade.GetStringValue(request["MCardNumber"]);
                        trxInfo.CardExpDateMMYY = WebHostFacade.GetStringValue(request["MCardExpDate"]);
                        trxInfo.CardCVV2 = WebHostFacade.GetStringValue(request["MCVV"]);

                        // init to null. required.
                        string pToken = null;

                        bool isIDTechEncrypted = false;
                        bool isPulledFromMemory = false;

                        // this field reads raw data from an IDTech encrypted swiper. it will attempt to decrypt it, and then return a token.
                        // this field will override any token value that is passed in
                        if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["EncryptedCardNumber"])))
                        {
                            Log.InfoFormat("[{0}] Encrypted card number passed, retrieving token from ID tech......", this._RequestID);

                            pToken = this.GetTokenFromIDTech(WebHostFacade.GetStringValue(request["EncryptedCardNumber"]), CommonUtility.Util.if_i(trxInfo.MerchantID, 0), request);

                            if (!string.IsNullOrEmpty(pToken))
                            {
                                isIDTechEncrypted = true;
                            }

                            Log.InfoFormat("[{0}] Token retrieved for ID Tech: {1}", this._RequestID, isIDTechEncrypted);
                        }

                        trxInfo.Amount = WebHostFacade.GetMoneyValue(request["Amount"]);
                        trxInfo.BillingFirstName = WebHostFacade.GetStringValue(request["MFirstName"]);
                        trxInfo.BillingLastName = WebHostFacade.GetStringValue(request["MLastName"]);
                        trxInfo.CustomerName = WebHostFacade.GetStringValue(request["BillingFullName"]);
                        trxInfo.BillingAddress = WebHostFacade.GetStringValue(request["MAddress"]);
                        trxInfo.BillingZip = WebHostFacade.GetStringValue(request["MZip"]);
                        trxInfo.BillingCity = WebHostFacade.GetStringValue(request["MCity"]);
                        trxInfo.BillingState = WebHostFacade.GetStringValue(request["MState"]);
                        trxInfo.BillingEmail = WebHostFacade.GetStringValue(request["EmailAddress"]);
                        trxInfo.BillingPhone = WebHostFacade.GetStringValue(request["PhoneNumber"]);
                        trxInfo.BillingCountry = WebHostFacade.GetStringValue(request["BillingCountry"]);
                        trxInfo.BillingFax = WebHostFacade.GetStringValue(request["FaxNumber"]);

                        trxInfo.ShippingFirstName = WebHostFacade.GetStringValue(request["ShippingNameFirst"]);
                        trxInfo.ShippingLastName = WebHostFacade.GetStringValue(request["ShippingNameLast"]);

                        trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress"]);

                        if (string.IsNullOrEmpty(trxInfo.ShippingAddress))
                        {
                            trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress1"]);
                        }

                        trxInfo.ShippingAddress2 = WebHostFacade.GetStringValue(request["ShippingAddress2"]);
                        trxInfo.ShippingCity = WebHostFacade.GetStringValue(request["ShippingCity"]);
                        trxInfo.ShippingState = WebHostFacade.GetStringValue(request["ShippingState"]);
                        trxInfo.ShippingZip = WebHostFacade.GetStringValue(request["ShippingZipCode"]);
                        trxInfo.ShippingCountry = WebHostFacade.GetStringValue(request["ShippingCountry"]);
                        trxInfo.CustomerIP = WebHostFacade.GetStringValue(request["ClientIPAddress"]);
                        trxInfo.ClerkID = WebHostFacade.GetStringValue(request["ClerkID"]);
                        trxInfo.ReferenceNumber = WebHostFacade.GetStringValue(request["ReferenceNumber"]);

                        trxInfo.PaymentMemo = WebHostFacade.GetStringValue(request["PaymentMemo"]);
                        trxInfo.TransID = WebHostFacade.GetLongValue(request["TransactionID"]);
                        trxInfo.CustomerID = WebHostFacade.GetStringValue(request["CustomerID"]);

                        if (!string.IsNullOrEmpty(WebHostFacade.GetStringValue(request["Currency"])))
                            trxInfo.Currency = WebHostFacade.GetStringValue(request["Currency"]);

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
                        trxInfo.IovationBlackBox = WebHostFacade.GetStringValue(request["EncryptedDevice"]);

                        trxInfo.Signature = WebHostFacade.GetStringValue(request["Signature"]);
                        trxInfo.Partner = WebHostFacade.GetStringValue(request["Partner"]);
                        trxInfo.AuthCode = WebHostFacade.GetStringValue(request["AuthCode"]);
                        trxInfo.DynamicDescriptor = CommonUtility.Util.if_s(request["Descriptor"], trxInfo.DynamicDescriptor);

                        // if pToken is not null, then we're going to use that in favor of the Token that is passed in.
                        pToken = pToken ?? WebHostFacade.GetStringValue(request["Token"]);

                        if (!string.IsNullOrEmpty(pToken))
                        {
                            Log.InfoFormat("[{0}] Retrieving Token ID [{1}]......", this._RequestID, pToken);

                            if (long.TryParse(pToken, out paymentTokenID))
                            {
                                trxInfo.PaymentTokenID = paymentTokenID;

                                Log.InfoFormat("[{0}] Retrieving Payment Token retrieved.", this._RequestID);
                            }
                            else
                            {
                                Token token = null;

                                token = DataToken.GetTokenFromMemory(pToken);

                                if (token == null)
                                {
                                    // token not pulled from memory.
                                    isPulledFromMemory = false;

                                    token = DataToken.SelectToken(pToken);

                                    if (token != null)
                                        DataToken.GetTokens().Add(token.TokenUID, token);
                                }
                                else
                                {
                                    isPulledFromMemory = true;
                                }

                                Log.InfoFormat("[{0}] Token pulled from memory: {1}", this._RequestID, isPulledFromMemory);

                                if (token != null && token.IsValid)
                                {
                                    trxInfo.Token = token;
                                    trxInfo.MerchantID = token.MerchantID.ToString();

                                    if (isIDTechEncrypted && isPulledFromMemory && !string.IsNullOrEmpty(token.TrackData))
                                    {
                                        trxInfo.CardNumber = token.TrackData;

                                        Log.InfoFormat("[{0}] Using Track data from ID tech.", this._RequestID);
                                    }
                                    else
                                    {
                                        trxInfo.CardNumber = token.CardNumber;
                                    }

                                    trxInfo.CardExpDateMMYY = token.CardExpDate;
                                    trxInfo.CardCVV2 = token.CardCVV;
                                }
                                else
                                {
                                    Log.WarnFormat("[{0}] Token [{1}] not valid.", this._RequestID, pToken);

                                    // ERROR!!!!!!
                                    trxInfo.StatusName = "3";
                                }
                            }

                        }

                        #region " set schedule date here "

                        Schedule schedule = new Schedule();

                        schedule.StartDate = this.GetWHDate("StartDate");

                        schedule.EndDate = this.GetWHDate("EndDate");

                        schedule.OccurenceOption = (OccurenceOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["OccurenceOption"]), 0, 2);

                        // 02/07/2011: MontlyOption is mis-spelled -> should be MonthlyOption
                        //             to be compatible the webhost will accept both as parameters
                        schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MontlyOption"]), 0, 2);

                        if (schedule.MontlyOption == MontlyOptions.None)
                            schedule.MontlyOption = (MontlyOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthlyOption"]), 0, 2);


                        schedule.WeekOption = (WeekOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekOption"]), 0, 5);
                        schedule.WeekdayOption = (WeekdayOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["WeekdayOption"]), 0, 7);
                        schedule.MonthOfYearOption = (MonthOfYearOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["MonthOfYearOption"]), 0, 12);
                        schedule.DayOfMonthOption = (DayOfMonthOptions)Schedule.IntSafe(WebHostFacade.GetStringValue(request["DayOfMonthOption"]), 0, 31);


                        // on default, enable the schedule to TRUE if nothing is passed in.
                        schedule.IsEnabled = CommonUtility.Util.if_b(request["IsEnabled"], true);

                        #endregion

                        trxInfo.Schedule = schedule;

                        trxInfo.BillToMerchantID = CommonUtility.Util.if_i(request["BillToMerchantID"], 0);
                        trxInfo.BillToMerchantKey = CommonUtility.Util.if_s(request["BillToMerchantKey"]);

                        // used for AddCustomerCCCharge. default is false.
                        trxInfo.PerformAuth = CommonUtility.Util.if_b(request["PerformAuth"], false);


                        trxInfo.AllowAccountUpdater = CommonUtility.Util.if_b(request["AllowAccountUpdater"], false);

                        trxInfo.EncodeResponse = CommonUtility.Util.if_b(request["EncodeResponse"], false);

                        bool isRecurring = CommonUtility.Util.if_b(request["IsRecurring"], false);
                        Log.InfoFormat("[{0}] IsRecurring: {1}", this._RequestID, isRecurring);

                        //Use recurring indictor only for Plexus for now.
                        if (String.Equals(trxInfo.MerchantID, ConfigurationManager.AppSettings["PlexusTsysMerchantID"]) && isRecurring)
                        {
                            trxInfo.IsRecurring = true;
                        }
                        else
                        {
                            trxInfo.IsRecurring = false;
                        }
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Invalid Credit Card transaction type.", this._RequestID);
                    }
                }
                else
                {
                    Log.ErrorFormat("[{0}] Credit Card Request is null. How?", this._RequestID);
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.ParseRequest: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                trxInfo.StatusName = "86";  // Error Parsing Parameters                
            }

            return trxInfo;
        }

        #endregion

        private CreditCardTransaction ModifyforMIDMigration(CreditCardTransaction trxInfo)
        {
            bool Overwritevalues = true;
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();


            //This is for Backward compatability.
            switch (trxInfo.TransTypeID)
            {
                case TransTypeID.CCReturn:
                case TransTypeID.CCVoid:
                case TransTypeID.GetCCTransaction:
                case TransTypeID.CCAdjust:

                    CreditCardTransaction transvalidate = facade.GetCCTransaction(trxInfo);
                    //Check if the Transaction is from the Original ZID in that case we should not over write the values
                    if (transvalidate.TransID > 0)
                    {
                        //We found the transaction on the old ZID.
                        Overwritevalues = false;
                    }

                    break;
                case TransTypeID.CCRebill:

                    transvalidate = facade.GetCCTransaction(trxInfo);
                    //User is trying to rebill on a transaction which was from an old ZID.
                    if (transvalidate.TransID > 0)
                    {
                        //Go ahead and create a transaction on the old ZID, as the logic goes by OrigTransID.
                        //Update once the transacion is updated usin a boolean.
                        //It will break the reports and we need to take care of those.
                        Overwritevalues = false;
                    }
                    break;

                default:

                    Overwritevalues = true;

                    break;

            }


            //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
            this.CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.OriginalZID.Equals(trxInfo.MerchantID) && mm.OriginalMerchantKey.ToUpper().Equals(trxInfo.MerchantKey.ToUpper())).FirstOrDefault();
            if (CurrentMID != null && Overwritevalues)
            {
                trxInfo.MerchantKey = CurrentMID.ModifiedMerchantKey;
                trxInfo.MerchantID = CurrentMID.ModifiedZID;
            }

            return trxInfo;
        }

        /// <summary>
        /// PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI
        /// 03/01/2019 
        /// Fady Massoud 
        /// Only Nashville
        /// </summary>
        public ResponseCC UpdateNashvilleResponse(ResponseCC response)
        {
            if (response.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Nashville)
            {
                // If HostMessage Still Empty From Host , Last try to Assign it to our internal Response Message value 
                response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? response.ResponseMessage : response.HostMessage;

                if (!String.IsNullOrEmpty(response.HostMessage))
                {
                    if (response.HostMessage.Contains('-'))
                    {
                        string[] hostmessage = response.HostMessage.Split('-');
                        response.ProcessorResponseCode = hostmessage[0];
                        response.ProcessorResponseMessage = hostmessage[1];
                    }
                    else
                    {
                        response.ProcessorResponseCode = response.ResponseCode;
                        response.ProcessorResponseMessage = response.HostMessage;
                    }
                }
                else
                {
                    response.ProcessorResponseCode = "9999";  //New unique code placeholder just in case if Processor response and our response code is empty
                    response.ProcessorResponseMessage = "No message available";
                }
            }
            return response;
        }

        public override string ExecuteTransaction(Transaction request)
        {
            ResponseCC response = null;
            string responseStr = string.Empty;
            string TransID = string.Empty;
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            try
            {
                Log.InfoFormat("[{0}] Serializing credit card request......", this._RequestID);



                CreditCardTransaction trxInfo = (CreditCardTransaction)request;
                trxInfo.LogRequestID = this._RequestID;

                //Modify the ZID and Key for different scenarios.
                trxInfo = ModifyforMIDMigration(trxInfo);

                trxInfo.SourceApp = "WH";


                Log.InfoFormat("[{0}] Executing {1}......", this._RequestID, trxInfo.TransTypeID);

                switch (trxInfo.Partner)
                {
                    case "MA":
                    case "MA_NOCVV":
                        trxInfo.SourceApp = "WH_" + trxInfo.Partner;
                        break;
                }

                switch (trxInfo.TransTypeID)
                {
                    case TransTypeID.CCCharge:
                        trxInfo.SourceApp = "WH_CCHARGE";
                        response = facade.AddTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        TransID = response.TransactionID;
                        responseStr = response.ToString();
                        break;
                    case TransTypeID.AddCustomerCCCharge:
                        trxInfo.SourceApp = "WH_ADDCUSTOMERCCCHARGE";
                        trxInfo.EntryMode = Constants.ENTRYMODE_MANUAL;

                        //Code added by Jesus Godinez - DM-1091
                        if(string.IsNullOrEmpty(trxInfo.InitiatedBy))
                            trxInfo.InitiatedBy = Constants.SC_INITIATEDBY_CUSTOMER;

                        if(string.IsNullOrEmpty(trxInfo.ScheduleIndicator))
                            trxInfo.ScheduleIndicator = Constants.SC_SCHEDULEDTRANSINDICATOR_UNSCHEDULED;

                        trxInfo.StoredCredentialsIndicator = Constants.SC_STOREDCREDENTIALINDICATOR_STORED;
                        trxInfo.InitialTransactionID = string.Empty;
                        trxInfo.ValidateStoredCredential = true;
                        //End code added

                        // when calling AddCustomerCCharge, we default to charge. if auth is specified, then we set to auth. 
                        if (trxInfo.PerformAuth)
                        {
                            response = facade.AddCustomerTransaction(trxInfo, TransTypeID.CCAuthorize);
                        }
                        else
                        {
                            response = facade.AddCustomerTransaction(trxInfo);
                        }

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        //Ani: DM-5793 Added null check
                        response.AuthPlatformUID =(trxInfo.Merchant != null && !string.IsNullOrEmpty(trxInfo.Merchant.AuthPlatformUID)) ? trxInfo.Merchant.AuthPlatformUID.ToUpper(): string.Empty;
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = response.ToString();
                        TransID = response.TransactionID;

                        break;

                    case TransTypeID.CCChargeRecurring:
                        response = facade.AddRecurringTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = this.BuildRecurringResponse(response);
                        TransID = response.TransactionID;
                        break;

                    case TransTypeID.CCChargeRecurringUpdate:

                        // if its an update, pull the original recurring transaction, an then just modify accordingly.

                        // look at how updatecustomer works.

                        response = facade.UpdateRecurringTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = this.BuildRecurringResponse(response);
                        TransID = response.TransactionID;
                        break;

                    case TransTypeID.GetCCTransaction:

                        trxInfo = facade.GetCCTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        //response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        //response.HostMessage = String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg;
                        //response = UpdateNashvilleResponse(response);

                        responseStr = trxInfo.TransactionResponse.GetTransactionResponse();
                        TransID = trxInfo.TransactionResponse.TransactionID;
                        break;
                    case TransTypeID.GetMerchantProfile:
                        facade.GetMerchantProfile(trxInfo);

                        StringBuilder sb = new StringBuilder();

                        if (trxInfo.TransactionResponse.StatusID == Constants.RESULT_SUCCESS)
                        {
                            sb.Append("StatusID=0");
                            sb.Append("&MerchantDBAName=" + trxInfo.Merchant.BusinessDBAName);
                            sb.Append("&MerchantAddress=" + trxInfo.Merchant.BusinessAddress);
                            sb.Append("&MerchantZipCode=" + trxInfo.Merchant.BusinessZip);
                            sb.Append("&MerchantCity=" + trxInfo.Merchant.BusinessCity);
                            sb.Append("&MerchantState=" + trxInfo.Merchant.BusinessState);
                            sb.Append("&MerchantPhoneNumber=" + trxInfo.Merchant.BusinessDBAPhone);
                        }
                        else
                        {
                            sb.Append("StatusID=18");
                            sb.Append("&MerchantDBAName=");
                            sb.Append("&MerchantAddress=");
                            sb.Append("&MerchantZipCode=");
                            sb.Append("&MerchantCity=");
                            sb.Append("&MerchantState=");
                            sb.Append("&MerchantPhoneNumber=");

                        }

                        TransID = trxInfo.TransID.ToString();
                        responseStr = sb.ToString();
                        break;

                    case TransTypeID.CCVoid:
                        response = facade.VoidCaptureTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = response.ToString();
                        TransID = response.TransactionID;
                        break;

                    case TransTypeID.CCCloseBatch:

                        if (facade.CloseBatch(trxInfo))
                        {
                            trxInfo.TransactionResponse = new ResponseCC();
                            trxInfo.TransactionResponse.StatusID = Constant.RESULT_SUCCESS;
                            trxInfo.TransactionResponse.ResponseMessage = "APPROVED";
                        }
                        TransID = trxInfo.TransactionResponse.TransactionID;
                        responseStr = trxInfo.TransactionResponse.ToString();
                        break;

                    case TransTypeID.CCAdjust:
                        response = facade.AdjustTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = response.ToString();
                        TransID = response.TransactionID;
                        break;

                    case TransTypeID.CCRelease:

                        //log auth for cc release
                        bool authenticated = UserFacade.AuthenticateMerchant(trxInfo.MerchantID, trxInfo.MerchantKey, "CCRELEASE", trxInfo.MerchantIP);

                        CreditCardTransaction trans = facade.GetCCTransaction(trxInfo.MerchantID, trxInfo.TransID);
                        trxInfo.TransactionResponse = new ResponseCC();

                        if (trans != null)
                        {
                            trans.ReleasedBy = CommonUtility.Util.if_i(trxInfo.ReleasedBy, 0);

                            if (facade.ReleaseTransaction(trans))
                            {
                                trxInfo.TransactionResponse.StatusID = Constant.RESULT_SUCCESS;
                                trxInfo.TransactionResponse.ResponseMessage = "APPROVED";
                            }
                            else
                            {
                                //release failed
                                trxInfo.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                trxInfo.TransactionResponse.ResponseMessage = "TRANSACTION RELEASE FAILED";
                            }
                        }
                        else
                        {
                            //trans does not exist
                            trxInfo.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                            trxInfo.TransactionResponse.ResponseMessage = "TRANSACTION NOT FOUND";
                        }

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        try
                        {
                            //Only in CCRelease Merchant Object is always null, thats why had to have extra work around to do
                            if (trxInfo.Merchant == null)
                            {
                                trxInfo.Merchant = new MerchantApp();
                                trxInfo.Merchant = DataAccess.DataMerchantAppDao.GetMerchantApp(Int32.Parse(trxInfo.MerchantID), trxInfo.MerchantKey);
                            }
                            trxInfo.TransactionResponse.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        }
                        catch { }
                        trxInfo.TransactionResponse.HostMessage = String.IsNullOrEmpty(trxInfo.TransactionResponse.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : trxInfo.TransactionResponse.HostMessage;
                        trxInfo.TransactionResponse = UpdateNashvilleResponse(trxInfo.TransactionResponse);

                        responseStr = trxInfo.TransactionResponse.ToString();
                        TransID = trxInfo.TransactionResponse.TransactionID;

                        break;

                    case TransTypeID.CCRebill:

                        if (this.CurrentMID == null)
                            response = facade.AddTransaction(trxInfo);
                        else
                            response = facade.RebillMIDMigration(trxInfo, CurrentMID);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = response.ToString();
                        TransID = response.TransactionID;
                        break;
                    case TransTypeID.CCReturn:
                    case TransTypeID.CCCreditReversal:
                    case TransTypeID.CCReturnBlind:
                          response = facade.AddTransaction(trxInfo);

                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = response.ToString();
                        TransID = response.TransactionID;
                        break;
                    default:
                        response = facade.AddTransaction(trxInfo);

                        /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville                        
                        response.AuthPlatformUID = trxInfo.Merchant.AuthPlatformUID.ToUpper();
                        response.HostMessage = String.IsNullOrEmpty(response.HostMessage) ? (String.IsNullOrEmpty(trxInfo.HostMsg) ? trxInfo.TransactionResponse.HostMessage : trxInfo.HostMsg) : response.HostMessage;
                        response = UpdateNashvilleResponse(response);

                        responseStr = response.ToString();
                        TransID = response.TransactionID;
                        break;
                }

                Log.InfoFormat("[{0}] {1} response: {2}", this._RequestID, trxInfo.TransTypeID, response);

                //Abarua PXP-8038 Save Credit card request and Response to DB from Webhost
                try
                {
                    facade.UpdateTransactionRequestResponse(this._RequestID, TransID, responseStr);
                }
                catch (Exception)
                {

                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.ExecuteTransaction: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                response = new ResponseCC();
                responseStr = response.ToString();
                try
                {
                    facade.UpdateTransactionRequestResponse(this._RequestID, TransID, responseStr);
                }
                catch (Exception)
                {
                }
            }

            return responseStr;
        }

        private string BuildRecurringResponse(ResponseCC response)
        {
            string responseStr = string.Empty;

            StringBuilder sb = new StringBuilder();

            try
            {
                sb.Append("PostedDate=");
                sb.Append(response.PostedDate.ToString("MM/dd/yyyy HH:mm:ss"));
                sb.Append("&");

                sb.Append("StatusID=");
                sb.Append(response.StatusID.ToString());
                sb.Append("&");

                sb.Append("RecurID=");
                sb.Append(response.RecurID);
                sb.Append("&");

                sb.Append("ReferenceNumber=");
                sb.Append(response.ReferenceNumber);
                sb.Append("&");

                sb.Append("TransactionAmount=");
                sb.Append(String.Format("{0:F2}", response.TransactionAmount));
                sb.Append("&");

                sb.Append("ScheduleDescription=");
                sb.Append(response.ScheduleDescription);
                sb.Append("&");

                sb.Append("ScheduleDate=");
                sb.Append(response.ScheduleDate);
                sb.Append("&");

                sb.Append("ResponseMessage=");
                sb.Append(response.ResponseMessage);
                sb.Append("&");

                sb.Append("IsEnabled=");
                sb.Append(response.IsEnabled);
                sb.Append("&");
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.BuildRecurringResponse: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);

                sb.Append("PostedDate=");
                sb.Append(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));
                sb.Append("&");

                sb.Append("StatusID=5");
                sb.Append("ResponseMessage=System Error");
            }

            /// Fady Massoud  03/01/2019 PXP-8802 Add fields 'ProcessorResponseCode' and 'ProcessorResponseMessage' on response message being sent to NMI Only Nashville  
            if (response.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Nashville)
            {
                sb.AppendFormat("ProcessorResponseCode={0}&", (response.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(response.ProcessorResponseCode) : response.ProcessorResponseCode);
                sb.AppendFormat("ProcessorResponseMessage={0}&", (response.EncodeResponse) ? System.Web.HttpUtility.UrlEncode(response.ProcessorResponseMessage) : response.ProcessorResponseMessage);
            }

            return sb.ToString();
        }

        private string GetTokenFromIDTech(string encrypted, int merchantid)
        {

            string retToken = null;

            // when using IDTech Swiper, pass the encrypted data in here.
            string rawdata = encrypted;

            string cryptkey = ConfigurationManager.AppSettings["IDTechCryptKey"];

            try
            {
                Log.InfoFormat("[{0}] Decrypting ID Tech track data......", this._RequestID);

                CardInfo cInfo = null;

                if (merchantid == 0)
                {
                    Log.ErrorFormat("[{0}] No merchant ID provided for ID Tech decryption.", this._RequestID);
                    throw new Exception("when decrypting idtech swipers, you must supply a merchantid");
                }

                if (!string.IsNullOrEmpty(rawdata) && !string.IsNullOrEmpty(cryptkey))
                {
                    //try decrypting using TDES, if it fails an exception will be thrown and then we'll try AES. 
                    //if AES fails, then an exception will be thrown and decryption will fail
                    try
                    {
                        Log.InfoFormat("[{0}] Decrypting ID Tech track data using TDES......", this._RequestID);

                        cInfo = CardInfo.Parse(MagReader.MagReader.DecodeString(rawdata, cryptkey, MagEncryption.TDES));

                        Log.InfoFormat("[{0}] TDES decryption successful!", this._RequestID);
                    }
                    catch
                    {
                        Log.InfoFormat("[{0}] TDES decryption failed!", this._RequestID);
                        Log.InfoFormat("[{0}] Decrypting ID Tech track data using AES......", this._RequestID);

                        cInfo = CardInfo.Parse(MagReader.MagReader.DecodeString(rawdata, cryptkey, MagEncryption.AES));

                        Log.InfoFormat("[{0}] AES decryption successful!", this._RequestID);
                    }
                }

                if (cInfo == null)
                {
                    Log.ErrorFormat("[{0}] Tried to decrypt, but could not parse data", this._RequestID);
                    throw new Exception("tried to decrypt, but could not parse data");
                }

                Token t = new Token();

                string flipped_date = string.Format("{1}{0}", cInfo.ExpirationDate.Substring(0, 2), cInfo.ExpirationDate.Substring(2, 2));
                t.CardExpDate = flipped_date;
                //t.CardExpDate = cInfo.ExpirationDate;

                string clientIp = CommonUtility.WebUtil.GetClientIP(HttpContext.Current);

                t.CardNumber = cInfo.PAN;
                t.DateCreated = DateTime.Now;
                t.IPAddress = clientIp;
                t.MerchantID = merchantid;

                if (!string.IsNullOrEmpty(cInfo.Track2))
                {
                    t.TrackData = cInfo.Track2;
                }
                else if (!string.IsNullOrEmpty(cInfo.Track1))
                {
                    t.TrackData = cInfo.Track1;
                }

                if (t != null && !string.IsNullOrEmpty(t.CardNumber) && !string.IsNullOrEmpty(t.CardExpDate))
                {
                    Log.InfoFormat("[{0}] Creating token......", this._RequestID);

                    string result = TokenFacade.ExecuteTransaction(t);

                    if (result.Contains("&StatusID=0"))
                    {
                        retToken = t.TokenUID;

                        string maskedToken = retToken;

                        if (retToken.Length > 6)
                            maskedToken = retToken.Substring(retToken.Length - 6);

                        Log.InfoFormat("[{0}] Token ************{1} successfully created.", this._RequestID, maskedToken);
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Could not generate token from idtech decryption attempt", this._RequestID);
                        throw new Exception("Could not generate token from idtech decryption attempt");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.GetTokenFromIDTech: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);
            }

            return retToken;
        }

        private string GetTokenFromIDTech(string encrypted, int merchantid, HttpRequest request)
        {

            string retToken = null;

            // when using IDTech Swiper, pass the encrypted data in here.
            string rawdata = encrypted;

            string cryptkey = ConfigurationManager.AppSettings["IDTechCryptKey"];

            try
            {
                Log.InfoFormat("[{0}] Decrypting ID Tech track data......", this._RequestID);

                CardInfo cInfo = null;

                if (merchantid == 0)
                {
                    Log.ErrorFormat("[{0}] No merchant ID provided for ID Tech decryption.", this._RequestID);
                    throw new Exception("when decrypting idtech swipers, you must supply a merchantid");
                }

                if (!string.IsNullOrEmpty(rawdata) && !string.IsNullOrEmpty(cryptkey))
                {
                    //try decrypting using TDES, if it fails an exception will be thrown and then we'll try AES. 
                    //if AES fails, then an exception will be thrown and decryption will fail
                    try
                    {
                        Log.InfoFormat("[{0}] Decrypting ID Tech track data using TDES......", this._RequestID);

                        cInfo = CardInfo.Parse(MagReader.MagReader.DecodeString(rawdata, cryptkey, MagEncryption.TDES));

                        Log.InfoFormat("[{0}] TDES decryption successful!", this._RequestID);
                    }
                    catch
                    {
                        Log.InfoFormat("[{0}] TDES decryption failed!", this._RequestID);
                        Log.InfoFormat("[{0}] Decrypting ID Tech track data using AES......", this._RequestID);

                        cInfo = CardInfo.Parse(MagReader.MagReader.DecodeString(rawdata, cryptkey, MagEncryption.AES));

                        Log.InfoFormat("[{0}] AES decryption successful!", this._RequestID);
                    }
                }

                if (cInfo == null)
                {
                    Log.ErrorFormat("[{0}] Tried to decrypt, but could not parse data", this._RequestID);
                    throw new Exception("tried to decrypt, but could not parse data");
                }

                Token t = new Token();

                string flipped_date = string.Format("{1}{0}", cInfo.ExpirationDate.Substring(0, 2), cInfo.ExpirationDate.Substring(2, 2));
                t.CardExpDate = flipped_date;
                //t.CardExpDate = cInfo.ExpirationDate;

                string clientIp = CommonUtility.WebUtil.GetTrueClientIP(request);

                t.CardNumber = cInfo.PAN;
                t.DateCreated = DateTime.Now;
                t.IPAddress = clientIp;
                t.MerchantID = merchantid;

                if (!string.IsNullOrEmpty(cInfo.Track2))
                {
                    t.TrackData = cInfo.Track2;
                }
                else if (!string.IsNullOrEmpty(cInfo.Track1))
                {
                    t.TrackData = cInfo.Track1;
                }

                if (t != null && !string.IsNullOrEmpty(t.CardNumber) && !string.IsNullOrEmpty(t.CardExpDate))
                {
                    Log.InfoFormat("[{0}] Creating token......", this._RequestID);

                    string result = TokenFacade.ExecuteTransaction(t);

                    if (result.Contains("&StatusID=0"))
                    {
                        retToken = t.TokenUID;

                        string maskedToken = retToken;

                        if (retToken.Length > 6)
                            maskedToken = retToken.Substring(retToken.Length - 6);

                        Log.InfoFormat("[{0}] Token ************{1} successfully created.", this._RequestID, maskedToken);
                    }
                    else
                    {
                        Log.ErrorFormat("[{0}] Could not generate token from idtech decryption attempt", this._RequestID);
                        throw new Exception("Could not generate token from idtech decryption attempt");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} was thrown in WebHostCreditCard.GetTokenFromIDTech: {2}", this._RequestID, ex.GetType().Name, ex.Message);
                Log.ErrorFormat("[{0}] Stack Trace: {1}", this._RequestID, ex.StackTrace);
            }

            return retToken;
        }
    }
}
