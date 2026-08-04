using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.XPath;

using PaymentXP.DenariiAPI;

namespace PaymentXP.BusinessObjects.Denarii
{
    public class DenariServerObject
    {
        public DenariServerObject()
        {

        }

        public static ResponseCC ExecuteTransaction(CreditCardTransaction ctrans)
        {
            ResponseCC responseCC = null;

            try
            {
                bool perform = true;

                DenariiSystems denarii = null;
                DenariiResponse response = null;

                DenariiRequest request = DenariServerObject.BuildRequestData(ctrans);

                switch (ctrans.TransTypeID)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:

                        // check if current requests' currency is allowed for this merchant
                        if (DenariiSystems.IsAllowedCurrency(ctrans.Merchant.ID, request.sCurrencyCode, 0))
                        {
                            denarii = new DenariiSystems();
                            response = denarii.Authorization(request);
                        }
                        else
                        {
                            response = new DenariiResponse();  // just a dummy

                            responseCC = new ResponseCC();
                            responseCC.TransactionID = ctrans.TransID.ToString();
                            responseCC.TransactionAmount = ctrans.Amount;
                            responseCC.StatusID = Constant.RESULT_NOT_AUTHORIZED;
                            responseCC.ResponseMessage = "NOT AUTHORIZED (CURRENCY: " + request.sCurrencyCode + ")";
                            responseCC.ReferenceNumber = ctrans.ReferenceNumber;

                            perform = false;
                        }

                        break;

                    case TransTypeID.CCReturn: // this is credit.

                        denarii = new DenariiSystems();
                        response = denarii.Return(request);

                        break;

                    case TransTypeID.CCSettle:

                        denarii = new DenariiSystems();
                        response = denarii.Settle(request);

                        break;

                    case TransTypeID.CCVoid:

                        denarii = new DenariiSystems();
                        response = denarii.Void(request);

                        break;

                    default:

                        responseCC = new ResponseCC();
                        responseCC.TransactionID = ctrans.TransID.ToString();
                        responseCC.TransactionAmount = ctrans.Amount;
                        responseCC.StatusID = Constants.RESULT_INVALID_MESSAGE_TYPE;
                        responseCC.ResponseMessage = Constants.RESULTMSG_INVALID_MESSAGE_TYPE;
                        responseCC.ReferenceNumber = ctrans.ReferenceNumber;

                        perform = false;

                        break;
                }

                if (response == null)
                {
                    responseCC = new ResponseCC();
                    responseCC.TransactionID = ctrans.TransID.ToString();
                    responseCC.TransactionAmount = ctrans.Amount;
                    responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    responseCC.ResponseMessage = Constants.RESULTMSG_SYSTEM_ERROR;
                    responseCC.ReferenceNumber = ctrans.ReferenceNumber;
                }
                else
                {
                    if (perform)
                        responseCC = DenariServerObject.ParseResponseData(response, ctrans);
                }
            }
            catch(Exception ex)
            {
                responseCC = new ResponseCC();
                responseCC.TransactionID = ctrans.TransID.ToString();
                responseCC.TransactionAmount = ctrans.Amount;
                responseCC.StatusID = Constants.RESULT_SYSTEM_ERROR;
                responseCC.ResponseMessage = Constants.RESULTMSG_SYSTEM_ERROR;
                responseCC.ReferenceNumber = ctrans.ReferenceNumber;                
            }

            return responseCC;
        }        

        private static DenariiRequest BuildRequestData(CreditCardTransaction ctrans)
        {
            DenariiRequest request = new DenariiRequest();

            request.nAmount = Double.Parse(ctrans.Amount.ToString());
            request.nMerchantId = Int32.Parse(ctrans.Merchant.AuthPlatformMid);
            request.nPreviousReferenceTransactionId = string.IsNullOrEmpty(ctrans.ResponseTransID) ? 0 : long.Parse(ctrans.ResponseTransID);
            request.nTerminalId = string.IsNullOrEmpty(ctrans.Merchant.TID) ? 0 : Int32.Parse(ctrans.Merchant.TID);
            request.sAddress = ctrans.BillingAddress;
            request.sCardNo = ctrans.CardNumber;
            request.sCCV2 = ctrans.CardCVV2;
            request.sCity = ctrans.BillingCity;

            if (string.IsNullOrEmpty(ctrans.BillingCountry))
                request.sCountry = "US";
            else
                if (ctrans.BillingCountry.ToUpper() == "USA")
                    request.sCountry = "US";
                else
                    request.sCountry = ctrans.BillingCountry;

            if (string.IsNullOrEmpty(ctrans.Currency) || ctrans.Currency == "840")
                request.sCurrencyCode = "USD";
            else
                request.sCurrencyCode = ctrans.Currency; 

            request.sEmail = ctrans.BillingEmail;

            if (string.IsNullOrEmpty(ctrans.CardExpDateMMYY))            
                request.sExpirationDateYYMM = string.Empty;            
            else            
                request.sExpirationDateYYMM = ctrans.CardExpDateMMYY.Trim().Length == 4 ? ctrans.CardExpDateMMYY.Substring(2, 2) + ctrans.CardExpDateMMYY.Substring(0, 2) : string.Empty;

            request.sFirstName = ctrans.BillingFirstName;
            request.sLastName = ctrans.BillingLastName;
            request.sPasscode = ctrans.Merchant.HostPassword;
            request.sPhone = ctrans.BillingPhone;
            request.sPin = string.Empty;
            //request.sPreviousAuthorizationId = ctrans.AuthCode;  // don't know about this see: request.sVerificationReferenceId 
            request.sPreviousAuthorizationId = ctrans.Table14Response;
            request.sState = ctrans.BillingState;
            request.sText1 = ctrans.CustomInfo1;
            request.sText2 = ctrans.CustomInfo2;
            request.sVerificationReferenceId = string.Empty; //ctrans.AuthCode; // don't know about this see: request.sPreviousAuthorizationId 
            request.sZipCode = ctrans.BillingZip;

            if (string.IsNullOrEmpty(request.sText1))
                request.sText1 = "CustomInfo1";

            if (string.IsNullOrEmpty(request.sText2))
                request.sText2 = "CustomInfo2";

            //if (!string.IsNullOrEmpty(ctrans.CustomerName))
            //{
            //    string[] names = ctrans.CustomerName.Split(new char[] { ' ' });

            //    if (string.IsNullOrEmpty(request.sFirstName))
            //        request.sFirstName = names[0].Trim();

            //    if (string.IsNullOrEmpty(request.sLastName) && names.Length > 1)
            //        request.sLastName = names[1].Trim();
            //    else
            //        request.sLastName = names[0].Trim();
            //}

            if (!string.IsNullOrEmpty(ctrans.CustomerName))
            {
                string[] names = ctrans.CustomerName.Split(new char[] { ' ' });

                if (names.Length >= 2)
                {
                    if (string.IsNullOrEmpty(request.sFirstName))
                        request.sFirstName = names[0].Trim();

                    if (string.IsNullOrEmpty(request.sLastName))
                        request.sLastName = names[1].Trim();
                }
                else
                {
                    if (string.IsNullOrEmpty(request.sFirstName))
                        request.sFirstName = ctrans.CustomerName;
                }
            }

            // set SubscriptionID here for rebill transactions; we are using the MerchantData field from Transactions
            request.sSubscriptionID = ctrans.MerchantData;

            request.sClassification = ctrans.Merchant.Classification;
            
            return request;
        }

        private static ResponseCC ParseResponseData(DenariiResponse response, CreditCardTransaction ctrans)
        {
            ResponseCC responseCC = new ResponseCC();

            if (response == null)
            {
                responseCC = new ResponseCC();
                responseCC.TransactionID = ctrans.TransID.ToString();
                responseCC.TransactionAmount = ctrans.Amount;
                responseCC.StatusID = Constants.RESULT_INVALID_RESPONSE_DATA;
                responseCC.ResponseMessage = Constants.RESULTMSG_INVALID_RESPONSE_DATA;
                responseCC.ReferenceNumber = ctrans.ReferenceNumber;

                return responseCC;
            }

            responseCC = new ResponseCC();

            switch (response.m_nResponseCode)
            {
                case 0:  // approved

                    responseCC.StatusID = Constants.RESULT_SUCCESS;
                    responseCC.ResponseMessage = Constants.RESULTMSG_SUCCESS;

                    //responseCC.AuthorizationCode = response.m_sAuthorizationCode;
                    responseCC.Table14Data = response.m_sAuthorizationCode;
                    //responseCC.MerchantData = response.m_SubscriptionID;

                    break;

                case 6:  // pending to be approved

                    responseCC.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                    responseCC.ResponseMessage = response.m_sResponseText + " " + response.m_sExplanation + " (" + Constants.RESULTMSG_PROVIDER_DENIAL + ")";

                    break;

                default:

                    responseCC.StatusID = Constants.RESULT_PROVIDER_DENIAL;
                    responseCC.ResponseMessage = response.m_sResponseText + " " + response.m_sExplanation + " (" + Constants.RESULTMSG_PROVIDER_DENIAL + ")";

                    break;
            }

            responseCC.MerchantData = response.m_SubscriptionID;
            responseCC.ResponseTransactionID = response.m_nTransactionId.ToString();
            responseCC.ResponseCode = response.m_nResponseCode.ToString();

            return responseCC;
        }
    }
}
