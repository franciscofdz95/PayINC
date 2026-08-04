using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.BusinessObjects.FDR
{
    public class OmahaRemServerObject : MarshalByRefObject
    {
        private static Socket _OmahaSocket;

        private static Timer _HeartbeatTimer = new Timer(5000);

        private static uint _HeartbeatSequence = 1;

        private static Dictionary<string, ResponseHandle> _ResponseCollection = new Dictionary<string, ResponseHandle>();

        private static bool _Connected = false;

        private static Random _Random = new Random();

        private static System.Threading.ManualResetEvent _ConnectionWait = new System.Threading.ManualResetEvent(false);

        static OmahaRemServerObject()
        {
            XPLogger.OmahaLog.Info("Initiating Omaha Client......");

            //wire up the timers
            _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);

            //instantiate the socket thingy majiggy here
            _OmahaSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            InitializeConnection();

            XPLogger.OmahaLog.Info("Omaha Client initiated.");
        }



        /// <summary>
        /// initializes socket connection to compass
        /// </summary>
        private static void InitializeConnection()
        {
            try
            {
                //make sure the hearbeat timer is off, because if we're in this method it means we're not connected to compass yet
                _HeartbeatTimer.Stop();
                XPLogger.OmahaLog.Info("Heartbeat timer stopped.");

                string filePath = Util.GetConfigFilePath("FDRConfig");
                string ipAddr = Util.GetConfigValue(filePath, "IPAddress");
                int port = int.Parse(Util.GetConfigValue(filePath, "PortNum"));

                XPLogger.OmahaLog.InfoFormat("Attempting to connect to Omaha at {0}:{1}......", ipAddr, port);

                _OmahaSocket.BeginConnect(IPAddress.Parse(ipAddr), port, new AsyncCallback(OnCompassConnection), null);
            }
            catch (SocketException ex)
            {
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred while initiating a connection to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            catch (Exception ex)
            {
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred while connecting to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }



        /// <summary>
        /// callback method for aysnc connection to compass
        /// </summary>
        /// <param name="asyn">async result object</param>
        private static void OnCompassConnection(IAsyncResult asyn)
        {
            try
            {
                //we're connected! villagers rejoice!
                _OmahaSocket.EndConnect(asyn);
                _Connected = true;

                XPLogger.OmahaLog.Info("Connection to Omaha established, Omaha Gateway online.");
                XPLogger.EmailInfoLog.Info("Connection to Omaha established, Omaha Gateway online.");

                //now we can fire up the heartbeat timer to check to see if our connection is alive
                _HeartbeatTimer.Start();

                XPLogger.OmahaLog.Info("Heartbeat timer started.");

                //instantiate the compass socket data object so we can keep track of all the data we've received
                FDRStateObject state = new FDRStateObject(_OmahaSocket.ReceiveBufferSize);

                //Begin receiving the data from the remote device.
                XPLogger.OmahaLog.Info("Receiving data from Omaha......");

                _ConnectionWait.Set();

                _OmahaSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
            }
            catch (SocketException ex)
            {
                //socket exceptions are muy mal. we're going to assume the connection is corrupted or disconnected.
                //so we'll clean up the socket connection by closing it on our end and then we'll fire up the
                //reconnect timer to try to reopen the socket connection
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred on connection to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                
                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //i don't like catching a general exception but i need to handle exceptions or else this static
                //class will be responsible for crashing the thread or even worse, process. in here i'm going to
                //assume the socket object caused the exception so i'll just close the socket and attempt to 
                //reconnect to compass
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred on connection to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }



        /// <summary>
        /// callback method for data received from Compass. this method will check to see if we have a complete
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
                FDRStateObject state = asyn.AsyncState as FDRStateObject;

                // Read data from the remote device.
                int bytesRead = _OmahaSocket.EndReceive(asyn);

                XPLogger.OmahaLog.InfoFormat("Received {0} bytes from Omaha.", bytesRead);

                if (bytesRead > 0)
                {
                    // There might be more data, so store the data received so far.
                    state.AppendData(bytesRead);

                    // need a method to determine if we've received a full message from compass
                    if (SaveResponseReceived(state))
                    {
                        //POTENTIAL BUG ALERT!
                        //there is a potential bug here that could arise. there may be a scenario where 
                        //we do have a complete packet but there may be more data to read. this can happen
                        //coincedently or in the case where we've reached are limit on the receive buffer
                        //which is set to 8192 by default. we can fix this potential bug if there is some
                        //sort of flag or sentinel at the end of the byte array that indicates no more
                        //reads are required.

                        XPLogger.OmahaLog.Info("Response packet complete.");
                    }
                    else
                    {
                        XPLogger.OmahaLog.Info("Response packet incomplete, re-reading response.......");
                    }

                    XPLogger.OmahaLog.InfoFormat("Receive Buffer length: {0}", state.ReceiveBuffer.Length);

                    //lets keep this reading rainbow alive!
                    _OmahaSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
                }
                else
                {
                    //holy heart failure, Batman! our socket is disconnected.
                    //close the connection on our end and fire up the reconnect timer 
                    XPLogger.OmahaLog.Info("Omaha socket disconnected!");

                    CloseConnection(true);
                }
            }
            catch (SocketException ex)
            {
                //what the heo? how'd i get in here? well at least i know it's a socket exception. let's clean up and fire up
                //the reconnect timer
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred while receiving data from Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //knowing which exception you belong to, priceless...for every other exception, there's the base exception class.
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred while receiving data from Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }

        private static bool SaveResponseReceived(FDRStateObject obj)
        {
            try
            {
                //byte[] presponse = obj.response;
                //int plength = obj.length;

                //FDRLogger.LogEvent("SaveResponseReceived() - presponse=" + presponse.Length);
                //FDRLogger.LogEvent2("SaveResponseReceived() - plength  =" + plength);

                XPLogger.OmahaLog.Info("SaveResponseReceived() - Data: " + obj.DataToHexString());
                XPLogger.OmahaLog.Info("SaveResponseReceived() - Data Length: " + obj.Data.Length);

                //copy the data array into a temp array so that we can remove bytes from
                //the data array as we loop through the responses
                byte[] temp = new byte[obj.Data.Length];
                Buffer.BlockCopy(obj.Data, 0, temp, 0, obj.Data.Length);

                //length is the size of the response read from the first two header bytes
                int length = 0;

                for (int i = 0; i < temp.Length; )
                {
                    //can't assume that we have complete data response
                    if (i + 1 >= temp.Length)
                    {
                        //if we're in here this means we have incomplete data so we'll 
                        //return a false to indicate we need to keep on reading from the socket
                        XPLogger.OmahaLog.Info("SaveResponseReceived() - Incomplete response packet, unable to determine data response length.");

                        return false;
                    }

                    //this code is safe because we verified that the temp data array has at least 2 bytes
                    length = (Convert.ToInt32(temp[i]) * 256) + (Convert.ToInt32(temp[i + 1]));
                    XPLogger.OmahaLog.Info("SaveResponseReceived() - Response Length: " + length);

                    //now that we have the length of the response, let's check to see if we have complete data 
                    //before we process the byte buffer and save the response
                    if (length > temp.Length)
                    {
                        //if the length plus 2 (header length) is greater than the total
                        //length of byte we read, it means we have incomplete data and we
                        //cannot save the response yet until we have complete data. so let's
                        //return a false and keep reading
                        XPLogger.OmahaLog.Info(string.Format("SaveResponseReceived() - Incomplete response packet, response length [={0}] is greater than read data array [={1}].", length, temp.Length));

                        return false;
                    }

                    //so far so good, we can at least save a response
                    byte[] buffer = new byte[length];

                    Buffer.BlockCopy(temp, i, buffer, 0, length);

                    FDRServerObject fdr2 = new FDRServerObject();
                    fdr2.TransactionResponse = buffer;
                    fdr2.setTransactionMsgResponse('D');

                    // 41, 42, 43
                    byte[] dID = new byte[3];
                    dID[0] = buffer[41];
                    dID[1] = buffer[42];
                    dID[2] = buffer[43];

                    FDRUtil futil = new FDRUtil();
                    string tID = futil.unPackedByte(dID);

                    XPLogger.OmahaLog.Info("SaveResponseReceived() - tid=" + tID + "; traceaudit=" + fdr2.ResponseSystemTraceAudit);
                    XPLogger.OmahaLog.Info("---------------------");

                    ResponseHandle rh;

                    lock (_ResponseCollection)
                    {
                        if (_ResponseCollection.TryGetValue(fdr2.ResponseSystemTraceAudit, out rh))
                        {
                            rh.ResponseBytes = buffer;
                            rh.WaitHandle.Set();
                        }
                    }

                    //fdr2.ResponseSystemTraceAudit

                    //long respSystemTraceAudit;

                    //if (long.TryParse(fdr2.ResponseSystemTraceAudit, out respSystemTraceAudit))
                    //{
                    //    if (m_response_col.ContainsKey(respSystemTraceAudit))
                    //    {
                    //        FDRLogger.LogEvent("SaveResponseReceived() - if   response TransID=" + fdr2.ResponseSystemTraceAudit + " already exists!");
                    //    }
                    //    else
                    //    {
                    //        FDRLogger.LogEvent("SaveResponseReceived() - if   response TransID=" + fdr2.ResponseSystemTraceAudit + " added.");
                    //        m_response_col.Add(respSystemTraceAudit, buffer);
                    //    }
                    //}
                    //else
                    //{
                    //    FDRLogger.LogEvent("SaveResponseReceived() - Unable to parse ResponseSystemTraceAudit");
                    //}

                    //at this point, a response has been saved. we'll increment i and check to see if we can
                    //save another response that may have came in with our read. do i add 2 to var i as well?
                    //since the the first two bytes contains the size of the response
                    i += length;

                    //remove the response data we already processed
                    obj.RemoveData(length);
                }

                return true;
            }
            catch (Exception ex)
            {
                string error = "RemServerObject.SaveResponseReceived() -> " + ex.Message + " - " + ex.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("ERROR STATUS - REMOTE SERVER OBJECT", error, "admin@merituspayment.com", "mnguyen@merituspayment.com");
            }

            return false;
        }

        /// <summary>
        /// callback method for p74v request sent to compass
        /// </summary>
        /// <param name="asyn"></param>
        private static void OnDataSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _OmahaSocket.EndSend(asyn);

                XPLogger.OmahaLog.InfoFormat("P74V request ({0} bytes) sent to Omaha.", bytesSent);
            }
            catch (SocketException ex)
            {
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred on P74V request sent to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred on P74V request sent to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }



        /// <summary>
        /// callback method for heartbeat request sent to compass
        /// </summary>
        /// <param name="asyn">aynch result object</param>
        private static void OnHeartBeatSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _OmahaSocket.EndSend(asyn);

                XPLogger.OmahaLog.InfoFormat("Heartbeat request ({0} bytes) sent to Omaha.", bytesSent);

                _HeartbeatTimer.Start();
            }
            catch (SocketException ex)
            {
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred on heartbeat request sent to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred on heartbeat request sent to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }



        /// <summary>
        /// closes the socket connection and fires up the reconnect timer if reconnect parameter is set
        /// to true
        /// </summary>
        /// <param name="reconnect">true to attempt to reconnect to Omaha</param>
        private static void CloseConnection(bool reconnect)
        {
            try
            {
                //kill the connection to Omaha here
                XPLogger.OmahaLog.Info("Closing Omaha connection......");

                _Connected = false;
                _OmahaSocket.Disconnect(true);
                _OmahaSocket.Close();

                XPLogger.OmahaLog.Info("Omaha connection closed.");
                XPLogger.EmailInfoLog.Info("Omaha connection closed.");
            }
            catch (Exception ex)
            {
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred while disconnecting from Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            
        }



        private static void _HeartbeatTimer_Elapsed(object source, ElapsedEventArgs e)
        {
            try
            {
                //stop the heartbeat timer
                _HeartbeatTimer.Stop();

                byte[] hbReq = GetHeartbeatRequest();

                XPLogger.OmahaLog.Info("Sending heartbeat request to Omaha......");

                _OmahaSocket.BeginSend(hbReq, 0, hbReq.Length, SocketFlags.None, new AsyncCallback(OnHeartBeatSent), null);
                
            }
            catch (SocketException ex)
            {
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred while sending a heartbeat request to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred while sending a heartbeat request to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }

            _HeartbeatSequence++;
        }



        /// <summary>
        /// gets heartbeat request based on Omaha Online Specification Ver 2.10
        /// </summary>
        /// <returns></returns>
        private static byte[] GetHeartbeatRequest()
        {
            byte[] hbReq = new byte[2];

            hbReq[0] = 0;
            hbReq[1] = 0;

            return hbReq;
        }



        private static void _ReconnectTimer_Elapsed(object source, ElapsedEventArgs e)
        {
            //init connection
            InitializeConnection();
        }



        



        private static byte[] SendOmahaRequest(byte[] request, string orderNumber, long transactionId)
        {
            byte[] response = null;

            //if the socket is disconnected do i just cache the request and tell the caller that their request timed out?
            if (!_Connected)
            {
                //XPLogger.OmahaLog.FatalFormat("Unable to send request for transaction ID [{0}]: Disconnected from Omaha Gateway.", transactionId);
                //throw new CompassException("Unable to send request.", 11000);
                XPLogger.OmahaLog.Info("Waiting on connection to Omaha......");

                if (_ConnectionWait.WaitOne(10000))
                {
                    XPLogger.OmahaLog.Info("Connection is all good, proceed with your request.");
                }
                else
                {
                    XPLogger.OmahaLog.Info("Connection to Omaha timed out.");
                }
            }

            try
            {
                //send request through the socket here
                XPLogger.OmahaLog.Info("Sending P74V request to Omaha......");

                System.Threading.ManualResetEvent waitHandle = new System.Threading.ManualResetEvent(false);

                lock (_ResponseCollection)
                {
                    _ResponseCollection.Add(orderNumber, new ResponseHandle(transactionId.ToString(), waitHandle));
                }

                IAsyncResult res = _OmahaSocket.BeginSend(request, 0, request.Length, SocketFlags.None, new AsyncCallback(OnDataSent), null);

                if (res.AsyncWaitHandle.WaitOne(5000))
                {
                    if (waitHandle.WaitOne(5000))
                    {
                        lock (_ResponseCollection)
                        {
                            ResponseHandle rh;

                            //get the byte response and remove the order number from the cache
                            if (_ResponseCollection.TryGetValue(orderNumber, out rh))
                            {
                                response = rh.ResponseBytes;
                                _ResponseCollection.Remove(orderNumber);
                            }
                            else
                            {
                                //we got issues if we're in here
                                XPLogger.OmahaLog.FatalFormat("Unable to retrieve response from collection for transaction ID [{0}].", transactionId);
                                //throw new CompassException(string.Format("Unable to retrieve response for transaction ID [{0}].", transactionId), 11003);
                            }
                        }
                    }
                    else
                    {
                        //we timed out on the response
                        XPLogger.OmahaLog.FatalFormat("Omaha response timed out for transaction ID [{0}].", transactionId);
                        //throw new CompassException(string.Format("Omaha response timed out for transaction ID [{0}].", transactionId), 11002);
                    }
                }
                else
                {
                    //we timed out on the send
                    XPLogger.OmahaLog.FatalFormat("Omaha request timed out for transaction ID [{0}].", transactionId);
                    //throw new CompassException(string.Format("Omaha request timed out for transaction ID [{0}].", transactionId), 11001);
                }
            }
            catch (SocketException ex)
            {
                XPLogger.OmahaLog.ErrorFormat("A Socket Exception has occurred while sending a P74V request to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            //catch (CompassException ex)
            //{
            //    //we're catching and throwing only because we have a base exception below us. if we don't have a catch
            //    //for CompassException then it'll just fall down to the Exception catch and we don't want that because
            //    //we want to be able to notify the caller and have him handle the CompassException exception
            //    throw ex;
            //}
            catch (Exception ex)
            {
                XPLogger.OmahaLog.ErrorFormat("An Exception has occurred while sending a P74V request to Omaha: {0}", ex.Message);
                XPLogger.OmahaLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }

            return response;
        }

        public OmahaRemServerObject()
        {

        }

        public byte[] SendRequest(long transactionId, string respSystemTraceAudit, byte[] request)
        {
            //string respSystemTraceAudit = GetRefOrderNumber();
            return OmahaRemServerObject.SendOmahaRequest(request, respSystemTraceAudit, transactionId);
        }

        private static string GetRefOrderNumber()
        {
            int refNo;

            lock (_Random)
            {
                refNo = _Random.Next(1, 999999);
            }

            return refNo.ToString().PadLeft(6, '0');
        }

    }
}
