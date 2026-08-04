using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects.FDR;
using System.Net;

namespace PaymentXP.BusinessObjects
{
    public class ProcessorFDR : Processor, iProcessor
    {
        FDRServerObject m_serverObject = null;
        CreditCardTransaction m_creditCardTransaction = null;
        private string filePath = Util.GetConfigFilePath("FDRConfig");

        public ProcessorFDR(CreditCardTransaction transaction)
            : base(transaction)
        {
            m_serverObject = new FDRServerObject();
            this.m_creditCardTransaction = transaction;
        }

        public ResponseCC AuthOnly()
        {
            m_creditCardTransaction.Currency = "840";
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCAuthorize, this.m_creditCardTransaction);
            return this.ParseResponseMessage(strResponse);
        }

        public ResponseCC AuthTicket()
        {
            m_creditCardTransaction.Currency = "840";
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCCharge, this.m_creditCardTransaction);
            return this.ParseResponseMessage(strResponse);
        }

        public bool IsSettleCheck()
        {
            if (string.IsNullOrEmpty(m_creditCardTransaction.SettleDate))
                return false;
            else
                return true;

        }

        public ResponseCC VoidCreditCheck()
        {
            // do a dummy voidcreditchect here. trans to settle is included in the settlement file (tap trans).            
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;

        }

        public ResponseCC Void()
        {
            // old code as of: 2011-03-16
            //// do a dummy void here. 
            //ResponseCC response = new ResponseCC();

            //response.StatusID = Constant.RESULT_SUCCESS;
            //response.ResponseMessage = "APPROVED";

            //return response;

            // new code as of: 2011-03-16
            // ability to create and send a full reversal of an existing successful authorization
            //string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCVoid, this.m_creditCardTransaction);
            //return this.ParseResponseMessage(strResponse); 


            // do a dummy void here. trans to settle is included in the settlement file (tap trans).            
            //ResponseCC response = new ResponseCC();
            //response.StatusID = Constant.RESULT_SUCCESS;
            //response.ResponseMessage = "APPROVED";
            //return response;

            try
            {
                string strResponse = string.Empty;

                switch (m_creditCardTransaction.OriginalTransTypeID)
                {
                    case TransTypeID.CCAuthorize:
                    case TransTypeID.CCCharge:
                        strResponse = this.m_serverObject.SendRequest(TransTypeID.CCVoid, this.m_creditCardTransaction);
                        break;
                }



            }
            catch { }

            //return sucess regardless if call above fails
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";
            return response;



        }

        public ResponseCC Credit()
        {
            // do a dummy credit here. trans to credit is included in the settlement file (tap trans).            
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;
        }

        public ResponseCC Settle()
        {
            // do a dummy settle here. trans to settle is included in the settlement file (tap trans).            
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = Util.GetConfigValue(filePath, "00");

            return response;
        }

        public ResponseCC Rebill()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC BlindCredit()
        {
            // do a dummy credit here. trans to credit is included in the settlement file (tap trans).            
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            return response;
        }

        public ResponseCC GatewayCheck()
        {
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCCommTest, this.m_creditCardTransaction);

            // for test
            //strResponse = "FDR_ResponseCode=00&FDR_ResponseMessage=APROVED OR COMPLETED SUCCESSFULLY";

            return this.ParseResponseMessage(strResponse);
        }

        public ResponseCC TimeOutReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_AuthOnly()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_AuthTicket()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Void()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Settle()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Return()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private ResponseCC ParseResponseMessage(string strResponse)
        {
            ResponseCC result = new ResponseCC();
            try
            {
                if (strResponse.Length > 0)
                {
                    char[] splitter = { '&' };
                    char[] splitter1 = { '=' };
                    string[] responseData = strResponse.Split(splitter);
                    string[] strResult = null;

                    string strAuthCode = string.Empty;
                    string strResponseCode = string.Empty;
                    string strResponseMsg = string.Empty;
                    string strAVSResponseCode = string.Empty;
                    string strAVSResponseMsg = string.Empty;
                    string strCVV2ResponseCode = string.Empty;
                    string strCVV2ResponseMsg = string.Empty;
                    string strCAVVResponseCode = string.Empty;
                    string strCAVVResponseMsg = string.Empty;
                    string strResponseTransID = string.Empty;
                    string strAuthCharID = string.Empty;
                    string strValidationCode = string.Empty;
                    string strMarketSpecData = string.Empty;
                    string strCardLevelResults = string.Empty;

                    foreach (string items in responseData)
                    {
                        strResult = items.Split(splitter1);
                        if (strResult[0] == "FDR_AuthorizationCode") strAuthCode = strResult[1];
                        if (strResult[0] == "FDR_ResponseCode") strResponseCode = strResult[1];
                        if (strResult[0] == "FDR_ResponseMessage") strResponseMsg = strResult[1];
                        if (strResult[0] == "FDR_AVSResponseCode") strAVSResponseCode = strResult[1];
                        if (strResult[0] == "FDR_AVSResponseMsg") strAVSResponseMsg = strResult[1];
                        if (strResult[0] == "FDR_CVV2ResponseCode") strCVV2ResponseCode = strResult[1];
                        if (strResult[0] == "FDR_CVV2ResponseMsg") strCVV2ResponseMsg = strResult[1];
                        if (strResult[0] == "FDR_CAVVResponseCode") strCAVVResponseCode = strResult[1];
                        if (strResult[0] == "FDR_CAVVResponseMsg") strCAVVResponseMsg = strResult[1];
                        if (strResult[0] == "FDR_ResponseTransID") strResponseTransID = strResult[1];
                        if (strResult[0] == "FDR_AuthCharID") strAuthCharID = strResult[1];
                        if (strResult[0] == "FDR_ValidationCode") strValidationCode = strResult[1];
                        if (strResult[0] == "FDR_MarketSpecData") strMarketSpecData = strResult[1];
                        if (strResult[0] == "CardLevelResults") strCardLevelResults = strResult[1];
                    }

                    result.AVSResponseCode = strAVSResponseCode;
                    result.AVSResponseMessage = strAVSResponseMsg;
                    result.CVV2ResponseCode = strCVV2ResponseCode;
                    result.CVV2ResponseMessage = strCVV2ResponseMsg;
                    result.CAVVResponseCode = strCAVVResponseCode;
                    result.CAVVResponseMessage = strCAVVResponseMsg;
                    result.ResponseTransactionID = strResponseTransID;
                    result.AuthorizationCharID = strAuthCharID;
                    result.ValidationCode = strValidationCode;
                    result.MarketSpecData = strMarketSpecData;
                    result.ProductId = string.IsNullOrEmpty(strCardLevelResults) ? string.Empty : strCardLevelResults.Trim();

                    if (strResponseCode == "000" || strResponseCode == "00" || strResponseCode == "AP")	 //debit card void return "AP" as approved.
                    {
                        result.StatusID = Constant.RESULT_SUCCESS;
                        result.AuthorizationCode = strAuthCode;
                        result.ResponseCode = "00";
                        if (strResponseMsg == string.Empty) strResponseMsg = Constant.RESULTMSG_SUCCESS;
                        result.ResponseMessage = strResponseMsg;
                    }
                    else
                    {
                        if (strResponseCode == Constant.RESULT_TIMEOUT.ToString() ||
                            strResponseCode == Constant.RESULT_SYSTEM_ERROR.ToString() ||
                            strResponseCode == Constant.RESULT_INVALID_INPUT_DATA.ToString() ||
                            strResponseCode == Constant.RESULT_INVALID_RESPONSE_DATA.ToString())
                            result.StatusID = int.Parse(strResponseCode);
                        else
                            result.StatusID = Constant.RESULT_PROVIDER_DENIAL;

                        result.ResponseCode = strResponseCode;
                        result.ResponseMessage = strResponseMsg;

                        if (strResponseCode != string.Empty)
                        {
                            if (result.ResponseMessage == string.Empty)
                            {
                                result.ResponseMessage = Util.GetConfigValue(this.filePath, strResponseCode);
                                result.HostMessage = Util.GetConfigValue(this.filePath, strResponseCode);
                            }
                            else
                                result.HostMessage = result.ResponseMessage;
                        }
                        else
                        {
                            result.ResponseMessage = strResponseMsg;
                            result.HostMessage = strResponseMsg;
                        }
                    }
                }
                else
                {
                    result.StatusID = Constant.RESULT_UNKNOWN;
                }
            }
            catch (Exception ex)
            {
                FDRLogger.LogError("ParseResponseMessage --> Source:" + ex.Source + "Message:" + ex.Message + "StackTracce:" + ex.StackTrace);
            }

            return result;
        }

        public ResponseCC Order()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthOrder()
        {
            throw new Exception("The method or operation is not implemented.");
        }


        #region iProcessor Members


        public ResponseCC GetInfo()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Finalize()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion


        public ResponseCC Credit_Auth(TransTypeID transTypeID)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Fady Massoud
        /// PXP-11104 VPR 10/30/2019 
        /// </summary>
        /// <returns></returns>
        public ResponseCC Credit_Reversal()
        {
            return new ResponseCC() { StatusID = Constants.RESULT_SYSTEM_ERROR, ResponseMessage = "CREDIT REVERSAL NOT ALLOWED ON THIS TRANSACTION", ResponseCode = "519" };
        }
    }
}
