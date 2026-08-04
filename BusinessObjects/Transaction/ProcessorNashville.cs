using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects.Nashville;

namespace PaymentXP.BusinessObjects
{
    public class ProcessorNashville : Processor, iProcessor
    {
        BaseNashvilleServerObject m_serverObject = null;
        CreditCardTransaction m_creditCardTransaction = null;
        private string filePath = Util.GetConfigFilePath("NashvilleConfig");

        public ProcessorNashville(CreditCardTransaction transaction)
            : base(transaction)
        {
            m_serverObject = BaseNashvilleServerObject.GetVersionOrDefault(transaction);
            this.m_creditCardTransaction = transaction;            
        }

        public ResponseCC AuthOnly()
        {
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCAuthorize, this.m_creditCardTransaction);
            return this.ParseResponseMessage(strResponse);
        }

        public ResponseCC AuthPartialOnly()
        {
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCAuthorizePartial, this.m_creditCardTransaction);
            return this.ParseResponseMessage(strResponse);
        }

        public ResponseCC AuthTicket()
        {
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCCharge, this.m_creditCardTransaction);
            return this.ParseResponseMessage(strResponse);
        }

        public ResponseCC Credit_Auth(TransTypeID transTypeID)
        {
            string strResponse = string.Empty;
            if (this.m_creditCardTransaction.IsOnlineRefundAuth)
            {
                if (transTypeID.Equals(TransTypeID.CCReturn))
                    strResponse = this.m_serverObject.SendRequest(TransTypeID.CCReturn, this.m_creditCardTransaction);
                else if (transTypeID.Equals(TransTypeID.CCReturnBlind))
                    strResponse = this.m_serverObject.SendRequest(TransTypeID.CCReturnBlind, this.m_creditCardTransaction);
                return this.ParseResponseMessage(strResponse);
            }
            return new ResponseCC();
        }

        public ResponseCC Credit_Reversal()
        {
            if (this.m_creditCardTransaction.IsOnlineRefundAuth)
            {
                string strResponse = string.Empty;
                strResponse = this.m_serverObject.SendRequest(TransTypeID.CCCreditReversal, this.m_creditCardTransaction);
                return this.ParseResponseMessage(strResponse);
            }
            else
            {
                ResponseCC response = new ResponseCC();
                response.StatusID = Constant.RESULT_INVALID_TRANSACTION;
                response.ResponseMessage = "Credit Reversal is not supported";
                response.ResponseCode = "16";

                return response;
            }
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
            //// do a dummy void here. trans to settle is included in the settlement file (tap trans).            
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
            //strResponse = "Nashville_ResponseCode=00&Nashville_ResponseMessage=APROVED OR COMPLETED SUCCESSFULLY";

            return this.ParseResponseMessage(strResponse);
        }

        public ResponseCC TimeOutReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthReversal()
        {
            //throw new Exception("The method or operation is not implemented.");
            string strResponse = this.m_serverObject.SendRequest(TransTypeID.CCAuthorizePartial, this.m_creditCardTransaction);
            return this.ParseResponseMessage(strResponse);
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
                    string strTable14Data = string.Empty;
                    string strTableVIData = string.Empty;
                    string strTable55Data = string.Empty;
                    string strPartialAuthAmount = string.Empty;

                    foreach (string items in responseData)
                    {
                        strResult = items.Split(splitter1);
                        if (strResult[0] == "Nashville_AuthorizationCode") strAuthCode = strResult[1];
                        if (strResult[0] == "Nashville_ResponseCode") strResponseCode = strResult[1];
                        if (strResult[0] == "Nashville_ResponseMessage") strResponseMsg = strResult[1];
                        if (strResult[0] == "Nashville_AVSResponseCode") strAVSResponseCode = strResult[1];
                        if (strResult[0] == "Nashville_AVSResponseMsg") strAVSResponseMsg = strResult[1];
                        if (strResult[0] == "Nashville_CVV2ResponseCode") strCVV2ResponseCode = strResult[1];
                        if (strResult[0] == "Nashville_CVV2ResponseMsg") strCVV2ResponseMsg = strResult[1];
                        if (strResult[0] == "Nashville_CAVVResponseCode") strCAVVResponseCode = strResult[1];
                        if (strResult[0] == "Nashville_CAVVResponseMsg") strCAVVResponseMsg = strResult[1];
                        if (strResult[0] == "Nashville_ResponseTransID") strResponseTransID = strResult[1];
                        if (strResult[0] == "Nashville_AuthCharID") strAuthCharID = strResult[1];
                        if (strResult[0] == "Nashville_ValidationCode") strValidationCode = strResult[1];
                        if (strResult[0] == "Nashville_MarketSpecData") strMarketSpecData = strResult[1];
                        if (strResult[0] == "Nashville_Table14Data") strTable14Data = strResult[1];

                        if (strResult[0] == "Nashville_TableVIData")
                        {
                            strTableVIData = strResult[1];

                            //check to see if the value is null or white space
                            if (!string.IsNullOrWhiteSpace(strTableVIData))
                            {
                                //product id is not null or a white space, now we 
                                //check for the length so that we can extract the 
                                //product id
                                if (strTableVIData.Length >= 4)
                                {
                                    //it is now safe for us to do a substring becus we verified the length
                                    strTableVIData = strTableVIData.Substring(2, 2).Trim();
                                }
                            }
                            else
                            {
                                strTableVIData = string.Empty;
                            }
                        }

                        //Code added by Jesus Godinez for DM-84
                        if(strResult[0] == "Nashville_Table55Data")
                        {
                            strTable55Data = strResult[1];

                            //check to see if the value is null or white space
                            if (!string.IsNullOrWhiteSpace(strTable55Data))
                            {
                                //product id is not null or a white space, now we 
                                //check for the length so that we can extract the 
                                //product id
                                if (strTable55Data.Length >= 3)
                                {
                                    //it is now safe for us to do a substring becus we verified the length
                                    strTable55Data = strTable55Data.Substring(1, 2).Trim();
                                }
                            }
                            else
                            {
                                strTable55Data = string.Empty;
                            }
                        }

                        //DM-1392
                        if (strResult[0] == "Nashville_PartialAuthAmount") 
                            strPartialAuthAmount = strResult[1];
                    }

                    result.AVSResponseCode = strAVSResponseCode;
                    result.AVSResponseMessage = strAVSResponseMsg;
                    result.CVV2ResponseCode = strCVV2ResponseCode;
                    result.CVV2ResponseMessage = strCVV2ResponseMsg;
                    result.CAVVResponseCode = strCAVVResponseCode;
                    result.CAVVResponseMessage = strCAVVResponseMsg;
                    result.TransactionID = strResponseTransID;
                    result.ResponseTransactionID = strResponseTransID;
                    result.AuthorizationCharID = strAuthCharID;
                    result.ValidationCode = strValidationCode;
                    result.MarketSpecData = strMarketSpecData;
                    result.Table14Data = strTable14Data;
                    result.ProductId = strTableVIData;
                    //Added by Chandra for PXP-9878
                    result.InitialTransactionID = strResponseTransID;

                    //Added by Jesus Godinez for DM-84
                    result.MerchantAdviceCode = strTable55Data;


                    if (strResponseCode == "000" || strResponseCode == "00" || strResponseCode == "AP" || strResponseCode == "85")	 //debit card void return "AP" as approved.
                    {
                        result.StatusID = Constant.RESULT_SUCCESS;
                        result.AuthorizationCode = strAuthCode;
                        result.ResponseCode = "00";
                        if (strResponseMsg == string.Empty) strResponseMsg = Constant.RESULTMSG_SUCCESS;
                        result.ResponseMessage = strResponseMsg;

                        //if (!string.IsNullOrEmpty(strPartialAuthAmount)) 
                        //{ 
                        //    result.PartialAuthAmount = strPartialAuthAmount; 
                        //}
                    }
                    else if (!string.IsNullOrEmpty(strPartialAuthAmount) && strResponseCode == Constant.RESULT_INSUFFICIENT_FUNDS.ToString())   //Partial Auth returns "10" as approved.
                    {
                        result.StatusID = Constant.RESULT_SUCCESS;
                        result.AuthorizationCode = strAuthCode;
                        result.ResponseCode = "10";
                        result.PartialAuthAmount = strPartialAuthAmount;
                        
                        if (strResponseMsg == string.Empty) 
                            strResponseMsg = Constant.RESULTMSG_SUCCESS;                        
                        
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
                NashvilleLogger.LogError("ParseResponseMessage --> Source:" + ex.Source + "Message:" + ex.Message + "StackTracce:" + ex.StackTrace);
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
    }
}
