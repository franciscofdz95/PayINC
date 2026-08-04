using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.XPath;

// PAYPAL BREADCRUMB
//using com.paypal.sdk.profiles;
//using ASPDotNetSamples.AspNet;
//using com.paypal.sdk.util;

namespace PaymentXP.BusinessObjects.PayPal
{
    public class PayPalServerObject
    {
        public static ResponseCC ExecuteTransaction(CreditCardTransaction ctrans)
        {
            ResponseCC response = null;

            if (ctrans.SourceApp == "IPN")
            {
                // in the case if IPN, we don't send to paypal.
                response = new ResponseCC();
                response.StatusID = Constant.RESULT_SUCCESS;

                response.TransactionID = ctrans.TransID.ToString();
                response.TransactionAmount = ctrans.Amount;
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ReferenceNumber = ctrans.ReferenceNumber;
                response.ResponseCode = "00";
                response.ResponseMessage = Constant.RESULTMSG_SUCCESS;

                response.ResponseTransactionID = ctrans.ResponseTransID;
            }
            else
            {

                try
                {

                    // PAYPAL BREADCRUMB

                    //// first we set the profile. (values taken from web.config)
                    //SetProfile.SessionProfile = ctrans.Profile;

                    //com.paypal.sdk.services.NVPCallerServices caller = PayPalAPI.PayPalAPIInitialize();


                    //string pStrrequestforNvp = ctrans.Encoder.Encode();


                    //// log request
                    //PayPalLogger.LogNVP(ctrans.Encoder);

                    //// peform the call
                    //string pStresponsenvp = caller.Call(pStrrequestforNvp);

                    //NVPCodec decoder = new NVPCodec();

                    //// decode our response
                    //decoder.Decode(pStresponsenvp);

                    //// log response
                    //PayPalLogger.LogNVP(decoder);

                    //string strAck = decoder["ACK"];

                    //if (strAck != null && (strAck == "Success" || strAck == "SuccessWithWarning"))
                    //{
                    //    response = new ResponseCC();

                    //    response.TransTypeID = ctrans.TransTypeID;
                    //    response.ResponseCode = "00";
                    //    response.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                    //    response.TransactionID = ctrans.TransID.ToString();
                    //    response.TransactionAmount = ctrans.Amount;
                    //    response.StatusID = Constant.RESULT_SUCCESS;
                    //    response.ReferenceNumber = ctrans.ReferenceNumber;
                        
                    //    if (decoder["TransactionID"] != null)
                    //    {
                    //        ctrans.ResponseTransID = decoder["TransactionID"];
                    //        ctrans.TransactionResponse.ResponseTransactionID = decoder["TransactionID"];
                    //        response.ResponseTransactionID = decoder["TransactionID"];
                    //    }

                    //    response.ResponseData = decoder;
                    //    ctrans.PayPalToken = (decoder["TOKEN"] != null) ? decoder["TOKEN"] : "";
                    //}
                    //else
                    //{
                       
                    //    string error_msg_from_paypal = CreditCardTransaction.GetPayPalErrors(decoder);

                    //    response = new ResponseCC();
                    //    response.TransactionID = ctrans.TransID.ToString();
                    //    response.TransactionAmount = ctrans.Amount;
                    //    response.StatusID = Constants.RESULT_SYSTEM_ERROR;
                    //    response.ResponseMessage = ctrans.ErrorResult;
                    //    response.ReferenceNumber = ctrans.ReferenceNumber;
                    //    response.HostMessage = error_msg_from_paypal;
                    //    ctrans.ErrorResult = error_msg_from_paypal;
                    //}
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
            }

            return response;
        }



        private static string BuildRequestData(CreditCardTransaction ctrans)
        {
            StringBuilder sb = new StringBuilder();

            return sb.ToString();
        }

        // PAYPAL BREADCRUMB
        //private static ResponseCC ParseResponseData(NVPCodec responseData)
        //{
        //    ResponseCC response = new ResponseCC();

        //    response.ResponseData = responseData;
        //    response.StatusID = 0;

        //    return response;
        //}

    }
}