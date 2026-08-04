using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Web;
// PAYPAL BREADCRUMB
//using com.paypal.sdk.services;
//using com.paypal.sdk.util;
//using ASPDotNetSamples.AspNet;
//using com.paypal.sdk.profiles;
using System.Configuration;
using PaymentXP.DataObjects;

namespace PaymentXP.Facade
{
    public class WebHostPayPal : WebHost
    {



        public override object ParseRequest(HttpRequest request)
        {
            CreditCardTransaction trxInfo = new CreditCardTransaction();

            try
            {
                if (request != null)
                {
                    string TransactionType = request["TransactionType"];

                    if (TransactionType != null)
                        TransactionType = TransactionType.ToUpper();

                    TransTypeID transType = WebHostFacade.GetTransType(TransactionType);


                    if (transType != TransTypeID.None)
                    {
                        trxInfo.TransTypeID = transType;

                        trxInfo.MerchantID = WebHostFacade.GetStringValue(request["MerchantID"]);
                        trxInfo.MerchantKey = WebHostFacade.GetStringValue(request["MerchantKey"]);
                        trxInfo.Amount = WebHostFacade.GetDecimalValue(request["TransactionAmount"]);
                        trxInfo.BillingFirstName = WebHostFacade.GetStringValue(request["BillingNameFirst"]);
                        trxInfo.BillingLastName = WebHostFacade.GetStringValue(request["BillingNameLast"]);
                        trxInfo.CustomerName = WebHostFacade.GetStringValue(request["BillingFullName"]);
                        trxInfo.BillingAddress = WebHostFacade.GetStringValue(request["BillingAddress"]);
                        trxInfo.BillingZip = WebHostFacade.GetStringValue(request["BillingZipCode"]);
                        trxInfo.BillingCity = WebHostFacade.GetStringValue(request["BillingCity"]);
                        trxInfo.BillingState = WebHostFacade.GetStringValue(request["BillingState"]);
                        trxInfo.BillingEmail = WebHostFacade.GetStringValue(request["EmailAddress"]);
                        trxInfo.PayPalEmail = WebHostFacade.GetStringValue(request["PayPalEmail"]);

                        trxInfo.BillingPhone = WebHostFacade.GetStringValue(request["PhoneNumber"]);
                        trxInfo.BillingCountry = WebHostFacade.GetStringValue(request["BillingCountry"]);
                        trxInfo.BillingFax = WebHostFacade.GetStringValue(request["FaxNumber"]);

                        trxInfo.ShippingFirstName = WebHostFacade.GetStringValue(request["ShippingName"]);


                        trxInfo.ShippingAddress = WebHostFacade.GetStringValue(request["ShippingAddress"]);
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
                        trxInfo.PayPalBillingID = WebHostFacade.GetStringValue(request["BillingAgreement"]);



                        trxInfo.CancelUrl = WebHostFacade.GetStringValue(request["CancelUrl"]);

                        trxInfo.HeaderImage = WebHostFacade.GetStringValue(request["HeaderImage"]);
                        trxInfo.LogoImage = WebHostFacade.GetStringValue(request["LogoImage"]);
                        trxInfo.CartBorderColor = WebHostFacade.GetStringValue(request["CartBorderColor"]);
                        trxInfo.PageStyle = WebHostFacade.GetStringValue(request["PageStyle"]);

                        // paypal shipping related
                        trxInfo.AddrOverride = WebHostFacade.GetStringValue(request["AddrOverride"]);
                        trxInfo.NoShipping = WebHostFacade.GetStringValue(request["NoShipping"]);

                        trxInfo.FreightAmount = String.Format("{0:F2}", CommonUtility.Util.if_dec(request["ShippingAmt"], 0));

                        //trxInfo.ShippingOptionIsDefault0 = WebHostFacade.GetStringValue(request["ShippingOptionIsDefault0"]);
                        //trxInfo.ShippingOptionName0 = WebHostFacade.GetStringValue(request["ShippingOptionName0"]);
                        //trxInfo.ShippingOptionLabel0 = WebHostFacade.GetStringValue(request["ShippingOptionLabel0"]);
                        //trxInfo.ShippingOptionAmount0 = WebHostFacade.GetStringValue(request["ShippingOptionAmount0"]);

                        //trxInfo.ShippingOptionIsDefault1 = WebHostFacade.GetStringValue(request["ShippingOptionIsDefault1"]);
                        //trxInfo.ShippingOptionName1 = WebHostFacade.GetStringValue(request["ShippingOptionName1"]);
                        //trxInfo.ShippingOptionLabel1 = WebHostFacade.GetStringValue(request["ShippingOptionLabel1"]);
                        //trxInfo.ShippingOptionAmount1 = WebHostFacade.GetStringValue(request["ShippingOptionAmount1"]);

                        string source_app = CommonUtility.Util.if_s(request["SourceApp"]).ToLower();

                        if (source_app == "shortcut")
                        {
                            trxInfo.SourceApp = "PP_S";
                        }
                        else
                        {
                            // default to mark
                            trxInfo.SourceApp = "PP_M";
                        }

                        //trxInfo.SilentPostBackUrl = CommonUtility.Util.if_s(request["SilentPostBackUrl"]).ToLower();

                        trxInfo.HandlingAmount = CommonUtility.Util.if_dec(request["HandlingAmount"], 0);

                        trxInfo.ItemAmount = CommonUtility.Util.if_dec(request["ItemAmount"], 0);
                        trxInfo.InsuranceAmount = CommonUtility.Util.if_dec(request["InsuranceAmount"], 0);
                        trxInfo.ShippingDiscountAmount = CommonUtility.Util.if_dec(request["ShippingDiscountAmount"], 0);
                        trxInfo.AllowNote = CommonUtility.Util.if_b(request["AllowNote"], false);
                        trxInfo.ForceAddress = CommonUtility.Util.if_b(request["ForceAddress"], false);


                        trxInfo.ReviewUrl = CommonUtility.Util.if_s(request["ReviewUrl"]);
                        trxInfo.PayPalPaymentAction = CommonUtility.Util.if_s(request["PaymentAction"]);
                        trxInfo.PayPalPayerID = CommonUtility.Util.if_s(request["PayerID"]);


                        trxInfo.PayPalToken = CommonUtility.Util.if_s(request["PayPalToken"]);

                        // handle line items
                        if (request.Params.ToString().Contains("&ItemName"))
                        {
                            trxInfo.TransactionItems = this.HandleLineItems(request);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                trxInfo.StatusName = "86";  // Error Parsing Parameters                
            }

            return trxInfo;
        }


        public override string ExecuteTransaction(Transaction request)
        {
            ResponseCC response = null;
            string responseStr = string.Empty;

            try
            {
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                CreditCardTransaction trxInfo = (CreditCardTransaction)request;

                //trxInfo.SourceApp = "WH";
                trxInfo.EntryMode = PaymentXP.BusinessObjects.Constants.ENTRYMODE_MANUAL;

                trxInfo.BaseUrl = WebHostFacade.BaseUrl;

                switch (trxInfo.TransTypeID)
                {
                    case TransTypeID.AddCustomerPayPalCharge:

                        trxInfo.EntryMode = PaymentXP.BusinessObjects.Constants.ENTRYMODE_MANUAL;
                        trxInfo.SourceApp = "RB";
                        response = facade.AddCustomerTransaction(trxInfo, TransTypeID.PayPalSale);
                        responseStr = response.ToString();
                        break;

                    case TransTypeID.PayPalVoid:
                        response = facade.VoidCaptureTransaction(trxInfo);
                        break;

                    // PAYPAL BREADCRUMB
                    //case TransTypeID.PayPalGet:
                    //    response = facade.PayPalRequest(trxInfo);
                    //    break;

                    //case TransTypeID.PayPalDo:
                    //    response = facade.PayPalRequest(trxInfo);

                    //    if (response.StatusID == PaymentXP.BusinessObjects.Constants.RESULT_SUCCESS)
                    //    {
                    //        trxInfo.TransactionResponse.StatusID = PaymentXP.BusinessObjects.Constant.RESULT_SUCCESS;
                    //        DataCreditCardTransaction.GetInstance().UpdateTransaction(trxInfo);
                    //    }

                    //    break;

                    case TransTypeID.PayPalSale:
                    case TransTypeID.PayPalAuth:
                    case TransTypeID.PayPalOrder:

                        string orig_sourceapp = trxInfo.SourceApp.ToUpper();

                        response = facade.AddTransaction(trxInfo);

                        // if success, then mark as 399 (in process)
                        if (response.StatusID == PaymentXP.BusinessObjects.Constants.RESULT_SUCCESS)
                        {

                            // update the status to 399 in DB (in process)
                            trxInfo.TransactionResponse.StatusID = PaymentXP.BusinessObjects.Constant.RESULT_INPROCESS;
                            DataCreditCardTransaction.GetInstance().UpdateTransaction(trxInfo);

                            // return back a success to the caller as success. 
                            trxInfo.TransactionResponse.StatusID = PaymentXP.BusinessObjects.Constant.RESULT_SUCCESS;
                        }

                        break;

                    default:
                        response = facade.AddTransaction(trxInfo);

                        break;
                }
                responseStr = response.ToString();
            }
            catch (Exception exc)
            {
                response = new ResponseCC();
                responseStr = response.ToString();
            }

            return responseStr;
        }

    }
}
