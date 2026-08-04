//using System;
//using System.Collections.Generic;
//using System.Text;

//using System.Net;
//using System.IO;

//namespace PaymentXP.BusinessObjects
//{
//    public class ProcessorNMC:Processor, iProcessor
//    {

//        public ProcessorNMC(CreditCardTransaction transaction)
//            : base(transaction)
//        { }


//        string HttpPost2(string uri, string parameters)
//        {
//            WebRequest webRequest = WebRequest.Create(uri);
//            webRequest.ContentType = "application/x-www-form-urlencoded";
//            webRequest.Method = "POST";
//            byte[] bytes = Encoding.ASCII.GetBytes(parameters);
//            Stream os = null;
//            try
//            { // send the Post
//                webRequest.ContentLength = bytes.Length;   //Count bytes to send
//                os = webRequest.GetRequestStream();
//                os.Write(bytes, 0, bytes.Length);         //Send it
//            }
//            catch (WebException ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                if (os != null)
//                {
//                    os.Close();
//                }
//            }

//            try
//            { // get the response
//                WebResponse webResponse = webRequest.GetResponse();
//                if (webResponse == null)
//                { return null; }
//                StreamReader sr = new StreamReader(webResponse.GetResponseStream());
//                return sr.ReadToEnd().Trim();
//            }
//            catch (WebException ex)
//            {
//                throw ex;
//            }
//        } // end HttpPost 


//        private ResponseCC ParseResponseMessage(string strResponse)
//        {
//            ResponseCC response = new ResponseCC();
//            try
//            {
//                if (strResponse.Length > 0)
//                {
//                    char[] splitter = { '&' };
//                    char[] splitter1 = { '=' };
//                    string[] responseData = strResponse.Split(splitter);
//                    string[] strResult = null;


//                    foreach (string items in responseData)
//                    {
//                        strResult = items.Split(splitter1);
//                        if (strResult[0] == "ResultID") response.StatusID = Convert.ToInt32(strResult[1]);
//                        if (strResult[0] == "TransactionID") response.TransactionID = strResult[1];
//                        if (strResult[0] == "ReferenceNumber") response.ReferenceNumber = strResult[1];
//                        if (strResult[0] == "AuthorizationCode") response.AuthorizationCode = strResult[1];
//                        if (strResult[0] == "ResponseCode") response.ResponseCode = strResult[1];
//                        if (strResult[0] == "ResponseMessage") response.ResponseMessage = strResult[1];
//                        if (strResult[0] == "AVSResponseCode") response.AVSResponseCode = strResult[1];
//                        if (strResult[0] == "AVSResponseMessage") response.AVSResponseMessage  = strResult[1];
//                        if (strResult[0] == "CVV2ResponseCode") response.CVV2ResponseCode = strResult[1];
//                        if (strResult[0] == "CVV2ResponseMessage") response.CVV2ResponseMessage= strResult[1];
//                        if (strResult[0] == "CAVVResponseCode") response.CAVVResponseCode = strResult[1];
//                        if (strResult[0] == "CAVVResponseMessage") response.CAVVResponseMessage = strResult[1];
//                        if (strResult[0] == "HostMessage") response.HostMessage = strResult[1];
//                        if (strResult[0] == "HostResponseTime") response.HostResponseTime = strResult[1];
//                    }

                    

//                    if (response.ResponseCode == "000" || response.ResponseCode == "00" || response.ResponseCode == "AP")	 //debit card void return "AP" as approved.
//                    {
//                        response.StatusID = Constants.RESULT_SUCCESS;
//                        response.AuthorizationCode = response.AuthorizationCode;
//                        response.ResponseCode = "000";
//                        if (response.ResponseMessage == "") response.ResponseMessage = Constants.RESULTMSG_SUCCESS;
//                        response.ResponseMessage = response.ResponseMessage;
//                    }
//                    else
//                    {
//                        if (response.ResponseCode == Constants.RESULT_TIMEOUT.ToString() ||
//                            response.ResponseCode == Constants.RESULT_SYSTEM_ERROR.ToString() ||
//                            response.ResponseCode == Constants.RESULT_INVALID_INPUT_DATA.ToString() ||
//                            response.ResponseCode == Constants.RESULT_INVALID_RESPONSE_DATA.ToString())
//                            response.StatusID = int.Parse(response.ResponseCode);
//                        else
//                            response.StatusID = Constants.RESULT_PROVIDER_DENIAL;

//                        response.ResponseCode = response.ResponseCode;
//                        response.ResponseMessage = response.ResponseMessage;

//                        if (response.ResponseCode != "")
//                        {
//                            if (response.ResponseMessage == "")
//                            {
//                                response.ResponseMessage = ""; //Util.GetConfigValue(filePath, response.ResponseCode);
//                                response.HostMessage = ""; //Util.GetConfigValue(filePath, response.ResponseCode);
//                            }
//                            else
//                                response.HostMessage = response.ResponseMessage;
//                        }
//                        else
//                        {
//                            response.ResponseMessage = response.ResponseMessage;
//                            response.HostMessage = response.ResponseMessage;
//                        }
//                    }
//                }
//                else
//                {
//                    response.StatusID = Constants.RESULT_UNKNOWN;
//                }
//            }
//            catch (Exception ex)
//            {
//                throw ex;
//                //FDRLogger.LogError("ParseResponseMessage --> Source:" + ex.Source + "Message:" + ex.Message + "StackTracce:" + ex.StackTrace);
//            }

//            return response;

//        }
//        public ResponseCC AuthOnly()
//        {

//            //StringBuilder prms = new StringBuilder();
//            //prms.Append("Method=CreditCardAuthorize&");
//            //prms.Append("TerminalId=2421600010115&");
//            //prms.Append("TerminalKey=C1219987-F0CB-4DAF-B221-E9A1C83EB276&");
//            //prms.Append("AccountInfo=" + Transaction.CardNumber + "&");
//            //prms.Append("ExpirationInfo=" + Transaction.CardExpDate + "&");
//            //prms.Append("Amount=" + Transaction.CardNumber + "&");
//            //prms.Append("ClerkId=10001&");
//            //prms.Append("ReferenceNumber=" + Transaction.ReferenceNumber + "&");
//            //prms.Append("CVV2=" + Transaction.CardCVV2 + "&");
//            //prms.Append("AVSZip=" + Transaction.BillingZipcode + "&");
//            //prms.Append("AVSAddress=" + Transaction.BillingAddress + "&");
//            //prms.Append("Zip=" + Transaction.BillingZipcode + "&");
//            //prms.Append("Address=" + Transaction.BillingAddress + "&");
//            //prms.Append("XID=123&");
//            //prms.Append("CAVV=456&");
//            //prms.Append("PurchaseCode=&");
//            //prms.Append("TaxAmount=0.00&");
//            //prms.Append("TaxIndicator=Y&");
//            //prms.Append("ShipToCountryCode=840&");
//            //prms.Append("ShipToPostalCode=12345&");
//            //prms.Append("ShipFromPostalCode=12345&");
//            //prms.Append("productdesc=12345&");


//            //StringBuilder prms = new StringBuilder();
//            //prms.Append("Method=CreditCardAuthorize&");
//            //prms.Append("TerminalId=2421600010115&");
//            //prms.Append("TerminalKey=C1219987-F0CB-4DAF-B221-E9A1C83EB276&");
//            //prms.Append("AccountInfo=4111111111111111&");
//            //prms.Append("ExpirationInfo=1011&");
//            //prms.Append("Amount=1.00&");
//            //prms.Append("ClerkId=10001&");
//            //prms.Append("ReferenceNumber=121324&");
//            //prms.Append("CVV2=170&");
//            //prms.Append("AVSZip=92618&");
//            //prms.Append("AVSAddress=8855 research dr&");
//            //prms.Append("Zip=92618&");
//            //prms.Append("Address=8855 research dr&");
//            //prms.Append("XID=123&");
//            //prms.Append("CAVV=456&");
//            //prms.Append("PurchaseCode=&");
//            //prms.Append("TaxAmount=0.00&");
//            //prms.Append("TaxIndicator=Y&");
//            //prms.Append("ShipToCountryCode=840&");
//            //prms.Append("ShipToPostalCode=12345&");
//            //prms.Append("ShipFromPostalCode=12345&");
//            //prms.Append("productdesc=12345&");


//            //string strResponse = this.HttpPost2("https://webhost.nmconline.com/WebHost.aspx", prms.ToString());

//            string strResponse = "ResultID=0&TransactionID=12345&ReferenceNumber=test&AuthorizationCode=123abc&ResponseCode=00&ResponseMessage=Success";


//            return this.ParseResponseMessage(strResponse);

//        }

//        public ResponseCC AuthTicket()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public bool IsSettleCheck()
//        {
//            //To do
//            return false;
//        }

//        public ResponseCC VoidCreditCheck()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }
//        public ResponseCC Void()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Credit()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Settle()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Rebill()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC BlindCredit()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC GatewayCheck()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC TimeOutReversal()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC AuthReversal()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Debit_AuthOnly()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Debit_AuthTicket()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Debit_Void()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Debit_Settle()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Debit_Return()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Order()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC AuthOrder()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }


//        #region iProcessor Members


//        public ResponseCC GetInfo()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        public ResponseCC Finalize()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        #endregion

//        #region iProcessor Members

//        ResponseCC iProcessor.Order()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.AuthOnly()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.AuthTicket()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.AuthOrder()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Void()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Credit()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Settle()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Rebill()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.BlindCredit()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.GatewayCheck()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.TimeOutReversal()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.AuthReversal()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Debit_AuthOnly()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Debit_AuthTicket()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Debit_Void()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Debit_Settle()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Debit_Return()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        bool iProcessor.IsSettleCheck()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.VoidCreditCheck()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.GetInfo()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        ResponseCC iProcessor.Finalize()
//        {
//            throw new Exception("The method or operation is not implemented.");
//        }

//        #endregion
//    }
//}
