using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using PaymentXP.BusinessObjects.Logging;
using PaymentXP.BusinessObjects.TsysHarris.Exceptions;
using CommonUtility;
using System.Net.Sockets;
using System.Net;

namespace PaymentXP.BusinessObjects.TsysHarris
{
   public class ProcessorTsysHarris : Processor, iProcessor
    {

        private IRemoteTsysHarrisService _RemTsysHarrisObject;
        private CreditCardTransaction _CreditCardTransaction;
        private const string _TPPId = "TMP515";
        private const int _FAILED_REQ_THRESHOLD = 3;
        private static List<string> _SupportedCurrencies = new List<string>();
        private static int _FailedRequests = 0;
        const char stx = (char)2;
        const char etx = (char)3;
        const char fs = (char)28;
        const char gs = (char)29;
        const char sp = (char)32;
        const string SPACE = " ";
        const char SPACEC = ' ';
        const string ZERO = "0";
        const char ZEROC = '0';

        private enum TransactionType
        {
            Auth = 1,
            AuthReversal = 2,
        }

        private IRemoteTsysHarrisService RemTsysHarrisObject
        {
            get
            {
                if (this._RemTsysHarrisObject == null)
                    this._RemTsysHarrisObject = this.GetRemoteObject();

                return this._RemTsysHarrisObject;
            }
        }

        static ProcessorTsysHarris()
        {
            ProcessorTsysHarris._SupportedCurrencies.Add("036");   //australian dollar
            ProcessorTsysHarris._SupportedCurrencies.Add("978");   //euro
            ProcessorTsysHarris._SupportedCurrencies.Add("124");   //canadian dollar
            ProcessorTsysHarris._SupportedCurrencies.Add("208");   //danish krone
            ProcessorTsysHarris._SupportedCurrencies.Add("344");   //hong kong dollar
            ProcessorTsysHarris._SupportedCurrencies.Add("356");   //indian rupee
            ProcessorTsysHarris._SupportedCurrencies.Add("392");   //yen
            ProcessorTsysHarris._SupportedCurrencies.Add("756");   //swiss franc
            ProcessorTsysHarris._SupportedCurrencies.Add("458");   //malaysian ringgit
            ProcessorTsysHarris._SupportedCurrencies.Add("554");   //new zealand dollar
            ProcessorTsysHarris._SupportedCurrencies.Add("578");   //norwegian krone
            ProcessorTsysHarris._SupportedCurrencies.Add("643");   //russian ruble
            ProcessorTsysHarris._SupportedCurrencies.Add("702");   //singapore dollar
            ProcessorTsysHarris._SupportedCurrencies.Add("752");   //swedish krona
            ProcessorTsysHarris._SupportedCurrencies.Add("764");   //thai baht
            ProcessorTsysHarris._SupportedCurrencies.Add("784");   //UAE dirham
            ProcessorTsysHarris._SupportedCurrencies.Add("826");   //UK GBP
            ProcessorTsysHarris._SupportedCurrencies.Add("840");   //USD
        }

        public ProcessorTsysHarris(CreditCardTransaction transaction)
            : base(transaction)
        {
            this._CreditCardTransaction = transaction;
        }

        public ProcessorTsysHarris(CreditCardTransaction transaction, bool dummyAction)
            : base(transaction, dummyAction)
        {
            this._CreditCardTransaction = transaction;
            this.DummyAction = dummyAction;
        }

        public ResponseCC Order()
        {
            throw new NotImplementedException();
        }

        public ResponseCC AuthOnly()
        {
            return SendRequest("AU");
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
            try
            {
                SendRequest("AR");
            }
            catch
            {

            }

            //dummy void
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Credit()
        {
            //dummy credit
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Settle()
        {
            ResponseCC response = new ResponseCC();
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseMessage = "APPROVED";

            return response;
        }

        public ResponseCC Rebill()
        {
            throw new NotImplementedException();
        }

        public ResponseCC BlindCredit()
        {
            ResponseCC response = new ResponseCC();

            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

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

        #region Private methods

        private static Socket _TsysHarrisSocket;

        /// <summary>
        /// callback method for aysnc connection to TsysHarris
        /// </summary>
        /// <param name="asyn">async result object</param>
        private static void OnTsysHarrisConnection(IAsyncResult asyn)
        {
            try
            {
                //we're connected! villagers rejoice!
                _TsysHarrisSocket.EndConnect(asyn);

                //instantiate the TsysHarris socket data object so we can keep track of all the data we've received
                TsysHarrisSocketData state = new TsysHarrisSocketData(_TsysHarrisSocket.ReceiveBufferSize);


                _TsysHarrisSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
            }
            catch (SocketException ex)
            {
              
            }
            catch (Exception ex)
            {
               
            }
        }

        /// <summary>
        /// callback method for data received from TsysHarris. this method will check to see if we have a complete
        /// response. if we do not have a complete response then this method will recursively read for more data
        /// until we have a complete method. since this method is recursive, we'll need to be careful and try to
        /// anticipate cases where socket reads do not end.
        /// </summary>
        /// <param name="asyn">async result object used to track our received data</param>
        private static void OnDataReceived(IAsyncResult asyn)
        {
            try
            {
                //we've got data!
                TsysHarrisSocketData state = asyn.AsyncState as TsysHarrisSocketData;

                // Read data from the remote device.
                int bytesRead = _TsysHarrisSocket.EndReceive(asyn);

                XPLogger.CompassRootLog.InfoFormat("Received {0} bytes from TsysHarris.", bytesRead);

                if (bytesRead > 0)
                {
                    // There might be more data, so  store the data received so far.
                    state.AppendData(bytesRead);

                    //lets keep this reading rainbow alive!
                    _TsysHarrisSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
                }
                else
                {

                    //_TsysHarrisSocket.Close(1);
                }
            }
            
            catch (Exception ex)
            {
                
                _TsysHarrisSocket.Close(1);
            }
        }

        private Dictionary<string, ResponseHandle> _ResponseCollection = new Dictionary<string, ResponseHandle>();

        /// <summary>
        /// callback method for p74v request sent to compass
        /// </summary>
        /// <param name="asyn"></param>
        private static void OnDataSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _TsysHarrisSocket.EndSend(asyn);
              
            }
            catch (Exception ex)
            {
                _TsysHarrisSocket.Close(1);
            }
            
        }

        private  byte[] SynchronousConnect(byte[] request, string TransID)
        {
           
            byte[] bytes = new byte[2000];

            try {
                
                string _IPAddress = "208.205.40.121";
                IPAddress ipAddress = IPAddress.Parse(_IPAddress);
                IPEndPoint remoteEP = new IPEndPoint(ipAddress,15004);
                Socket sender = new Socket(AddressFamily.InterNetwork, 
                    SocketType.Stream, ProtocolType.Tcp );

                try 
                {
                    sender.Connect(remoteEP);
                    // Send the data through the socket.
                    int bytesSent = sender.Send(request);
                    // Receive the response from the socket.
                    int bytesRec = sender.Receive(bytes);
                    // Close the socket.
                    sender.Shutdown(SocketShutdown.Both);
                    sender.Close();
                } 
            
                catch (ArgumentNullException ane)
                {
                    Console.WriteLine("ArgumentNullException : {0}",ane.ToString());
                } 
                catch (SocketException se)
                {
                    Console.WriteLine("SocketException : {0}",se.ToString());
                }
                catch (Exception e) 
                {
                    Console.WriteLine("Unexpected exception : {0}", e.ToString());
                }

        } 
        
        catch (Exception e) 
        {
            Console.WriteLine( e.ToString());
        }

        return bytes;
    }

        private byte[] Connect(byte[] request, string TransID)
        {
            byte[] response = new byte[5000];
            System.Threading.ManualResetEvent waitHandle = new System.Threading.ManualResetEvent(false);
            _TsysHarrisSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            string _IPAddress = "208.205.40.121";
            
            IAsyncResult res = _TsysHarrisSocket.BeginConnect(IPAddress.Parse(_IPAddress), 15004, new AsyncCallback(OnTsysHarrisConnection), null);
            if (!res.AsyncWaitHandle.WaitOne(5000))
            {
                //connection timed out
                XPLogger.TsysHarrisLog.FatalFormat("Connection to TsysHarris Gateway timed out.");
                throw new TsysHarrisException("Connection to TsysHarris timed out.", 11004);
            }
            lock (_ResponseCollection)
            {
                _ResponseCollection.Add(TransID.ToString(), new ResponseHandle(TransID.ToString(), waitHandle));
            }

            //try
            //{
            //    res = _TsysHarrisSocket.BeginSend(request, 0, request.Length, SocketFlags.None, new AsyncCallback(OnDataSent), null);
            //}


            //catch (Exception ex)
            //{

            //}

            //if (res.AsyncWaitHandle.WaitOne(5000))
            //{
              
            //    if (waitHandle.WaitOne(5000))
            //    {
            //        lock (_ResponseCollection)
            //        {
            //            ResponseHandle rh;

            //            //get the byte response and remove the order number from the cache
            //            if (_ResponseCollection.TryGetValue(TransID, out rh))
            //            {
            //                response = rh.ResponseBytes;
            //                _ResponseCollection.Remove(TransID);
            //            }
            //            else
            //            {
            //                //we got issues if we're in here
            //                throw new TsysHarrisException(string.Format("Unable to retrieve response for transaction ID [{0}].", TransID), 11003);
            //            }
            //        }
            //    }
              
            //    else
            //    {
            //        //we timed out on the response
                   
            //        throw new TsysHarrisException(string.Format("TsysHarris response timed out for transaction ID [{0}].", TransID), 11002);
            //    }
            //}
           
            return response;
        }

        private ResponseCC SendRequest(string actionCode)
        {
            ResponseCC response = new ResponseCC();

            if (this.RemTsysHarrisObject == null)
            {
                ProcessorTsysHarris._FailedRequests++;

                //TO DO: need to create a response to notify caller that we can't access the TsysHarrisClient remote object
                response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = "Internal system error";
                return response;
            }

            string orderNumber;

            try
            {
                //auth reversal will require the original transaction id
                if (actionCode == "AR")
                    orderNumber = GetMerchantOrderNumber(this._CreditCardTransaction.OriginalTransID, 22);
                else
                    orderNumber = GetMerchantOrderNumber(this._CreditCardTransaction.TransID, 22);

                byte[] req = this.GetRequestData(actionCode, orderNumber);

                //byte[] resp = this.RemTsysHarrisObject.SendRequest(this._CreditCardTransaction.TransID, orderNumber, req);

                byte[] resp = this.SynchronousConnect(req, _CreditCardTransaction.TransID.ToString());
                response = this.ParseResponse(resp, this._CreditCardTransaction.TransID);

                ProcessorTsysHarris._FailedRequests = 0;
            }
            catch (TsysHarrisValidationException ex)
            {
                response.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                response.ResponseMessage = ex.Message;
            }
            catch (TsysHarrisException ex)
            {
                //this only get's thrown if we have an invalida ction code
                response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                response.ResponseMessage = ex.Message;
            }
            catch (FaultException<TsysHarrisFault> ex)
            {
                //this exception gets thrown from the TsysHarris proxy service
                switch (ex.Detail.ErrorCode)
                {
                    case 11001:
                        response.StatusID = Constant.RESULT_REQUEST_TIMEOUT;
                        break;

                    case 11002:
                        response.StatusID = Constant.RESULT_RESPONSE_TIMEOUT;
                        break;

                    default:
                        response.StatusID = Constant.RESULT_SYSTEM_ERROR;
                        break;
                }

                ProcessorTsysHarris._FailedRequests++;
                response.ResponseMessage = ex.Detail.Message;
            }
            catch (FaultException<TsysHarrisValidationFault> ex)
            {
                ProcessorTsysHarris._FailedRequests++;

                //this exception gets thrown from the TsysHarris proxy service
                response.StatusID = Constant.RESULT_INVALID_INPUT_DATA;
                response.ResponseMessage = ex.Detail.Message;
            }

            if (ProcessorTsysHarris._FailedRequests == ProcessorTsysHarris._FAILED_REQ_THRESHOLD)
            {
                //disable TsysHarris platform
                int result = this.SwitchPostAddress(this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID, false);

                if (result > 0)
                {
                    CommonUtility.Email.SendEmail("TSYSHARRIS SERVICE DISABLED", string.Format("Disabled TsysHarris Service URL: {0}", this._CreditCardTransaction.Merchant.AuthPlatform.PostAddress), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                }
            }

            return response;
        }

        public byte[] GetRequestData(string actionCode, string merchantNumber)
        {
            StringBuilder groupI = GetGroupIData(actionCode, merchantNumber);
            groupI.Append(GetGroupIIIData().ToString());

            byte[] request =  Encoding.ASCII.GetBytes(groupI.ToString());
            request[request.Length-1] = calculateLRC(request);

            return request;
        }

        private static byte calculateLRC(byte[] bytes)
        {
            byte LRC = 0;
            for (int i = 0; i < bytes.Length; i++)
            {
                LRC ^= bytes[i];
            }
            return LRC;
        }

        //MOTO/e-Commerce
        private static string GetGIIIV014(string indicator, bool includeGS)
        {
            if (includeGS)
            {
                return "014" + indicator + gs;
            }

            else
            {
                return "014" + indicator;
            }
        }

        //Card verification code 2
        private static string GetGIIIV007(string cvv, bool includeGS)
        {
            string data = string.Empty;

            if (string.IsNullOrEmpty(cvv))
            {
                data = ZERO + ZERO + SPACE + SPACE + SPACE + SPACE;
            }
            else
            {
                if (cvv == "000")
                {
                    // Verification Code is present but illegible
                    data = "21" + SPACEC + SPACEC + SPACEC + SPACEC;
                }
                else
                {
                    // Verification code is present / Response code and the Verification Code result code should be returned
                    data = "11" + cvv.PadLeft(4, SPACEC);
                }
            }

            if (includeGS)
                return "007" + data + gs;

            return "007" + data;
        }

        //Developer Information - As we are a Gateway
        private static string GetGIIIV020(bool includeGS)
        {
            if (includeGS)
                return "020" + "001132" + "1234" + fs + fs + gs; //The Developer and Veriosn IDs are hardcoded

            return "020" + "001132" + "1234" + fs + fs;
        }

        private StringBuilder GetGroupIData(string actionCode, string merchantNumber)
        {
            StringBuilder groupI = new StringBuilder();

            
            //byte[] groupI = new byte[399];
            //int offset = 0;

            //0 - 3 constant request header
            groupI.Append("D0.");

            //4-9 Merchant Acquirer BIN  - Get this information from Eric/Wilson
           // groupI.Append(_CreditCardTransaction.Merchant.Tsys_AcquirerBin);
            groupI.Append("654321");

            //10-21 Merchant NUmber  - Right Justified and ZeroFill
            groupI.Append(merchantNumber.PadLeft(12, '0'));
           
            //22-25 Store NUmber  - Right Justified and ZeroFill, hard coded to Zeros
            groupI.Append("5999");
         
            //26-29 Terminal NUmber  - Right Justified and ZeroFill
            groupI.Append("1515");

            //30 Device Code - Hardcoded to third party developers.
            groupI.Append("Q");

            //31 Industry Code  - Direct Marketing
            groupI.Append("D");

            //32-34 currency code, only process USD for now
            if (ProcessorTsysHarris._SupportedCurrencies.Contains(this._CreditCardTransaction.Currency.Trim()))
            {
                groupI.Append(this._CreditCardTransaction.Currency.Trim());
                
            }
            else
                throw new TsysHarrisValidationException(string.Format("Invalid Currency Code [{0}].", this._CreditCardTransaction.Currency), 12003);

            //35-37 CountryCode, only process USA for now - Check which is correct field
             groupI.Append("840");
           
            //38-46 City Code - Zip Code of the Merchant - Check the right field
            if (IsAlphaNumericSpace(_CreditCardTransaction.BillingZip, 9))
                //groupI.Append(_CreditCardTransaction.Merchant.BusinessZip.PadRight(9, ' '));
                groupI.Append(("92840").PadRight(9, ' '));

            else
                throw new TsysHarrisValidationException(string.Format("Invalid Billing Zip Code [{0}].", this._CreditCardTransaction.BillingZip.Trim()), 12007);
           

            //47-48 Language Indicator - Hard coded to English (00)
            groupI.Append("00");

            //49-51 Time Zone Differential - Hard coded to California Time 708
            groupI.Append("708");

            //52-55 Merchant Category Code - SIC Code
            //groupI.Append(_CreditCardTransaction.Merchant.SicCode);
            groupI.Append("7372");


            //56 - Requested ACI - Hard coded to Device not CPS capable
            groupI.Append("N");// N - ASCII 78

            //57-60 - Transaction Sequence Number
            //Send the last 4 of the transaction ID from our system, if the last 4 are 0000 send 0001 as teh valid values is 0001 - 9999

            string transid = "123456789";
            //string transid = _CreditCardTransaction.TransID.ToString();
            String strseqnum = transid.Substring(transid.Length - 4, 4);
            strseqnum= (strseqnum.Equals("0000")) ? "0001" : strseqnum;
            groupI.Append(strseqnum);

            if (_CreditCardTransaction.Amount > 0.00m)
            {
                groupI.Append("56");                                        // Transaction Code = Card Not Present
                groupI.Append("N");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
            }
            else
            {
                groupI.Append("58");                                        // Transaction Code = Card Authentication (Zero Authorization)
                groupI.Append("@");                                         // Cardholder ID Code = Card Not Present: Includes e-Commerce and Full Address Verification Data
            }

            //byte 64 Account DataSource - Manually keyed, terminal has no card reading capability
            groupI.Append("@"); // P - ASCII 80

            //byte 65-143 - Customer Data Field - Only Manually Entered data now 
            string customerdata = GetCustomerTransactionData();
            groupI.Append(customerdata); 
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes((_CreditCardTransaction.CardNumber + _CreditCardTransaction.CardExpDateMMYY + _CreditCardTransaction.CardCVV2).PadRight(79, ' ')), 0, groupI, offset, 79);

            //144 - Field separator
            groupI.Append(fs);  // Hex 1C - ASCII 28
           
            // 144-272 Card Holder Identification Data - No need to send this data
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(new string(' ',128)), 0, groupI, offset, 128); // Empty Spaces

            //273 - Field separator
            groupI.Append(fs);// Hex 1C - ASCII 28

            //274-279 - Receiving Institution ID - No need to send this data
           // Buffer.BlockCopy(Encoding.ASCII.GetBytes(new string(' ', 6)), 0, groupI, offset, 6); //Empty Spaces

            //280 - Field separator
            groupI.Append(fs); // Hex 1C - ASCII 28

            //281-292 - Transaction Amount
            groupI.Append(((this._CreditCardTransaction.Amount * 100)).ToString().PadLeft(12, '0'));

            //293 - Field separator
            groupI.Append(fs); // Hex 1C - ASCII 28
            
            //294-305 - Secondary Amount
            groupI.Append(new string(' ', 12)); //Empty Spaces
           
            //306 - Field separator
            groupI.Append(fs); // Hex 1C - ASCII 28

            //307-310 - Market specefic data - No need to send this data
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(new string(' ', 4)), 0, groupI, offset, 4); //Empty Spaces
            //offset += groupI.Length;

            //byte 311 - Field separator
            groupI.Append(fs); // Hex 1C - ASCII 28

            //byte 312-351 card acceptor data - No need to send this data
            //Buffer.BlockCopy(Encoding.ASCII.GetBytes(new string(' ', 40)), 0, groupI, offset, 40); //Empty Spaces
            
            //byte 352 - Field separator
            groupI.Append(fs);  // Hex 1C - ASCII 28

            //TO DO: Only for reversal
            //353-367 - Reversal and Incremental Transaction ID
            if (actionCode == "AR")
            {
                groupI.Append(_CreditCardTransaction.OriginalTransID.ToString());
            }

            //368 - Field separator
            groupI.Append(fs);  // Hex 1C - ASCII 28

            //byte 369- 398 Reversal and Cancel Data I - TODO
            if(actionCode.Equals("AR"))
            {
                // Buffer.BlockCopy(Encoding.ASCII.GetBytes(new string(' ', 30)), 0, groupI, offset, 30); //Empty Spaces
            }
           
            //byte 399 - Field separator
            groupI.Append(fs); // Hex 1C - ASCII 28
            return groupI;
        }

        private string GetCustomerTransactionData()
        {
            string customerdata;
            int offset = 0;

            //0-28 card number/pan
            if (IsAlphaNumericSpace(this._CreditCardTransaction.CardNumber.Trim(), 28))
            {
               customerdata = this._CreditCardTransaction.CardNumber.Trim().PadRight(28, ' ');
            }
            else
                throw new TsysHarrisValidationException("Invalid card number.", 12000);

            //29-32 card exp date
            if (IsNumericSpace(this._CreditCardTransaction.CardExpDateMMYY.Trim(), 4))
            {
                customerdata += this._CreditCardTransaction.CardExpDateMMYY.Trim();
            }
            else
                throw new TsysHarrisValidationException(string.Format("Invalid card expiration [{0}].", this._CreditCardTransaction.CardExpDateMMYY.Trim()), 12001);

            //33-36 cvv
            if (IsAlphaNumericSpace(this._CreditCardTransaction.CardCVV2.Trim(), 4))
            {
                customerdata += this._CreditCardTransaction.CardCVV2.Trim().PadRight(4, ' ');
                offset = customerdata.Length;
            }
            else
                throw new TsysHarrisValidationException("Invalid CVV code.", 12004);


            return customerdata;
        }

        private StringBuilder GetGroupIIIData()
        {
            StringBuilder groupIII = new StringBuilder();

            groupIII.Append(GetGIIIV007("456", true));
            groupIII.Append(GetGIIIV014("7", true));    //7 Is for Ecommerce
            groupIII.Append(GetGIIIV020(true));         //Developer Information for our system 

            //switch (_CreditCardTransaction.Merchant.Classification)
            //{
            //    //E Commerce
            //    case "59":
            //        groupIII.Append(GetGIIIV007(_CreditCardTransaction.CardCVV2, true));
            //        groupIII.Append(GetGIIIV014("7", true));    //7 Is for Ecommerce
            //        groupIII.Append(GetGIIIV020(true));         //Developer Information for our system 
            //    break;
            //    //MOTO
            //    case "08":
            //        groupIII.Append(GetGIIIV007(_CreditCardTransaction.CardCVV2, true));
            //        groupIII.Append(GetGIIIV014("1", true));    //1 Is for MOTO
            //        groupIII.Append(GetGIIIV020(true));         //Developer Information for our system 
            //    break;
            //    //Retail
            //    case "00":
            //        groupIII.Append(GetGIIIV020(true));         //Developer Information for our system 
            //    break;
            //    //If we do not have a merchant cladssification,  Default to Ecommerce
            //    default:
            //        groupIII.Append(GetGIIIV007(_CreditCardTransaction.CardCVV2, true));
            //        groupIII.Append(GetGIIIV014("7", true));    //7 Is for Ecommerce
            //        groupIII.Append(GetGIIIV020(true));         //Developer Information for our system 
            //    break;
            //}

            return groupIII;
 
        }

        private byte[] GetTrackDataRequest()
        {
            string track2Data = this._CreditCardTransaction.TrackData2.Trim();

            //remove start sentinel ('%', ';') and end sentinel ('?') from track 2 data if it exists
            track2Data.Replace("%", "");
            track2Data.Replace(";", "");
            track2Data.Replace("?", "");

            if (!string.IsNullOrEmpty(track2Data))
            {
                //byte track length is 8 (format indicator data) + track 2 length
                byte[] track = new byte[8 + track2Data.Length];

                //format indicator
                track[0] = 82; //R
                track[1] = 51; //3

                //POS Capability Code
                track[2] = 50; //2 - magnetic stripe reader

                //POS Entry Mode - 90 = Entire magnetic stripe read and transmitted
                track[3] = 57; //9
                track[4] = 48; //0

                //Track Indicator
                track[5] = 50; //2 - track 2 data

                //Length Indicator
                Buffer.BlockCopy(Encoding.ASCII.GetBytes((track2Data.Length).ToString().PadLeft(2, '0')), 0, track, 6, 2);

                //track 2 data 
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(track2Data), 0, track, 8, track2Data.Length);

                return track;
            }

            return new byte[0];
        }

        private byte[] GetPriorAuthRequest()
        {
            byte[] pa = new byte[22];

            //Prior Auth Format Indicator
            pa[0] = 80; //P
            pa[1] = 65; //A

            //original response date in yymmdd
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.OriginalPostedDate.ToString("yyMMdd")), 0, pa, 2, 6);

            //auth code
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(this._CreditCardTransaction.AuthCode), 0, pa, 8, 6);

            //debit trace number, not applicable - space fill
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(string.Empty.PadLeft(8, ' ')), 0, pa, 14, 8);

            return pa;
        }

        private static byte CalculateLRC(string s)
        {
            byte l = calculateLRC(Encoding.ASCII.GetBytes(s));
            return l;
        }

        private ResponseCC ParseResponse(byte[] response, long transId)
        {
            ResponseCC ccResponse = new ResponseCC();
            string responseData = Encoding.UTF8.GetString(response);

            try
            {
                if (string.IsNullOrEmpty(responseData))
                {
                    // throw system error in here.
                    throw new Exception("INVALID HOST RESPONSE");
                }
                else
                {
                    if (responseData.Length >= 3)  // responseData must be at least 3 characters => <STX><ETX><LRC>  // <STX><BLAH><BLAH><BLAH><ETX><LRC>
                    {
                        char stx = (char)2;
                        char etx = (char)3;
                        char fs = (char)28;
                        char gs = (char)29;

                        // calculate LRC here:
                        char LRC = Convert.ToChar(CalculateLRC(responseData.Substring(1, responseData.Length - 2)));

                        if (LRC == responseData[responseData.Length - 1])
                        {
                            if (responseData[0] == stx && responseData[responseData.Length - 2] == etx) // find the stx/etx
                            {
                                string buffer = responseData.Substring(1, responseData.Length - 3);

                                int[] bitLengths = new int[20] { 1, 1, 1, 1, 4, 4, 1, 4, 2, 6, 6, 6, 16, 1, 12, 1, 15, 1, 4, 1 };

                                int currentIndex = 0;

                                for (int i = 0; i < bitLengths.Length; i++)
                                {
                                    #region " Group I Response "
                                    switch (i)
                                    {
                                        case 3:
                                            // ***field 03 Returned ACI (4.115): Transactions..AuthCharID (required for settlement)
                                            ccResponse.AuthorizationCharID = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 6:
                                            // ***field 06 Authorization Source Code (4.26) : Transactions..MerchantData (required for settlement)
                                            ccResponse.MerchantData = buffer.Substring(currentIndex, bitLengths[i]);
                                            // can we save this field into Transactions..MerchantData, don't know which field to save this into????
                                            break;
                                        case 7:
                                            // ***field 07 Transaction Sequence Number      (4.145): Transactions..TransID (just save to db)
                                            string seqNumberResponse = buffer.Substring(currentIndex, bitLengths[i]);

                                            string tid = string.Empty;

                                            if (_CreditCardTransaction.TransID == 0)
                                                tid = _CreditCardTransaction.OriginalTransID.ToString();
                                            else
                                                tid = _CreditCardTransaction.TransID.ToString();

                                            if (seqNumberResponse == tid.Substring(tid.Length - seqNumberResponse.Length))  // found match
                                            {
                                                ccResponse.TransactionID = tid;
                                            }
                                            else
                                            {
                                                // we received a response that does not correspond to
                                                // the current CreditCardTransaction ctrans.
                                            }

                                            break;

                                        case 8:
                                            // ***field 08 Response Code (4.113): Transactions..ResponseCode (required for settlement)
                                            ccResponse.ResponseCode = buffer.Substring(currentIndex, bitLengths[i]);

                                            ccResponse.StatusID = 19;
                                            ccResponse.ResponseMessage = Constants.RESULTMSG_PROVIDER_DENIAL;

                                            //if (response.ResponseCode == "00" || response.ResponseCode == "10")
                                            if (ccResponse.ResponseCode == "00" || ccResponse.ResponseCode == "85") // tsys 1080eis page130/page73
                                            {
                                                if (_CreditCardTransaction.OriginalTransTypeID == TransTypeID.None || _CreditCardTransaction.TransTypeID == TransTypeID.CCVoid)
                                                {
                                                    ccResponse.StatusID = 0;
                                                    ccResponse.ResponseMessage = Constants.RESULTMSG_SUCCESS;
                                                }
                                            }

                                            break;
                                        case 9:
                                            // ***field 09 Approval Code (4.21) : Transactions..AuthCode (required for settlement)
                                            ccResponse.AuthorizationCode = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;

                                        case 10:    // DateTime: MMDDYY
                                            // ***field 10 Local Transaction Date (4.87) : Transactions..MerchantData (required for settlement) - need to append
                                            ccResponse.MerchantData += "|" + buffer.Substring(currentIndex, bitLengths[i]);
                                            break;

                                        case 11:    // DateTime: HHMMSS
                                            // ***field 11 Local Transaction Time (4.88) : Transactions..MerchantData (required for settlement) - need to append
                                            ccResponse.MerchantData += buffer.Substring(currentIndex, bitLengths[i]);
                                            break;

                                        case 12:
                                            // ***field 12 Authorization Response Text (4.25) : Transactions..HostMsg (just save to db)
                                            ccResponse.HostMessage = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 13:
                                            // ***field 13 AVS Result Code (4.10) : Transactions..ResponseAVSCode (required for settlement)
                                            ccResponse.AVSResponseCode = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 14:
                                            // ***field 14 Retrieval Reference Number (4.114): Transactions..ResponseTransID (required for settlement)
                                            ccResponse.ResponseTransactionID = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 15:
                                            // ***field 15 Mkt. Specific Data Identifier (4.89) : Transactions..MarketSpecData (just save to db)
                                            ccResponse.MarketSpecData = buffer.Substring(currentIndex, bitLengths[i]);
                                            break;
                                        case 16:
                                            // ***field 16 Transaction Identifier           (4.144): Transactions..Table14Response (required for settlement) If “MAV” is in positions 5-7 of this field, the transaction should not be submitted for capture.
                                            // THIS FIELD CAN EITHER HAVE A LENGTH OF 0 OR 15
                                            if (buffer[currentIndex] == fs) // <FS> field separator   
                                            {
                                                currentIndex++;     // advance the index
                                                bitLengths[i] = 0;  // since no data bitLengths for this position is 0
                                            }
                                            else
                                            {
                                                ccResponse.Table14Data = buffer.Substring(currentIndex, bitLengths[i]);
                                            }

                                            break;
                                        case 18:
                                            // ***field 18 Validation Code (4.150): Transactions..ValidationCode (required for settlement)
                                            if (buffer[currentIndex] == fs) // <FS> field separator                                        
                                            {
                                                currentIndex++;     // advance the index
                                                bitLengths[i] = 0;  // since no data bitLengths for this position is 0
                                            }
                                            else
                                            {
                                                ccResponse.ValidationCode = buffer.Substring(currentIndex, bitLengths[i]);
                                            }
                                            break;
                                        default:

                                            break;
                                    }
                                    #endregion

                                    currentIndex += bitLengths[i];
                                }

                               // if (buffer.Length - currentIndex > 0)  // we stil have data left in the buffer, it must be GroupIII Data                     
                                  //  TsysServerObject.ParseGroupIIIData(ctrans, response, buffer.Substring(currentIndex));
                            }
                            else
                            {
                                throw new Exception("TRANSACTION NOT COMPLETE");
                            }
                        }
                        else
                        {
                            throw new Exception("COULD NOT MATCH TRANSACTION");
                        }
                    }
                    else
                    {
                        throw new Exception("INVALID HOST RESPONSE");
                    }
                }

                #region " TESTING ONLY FOR FULL REVERSAL "
                /*
                switch (ctrans.CustomInfo1.Trim().ToUpper())
                {
                    case "RETAIL":

                        if (ctrans.CardType == CardType.CT_302_Discover_06_16 && ctrans.Amount == 4.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            ctrans.Amount = ctrans.Amount;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        if ((ctrans.CardType == CardType.CT_305_MasterCard_05_16 || ctrans.CardType == CardType.CT_305_MasterCard_36_16) && ctrans.Amount == 3.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        break;

                    case "MOTO":

                        if ((ctrans.CardType == CardType.CT_306_VISA_04_16) && ctrans.Amount == 32.49M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        if ((ctrans.CardType == CardType.CT_310_Diners_03_14) && ctrans.Amount == 6.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }

                        if ((ctrans.CardType == CardType.CT_305_MasterCard_36_16 || ctrans.CardType == CardType.CT_305_MasterCard_05_16) && ctrans.Amount == 7.00M && ctrans.TransTypeID != TransTypeID.CCAuthorizePartial)
                        {
                            response.StatusID = Constants.RESULT_INSUFFICIENT_FUNDS;
                            response.ResponseMessage = Constants.RESULTMSG_INSUFFICIENT_FUNDS;
                            response.TransactionAmount = ctrans.Amount;
                        }
                        
                        break;

                    case "ECOMMERCE":

                        

                        break;
                }            
                */
                #endregion
            }
            catch (Exception ex)
            {
                // THROW SYSTEM ERROR IN HERE. LRC DOES NOT MATCH
                ccResponse = new ResponseCC();
                ccResponse.TransactionID = _CreditCardTransaction.TransID.ToString();
                ccResponse.TransactionAmount = _CreditCardTransaction.Amount;
                ccResponse.StatusID = Constants.RESULT_INVALID_RESPONSE_DATA;
                ccResponse.ResponseMessage = ex.Message; // Constants.RESULTMSG_INVALID_RESPONSE_DATA;
                ccResponse.ReferenceNumber = _CreditCardTransaction.ReferenceNumber;
            }
            finally
            {

            }


            ////copy transaction id to response object
            //ccResponse.TransactionID = transId.ToString();

           
            //string responseStr = System.Text.Encoding.ASCII.GetString(responseData);

            //if (!responseStr.Substring(0,3).Equals("D0."))
            //{
            //    //set response codes for invalid response
            //    return ccResponse;
            //}

            ////bytes 18-20 get response reason code
            //ccResponse.ResponseCode = responseStr.Substring(18, 2).Trim();

            //if (ccResponse.ResponseCode == "00")
            //{
            //    ccResponse.StatusID = Constant.RESULT_SUCCESS;
            //}
            //else
            //{
            //    ccResponse.StatusID = Constant.RESULT_PROVIDER_DENIAL;
            //}

           return ccResponse;
        }

        private IRemoteTsysHarrisService GetRemoteObject()
        {
            string CLIENT_URL = this._CreditCardTransaction.Merchant.AuthPlatform.PostAddress;

            IRemoteTsysHarrisService remServerObj = null;

            try
            {
                XPLogger.TsysHarrisLog.InfoFormat("Retrieving remote TsysHarrisClient object from {0}......", CLIENT_URL);

                ChannelFactory<IRemoteTsysHarrisService> factory = new ChannelFactory<IRemoteTsysHarrisService>(new BasicHttpBinding(), new EndpointAddress(CLIENT_URL));

                remServerObj = factory.CreateChannel();

                XPLogger.TsysHarrisLog.Info("Remote TsysHarrisClient object instantiated.");
            }
            catch (Exception ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception has occurred while retrieving remote TsysHarrisClient object: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                XPLogger.TsysHarrisLog.InfoFormat("Disabling TsysHarris Proxy Platform Post ID [{0}]......", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);

                int result = this.SwitchPostAddress(this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID, false);

                if (result <= 0)
                {
                    XPLogger.TsysHarrisLog.FatalFormat("Unable to disable TsysHarris Proxy Platform Post ID [{0}].", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);
                }
                else
                {
                    XPLogger.TsysHarrisLog.InfoFormat("TsysHarris Proxy Platform Post ID [{0}] successfully disabled.", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);
                    XPLogger.EmailInfoLog.InfoFormat("TsysHarris Proxy Platform Post ID {0} successfully disabled.", this._CreditCardTransaction.Merchant.AuthPlatform.PlatformPostID);
                }
            }

            return remServerObj;
        }

        private static string GetMerchantOrderNumber(long transId, int size)
        {
            return transId.ToString().PadRight(size, ' ');
        }

        private static bool IsAlphaNumericSpace(string input, int maxSize)
        {
            //alphanumeric with spaces are allowed
            Regex r = new Regex(@"[\w\s]+$");

            return r.IsMatch(input) && input.Length <= maxSize;
        }

        private static bool IsNumericSpace(string input, int maxSize)
        {
            //numeric with spaces are allowed
            Regex r = new Regex(@"[0-9\s]+$");

            return r.IsMatch(input) && input.Length <= maxSize;
        }

        private static bool IsSoftMerchantString(string input, int maxSize)
        {
            Regex r = new Regex(@"([\w\s]|[\.\<\(\+\&\!\$\*\)\;\-\'\%_\>\?\:\#\@\\\~\=\""\{\}\^\[\]])+$");

            return r.IsMatch(input) && input.Length <= maxSize;
        }


        #endregion
    }
}
