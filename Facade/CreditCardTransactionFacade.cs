using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Configuration;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.FDR;
using PaymentXP.DataObjects;
using CommonUtility;
using Meritus.AccountUpdater;
using Meritus.AccountUpdater.Services;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Text.RegularExpressions;
using System.IO;
using PaymentXP.BusinessObjects.Logging;
using log4net;
using System.Net;
using System.Linq;
using PaymentXP.PCCS;
using System.Threading.Tasks;
using System.Web;

namespace PaymentXP.Facade
{
    public class CreditCardTransactionFacade
    {
        public CreditCardTransactionFacade()
        {
            try
            {
                // Fady Massoud 12/21/2017
                // PXP-3776 TLS1.2:  For All Authorization platforms make TCP enabled
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            {

            }
        }

        DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
        DataMerchantApp merchantdao = DataAccess.DataMerchantAppDao;
        public static ILog Log = log4net.LogManager.GetLogger("WH.CC");

        public enum FraudXPTransactionStatus
        {
            REVIEW = 0,
            VOID = 1,
            RELEASED = 2
        }

        public bool UpdateRecurringStatus(long TransID, bool IsEnbled)
        {
            return transactiondao.UpdateRecurringStatus(TransID, IsEnbled);
        }

        public DataSet GetCCBatches(Hashtable prms)
        {
            return transactiondao.GetCCBatches(prms);
        }

        public DataSet GetTransactionSummaryDS(Hashtable prms)
        {
            return transactiondao.GetTransactionSummaryDS(prms);
        }

        public DataSet GetTransactionSummaryDS_PayPal(Hashtable prms)
        {
            return transactiondao.GetTransactionSummaryDS_PayPal(prms);
        }

        public ResponseCC UpdateRecurringTransaction(CreditCardTransaction trans)
        {
            //This logic to derive MIT and MITsubsequent should be temporary and needs to change when stored credentials code is done
            //Added by Chandra for AN2202 changes 
            //if (trans.IsRecurring)
            //{
            //    if (!string.IsNullOrEmpty(trans.BillingMethod))
            //    {
            //        if (trans.BillingMethod.ToUpper().Equals("INITIAL_RECURRING"))
            //            trans.IsMIT = true;
            //        else if (trans.BillingMethod.ToUpper().Equals("RECURRING"))
            //            trans.IsMITSubsequent = true;
            //    }
            //}
            //end of code for AN2202 changes

            bool perform = this.ValidateMerchant(trans);

            if (perform)
                perform = trans.ValidateRequiredFields();

            if (perform)
            {
                trans = this.InitializeTransaction(trans);
            }

            if (perform)
                perform = trans.ParseCardInfo(trans.CardNumber); // Parse card number if track data exists

            if (perform)
                perform = trans.Validate();                      // Validate transaction

            //if (perform && trans.Merchant.PeformVelocityCheck)
            //    perform = true;                                  // TODO: Add Code      

            bool scheduleError = false;

            if (perform)
            {
                if (trans.Schedule.IsEnabled)
                {
                    perform = trans.Schedule.SetSchedulePayment();
                    scheduleError = !perform;
                }
            }

            // for recurring we just need to add to TransDB..RecurringPayments table.
            if (perform)
            {
                perform = transactiondao.UpdateRecurringTransaction(trans);

                if (perform)
                {

                    DataUser data = DataAccess.DataUserDao;
                    try
                    {
                        string differences = trans.GetChangedValues();

                        if (!string.IsNullOrEmpty(differences))
                        {
                            data.InsertChangeLog(trans.Merchant.BusinessDBAName, trans.UserUpdated, null, Convert.ToInt32(trans.RecurID), "RecurringCC", differences, Constants.PORTAL_PAYMENTXP);
                        }
                    }
                    catch { }
                }


            }

            // set response parameters.
            if (perform)
            {
                trans.TransactionResponse.StatusID = Constant.RESULT_SUCCESS;
                trans.TransactionResponse.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                trans.TransactionResponse.ScheduleDescription = "Start Date: " + trans.Schedule.StartDate + " - " + trans.Schedule.ScheduleDescription;
            }
            else
            {
                if (scheduleError)
                {
                    trans.TransactionResponse.StatusID = trans.Schedule.StatusID;
                    trans.TransactionResponse.ResponseMessage = trans.Schedule.Message;
                }
            }

            trans.TransactionResponse.IsEnabled = (trans.Schedule != null && trans.Schedule.IsEnabled) ? "1" : "0";
            trans.TransactionResponse.ScheduleDate = trans.Schedule.ScheduleDate;

            return trans.TransactionResponse;
        }

        public ResponseCC AddRecurringTransaction(CreditCardTransaction trans)
        {
            bool perform = this.ValidateMerchant(trans);

            if (perform)
                perform = trans.ValidateRequiredFields();

            if (perform)
                trans = this.InitializeTransaction(trans);

            if (perform)
                perform = trans.ParseCardInfo(trans.CardNumber); // Parse card number if track data exists

            if (perform)
                perform = trans.Validate();                      // Validate transaction

            //if (perform && trans.Merchant.PeformVelocityCheck)
            //    perform = true;                                  // TODO: Add Code    

            bool scheduleError = false;

            if (perform)
            {
                perform = trans.Schedule.SetSchedulePayment();
                scheduleError = !perform;
            }
            
            //Chandra: PXP-15890
            if (perform)
                perform = trans.IsValidCardType();

            // for recurring we just need to add to TransDB..RecurringPayments table.
            if (perform)
                perform = transactiondao.AddRecurringTransaction(trans);

            // set response parameters.
            if (perform)
            {
                trans.TransactionResponse.StatusID = Constant.RESULT_SUCCESS;
                trans.TransactionResponse.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                trans.TransactionResponse.ScheduleDescription = "Start Date: " + trans.Schedule.StartDate + " - " + trans.Schedule.ScheduleDescription;
            }
            else
            {
                if (scheduleError)
                {
                    trans.TransactionResponse.StatusID = trans.Schedule.StatusID;
                    trans.TransactionResponse.ResponseMessage = trans.Schedule.Message;
                }
            }

            trans.TransactionResponse.IsEnabled = (trans.Schedule != null && trans.Schedule.IsEnabled) ? "1" : "0";
            trans.TransactionResponse.ScheduleDate = trans.Schedule.ScheduleDate;

            return trans.TransactionResponse;
        }

        public ResponseCC UpdateRecurringStatus(long MerchantID, string MerchantKey, int RecurID, bool IsEnabled)
        {
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
            response.ResponseMessage = Constant.RESULTMSG_INVALID_INPUT_DATA;

            bool perform = this.ValidateMerchant(MerchantID, MerchantKey);

            if (perform)
                perform = transactiondao.UpdateRecurringStatus(MerchantID, RecurID, IsEnabled);

            if (perform)
            {
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                response.RecurID = RecurID.ToString();

                response.PostedDate = DateTime.Now;
            }

            return response;
        }

        public ResponseCC AddCustomerTransaction(CreditCardTransaction trans)
        {
            return AddCustomerTransaction(trans, TransTypeID.CCCharge);
        }

        public ResponseCC AddCustomerTransaction(CreditCardTransaction trans, TransTypeID ttid)
        {
            Hashtable prms = new Hashtable();

            ResponseCC response = new ResponseCC();

            try
            {
                prms.Add("@MerchantID", trans.MerchantID);
                prms.Add("@CustomerID", trans.CustomerID);

                Customer cust = merchantdao.GetCustomer(prms);
                
                if (cust != null)
                {
                    trans.TransTypeID = ttid;
                    trans.CustomerName = cust.CustomerName;
                    trans.BillingFirstName = cust.BillingFirstName;
                    trans.BillingLastName = cust.BillingLastName;
                    trans.BillingAddress = cust.BillingAddress;
                    trans.BillingCity = cust.BillingCity;
                    trans.BillingZip = cust.BillingZip;
                    trans.BillingState = cust.BillingState;
                    trans.BillingCountry = cust.BillingCountry;
                    trans.BillingPhone = cust.BillingPhone;
                    trans.BillingEmail = cust.BillingEmail;
                    trans.ShippingFirstName = cust.ShippingFirstName;
                    trans.ShippingLastName = cust.ShippingLastName;
                    trans.ShippingAddress = cust.ShippingAddress;
                    trans.ShippingAddress2 = cust.ShippingAddress2;
                    trans.ShippingCity = cust.ShippingCity;
                    trans.ShippingState = cust.ShippingState;
                    trans.ShippingZip = cust.ShippingZip;
                    trans.ShipToCountryCode = cust.ShippingCountry;

                    trans.CardNumber = cust.CardNumber;
                    trans.CardExpDateMMYY = cust.CardExpDate;

                    trans.PayPalEmail = cust.PayPalEmail;
                    trans.PayPalBillingID = cust.PayPalBillingID;

                    //Code added by Jesus Godinez - DM-1091
                    MerchantApp defaultMerchant = merchantdao.GetMerchantApp(Convert.ToInt32(trans.MerchantID), trans.MerchantKey);
                    bool isDefaultMerchantNull = defaultMerchant == null ? true : false;

                    if(!isDefaultMerchantNull)
                    {
                        if (string.IsNullOrEmpty(trans.MarketSegment))
                        {
                            trans.Merchant = defaultMerchant;
                            trans.MarketSegment = this.GetMarketSegment(trans.Merchant.Classification);
                        }
                    }
                    //End code added

                    //if the merchant passes any BillToMerchantID or BillToMerchantKey value, assume they
                    //intend to use the bill to merchant feature. this protects the merchant in the event
                    //that they pass in the merchant id and forget to pass in the merchant key by failing
                    //the transaction. the old logic will let the transaction pass and bill to the original
                    //merchant id which would could create an unintended bug
                    if ((trans.BillToMerchantID > 0
                        || CommonUtility.Util.IsValidGuid(trans.BillToMerchantKey)
                        || !string.IsNullOrWhiteSpace(trans.BillToMerchantKey))
                        && !isDefaultMerchantNull)
                    {
                        MerchantApp ma = DataMerchantApp.GetInstance().GetMerchantApp(trans.BillToMerchantID, trans.BillToMerchantKey);

                        if (ma != null)
                        {
                            trans.MerchantUID = ma.MerchantAppUID;
                            trans.MerchantID = trans.BillToMerchantID.ToString();
                            trans.MerchantKey = trans.BillToMerchantKey;
                            trans.Merchant = ma;
                            trans.MarketSegment = this.GetMarketSegment(trans.Merchant.Classification);
                        }
                        else
                        {
                            response.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                            response.ResponseMessage = "INVALID BILL TO MERCHANT";

                            return response;
                        }
                    }

                    response = this.AddTransaction(trans);
                }
                else
                {
                    response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    response.ResponseCode = "505";
                    //Ani: DM-5793
                    response.ResponseMessage = Constants.RESULTMSG_CUSTOMER_DOES_NOT_EXIST;
                }
            }
            catch (Exception ex)
            {
                response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                response.ResponseCode = "505";
            }

            return response;
        }

        public bool ValidateMerchant(long MerchantID, string MerchantKey)
        {
            string merchantUID = string.Empty;

            bool perform = false;

            try
            {
                perform = merchantdao.ValidateMerchant(MerchantID.ToString(), MerchantKey, out merchantUID);
            }
            catch (Exception ex)
            {
                perform = false;
            }

            return perform;
        }

        public bool ValidateMerchant(CreditCardTransaction trans)
        {
            string merchantUID = string.Empty;
            bool perform = false;

            try
            {
                //perform = merchantdao.ValidateMerchant(trans.MerchantID, trans.MerchantKey, out merchantUID);

                trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
                perform = trans.Merchant != null;

                merchantdao.LogMerchantAuth(trans.MerchantID, trans.MerchantKey, trans.MerchantIP, trans.SourceApp, perform);

                if (perform)
                {
                    //trans.Merchant = merchantdao.GetMerchantApp(merchantUID);
                    //trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
                    trans.MerchantUID = trans.Merchant.MerchantAppUID;// merchantUID;
                    trans.TransactionResponse.URLPostback = trans.Merchant.URLPostback;

                    //Get approved websites
                    if (trans.Merchant.URLReferrerValidate || trans.Merchant.EnableWebsiteMonitoring)
                    {
                        Hashtable prms = new Hashtable();
                        prms.Add("@MerchantID", trans.MerchantID);
                        prms.Add("@Enabled", 1);
                        trans.Merchant.WebsiteURL = DataAccess.DataRiskDao.GetWebsiteURLCol(prms);
                    }

                    perform = true;


                    // if you're using paypal, YOU must send transactions on behalf of a merchant.
                    // if the merchant does not have a paypal email, we don't return an object. 
                    // we want it to error out. fyi, if you send a blank "subject", then it will
                    // perform the transaction on the master Meritus Paypal account, which we dont 
                    // want. 
                    if (CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID)
                        && trans.Merchant.GatewayAllowPayPal
                        && CommonUtility.Util.if_s(trans.Merchant.PayPalEmail) == "")
                    {
                        // has paypal transtype, paypal allowed, and no paypal email then we don't process!!
                        perform = false;
                        trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                        trans.TransactionResponse.ResponseMessage = "A valid PayPal account has not been associated with this merchant";
                    }

                    //added by: eluxa (2013/05/24) 
                    //populate the available card currencies for borgun merchants so that
                    //we can process foreign currencies supported by Borgun
                    if (trans.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Borgun
                        || trans.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass)
                    {
                        DataAccess.DataRiskDao.LoadAvailableCurrencies(trans.Merchant);

                        if (trans.Merchant.AvailableCardCurrencies.Count > 0)
                        {
                            trans.Currency = trans.Merchant.AvailableCardCurrencies[0].CurrencyNum;
                        }
                    }
                }
                else
                {
                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    trans.TransactionResponse.ResponseCode = "502";
                    trans.TransID = 0;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Equals("Error converting data type nvarchar to uniqueidentifier."))
                {
                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    trans.TransactionResponse.ResponseCode = "502";
                    trans.TransID = 0;
                }
                else
                {
                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    trans.TransactionResponse.ResponseCode = "505";
                    trans.TransID = 0;
                }
            }

            return perform;
        }

        public ResponseCC VoidCreditCheck(CreditCardTransaction trans)
        {

            bool perform = this.ValidateMerchant(trans);

            if (perform)
                trans = this.InitializeTransaction(trans);


            if (trans.OriginalTransID != 0)
            {

                if (trans.VoidCreditCheck())
                {
                    //0 = void
                    //1 = credit void not allow
                    //2 = Credit allow

                    //trans.TransactionResponse.StatusID = Constant.RESULT_SUCCESS;

                    if (trans.Action.IndexOf("V") != -1)
                    {
                        trans.TransactionResponse.ResponseMessage = "VOID ALLOW";
                        trans.TransactionResponse.StatusID = 0;
                        //trans.TransactionResponse.Status = "V";
                    }
                    else if (trans.TotalCreditAmount > 0 && trans.Action.IndexOf("C") != -1)
                    {
                        trans.TransactionResponse.ResponseMessage = "CREDIT ALLOW";
                        trans.TransactionResponse.StatusID = 2;
                        //trans.TransactionResponse.Status = "C";
                    }
                    else
                    {
                        trans.TransactionResponse.ResponseMessage = "VOID AND CREDIT NOT ALLOW";
                        trans.TransactionResponse.StatusID = 1;
                        //trans.TransactionResponse.Status = "";
                    }

                }
            }

            return trans.TransactionResponse;
        }

        public ResponseCC IsSettleCheck(CreditCardTransaction trans)
        {
            bool perform = this.ValidateMerchant(trans);

            if (perform)
                trans = this.InitializeTransaction(trans);


            if (trans.OriginalTransID != 0)
            {

                if (trans.IsSettleCheck())
                {
                    trans.TransactionResponse.StatusID = Constant.RESULT_SUCCESS; //is settled
                    trans.TransactionResponse.ResponseMessage = "TRANSACTION HAS SETTLED";
                }
                else
                {
                    trans.TransactionResponse.StatusID = 1; //not settled
                    trans.TransactionResponse.ResponseMessage = "TRANSACTION HAS NOT SETTLED";
                }
            }

            return trans.TransactionResponse;
        }

        public string GetReceiptMerchant(MerchantApp app, CreditCardTransaction tran)
        {
            StringBuilder sb = new StringBuilder();

            try
            {
                string cardtype = string.Empty;
                switch (Convert.ToInt32(tran.CardType).ToString())
                {
                    case "306":
                        cardtype = "VISA";
                        break;
                    case "305":
                        cardtype = "MASTERCARD";
                        break;
                    case "310":
                        cardtype = "DINERS";
                        break;
                    case "307":
                        cardtype = "AMEX";
                        break;
                    case "309":
                        cardtype = "JCB";
                        break;
                    case "302":
                        cardtype = "DISCOVER";
                        break;
                }

                sb.Append(@"<div style=""font-family: 'Century Gothic'; font-size: 10pt;"">");
                sb.Append(@"<div style=""font-family:'Century Gothic';font-size:12px;""><b>Credit Card Receipt</b><br><br><b>");
                sb.Append(app.BusinessDBAName + "</b><br>");
                sb.Append(app.BusinessAddress + "<br>");
                sb.Append(app.BusinessAddressLine2 + "<br>");
                sb.Append(app.BusinessCity + ", " + app.BusinessState + " " + app.BusinessZip + "<br>");
                sb.Append(app.CustomerServicePhone + "<br><br>");

                sb.Append("Transaction Type: " + tran.TransTypeName + "<br>");
                sb.Append("Posted Date:      " + tran.PostedDate.ToString("MM/dd/yyyy hh:mm:ss tt") + "<br>");
                sb.Append("Trans ID:         " + tran.TransID.ToString() + "<br>");
                if (tran.UserCreated.Length > 0)
                {
                    string[] s = tran.UserCreated.Split(new char[] { '@' });
                    sb.Append("User:             " + s[0] + "<br>");
                }
                sb.Append("Card Number:      " + "********" + CommonFunctions.Right(tran.CardNumberMask, 4) + "<br>");
                sb.Append("Customer Name:    " + tran.CustomerName + "<br>");
                sb.Append("Amount:           " + tran.Amount.ToString("c") + "<br>");
                sb.Append("Reference Number: " + tran.ReferenceNumber + "<br>");
                sb.Append("CardType:         " + cardtype + "<br>");
                sb.Append("AuthCode:         " + tran.AuthCode + "<br>");
                sb.Append("Status:           " + tran.StatusName.ToUpper() + "<br>");
                sb.Append("Response Message: " + tran.ResponseMsg.ToUpper() + "<br>");
                sb.Append("AVS Response:     " + tran.ResponseAVSDesc + "<br>");
                sb.Append("CVV2 Response:    " + tran.ResponseCVV2Desc + "<br><br>");
                sb.Append("PO Number:    " + tran.PurchaseCode + "<br><br>");

                sb.Append("<b>Billing Address:</b>  <br>");
                sb.Append(tran.BillingAddress + "<br>");

                if (!string.IsNullOrEmpty(tran.BillingZip))
                    sb.Append(tran.BillingCity + ", " + tran.BillingState + " " + tran.BillingZip);

                sb.Append("<b>Shipping Address:</b>  <br>");
                sb.Append(tran.ShippingAddress + "<br>");
                if (!string.IsNullOrEmpty(tran.ShippingZip))
                    sb.Append(tran.ShippingCity + ", " + tran.ShippingState + " " + tran.ShippingZip);

                sb.Append("<br><br>Signature:<br><br>");
                sb.Append("_____________________________________<br>");
                sb.Append("Thank You!</div>");
                sb.Append("</div>");

            }
            catch (Exception exc)
            {
            }

            return sb.ToString();

        }

        //public string GetReceiptCustomer(MerchantApp app, CreditCardTransaction creditCardTransaction, ReceiptConfiguration receiptConfiguration)
        //{
        //    try
        //    {
        //        string cardtype = string.Empty;
        //        string user = string.Empty;
        //        switch (Convert.ToInt32(creditCardTransaction.CardType).ToString())
        //        {
        //            case "306":
        //                cardtype = "VISA";
        //                break;
        //            case "305":
        //                cardtype = "MASTERCARD";
        //                break;
        //            case "310":
        //                cardtype = "DINERS";
        //                break;
        //            case "307":
        //                cardtype = "AMEX";
        //                break;
        //            case "309":
        //                cardtype = "JCB";
        //                break;
        //            case "302":
        //                cardtype = "DISCOVER";
        //                break;
        //        }

        //        if (!string.IsNullOrEmpty(creditCardTransaction.UserCreated))
        //        {
        //            string[] s = creditCardTransaction.UserCreated.Split(new char[] { '@' });
        //            user = string.Concat("<div>User: ", s[0], "</div>");
        //        }

        //        MPSEmailTemplate Template = DataMPSEmailTemplate.Instance.GetTemplate("CCReceiptTemplate_V4");

        //        //swop out {x} placeholders
        //        string html = string.Format(Template.Content,
        //                            app.BusinessDBAName,
        //                            app.BusinessAddress,
        //                            string.Concat(app.BusinessCity, ", ", app.BusinessState, " ", app.BusinessZip),
        //                            app.BusinessDBAPhone,
        //                            creditCardTransaction.TransTypeName,
        //                            creditCardTransaction.PostedDate.ToString("MM/dd/yyyy hh:mm:ss tt"),
        //                            creditCardTransaction.TransID.ToString(),
        //                            creditCardTransaction.CustomerName,
        //                            creditCardTransaction.Amount.ToString("c"),
        //                            creditCardTransaction.ReferenceNumber,
        //                            cardtype,
        //                            string.Concat("********", CommonFunctions.Right(creditCardTransaction.CardNumberMask, 4)),
        //                            creditCardTransaction.AuthCode,
        //                            creditCardTransaction.StatusName,
        //                            creditCardTransaction.PurchaseCode
        //                            );

        //        //swop out [$Variable$] placeholders (these are declared in Constants)
        //        html = ConstructEmail(app, html, receiptConfiguration, creditCardTransaction);

        //        return html;
        //    }
        //    catch (Exception)
        //    {
        //        //TODO: should implement logging
        //        return string.Empty;
        //    }
        //}

        private string GetFraudXPAlert(MerchantApp app, CreditCardTransaction creditCardTransaction, string responseCode, FraudXPTransactionStatus tranStatus, bool customerEmail)
        {
            try
            {
                string cardtype = this.GetCardType(creditCardTransaction.CardType);
                string plName = "Payment XP";
                string plAddress = "www.paymentxp.com";
                string plPhoneNumber = "888.851.7558";

                if (app.PrivateLabelUID.Trim().Length > 0)
                {
                    PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(app.PrivateLabelUID);

                    if (objPrivateLabel != null)
                    {
                        plName = objPrivateLabel.PLVTProductName;
                        plAddress = objPrivateLabel.VTURL;
                        plPhoneNumber = objPrivateLabel.PLPhone;
                    }
                }

                MPSEmailTemplate Template = null;
                string html = string.Empty;
                string title = string.Empty;
                string message = string.Empty;
                string status = string.Empty;

                if (customerEmail)
                {
                    Template = DataMPSEmailTemplate.Instance.GetTemplate("FraudXPCustomerAlert");

                    switch (tranStatus)
                    {
                        case FraudXPTransactionStatus.RELEASED:

                            status = "Released";
                            title = "Transaction Approved";
                            message = "Your transaction has been approved.";

                            break;

                        case FraudXPTransactionStatus.VOID:

                            status = "Void";
                            title = "Transaction Voided";
                            message = "Your transaction has been voided.";

                            break;

                        case FraudXPTransactionStatus.REVIEW:

                            status = "Review";
                            title = "Transaction in Review";
                            message = "Your transaction has been placed under review.";

                            break;
                    }

                    //swop out {x} placeholders
                    html = string.Format(Template.Content,
                                        app.BusinessDBAName,
                                        DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"),
                                        title,
                                        creditCardTransaction.TransTypeName,
                                        creditCardTransaction.PostedDate.ToString("MM/dd/yyyy hh:mm:ss tt"),
                                        creditCardTransaction.TransID.ToString(),
                                        creditCardTransaction.CustomerName,
                                        creditCardTransaction.Amount.ToString("c"),
                                        creditCardTransaction.ReferenceNumber,
                                        cardtype,
                                        string.Concat("********", CommonFunctions.Right(creditCardTransaction.CardNumberMask, 4)),
                                        creditCardTransaction.AuthCode,
                                        status,
                                        message
                                        );
                }
                else
                {
                    StringBuilder responseMsg = new StringBuilder();

                    DeclineCode dc;

                    //NOTE: only works with basic version of FXP. Need to tweak when implementing 
                    //advanced version of FXP
                    foreach (FXPRuleSet fxp in app.FXPRuleSets)
                    {
                        if (fxp.FilterHit && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(fxp.FXPRules[0].ResponseCode, out dc))
                            responseMsg.Append(dc.DeclineDescriptionGeneric).Append("<br/>");
                    }

                    switch (tranStatus)
                    {
                        case FraudXPTransactionStatus.RELEASED:

                            status = "Released";
                            title = "Transaction Released";
                            message = "has been released and approved";
                            Template = DataMPSEmailTemplate.Instance.GetTemplate("FraudXPAlertNoResponseMsg");

                            break;

                        case FraudXPTransactionStatus.VOID:

                            status = "Void";
                            title = "Transaction Voided";
                            message = "has been voided";
                            Template = DataMPSEmailTemplate.Instance.GetTemplate("FraudXPAlertNoResponseMsg");

                            break;

                        default: //transaction review

                            status = "Review";
                            title = "Transaction Under Review";
                            message = "has been placed under review";
                            Template = DataMPSEmailTemplate.Instance.GetTemplate("FraudXPAlertV2");

                            break;
                    }

                    //swop out {x} placeholders
                    html = string.Format(Template.Content,
                                        plName.Trim().Length == 0 ? "Payment XP" : plName,
                                        DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"),
                                        plAddress.Trim().Length == 0 ? "www.paymentxp.com" : plAddress,
                                        creditCardTransaction.TransTypeName,
                                        creditCardTransaction.PostedDate.ToString("MM/dd/yyyy hh:mm:ss tt"),
                                        creditCardTransaction.TransID.ToString(),
                                        creditCardTransaction.CustomerName,
                                        creditCardTransaction.Amount.ToString("c"),
                                        creditCardTransaction.ReferenceNumber,
                                        cardtype,
                                        string.Concat("********", CommonFunctions.Right(creditCardTransaction.CardNumberMask, 4)),
                                        creditCardTransaction.AuthCode,
                                        status,
                                        plPhoneNumber.Trim().Length == 0 ? "888.851.7558" : plPhoneNumber,
                                        responseMsg.ToString(),
                                        title,
                                        message
                                        );
                }

                //swop out [$Variable$] placeholders (these are declared in Constants)
                //string addressHtml = "<div style=\"margin-top: 20px; text-align: left; font-size:10.0pt;font-family:'Verdana','sans-serif';\"><b>{0}</b></div><div>{1}</div>";
                string addressHtml = "<div><b>{0}</b></div><div>{1}</div>";

                string billingAddress = CommonUtility.Formatting.FormatAddress(string.Empty,
                                                                            creditCardTransaction.BillingAddress,
                                                                            string.Empty,
                                                                            creditCardTransaction.BillingCity,
                                                                            creditCardTransaction.BillingState,
                                                                            creditCardTransaction.BillingZip,
                                                                            CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);

                html = html.Replace(Constants.EMAIL_BILLING_ADDRESS_VARIABLE, (billingAddress.Length > 0) ? String.Format(addressHtml, "BILLING ADDRESS", billingAddress) : string.Empty);


                //swop [$ShippingAddress$] if address exists
                string shippingAddress = CommonUtility.Formatting.FormatAddress(string.Empty,
                                                                                creditCardTransaction.ShippingAddress,
                                                                                string.Empty,
                                                                                creditCardTransaction.ShippingCity,
                                                                                creditCardTransaction.ShippingState,
                                                                                creditCardTransaction.ShippingZip,
                                                                                CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);

                html = html.Replace(Constants.EMAIL_SHIPPING_ADDRESS_VARIABLE, (shippingAddress.Length > 0) ? String.Format(addressHtml, "SHIPPING ADDRESS", shippingAddress) : string.Empty);

                return html;
            }
            catch (Exception)
            {
                //TODO: should implement logging
                return string.Empty;
            }
        }

        private string GetCardType(CardType cardType)
        {
            string cardtype = string.Empty;

            switch (Convert.ToInt32(cardType).ToString())
            {
                case "306":
                    cardtype = "VISA";
                    break;
                case "305":
                    cardtype = "MASTERCARD";
                    break;
                case "310":
                    cardtype = "DINERS";
                    break;
                case "307":
                    cardtype = "AMEX";
                    break;
                case "309":
                    cardtype = "JCB";
                    break;
                case "302":
                    cardtype = "DISCOVER";
                    break;
            }

            return cardtype;
        }

        private static string ConstructEmail(MerchantApp merchant, string content, ReceiptConfiguration receiptConfiguration, CreditCardTransaction creditCardTransaction)
        {
            string addressHtml = "<div style=\"margin-top: 20px; text-align: left; font-weight: bold;\">{0}</div><div>{1}</div>";

            //logo
            string path = String.Format("https://www.paymentxp.com/NotLoggedIn/frmLoadLogo.aspx?MerchantID={0}", merchant.ID);
            // string path = String.Format("http://mpsdev/staging/paymentxp/NotLoggedIn/frmLoadLogo.aspx?MerchantID={0}", merchant.ID);

            //swop [$Logo$] variable with the logo image
            content = content.Replace(Constants.EMAIL_LOGO_VARIABLE, String.Format("<img alt=\"logo\" src=\"{0}\" />", path)); //always do this even if we don't have receipt configuration (reason: if no logo, we serve a 1 pixel default gif)

            //swop [$Signature$] variable with actual signature image and signature line
            if (receiptConfiguration != null && receiptConfiguration.IncludeSignatureLine)
            {
                string signatureHtml = "<div><table style='width:240px; margin-left:0px; margin-top:40px;'><tr><td align='left' style=\"font-family: 'HelveticaNeue',Helvetica,Arial,sans-serif; color: #000000; font-size: 10pt;\">Signature</td></tr><tr><td style='border-bottom-width:1px;border-bottom-color:Black;border-bottom-style:solid;' align='left'>{0}</td></tr></table></div>";

                if (creditCardTransaction != null && creditCardTransaction.TransID > 0)
                {   //actual signature image
                    string signatureImagePath = String.Format("https://www.paymentxp.com/NotLoggedIn/frmSignature.aspx?TransID={0}", creditCardTransaction.TransID);

                    string img = String.Format("<img alt='signature' style='margin-top:4px;margin-bottom:4px;' src=\"{0}\" />", signatureImagePath);
                    content = content.Replace(Constants.EMAIL_SIGNATURE_VARIABLE, String.Format(signatureHtml, img));
                }
                else
                {   //blank signature line
                    content = content.Replace(Constants.EMAIL_SIGNATURE_VARIABLE, String.Format(signatureHtml, "&nbsp;"));
                }
            }
            else
            {
                content = content.Replace(Constants.EMAIL_SIGNATURE_VARIABLE, string.Empty); //just pull out variable
            }

            //swop [$Header$] variable with Header
            content = content.Replace(Constants.EMAIL_HEADER_VARIABLE, (receiptConfiguration != null) ? receiptConfiguration.EmailHeader : string.Empty);

            //swop [$Footer$] variable with Footer
            content = content.Replace(Constants.EMAIL_FOOTER_VARIABLE, (receiptConfiguration != null) ? receiptConfiguration.EmailFooter : string.Empty);

            //swop [$BillingAddress$] if address exists
            string billingAddress = CommonUtility.Formatting.FormatAddress(string.Empty,
                                                                            creditCardTransaction.BillingAddress,
                                                                            string.Empty,
                                                                            creditCardTransaction.BillingCity,
                                                                            creditCardTransaction.BillingState,
                                                                            creditCardTransaction.BillingZip,
                                                                            CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);

            content = content.Replace(Constants.EMAIL_BILLING_ADDRESS_VARIABLE, (billingAddress.Length > 0) ? String.Format(addressHtml, "Billing Address", billingAddress) : string.Empty);


            //swop [$ShippingAddress$] if address exists
            string shippingAddress = CommonUtility.Formatting.FormatAddress(string.Empty,
                                                                            creditCardTransaction.ShippingAddress,
                                                                            string.Empty,
                                                                            creditCardTransaction.ShippingCity,
                                                                            creditCardTransaction.ShippingState,
                                                                            creditCardTransaction.ShippingZip,
                                                                            CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);

            content = content.Replace(Constants.EMAIL_SHIPPING_ADDRESS_VARIABLE, (shippingAddress.Length > 0) ? String.Format(addressHtml, "Shipping Address", shippingAddress) : string.Empty);


            return content;
        }

        public static bool IsPayPalTransType(string ttid)
        {
            bool ret = false;
            if (!string.IsNullOrEmpty(ttid))
            {
                TransTypeID tt = (TransTypeID)Enum.Parse(typeof(TransTypeID), ttid);
                ret = CreditCardTransactionFacade.IsPayPalTransType(tt);
            }

            return ret;
        }

        public static bool IsPayPalTransType(TransTypeID ttid)
        {
            switch (ttid)
            {
                case TransTypeID.PayPalAuth:
                case TransTypeID.PayPalSale:
                case TransTypeID.PayPalVoid:
                case TransTypeID.PayPalCredit:
                case TransTypeID.PayPalRebill:
                case TransTypeID.PayPalCapture:
                case TransTypeID.PayPalOrder:
                case TransTypeID.PayPalGet:
                case TransTypeID.PayPalDo:
                    return true;
            }

            return false;
        }

        public ResponseCC AddTransaction(CreditCardTransaction trans)
        {
            //This logic to derive MIT and MITsubsequent should be temporary and needs to change when stored credentials code is done

            //if (!string.IsNullOrEmpty(trans.BillingMethod))
            //{
            //    if (trans.BillingMethod.ToUpper().Equals("INITIAL_RECURRING"))
            //        trans.IsMIT = true;
            //    else if (trans.BillingMethod.ToUpper().Equals("RECURRING"))
            //        trans.IsMITSubsequent = true;
            //}
            //end of code for AN2202 changes

            Log.InfoFormat("[{0}] Adding a transaction.......", trans.LogRequestID, trans.LogRequestID);
            //used for performing an auth reversal on the condition that a basic filter (AVS, CVV, duplicate trans) is set
            //to decline a transaction and fraud xp is turned off
            bool performAuthReversal = false;
            bool perform = this.ValidateMerchant(trans);
            Log.InfoFormat("[{0}] Validate merchant complete......", trans.LogRequestID);
            // Check for G2Validation Notification -                   
            G2PaymentTokenIDAlert(trans);
            Log.InfoFormat("[{0}] G2Validation Notification......", trans.LogRequestID);

            //DM-6032 Raul Vazquez: validate transaction amout limite volume
            if (perform)
            {
                perform = this.ValidateMonthlyLimit(trans);
            }

            if (perform)
            {
                string storeCredentialMsg = string.Empty;
                bool isStoredCredential = false;

                //DM-851 and DM-852 - Add Flag IsCOFEnabled
                if (trans.Merchant.IsCOFEnabled)
                {
                    validateStoreCredentialsIndicators(trans, ref perform, ref storeCredentialMsg, ref isStoredCredential); // Code added for PXP-10619
                    trans.IsStoredCredentialEnabled = isStoredCredential;

                    //Ani:Start: SC
                    //Recur_ID =182063 & CustomerID = 1
                    if (trans.IsStoredCredentialEnabled)
                    {
                        if (trans.InitiatedBy.ToUpper().Equals(Constants.SC_INITIATEDBY_MERCHANT))
                        {
                            if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_STORED))
                                trans.IsMIT = true;
                            else
                                trans.IsMITSubsequent = true;
                        }
                        if (trans.InitiatedBy.ToUpper().Equals(Constants.SC_INITIATEDBY_CUSTOMER))
                        {
                            if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_STORED))
                                trans.IsCIT = true;
                            else if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_USED))
                                trans.IsCITSubsequent = true;
                        }
                        // Need to revisit at re-certification after Sep. 2021
                        if (trans.ScheduleIndicator.ToUpper().Equals(Constants.SC_SCHEDULEDTRANSINDICATOR_UNSCHEDULED))
                        {
                            if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_USED) &&
                                trans.InitiatedBy.ToUpper().Equals(Constants.SC_INITIATEDBY_MERCHANT))
                            {
                                trans.IsUnscheduledSubsequent = true;
                            }
                            else
                                trans.IsUnscheduled = true;
                        }
                        else if (trans.ScheduleIndicator.ToUpper().Equals(Constants.SC_SCHEDULEDTRANSINDICATOR_SCHEDULED))
                            trans.IsScheduled = true;
                    }
                    //Ani: End : SC
                }

                Log.InfoFormat("[{0}] Validate required fields.....", trans.LogRequestID);
                perform = trans.ValidateRequiredFields(); //Gateway required fields


                if (!perform &&
                    (trans.TransTypeID == TransTypeID.CCRebill
                    || trans.TransTypeID == TransTypeID.CCSettle
                    || trans.TransTypeID == TransTypeID.CCReturn))
                {
                    return trans.TransactionResponse;
                }



                if (perform)
                {
                    trans = this.InitializeTransaction(trans);
                    Log.InfoFormat("[{0}] Initializing transaction complete......", trans.LogRequestID);

                    //Added for PXP-12931
                    //Merchant with Nashville frontend and transation using visa card then we have to save the VisaSicCode to database and use it for processing
                    if (trans.Merchant.AuthPlatformUID.ToUpper().Equals(AuthorizationPlatforms.Nashville.ToUpper()) && trans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        trans.VisaSicCode = trans.Merchant.VisaSicCode;
                    }

                    ////Ani:Start:VPR
                    //if (trans.TransTypeID.Equals(TransTypeID.CCReturn) || trans.TransTypeID.Equals(TransTypeID.CCCreditReversal) || trans.TransTypeID.Equals(TransTypeID.CCReturnBlind) &&
                    //    (trans.CardType.Equals(CardType.CT_306_VISA_04_16) || trans.CardType.Equals(CardType.CT_302_Discover_06_16) || trans.CardType.Equals(CardType.CT_305_MasterCard_05_16)
                    //    || trans.CardType.Equals(CardType.CT_315_MasterCard_07_16) || trans.CardType.Equals(CardType.CT_305_MasterCard_36_16)))
                    //{
                    //    trans.IsOnlineRefundAuth = true;
                    //}
                    ////Ani:End:VPR

                    if (trans.TransactionResponse.StatusID != Constant.RESULT_UNKNOWN)
                    {
                        perform = false;
                    }
                }
                // if BillToMerchant(ID/Key) is present, then we swap all merchant information
                if (perform && trans.TransTypeID == TransTypeID.CCCaptureOnly)
                {
                    //if the merchant passes any BillToMerchantID or BillToMerchantKey value, assume they
                    //intend to use the bill to merchant feature. this protects the merchant in the event
                    //that they pass in the merchant id and forget to pass in the merchant key by failing
                    //the transaction. the old logic will let the transaction pass and bill to the original
                    //merchant id which would could create an unintended bug
                    if (trans.BillToMerchantID > 0
                        || !string.IsNullOrWhiteSpace(trans.BillToMerchantKey)
                        || CommonUtility.Util.IsValidGuid(trans.BillToMerchantKey)
                        )
                    {
                        MerchantApp ma = DataMerchantApp.GetInstance().GetMerchantApp(trans.BillToMerchantID, trans.BillToMerchantKey);


                        if (ma != null)
                        {
                            trans.MerchantUID = ma.MerchantAppUID;
                            trans.MerchantID = trans.BillToMerchantID.ToString();
                            trans.MerchantKey = trans.BillToMerchantKey;
                            trans.Merchant = ma;
                        }
                        else
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                            trans.TransactionResponse.ResponseMessage = "INVALID BILL TO MERCHANT";
                            perform = false;
                        }
                        Log.InfoFormat("[{0}] Bill to Merchnat check is complete......", trans.LogRequestID);
                    }
                }


                //code changes by Chandra for PXP-10341
                //Code changes by Chandra for PXP-8650
                if (perform)
                {
                    //DM-4954 Credit and CreditReversals transactions are not being blocked
                    List<TransTypeID> transType = new List<TransTypeID>() { TransTypeID.CCCreditReversal, TransTypeID.CCReturn };
                    bool isTrue = false;

                    if (!transType.Contains(trans.TransTypeID))
                        isTrue = this.IsBlockedCardNumber(trans.CardNumber, trans.MerchantID);

                    if (isTrue)
                    {
                        trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                        trans.TransactionResponse.ResponseCode = "610";
                        trans.TransactionResponse.ResponseMessage = "CARD NUMBER IS BLOCKED.";

                        perform = false;
                    }
                }

                //NMI Validation.
                if (perform)
                {
                    if (trans.Merchant.IsNutraMerchant && perform && trans.SourceApp != "HP" && trans.SourceApp != "MHP")
                    {
                        //DM-2407 and DM-2408 Javier
                        Compliance CurrentCRM = WebHostFacade.CRMList.Where(crm => crm.CRMID == trans.Merchant.CRMID).FirstOrDefault();
                        string NMIPaysafeContinuitySecretKey = string.Empty;
                        if (CurrentCRM != null)
                        {
                            CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                            WebHostFacade.SecretKeys.TryGetValue(Constants.NMI_SECRET_KEY, out NMIPaysafeContinuitySecretKey);

                            if (CurrentCRM.EnableFlag)
                            {


                                //Check if Secret Key is present.
                                if (String.IsNullOrEmpty(trans.SecretKey))
                                {
                                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                    trans.TransactionResponse.ResponseCode = "901";
                                    trans.TransactionResponse.ResponseMessage = "GatewayKey is Required.";
                                    perform = false;
                                }

                                //Check if VendorID is present.
                                if (String.IsNullOrEmpty(trans.VendorID))
                                {
                                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                    trans.TransactionResponse.ResponseCode = "902";
                                    trans.TransactionResponse.ResponseMessage = "VendorID is Required.";
                                    perform = false;
                                }


                                //379D97C7-CD1D-4BA8-8A14-3FDF9A2BC889
                                //Check if the Secret Key Matches.
                                if (!String.Equals(NMIPaysafeContinuitySecretKey.ToUpper(), trans.SecretKey.ToUpper()))
                                {
                                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                    trans.TransactionResponse.ResponseCode = "903";
                                    trans.TransactionResponse.ResponseMessage = "GatewayKey Authentication Failed.";
                                    perform = false;
                                }

                                //Check if the ProviderName is present.
                                //Check if VendorID is present.
                                if (!String.Equals(trans.Merchant.NMIVendorUID.ToUpper(), trans.VendorID.ToUpper()))
                                {
                                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                    trans.TransactionResponse.ResponseCode = "904";
                                    trans.TransactionResponse.ResponseMessage = "VendorID does not match.";
                                    perform = false;
                                }

                                //Check if the NMI Token value is true for recurring transactions.
                                if (trans.IsRecurring && !trans.IsTokenUsed)
                                {
                                    trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                                    trans.TransactionResponse.ResponseCode = "906";
                                    trans.TransactionResponse.ResponseMessage = "NMI Token is invalid.";
                                    perform = false;
                                }

                            }
                        }
                    }
                }
                //start pccs validation
                if (perform)
                {
                    switch (trans.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_15_16:
                        case CardType.CT_305_MasterCard_36_16:
                            if (trans.PCCSEnabledCardTypes.Contains("MC"))
                            {
                                if (trans.Merchant.IsPCCSSwitch && Convert.ToBoolean(ConfigurationManager.AppSettings["EnablePCCSValidation"].ToString()) && trans.CRMBillingModel != null && trans.CRMBillingModel.ToUpper() == Constants.CRMBILLINGMODEL_FREETRIAL)
                                {
                                    //Validation for Trial Txn
                                    if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING))
                                    {
                                        perform = ValidatePCCSConsent(trans);
                                    }
                                    else if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))
                                    {
                                        if (!string.IsNullOrEmpty(trans.GatewayTrialTransID))
                                        {
                                            perform = ValidatePCCSConsent(trans);
                                        }
                                    }
                                    if (!perform)
                                    {
                                        trans.ConsentStatus = "ERROR";
                                        trans.ConsentStatusMessage = "MISSING FIELD(s)";
                                    }
                                }
                            }
                            break;
                        case CardType.CT_306_VISA_04_16:
                            if (trans.PCCSEnabledCardTypes.Contains("VI"))
                            {
                                if (trans.Merchant.IsPCCSSwitch && Convert.ToBoolean(ConfigurationManager.AppSettings["EnablePCCSValidation"].ToString()) && trans.CRMBillingModel != null && trans.CRMBillingModel.ToUpper() == Constants.CRMBILLINGMODEL_FREETRIAL)
                                {
                                    //Validation for Trial Txn
                                    if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING))
                                    {
                                        perform = ValidatePCCSConsent(trans);
                                    }
                                    else if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING) || trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))
                                    {
                                        if (!string.IsNullOrEmpty(trans.GatewayTrialTransID))
                                        {
                                            perform = ValidatePCCSConsent(trans);
                                        }
                                    }
                                    if (!perform)
                                    {
                                        trans.ConsentStatus = "ERROR";
                                        trans.ConsentStatusMessage = "MISSING FIELD(s)";
                                    }
                                }
                            }
                            break;
                    }
                }
                //end pccs validation
                if (perform)
                {
                    if (!string.IsNullOrWhiteSpace(trans.DynamicDescriptor))
                    {
                        if (!trans.Merchant.AllowDescriptorOverride)
                        {
                            // if the merchatn does NOT allow descriptor override, then peform this check.
                            // descriptor whitelist check!
                            perform = CreditCardTransactionFacade.ValidateDescriptor(trans.MerchantID, trans.DynamicDescriptor); //Validate the dynamic descriptor field
                        }
                        else
                        {
                            // check to make sure the merchant supplied descriptor follows proper formatting rules.
                            perform = IsValidDescriptor(trans.DynamicDescriptor, trans.Merchant);
                        }

                        if (!perform)
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                            trans.TransactionResponse.ResponseMessage = "INVALID DESCRIPTOR";
                        }
                    }

                    Log.InfoFormat("[{0}] Descriptor override check is complete......", trans.LogRequestID);
                }


                if (perform && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))
                    perform = trans.ParseCardInfo(trans.CardNumber); // Parse card number if track data exists

                //Ani:Start:VPR
                //06/15/2020 PXP-14123 Get Processor For ONline Refund Switch
                iProcessor processor = ProcessorFactory.GetProcessor(trans);
                if ((trans.TransTypeID.Equals(TransTypeID.CCReturn) || trans.TransTypeID.Equals(TransTypeID.CCCreditReversal) || trans.TransTypeID.Equals(TransTypeID.CCReturnBlind))
                    &&
                    (processor.GetType().Name.ToUpper().Equals(Constants.PROCESSOR_NASHVILLE)))
                {
                    switch (trans.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_15_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_306_VISA_04_16:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_310_Diners_03_14:
                            trans.IsOnlineRefundAuth = trans.Merchant.IsOnlineRefundEnabled;
                            break;                        
                        default:
                            trans.IsOnlineRefundAuth = false;
                            break;
                    }

                }
                //Ani:End:VPR

                //PreTransCheck
                if (perform)
                    perform = trans.Validate();  // Validate transaction
                Log.InfoFormat("[{0}] Validate transaction complete......", trans.LogRequestID);

                if (perform)
                {
                    //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
                    trans.Merchant = UpdateShippingInfotoApp(trans.Merchant);
                    //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end
                    perform = trans.ValidateTransRequiredFieldCheck(); //Required Fields
                }
                Log.InfoFormat("[{0}] Validate transaction required fields complete......", trans.LogRequestID);

                if (perform && trans.TransactionItems != null && trans.TransactionItems.Count > 0)
                    trans.HasItems = true;

                //before we insert the transaction into transdb we need to check if the merchant is AU-enabled
                //and is a on Compass. if he is then check to see if the card number they provided has been 
                //updated by account updater
                if (perform
                    && trans.Merchant.AccountUpdaterOn
                    && trans.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass)
                {
                    CardAccountService cas = new CardAccountService(new CardAccountRepository());
                    CardAccount updatedAccount = cas.GetUpdateCardAccount(trans.CardNumber);

                    if (updatedAccount != null)
                    {
                        trans.UpdateXPCardInfo(updatedAccount.UpdatedCardNumber, updatedAccount.UpdatedCardExp);
                    }
                }

                Log.InfoFormat("[{0}] Compass related checks are complete......", trans.LogRequestID);
                
                if (!perform)
                {
                    //Added by Chandra for PXP-12801
                    trans = this.InitializeTransaction(trans);
                    Log.InfoFormat("[{0}] Initializing transaction complete......", trans.LogRequestID);

                    transactiondao.AddTransaction(trans); //save transaction for research  
                    Log.InfoFormat("[{0}] Saving transaction for research complete......", trans.LogRequestID);
                }

                if (perform)
                    perform = transactiondao.AddTransaction(trans);  // Save transaction to database 
                Log.InfoFormat("[{0}] Transaction saved to DB......", trans.LogRequestID);

                if (trans.TransID != 0)
                {
                    transactiondao.AddTransactionDetails(trans);
                    if (trans.HasItems)
                        transactiondao.AddTransactionItems(trans.TransactionItems, trans.TransID);
                    Log.InfoFormat("[{0}] Transaction Items are saved......", trans.LogRequestID);
                }

                if (perform)
                {
                    Log.InfoFormat("[{0}] Determine if card if prepaid......", trans.LogRequestID);
                    //trans.IsPrepaidCard = transactiondao.PrepaidCardCheck(trans); //Determine if card if prepaid
                    trans.SetFXPResponse("IsPrepaidCard", trans.IsPrepaidCard);
                }

                if (perform && trans.Merchant.URLReferrerValidate)
                    perform = trans.URLReferrerValidateCheck(); //Source URL Check

                Log.InfoFormat("[{0}] Source URL Check, is complete......", trans.LogRequestID);

                if (perform && trans.Merchant.EnableWebsiteMonitoring)
                    perform = this.WebsiteMonitoringCheck(trans); //Content changed check

                if (perform)
                {
                    try
                    {
                        if (trans.Merchant.IsPCCSSwitch && trans.CRMBillingModel  != null && trans.CRMBillingModel.ToUpper() == Constants.CRMBILLINGMODEL_FREETRIAL)
                        {
                            Log.Info("Passed IsPCCSSwitch, Inside GET Method.");
                            switch (trans.CardType)
                            {
                                case CardType.CT_305_MasterCard_05_16:
                                case CardType.CT_305_MasterCard_15_16:
                                case CardType.CT_305_MasterCard_36_16:
                                    if (trans.PCCSEnabledCardTypes.Contains("MC"))
                                    {
                                        if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_REBILL)
                                            || trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING)
                                            || trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))
                                        {
                                            //Check against PCCS Consets if the request is there. Only then call PCCS otherwise bypass.
                                            //1. Call Sp to fetch the ConsetnID for GatewayTrialTransID of current transation.
                                            //2. If we get data Call PCCS.GET
                                            //3.

                                            transactiondao.GetPCCSConsentID(trans);

                                            if (trans.ConsentId != null)
                                            {
                                                IPCCSClient pccsClient = new PCCSClient();

                                                PaymentXP.PCCS.Models.PCCSResponseData pccsResponse = pccsClient.GetPCCS(trans.ConsentId, "WebHost", trans.PCCSConsentID);
                                                if (pccsResponse != null)
                                                {
                                                    if (pccsResponse.status != "CONFIRMED")
                                                    {
                                                        perform = false;
                                                        trans.TransactionResponse.ConsentId = trans.ConsentId;
                                                        trans.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                                        trans.TransactionResponse.ResponseCode = "919";
                                                        trans.TransactionResponse.ResponseMessage = " CONSENT NOT CONFIRMED FOR CONSENTID [ " + trans.ConsentId + " ] ";
                                                        trans.TransactionResponse.ConsentStatus = "ERROR";
                                                        trans.TransactionResponse.ConsentStatusMessage = "CONSENT NOT CONFIRMED FOR CONSENTID [ " + trans.ConsentId + " ]";
                                                    }
                                                    else
                                                    {
                                                        perform = true;
                                                        trans.TransactionResponse.ConsentId = trans.ConsentId;
                                                        trans.TransactionResponse.ConsentStatus = pccsResponse.status;
                                                        //trans.TransactionResponse.ConsentStatusMessage = pccsResponse.status;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case CardType.CT_306_VISA_04_16:
                                    if (trans.PCCSEnabledCardTypes.Contains("VI"))
                                    {
                                        if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_REBILL)
                                            || trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_RECURRING)
                                            || trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_FIRST_RECURRING))
                                        {
                                            //Check against PCCS Consets if the request is there. Only then call PCCS otherwise bypass.
                                            //1. Call Sp to fetch the ConsetnID for GatewayTrialTransID of current transation.
                                            //2. If we get data Call PCCS.GET
                                            //3.

                                            transactiondao.GetPCCSConsentID(trans);

                                            if (trans.ConsentId != null)
                                            {
                                                IPCCSClient pccsClient = new PCCSClient();

                                                PaymentXP.PCCS.Models.PCCSResponseData pccsResponse = pccsClient.GetPCCS(trans.ConsentId, "WebHost");
                                                if (pccsResponse != null)
                                                {
                                                    if (pccsResponse.status != "CONFIRMED")
                                                    {
                                                        perform = false;
                                                        trans.TransactionResponse.ConsentId = trans.ConsentId;
                                                        trans.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                                        trans.TransactionResponse.ResponseCode = "919";
                                                        trans.TransactionResponse.ResponseMessage = " CONSENT NOT CONFIRMED FOR CONSENTID [ " + trans.ConsentId + " ] ";
                                                        trans.TransactionResponse.ConsentStatus = "ERROR";
                                                        trans.TransactionResponse.ConsentStatusMessage = "CONSENT NOT CONFIRMED FOR CONSENTID [ " + trans.ConsentId + " ]";
                                                    }
                                                    else
                                                    {
                                                        perform = true;
                                                        trans.TransactionResponse.ConsentId = trans.ConsentId;
                                                        trans.TransactionResponse.ConsentStatus = pccsResponse.status;
                                                        //trans.TransactionResponse.ConsentStatusMessage = pccsResponse.status;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                // Chandra: PXP-15890
                if (perform)
                {
                    perform = trans.IsValidCardType();
                }

                //check for duplicate transactions that declined for last 5 times and when we try for 6th time the transaction should return with decline code 300
                if (trans.Merchant.TransRateLimiterOn)
                {
                    if (trans.Merchant.TransLimitFilters != null)
                    {
                         TransLimitFilters mfilter =  trans.Merchant.TransLimitFilters.Where(x => x.TransLimitFilterID == 1 && x.Enabled && x.MerchantFilterEnabled).FirstOrDefault();

                        if (mfilter != null)
                        {
                            bool istrue = CreditCardTransactionFacade.IsTransRateLimitDuplicatecheck(trans);

                            if (istrue)
                            {
                                trans.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                trans.TransactionResponse.ResponseCode = "310";
                                trans.TransactionResponse.ResponseMessage = "Transaction has already been declined five times previously (Excessive Declines)";

                                perform = false;
                            }
                        }
                    }
                }


                //Perform Authorization
                if (perform)
                {
                    Log.InfoFormat("[{0}] Call processor and execute transaction......", trans.LogRequestID);
                    if (trans.Merchant.GatewayModeUID.ToUpper() == Constants.GATEWAY_MODE_TEST
                            && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))
                    {
                        // return bogus response (test)
                        perform = trans.ProcessTestMode();
                        
                    }
                    else
                    {
                        perform = trans.Process(); // Call the processor and execute transaction

                    }
                    //if (perform)
                    //{
                    //    try
                    //    {
                    //        if (trans.Merchant.IsPCCSSwitch)
                    //        {
                    //            trans = GetTransWithMerchant(trans.TransID);
                    //            trans.AuthCode = "ABS12345";
                    //            switch (trans.CardType)
                    //            {
                    //                case CardType.CT_305_MasterCard_05_16:
                    //                case CardType.CT_305_MasterCard_15_16:
                    //                case CardType.CT_305_MasterCard_36_16:
                    //                    if (trans.BillingMethod.Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING))
                    //                    {
                    //                        IPCCSClient Client = new PCCSClient();
                    //                        Client.PostPCCS(trans, "WebHost Transaction");
                    //                    }
                    //                    break;
                    //                default:
                    //                    break;
                    //            }
                    //        }
                    //    }
                    //    catch (Exception)
                    //    {
                    //    }
                        
                      
                    //}
                }
                Log.InfoFormat("[{0}] Calling method Process completed......", trans.LogRequestID);

                Log.InfoFormat("[{0}] Assigning TransactionResponse.StatusID to bankApproved......", trans.LogRequestID);
                //bankApproved is used to indicate the trans was approved by the issuing bank and will
                //be helpful in indetifying if a transaction was declined by the bank or FXP
                bool bankApproved = trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS;
                Log.InfoFormat("[{0}] bankApproved: {1}......", trans.LogRequestID, bankApproved);

                Log.InfoFormat("[{0}] MapPlatformResponseCodes Start ", trans.LogRequestID);
                //eluxa 06/24/2013: map platform specific Decline, AVS, CVV2 response codes. we need to 
                //run this before running PostAuthCheck so that we can return the corresponding
                //generic code to the user               
                MapPlatformResponseCodes(trans);
                Log.InfoFormat("[{0}] Map platform response codes, complete......", trans.LogRequestID);

                FXPRuleSet whitelist = null;

                if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
                    whitelist = this.GetCardWhiteListConfiguration(trans);
                Log.InfoFormat("[{0}] Get card whitelisting configuaration......", trans.LogRequestID);

                //NOTE: this section will only work with the basic version of FXP
                //where a Rule Set has only One Rule. when implementing the advanced
                //version of FXP we definitely need to modify the code below
                if (trans.Merchant.FraudXPOn
                    && whitelist != null
                    && whitelist.Enabled
                    && whitelist.FXPRules[0].GlobalEnabled)
                {
                    Log.InfoFormat("[{0}] Before FraudXP stopWatch.Start()......", trans.LogRequestID);
                    Stopwatch stopWatch = new Stopwatch();
                    stopWatch.Start();

                    try
                    {
                        if (!string.IsNullOrEmpty(trans.CardNumber) && transactiondao.IsCardNumberBlocked(trans, "CardNumberWhiteList", true))
                        {
                            whitelist.FXPRules[0].FilterHit = true;
                            trans.CardWhiteListed = true;
                        }
                    }
                    finally
                    {
                        stopWatch.Stop();
                        whitelist.FXPRules[0].FilterDelay = stopWatch.ElapsedMilliseconds;
                        Log.InfoFormat("[{0}] After FraudXP stopWatch.STop() TimeElapsed in Millisec {1}......", trans.LogRequestID, stopWatch.ElapsedMilliseconds);
                    }
                    Log.InfoFormat("[{0}] Basic FraudXP is complete......", trans.LogRequestID);
                }

                Log.InfoFormat("[{0}] FraudXP Duplicate transaction check, start..... ", trans.LogRequestID);

                //run basic filter check if card is not white listed, we have an approval and no validation errors
                if (perform && trans.TransactionResponse.StatusID == 0 && !trans.CardWhiteListed)
                {
                    perform = trans.PostAuthCheck();

                    perform &= !this.IsDuplicateTransaction(trans);

                    //perform = false, means that we have a hit on a basic filter and statusid = 19 means we have
                    //the transaction response set to decline
                    if (!perform && trans.TransactionResponse.StatusID == 19)
                        performAuthReversal = true;
                    Log.InfoFormat("[{0}] FraudXP Duplicate transaction check, complete..... ", trans.LogRequestID);
                }



                //if (perform
                //    && trans.Merchant.FraudXPOn // only run if merchant has FXP enabled.
                //    && trans.TransactionResponse.StatusID == 0  // only run if transaction was a success
                //    )

                //keep running FXP rules even if the status is set to decline/review by the dup check and post auth check
                //only run fraud xp filters for authorizations and charges. other trans types (credit, capture, etc.) will 
                //not run through fxp
                Log.InfoFormat("[{0}] Advanced Fraudxp rules check start......", trans.LogRequestID);
                if (trans.Merchant.FraudXPOn
                   && (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge))
                {
                    //run advancd FXP filters if card is not whitelisted
                    if (!trans.CardWhiteListed)
                        ExecuteFXPRules(trans);

                    //insert transaction details here if we have responses from maxmind
                    if (trans.FXPResponse.ContainsKey("IPDistance"))
                    {
                        transactiondao.AddTransactionDetails(trans);
                    }

                    Log.InfoFormat("[{0}] Advanced Fraudxp rules check complete......", trans.LogRequestID);
                }



                //if this is a recurring sale transaction, add to recurringlog
                if (trans.RecurID > 0 && trans.TransID > 0 && trans.TransTypeID == TransTypeID.CCCharge)
                {
                    transactiondao.AddRecurringLogItem(trans);
                }


                DeclineCode dc;

                if (trans.TransactionResponse != null && trans.TransactionResponse.ResponseCode != "511"
                    && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(trans.TransactionResponse.ResponseCode, out dc))
                {
                    //trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, trans.TransactionResponse.ResponseMessage);
                    //eluxa: changed to descriptiongeneric because incorrect response message was being displayed in relation to response code as a result of FXP rules
                    //placing transactions in review or decline when the transaction is approved on the gateway side
                    if (dc.CodeGeneric.Equals("520") && (!string.IsNullOrWhiteSpace(storeCredentialMsg)))
                    {
                        string respMsg = dc.DeclineDescriptionGeneric + storeCredentialMsg;

                        trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, respMsg);
                        trans.TransactionResponse.ResponseCode = dc.CodeGeneric;
                        trans.TransactionResponse.ResponseMessage = respMsg;
                    }
                    else
                    {
                        trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, dc.DeclineDescriptionGeneric);
                        trans.TransactionResponse.ResponseCode = dc.CodeGeneric;
                        trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric;
                    }
                    //append account update message to response message if card account was automatically updated by AU
                    if (trans.UpdatedCardUsed)
                    {
                        trans.TransactionResponse.ResponseMessage += Environment.NewLine + "CARD ACCOUNT UPDATED BY UPDATE XP";
                        Log.InfoFormat("[{0}] CARD ACCOUNT UPDATED BY UPDATE XP rules, complete......", trans.LogRequestID);
                    }
                }


                if (trans.TransID > 0)
                {
                    if (trans.AllowAccountUpdater                                       // merchant wants this transaction to be updated by AU
                        && trans.Merchant != null                                       // trans has valid merchant object
                        && trans.Merchant.AccountUpdaterOn                              // merchant subscribes to AU
                        && trans.TransactionResponse.StatusID == 19                     // declined
                        && (trans.CardType == CardType.CT_306_VISA_04_16
                                || trans.CardType == CardType.CT_302_Discover_06_16
                                || trans.CardType == CardType.CT_305_MasterCard_05_16
                                || trans.CardType == CardType.CT_315_MasterCard_07_16)  // only visa,mc,discover
                        )
                    {
                        BatchRepository objBR = new BatchRepository();

                        if (objBR.InsertAUTransaction(trans.TransID) > 0)
                        {
                            trans.TransactionResponse.ResponseMessage += Environment.NewLine + "ALLOW UPDATE XP REQUEST SUBMITTED";
                        }
                        Log.InfoFormat("[{0}] ALLOW UPDATE XP REQUEST SUBMITTED rules, complete......", trans.LogRequestID);
                    }


                    // in some situations, we'll receive a responsecode from the remote server, but no accompanying response message.
                    // in this event, we pull a predefined repsonse message from our dictionary to substitute it.                                       
                    //trans.TransactionResponse.URLPostback = trans.Merchant.URLPostback;               

                    //	DM-5016 Save BIG-IP Cookie
                    if (HttpContext.Current != null)
                        PaymentXP.BusinessObjects.Logging.XPLogger.WebHostBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} transId {3}. BIGip cookie name: {4} : value: {5}",
                            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, trans.TransID.ToString(), CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
                    // Update response information
                    perform = transactiondao.UpdateTransactionResponse(trans);
                    Log.InfoFormat("[{0}] Update transaction response information, complete......", trans.LogRequestID);

                    //if the transaction was updated using update xp OR the merchant is using a token
                    //and the transaction was approved by the banks then go ahead and bill the merchant 
                    //for the transaction fee
                    if (trans.TransactionResponse.StatusID == 0)
                    {
                        BillUpdateXPTrans(trans);
                        Log.InfoFormat("[{0}] Bill UpdateXP transaction......", trans.LogRequestID);
                    }

                    //perform auth reversal if failed fraud checks or we received a bank approval and status id is set to 
                    //declined by fraud xp filters. we don't want to do an auth reversal if the status is set to review 
                    //because the merchant can release the transaction in PXP
                    if ((performAuthReversal || bankApproved) && trans.TransactionResponse.StatusID == 19)
                    {
                        switch (trans.Merchant.AuthPlatformUID.ToUpper()) // reverse transaction here
                        {
                            case AuthorizationPlatforms.Nashville:
                            case AuthorizationPlatforms.Omaha:
                            case AuthorizationPlatforms.Compass:

                                CreditCardTransaction transvoid = new CreditCardTransaction();

                                transvoid.TransTypeID = TransTypeID.CCVoid;
                                transvoid.MerchantID = trans.MerchantID;
                                transvoid.MerchantKey = trans.MerchantKey;
                                transvoid.TransID = trans.TransID;
                                transvoid.ReferenceNumber = trans.ReferenceNumber;
                                transvoid.SourceApp = trans.SourceApp;

                                try
                                {
                                    ResponseCC response = this.AuthReversalTransaction(transvoid);
                                }
                                catch { }

                                break;
                        }
                    }

                    //Return fields in response
                    trans.TransactionResponse.TransactionID = trans.TransID.ToString();
                    trans.TransactionResponse.CardNumber = DataLayer.Right("    " + trans.CardNumber, 4);
                    trans.TransactionResponse.CustomerName = trans.CustomerName;
                    trans.TransactionResponse.CustomerID = trans.CustomerID;
                    trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                    trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                    trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                    trans.TransactionResponse.BillingCity = trans.BillingCity;
                    trans.TransactionResponse.BillingState = trans.BillingState;
                    trans.TransactionResponse.BillingZip = trans.BillingZip;
                    trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                    trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                    trans.TransactionResponse.BillingFax = trans.BillingFax;
                    trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                    trans.TransactionResponse.ProductDesc = trans.ProductDesc;

                    trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                    trans.TransactionResponse.ShippingAddress = trans.ShippingAddress;
                    trans.TransactionResponse.ShippingAddress2 = trans.ShippingAddress2;
                    trans.TransactionResponse.ShippingCity = trans.ShippingCity;
                    trans.TransactionResponse.ShippingState = trans.ShippingState;
                    trans.TransactionResponse.ShippingZip = trans.ShippingZip;
                    trans.TransactionResponse.ShippingCountry = trans.ShippingCountry;

                    trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                    trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                    trans.TransactionResponse.CustomInfo3 = trans.CustomInfo3;
                    trans.TransactionResponse.CustomInfo4 = trans.CustomInfo4;
                    trans.TransactionResponse.CustomInfo5 = trans.CustomInfo5;
                    trans.TransactionResponse.CustomInfo6 = trans.CustomInfo6;
                    trans.TransactionResponse.CustomInfo7 = trans.CustomInfo7;
                    trans.TransactionResponse.CustomInfo8 = trans.CustomInfo8;
                    trans.TransactionResponse.CustomInfo9 = trans.CustomInfo9;
                    trans.TransactionResponse.CustomInfo10 = trans.CustomInfo10;
                    trans.TransactionResponse.CustomInfo11 = trans.CustomInfo11;
                    trans.TransactionResponse.CustomInfo12 = trans.CustomInfo12;
                    trans.TransactionResponse.CustomInfo13 = trans.CustomInfo13;
                    trans.TransactionResponse.CustomInfo14 = trans.CustomInfo14;
                    trans.TransactionResponse.CustomInfo15 = trans.CustomInfo15;
                    trans.TransactionResponse.CustomInfo16 = trans.CustomInfo16;
                    trans.TransactionResponse.CustomInfo17 = trans.CustomInfo17;
                    trans.TransactionResponse.CustomInfo18 = trans.CustomInfo18;
                    trans.TransactionResponse.CustomInfo19 = trans.CustomInfo19;
                    trans.TransactionResponse.CustomInfo20 = trans.CustomInfo20;
                    
                    //Start code added for PXP-14473
                    trans.TransactionResponse.ConsentId = trans.ConsentId;
                    trans.TransactionResponse.ConsentStatus = trans.ConsentStatus;
                    trans.TransactionResponse.ConsentStatusMessage = trans.ConsentStatusMessage;
                    trans.TransactionResponse.ShippingFirstName = trans.ShippingFirstName;
                    trans.TransactionResponse.ShippingLastName = trans.ShippingLastName;
                    trans.TransactionResponse.SubscriptionCancelUrl = trans.SubscriptionCancelUrl;
                    trans.TransactionResponse.GatewayTransID = trans.GatewayTransID;
                    trans.TransactionResponse.GatewayTrialTransID = trans.GatewayTrialTransID;
                    trans.TransactionResponse.CRMSubscriptionId = trans.CRMSubscriptionId;
                    trans.TransactionResponse.CRMOrderID = trans.CRMOrderID;
                    trans.TransactionResponse.CRMSubscriptionStartDate = trans.CRMSubscriptionStartDate;
                    trans.TransactionResponse.CRMSubscriptionAmount = trans.CRMSubscriptionAmount;
                    trans.TransactionResponse.CRMSubscriptionSecondaryBillingDate = trans.CRMSubscriptionSecondaryBillingDate;
                    trans.TransactionResponse.CRMSubscriptionUnitCost = trans.CRMSubscriptionUnitCost;
                    trans.TransactionResponse.CRMSubscriptionItemQuantity = trans.CRMSubscriptionItemQuantity;
                    trans.TransactionResponse.CRMSubscriptionTrialStartDate = trans.CRMSubscriptionTrialStartDate;
                    trans.TransactionResponse.CRMSubscriptionTrialEndDate = trans.CRMSubscriptionTrialEndDate;
                    //End code added for PXP-14473

                    trans.TransactionResponse.EncodeResponse = trans.EncodeResponse;
                    //Ani: DM-4385
                    trans.TransactionResponse.IsStoredCredentialEnabled = trans.IsStoredCredentialEnabled;

                    //log all fxp transaction responses for basic and advanced filters
                    transactiondao.LogFraudXPResponse(trans);

                    FraudXPEmailTo emailTo = FraudXPEmailTo.NONE;

                    //if the transaction status is set to decline or review notify the merchant via email
                    //or send a summary of all transactions placed in review/decline for the entire day
                    if (trans.TransactionResponse.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_REVIEW)
                    {
                        MerchantAlerts alert;

                        //load merchant alerts
                        trans.Merchant.MerchantAlerts = DataAccess.DataAgentDao.LoadMerchantAlerts(trans.Merchant.ID, ePortals.PAYMENTXP);

                        //gotta read configuration for alerts from the MerchantApp.MerchantAlerts property to see if the merchant is
                        //configured to receive alerts in real time for fxp.
                        if (trans.Merchant.MerchantAlerts.TryGetValue(Alerts.FraudXPReview.GetHashCode(), out alert) && alert.Checked)
                        {
                            //send it!
                            emailTo = EmailFraudXPAlert(trans, alert);

                            //test daily digest
                            //SendFraudXPDailyDigest(DateTime.Now);
                        }
                    }
                    else if (trans.TransactionResponse.StatusID != Constants.RESULT_SUCCESS) //If transaction is not success suppress authcode in the response
                    {
                        trans.TransactionResponse.AuthorizationCode = string.Empty;
                    }

                    if (trans.TransactionResponse.StatusID == Constants.RESULT_SUCCESS || trans.TransactionResponse.StatusID == Constants.RESULT_PROVIDER_DENIAL)
                    {
                        EmailReceipts(trans); //email receipt for successful or declined transactions
                    }
                    Log.InfoFormat("[{0}] Email receipts sent......", trans.LogRequestID);

                    //if the bank approved the transaction and the trans status is set to decline then
                    //we know that FXP declined the transaction
                    if (trans.Merchant.FraudXPOn && trans.Merchant.FXPRuleSets != null && trans.Merchant.FXPRuleSets.Count > 0)
                    {
                        bool canOverride = bankApproved && trans.TransactionResponse.StatusID == Constants.RESULT_PROVIDER_DENIAL;
                        bool transApproved = trans.TransactionResponse.StatusID == Constants.RESULT_SUCCESS;

                        transactiondao.AddFraudXPTransaction(trans, emailTo, 0, FraudXPPaymentType.CC, canOverride, transApproved);
                        Log.InfoFormat("[{0}] Add Fraudxp Transaction since we know it is declined......", trans.LogRequestID);
                    }

                    if (perform)
                    {
                        try
                        {
                            if (trans.Merchant.IsPCCSSwitch && trans.CRMBillingModel != null && trans.CRMBillingModel.ToUpper() == Constants.CRMBILLINGMODEL_FREETRIAL)
                            {
                                Log.Info("Passed IsPCCSSwitch, Inside POST Method.");
                                //trans = GetTransWithMerchant(trans.TransID);
                                switch (trans.CardType)
                                {
                                    case CardType.CT_305_MasterCard_05_16:
                                    case CardType.CT_305_MasterCard_15_16:
                                    case CardType.CT_305_MasterCard_36_16:
                                        if (trans.PCCSEnabledCardTypes.Contains("MC"))
                                        {
                                            if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && trans.TransactionResponse.StatusID == 0)
                                            {
                                                IPCCSClient Client = new PCCSClient();

                                                trans.ConsentId = Guid.NewGuid().ToString();

                                                Task.Run(() => { Client.PostPCCS(trans, "WebHost"); });

                                                trans.TransactionResponse.ConsentStatus = "PENDING";
                                                trans.TransactionResponse.ConsentId = trans.ConsentId;
                                                //trans.TransactionResponse.ConsentStatusMessage = "PENDING";
                                            }
                                        }
                                        break;
                                     case CardType.CT_306_VISA_04_16:
                                        if (trans.PCCSEnabledCardTypes.Contains("VI"))
                                        {
                                            if (trans.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && trans.TransactionResponse.StatusID == 0)
                                            {
                                                IPCCSClient Client = new PCCSClient();

                                                trans.ConsentId = Guid.NewGuid().ToString();

                                                Task.Run(() => { Client.PostPCCS(trans, "WebHost"); });

                                                trans.TransactionResponse.ConsentStatus = "PENDING";
                                                trans.TransactionResponse.ConsentId = trans.ConsentId;
                                                //trans.TransactionResponse.ConsentStatusMessage = "PENDING";
                                            }
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                else
                {
                    trans.TransactionResponse.TransactionID = string.Empty;
                }

                // hide processor trans id from client
                trans.TransactionResponse.ResponseTransactionID = string.Empty;

                //it's filled the definition for MerchantAdviceCode and MACRecommendation
                transactiondao.FillMACCode(trans);
            }
            //abarua PXP-8036
            else
            {
                transactiondao.AddTransaction(trans); //save transaction for research
                                                      
                if((trans.TransactionResponse.StatusID.Equals(Constants.RESULT_UNKNOWN)
                   && trans.TransactionResponse.ResponseCode.Equals(ResponseErrors.MonthlyTransactionVolume.ResponseCode.ToString())))
                {
                    trans.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                    transactiondao.UpdateTransaction(trans);
                }
            }

            //PostGeoCash(trans);
            return trans.TransactionResponse;
        }

        private static bool IsTransRateLimitDuplicatecheck(CreditCardTransaction trans)
        {
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                return transactiondao.CheckTransRateLimitDuplicates(trans);
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        private void PostGeoCash(CreditCardTransaction trans)
        {
            Log.InfoFormat("[{0}] Post to geocash....");
            try
            {
                string GeocashEndpoint = ConfigurationManager.AppSettings["GeocashEndpoint"];
                //Hard coded this Json string as it is very simple JSON conversion and we did not want o include a library just for this.
                string jsonpost = @"{""system"":""PR"",""transactionType"":""PP_NETBANX"",""currency"":""USD"",""amount"":" + Convert.ToInt32(trans.Amount) + @",""normalizedAmount"":" + trans.Amount + @",""ipAddress"":""" + trans.MerchantIP + @"""}";
                CommonUtility.APIHandler.JSONPOST(GeocashEndpoint, jsonpost);
            }

            catch
            {
                //Supress any excpetions. As this is just a decorative call.
            }
        }

        public ResponseCC RebillMIDMigration(CreditCardTransaction trans, MIDModification ModifiedZID)
        {
            //Modify the Transaction to new Merchant Details for all the validations to happen on the new ZID.
            trans.MerchantID = ModifiedZID.ModifiedZID;
            trans.MerchantKey = ModifiedZID.ModifiedMerchantKey;

            //used for performing an auth reversal on the condition that a basic filter (AVS, CVV, duplicate trans) is set
            //to decline a transaction and fraud xp is turned off
            bool performAuthReversal = false;

            bool perform = this.ValidateMerchant(trans);

            if (perform)
            {
                perform = trans.ValidateRequiredFields(); //Gateway required fields

                if (!perform &&
                    (trans.TransTypeID == TransTypeID.CCRebill
                    || trans.TransTypeID == TransTypeID.CCSettle
                    || trans.TransTypeID == TransTypeID.CCReturn))
                {
                    return trans.TransactionResponse;
                }

                if (!perform)
                    transactiondao.AddTransaction(trans); //save transaction for research  

                if (perform)
                {
                    //Initialize the transaction on the old ZID.
                    trans.MerchantID = ModifiedZID.OriginalZID;
                    trans.MerchantKey = ModifiedZID.OriginalMerchantKey;

                    trans = this.InitializeTransaction(trans);

                    //Revertback to the new ZID
                    trans.MerchantID = ModifiedZID.ModifiedZID;
                    trans.MerchantKey = ModifiedZID.ModifiedMerchantKey;

                    //Added for PXP-12931
                    //Merchant with Nashville frontend and transation using visa card then we have to save the VisaSicCode to database and use it for processing
                    if (trans.Merchant.AuthPlatformUID.ToUpper().Equals(AuthorizationPlatforms.Nashville.ToUpper()) && trans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        trans.VisaSicCode = trans.Merchant.VisaSicCode;
                    }

                    if (trans.TransactionResponse.StatusID != Constant.RESULT_UNKNOWN)
                    {
                        perform = false;
                    }
                }

                // if BillToMerchant(ID/Key) is present, then we swap all merchant information
                if (perform && trans.TransTypeID == TransTypeID.CCCaptureOnly)
                {
                    //if the merchant passes any BillToMerchantID or BillToMerchantKey value, assume they
                    //intend to use the bill to merchant feature. this protects the merchant in the event
                    //that they pass in the merchant id and forget to pass in the merchant key by failing
                    //the transaction. the old logic will let the transaction pass and bill to the original
                    //merchant id which would could create an unintended bug
                    if (trans.BillToMerchantID > 0
                        || !string.IsNullOrWhiteSpace(trans.BillToMerchantKey)
                        || CommonUtility.Util.IsValidGuid(trans.BillToMerchantKey)
                        )
                    {
                        MerchantApp ma = DataMerchantApp.GetInstance().GetMerchantApp(trans.BillToMerchantID, trans.BillToMerchantKey);

                        if (ma != null)
                        {
                            trans.MerchantUID = ma.MerchantAppUID;
                            trans.MerchantID = trans.BillToMerchantID.ToString();
                            trans.MerchantKey = trans.BillToMerchantKey;
                            trans.Merchant = ma;
                        }
                        else
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                            trans.TransactionResponse.ResponseMessage = "INVALID BILL TO MERCHANT";
                            perform = false;
                        }
                    }
                }

                if (perform)
                {
                    if (!string.IsNullOrWhiteSpace(trans.DynamicDescriptor))
                    {
                        if (!trans.Merchant.AllowDescriptorOverride)
                        {
                            // if the merchatn does NOT allow descriptor override, then peform this check.
                            // descriptor whitelist check!
                            perform = CreditCardTransactionFacade.ValidateDescriptor(trans.MerchantID, trans.DynamicDescriptor); //Validate the dynamic descriptor field
                        }
                        else
                        {
                            // check to make sure the merchant supplied descriptor follows proper formatting rules.
                            perform = IsValidDescriptor(trans.DynamicDescriptor, trans.Merchant);
                        }

                        if (!perform)
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                            trans.TransactionResponse.ResponseMessage = "INVALID DESCRIPTOR";
                        }
                    }
                }

                if (perform && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))
                    perform = trans.ParseCardInfo(trans.CardNumber); // Parse card number if track data exists

                //PreTransCheck
                if (perform)
                    perform = trans.Validate();  // Validate transaction

                if (perform)
                    perform = trans.ValidateTransRequiredFieldCheck(); //Required Fields

                if (perform && trans.TransactionItems != null && trans.TransactionItems.Count > 0)
                    trans.HasItems = true;

                //before we insert the transaction into transdb we need to check if the merchant is AU-enabled
                //and is a on Compass. if he is then check to see if the card number they provided has been 
                //updated by account updater
                if (perform
                    && trans.Merchant.AccountUpdaterOn
                    && trans.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass)
                {
                    CardAccountService cas = new CardAccountService(new CardAccountRepository());
                    CardAccount updatedAccount = cas.GetUpdateCardAccount(trans.CardNumber);

                    if (updatedAccount != null)
                    {
                        trans.UpdateXPCardInfo(updatedAccount.UpdatedCardNumber, updatedAccount.UpdatedCardExp);
                    }
                }

                if (perform)
                    perform = transactiondao.AddTransaction(trans);  // Save transaction to database 

                if (trans.TransID != 0)
                {
                    transactiondao.AddTransactionDetails(trans);

                    if (trans.HasItems)
                        transactiondao.AddTransactionItems(trans.TransactionItems, trans.TransID);
                }

                if (perform)
                {
                    //trans.IsPrepaidCard = transactiondao.PrepaidCardCheck(trans); //Determine if card if prepaid
                    trans.SetFXPResponse("IsPrepaidCard", trans.IsPrepaidCard);
                }

                if (perform && trans.Merchant.URLReferrerValidate)
                    perform = trans.URLReferrerValidateCheck(); //Source URL Check

                if (perform && trans.Merchant.EnableWebsiteMonitoring)
                    perform = this.WebsiteMonitoringCheck(trans); //Content changed check

                // Chandra: PXP-15890
                if (perform)
                {
                    perform = trans.IsValidCardType();
                }

                //Perform Authorization
                if (perform)
                {
                    if (trans.Merchant.GatewayModeUID.ToUpper() == "28956535-8AA8-41BC-A4C6-E5442FCAA63A"
                            && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))

                        // return bogus response (test)
                        perform = trans.ProcessTestMode();
                    else
                        perform = trans.Process(); // Call the processor and execute transaction
                }

                //bankApproved is used to indicate the trans was approved by the issuing bank and will
                //be helpful in indetifying if a transaction was declined by the bank or FXP
                bool bankApproved = trans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS;

                //eluxa 06/24/2013: map platform specific Decline, AVS, CVV2 response codes. we need to 
                //run this before running PostAuthCheck so that we can return the corresponding
                //generic code to the user
                MapPlatformResponseCodes(trans);

                FXPRuleSet whitelist = null;

                if (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge)
                    whitelist = this.GetCardWhiteListConfiguration(trans);

                //NOTE: this section will only work with the basic version of FXP
                //where a Rule Set has only One Rule. when implementing the advanced
                //version of FXP we definitely need to modify the code below
                if (trans.Merchant.FraudXPOn
                    && whitelist != null
                    && whitelist.Enabled
                    && whitelist.FXPRules[0].GlobalEnabled)
                {
                    Stopwatch stopWatch = new Stopwatch();
                    stopWatch.Start();

                    try
                    {
                        if (!string.IsNullOrEmpty(trans.CardNumber) && transactiondao.IsCardNumberBlocked(trans, "CardNumberWhiteList", true))
                        {
                            whitelist.FXPRules[0].FilterHit = true;
                            trans.CardWhiteListed = true;
                        }
                    }
                    finally
                    {
                        stopWatch.Stop();
                        whitelist.FXPRules[0].FilterDelay = stopWatch.ElapsedMilliseconds;
                    }
                }

                //run basic filter check if card is not white listed, we have an approval and no validation errors
                if (perform && trans.TransactionResponse.StatusID == 0 && !trans.CardWhiteListed)
                {
                    perform = trans.PostAuthCheck();

                    perform &= !this.IsDuplicateTransaction(trans);

                    //perform = false, means that we have a hit on a basic filter and statusid = 19 means we have
                    //the transaction response set to decline
                    if (!perform && trans.TransactionResponse.StatusID == 19)
                        performAuthReversal = true;
                }

                //if (perform
                //    && trans.Merchant.FraudXPOn // only run if merchant has FXP enabled.
                //    && trans.TransactionResponse.StatusID == 0  // only run if transaction was a success
                //    )

                //keep running FXP rules even if the status is set to decline/review by the dup check and post auth check
                //only run fraud xp filters for authorizations and charges. other trans types (credit, capture, etc.) will 
                //not run through fxp
                if (trans.Merchant.FraudXPOn
                   && (trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge))
                {
                    //run advancd FXP filters if card is not whitelisted
                    if (!trans.CardWhiteListed)
                        ExecuteFXPRules(trans);

                    //insert transaction details here if we have responses from maxmind
                    if (trans.FXPResponse.ContainsKey("IPDistance"))
                    {
                        transactiondao.AddTransactionDetails(trans);
                    }
                }

                //if this is a recurring sale transaction, add to recurringlog
                if (trans.RecurID > 0 && trans.TransID > 0 && trans.TransTypeID == TransTypeID.CCCharge)
                {
                    transactiondao.AddRecurringLogItem(trans);
                }

                DeclineCode dc;

                if (trans.TransactionResponse != null && trans.TransactionResponse.ResponseCode != "511"
                    && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(trans.TransactionResponse.ResponseCode, out dc))
                {
                    //trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, trans.TransactionResponse.ResponseMessage);
                    //eluxa: changed to descriptiongeneric because incorrect response message was being displayed in relation to response code as a result of FXP rules
                    //placing transactions in review or decline when the transaction is approved on the gateway side
                    trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, dc.DeclineDescriptionGeneric);
                    trans.TransactionResponse.ResponseCode = dc.CodeGeneric;
                    trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric;

                    //append account update message to response message if card account was automatically updated by AU
                    if (trans.UpdatedCardUsed)
                    {
                        trans.TransactionResponse.ResponseMessage += Environment.NewLine + "CARD ACCOUNT UPDATED BY UPDATE XP";
                    }
                }

                if (trans.TransID > 0)
                {
                    if (trans.AllowAccountUpdater                                       // merchant wants this transaction to be updated by AU
                        && trans.Merchant != null                                       // trans has valid merchant object
                        && trans.Merchant.AccountUpdaterOn                              // merchant subscribes to AU
                        && trans.TransactionResponse.StatusID == 19                     // declined
                        && (trans.CardType == CardType.CT_306_VISA_04_16
                                || trans.CardType == CardType.CT_302_Discover_06_16
                                || trans.CardType == CardType.CT_305_MasterCard_05_16
                                || trans.CardType == CardType.CT_315_MasterCard_07_16)  // only visa,mc,discover
                        )
                    {
                        BatchRepository objBR = new BatchRepository();

                        if (objBR.InsertAUTransaction(trans.TransID) > 0)
                        {
                            trans.TransactionResponse.ResponseMessage += Environment.NewLine + "ALLOW UPDATE XP REQUEST SUBMITTED";
                        }
                    }


                    // in some situations, we'll receive a responsecode from the remote server, but no accompanying response message.
                    // in this event, we pull a predefined repsonse message from our dictionary to substitute it.                                       
                    //trans.TransactionResponse.URLPostback = trans.Merchant.URLPostback;               

                    // Update response information
                    perform = transactiondao.UpdateTransactionResponse(trans);


                    //if the transaction was updated using update xp OR the merchant is using a token
                    //and the transaction was approved by the banks then go ahead and bill the merchant 
                    //for the transaction fee
                    if (trans.TransactionResponse.StatusID == 0)
                    {
                        BillUpdateXPTrans(trans);
                    }

                    //perform auth reversal if failed fraud checks or we received a bank approval and status id is set to 
                    //declined by fraud xp filters. we don't want to do an auth reversal if the status is set to review 
                    //because the merchant can release the transaction in PXP
                    if ((performAuthReversal || bankApproved) && trans.TransactionResponse.StatusID == 19)
                    {
                        switch (trans.Merchant.AuthPlatformUID.ToUpper()) // reverse transaction here
                        {
                            case AuthorizationPlatforms.Nashville:
                            case AuthorizationPlatforms.Omaha:
                            case AuthorizationPlatforms.Compass:

                                CreditCardTransaction transvoid = new CreditCardTransaction();

                                transvoid.TransTypeID = TransTypeID.CCVoid;
                                transvoid.MerchantID = trans.MerchantID;
                                transvoid.MerchantKey = trans.MerchantKey;
                                transvoid.TransID = trans.TransID;
                                transvoid.ReferenceNumber = trans.ReferenceNumber;
                                transvoid.SourceApp = trans.SourceApp;

                                try
                                {
                                    ResponseCC response = this.AuthReversalTransaction(transvoid);
                                }
                                catch { }

                                break;
                        }
                    }

                    //Return fields in response
                    trans.TransactionResponse.TransactionID = trans.TransID.ToString();
                    trans.TransactionResponse.CardNumber = DataLayer.Right("    " + trans.CardNumber, 4);
                    trans.TransactionResponse.CustomerName = trans.CustomerName;
                    trans.TransactionResponse.CustomerID = trans.CustomerID;
                    trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                    trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                    trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                    trans.TransactionResponse.BillingCity = trans.BillingCity;
                    trans.TransactionResponse.BillingState = trans.BillingState;
                    trans.TransactionResponse.BillingZip = trans.BillingZip;
                    trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                    trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                    trans.TransactionResponse.BillingFax = trans.BillingFax;
                    trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                    trans.TransactionResponse.ProductDesc = trans.ProductDesc;

                    trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                    trans.TransactionResponse.ShippingAddress = trans.ShippingAddress;
                    trans.TransactionResponse.ShippingAddress2 = trans.ShippingAddress2;
                    trans.TransactionResponse.ShippingCity = trans.ShippingCity;
                    trans.TransactionResponse.ShippingState = trans.ShippingState;
                    trans.TransactionResponse.ShippingZip = trans.ShippingZip;
                    trans.TransactionResponse.ShippingCountry = trans.ShippingCountry;

                    trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                    trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                    trans.TransactionResponse.CustomInfo3 = trans.CustomInfo3;
                    trans.TransactionResponse.CustomInfo4 = trans.CustomInfo4;
                    trans.TransactionResponse.CustomInfo5 = trans.CustomInfo5;
                    trans.TransactionResponse.CustomInfo6 = trans.CustomInfo6;
                    trans.TransactionResponse.CustomInfo7 = trans.CustomInfo7;
                    trans.TransactionResponse.CustomInfo8 = trans.CustomInfo8;
                    trans.TransactionResponse.CustomInfo9 = trans.CustomInfo9;
                    trans.TransactionResponse.CustomInfo10 = trans.CustomInfo10;
                    trans.TransactionResponse.CustomInfo11 = trans.CustomInfo11;
                    trans.TransactionResponse.CustomInfo12 = trans.CustomInfo12;
                    trans.TransactionResponse.CustomInfo13 = trans.CustomInfo13;
                    trans.TransactionResponse.CustomInfo14 = trans.CustomInfo14;
                    trans.TransactionResponse.CustomInfo15 = trans.CustomInfo15;
                    trans.TransactionResponse.CustomInfo16 = trans.CustomInfo16;
                    trans.TransactionResponse.CustomInfo17 = trans.CustomInfo17;
                    trans.TransactionResponse.CustomInfo18 = trans.CustomInfo18;
                    trans.TransactionResponse.CustomInfo19 = trans.CustomInfo19;
                    trans.TransactionResponse.CustomInfo20 = trans.CustomInfo20;

                    trans.TransactionResponse.EncodeResponse = trans.EncodeResponse;

                    //log all fxp transaction responses for basic and advanced filters
                    transactiondao.LogFraudXPResponse(trans);

                    FraudXPEmailTo emailTo = FraudXPEmailTo.NONE;

                    //if the transaction status is set to decline or review notify the merchant via email
                    //or send a summary of all transactions placed in review/decline for the entire day
                    if (trans.TransactionResponse.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_REVIEW)
                    {
                        MerchantAlerts alert;

                        //load merchant alerts
                        trans.Merchant.MerchantAlerts = DataAccess.DataAgentDao.LoadMerchantAlerts(trans.Merchant.ID, ePortals.PAYMENTXP);

                        //gotta read configuration for alerts from the MerchantApp.MerchantAlerts property to see if the merchant is
                        //configured to receive alerts in real time for fxp.
                        if (trans.Merchant.MerchantAlerts.TryGetValue(Alerts.FraudXPReview.GetHashCode(), out alert) && alert.Checked)
                        {
                            //send it!
                            emailTo = EmailFraudXPAlert(trans, alert);

                            //test daily digest
                            //SendFraudXPDailyDigest(DateTime.Now);
                        }
                    }
                    else if (trans.TransactionResponse.StatusID != Constants.RESULT_SUCCESS) //If transaction is not success suppress authcode in the response
                    {
                        trans.TransactionResponse.AuthorizationCode = string.Empty;
                    }

                    if (trans.TransactionResponse.StatusID == Constants.RESULT_SUCCESS
                        || trans.TransactionResponse.StatusID == Constants.RESULT_PROVIDER_DENIAL)
                    {
                        EmailReceipts(trans); //email receipt for successful or declined transactions
                    }

                    //if the bank approved the transaction and the trans status is set to decline then
                    //we know that FXP declined the transaction
                    if (trans.Merchant.FraudXPOn && trans.Merchant.FXPRuleSets != null && trans.Merchant.FXPRuleSets.Count > 0)
                    {
                        bool canOverride = bankApproved && trans.TransactionResponse.StatusID == Constants.RESULT_PROVIDER_DENIAL;
                        bool transApproved = trans.TransactionResponse.StatusID == Constants.RESULT_SUCCESS;

                        transactiondao.AddFraudXPTransaction(trans, emailTo, 0, FraudXPPaymentType.CC, canOverride, transApproved);
                    }
                }
                else
                {
                    trans.TransactionResponse.TransactionID = string.Empty;
                }

                // hide processor trans id from client
                trans.TransactionResponse.ResponseTransactionID = string.Empty;
            }

            return trans.TransactionResponse;
        }

        private static bool ValidateDescriptor(string MerchantID, string Descriptor)
        {
            DataCreditCardTransaction data = new DataCreditCardTransaction();
            return data.IsValidDescriptor(MerchantID, Descriptor);
        }

        #region Fraud XP Methods



        /// <summary>
        /// Method checks to see if credit card transsaction is white listed if the merchant
        /// has card white listed filter turned on
        /// </summary>
        /// <param name="trans"></param>
        /// <returns></returns>
        private FXPRuleSet GetCardWhiteListConfiguration(CreditCardTransaction trans)
        {
            //loop through all rule sets
            foreach (FXPRuleSet fxpRuleSet in trans.Merchant.FXPRuleSets)
            {
                //for credit card white list filter, we can only have one rule per rule set
                //if we have multiple rules in the current rule set then we can't do a
                //card white list check
                if (fxpRuleSet.Enabled //rule set must be enabled
                    && fxpRuleSet.FXPRules.Count == 1 //white list cannot be combined with other rules
                    && fxpRuleSet.FXPRules[0].Filter == FilterType.CardNumberWhiteList //rule must be card number white list
                    && fxpRuleSet.FXPRules[0].GlobalEnabled) //white list must be global enabled
                {
                    return fxpRuleSet;
                }
            }

            return null;
        }

        private bool IsDuplicateTransaction(CreditCardTransaction trans)
        {
            bool dupHit = false;

            //loop through all rule sets
            foreach (FXPRuleSet fxpRuleSet in trans.Merchant.FXPRuleSets)
            {
                //for duplicate trans filter, we can only have one rule per rule set
                //if we have multiple rules in the current rule set then we can't do a
                //dup trans check
                if (fxpRuleSet.Enabled //rule set must be enabled
                    && fxpRuleSet.FXPRules.Count == 1 //duplicate trans cannot be combined with other rules
                    && fxpRuleSet.FXPRules[0].Filter == FilterType.DuplicateCheck //rule must be dup trans
                    && fxpRuleSet.FXPRules[0].GlobalEnabled) //dup trans must be global enabled
                {
                    transactiondao.DuplicateTransactionCheck(trans, fxpRuleSet.FXPRules[0]);

                    if (trans.Compare(fxpRuleSet.FXPRules[0]))
                    {
                        dupHit = true;
                        fxpRuleSet.FXPRules[0].FilterHit = true;
                        trans.SetFXPResponseStatus(fxpRuleSet.Action, fxpRuleSet.FXPRules[0].ResponseCode);
                    }
                    else
                    {
                        fxpRuleSet.FXPRules[0].FilterHit = false;
                    }
                }
            }

            return dupHit;
        }

        private bool ExecuteFXPRules(CreditCardTransaction trans)
        {
            bool fxpDetected = false;

            //the trick here is to run through all the rules and execute any filters we need to and store them in a response collection
            //since merchants can configure multiple rules for the same filter, there's a possibility we can execute duplicate filters
            //such as run dup checks against the transdb database. Running dup filters will take a performance hit on transaction
            //processing, so we need use/check cached repsonses in our response collection before running a filter check

            //process rule sets
            foreach (FXPRuleSet fxpRuleSet in trans.Merchant.FXPRuleSets)
            {
                //execute rules within rule set
                foreach (FXPRule fxpRule in fxpRuleSet.FXPRules)
                {
                    //time the filter check
                    Stopwatch stopWatch = new Stopwatch();
                    stopWatch.Start();

                    switch (fxpRule.Filter)
                    {
                        case FilterType.AnonymousProxy:
                        case FilterType.CarderEmail:
                        case FilterType.CityPostalNoMatch:
                        case FilterType.CountryNoMatch:
                        case FilterType.CustomerPhoneInBillingLocationOptions:
                        case FilterType.FreeEmail:
                        case FilterType.HighRiskCountry:
                        case FilterType.HighRiskPassword:
                        case FilterType.HighRiskUserName:
                        case FilterType.IPDistance:
                        case FilterType.ProxyScore:
                        case FilterType.ShipCityPostalNoMatch:
                        case FilterType.ShipForwardOptions:
                        case FilterType.IsCountryIPBlocked:
                        case FilterType.ReviewCountryIPBlocked:

                            //run maxmind check
                            if (!string.IsNullOrEmpty(trans.CustomerIP) && Transaction.ValidIPAddress(trans.CustomerIP))
                            {
                                this.IPGeoCheck(trans, fxpRule, fxpRuleSet.Action);
                            }

                            break;

                        case FilterType.DailyTransactionAmount:

                            //if daily amount is greater than or equal to threshold
                            //then we have a filter hit on DailyTransactionAmount
                            transactiondao.DailyAmountExceeded(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.DailyTransactionCount:

                            //if daily transaction count is greater than or equal to threshold
                            //then we have a filter hit on DailyTransactionCount
                            transactiondao.DailyTransCountExceeded(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.DuplicateIPThreshold:

                            transactiondao.DuplicateIPCheck(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.IsCardNumberBlocked:

                            if (!string.IsNullOrEmpty(trans.CardNumber) && transactiondao.IsCardNumberBlocked(trans, fxpRule.FilterKey, false))
                            {
                                fxpRule.FilterHit = true;
                            }

                            break;

                        case FilterType.IsCountryBINBlocked:
                        case FilterType.ReviewCountryBINBlocked:

                            if (transactiondao.IsCountryBINBlocked(trans, fxpRule.FilterKey, fxpRuleSet.Action))
                            {
                                fxpRule.FilterHit = true;
                            }

                            break;

                        case FilterType.IsIPBlocked:

                            if (!string.IsNullOrEmpty(trans.CustomerIP) && Transaction.ValidIPAddress(trans.CustomerIP)
                                && transactiondao.IsIPBlocked(trans, fxpRule.FilterKey))
                            {
                                fxpRule.FilterHit = true;
                            }

                            break;

                        case FilterType.IsPrepaidCard:

                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.TransactionAmount:

                            fxpRule.FilterHit = transactiondao.CheckTransAmountLimit(trans, fxpRule);

                            break;

                        case FilterType.WeeklyTransactionAmount:

                            //if weekly transaction amount is greater than or equal to
                            //threshold than we have a filter hit on WeeklyTransactionAmount
                            transactiondao.WeeklyAmountLimitExceeded(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.WeeklyTransactionCount:

                            //if weekly transaction count is greater than or equal to 
                            //threshold than we have a filter hit on WeeklyTransactionCount
                            transactiondao.WeeklyCountExceeded(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.BillingShippingNoMatch:

                            //addresses/zip codes are not case sensitive but the following code does not
                            //take different address or zip code formats into account 
                            //we may need to look into more robust solutions if the need arises
                            fxpRule.FilterHit = !trans.BillShipAddressMatch();

                            break;

                        case FilterType.DuplicateEmail:

                            transactiondao.IsDuplicateEmail(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.DuplicateBilling:

                            transactiondao.IsDuplicateAddress(trans, fxpRule, true);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.DuplicateShipping:

                            transactiondao.IsDuplicateAddress(trans, fxpRule, false);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        case FilterType.Chargeback:

                            fxpRule.FilterHit = transactiondao.IsCreditCardChargeback(trans, fxpRule);

                            break;

                        case FilterType.BinBlock:

                            if (!string.IsNullOrEmpty(trans.CardNumber) && transactiondao.IsBinBlocked(trans, fxpRule))
                            {
                                fxpRule.FilterHit = true;
                            }

                            break;

                        case FilterType.MonthlyTransactionAmount:

                            //if weekly transaction amount is greater than or equal to
                            //threshold than we have a filter hit on WeeklyTransactionAmount
                            transactiondao.MonthlyAmountLimitExceeded(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;
                        case FilterType.DigitsOfCCMatchAmount:
                            //PXP-2694
                            //if first 6 digits of CC match over  transactions in last 24 hours :
                            //threshold than we have a filter hit on DigitsOfCCMatchAmount
                            //transactiondao.DigitsOfCCMatchCountExceeded(trans, fxpRule);
                            fxpRule.FilterHit = trans.Compare(fxpRule);

                            break;

                        default:
                            break;
                    }

                    stopWatch.Stop();

                    fxpRule.FilterDelay = stopWatch.ElapsedMilliseconds;
                }

                //NOTE: use the rule set to see if we have a case where all rules hit
                //if we have a hit then we can set the FXP Response and set
                //fxpDetected to true. We'll need to modify the code below once we 
                //implement the advanced version of FXP
                if (fxpRuleSet.FilterHit)
                {
                    trans.SetFXPResponseStatus(fxpRuleSet.Action, fxpRuleSet.FXPRules[0].ResponseCode);
                }
            }

            return fxpDetected;
        }

        private void IPGeoCheck(CreditCardTransaction trans, FXPRule rule, int action)
        {
            //exit if for any reason the method that calls this supplies any null parameters
            if (rule == null || trans == null)
                return;

            try
            {
                if (trans.MaxMindResponse == null)
                    trans.IPGeoCheck();

                switch (rule.Filter)
                {
                    case FilterType.CountryNoMatch:
                    case FilterType.HighRiskCountry:
                    case FilterType.AnonymousProxy:
                    case FilterType.ShipCityPostalNoMatch:
                    case FilterType.CityPostalNoMatch:
                    case FilterType.CarderEmail:
                    case FilterType.FreeEmail:

                        rule.FilterHit = trans.Compare(rule);

                        break;

                    case FilterType.IsCountryIPBlocked:
                    case FilterType.ReviewCountryIPBlocked:

                        string countryCode = trans.FXPResponse[rule.FilterKey].ToString();

                        if (DataAccess.DataRiskDao.IsCountryIPBlocked(trans.Merchant.ID, countryCode, action))
                        {
                            rule.FilterHit = true;
                        }

                        break;

                    case FilterType.IPDistance:

                        if (decimal.Parse(rule.Threshold.ToString()) > 0 && trans.Compare(rule))
                        {
                            rule.FilterHit = true;
                        }
                        else
                        {
                            rule.FilterHit = false;
                        }

                        break;

                    case FilterType.ProxyScore:

                        if (decimal.Parse(rule.Threshold.ToString()) > 0 && trans.Compare(rule))
                        {
                            rule.FilterHit = true;
                        }
                        else
                        {
                            rule.FilterHit = false;
                        }

                        break;

                    case FilterType.ShipForwardOptions:

                        if (!string.IsNullOrEmpty(rule.Threshold.ToString())
                            && !string.IsNullOrEmpty(trans.FXPResponse[rule.FilterKey].ToString())
                            && rule.Threshold.ToString().ToUpper().Contains(trans.FXPResponse[rule.FilterKey].ToString().ToUpper()))
                        {
                            rule.FilterHit = true;
                        }
                        else
                        {
                            rule.FilterHit = false;
                        }

                        break;

                    case FilterType.CustomerPhoneInBillingLocationOptions:

                        //if (!string.IsNullOrEmpty(merchantFXP.Threshold.ToString())
                        //    && merchantFXP.Threshold.ToString().ToUpper().IndexOf(fxpResponse.ToString()) >= 0)
                        //{
                        //    trans.TransactionResponse.StatusID = trans.Merchant.FraudFilters["CustPhoneInBillingLocOptions"].Action.GetHashCode();
                        //    trans.TransactionResponse.ResponseCode = trans.Merchant.FraudFilters["CustPhoneInBillingLocOptions"].ResponseCode;
                        //    return true;
                        //}

                        break;

                    case FilterType.HighRiskPassword:

                        //will be deprecated by MaxMind in future releases
                        //if (trans.Compare("HighRiskPassword", -1) == 0)
                        //{
                        //    trans.TransactionResponse.StatusID = trans.Merchant.FraudFilters["HighRiskPassword"].Action.GetHashCode();
                        //    trans.TransactionResponse.ResponseCode = trans.Merchant.FraudFilters["HighRiskPassword"].ResponseCode;
                        //    return true;
                        //}

                        break;

                    case FilterType.HighRiskUserName:

                        //will be deprecated by MaxMind in future releases
                        //if (trans.Compare("HighRiskUserName", -1) == 0)
                        //{
                        //    trans.TransactionResponse.StatusID = trans.Merchant.FraudFilters["HighRiskUserName"].Action.GetHashCode();
                        //    trans.TransactionResponse.ResponseCode = trans.Merchant.FraudFilters["HighRiskUserName"].ResponseCode;
                        //    return true;
                        //}

                        break;

                    default:
                        break;
                }

            }
            catch (Exception exc)
            {
                FDREmail.SendEmail("IP Geolocation Check Error", string.Format("IP Geolocation Check Error: {0}, Trace: {1}", exc.Message, exc.StackTrace), Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
            }
        }

        private bool SendFraudXPDailyDigest(DateTime dayDigest)
        {
            bool perform = false;

            try
            {
                MPSEmailTemplate Template = DataMPSEmailTemplate.Instance.GetTemplate("FraudXPDailyAlert");

                Hashtable prms = new Hashtable();
                prms.Add("@BeginDate", string.Format("{0} 00:00:00", dayDigest.ToString("yyyy-MM-dd")));
                prms.Add("@EndDate", string.Format("{0} 23:59:59", dayDigest.ToString("yyyy-MM-dd")));

                using (SqlDataReader reader = DataAccess.DataMerchantAppDao.GetMerchantFXPDailyDigest(prms))
                {
                    string fromAddress;
                    string toEmail;
                    string subject;

                    while (reader.Read())
                    {
                        //only send email if we have an email to address
                        toEmail = CommonUtility.Util.if_s(reader["EmailTo"]);

                        if (!string.IsNullOrEmpty(toEmail))
                        {
                            string html = string.Format(Template.Content,
                                    CommonUtility.Util.if_s(reader["ProductName"]),
                                    DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"),
                                    CommonUtility.Util.if_s(reader["URL"]),
                                    CommonUtility.Util.if_s(reader["TransDailyCount"]),
                                    CommonUtility.Util.if_s(reader["TotalCount"]),
                                    CommonUtility.Util.if_s(reader["Phone"])
                                    );

                            fromAddress = CommonUtility.Util.if_s(reader["FromEmail"]);

                            if (CommonUtility.Util.if_b(reader["IsPrivateLabeled"], false))
                            {
                                //eluxa: modify Private Email address to include DoNotReply@[company domain].com
                                //instead of the email address supplied by the company
                                string[] strTokens = fromAddress.Split('@');

                                if (strTokens.Length > 1)
                                    fromAddress = "DoNotReply@" + strTokens[1].Trim();
                            }

                            if (fromAddress.Trim().Length == 0)
                                fromAddress = Constants.GLOBAL_EMAIL_FROM_ADDRESS;

                            subject = string.Format("{0} | {1} Alert: Transactions Under Review", CommonUtility.Util.if_s(reader["DBA"]), CommonUtility.Util.if_s(reader["ProductName"]));

                            MerchantFacade.SendEmail
                                                (
                                                    subject,
                                                    "",
                                                    html,
                                                    fromAddress,
                                                    toEmail,
                                                    "",
                                                    "",
                                                    new Hashtable(),
                                                    CommonUtility.Util.if_s(reader["UID"]),
                                                    "Admin"
                                                );
                        }
                    }

                    reader.Close();
                }

                perform = true;
            }
            catch (Exception ex)
            {
                //send an email to Meritus IT notifying that the email job failed
            }

            return perform;
        }

        /// <summary>
        /// This method should only be called from AddTransaction and when a merchant has a Fraud XP alert enabled. 
        /// Determines if we need to send a Fraud XP alert to the customer, emails the merchant and/or customer and 
        /// saves Fraud XP transaction details
        /// </summary>
        /// <param name="trans">CreditCardTransaction object we're currently processing</param>
        /// <param name="alert">Merchant Alert object for Fraud XP Alert</param>
        private FraudXPEmailTo EmailFraudXPAlert(CreditCardTransaction trans, MerchantAlerts alert)
        {
            FraudXPEmailTo emailTo = FraudXPEmailTo.NONE;

            if (!(trans.TransTypeID == TransTypeID.CCAuthorize || trans.TransTypeID == TransTypeID.CCCharge))
                return emailTo;

            //this method was originally built for sending an email notification to merchants when transaction is placed
            //into review by fraud xp and the merchant has the real-time fraud xp alert enabled. this is why we will
            //by default set the FraudXPEmailTo to merchant
            emailTo = FraudXPEmailTo.MERCHANT;

            //now we have to figure out whether or not we want to send the email alert to the customer
            try
            {
                //eluxa 03/04/2013: sending fraud xp alert to customer based on receipt configuration. i'm not sure this is the way to go but for now
                //it's all i have to work with without redesigning merchant alerts or receipt configuration
                ReceiptConfiguration receiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(trans.Merchant.ID));

                bool enabledCopyToCustomer = (receiptConfiguration != null) ? receiptConfiguration.EnableCopyToCustomer : false;

                if (enabledCopyToCustomer || trans.SendEmail)
                    emailTo |= FraudXPEmailTo.CUSTOMER;

                EmailFraudXPAlert(trans, alert.EmailTo, FraudXPTransactionStatus.REVIEW, emailTo);

                //update the EmailTo value in Fraud XP Transactions 
                //transactiondao.AddFraudXPTransaction(trans, emailTo);
            }
            catch
            {
                //suppress exception, we should at least log this. do not reset emailTo flag because we want to store the flag  
                //so that we can send an email to the correct contact when the transaction is released or voided by the merchant
            }

            return emailTo;
        }

        private void EmailFraudXPAlert(CreditCardTransaction trans, string toEmailAddress, FraudXPTransactionStatus tranStatus, FraudXPEmailTo emailTo)
        {
            try
            {
                CreditCardTransaction cc = GetCCTransaction(trans.Merchant.ID, trans.TransID);

                string fromEmailAddress = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
                string vtName = "Payment XP";

                //This is for a Private Label
                if (CommonUtility.Util.IsValidGuid(trans.Merchant.PrivateLabelUID))
                {
                    //eluxa: modify Private Email address to include DoNotReply@[company domain].com
                    //instead of the email address supplied by the company
                    string[] strTokens = trans.Merchant.PLEmail.Split('@');

                    if (strTokens.Length > 1)
                        fromEmailAddress = "DoNotReply@" + strTokens[1].Trim();
                    else
                        fromEmailAddress = trans.Merchant.PLEmail;

                    PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(trans.Merchant.PrivateLabelUID);

                    vtName = objPrivateLabel.PLVTProductName.Trim().Length == 0 ? vtName : objPrivateLabel.PLVTProductName;

                    //ensure that we still have a valid From Address
                    if (!CommonUtility.Util.IsValidEmail(fromEmailAddress))
                        fromEmailAddress = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
                }

                //Email notification to merchant
                if (!string.IsNullOrEmpty(toEmailAddress) && string.IsNullOrEmpty(CommonUtility.Util.IsValidEmailList(toEmailAddress))
                    && ((emailTo & FraudXPEmailTo.MERCHANT) == FraudXPEmailTo.MERCHANT))
                {
                    string html = GetFraudXPAlert(trans.Merchant, cc, trans.TransactionResponse.ResponseCode, tranStatus, false);

                    //by default, we'll set the subject for review transaction since this method was primarily built for transactions placed in review
                    //we've got to be careful though because this code can create a bug if the status is other than review, void and released in that
                    //the merchant will get an email subject with the incorrect transaction status
                    string subject;

                    if (tranStatus == FraudXPTransactionStatus.RELEASED)
                        subject = string.Format("{0} | {1} Alert: Transaction ID #{2} Released", trans.Merchant.BusinessDBAName, vtName, trans.TransID);
                    else if (tranStatus == FraudXPTransactionStatus.VOID)
                        subject = string.Format("{0} | {1} Alert: Transaction ID #{2} Voided", trans.Merchant.BusinessDBAName, vtName, trans.TransID);
                    else
                        subject = string.Format("{0} | {1} Alert: Transaction ID #{2} Under Review", trans.Merchant.BusinessDBAName, vtName, trans.TransID);

                    MerchantFacade.SendEmail
                                        (
                                            subject,
                                            "",
                                            html,
                                            fromEmailAddress,
                                            toEmailAddress,
                                            "",
                                            "",
                                            new Hashtable(),
                                            trans.Merchant.MerchantAppUID,
                                            "Admin"
                                        );
                }

                //email only gets sent to customer if a valid email address is assigned, merchant checked email receipt to customer
                //or has customer receipt enabled and merchant has fraud xp alerts enabled
                if (((emailTo & FraudXPEmailTo.CUSTOMER) == FraudXPEmailTo.CUSTOMER)
                    && !string.IsNullOrEmpty(trans.BillingEmail) && string.IsNullOrEmpty(CommonUtility.Util.IsValidEmailList(trans.BillingEmail)))
                {
                    string html = GetFraudXPAlert(trans.Merchant, cc, trans.TransactionResponse.ResponseCode, tranStatus, true);
                    string subject;

                    if (tranStatus == FraudXPTransactionStatus.RELEASED)
                        subject = string.Format("Transaction ID #{0} Released", cc.TransID);
                    else if (tranStatus == FraudXPTransactionStatus.VOID)
                        subject = string.Format("Transaction ID #{0} Voided", cc.TransID);
                    else
                        subject = string.Format("Transaction ID #{0} Under Review", cc.TransID);

                    MerchantFacade.SendEmail(subject
                                                , ""
                                                , html
                                                , fromEmailAddress
                                                , trans.BillingEmail
                                                , ""
                                                , ""
                                                , new Hashtable()
                                                , trans.Merchant.MerchantAppUID
                                                , "Admin");
                }
            }
            catch
            {
                //do nothing for now. need to figure out how we want to handle exceptions
            }
        }

        //public bool DeviceCheck(CreditCardTransaction trans, string key)
        //{
        //    //Add risk parameter to enforce merchant to use blackbox
        //    //if (string.IsNullOrEmpty(trans.IovationBlackBox))
        //    //{
        //    //    trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
        //    //    trans.TransactionResponse.ResponseMessage = "MISSING DEVICE IDENTIFIER";
        //    //    return false;
        //    //}

        //    CheckTransactionResponse response = null;
        //    CheckTransaction request = null;
        //    IovationService client = null;
        //    string error = string.Empty;

        //    try
        //    {

        //        // Put user code to initialize the page here
        //        /* Test 

        //        string draUrl = "https://ci-snare.iovation.com/api/CheckTransaction";
        //        string evidUrl = "https://ci-snare.iovation.com/soap";

        //        string subscriberid = "440702";
        //        string subscriberaccount = "OLTP";
        //        string subscriberpasscode = "468HIFP6";
        //         * 
        //        */
        //        /* Live */

        //        string draUrl = ConfigurationManager.AppSettings["checktransUrl"];
        //        string evidUrl = ConfigurationManager.AppSettings["evidUrl"];

        //        string subscriberid = ConfigurationManager.AppSettings["subscriberid"];
        //        string subscriberaccount = ConfigurationManager.AppSettings["subscriberaccount"];
        //        string subscriberpasscode = ConfigurationManager.AppSettings["subscriberpasscode"];

        //        client = new IovationService(draUrl);
        //        request = new CheckTransaction();

        //        // initialize the request parameters
        //        request.accountcode = trans.Merchant.AuthPlatformMid.ToUpper() + "_" + trans.TransID.ToString();//Request.Form.Get("username");
        //        //request.accountcode = "testUserName";//Request.Form.Get("username");
        //        request.enduserip = trans.HostIPAddress; //"127.0.0.0";// Request.ServerVariables.Get("REMOTE_ADDR");
        //        request.beginblackbox = trans.IovationBlackBox; //"0400ECMrL0Y0dRQ/yoVIBnjaiulAQ1gpXgzLNsalSIkF5Fz0t1MhMYd3vOJafdvdDoYMHj6A4Tcw/50G6zloCUZZHzyeVqoVts3cQnXTTMAdPpYoHRV43bqBmGVT4SwQgZnqwyo8+BfVbZQRhO0s20UXGWGvVDjeJQittGf6yeu+pKvaBOGkizpNYwsva/waxXr1e4OeHHuvBdkiLUN3MjWTVNH0ZwSdLjssuOb+hWvNb78KtAFZAbXMb7nXIkMDoLzpjzkBem2eG2H45h40ZgWfxvCpaD7/C5JZnM4ODIhpOY345h40ZgWfxnham272li/ct8IhVId8+bn45h40ZgWfxm6LUC+nvN7K6eN8NDO/pgUdL9JCi8MJ7pdY/bA54Iu9k/61eHqTvW5OfdJx+sF9hFHrKfuw/+6DKPgYAA5xKXXZ1FYXSPHF4uwSN4f8LxosI33qxshvUFhZe1dJbdeqV46H2W0dl9AiquzxZVp0p5/JjfUl21le5qYiJ/+IO4wJFp8qFnNowQAWod+/qWBmr8j/1NfhGOZnMGfGDfMJjL3rPqZGKdbxcr6jVaLsxf4dKAdNvsJtwFxYflW/lbKKjEoS1aYSeB4Jp5P0IfCPpoMS3iz3SVhTjulzXQOAClCm/u7OlmNu3Pl7MzsdZ6/+IS7ZmqHdUWT1hRfWRY0OFYnNOlIGXHP2BqntciddKA50chYXqAo82yeme3Kq+UBkcjhtlDihlEy7QEdu2XYvr46fqEarZFjCKqZ7cqr5QGRyIKh8cj1oeYoZWyHUZkZv+/vui9F6vHpxDEjp1lQR/AsQ/P1KQDcLjf2vFnup4QVZBCJZZ23gFZzuJiO83eY+MbEqroO4wP9556W8FYbY+G0HsSevb0Ag3Y7M9kAHxqq/x4OK6mPK7TfOkROtPI9AkSw+Jld00Kp8Dsx7Cq36bgl4WzLugX9xeCIu0qFHrzkayJ3noNnjdRDEKQSw+zYBQLR4gls+ohmbIjznXsmwDl1gOo/UwxNbzRNLYeWqb/3Vd5wKa2MOre/TBhE5aqZmQwQ8LSTkyyPyXudsiRMD5cSNX9WG10ZRxOUtfz/LpAqzJRlRw2eH8bD5fWKnnpzm3FbFfKer+j4N";// Request.Form.Get("ioBB");
        //        request.subscriberid = subscriberid;
        //        request.subscriberaccount = subscriberaccount;
        //        request.subscriberpasscode = subscriberpasscode;
        //        request.type = "default";
        //        request.clientblackbox = trans.ClientIovationBlackBox;

        //        trans.IovationRequest = request;

        //        //perform check
        //        if (!string.IsNullOrEmpty(trans.IovationBlackBox))
        //        {
        //            response = client.CheckTransaction(request);
        //            trans.IovationResponse = response;

        //            //where do I store the response result for DeviceCheck??
        //            trans.SetFXPResponse(key, response.result.ToUpper());
        //        }

        //        //save results
        //        ////transactiondao.AddTransactionDetails(trans);

        //        //internal decline
        //        //perform = trans.Merchant.DeviceDeclineCodes.ToUpper().IndexOf(response.result.ToUpper()) < 0;

        //        ////if (response != null && trans.Merchant.DeviceDeclineCodes.ToUpper().IndexOf(response.result.ToUpper()) >= 0)
        //        if (response != null && trans.Merchant.FraudFilters.ContainsKey(key) && trans.Merchant.FraudFilters[key].Threshold.ToString().IndexOf(response.result.ToUpper()) >= 0) //decline if response = D or R
        //        {
        //            return false;
        //        }

        //    }
        //    catch (Exception exc)
        //    {
        //        error = "Iovation Error: " + exc.Message + ", Trace: " + exc.StackTrace;

        //        FDREmail.SendEmail("Iovation Error", error, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);

        //        //Return true to resume transaction procsssing if there is a problem with Iovation
        //    }

        //    return true;
        //}

        #endregion

        public ResponseCC AuthReversalTransaction(CreditCardTransaction trans)
        {
            bool perform = this.ValidateMerchant(trans);

            if (perform)
            {
                perform = trans.ValidateRequiredFields(); //Gateway required fields

                if (perform)
                {

                    trans = this.InitializeTransaction(trans);

                    //Added for PXP-12931
                    //Merchant with Nashville frontend and transation using visa card then we have to save the VisaSicCode to database and use it for processing
                    if (trans.Merchant.AuthPlatformUID.ToUpper().Equals(AuthorizationPlatforms.Nashville.ToUpper()) && trans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        trans.VisaSicCode = trans.Merchant.VisaSicCode;
                    }

                    if (trans.TransactionResponse.StatusID == Constant.RESULT_INVALID_TRANSACTION)
                        perform = false;
                }

                //if we're doing a void for compass or borgun platforms, we need to set the original posted
                //date in order for the auth reversal to go through successfully
                trans.OriginalPostedDate = trans.PostedDate;

                //Perform Authorization
                if (perform)
                {
                    if (trans.Merchant.GatewayModeUID.ToUpper() == "28956535-8AA8-41BC-A4C6-E5442FCAA63A"
                            && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))

                        // return bogus response (test)
                        perform = trans.ProcessTestMode();
                    else
                        perform = trans.Process(); // Call the processor and execute transaction
                }
            }


            return trans.TransactionResponse;
        }

        public bool CloseBatch(CreditCardTransaction trans)
        {

            bool perform = this.ValidateMerchant(trans);

            if (perform)
            {
                perform = trans.ValidateRequiredFields(); //Gateway required fields

                if (perform)
                {
                    if (trans.Merchant.SettlementSchedule.Trim().ToUpper() != "MANUAL")
                    {
                        perform = false;
                        trans.TransactionResponse.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                        trans.TransactionResponse.ResponseMessage = "MANUAL BATCHING IS NOT ENABLED ON YOUR ACCOUNT";
                    }

                }

                if (perform)
                    perform = transactiondao.CloseBatch(trans);


                trans.TransactionResponse.ResponseTransactionID = string.Empty;
            }


            return perform;
        }

        public ResponseCC AdjustTransaction(CreditCardTransaction trans)
        {

            bool perform = this.ValidateMerchant(trans);

            if (perform)
            {
                perform = trans.ValidateRequiredFields(); //Gateway required fields

                if (perform)
                {

                    trans = this.InitializeTransaction(trans);

                    if (trans.TransactionResponse.StatusID != Constant.RESULT_UNKNOWN)
                        perform = false;


                }

                if (perform)
                    perform = trans.Validate();  // Validate transaction

                DeclineCode dc;
                if (trans.TransactionResponse != null && trans.TransactionResponse.ResponseCode != "511"
                    && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(trans.TransactionResponse.ResponseCode, out dc))
                {
                    trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric;
                }


                if (perform)
                {
                    trans.TransactionResponse.StatusID = Constant.RESULT_SUCCESS;
                    trans.TransactionResponse.ResponseMessage = "APPROVED";

                    perform = transactiondao.UpdateTransactionResponse(trans);  // Update response information

                    //Return fields in response
                    trans.TransactionResponse.TransactionID = trans.OriginalTransID.ToString();
                    trans.TransactionResponse.CardNumber = DataLayer.Right("    " + trans.CardNumber, 4);
                    trans.TransactionResponse.TransactionAmount = trans.Amount;
                    trans.TransactionResponse.CustomerName = trans.CustomerName;
                    trans.TransactionResponse.CustomerID = trans.CustomerID;
                    trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                    trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                    trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                    trans.TransactionResponse.BillingCity = trans.BillingCity;
                    trans.TransactionResponse.BillingState = trans.BillingState;
                    trans.TransactionResponse.BillingZip = trans.BillingZip;
                    trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                    trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                    trans.TransactionResponse.BillingFax = trans.BillingFax;
                    trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                    trans.TransactionResponse.ProductDesc = trans.ProductDesc;

                    trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                    trans.TransactionResponse.ShippingAddress = trans.ShippingAddress;
                    trans.TransactionResponse.ShippingAddress2 = trans.ShippingAddress2;
                    trans.TransactionResponse.ShippingCity = trans.ShippingCity;
                    trans.TransactionResponse.ShippingState = trans.ShippingState;
                    trans.TransactionResponse.ShippingZip = trans.ShippingZip;
                    trans.TransactionResponse.ShippingCountry = trans.ShippingCountry;

                    trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                    trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                    trans.TransactionResponse.CustomInfo3 = trans.CustomInfo3;
                    trans.TransactionResponse.CustomInfo4 = trans.CustomInfo4;
                    trans.TransactionResponse.CustomInfo5 = trans.CustomInfo5;
                    trans.TransactionResponse.CustomInfo6 = trans.CustomInfo6;
                    trans.TransactionResponse.CustomInfo7 = trans.CustomInfo7;
                    trans.TransactionResponse.CustomInfo8 = trans.CustomInfo8;
                    trans.TransactionResponse.CustomInfo9 = trans.CustomInfo9;
                    trans.TransactionResponse.CustomInfo10 = trans.CustomInfo10;
                    trans.TransactionResponse.CustomInfo11 = trans.CustomInfo11;
                    trans.TransactionResponse.CustomInfo12 = trans.CustomInfo12;
                    trans.TransactionResponse.CustomInfo13 = trans.CustomInfo13;
                    trans.TransactionResponse.CustomInfo14 = trans.CustomInfo14;
                    trans.TransactionResponse.CustomInfo15 = trans.CustomInfo15;
                    trans.TransactionResponse.CustomInfo16 = trans.CustomInfo16;
                    trans.TransactionResponse.CustomInfo17 = trans.CustomInfo17;
                    trans.TransactionResponse.CustomInfo18 = trans.CustomInfo18;
                    trans.TransactionResponse.CustomInfo19 = trans.CustomInfo19;
                    trans.TransactionResponse.CustomInfo20 = trans.CustomInfo20;

                    if (trans.TransactionResponse.StatusID != Constants.RESULT_SUCCESS) //If transaction is not success suppress authcode in the response
                        trans.TransactionResponse.AuthorizationCode = string.Empty;

                }
                else
                {
                    trans.TransactionResponse.TransactionID = string.Empty;
                }

                trans.TransactionResponse.ResponseTransactionID = string.Empty;
            }
            else
            {

            }

            return trans.TransactionResponse;
        }

        public ResponseCC VoidCaptureTransaction(CreditCardTransaction trans)
        {
            bool perform = this.ValidateMerchant(trans);

            if (perform)
            {
                int parentID = trans.Merchant.ParentID;

                perform = trans.ValidateRequiredFields(); //Gateway required fields

                string storeCredentialMsg = string.Empty;

                bool isStoredCredential = false;

                //DM-851 and DM-852 - Add Flag IsCOFEnabled
                if (trans.Merchant.IsCOFEnabled)
                {
                    
                    validateStoreCredentialsIndicators(trans, ref perform, ref storeCredentialMsg, ref isStoredCredential); // Code added for PXP-10619
                    trans.IsStoredCredentialEnabled = isStoredCredential;

                    //Ani:Start: SC
                    //Recur_ID =182063 & CustomerID = 1
                    if (trans.IsStoredCredentialEnabled)
                    {
                        if (trans.InitiatedBy.ToUpper().Equals(Constants.SC_INITIATEDBY_MERCHANT))
                        {
                            if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_STORED))
                                trans.IsMIT = true;
                            else
                                trans.IsMITSubsequent = true;
                        }
                        if (trans.InitiatedBy.ToUpper().Equals(Constants.SC_INITIATEDBY_CUSTOMER))
                        {
                            if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_STORED))
                                trans.IsCIT = true;
                            else if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_USED))
                                trans.IsCITSubsequent = true;
                        }
                        if (trans.ScheduleIndicator.ToUpper().Equals(Constants.SC_SCHEDULEDTRANSINDICATOR_UNSCHEDULED))
                        {
                            if (trans.StoredCredentialsIndicator.ToUpper().Equals(Constants.SC_STOREDCREDENTIALINDICATOR_USED))
                                trans.IsUnscheduledSubsequent = true;
                            else
                                trans.IsUnscheduled = true;
                        }
                        else if (trans.ScheduleIndicator.ToUpper().Equals(Constants.SC_SCHEDULEDTRANSINDICATOR_SCHEDULED))
                            trans.IsScheduled = true;
                    }
                    //Ani: End : SC
                }


                if (!perform)
                    transactiondao.AddTransaction(trans); //save transaction for research                

                if (perform)
                {
                    trans = this.InitializeTransaction(trans);

                    //Added for PXP-12931
                    //Merchant with Nashville frontend and transation using visa card then we have to save the VisaSicCode to database and use it for processing
                    if (trans.Merchant.AuthPlatformUID.ToUpper().Equals(AuthorizationPlatforms.Nashville.ToUpper()) && trans.CardType == CardType.CT_306_VISA_04_16)
                    {
                        trans.VisaSicCode = trans.Merchant.VisaSicCode;
                    }

                    if (trans.TransactionResponse.StatusID != Constant.RESULT_UNKNOWN)
                        perform = false;
                }

                if (perform)
                    perform = trans.Validate();  // Validate transaction

                if (perform && (parentID == 42012 || parentID == 42013 || trans.MerchantID == "10979") && trans.OriginalTransTypeID != TransTypeID.CCReturn) //include 10979 for testing purposes
                {
                    //special logic for Turnkey child merchant where void amt can not yield a negative batch
                    perform = transactiondao.CheckTurnkeyVoidAllowed(int.Parse(trans.MerchantID), trans.Amount);

                    if (!perform)
                    {
                        trans.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                        trans.TransactionResponse.ResponseCode = "10";
                        trans.TransactionResponse.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                    }
                }

                if (perform)
                    perform = transactiondao.AddTransaction(trans);  // Save transaction to database 

                if (trans.TransID != 0)
                    transactiondao.AddTransactionDetails(trans);

                //if we're doing a void for compass or borgun platforms, we need to set the original posted
                //date in order for the auth reversal to go through successfully
                trans.OriginalPostedDate = trans.PostedDate;

                //Perform Authorization
                if (perform)
                {
                    if (trans.Merchant.GatewayModeUID.ToUpper() == Constants.GATEWAY_MODE_TEST
                            && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))

                        // return bogus response (test)
                        perform = trans.ProcessTestMode();
                    else
                        perform = trans.Process(); // Call the processor and execute transaction
                }

                DeclineCode dc;
                if (trans.TransactionResponse != null && trans.TransactionResponse.ResponseCode != "511"
                    && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(trans.TransactionResponse.ResponseCode, out dc))
                {
                    if (dc.CodeGeneric.Equals("520") && (!string.IsNullOrWhiteSpace(storeCredentialMsg)))
                    {
                        trans.TransactionResponse.ResponseCode = dc.CodeGeneric;
                        trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric + storeCredentialMsg; ;
                    }
                    else
                    {
                        trans.TransactionResponse.ResponseCode = dc.CodeGeneric;
                        trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric;
                    }
                }


                if (perform)
                {
                    //trans.TransactionResponse.URLPostback = trans.Merchant.URLPostback;
                    perform = transactiondao.UpdateTransactionResponse(trans);  // Update response information

                    //Return fields in response
                    trans.TransactionResponse.TransactionID = trans.TransID.ToString();
                    trans.TransactionResponse.CardNumber = DataLayer.Right("    " + trans.CardNumber, 4);
                    trans.TransactionResponse.CustomerName = trans.CustomerName;
                    trans.TransactionResponse.CustomerID = trans.CustomerID;
                    trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                    trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                    trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                    trans.TransactionResponse.BillingCity = trans.BillingCity;
                    trans.TransactionResponse.BillingState = trans.BillingState;
                    trans.TransactionResponse.BillingZip = trans.BillingZip;
                    trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                    trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                    trans.TransactionResponse.BillingFax = trans.BillingFax;
                    trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                    trans.TransactionResponse.ProductDesc = trans.ProductDesc;

                    trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                    trans.TransactionResponse.ShippingAddress = trans.ShippingAddress;
                    trans.TransactionResponse.ShippingAddress2 = trans.ShippingAddress2;
                    trans.TransactionResponse.ShippingCity = trans.ShippingCity;
                    trans.TransactionResponse.ShippingState = trans.ShippingState;
                    trans.TransactionResponse.ShippingZip = trans.ShippingZip;
                    trans.TransactionResponse.ShippingCountry = trans.ShippingCountry;

                    trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                    trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                    trans.TransactionResponse.CustomInfo3 = trans.CustomInfo3;
                    trans.TransactionResponse.CustomInfo4 = trans.CustomInfo4;
                    trans.TransactionResponse.CustomInfo5 = trans.CustomInfo5;
                    trans.TransactionResponse.CustomInfo6 = trans.CustomInfo6;
                    trans.TransactionResponse.CustomInfo7 = trans.CustomInfo7;
                    trans.TransactionResponse.CustomInfo8 = trans.CustomInfo8;
                    trans.TransactionResponse.CustomInfo9 = trans.CustomInfo9;
                    trans.TransactionResponse.CustomInfo10 = trans.CustomInfo10;
                    trans.TransactionResponse.CustomInfo11 = trans.CustomInfo11;
                    trans.TransactionResponse.CustomInfo12 = trans.CustomInfo12;
                    trans.TransactionResponse.CustomInfo13 = trans.CustomInfo13;
                    trans.TransactionResponse.CustomInfo14 = trans.CustomInfo14;
                    trans.TransactionResponse.CustomInfo15 = trans.CustomInfo15;
                    trans.TransactionResponse.CustomInfo16 = trans.CustomInfo16;
                    trans.TransactionResponse.CustomInfo17 = trans.CustomInfo17;
                    trans.TransactionResponse.CustomInfo18 = trans.CustomInfo18;
                    trans.TransactionResponse.CustomInfo19 = trans.CustomInfo19;
                    trans.TransactionResponse.CustomInfo20 = trans.CustomInfo20;
                    //Ani: DM-4385
                    trans.TransactionResponse.IsStoredCredentialEnabled = trans.IsStoredCredentialEnabled;


                    if (trans.TransactionResponse.StatusID != Constants.RESULT_SUCCESS) //If transaction is not success suppress authcode in the response
                        trans.TransactionResponse.AuthorizationCode = string.Empty;

                    if (trans.TransactionResponse.StatusID == Constants.RESULT_SUCCESS)
                    {
                        EmailReceipts(trans);
                    }

                }
                else
                {
                    trans.TransactionResponse.TransactionID = string.Empty;
                }

                //trans.TransactionResponse.TransactionID = trans.TransID > 0 ? trans.TransID.ToString() : string.Empty;

                // hide processor trans id from client
                trans.TransactionResponse.ResponseTransactionID = string.Empty;
            }

            return trans.TransactionResponse;
        }

        private bool WebsiteMonitoringCheck(CreditCardTransaction trans)
        {
            bool perform = true;

            WebsiteURL web = null;
            string url = Transaction.GetURLNoQuery(trans.URLReferrer);

            if (!trans.Merchant.WebsiteURL.TryGetValue(url.ToUpper(), out web))
            {
                trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                trans.TransactionResponse.ResponseMessage = "CONTACT MERCHANT SUPPORT. SOURCE URL IS NOT APPROVED";

                perform = false;
            }
            else
            {
                string statusid = DataAccess.DataRiskDao.SelectLastCrawl(web.URLID);

                switch (statusid)
                {
                    case "4":
                        break;
                    case "":
                        trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                        trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                        trans.TransactionResponse.ResponseMessage = "CONTACT MERCHANT SUPPORT. WEBSITE CONTENT IS NOT APPROVED.";
                        perform = false;

                        break;
                    default:
                        trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                        trans.TransactionResponse.StatusID = Constants.RESULT_INVALID_TRANSACTION;
                        trans.TransactionResponse.ResponseMessage = "CONTACT MERCHANT SUPPORT. WEBSITE CONTENT CHANGE DETECTED.";
                        perform = false;
                        break;
                }
            }

            return perform;
        }

        private void EmailReceipts(CreditCardTransaction trans)
        {
            if (trans.TransTypeID != TransTypeID.CCAuthorize &&
                trans.TransTypeID != TransTypeID.CCCharge &&
                trans.TransTypeID != TransTypeID.CCVoid &&
                trans.TransTypeID != TransTypeID.CCReturn
                )
                return;

            try
            {
                //custom receipt configuration
                ReceiptConfiguration receiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(trans.Merchant.ID));

                bool enabledCopyToCustomer = false;
                bool enabledCopyToMerchant = false;

                if (receiptConfiguration != null)
                {
                    switch (trans.TransTypeID)
                    {
                        case TransTypeID.CCAuthorize:
                        case TransTypeID.CCCharge:
                            enabledCopyToCustomer = receiptConfiguration.EnableCopyToCustomer;
                            enabledCopyToMerchant = receiptConfiguration.EnableCopyToMerchant;
                            break;
                        case TransTypeID.CCVoid:
                            enabledCopyToCustomer = receiptConfiguration.EnableVoidToCustomer;
                            enabledCopyToMerchant = receiptConfiguration.EnableVoidToMerchant;
                            break;
                        case TransTypeID.CCReturn:
                            enabledCopyToCustomer = receiptConfiguration.EnableCreditToCustomer;
                            enabledCopyToMerchant = receiptConfiguration.EnableCreditToMerchant;
                            break;
                    }

                    if ((trans.TransactionResponse != null) && (trans.TransactionResponse.StatusID == Constants.RESULT_PROVIDER_DENIAL))
                    {
                        enabledCopyToCustomer = receiptConfiguration.EnableDeclinedToCustomer;
                        enabledCopyToMerchant = receiptConfiguration.EnableDeclinedToMerchant;
                    }
                    else if (trans.StatusID == 19)
                    {
                        enabledCopyToCustomer = receiptConfiguration.EnableDeclinedToCustomer;
                        enabledCopyToMerchant = receiptConfiguration.EnableDeclinedToMerchant;
                    }
                }

                bool isValidEmail = CommonUtility.Util.IsValidEmail(trans.SendUserEmail.Trim());

                if (trans.SendEmail || enabledCopyToCustomer || enabledCopyToMerchant || isValidEmail) //determine if need to send email
                {
                    CreditCardTransaction cc = GetCCTransaction(trans.Merchant.ID, trans.TransID);

                    string fromEmailAddress = Constants.GLOBAL_EMAIL_FROM_ADDRESS;

                    string refNum = string.Empty;

                    if (!string.IsNullOrWhiteSpace(cc.ReferenceNumber))
                    {
                        refNum = ", Ref #: " + cc.ReferenceNumber.Trim();
                    }

                    string subject = string.Format("{0} Payment Receipt #{1}{2}", trans.Merchant.BusinessDBAName, cc.TransID, refNum);

                    //This is for a Private Label
                    //if (trans.Merchant.PrivateLabelUID.ToUpper() == "FB6636ED-3131-43C0-B1F5-8EE03BF67011")
                    if (CommonUtility.Util.IsValidGuid(trans.Merchant.PrivateLabelUID))
                    {
                        //eluxa: modify Private Email address to include DoNotReply@[company domain].com
                        //instead of the email address supplied by the company
                        string[] strTokens = trans.Merchant.PLEmail.Split('@');

                        if (strTokens.Length > 1)
                            fromEmailAddress = "DoNotReply@" + strTokens[1].Trim();
                        else
                            fromEmailAddress = trans.Merchant.PLEmail;
                    }

                    //ensure that we still have a From Address
                    if (fromEmailAddress.Length == 0)
                    {
                        fromEmailAddress = Constants.GLOBAL_EMAIL_FROM_ADDRESS;
                    }

                    //Email receipt to customer
                    if ((trans.SendEmail && enabledCopyToCustomer) && CommonUtility.Util.IsValidEmail(trans.BillingEmail))
                    {
                        string html = GetReceiptCustomerV2(trans.Merchant, cc, receiptConfiguration, eReceiptMedium.Email);

                        MerchantFacade.SendEmail(subject, "", html, fromEmailAddress, trans.BillingEmail, "", "", new Hashtable(), trans.Merchant.MerchantAppUID, "Admin");
                    }

                    //Email receipt to merchant
                    if (receiptConfiguration != null && enabledCopyToMerchant)
                    {
                        //string html = GetReceiptMerchant(trans.Merchant, cc); 

                        //changed on 11/19/2012: no longer using GetReceiptMerchant / using GetReceiptCustomer template for merchant as well [sabbushi]
                        string html = GetReceiptCustomerV2(trans.Merchant, cc, receiptConfiguration, eReceiptMedium.Email);

                        MerchantFacade.SendEmail
                                            (
                                                subject,
                                                "",
                                                html,
                                                receiptConfiguration.MerchantEmailCsvFrom,
                                                receiptConfiguration.MerchantEmailCsvTo,
                                                receiptConfiguration.MerchantEmailCsvCc,
                                                receiptConfiguration.MerchantEmailCsvBcc,
                                                new Hashtable(),
                                                trans.Merchant.MerchantAppUID,
                                                "Admin"
                                            );
                    }

                    //Email receipt to user
                    if (isValidEmail)
                    {
                        string html = GetReceiptMerchant(trans.Merchant, cc);

                        MerchantFacade.SendEmail(subject, "", html, fromEmailAddress, trans.SendUserEmail, "", "", new Hashtable(), trans.Merchant.MerchantAppUID, "Admin");
                    }
                }
            }
            catch
            {
                //do nothing but suppress exception
            }
        }

        public CreditCardTransaction GetCCTransaction(string MerchantID, long TransID)
        {
            return transactiondao.GetCCTransaction(MerchantID, TransID);
        }

        public CreditCardTransaction GetCCTransaction(CreditCardTransaction cc)
        {
            CreditCardTransaction trans = new CreditCardTransaction();

            bool perform = this.ValidateMerchant(cc);

            if (perform)
                perform = cc.ValidateRequiredFields(); //Gateway required fields

            if (perform)
            {
                if (cc.TransID > 0)
                {
                    trans = transactiondao.GetCCTransaction(cc.MerchantID, cc.Merchant.MerchantKey, cc.TransID);
                }
                else if (!string.IsNullOrWhiteSpace(cc.ReferenceNumber))
                {
                    Hashtable prms = new Hashtable();
                    prms.Add("@MerchantID", cc.MerchantID);
                    prms.Add("@MerchantKey", cc.Merchant.MerchantKey);
                    prms.Add("@RefID", cc.ReferenceNumber);

                    trans = transactiondao.FillCCTransaction(prms);
                }
            }

            ResponseCC response = new ResponseCC();

            if (trans != null)
            {

                trans.TransactionResponse.StatusID = 0;
                trans.TransactionResponse.TransactionID = trans.TransID.ToString();
                trans.TransactionResponse.CardNumber = DataLayer.Right("    " + trans.CardNumber, 4);
                trans.TransactionResponse.CustomerName = trans.CustomerName;
                trans.TransactionResponse.CustomerID = trans.CustomerID;
                trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                trans.TransactionResponse.BillingCity = trans.BillingCity;
                trans.TransactionResponse.BillingState = trans.BillingState;
                trans.TransactionResponse.BillingZip = trans.BillingZip;
                trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                trans.TransactionResponse.BillingFax = trans.BillingFax;
                trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                trans.TransactionResponse.TransactionAmount = trans.Amount;
                trans.TransactionResponse.AuthorizationCode = trans.AuthCode;
                trans.TransactionResponse.ResponseCode = trans.ResponseCode;
                trans.TransactionResponse.ResponseMessage = trans.ResponseMsg;
                trans.TransactionResponse.CVV2ResponseCode = trans.ResponseCVV2Msg;
                trans.TransactionResponse.CVV2ResponseMessage = trans.ResponseCVV2Desc;
                trans.TransactionResponse.AVSResponseCode = trans.ResponseAVSCode;
                trans.TransactionResponse.AVSResponseMessage = trans.ResponseAVSDesc;
                trans.TransactionResponse.ProductDesc = trans.ProductDesc;
                trans.TransactionResponse.TransType = trans.TransTypeName;
                trans.TransactionResponse.TransStatusID = trans.StatusID;
                trans.TransactionResponse.TransStatus = trans.StatusName;
                trans.TransactionResponse.VoidDate = trans.VoidDate;
                trans.TransactionResponse.SettleDate = trans.SettleDate;
                trans.TransactionResponse.RefundDate = trans.RefundDate;
                trans.TransactionResponse.TransTypeID = trans.TransTypeID;

                trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                trans.TransactionResponse.TransactionDate = trans.TransactionDate;

                if (trans.Action.Trim().Length > 5)
                    trans.TransactionResponse.Action = "";
                else
                {
                    trans.TransactionResponse.Action = trans.Action.Replace("P", "");
                }
            }
            else
            {
                trans = new CreditCardTransaction();
                trans.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                trans.TransactionResponse.ResponseCode = "612";
            }

            DeclineCode dc;
            if (trans.TransactionResponse != null && trans.TransactionResponse.ResponseCode != "511"
                && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(trans.TransactionResponse.ResponseCode, out dc))
            {
                trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric;
            }
            return trans;
        }

        public SqlDataReader GetSignature(long TransID)
        {
            return transactiondao.GetSignature(TransID);
        }

        public DataSet GetCCTransactions(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetCCTransactions(MerchantID, prms);
        }

        public CreditCardTransaction GetCCTransaction(Hashtable prms)
        {
            return transactiondao.GetCCTransaction(prms);
        }

        public DataSet GetCCRecurringTransaction(string MerchantID, Hashtable prms)
        {
            return transactiondao.GetCCRecurringTransaction(MerchantID, prms);
        }

        public CreditCardTransaction GetCCRecurringTransaction(string MerchantID, long TransID)
        {
            return transactiondao.GetCCRecurringTransaction(MerchantID, TransID);
        }

        public ResponseCC GetMerchantProfile(CreditCardTransaction trans)
        {
            bool perform = this.ValidateMerchant(trans);

            if (perform)
            {
                trans.TransactionResponse.StatusID = Constants.RESULT_SUCCESS;
                trans.TransactionResponse.ResponseMessage = Constants.RESULTMSG_SUCCESS;

                trans.TransactionResponse.MerchantDBAName = trans.Merchant.BusinessDBAName;
                trans.TransactionResponse.MerchantAddress = trans.Merchant.BusinessAddress;
                trans.TransactionResponse.MerchantZipCode = trans.Merchant.BusinessZip;
                trans.TransactionResponse.MerchantCity = trans.Merchant.BusinessCity;
                trans.TransactionResponse.MerchantState = trans.Merchant.BusinessState;
                trans.TransactionResponse.MerchantPhoneNumber = trans.Merchant.BusinessDBAPhone;
            }
            else
            {
                trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                trans.TransactionResponse.ResponseMessage = "502";
            }

            return trans.TransactionResponse;
        }

        private CreditCardTransaction InitializeTransaction(CreditCardTransaction trans)
        {
            CreditCardTransaction original = trans;
            string providerName = original.ProviderName;
            string secretKey = original.SecretKey;
            string vendorID = original.VendorID;
            //PXP-9303 anuj
            string billingMethod = original.BillingMethod.ToUpper();// PXP-14763

            string billingFirstName = string.Empty;
            string billingLastName = string.Empty;
            string customerName = string.Empty;
            string billingAddress = string.Empty;
            string billingZip = string.Empty;
            string billingCity = string.Empty;
            string billingState = string.Empty;
            string billingEmail = string.Empty;
            string billingPhone = string.Empty;
            string billingCountry = string.Empty;

            if (!string.IsNullOrEmpty(original.BillingFirstName))
                billingFirstName = original.BillingFirstName;
            if (!string.IsNullOrEmpty(original.BillingLastName))
                billingLastName = original.BillingLastName;
            if (!string.IsNullOrEmpty(original.CustomerName))
                customerName = original.CustomerName;
            if (!string.IsNullOrEmpty(original.BillingAddress))
                billingAddress = original.BillingAddress;
            if (!string.IsNullOrEmpty(original.BillingZip))
                billingZip = original.BillingZip;
            if (!string.IsNullOrEmpty(original.BillingCity))
                billingCity = original.BillingCity;
            if (!string.IsNullOrEmpty(original.BillingState))
                billingState = original.BillingState;
            if (!string.IsNullOrEmpty(original.BillingEmail))
                billingEmail = original.BillingEmail;
            if (!string.IsNullOrEmpty(original.BillingPhone))
                billingPhone = original.BillingPhone;
            if (!string.IsNullOrEmpty(original.BillingCountry))
                billingCountry = original.BillingCountry;

            switch (trans.TransTypeID)
            {
                case TransTypeID.PayPalAuth: // only used when auth'ing on a paypal order.
                case TransTypeID.PayPalVoid:
                case TransTypeID.PayPalCredit:
                case TransTypeID.PayPalCapture:
                case TransTypeID.PayPalRebill:
                case TransTypeID.CCSettle:
                case TransTypeID.CCReturn:
                case TransTypeID.CCCreditReversal:
                case TransTypeID.CCVoid:
                case TransTypeID.IsSettleCheck:
                case TransTypeID.VoidCreditCheck:
                case TransTypeID.CCAuthorizePartial:
                case TransTypeID.CCRebill:
                case TransTypeID.CCAdjust:
                    #region "Original Transaction Logic"
                    //Ani:Start:VPR
                    //06/15/2020 PXP-14123 Get Processor For ONline Refund Switch
                    iProcessor processor = ProcessorFactory.GetProcessor(trans);                    
                    if ((trans.TransTypeID.Equals(TransTypeID.CCReturn) || trans.TransTypeID.Equals(TransTypeID.CCCreditReversal) || trans.TransTypeID.Equals(TransTypeID.CCReturnBlind))
                        &&
                        (processor.GetType().Name.ToUpper().Equals(Constants.PROCESSOR_NASHVILLE)))
                    {
                        switch (trans.CardType)
                        {
                            case CardType.CT_305_MasterCard_05_16:
                            case CardType.CT_305_MasterCard_15_16:
                            case CardType.CT_305_MasterCard_36_16:
                            case CardType.CT_306_VISA_04_16:
                            case CardType.CT_302_Discover_06_16:
                            case CardType.CT_309_JCB_03_16:
                            case CardType.CT_310_Diners_03_14:
                                original.IsOnlineRefundAuth = trans.Merchant.IsOnlineRefundEnabled;                              
                                break;
                            default:
                                original.IsOnlineRefundAuth = false;
                                break;
                        }
                    }
                    //Ani:End:VPR

                    if (trans.TransID > 0)
                    {
                        original = this.GetCCTransaction(trans.MerchantID, trans.TransID);

                        if (original != null)
                        {
                            if (!string.IsNullOrEmpty(providerName))
                                original.ProviderName = providerName;
                            if (!string.IsNullOrEmpty(secretKey))
                                original.SecretKey = secretKey;
                            if (!string.IsNullOrEmpty(vendorID))
                                original.VendorID = vendorID;
                            //PXP-9303 anuj
                            if (!string.IsNullOrEmpty(billingMethod))
                                original.BillingMethod = billingMethod.ToUpper();//PXP-14763

                            //Fady VPR
                            original.OriginalPostedDate = original.PostedDate;

                            if (trans.TransTypeID.Equals(TransTypeID.CCReturn))
                            {
                                if (!string.IsNullOrEmpty(billingFirstName))
                                    original.BillingFirstName = billingFirstName;
                                if (!string.IsNullOrEmpty(billingLastName))
                                    original.BillingLastName = billingLastName;
                                if (!string.IsNullOrEmpty(customerName))
                                    original.CustomerName = customerName;
                                if (!string.IsNullOrEmpty(billingAddress))
                                    original.BillingAddress = billingAddress;
                                if (!string.IsNullOrEmpty(billingZip))
                                    original.BillingZip = billingZip;
                                if (!string.IsNullOrEmpty(billingCity))
                                    original.BillingCity = billingCity;
                                if (!string.IsNullOrEmpty(billingState))
                                    original.BillingState = billingState;
                                if (!string.IsNullOrEmpty(billingEmail))
                                    original.BillingEmail = billingEmail;
                                if (!string.IsNullOrEmpty(billingPhone))
                                    original.BillingPhone = billingPhone;
                                if (!string.IsNullOrEmpty(billingCountry))
                                    original.BillingCountry = billingCountry;
                            }
                        }

                        // we need to make sure that the the original trans type matches the current trans type.
                        if (IsPayPalTransType(trans.TransTypeID) == IsPayPalTransType(original.TransTypeID))
                        {
                            // good paypal or good credit card
                        }
                        else
                        {
                            // mismatch!!
                            original.TransactionResponse.StatusID = Constant.RESULT_SYSTEM_ERROR;
                            original.TransactionResponse.ResponseCode = "516";
                        }
                    }

                    if (original != null)
                    {


                        TransTypeID original_tt = original.TransTypeID;

                        // set incoming parameters.

                        // PAYPAL BREADCRUMB
                        //original.Profile = trans.Profile;
                        //original.Encoder = trans.Encoder;
                        original.EntryModeOriginal = original.EntryMode;
                        original.ReferenceNumber = trans.ReferenceNumber;
                        original.ClerkID = trans.ClerkID;
                        original.OriginalTransTypeID = original.TransTypeID;
                        original.TransTypeID = trans.TransTypeID;
                        original.OriginalTransID = original.TransID;
                        original.TransID = 0; // this will be set on insert into db.
                        original.OriginalTransStatusID = original.StatusID;
                        original.OriginalSettleDateTime = original.SettleDate;
                        original.Merchant = trans.Merchant;
                        original.UploadID = trans.UploadID;
                        original.CustomInfo1 = trans.CustomInfo1;
                        original.CustomInfo2 = trans.CustomInfo2;
                        original.CustomInfo3 = trans.CustomInfo3;
                        original.CustomInfo4 = trans.CustomInfo4;
                        original.CustomInfo5 = trans.CustomInfo5;
                        original.CustomInfo6 = trans.CustomInfo6;
                        original.CustomInfo7 = trans.CustomInfo7;
                        original.CustomInfo8 = trans.CustomInfo8;
                        original.CustomInfo9 = trans.CustomInfo9;
                        original.CustomInfo10 = trans.CustomInfo10;
                        original.CustomInfo11 = trans.CustomInfo11;
                        original.CustomInfo12 = trans.CustomInfo12;
                        original.CustomInfo13 = trans.CustomInfo13;
                        original.CustomInfo14 = trans.CustomInfo14;
                        original.CustomInfo15 = trans.CustomInfo15;
                        original.CustomInfo16 = trans.CustomInfo16;
                        original.CustomInfo17 = trans.CustomInfo17;
                        original.CustomInfo18 = trans.CustomInfo18;
                        original.CustomInfo19 = trans.CustomInfo19;
                        original.CustomInfo20 = trans.CustomInfo20;
                        original.MerchantIP = trans.MerchantIP;
                        original.UserCreated = trans.UserCreated;

                        //added by eluxa on 02/27/2013 for Borgun Gateway
                        // Edited by Fady Massoud to prevent resetting originalPostDate to empty
                        // if (!String.IsNullOrEmpty(trans.PostedDate.ToString()))
                        // original.OriginalPostedDate = trans.PostedDate;


                        if (trans.TransTypeID == TransTypeID.PayPalCredit
                            && original_tt == TransTypeID.PayPalAuth)
                        {
                            // in pxp, we do a credit based on the values from the original auth.
                            // in paypal, we use the transactionid from the capture
                            // look for the ResponseTransID from the capture.

                            // NOTE: this only works when you can only do at most 1 capture per auth.

                            Hashtable prms2 = new Hashtable();
                            prms2.Add("@OrigTransID", trans.TransID);
                            prms2.Add("@MerchantID", original.MerchantID);
                            prms2.Add("@StatusID", 0);
                            prms2.Add("@TransTypeID", (int)TransTypeID.PayPalCapture);
                            CreditCardTransaction cct = this.GetCCTransaction(prms2);

                            if (cct != null)
                            {
                                original.ResponseTransID = cct.ResponseTransID;
                            }
                            else
                            {
                                original.TransactionResponse.StatusID = Constant.RESULT_SYSTEM_ERROR;
                                original.TransactionResponse.ResponseCode = "505";
                            }
                        }

                        //By Chandra for PXP-10947
                        if (trans.SourceApp == "VT" && trans.TransTypeID == TransTypeID.CCVoid)
                        {
                            SetCOFforVoidTransaction(original, trans);
                        }

                        // make sure we don't lose IPN source app 
                        if (trans.SourceApp == "IPN")
                        {
                            original.SourceApp = "IPN";
                        }

                        // For partial settlement
                        switch (trans.TransTypeID) // For partial settle
                        {
                            case TransTypeID.PayPalAuth:

                                if (original.Action.Contains("A"))
                                {
                                    original.SourceApp = "order";

                                    if (trans.Amount > original.Amount)
                                    {
                                        original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                        original.TransactionResponse.ResponseCode = "611";
                                    }
                                    else
                                    {
                                        if (trans.Amount != 0)
                                        {
                                            original.OriginalAmount = original.Amount;
                                            original.Amount = trans.Amount;
                                        }
                                    }
                                }
                                break;


                            case TransTypeID.CCRebill:
                            case TransTypeID.PayPalRebill:
                                switch (original.OriginalTransTypeID)
                                {
                                    case TransTypeID.PayPalAuth:
                                    case TransTypeID.PayPalSale:
                                        //  case TransTypeID.PayPalRebill:

                                        original.TransTypeID = TransTypeID.PayPalSale;
                                        original.SourceApp = "RB";
                                        original.ClerkID = trans.ClerkID;
                                        original.PaymentMemo = trans.PaymentMemo;
                                        original.PostbackURL = trans.PostbackURL;

                                        if (trans.Amount != 0)
                                        {
                                            original.OriginalAmount = original.Amount;
                                            original.Amount = trans.Amount;
                                        }

                                        break;

                                    case TransTypeID.CCAuthorize:
                                    case TransTypeID.CCCharge:


                                        original.TransTypeID = TransTypeID.CCCharge;
                                        original.SourceApp = "RB";
                                        original.ClerkID = trans.ClerkID;
                                        //original.ReferenceNumber = trans.ReferenceNumber;
                                        //original.CustomInfo1 = trans.CustomInfo1;
                                        //original.CustomInfo2 = trans.CustomInfo2;
                                        //original.CustomInfo3 = trans.CustomInfo3;
                                        original.PaymentMemo = trans.PaymentMemo;
                                        original.PostbackURL = trans.PostbackURL;


                                        if (trans.Amount != 0)
                                        {
                                            original.OriginalAmount = original.Amount;
                                            original.Amount = trans.Amount;
                                        }

                                        break;
                                    default:
                                        if (!original.ValidateStoredCredential && !original.TransTypeID.Equals(TransTypeID.CCRebill))
                                        {
                                            original.TransactionResponse.StatusID = Constant.RESULT_SYSTEM_ERROR;
                                            original.TransactionResponse.ResponseCode = "505";
                                        }
                                        break;
                                }
                                break;
                            case TransTypeID.CCAdjust:
                            case TransTypeID.CCSettle:
                            case TransTypeID.PayPalCapture:
                                if (trans.Amount > original.OriginalAmount)
                                {

                                    List<string> liMCC = new List<string>();

                                    liMCC.Add("7372"); // take from zid 10979. (computer programming)

                                    liMCC.Add("5811"); //Catering
                                    liMCC.Add("5812"); //Restaurants
                                    liMCC.Add("5812"); //Bars
                                    liMCC.Add("5814"); //Fast Food 
                                    liMCC.Add("7230"); //Hair Salons
                                    liMCC.Add("7298"); //Health & Beauty Spas 

                                    // todo: add more MCC codes. if list grows long, move it out of here.
                                    if ((trans.Merchant.AllowTips || liMCC.Contains(trans.Merchant.SicCode))
                                            && this.UnderMaxTip(original.OriginalAmount, trans.Amount, .35m)) // 35% or below.
                                    {
                                        //original.OriginalAmount = original.Amount;
                                        original.Amount = trans.Amount;
                                    }
                                    else
                                    {
                                        if (!original.ValidateStoredCredential && !original.TransTypeID.Equals(TransTypeID.CCSettle))
                                        {
                                            original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                            original.TransactionResponse.ResponseCode = "611";
                                        }
                                    }
                                }
                                else if (trans.Amount != 0)
                                {
                                    //original.OriginalAmount = original.Amount;
                                    original.Amount = trans.Amount;
                                }

                                //can only adjust auth and sale. also action contains V or S
                                if (original.TransactionResponse.StatusID != Constant.RESULT_PROVIDER_DENIAL
                                        && trans.TransTypeID == TransTypeID.CCAdjust
                                        && !(original.TransTypeID == TransTypeID.CCAuthorize || original.TransTypeID == TransTypeID.CCCharge)
                                        && !(original.Action.Contains("V") || original.Action.Contains("S"))
                                )
                                {
                                    original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                    original.TransactionResponse.ResponseCode = "613";
                                }



                                break;
                            case TransTypeID.CCAuthorizePartial:

                                if (trans.Amount > original.TotalCreditAmount || original.TotalCreditAmount == 0)
                                {
                                    original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                    original.TransactionResponse.ResponseCode = "611";
                                }
                                else
                                {
                                    original.OriginalAmount = original.Amount;
                                    original.Amount = trans.Amount;
                                }
                                break;

                            case TransTypeID.CCReturn:
                            case TransTypeID.PayPalCredit:
                            case TransTypeID.CCCreditReversal:
                                switch (trans.SourceApp.ToUpper())
                                {
                                    case "WS": // if trans is from WebService (WS) go ahead and credit full original amount.

                                        //as per PXP-8563, we should allow Zero trans amount but not negative values.
                                        if (trans.Amount < 0.00M)
                                        {
                                            original.TransactionResponse.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                                            original.TransactionResponse.ResponseCode = "13";
                                            original.TransactionResponse.ResponseMessage = "Invalid Amount";
                                        }
                                        else
                                        {
                                            if (trans.Amount > original.TotalCreditAmount || original.TotalCreditAmount == 0)
                                            {
                                                original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                                original.TransactionResponse.ResponseCode = "611";
                                            }
                                            else
                                            {
                                                // do not do anything because original.Amount is already set
                                                //original.Amount = trans.Amount;
                                            }
                                        }
                                        break;
                                    default: // this credit could be coming from WebHost (WH) or Virtual Terminal therefore allow partial credit
                                        if (trans.Amount <= 0.00M) // if trans type is credit and client does not enter the trans amount, go ahead and credit original amount.
                                        {
                                            // Fady Massoud 11/06/2017
                                            // PXP-3402 REQ0075461: PXP API allows $0 refunds

                                            bool RaiseError = false;

                                            try
                                            {
                                                //as per PXP-8563, we should allow Zero trans amount but not negative values.
                                                if (trans.Amount == 0.00M)
                                                    Boolean.TryParse(ConfigurationManager.AppSettings["Enable_CCRefundZero_Error"].ToString(), out RaiseError);
                                                else if (trans.Amount < 0.00M)
                                                    RaiseError = true;
                                            }
                                            catch (Exception ex)
                                            {
                                            }
                                            if (RaiseError)
                                            {
                                                original.TransactionResponse.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                                                original.TransactionResponse.ResponseCode = "13";
                                                original.TransactionResponse.ResponseMessage = "Invalid Amount";
                                            }
                                            else
                                            {
                                                if (original.TotalCreditAmount == 0.00M)
                                                {
                                                    original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                                    original.TransactionResponse.ResponseCode = "611";
                                                }
                                                else
                                                {
                                                    original.Amount = original.TotalCreditAmount;// do not do anything because original.Amount is already set
                                                }
                                            }
                                        }
                                        else
                                        {

                                            // double check this logic:

                                            // since original.Amount is the max amount the client can credit (if previous credits have been executed, then original amount is the sum of all previous credits
                                            if (trans.Amount > original.TotalCreditAmount)
                                            {
                                                original.TransactionResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                                                original.TransactionResponse.ResponseCode = "611";
                                            }
                                            else if (trans.Merchant.ParentID == 42012 || trans.Merchant.ParentID == 42013 || trans.MerchantID == "10979")
                                            {
                                                //for turn key corporate accounts and 10979 internal Meritus test account for testing purposes 
                                                bool allowCredit = transactiondao.CheckTurnkeyCreditAllowed(int.Parse(trans.MerchantID), trans.Amount);

                                                if (!allowCredit)
                                                {
                                                    original.TransactionResponse.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                                                    original.TransactionResponse.ResponseCode = "10";
                                                    original.TransactionResponse.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;

                                                }
                                                else
                                                {
                                                    original.Amount = trans.Amount;
                                                }
                                            }
                                            else
                                            {
                                                if (TransTypeID.PayPalCredit == trans.TransTypeID)
                                                {
                                                    original.OriginalAmount = original.Amount;
                                                }

                                                original.Amount = trans.Amount;
                                            }
                                        }
                                        break;
                                }
                                break;
                        }


                    }
                    else
                    {
                        original = new CreditCardTransaction();
                        original.ReferenceNumber = trans.ReferenceNumber;
                        original.ClerkID = trans.ClerkID;
                        original.TransactionResponse.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                        original.TransactionResponse.ResponseMessage = "INVALID TRANSACTION";
                    }

                    break;
                    #endregion
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                case TransTypeID.CCChargeRecurring:
                case TransTypeID.CCReturnBlind:
                case TransTypeID.CCCaptureOnly:
                    trans.Amount = System.Math.Round(trans.Amount, 2);

                    trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                    trans.TransactionResponse.TransactionAmount = trans.Amount;
                    //trans.Schedule.ScheduleDate = this.SetScheduledPayment(trans.Schedule).ScheduleDate;                    
                    //trans.TransactionResponse.ScheduleDescription = "Schedule Date: " + trans.Schedule.ScheduleDate + " - " + trans.Schedule.ScheduleDescription;                                        

                    if (!string.IsNullOrEmpty(trans.CustomerID) && (string.IsNullOrEmpty(trans.CardNumber) || trans.CardNumber.IndexOf("*") >= 0))
                    {
                        Hashtable prms = new Hashtable();  // get customer card info
                        prms.Add("@CustomerID", trans.CustomerID);
                        prms.Add("@MerchantID", trans.MerchantID);

                        DataMerchantApp merchantapp = DataAccess.DataMerchantAppDao;

                        Customer c = merchantapp.GetCustomer(prms);

                        if (c != null)
                        {
                            trans.CardNumber = c.CardNumber;
                            trans.CardExpDateMMYY = string.IsNullOrWhiteSpace(trans.CardExpDateMMYY) ? c.CardExpDate : trans.CardExpDateMMYY;

                            trans.BillingFirstName = string.IsNullOrWhiteSpace(trans.BillingFirstName) ? c.BillingFirstName : trans.BillingFirstName;
                            trans.BillingLastName = string.IsNullOrWhiteSpace(trans.BillingLastName) ? c.BillingLastName : trans.BillingLastName;
                            trans.BillingPhone = string.IsNullOrWhiteSpace(trans.BillingPhone) ? c.BillingPhone : trans.BillingPhone;
                            trans.BillingFax = string.IsNullOrWhiteSpace(trans.BillingFax) ? c.BillingFax : trans.BillingFax;
                            trans.Email = string.IsNullOrWhiteSpace(trans.Email) ? c.Email : trans.Email;
                            trans.BillingAddress = string.IsNullOrWhiteSpace(trans.BillingAddress) ? c.BillingAddress : trans.BillingAddress;
                            trans.BillingCity = string.IsNullOrWhiteSpace(trans.BillingCity) ? c.BillingCity : trans.BillingCity;
                            trans.BillingState = string.IsNullOrWhiteSpace(trans.BillingState) ? c.BillingState : trans.BillingState;
                            trans.BillingZip = string.IsNullOrWhiteSpace(trans.BillingZip) ? c.BillingZip : trans.BillingZip;
                            trans.BillingCountry = string.IsNullOrWhiteSpace(trans.BillingCountry) ? c.BillingCountry : trans.BillingCountry;
                            trans.ShippingAddress = string.IsNullOrWhiteSpace(trans.ShippingAddress) ? c.ShippingAddress : trans.ShippingAddress;
                            trans.ShippingCity = string.IsNullOrWhiteSpace(trans.ShippingCity) ? c.ShippingCity : trans.ShippingCity;
                            trans.ShippingState = string.IsNullOrWhiteSpace(trans.ShippingState) ? c.ShippingState : trans.ShippingState;
                            trans.ShippingZip = string.IsNullOrWhiteSpace(trans.ShippingZip) ? c.ShippingZip : trans.ShippingZip;
                            trans.ShippingCountry = string.IsNullOrWhiteSpace(trans.ShippingCountry) ? c.ShippingCountry : trans.ShippingCountry;
                        }
                        else
                        {
                            trans.ReferenceNumber = trans.ReferenceNumber;
                            trans.TransactionResponse.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                            trans.TransactionResponse.ResponseMessage = "CUSTOMERID DOES NOT EXISTS";
                        }

                    }

                    if (CommonUtility.Util.IsValidGuid(trans.CardNumber))
                    {
                        trans.Token = DataToken.GetTokenFromMemory(trans.CardNumber);

                        if (trans.Token != null && trans.Token.IsValid)
                        {
                            trans.CardNumber = trans.Token.TrackData;
                        }
                    }

                    if (trans.PaymentTokenID > 0)
                    {
                        string cardNumber = this.GetPaymentTokenCardNo(trans.PaymentTokenID, int.Parse(trans.MerchantID));

                        if (!string.IsNullOrEmpty(cardNumber.Trim()))
                        {
                            trans.CardNumber = cardNumber;
                        }
                    }

                    if (trans.TransTypeID == TransTypeID.CCChargeRecurring && CommonUtility.Util.if_l(trans.TransID, 0) > 0)
                    {
                        // pull credit card information if transid was passed in for recurring cc charge

                        CreditCardTransaction cc = DataCreditCardTransaction.GetInstance().GetCCTransaction(trans.MerchantID, trans.TransID);

                        if (cc != null
                            && !string.IsNullOrEmpty(cc.CardNumber)
                            && !string.IsNullOrEmpty(cc.CardExpDateMMYY))
                        {
                            trans.CardExpDateMMYY = cc.CardExpDateMMYY;
                            trans.CardNumber = cc.CardNumber;

                            // we don't want to override what was passed in, but we want to pass along these values from the transid if there is nothing set.
                            trans.BillingFirstName = (string.IsNullOrWhiteSpace(trans.BillingFirstName)) ? cc.BillingFirstName : trans.BillingFirstName;
                            trans.BillingLastName = (string.IsNullOrWhiteSpace(trans.BillingLastName)) ? cc.BillingLastName : trans.BillingLastName;
                            trans.CustomerName = (string.IsNullOrWhiteSpace(trans.CustomerName)) ? cc.CustomerName : trans.CustomerName;
                            trans.BillingAddress = (string.IsNullOrWhiteSpace(trans.BillingAddress)) ? cc.BillingAddress : trans.BillingAddress;
                            trans.BillingZip = (string.IsNullOrWhiteSpace(trans.BillingZip)) ? cc.BillingZip : trans.BillingZip;
                            trans.BillingCity = (string.IsNullOrWhiteSpace(trans.BillingCity)) ? cc.BillingCity : trans.BillingCity;
                            trans.BillingState = (string.IsNullOrWhiteSpace(trans.BillingState)) ? cc.BillingState : trans.BillingState;
                            trans.BillingCountry = (string.IsNullOrWhiteSpace(trans.BillingCountry)) ? cc.BillingCountry : trans.BillingCountry;
                            trans.BillingEmail = (string.IsNullOrWhiteSpace(trans.BillingEmail)) ? cc.BillingEmail : trans.BillingEmail;
                            trans.BillingPhone = (string.IsNullOrWhiteSpace(trans.BillingPhone)) ? cc.BillingPhone : trans.BillingPhone;
                            trans.ShippingAddress = (string.IsNullOrWhiteSpace(trans.ShippingAddress)) ? cc.ShippingAddress : trans.ShippingAddress;
                            trans.ShippingAddress2 = (string.IsNullOrWhiteSpace(trans.ShippingAddress2)) ? cc.ShippingAddress2 : trans.ShippingAddress2;
                            trans.ShippingCity = (string.IsNullOrWhiteSpace(trans.ShippingCity)) ? cc.ShippingCity : trans.ShippingCity;
                            trans.ShippingState = (string.IsNullOrWhiteSpace(trans.ShippingState)) ? cc.ShippingState : trans.ShippingState;
                            trans.ShippingZip = (string.IsNullOrWhiteSpace(trans.ShippingZip)) ? cc.ShippingZip : trans.ShippingZip;
                            trans.ShippingCountry = (string.IsNullOrWhiteSpace(trans.ShippingCountry)) ? cc.ShippingCountry : trans.ShippingCountry;
                            trans.ClerkID = (string.IsNullOrWhiteSpace(trans.ClerkID)) ? cc.ClerkID : trans.ClerkID;
                            trans.ReferenceNumber = (string.IsNullOrWhiteSpace(trans.ReferenceNumber)) ? cc.ReferenceNumber : trans.ReferenceNumber;
                            trans.CustomInfo1 = (string.IsNullOrWhiteSpace(trans.CustomInfo1)) ? cc.CustomInfo1 : trans.CustomInfo1;
                            trans.CustomInfo2 = (string.IsNullOrWhiteSpace(trans.CustomInfo2)) ? cc.CustomInfo2 : trans.CustomInfo2;
                            trans.CustomInfo3 = (string.IsNullOrWhiteSpace(trans.CustomInfo3)) ? cc.CustomInfo3 : trans.CustomInfo3;
                            trans.CustomInfo4 = (string.IsNullOrWhiteSpace(trans.CustomInfo4)) ? cc.CustomInfo4 : trans.CustomInfo4;
                            trans.CustomInfo5 = (string.IsNullOrWhiteSpace(trans.CustomInfo5)) ? cc.CustomInfo5 : trans.CustomInfo5;
                            trans.CustomInfo6 = (string.IsNullOrWhiteSpace(trans.CustomInfo6)) ? cc.CustomInfo6 : trans.CustomInfo6;
                            trans.CustomInfo7 = (string.IsNullOrWhiteSpace(trans.CustomInfo7)) ? cc.CustomInfo7 : trans.CustomInfo7;
                            trans.CustomInfo8 = (string.IsNullOrWhiteSpace(trans.CustomInfo8)) ? cc.CustomInfo8 : trans.CustomInfo8;
                            trans.CustomInfo9 = (string.IsNullOrWhiteSpace(trans.CustomInfo9)) ? cc.CustomInfo9 : trans.CustomInfo9;
                            trans.CustomInfo10 = (string.IsNullOrWhiteSpace(trans.CustomInfo10)) ? cc.CustomInfo10 : trans.CustomInfo10;
                            trans.CustomInfo11 = (string.IsNullOrWhiteSpace(trans.CustomInfo11)) ? cc.CustomInfo11 : trans.CustomInfo11;
                            trans.CustomInfo12 = (string.IsNullOrWhiteSpace(trans.CustomInfo12)) ? cc.CustomInfo12 : trans.CustomInfo12;
                            trans.CustomInfo13 = (string.IsNullOrWhiteSpace(trans.CustomInfo13)) ? cc.CustomInfo13 : trans.CustomInfo13;
                            trans.CustomInfo14 = (string.IsNullOrWhiteSpace(trans.CustomInfo14)) ? cc.CustomInfo14 : trans.CustomInfo14;
                            trans.CustomInfo15 = (string.IsNullOrWhiteSpace(trans.CustomInfo15)) ? cc.CustomInfo15 : trans.CustomInfo15;
                            trans.CustomInfo16 = (string.IsNullOrWhiteSpace(trans.CustomInfo16)) ? cc.CustomInfo16 : trans.CustomInfo16;
                            trans.CustomInfo17 = (string.IsNullOrWhiteSpace(trans.CustomInfo17)) ? cc.CustomInfo17 : trans.CustomInfo17;
                            trans.CustomInfo18 = (string.IsNullOrWhiteSpace(trans.CustomInfo18)) ? cc.CustomInfo18 : trans.CustomInfo18;
                            trans.CustomInfo19 = (string.IsNullOrWhiteSpace(trans.CustomInfo19)) ? cc.CustomInfo19 : trans.CustomInfo19;
                            trans.CustomInfo20 = (string.IsNullOrWhiteSpace(trans.CustomInfo20)) ? cc.CustomInfo20 : trans.CustomInfo20;
                            trans.PaymentMemo = (string.IsNullOrWhiteSpace(trans.PaymentMemo)) ? cc.PaymentMemo : trans.PaymentMemo;

                            trans.TaxAmount = (string.IsNullOrWhiteSpace(trans.TaxAmount)) ? cc.TaxAmount : trans.TaxAmount;
                            trans.FreightAmount = (string.IsNullOrWhiteSpace(trans.FreightAmount)) ? cc.FreightAmount : trans.FreightAmount;
                            trans.DutyAmount = (string.IsNullOrWhiteSpace(trans.DutyAmount)) ? cc.DutyAmount : trans.DutyAmount;


                        }

                    }

                    break;



                default:

                    break;
            }

            return original;
        }

        private bool UnderMaxTip(decimal original_amount, decimal total_with_tip, decimal max_percentage)
        {
            return (((total_with_tip - original_amount) / original_amount) <= max_percentage);
        }

        private DateTime SetMonthlyTheOption(Schedule schedule)
        {
            DateTime StartDate = new DateTime(Convert.ToDateTime(schedule.StartDate).Year, Convert.ToDateTime(schedule.StartDate).Month, 1); // assumption

            DateTime currentDate = StartDate;

            for (int day = 0; day < 7; day++)
            {
                currentDate = StartDate.AddDays(day);

                if (currentDate.DayOfWeek.ToString().Equals(schedule.WeekdayOption.ToString()))
                {
                    for (int aday = 1; aday < (int)schedule.WeekOption; aday++)
                    {
                        currentDate = currentDate.AddDays(7);
                    }

                    if (currentDate.Month != StartDate.Month)
                        currentDate = currentDate.AddDays(-7);

                    break;
                }
            }

            //schedule.ScheduleDate = currentDate.Date.ToString();

            return currentDate;
        }

        public static bool IsPayPalRebillEnabled(Transaction trans)
        {
            bool ret = false;

            if (trans != null)
            {
                if (trans.PayPalBillingIDDisabled == false
                    && !string.IsNullOrEmpty(trans.PayPalBillingID)
                    && trans.PayPalBillingID.Length > 5
                    && !string.IsNullOrEmpty(trans.PayPalEmail)
                    && CommonUtility.Util.IsValidEmail(trans.PayPalEmail))
                {
                    ret = true;
                }
            }

            return ret;
        }

        private ResponseCC IPNPayPalVoid(Notifications objN, long trans_id)
        {
            ResponseCC response = null;

            CreditCardTransaction trans = this.GetTransWithMerchant(trans_id);

            if (trans != null)
            {
                CreditCardTransaction cc = new CreditCardTransaction();

                cc.Merchant = trans.Merchant;
                cc.MerchantID = trans.MerchantID;
                cc.MerchantKey = trans.MerchantKey;

                cc.Amount = CommonUtility.Util.if_dec(CommonUtility.Util.if_di(objN.DiPost, "mc_gross"), trans.Amount);

                cc.TransID = trans.TransID;
                cc.TransTypeID = TransTypeID.PayPalVoid;
                cc.EntryMode = Constant.ENTRYMODE_MANUAL;
                cc.ClerkID = string.Empty;
                cc.ReferenceNumber = string.Empty;
                cc.SourceApp = "IPN";
                response = this.VoidCaptureTransaction(cc);
            }

            return response;
        }

        private ResponseCC IPNPayPalRefund(Notifications objN, long trans_id)
        {
            ResponseCC response = null;

            CreditCardTransaction trans = this.GetTransWithMerchant(trans_id);

            if (trans != null)
            {
                CreditCardTransaction cc = new CreditCardTransaction();

                cc.Merchant = trans.Merchant;
                cc.MerchantID = trans.MerchantID;
                cc.MerchantKey = trans.MerchantKey;

                // paypal will send a negative number if it's a refund
                cc.Amount = CommonUtility.Util.if_dec(CommonUtility.Util.if_di(objN.DiPost, "mc_gross"), trans.Amount);

                if (cc.Amount < 0)
                {
                    // transactions only process positive numbers.
                    cc.Amount = cc.Amount * -1;
                }

                cc.TransID = trans.TransID;
                cc.TransTypeID = TransTypeID.PayPalCredit;
                cc.EntryMode = Constant.ENTRYMODE_MANUAL;
                cc.ClerkID = string.Empty;
                cc.ReferenceNumber = string.Empty;
                cc.SourceApp = "IPN";
                response = this.AddTransaction(cc);
            }
            return response;
        }

        private ResponseCC IPNPayPalCapture(Notifications objN, long trans_id)
        {
            ResponseCC response = null;

            CreditCardTransaction trans = this.GetTransWithMerchant(trans_id);

            if (trans != null)
            {

                // paypal capture
                CreditCardTransaction cc = new CreditCardTransaction();

                cc.Merchant = trans.Merchant;
                cc.MerchantID = trans.MerchantID;
                cc.MerchantKey = trans.MerchantKey;

                cc.TransID = trans.TransID;

                // todo: tie this back to the NotificationID

                cc.Amount = CommonUtility.Util.if_dec(CommonUtility.Util.if_di(objN.DiPost, "mc_gross"), trans.Amount);

                cc.TransTypeID = TransTypeID.PayPalCapture;
                cc.EntryMode = Constant.ENTRYMODE_MANUAL;
                cc.ClerkID = string.Empty;
                cc.ReferenceNumber = string.Empty;
                cc.SourceApp = "IPN";
                response = this.VoidCaptureTransaction(cc);
            }


            return response;
        }

        private ResponseCC IPNPayPalComplete(Notifications objN, long trans_id)
        {
            ResponseCC response = null;

            CreditCardTransaction trans = this.GetTransWithMerchant(trans_id);

            if (trans != null)
            {
                if (trans.TransactionResponse == null)
                {
                    trans.TransactionResponse = new ResponseCC();
                }

                trans.TransactionResponse.HostMessage = "NotificationID=" + objN.ID.ToString();
                trans.TransactionResponse.StatusID = PaymentXP.BusinessObjects.Constant.RESULT_SUCCESS;

                if (DataCreditCardTransaction.GetInstance().UpdateTransaction(trans))
                {
                    response = new ResponseCC();
                    response.StatusID = Constants.RESULT_SUCCESS;
                }
            }
            return response;
        }

        private ResponseCC IPNPayPalFailed(Notifications objN, long trans_id)
        {

            ResponseCC response = null;

            CreditCardTransaction trans = this.GetTransWithMerchant(trans_id);

            if (trans != null)
            {

                if (trans.TransactionResponse == null)
                {
                    trans.TransactionResponse = new ResponseCC();
                }

                trans.TransactionResponse.HostMessage = "NotificationID=" + objN.ID.ToString();
                trans.TransactionResponse.StatusID = PaymentXP.BusinessObjects.Constant.RESULT_INVALID_TRANSACTION;

                if (DataCreditCardTransaction.GetInstance().UpdateTransaction(trans))
                {
                    response = new ResponseCC();
                    response.StatusID = Constants.RESULT_SUCCESS;
                }
            }

            return response;

        }

        private CreditCardTransaction GetTransWithMerchant(long trans_id)
        {
            CreditCardTransaction trans = null;

            if (trans_id > 0)
            {
                // pull transactions
                Hashtable prms = new Hashtable();
                prms.Add("@TransID", trans_id);
                trans = DataCreditCardTransaction.GetInstance().GetCCTransaction(prms);

                // get merchant
                prms = new Hashtable();
                prms.Add("@ID", trans.MerchantID);

                // fill transaction with merchant info
                trans.Merchant = DataMerchantApp.GetInstance().FillMerchantApp(prms);
                trans.MerchantID = trans.Merchant.ID;
                trans.MerchantKey = trans.Merchant.MerchantKey;
            }

            return trans;
        }

        public void HandlePayPalIPN(Notifications objN)
        {
            // ---PAYMENT_STATUS:
            //Canceled_Reversal
            //Completed
            //Denied
            //Expired
            //Failed
            //In-Progress
            //Partially_Refunded
            //Pending
            //Processed
            //Refunded
            //Reversed
            //Voided

            // get transaction if invoice number was sent.
            string str_trans_id = CommonUtility.Util.if_di(objN.DiPost, "invoice").ToLower();
            string payment_type = CommonUtility.Util.if_di(objN.DiPost, "payment_type").ToLower();
            string payment_status = CommonUtility.Util.if_di(objN.DiPost, "payment_status").ToLower();
            long trans_id = 0;

            ResponseCC objResp = null;
            NotificationStatus eNS = NotificationStatus.New;

            if (!string.IsNullOrEmpty(str_trans_id) && CommonUtility.Util.IsValidLong(str_trans_id))
            {
                trans_id = Convert.ToInt64(str_trans_id);
            }

            if (payment_type == "echeck")
            {
                switch (payment_status)
                {
                    case "canceled_reversal":
                        //Canceled_Reversal: A reversal has been canceled. For example, 
                        //you won a dispute with the customer, and the funds for the transaction 
                        //that was reversed have been returned to you.

                        // like a chargeback type 2

                        // we we dont handle this for now.
                        // closest equivalent would be adding a new sales transaction?

                        break;

                    case "in-progress":
                        break;

                    case "pending":
                        //Pending: The payment is pending. See pending_reason for more information.
                        break;

                    case "partially_refunded":
                    case "refunded":
                        objResp = this.IPNPayPalRefund(objN, trans_id);
                        break;

                    case "processed":
                        //Processed: A payment has been accepted.
                        objResp = IPNPayPalComplete(objN, trans_id);
                        break;

                    case "reversed":
                        //Reversed: A payment was reversed due to a chargeback or other type of reversal. 
                        //The funds have been removed from your account balance and returned to the buyer. 
                        //The reason for the reversal is specified in the ReasonCode element.
                        // like chargeback type 1
                        objResp = this.IPNPayPalRefund(objN, trans_id);
                        break;

                    case "voided":
                        objResp = this.IPNPayPalVoid(objN, trans_id);
                        break;

                    case "completed":
                        //Completed: The payment has been completed, and the funds have been 
                        //added successfully to your account balance.
                        objResp = this.IPNPayPalComplete(objN, trans_id);
                        break;

                    case "denied":

                        //Denied: You denied the payment. This happens only if the payment was
                        //previously pending because of possible reasons described for the 
                        //pending_reason variable or the Fraud_Management_Filters_x variable.

                        // sale is initiated, merchant initiates a refund from paypal, or a cancel!!
                        objResp = this.IPNPayPalFailed(objN, trans_id);

                        break;

                    case "expired":

                        // This authorization has expired and cannot be captured.
                        objResp = this.IPNPayPalFailed(objN, trans_id);
                        break;

                    case "failed":

                        //Failed: The payment has failed. This happens only if the payment was made from your customer�s bank account.
                        objResp = this.IPNPayPalFailed(objN, trans_id);
                        break;
                }

            }
            else if (payment_type == "instant")
            {

                switch (payment_status)
                {
                    case "canceled_reversal":
                    case "denied":
                    case "expired":
                    case "failed":
                    case "in-progress":
                    case "pending":
                    case "processed":
                    case "reversed":
                        break;

                    case "completed":
                        objResp = this.IPNPayPalCapture(objN, trans_id);
                        break;

                    case "refunded":
                    case "partially_refunded":

                        objResp = this.IPNPayPalRefund(objN, trans_id);
                        break;

                    case "voided":
                        objResp = this.IPNPayPalVoid(objN, trans_id);
                        break;
                }
            }

            if (objResp == null)
            {
                eNS = NotificationStatus.Ignored;
            }
            else if (objResp.StatusID == Constants.RESULT_SUCCESS)
            {
                eNS = NotificationStatus.Processed;
            }
            else
            {
                eNS = NotificationStatus.Error;
            }

            if (eNS != NotificationStatus.New)
            {
                objN.StatusID = (int)eNS;
                DataNotifications.UpdateNotifications(objN);
            }
        }

        public bool ReleaseTransaction(CreditCardTransaction trans)
        {
            return ReleaseTransaction(trans, 0);
        }

        public bool ReleaseTransaction(CreditCardTransaction trans, long autoReviewId)
        {
            bool ret = false;

            if (trans != null
                && (trans.TransTypeID == TransTypeID.CCCharge || trans.TransTypeID == TransTypeID.CCAuthorize)
                && trans.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_REVIEW
                )
            {

                trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID));

                //if (trans.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_CANCELLATION || trans.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_PENDING_CANCELLATION) // Cancelled Status                
                //{
                //    trans.TransactionResponse.ResponseMessage = "MERCHANT IS NOT ACTIVE";
                //    return false;
                //}

                if (trans.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_CANCELLATION) // Cancelled Status                
                {
                    trans.TransactionResponse.ResponseMessage = "MERCHANT IS NOT ACTIVE";
                    return false;
                }

                trans.ReleaseDate = DateTime.Now;

                // do we want to make this a little more generic?
                ret = DataCreditCardTransaction.GetInstance().UpdateTransactionRelease(trans);

                if (ret && DataCreditCardTransaction.GetInstance().AddFraudXPTransaction(trans, FraudXPEmailTo.NONE, autoReviewId))
                {
                    //send email notification on release if merchant alert for fraudxp is enabled and FXPTransaction
                    //email to flag is set to merchant and/or customer

                    //get merchant alert
                    MerchantAlerts alert;

                    //load merchant alerts
                    trans.Merchant.MerchantAlerts = DataAccess.DataAgentDao.LoadMerchantAlerts(trans.MerchantID, ePortals.PAYMENTXP);

                    //gotta read configuration for alerts from the MerchantApp.MerchantAlerts property to see if the merchant is
                    //configured to receive alerts in real time for fxp.
                    if (trans.Merchant.MerchantAlerts.TryGetValue(Alerts.FraudXPReview.GetHashCode(), out alert) && alert.Checked)
                    {
                        //need to retrieve 
                        DataCreditCardTransaction.GetInstance().GetFraudXPDetails(trans);

                        //send it!
                        if (trans.FraudXPUserEmail != FraudXPEmailTo.NONE)
                            EmailFraudXPAlert(trans, alert.EmailTo, FraudXPTransactionStatus.RELEASED, trans.FraudXPUserEmail);
                    }
                }
            }

            return ret;
        }

        public bool OverrideTransaction(CreditCardTransaction trans, int userID)
        {
            bool ret = false;

            if (trans != null
                && (trans.TransTypeID == TransTypeID.CCCharge || trans.TransTypeID == TransTypeID.CCAuthorize)
                && trans.StatusID == PaymentXP.BusinessObjects.Constant.RESULT_PROVIDER_DENIAL)
            {
                //treat the overridden transaction as a rebill
                trans.TransTypeID = TransTypeID.CCRebill;

                //need to call get merchant app to populate the merchant key
                trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID));
                trans.MerchantKey = trans.Merchant.MerchantKey;

                bool perform = this.ValidateMerchant(trans);

                if (perform)
                {
                    perform = trans.ValidateRequiredFields(); //Gateway required fields

                    if (!perform)
                        transactiondao.AddTransaction(trans); //save transaction for research  

                    if (perform)
                    {
                        trans = this.InitializeTransaction(trans);

                        //Added for PXP-12931
                        //Merchant with Nashville frontend and transation using visa card then we have to save the VisaSicCode to database and use it for processing
                        if (trans.Merchant.AuthPlatformUID.ToUpper().Equals(AuthorizationPlatforms.Nashville.ToUpper()) && trans.CardType == CardType.CT_306_VISA_04_16)
                        {
                            trans.VisaSicCode = trans.Merchant.VisaSicCode;
                        }

                        if (trans.TransactionResponse.StatusID != Constant.RESULT_UNKNOWN)
                        {
                            perform = false;
                        }
                    }

                    //PreTransCheck
                    if (perform)
                        perform = trans.Validate();  // Validate transaction

                    if (perform && trans.TransactionItems != null && trans.TransactionItems.Count > 0)
                        trans.HasItems = true;

                    if (perform)
                        perform = transactiondao.AddTransaction(trans);  // Save transaction to database 

                    if (trans.TransID != 0)
                    {
                        transactiondao.AddTransactionDetails(trans);

                        if (trans.HasItems)
                            transactiondao.AddTransactionItems(trans.TransactionItems, trans.TransID);
                    }

                    //Perform Authorization
                    if (perform)
                    {
                        if (trans.Merchant.GatewayModeUID.ToUpper() == "28956535-8AA8-41BC-A4C6-E5442FCAA63A"
                                && !CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))

                            // return bogus response (test)
                            perform = trans.ProcessTestMode();
                        else
                            perform = trans.Process(); // Call the processor and execute transaction
                    }

                    //eluxa 06/24/2013: map platform specific Decline, AVS, CVV2 response codes. we need to 
                    //run this before running PostAuthCheck so that we can return the corresponding
                    //generic code to the user
                    MapPlatformResponseCodes(trans);

                    DeclineCode dc;

                    if (trans.TransactionResponse != null && trans.TransactionResponse.ResponseCode != "511"
                        && DataCreditCardTransaction.GetDeclineCodes().TryGetValue(trans.TransactionResponse.ResponseCode, out dc))
                    {
                        //trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, trans.TransactionResponse.ResponseMessage);
                        //eluxa: changed to descriptiongeneric because incorrect response message was being displayed in relation to response code as a result of FXP rules
                        //placing transactions in review or decline when the transaction is approved on the gateway side
                        trans.TransactionResponse.HostMessage = string.Format("{0} - {1}", trans.TransactionResponse.ResponseCode, dc.DeclineDescriptionGeneric);
                        trans.TransactionResponse.ResponseCode = dc.CodeGeneric;
                        trans.TransactionResponse.ResponseMessage = dc.DeclineDescriptionGeneric;
                    }

                    if (trans.TransID > 0)
                    {
                        // Update response information
                        perform = transactiondao.UpdateTransactionResponse(trans);

                        //Return fields in response
                        trans.TransactionResponse.TransactionID = trans.TransID.ToString();
                        trans.TransactionResponse.CardNumber = DataLayer.Right("    " + trans.CardNumber, 4);
                        trans.TransactionResponse.CustomerName = trans.CustomerName;
                        trans.TransactionResponse.CustomerID = trans.CustomerID;
                        trans.TransactionResponse.BillingFirstName = trans.BillingFirstName;
                        trans.TransactionResponse.BillingLastName = trans.BillingLastName;
                        trans.TransactionResponse.BillingAddress = trans.BillingAddress;
                        trans.TransactionResponse.BillingCity = trans.BillingCity;
                        trans.TransactionResponse.BillingState = trans.BillingState;
                        trans.TransactionResponse.BillingZip = trans.BillingZip;
                        trans.TransactionResponse.BillingCountry = trans.BillingCountry;
                        trans.TransactionResponse.BillingPhone = trans.BillingPhone;
                        trans.TransactionResponse.BillingFax = trans.BillingFax;
                        trans.TransactionResponse.BillingEmail = trans.BillingEmail;
                        trans.TransactionResponse.ProductDesc = trans.ProductDesc;

                        trans.TransactionResponse.ReferenceNumber = trans.ReferenceNumber;
                        trans.TransactionResponse.ShippingAddress = trans.ShippingAddress;
                        trans.TransactionResponse.ShippingAddress2 = trans.ShippingAddress2;
                        trans.TransactionResponse.ShippingCity = trans.ShippingCity;
                        trans.TransactionResponse.ShippingState = trans.ShippingState;
                        trans.TransactionResponse.ShippingZip = trans.ShippingZip;
                        trans.TransactionResponse.ShippingCountry = trans.ShippingCountry;

                        trans.TransactionResponse.CustomInfo1 = trans.CustomInfo1;
                        trans.TransactionResponse.CustomInfo2 = trans.CustomInfo2;
                        trans.TransactionResponse.CustomInfo3 = trans.CustomInfo3;
                        trans.TransactionResponse.CustomInfo4 = trans.CustomInfo4;
                        trans.TransactionResponse.CustomInfo5 = trans.CustomInfo5;
                        trans.TransactionResponse.CustomInfo6 = trans.CustomInfo6;
                        trans.TransactionResponse.CustomInfo7 = trans.CustomInfo7;
                        trans.TransactionResponse.CustomInfo8 = trans.CustomInfo8;
                        trans.TransactionResponse.CustomInfo9 = trans.CustomInfo9;
                        trans.TransactionResponse.CustomInfo10 = trans.CustomInfo10;
                        trans.TransactionResponse.CustomInfo11 = trans.CustomInfo11;
                        trans.TransactionResponse.CustomInfo12 = trans.CustomInfo12;
                        trans.TransactionResponse.CustomInfo13 = trans.CustomInfo13;
                        trans.TransactionResponse.CustomInfo14 = trans.CustomInfo14;
                        trans.TransactionResponse.CustomInfo15 = trans.CustomInfo15;
                        trans.TransactionResponse.CustomInfo16 = trans.CustomInfo16;
                        trans.TransactionResponse.CustomInfo17 = trans.CustomInfo17;
                        trans.TransactionResponse.CustomInfo18 = trans.CustomInfo18;
                        trans.TransactionResponse.CustomInfo19 = trans.CustomInfo19;
                        trans.TransactionResponse.CustomInfo20 = trans.CustomInfo20;

                        trans.TransactionResponse.EncodeResponse = trans.EncodeResponse;

                        if (trans.TransactionResponse.StatusID != Constants.RESULT_SUCCESS) //If transaction is not success suppress authcode in the response
                        {
                            trans.TransactionResponse.AuthorizationCode = string.Empty;
                        }

                        if (trans.TransactionResponse.StatusID == Constants.RESULT_SUCCESS
                            || trans.TransactionResponse.StatusID == Constants.RESULT_PROVIDER_DENIAL)
                        {
                            EmailReceipts(trans); //email receipt for successful or declined transactions
                        }
                    }
                }

                ret = DataCreditCardTransaction.GetInstance().OverrideDeclinedTrans(trans.OriginalTransID, userID);
            }

            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="trans"></param>
        /// <param name="originalTransId"></param>
        /// <param name="voidedBy"></param>
        /// <returns></returns>
        public bool UpdateVoidTransaction(CreditCardTransaction trans, long originalTransId, string voidedBy)
        {
            return UpdateVoidTransaction(trans, originalTransId, voidedBy, 0);
        }

        public bool UpdateVoidTransaction(CreditCardTransaction trans, long originalTransId, string voidedBy, long autoReviewId)
        {
            bool ret = false;

            if (trans != null
                && (trans.TransTypeID == TransTypeID.CCVoid))
            {
                trans.TransID = originalTransId;
                trans.VoidDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                trans.VoidedByUser = voidedBy;

                ret = DataCreditCardTransaction.GetInstance().UpdateTransactionVoid(trans);

                //need to load fxp details
                DataCreditCardTransaction.GetInstance().GetFraudXPDetails(trans);

                if (ret && DataCreditCardTransaction.GetInstance().AddFraudXPTransaction(trans, FraudXPEmailTo.NONE, autoReviewId))
                {
                    //get merchant alert
                    MerchantAlerts alert;

                    trans.Merchant = merchantdao.GetMerchantApp(Int32.Parse(trans.MerchantID));

                    //load merchant alerts
                    trans.Merchant.MerchantAlerts = DataAccess.DataAgentDao.LoadMerchantAlerts(trans.MerchantID, ePortals.PAYMENTXP);

                    //gotta read configuration for alerts from the MerchantApp.MerchantAlerts property to see if the merchant is
                    //configured to receive alerts in real time for fxp.
                    if (trans.Merchant.MerchantAlerts.TryGetValue(Alerts.FraudXPReview.GetHashCode(), out alert) && alert.Checked)
                    {
                        //need to retrieve 
                        DataCreditCardTransaction.GetInstance().GetFraudXPDetails(trans);

                        //send it!
                        if (trans.FraudXPUserEmail != FraudXPEmailTo.NONE)
                            EmailFraudXPAlert(trans, alert.EmailTo, FraudXPTransactionStatus.VOID, trans.FraudXPUserEmail);
                    }
                }


            }

            return ret;
        }


        #region AVS/CVV2 Mapping Methods

        private void MapPlatformResponseCodes(CreditCardTransaction trans)
        {
            Log.InfoFormat("[{0}]  INSIDE MapPlatformResponseCodes", trans.LogRequestID);
            Log.InfoFormat("[{0}]  map response codes if any ...", trans.LogRequestID);

            //map response codes if any
            if (trans.Merchant != null
                && DataCreditCardTransaction.PlatformDeclineCodes.ContainsKey(trans.Merchant.AuthPlatformUID)
                && trans.TransactionResponse != null
                && DataCreditCardTransaction.PlatformDeclineCodes[trans.Merchant.AuthPlatformUID].ContainsKey(trans.TransactionResponse.ResponseCode))
            {
                trans.TransactionResponse.ResponseCode = DataCreditCardTransaction.PlatformDeclineCodes[trans.Merchant.AuthPlatformUID][trans.TransactionResponse.ResponseCode];
            }

            Log.InfoFormat("[{0}]  map cvv2 codes if any ...", trans.LogRequestID);
            //map cvv2 response codes if any
            if (trans.Merchant != null
                && DataCreditCardTransaction.CVV2MappedCodes.ContainsKey(trans.Merchant.AuthPlatformUID)
                && trans.TransactionResponse != null
                && DataCreditCardTransaction.CVV2MappedCodes[trans.Merchant.AuthPlatformUID].ContainsKey(trans.TransactionResponse.CVV2ResponseCode))
            {
                trans.TransactionResponse.CVV2ResponseCode = DataCreditCardTransaction.CVV2MappedCodes[trans.Merchant.AuthPlatformUID][trans.TransactionResponse.CVV2ResponseCode];
            }

            Log.InfoFormat("[{0}]  map avs codes if any ...", trans.LogRequestID);
            //map avs response codes if any
            if (trans.Merchant != null
                && DataCreditCardTransaction.AVSMappedCodes.ContainsKey(trans.Merchant.AuthPlatformUID)
                && trans.TransactionResponse != null
                && DataCreditCardTransaction.AVSMappedCodes[trans.Merchant.AuthPlatformUID].ContainsKey(trans.TransactionResponse.AVSResponseCode))
            {
                trans.TransactionResponse.AVSResponseCode = DataCreditCardTransaction.AVSMappedCodes[trans.Merchant.AuthPlatformUID][trans.TransactionResponse.AVSResponseCode];
            }

            if (trans.IsCardTypeDisabled)
            {
                trans.TransactionResponse.ResponseCode = "503";
                trans.TransactionResponse.ResponseMessage = "INVALID CARD NUMBER";
            }

            Log.InfoFormat("[{0}]  INSIDE MapPlatformResponseCodes Complete", trans.LogRequestID);

        }

        #endregion

        #region Receipt_Customer

        public enum eReceiptMedium : int
        {
            Email = 1,
            StandardPaper = 2,
            ThermalPaper = 3
        }

        /// <summary>
        /// defaults to standard paper format.
        /// </summary>
        /// <param name="merchantApp"></param>
        /// <param name="creditCardTransaction"></param>
        /// <param name="receiptConfiguration"></param>
        /// <returns></returns>
        public string GetReceiptCustomerV2(MerchantApp merchantApp, CreditCardTransaction creditCardTransaction, ReceiptConfiguration receiptConfiguration)
        {
            return this.GetReceiptCustomerV2(merchantApp, creditCardTransaction, receiptConfiguration, eReceiptMedium.Email);
        }

        public string GetReceiptCustomerV2(MerchantApp merchantApp, CreditCardTransaction creditCardTransaction, ReceiptConfiguration receiptConfiguration, eReceiptMedium eRM)
        {
            string finalhtml = "";

            try
            {

                string final_address_billing = "";
                string final_address_shipping = "";

                if (receiptConfiguration == null)
                {
                    receiptConfiguration = GetDefaultReceiptConfiguration();
                }

                // construct our template dictionary
                Dictionary<string, string> di = new Dictionary<string, string>();
                di["phLogo"] = this.BuildImage(merchantApp, eRM);
                di["phHeader"] = this.BuildHeader(receiptConfiguration, merchantApp, eRM);
                di["phMerchantInfo"] = this.BuildAddressMerchant(merchantApp, eRM);
                di["phList"] = this.BuildBody(creditCardTransaction, merchantApp, eRM, ref final_address_billing, ref final_address_shipping);
                di["phBillingAddress"] = this.BuildAddressBilling(final_address_billing, eRM);
                di["phShippingAddress"] = this.BuildAddressShipping(final_address_shipping, eRM);
                di["phSignature"] = this.BuildSignature(receiptConfiguration, eRM);
                di["phFooter"] = this.BuildFooter(receiptConfiguration, eRM);

                // init our template object, and fill.
                CommonUtility.Template t = new Template();
                MPSEmailTemplate Template = null;
                switch (eRM)
                {
                    case eReceiptMedium.StandardPaper:
                        Template = DataMPSEmailTemplate.Instance.GetTemplate("ReceiptConfigurationStandard");
                        break;

                    case eReceiptMedium.ThermalPaper:
                        Template = DataMPSEmailTemplate.Instance.GetTemplate("ReceiptConfigurationThermal");
                        break;

                    default:  // email
                        Template = DataMPSEmailTemplate.Instance.GetTemplate("ReceiptConfiguration");
                        break;
                }


                t.getTemplateAndFill_FromString(Template.Content, di, ref finalhtml);

            }
            catch (Exception ex)
            {
                string zid = "";

                if (merchantApp != null)
                {
                    zid = merchantApp.ID;
                }

                CommonUtility.Email.SendEmail("Receipt Generation Error", "ZID: " + zid + " Message:" + ex.Message, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
            }

            return finalhtml;
        }

        public static ReceiptConfiguration GetDefaultReceiptConfiguration()
        {
            ReceiptConfiguration r = new ReceiptConfiguration();

            //2015/02/05 - turn off copty to customer and merchant by default 
            //per request of Aaron Burns because receipts were being sent out 
            //by default to customers for high risk merchants which Brittney
            //Amos did not want to happen
            r.EnableCopyToCustomer = false;
            r.EnableCopyToMerchant = false;
            r.EnableVoidToCustomer = false;
            r.EnableVoidToMerchant = false;
            r.EnableCreditToCustomer = false;
            r.EnableCreditToMerchant = false;
            r.EnableDeclinedToCustomer = false;
            r.EnableDeclinedToMerchant = false;
            r.IncludeSignatureLine = true;
            r.EmailHeader = "";
            r.EmailFooter = "";
            r.MerchantEmailCsvTo = "";
            r.MerchantEmailCsvCc = "";
            r.MerchantEmailCsvBcc = "";
            r.EnableThermalPrinting = false;

            return r;
        }


        private string BuildImage(MerchantApp ma, eReceiptMedium erm)
        {
            string path = String.Format("https://www.paymentxp.com/NotLoggedIn/frmLoadLogo.aspx?MerchantID={0}", ma.ID);

            switch (erm)
            {
                case eReceiptMedium.ThermalPaper:
                    return string.Format("<span class='myimage'><img alt=\"logo\" width=\"140pt\" src=\"{0}\" /></span>", path);

                default:
                    return string.Format("<span class='myimage'><img alt=\"logo\" src=\"{0}\" /></span>", path);
            }

        }

        private string BuildHeader(ReceiptConfiguration objRC, MerchantApp ma, eReceiptMedium erm)
        {
            if (!string.IsNullOrWhiteSpace(objRC.EmailHeader))
            {
                return @"<br />
                    <table width='" + GetReceiptWidth(erm) + @"'>
                        <tr>
                            <td>" + CommonUtility.Formatting.nl2br(objRC.EmailHeader) + @"</td>
                        </tr>
                    </table>";
            }
            else
            {
                return "";
            }
        }

        private string GetReceiptWidth(eReceiptMedium erm)
        {
            if (erm == eReceiptMedium.Email)
            {
                return "350px";
            }
            else
            {
                return "100%";
            }
        }

        private string BuildAddressMerchant(MerchantApp ma, eReceiptMedium erm)
        {
            string ret = "";

            string template = @"<br />
                <table width='" + GetReceiptWidth(erm) + @"'>
                    <tr>
                        <td align='center'>
                            <b>[[litDBA]]</b><br />
                            [[litAddressMerchant]]<br />
                            [[litMerchantPhone]]
                        </td>
                    </tr>
                </table>";

            Dictionary<string, string> di = new Dictionary<string, string>();

            di["litDBA"] = ma.BusinessDBAName;
            di["litAddressMerchant"] = CommonUtility.Formatting.FormatAddress("", ma.BusinessAddress, "", ma.BusinessCity, ma.BusinessState, ma.BusinessZip, CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);
            di["litMerchantPhone"] = ma.CustomerServicePhone;

            CommonUtility.Template t = new Template();
            t.getTemplateAndFill_FromString(template, di, ref ret);

            return ret;
        }

        private string BuildBody(CreditCardTransaction objTrans, MerchantApp objMA, eReceiptMedium erm, ref string final_address_billing, ref string final_address_shipping)
        {

            StringBuilder sb = new StringBuilder();

            int merchant_id = CommonUtility.Util.if_i(objMA.ID, 0);

            string template_body = @"<tr><td align='left'>{0}</td><td align='right'>{1}</td></tr>";

            string shipping_address = "";
            string shipping_address2 = "";
            string shipping_city = "";
            string shipping_state = "";
            string shipping_zip = "";
            string shipping_country = "";

            string billing_address = "";
            string billing_city = "";
            string billing_state = "";
            string billing_zip = "";
            string billing_country = "";

            foreach (GatewayPageItem item in DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.TransactionInformation))
            {
                if (item.IsVisible)
                {
                    switch (item.GatewayPageFieldID)
                    {
                        case (int)eGatewayPageField.R_Transaction_Amount: // Transaction Amount
                            sb.Append(string.Format(template_body, "Amount", string.Format("{0:C2}", objTrans.Amount)));
                            break;

                        case (int)eGatewayPageField.R_Transaction_DateTime: // Transaction Date
                            sb.Append(string.Format(template_body, "Date", objTrans.PostedDate.ToShortDateString()));
                            sb.Append(string.Format(template_body, "Time", objTrans.PostedDate.ToShortTimeString()));
                            break;

                        case (int)eGatewayPageField.R_Transaction_Type: // Transaction Type
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.TransTypeName));
                            break;

                        case (int)eGatewayPageField.R_Transaction_Status: // Transaction Status
                            sb.Append(string.Format(template_body, "Status", objTrans.StatusName));
                            break;

                        case (int)eGatewayPageField.R_Payment_Information: // Payment Information -- strictly for CC

                            string card_type = "Unknown";

                            switch (objTrans.CardType)
                            {
                                case CardType.CT_302_Discover_06_16:
                                    card_type = "Discover";
                                    break;

                                case CardType.CT_305_MasterCard_05_16:
                                case CardType.CT_305_MasterCard_36_16:
                                case CardType.CT_315_MasterCard_07_16:
                                    card_type = "Mastercard";
                                    break;

                                case CardType.CT_306_VISA_04_16:
                                    card_type = "Visa";
                                    break;

                                case CardType.CT_307_AMEX_03_15:
                                    card_type = "AMEX";
                                    break;

                                case CardType.CT_309_JCB_03_16:
                                    card_type = "JCB";
                                    break;

                                case CardType.CT_310_Diners_03_14:
                                    card_type = "Diners";
                                    break;

                                default:
                                    card_type = "Unknown";
                                    break;
                            }

                            sb.Append(string.Format(template_body, "Card Type", card_type));


                            string maskcardno = objTrans.CardNumberMask;

                            //added new configuration to mask the first 6 digits of the cardnumber. check if it is enabled.
                            List<GatewayPageItem> items = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.CreditCardInformation);
                            if (items != null && items.Count > 0)
                            {
                                if (items[0].IsVisible)
                                {
                                    if (maskcardno.Length > 6)
                                    {
                                        maskcardno = maskcardno.Substring(7);
                                        maskcardno = maskcardno.PadLeft(objTrans.CardNumberMask.Length, '*');
                                    }
                                }
                            }

                            sb.Append(string.Format(template_body, "Card Number", maskcardno));

                            break;

                        case (int)eGatewayPageField.R_AuthCode: // AuthCode
                            sb.Append(string.Format(template_body, "Auth Code", objTrans.AuthCode));
                            break;

                        case (int)eGatewayPageField.R_TransID: // transid
                            sb.Append(string.Format(template_body, "TransID", objTrans.TransID.ToString()));
                            break;


                    }
                }
            }

            foreach (GatewayPageItem item in DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.CustomerInformation))
            {
                if (item.IsVisible)
                {
                    switch (item.GatewayPageFieldID)
                    {
                        case 1: // Customer Name
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.CustomerName));
                            break;
                        case 2: // Billing Address
                            //sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingAddress));
                            billing_address = objTrans.BillingAddress;
                            break;
                        case 3: // Billing City
                            //sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingCity));
                            billing_city = objTrans.BillingCity;
                            break;
                        case 4: // Billing State
                            //sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingState));
                            billing_state = objTrans.BillingState;
                            break;
                        case 5: // Billing Zip
                            //sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingZip));
                            billing_zip = objTrans.BillingZip;
                            break;
                        case 6: // Billing Country
                            //sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingCountry));
                            billing_country = objTrans.BillingCountry;
                            break;
                        case 7: // Phone
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingPhone));
                            break;
                        case 8: // Email
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.BillingEmail));
                            break;
                        case 10: // IP Address
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.HostIPAddress));
                            break;
                    }
                }
            }

            foreach (GatewayPageItem item in DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.OrderInformation))
            {
                if (item.IsVisible)
                {
                    switch (item.GatewayPageFieldID)
                    {
                        case 11: // Reference Number
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.ReferenceNumber));
                            break;
                        case 12: // Order Description
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.ProductDesc));
                            break;
                        case 13: // Purchase Order Number
                            sb.Append(string.Format(template_body, item.FieldName, objTrans.PurchaseCode));
                            break;
                        case 14: // Shipping Amount
                            sb.Append(string.Format(template_body, item.FieldName, string.Format("{0:C2}", objTrans.ShippingDiscountAmount)));
                            break;
                        case 15: // Tax Amount
                            sb.Append(string.Format(template_body, item.FieldName, string.Format("{0:C2}", objTrans.TaxAmount)));
                            break;
                        case 16: // Shipping Info
                            //sb.Append(string.Format(template_body, item.FieldName, "i am the shipping info"));
                            shipping_address = objTrans.ShippingAddress;
                            shipping_address2 = objTrans.ShippingAddress2;
                            shipping_city = objTrans.ShippingCity;
                            shipping_state = objTrans.ShippingState;
                            shipping_zip = objTrans.ShippingZip;
                            shipping_country = objTrans.ShippingCountry;

                            break;
                    }
                }
            }

            List<GatewayPageItem> liGateway = DataGatewayPage.GetGatewayPageItem(Convert.ToInt32(objMA.ID), eGatewayPage.PXPPostSalePage);
            GatewayPageItem itemTemp = null;

            foreach (GatewayPageItem item in DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.CustomFieldInformation))
            {
                if (item.IsVisible)
                {
                    string display_name = CommonUtility.Util.if_s((item.OverrideFieldName == "" ? null : item.OverrideFieldName), item.FieldName);

                    switch (item.GatewayPageFieldID)
                    {
                        case 17: // Custom Field 1
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo1));
                            break;
                        case 18: // Custom Field 2
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo2));
                            break;
                        case 19: // Custom Field 3
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo3));
                            break;
                        case 20: // Custom Field 4
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo4));
                            break;
                        case 21: // Custom Field 5
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo5));
                            break;
                        case 22: // Custom Field 6
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo6));
                            break;
                        case 23: // Custom Field 7
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo7));
                            break;
                        case 24: // Custom Field 8
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo8));
                            break;
                        case 25: // Custom Field 9
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo9));
                            break;
                        case 26: // Custom Field 10
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo10));
                            break;
                        case 27: // Custom Field 11
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo11));
                            break;
                        case 28: // Custom Field 12
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo12));
                            break;
                        case 29: // Custom Field 13
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo13));
                            break;
                        case 30: // Custom Field 14
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo14));
                            break;
                        case 31: // Custom Field 15
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo15));
                            break;
                        case 32: // Custom Field 16
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo16));
                            break;
                        case 33: // Custom Field 17
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo17));
                            break;
                        case 34: // Custom Field 18
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo18));
                            break;
                        case 35: // Custom Field 19
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo19));
                            break;
                        case 36: // Custom Field 20
                            itemTemp = liGateway.Find(x => x.GatewayPageFieldID == item.GatewayPageFieldID);
                            sb.Append(string.Format(template_body, CommonUtility.Util.if_s((itemTemp.OverrideFieldName == "" ? null : itemTemp.OverrideFieldName), itemTemp.FieldName), objTrans.CustomInfo20));
                            break;

                    }
                }
            }

            final_address_billing = CommonUtility.Formatting.FormatAddress("", billing_address, "", billing_city, billing_state, billing_zip, CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);
            if (!string.IsNullOrWhiteSpace(billing_country))
            {
                final_address_billing += "<br />" + billing_country;
            }

            final_address_shipping = CommonUtility.Formatting.FormatAddress("", shipping_address, shipping_address2, shipping_city, shipping_state, shipping_zip, CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);
            if (!string.IsNullOrWhiteSpace(shipping_country))
            {
                final_address_shipping += "<br />" + shipping_country;
            }

            return "<br /><table width='" + GetReceiptWidth(erm) + @"'>" + sb.ToString() + "</table>";
        }

        private string BuildAddressShipping(string final_address_shipping, eReceiptMedium erm)
        {
            if (!string.IsNullOrWhiteSpace(final_address_shipping))
            {
                return @"<br />
                    <table width='" + GetReceiptWidth(erm) + @"' >
                        <tr>
                            <td align='center'>
                                <b>Shipping Address</b><br />
                                " + final_address_shipping + @"
                            </td>
                        </tr>
                    </table>";
            }
            else
            {
                return "";
            }

        }

        private string BuildAddressBilling(string final_address_billing, eReceiptMedium erm)
        {
            if (!string.IsNullOrWhiteSpace(final_address_billing))
            {
                return @"<br />
                    <table width='" + GetReceiptWidth(erm) + @"' >
                        <tr>
                            <td align='center'>
                                <b>Billing Address</b><br />
                                " + final_address_billing + @"
                            </td>
                        </tr>
                    </table>";
            }
            else
            {
                return "";
            }


        }

        private string BuildSignature(ReceiptConfiguration objRC, eReceiptMedium erm)
        {
            if (objRC.IncludeSignatureLine)
            {
                return @"<br />
                    <table width='" + GetReceiptWidth(erm) + @"'>
                        <tr>
                            <td>
                                <br />
                                Signature
                                <br />
                                <br />
                                <br />
                                <hr />
                            </td>
                        </tr>
                    </table>";
            }
            else
            {
                return "";
            }

        }

        private string BuildFooter(ReceiptConfiguration objRC, eReceiptMedium erm)
        {
            if (!string.IsNullOrWhiteSpace(objRC.EmailFooter))
            {
                return @"<br />
                    <table width='" + GetReceiptWidth(erm) + @"'>
                        <tr>
                            <td>" + CommonUtility.Formatting.nl2br(objRC.EmailFooter) + @"</td>
                        </tr>
                    </table>";
            }
            else
            {
                return "";
            }
        }

        #endregion

        private string GetPaymentTokenCardNo(long paymentTokenID, int merchantID)
        {
            string cardNo = "";

            try
            {
                //statement below can throw an exception if the payment token is not found
                IPaymentToken token = DataPaymentToken.PaymentTokens[paymentTokenID];

                //check to see if merchant has access to token
                if (token.IsAccessible(merchantID))
                {
                    cardNo = token.CardNumber;
                }
            }
            catch (Exception)
            {
                //i'm against this but we need to suppress the exception so that transaction
                //can go throw it's full flow and respond with a status string. 
            }

            return cardNo;
        }

        /// <summary>
        /// figures out whether or not we need to bill the credit card transaction if an
        /// update xp token (card number and exp) was used in the transaction. will only
        /// bill fixed trans fee if an updated token is used in the transaction.
        /// </summary>
        /// <param name="trans">the credit card transaction</param>
        private void BillUpdateXPTrans(CreditCardTransaction trans)
        {
            try
            {
                //merchant has to be on compass to be able to be billed for update xp
                if (trans.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_AU_BillTransaction";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BillTransaction", trans.UpdatedCardUsed);
                    cmd.Parameters.AddWithValue("@TransId", trans.TransID);
                    cmd.Parameters.AddWithValue("@OriginalTransId", trans.OriginalTransID);
                    cmd.Parameters.AddWithValue("@MerchantID", trans.Merchant.ID);
                    cmd.Parameters.AddWithValue("@MerchantAppUID", trans.Merchant.MerchantAppUID);
                    cmd.Parameters.AddWithValue("@CardNumber", trans.CardNumber);
                    cmd.Parameters.AddWithValue("@TransAmt", trans.Amount);

                    DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                }
            }
            catch
            {
                //need to suppress exception so that we do not affect transaction processing
            }
        }


        public static bool IsDescriptorOverridable(string SettlePlatformUID)
        {
            switch (SettlePlatformUID.ToUpper())
            {
                case SettlementPlatforms.North:
                case SettlementPlatforms.Omaha:
                    return true;

                default:
                    return false;
            }
        }

        public static bool IsValidDescriptor(string descriptor, MerchantApp ma)
        {
            bool ret = false;

            string settleplatformuid = ma.SettlePlatformUID.ToUpper();

            if (ma != null && !string.IsNullOrWhiteSpace(descriptor))
            {
                if (IsDescriptorOverridable(settleplatformuid))
                {
                    if (settleplatformuid == SettlementPlatforms.North)
                    {
                        ret = IsValidDescriptor_North(descriptor);
                    }
                    else if (settleplatformuid == SettlementPlatforms.Omaha)
                    {
                        ret = IsValidDescriptor_Omaha(descriptor);
                    }
                }
            }

            return ret;
        }

        // note: ProcessorCompass.cs has a private,internal function titled IsSoftMerchantString() that does the same thing.
        private static bool IsValidDescriptor_North(string descriptor)
        {
            int MAX_LENGTH = 35;

            Regex r = new Regex(@"([\w\s]|[\.\<\(\+\&\!\$\*\)\;\-\'\%_\>\?\:\#\@\\\~\=\""\{\}\^\[\]])+$");

            return r.IsMatch(descriptor) && descriptor.Length <= MAX_LENGTH;
        }

        private static bool IsValidDescriptor_Omaha(string descriptor)
        {
            int MAX_LENGTH = 25;

            bool perform = false;

            try
            {
                descriptor = descriptor.Trim();

                if (descriptor.Length > MAX_LENGTH)
                    return false;

                if (string.IsNullOrEmpty(descriptor))
                    return false;

                if (descriptor.Substring(3, 1) == "*")
                    return true;

                if (descriptor.Substring(7, 1) == "*")
                    return true;

                if (descriptor.Substring(12, 1) == "*")
                    return true;
            }
            catch
            {
                //suppress exception
            }

            return perform;
        }

        private MemoryStream CreateExcelFile(DataTable dt)
        {
            MemoryStream memStream = new MemoryStream();
            StreamWriter wr = new StreamWriter(memStream);

            try
            {

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    wr.Write(dt.Columns[i].ToString().ToUpper() + "\t");
                }

                wr.WriteLine();

                //write rows to excel file
                for (int i = 0; i < (dt.Rows.Count); i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (dt.Rows[i][j] != null)
                        {
                            wr.Write(" " + Convert.ToString(dt.Rows[i][j]) + "\t");
                        }
                        else
                        {
                            wr.Write("\t");
                        }
                    }
                    //go to next line
                    wr.WriteLine();
                }
                wr.Flush();
                memStream.Seek(0, SeekOrigin.Begin);
                //return memStream;
                //close file
                wr.Close();
            }
            catch
            {

            }
            return memStream;
        }
        //Method to validate the G2 Payment Tokent //
        private void G2PaymentTokenIDAlert(CreditCardTransaction trans)
        {

            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", trans.MerchantID);
                prms.Add("@CardNumber", trans.CardNumber);
                prms.Add("@CardExpDate", trans.CardExpDateMMYY);
                prms.Add("@CardCVV", trans.CardCVV2);
                prms.Add("@UpdatedCard", trans.UpdatedCardUsed);

                String emilto = string.Empty;
                string G2ReportCenterUrl = String.Empty;
                G2ReportCenterUrl = ConfigurationManager.AppSettings["G2ReportCenterUrl"];
                if (ConfigurationManager.AppSettings["G2EmailTo"].ToString() != "")
                {
                    emilto = ConfigurationManager.AppSettings["G2EmailTo"].ToString();
                }
                else
                {
                    emilto = "kelvin.cho@paysafe.com;michael.boucher@paysafe.com";
                }


                using (SqlDataReader rdr = transactiondao.IsExistPaymentTokenID(prms))
                {
                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            DataTable dtG2 = new DataTable();
                            dtG2.Clear();
                            dtG2.Columns.Add("TestTransactionDate");
                            dtG2.Columns.Add("PriceAmount");
                            dtG2.Columns.Add("Card Number (First 6 and Last 4 Digits)");
                            dtG2.Columns.Add("Expiration Date");
                            dtG2.Columns.Add("Merchant ID");
                            dtG2.Columns.Add("Merchant DBA Name");
                            dtG2.Columns.Add("Merchant Legal Name");
                            dtG2.Columns.Add("Merchant Billing Descriptor");
                            dtG2.Columns.Add("Current Status");
                            dtG2.Columns.Add("Website URL");
                            DataRow _row = dtG2.NewRow();
                            _row["TestTransactionDate"] = DateTime.Now;
                            _row["PriceAmount"] = "$" + Convert.ToDecimal(trans.Amount).ToString("0.00") + " (USD)";
                            string s = trans.CardNumber;
                            StringBuilder sb = new StringBuilder(s);
                            sb.Remove(6, 6);
                            sb.Insert(6, "******");
                            _row["Card Number (First 6 and Last 4 Digits)"] = sb.ToString();
                            _row["Expiration Date"] = trans.CardExpDateMMYY.Insert(2, "/");
                            _row["Merchant ID"] = rdr["MID"];
                            _row["Merchant DBA Name"] = rdr["MerchantName"];
                            _row["Merchant Legal Name"] = rdr["MerchantLegalName"];
                            _row["Merchant Billing Descriptor"] = rdr["Descriptor"];
                            _row["Current Status"] = rdr["Status"];
                            _row["Website URL"] = rdr["webSiteURL"];
                            dtG2.Rows.Add(_row);
                            string filename = "G2 Transaction Laundering Report.xls";
                            MemoryStream ms = CreateExcelFile(dtG2);

                            Hashtable dt = new Hashtable();
                            dt.Add(filename, ms.ToArray());
                            string html = string.Empty;
                            dtG2.Columns.Remove("Merchant Billing Descriptor");
                            dtG2.Columns.Remove("Current Status");
                            dtG2.Columns.Remove("Website URL");

                            string subject = "G2 Transaction Laundering Alert - " + rdr["MerchantName"] + "( " + rdr["MID"] + ")";
                            html += "<span style='font-family:Verdana, Arial, Helvetica, sans-serif;font-size:12px;'>Please see the following information for the blacklisted G2 test card that ran through our merchant account:<span></br></br>" + ConvertToHtmlFile(dtG2) + "<br>";
                            html += "<div><span style='font-family:Verdana, Arial, Helvetica, sans-serif;font-size:12px;'>The report is accessible at the following address: </br>";
                            html += "<a href ='" + G2ReportCenterUrl + "'>" + G2ReportCenterUrl + " </a>";

                            CommonUtility.Email.SendEmail(subject, "", html, Constants.GLOBAL_EMAIL_FROM_ADDRESS, ConfigurationManager.AppSettings["G2EmailTo"].ToString(), "", "", dt);
                        }
                        //rdr.Close();
                    }
                }
            }
            catch
            {


            }

        }
        private string ConvertToHtmlFile(System.Data.DataTable targetTable)
        {
            string[] col = null;
            StringBuilder sb = new StringBuilder();
            try
            {
                if (targetTable == null)
                {
                    throw new System.ArgumentNullException("targetTable");
                }
                else
                {
                    sb.Append("<div>");
                    sb.Append("<table border='1' cellpadding='2' cellspacing='0' style='font-family:Arial;font-size:12px;'>");
                    sb.Append("<tr valign='top' style='font-weight:bold; color:#fff; background-color:#086681;'>");
                    foreach (DataColumn myColumn in targetTable.Columns)
                    {
                        col = myColumn.ColumnName.Split(new char[] { '~' });

                        //sb.Append("<td align='left' valign='top'><b>");

                        switch (myColumn.DataType.ToString())
                        {
                            case "System.Int32":
                            case "System.Decimal":
                                sb.Append("<td valign='top' style='text-align:right'>");
                                break;
                            default:
                                sb.Append("<td valign='top' style='text-align:left;'>");
                                break;
                        }


                        if (col.Length > 1)
                            sb.Append(col[0].ToString());
                        else
                            sb.Append(myColumn.ColumnName);

                        sb.Append("</b></td>");
                    }

                    sb.Append("</tr>");
                    //Add the data rows. 
                    foreach (DataRow myRow in targetTable.Rows)
                    {
                        if (myRow[0].ToString() == "Total")
                            sb.Append("<tr style='text-align:right;font-weight:bold'>");
                        else
                            sb.Append("<tr>");

                        foreach (DataColumn myColumn in targetTable.Columns)
                        {
                            col = myColumn.ColumnName.Split(new char[] { '~' });

                            switch (myColumn.DataType.ToString())
                            {
                                case "System.Int32":
                                case "System.Int64":
                                    if (col.Length > 1)
                                        sb.Append("<td valign='top' style='text-align:right;width: " + col[1].ToString() + "px'>");
                                    else
                                        sb.Append("<td valign='top' style='text-align:right;'>");

                                    switch (myColumn.ColumnName.ToUpper())
                                    {
                                        case "ACHID":
                                        case "MERCHANTID":
                                        case "TRANSID":
                                            sb.Append(Convert.ToInt64(myRow[myColumn.ColumnName]).ToString("######").Trim());
                                            break;
                                        default:
                                            sb.Append(Convert.ToInt64(myRow[myColumn.ColumnName]).ToString("###,##0").Trim());
                                            break;
                                    }
                                    break;
                                case "System.Decimal":
                                    if (col.Length > 1)
                                        sb.Append("<td valign='top' style='text-align:right;width: " + col[1].ToString() + "px'>");
                                    else
                                        sb.Append("<td valign='top' style='text-align:right;'>");

                                    switch (myColumn.ColumnName.ToUpper())
                                    {
                                        case "ACHID":
                                        case "MERCHANTID":
                                        case "TRANSID":
                                            sb.Append(DataLayer.Field2Long(myRow[myColumn.ColumnName]).ToString("######").Trim());
                                            break;
                                        default:
                                            sb.Append(DataLayer.Field2Long(myRow[myColumn.ColumnName]).ToString("###,###.##").Trim());
                                            break;
                                    }
                                    break;
                                default:
                                    if (col.Length > 1)
                                        sb.Append("<td valign='top' style='text-align:left;width: " + col[1].ToString() + "px'>");
                                    else
                                        sb.Append("<td valign='top' style='text-align:left;'>");

                                    sb.Append(myRow[myColumn.ColumnName].ToString().Trim());

                                    break;
                            }
                            sb.Append("</td>");


                        }
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>");
                    sb.Append("</div>");
                }
            }
            catch
            {
            }


            return sb.ToString();
        }



        //Start:added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
        private MerchantApp UpdateShippingInfotoApp(MerchantApp mapp)
        {

            int MerchantID = int.Parse(mapp.ID);

            List<GatewayPageItem> li = null;
            li = DataGatewayPage.GetGatewayPageItem(MerchantID, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.ShippingAddress);

            if (li != null && li.Count > 0)
            {
                foreach (GatewayPageItem item in li)
                {
                    if (item.PropertyName == "ShippingAddress")
                        mapp.RequiredShippingAddress = item.IsRequire;


                    if (item.PropertyName == "ShippingCity")
                        mapp.RequiredShippingCity = item.IsRequire;

                    if (item.PropertyName == "ShippingState")
                        mapp.RequiredShippingState = item.IsRequire;

                    if (item.PropertyName == "ShippingZip")
                        mapp.RequiredShippingZip = item.IsRequire;

                    if (item.PropertyName == "ShippingCountry")
                        mapp.RequiredShippingCountry = item.IsRequire;


                }


            }
            return mapp;
        }
        //End:added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end

        //abarua for PXP-8038 :-Save Credit card request and Response to DB from Webhost
        public void InsertTransactionRequestResponse(string RequestID, string MerchantID, string RequestString)
        {
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                transactiondao.InsertTransactionRequestResponseData(RequestID, MerchantID, RequestString);
            }
            catch (SqlException exc)
            {
                throw exc;
            }


        }

        public void UpdateTransactionRequestResponse(string RequestID, string TransID, string ResponseString)
        {
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                transactiondao.UpdateTransactionRequestResponseData(RequestID, TransID, ResponseString);
            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }

        //Code changes by Chandra for PXP-8650
        public bool IsBlockedCardNumber(string CardNumber, string MerchantID)
        {
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                //code changes by Chandra for PXP-10341
                return transactiondao.CheckBlockedCardNumber(CardNumber, MerchantID);
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        //Code added for PXP-10619
        public void validateStoreCredentialsIndicators(CreditCardTransaction trans, ref bool isValid, ref string invalidMsg, ref bool IsStoredCredential)
        {
            int invalidFieldCount = 0;
            StringBuilder sbInvalidMsg = new StringBuilder();

            try
            {

                switch (trans.TransTypeID)
                {
                    case TransTypeID.CCCharge:
                    case TransTypeID.CCCaptureOnly:
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCRebill:
                    case TransTypeID.CCSettle:
                    case TransTypeID.AddCustomerCCCharge:
                    case TransTypeID.CCVoid:

                        if (trans.ValidateStoredCredential)
                        {
                            Dictionary<string, string> scFields = new Dictionary<string, string>();
                            scFields.Add(Constants.COF_INITIAL_TRANSACTION_ID, trans.InitialTransactionID);
                            scFields.Add(Constants.COF_INITIATED_BY, trans.InitiatedBy);
                            scFields.Add(Constants.COF_STORED_CREDENTIALS_INDICATOR, trans.StoredCredentialsIndicator);
                            scFields.Add(Constants.COF_SCHEDULE_INDICATOR, trans.ScheduleIndicator);
                            scFields.Add(Constants.COF_MARKET_SEGMENT, trans.MarketSegment);

                            char[] characters = new char[] { ' ', ',' };

                            foreach (KeyValuePair<string, string> dicField in scFields)
                            {

                                if (trans.BillingMethod.ToUpper().Equals(Constants.COF_BILLINGMETHOD_RECURRING) && dicField.Key.Contains(Constants.COF_INITIAL_TRANSACTION_ID))
                                {
                                    if (string.IsNullOrWhiteSpace(Convert.ToString(dicField.Value)))
                                    {
                                        invalidFieldCount++;
                                        sbInvalidMsg.Append(scFields.ElementAt(0).Key + ", ");
                                    }
                                }
                                else if (dicField.Key.Contains(Constants.COF_INITIATED_BY))
                                {
                                    if (!IsValidInitiatedBy(trans.InitiatedBy))
                                    {
                                        invalidFieldCount++;
                                        sbInvalidMsg.Append(scFields.ElementAt(1).Key + ", ");
                                    }
                                }
                                else if (dicField.Key.Contains(Constants.COF_STORED_CREDENTIALS_INDICATOR))
                                {
                                    if (!IsValid_StoredCredentialsIndicator(trans.StoredCredentialsIndicator))
                                    {
                                        invalidFieldCount++;
                                        sbInvalidMsg.Append(scFields.ElementAt(2).Key + ", ");
                                    }
                                }
                                else if (dicField.Key.Contains(Constants.COF_SCHEDULE_INDICATOR))
                                {
                                    if (!IsValidScheduleIndicator(trans.ScheduleIndicator))
                                    {
                                        invalidFieldCount++;
                                        sbInvalidMsg.Append(scFields.ElementAt(3).Key + ", ");

                                    }
                                }
                                else if (dicField.Key.Contains(Constants.COF_MARKET_SEGMENT))
                                {
                                    if (!IsValidMarketSegment(trans.MarketSegment))
                                    {
                                        invalidFieldCount++;
                                        sbInvalidMsg.Append(scFields.ElementAt(4).Key + ", ");
                                    }

                                }

                            }//end foreach


                            //DM-856 code
                            //We make sure if the transactions is not a valid COF transaction then
                            //we will pass as a Regular Sale transaction
                            if (invalidFieldCount > 0)
                            {
                                IsStoredCredential = false;
                            }
                            else
                                IsStoredCredential = true;

                        } // end if

                        break;
                    default:
                        isValid = true;
                        break;
                }

            }
            catch (Exception ex)
            {
                Log.ErrorFormat("[{0}] A {1} has occurred while validating the values: {2}", trans.LogRequestID, ex.GetType().Name, ex.Message);
                isValid = false;
            }
        }


        public bool IsValidInitiatedBy(string initiatedby)
        {
            string initiatedByVal = string.Empty;
            return DataCreditCardTransaction.GetInitiatedBy().TryGetValue(initiatedby.ToLower(), out initiatedByVal);
        }
        public bool IsValid_StoredCredentialsIndicator(string storeCredntialIndicator)
        {
            string storeCredntialIndicatorVal = string.Empty;
            return DataCreditCardTransaction.GetStoredCredentialsIndicator().TryGetValue(storeCredntialIndicator.ToLower(), out storeCredntialIndicatorVal);


        }
        public bool IsValidScheduleIndicator(string scheduleIndicator)
        {
            string scheduleIndicatorVal = string.Empty;
            return DataCreditCardTransaction.GetScheduleIndicator().TryGetValue(scheduleIndicator.ToLower(), out scheduleIndicatorVal);

        }
        public bool IsValidMarketSegment(string marketsegment)
        {
            string marketsegmentVal = string.Empty;
            return DataCreditCardTransaction.GetMarketSegment().TryGetValue(marketsegment.ToLower(), out marketsegmentVal);
        }


        //By Chandra for PXP-10947
        private void SetCOFforVoidTransaction(CreditCardTransaction original, CreditCardTransaction trans)
        {
            if (trans.IsStoredCredentialEnabled)
            {
                original.InitiatedBy = Constants.SC_INITIATEDBY_MERCHANT;

                original.StoredCredentialsIndicator = Constants.SC_STOREDCREDENTIALINDICATOR_STORED;

                original.ScheduleIndicator = Constants.SC_SCHEDULEDTRANSINDICATOR_UNSCHEDULED;

                original.MarketSegment = GetMarketSegment(trans.Merchant.Classification);

                original.InitialTransactionID = trans.ResponseTransID;

                original.ValidateStoredCredential = true;

                original.IsStoredCredentialEnabled = true;
            }
        }


        //By Chandra for PXP-10033
        public string GetMarketSegment(string classification)
        {
            switch (classification)
            {
                case Constants.CLASSIFICATION_MOTO:
                    return Constants.SC_MarketSegment_MOTO;
                case Constants.CLASSIFICATION_ECOMM:
                    return Constants.SC_MarketSegment_ECOMMERCE;
                case Constants.CLASSIFICATION_RETAIL:
                    return Constants.SC_MarketSegment_RETAIL;
                default:
                    return string.Empty;

            }
        }

        public void UpdateFirstTransIDForRecurringPayment(CreditCardTransaction trans)
        {
            transactiondao.UpdateFirstTransIDForRecurringPayment(trans);
        }

        public string GetFirstTransIDForRecurringPayment(CreditCardTransaction trans)
        {
            return transactiondao.GetFirstTransIDForRecurringPayment(trans);
        }
        private bool ValidatePCCSConsent(CreditCardTransaction trans)
        {
            bool isValid = true;
            try
            {
                switch (trans.TransTypeID)
                {
                    case TransTypeID.CCCharge:
                    case TransTypeID.CCCaptureOnly:
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCRebill:
                    
                    if (string.IsNullOrEmpty(trans.GatewayTransID))
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            trans.TransactionResponse.ResponseCode = "908";
                            trans.TransactionResponse.ResponseMessage = "GatewayTransID is required.";
                            isValid = false;
                        }
                       
                        if (trans.CRMSubscriptionStartDate == DateTime.MinValue)
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            trans.TransactionResponse.ResponseCode = "912";
                            trans.TransactionResponse.ResponseMessage = "CRMSubscriptionStartDate is required.";
                            isValid = false;
                        }
                        
                        if (trans.CRMSubscriptionTrialEndDate == DateTime.MinValue)
                        {
                            trans.TransactionResponse.StatusID = Constants.RESULT_SYSTEM_ERROR;
                            trans.TransactionResponse.ResponseCode = "918";
                            trans.TransactionResponse.ResponseMessage = "CRMSubscriptionTrialEndDate is required.";
                            isValid = false;
                        }
                        break;
                    default:
                        isValid = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                isValid = false;   
            }
            return isValid;
        
        }
        //DM-855 Gabriel Gonzalez
        public void GetCOFTransaction(string CustomerID, string ZID, ref string InitialTransID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetCOFTransaction";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@InitialTransID", SqlDbType.VarChar, 30);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                cmd.Parameters.Add(new SqlParameter("@CustomerID", CustomerID));
                cmd.Parameters.Add(new SqlParameter("@ZID", ZID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                InitialTransID = cmd.Parameters["@InitialTransID"].Value.ToString();
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
        }

        //DM-6032 Raul Vazquez 
        public bool ValidateMonthlyLimit(CreditCardTransaction trans)
        {
            string merchantUID = string.Empty;
            bool perform = true;

            try
            {
                //Ani - Added to validate only CCCharge, CaptureOnly and CCAuthorize transactions
                switch (trans.TransTypeID)
                {
                    case TransTypeID.CCCharge:
                    case TransTypeID.CCCaptureOnly:
                    case TransTypeID.CCAuthorize:

                        if (!trans.IsRecurring && trans.Amount > 0)
                        {
                            Hashtable prms = new Hashtable();
                            prms.Add("@MerchantID", trans.MerchantID);
                            prms.Add("@CardTypeID", (int)trans.CardType);
                            prms.Add("@TransAmount", trans.Amount);

                            perform = DataAccess.DataRiskDao.IsAllowedTransVolume(prms);

                            if (!perform)
                            {
                                trans.TransactionResponse.StatusID = Constants.RESULT_UNKNOWN;
                                trans.TransactionResponse.ResponseCode = ResponseErrors.MonthlyTransactionVolume.ResponseCode.ToString();
                                trans.TransactionResponse.ResponseMessage = string.Format(ResponseErrors.MonthlyTransactionVolume.ResponseMessage, BusinessObjects.Util.ConvertCardType(trans.CardType));

                                return perform;
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
            }

            return perform;
        }
    }    
}
