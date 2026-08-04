using System;
using System.Collections.Generic;
using System.Runtime.Remoting;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using CommonUtility;
using PaymentXP.BusinessObjects.Logging;
using System.Net;
using System.Xml;
using RapidConnect.RapidConnectUtility;
using Paysafe.RapidConnect.Utility;

namespace PaymentXP.BusinessObjects.RapidConnect
{
    internal class ProcessorRapidConnect : Processor, iProcessor
    {
        CreditCardTransaction _CreditCardTransaction = null;
        MerchantApp _MerchantApp = null;
        private string filePath = Util.GetConfigFilePath("RapidConnect");
        private const int _FAILED_REQ_THRESHOLD = 3;
        private static int _FailedRequests = 0;

        public ProcessorRapidConnect(CreditCardTransaction transaction)
            : base(transaction)
        {
            try
            {
                this._CreditCardTransaction = transaction;

            }
            catch (Exception ex)
            {

            }
        }

        public ProcessorRapidConnect(CreditCardTransaction transaction, MerchantApp merchantapp)
            : base(transaction)
        {
            try
            {
                this._CreditCardTransaction = transaction;
                this._MerchantApp = merchantapp;
            }
            catch (Exception ex)
            {

            }

        }


        #region iProcessor Members

        public ResponseCC Order()
        {
            throw new NotImplementedException();
        }

        public ResponseCC AuthOnly()
        {
            ResponseCC response = SendRequest("AU");
            return response;
        }

        public ResponseCC AuthTicket()
        {
            return AuthOnly();
        }

        public ResponseCC AuthOrder()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Void()
        {
            ResponseCC response;

            try
            {
                response = SendRequest("AR");
            }
            catch
            {

            }

            //return sucess regardless if call above fails
            response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Credit()
        {
            //do a dummy credit
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Settle()
        {
            //do a dummy settle
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Rebill()
        {
            throw new NotImplementedException();
        }

        public ResponseCC BlindCredit()
        {
            // do a dummy credit here.
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC GatewayCheck()
        {
            throw new NotImplementedException();
        }

        public ResponseCC TimeOutReversal()
        {
            throw new NotImplementedException();
        }

        public ResponseCC AuthReversal()
        {
            return SendRequest("AR");
        }

        public ResponseCC Debit_AuthOnly()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_AuthTicket()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_Void()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_Settle()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Debit_Return()
        {
            throw new NotImplementedException();
        }

        public bool IsSettleCheck()
        {
            throw new NotImplementedException();
        }

        public ResponseCC VoidCreditCheck()
        {
            throw new NotImplementedException();
        }

        public ResponseCC GetInfo()
        {
            throw new NotImplementedException();
        }

        public ResponseCC Finalize()
        {
            throw new NotImplementedException();
        }

        #endregion

        private ResponseCC SendRequest(string actionCode)
        {
            ResponseCC response = new ResponseCC();

            string orderNumber;

            try
            {

               // response = RCServerObject.ExecuteTransaction(this._CreditCardTransaction);

                ProcessorRapidConnect._FailedRequests = 0;
            }
            catch (FaultException<RCFault> ex)
            {
                //this exception gets thrown from the compass proxy service
                switch (ex.Detail.ErrorCode)
                {
                    case 3001:
                        response.StatusID = Constant.RESULT_REQUEST_TIMEOUT;
                        break;

                    case 3002:
                        response.StatusID = Constant.RESULT_RESPONSE_TIMEOUT;
                        break;

                    default:
                        response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                        break;
                }

                ProcessorRapidConnect._FailedRequests++;
                response.ResponseMessage = ex.Detail.Message;
            }
            catch (FaultException<RCValidationFault> ex)
            {
                ProcessorRapidConnect._FailedRequests++;

                //this exception gets thrown from the compass proxy service
                response.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                response.ResponseMessage = ex.Detail.Message;
            }

            if (ProcessorRapidConnect._FailedRequests == ProcessorRapidConnect._FAILED_REQ_THRESHOLD)
            {
                //disable compass platform
                int result = this.SwitchPostAddress(this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID, false);

                if (result > 0)
                {
                    CommonUtility.Email.SendEmail("RAPIDCONNECT SERVICE DISABLED", string.Format("Disabled RapidConnect Service URL: {0}", this._CreditCardTransaction.Merchant.AuthPlatform.PostAddress), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                }
            }

            return response;
        }

    }
}
