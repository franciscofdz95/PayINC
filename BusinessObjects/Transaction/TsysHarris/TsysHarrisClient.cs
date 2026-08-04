using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
using PaymentXP.BusinessObjects.TsysHarris;
using PaymentXP.BusinessObjects.Logging;
using PaymentXP.BusinessObjects.TsysHarris.Exceptions;

namespace PaymentXP.BusinessObjects.TsysHarris
{
    public static class TsysHarrisClient
    {

        private static Dictionary<string, ResponseHandle> _ResponseCollection = new Dictionary<string, ResponseHandle>();

        /// <summary>
        /// socket used to connect to TsysHarris, it's static because we don't want to make multiple socket connections
        /// to TsysHarris by instatiating a class with a global socket variable. we've got to be careful here and make
        /// sure our socket connection is thread safe and handle all exceptions or else we can crash the process
        /// calling this class.
        /// </summary>
        private static Socket _TsysHarrisSocket;

        /// <summary>
        /// timer for sending heartbeats every minute to TsysHarris to check to see if the socket is still connected 
        /// </summary>
        private static Timer _HeartbeatTimer = new Timer(15000);


        /// <summary>
        /// timer used to reconnect to TsysHarris every 15 seconds when the socket is disconnected
        /// </summary>
        private static Timer _ReconnectTimer = new Timer(15000);

        /// <summary>
        /// indicates whether or not we're connected to TsysHarris. this flag's primary purpose is to detect whether or not
        /// the caller is attempting to send a request on a disconnected socket
        /// </summary>
        private static ClientState _ConnectionState = ClientState.NOT_INITIALIZED;

        /// <summary>
        /// timeout in milliseconds for socket sends
        /// </summary>
        private static int _SendTimeout = 5000;

        /// <summary>
        /// timeout in milliseconds for socket receives
        /// </summary>
        private static int _ResponseTimeout = 5000;

        private static string _IPAddress = "208.205.40.121";
        private static int _Port = 15004;

        private static int _TransProcessed = 0;

        public static string ConnectionState
        {
            get
            {
                return _ConnectionState.ToString();
            }
        }

        public static int TransProcessed
        {
            get
            {
                return _TransProcessed;
            }
        }

        private static DateTime _StartTime;

        public static DateTime StartTime
        {
            get
            {
                return _StartTime;
            }
        }

         static TsysHarrisClient()
        {
            _StartTime = DateTime.UtcNow;
        }

        private static void OpenConnection(string ip, int port)
        {
            XPLogger.TsysHarrisLog.Info("Initiating TsysHarris Client......");

            //wire up the timers TODO: As we do not have heart beat check on TsysHarriss
            //_HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            //_ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            InitializeConnection();

            XPLogger.TsysHarrisLog.Info("TsysHarris Client initiated.");
        }

        public static void DestroyConnection()
        {
            XPLogger.TsysHarrisLog.Info("Disconnecting TsysHarris Client......");

            //wire up the timers
           // _HeartbeatTimer.Elapsed -= new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
           // _ReconnectTimer.Elapsed -= new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            try
            {
                //disconnect socket
                _TsysHarrisSocket.Disconnect(true);
            }
            catch (ObjectDisposedException)
            {
                //suppress
            }
            catch (SocketException)
            {
                //suppress
            }
            finally
            {
                _ConnectionState = ClientState.DISCONNECTED;

                XPLogger.TsysHarrisLog.Info("TsysHarris Client disconnected.");
            }
        }

        public static void RestartConnection()
        {
            _ConnectionState = ClientState.RESTARTING;

            //stop timers
            //_HeartbeatTimer.Elapsed -= new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            //_ReconnectTimer.Elapsed -= new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            try
            {
                XPLogger.TsysHarrisLog.Info("Restarting TsysHarris Client......");

                //disconnect socket
                if (_TsysHarrisSocket != null)
                    _TsysHarrisSocket.Close(1);

               // _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
                //_ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

                //init connection
                InitializeConnection();

                XPLogger.TsysHarrisLog.Info("TsysHarris Client restarted.");
            }
            catch (ObjectDisposedException)
            {
                //suppress
            }
            catch (SocketException ex)
            {
                _ConnectionState = ClientState.DISCONNECTED;
                throw ex;
            }

        }

        /// <summary>
        /// initializes socket connection to TsysHarris
        /// </summary>
        public static void InitializeConnection()
        {
            try
            {
                XPLogger.TsysHarrisLog.Info("Initiating TsysHarris Client......");

                _ConnectionState = ClientState.INITIALIZING;

                string filePath = @"C:\ProcessorConfiguration\TsysHarris.config";

                _IPAddress = Util.GetConfigValue(filePath, "IPAddress");
                _Port = int.Parse(Util.GetConfigValue(filePath, "PortNum"));

                if (!int.TryParse(Util.GetConfigValue(filePath, "SendTimeout"), out _SendTimeout))
                    _SendTimeout = 5000;

                if (!int.TryParse(Util.GetConfigValue(filePath, "ResponseTimeout"), out _ResponseTimeout))
                    _ResponseTimeout = 5000;

                int hbPeriod;
                if (!int.TryParse(Util.GetConfigValue(filePath, "HeartBeatPeriod"), out hbPeriod))
                    hbPeriod = 15000;

                int reconnPeriod;
                if (!int.TryParse(Util.GetConfigValue(filePath, "ReconnectPeriod"), out reconnPeriod))
                    reconnPeriod = 15000;

                int connTimeout;
                if (!int.TryParse(Util.GetConfigValue(filePath, "ConnectionTimeout"), out connTimeout))
                    connTimeout = 30000;

                XPLogger.TsysHarrisLog.Info("************************************TsysHarris CONFIGURATION************************************");
                XPLogger.TsysHarrisLog.InfoFormat("TsysHarris IP Address: {0}", _IPAddress);
                XPLogger.TsysHarrisLog.InfoFormat("TsysHarris Port: {0}", _Port);
                XPLogger.TsysHarrisLog.InfoFormat("Connection Timout: {0}", connTimeout);
                XPLogger.TsysHarrisLog.InfoFormat("Send Timout: {0}", _SendTimeout);
                XPLogger.TsysHarrisLog.InfoFormat("Response Timeout: {0}", _ResponseTimeout);
                XPLogger.TsysHarrisLog.InfoFormat("Heartbeat Period: {0}", hbPeriod);
                XPLogger.TsysHarrisLog.InfoFormat("Reconnect Period: {0}", reconnPeriod);
                XPLogger.TsysHarrisLog.Info("*********************************************************************************************");

                //make sure the hearbeat timer is off, because if we're in this method it means we're not connected to TsysHarris yet
                _HeartbeatTimer.Interval = hbPeriod;
                _HeartbeatTimer.Stop();
                XPLogger.TsysHarrisLog.Info("Heartbeat timer stopped.");

                //stop the timer so we can connect with TsysHarris
                _ReconnectTimer.Interval = reconnPeriod;
                _ReconnectTimer.Stop();
                XPLogger.TsysHarrisLog.Info("Reconnect timer stopped.");

                XPLogger.TsysHarrisLog.InfoFormat("Attempting to connect to TsysHarris at {0}:{1}......", _IPAddress, _Port);

                _TsysHarrisSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IAsyncResult res = _TsysHarrisSocket.BeginConnect(IPAddress.Parse(_IPAddress), _Port, new AsyncCallback(OnTsysHarrisConnection), null);

                if (!res.AsyncWaitHandle.WaitOne(connTimeout))
                {
                    //connection timed out
                    XPLogger.TsysHarrisLog.FatalFormat("Connection to TsysHarris Gateway timed out.");
                    throw new TsysHarrisException("Connection to TsysHarris timed out.", 11004);
                }
            }
            catch (SocketException ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("A Socket Exception has occurred while initiating a connection to TsysHarris: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.TsysHarrisLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.DISCONNECTED;

                _ReconnectTimer.Start();

                XPLogger.TsysHarrisLog.Info("Reconnect timer started.");
            }
            catch (TsysHarrisException)
            {
                _ConnectionState = ClientState.DISCONNECTED;

                _ReconnectTimer.Start();

                XPLogger.TsysHarrisLog.Info("Reconnect timer started.");
            }
            catch (Exception ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred while connecting to TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.DISCONNECTED;

                //i don't care what exception is thrown, i'm going to assume we're not connected because of the exception.
                //so based on this assumption i'm going to fire up the reconnect timer. i'll reconsider the ramifications
                //of this assumption later and see if i need to refactor my exception handling
                _ReconnectTimer.Start();

                XPLogger.TsysHarrisLog.Info("Reconnect timer started.");
            }
        }

        public static byte[] SendTsysHarrisRequest(byte[] request, string orderNumber, long transactionId)
        {
            byte[] response = null;

            if (_ConnectionState == ClientState.NOT_INITIALIZED)
            {
                //need to initial connection before proceeding. this code should
                //only be called on the first request made to this static class

                //wire up timers
                //_HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
                //_ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

                InitializeConnection();
            }
            else if (_ConnectionState == ClientState.DISCONNECTED || _ConnectionState == ClientState.INITIALIZING || _ConnectionState == ClientState.CONNECTION_FAILED)
            {
                //if the socket is disconnected do i just cache the request and tell the caller that their request timed out?
                XPLogger.TsysHarrisLog.FatalFormat("Unable to send request for transaction ID [{0}]: Disconnected from TsysHarris Gateway.", transactionId);
                CommonUtility.Email.SendEmail(string.Format("{0} - TsysHarris PROXY SERVER", Environment.MachineName), string.Format("Unable to send request for transaction ID [{0}]: Disconnected from TsysHarris Gateway.", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                throw new TsysHarrisException("Unable to send request.", 11000);
            }

            //check for null parameters
            if (request == null)
            {
                throw new TsysHarrisValidationException("Request data unavailable.", 12008);
            }
            else if (orderNumber == null)
            {
                throw new TsysHarrisValidationException("Order number unavailable.", 12009);
            }

            try
            {
                //send request through the socket here
                XPLogger.TsysHarrisLog.Info("Sending request to TsysHarris......");

                System.Threading.ManualResetEvent waitHandle = new System.Threading.ManualResetEvent(false);

                lock (_ResponseCollection)
                {
                    _ResponseCollection.Add(orderNumber, new ResponseHandle(transactionId.ToString(), waitHandle));
                }
                             

                IAsyncResult res = _TsysHarrisSocket.BeginSend(request, 0, request.Length, SocketFlags.None, new AsyncCallback(OnDataSent), null);

                if (res.AsyncWaitHandle.WaitOne(_SendTimeout))
                {
                    if (waitHandle.WaitOne(_ResponseTimeout))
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
                                XPLogger.TsysHarrisLog.FatalFormat("Unable to retrieve response from collection for transaction ID [{0}].", transactionId);
                                CommonUtility.Email.SendEmail(string.Format("{0} - TsysHarris PROXY SERVER", Environment.MachineName), string.Format("Unable to retrieve response from collection for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                                throw new TsysHarrisException(string.Format("Unable to retrieve response for transaction ID [{0}].", transactionId), 11003);
                            }
                        }
                    }
                    else
                    {
                        //we timed out on the response
                        XPLogger.TsysHarrisLog.FatalFormat("TsysHarris response timed out for transaction ID [{0}].", transactionId);
                        CommonUtility.Email.SendEmail(string.Format("{0} - TsysHarris PROXY SERVER", Environment.MachineName), string.Format("TsysHarris response timed out for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                        throw new TsysHarrisException(string.Format("TsysHarris response timed out for transaction ID [{0}].", transactionId), 11002);
                    }
                }
                else
                {
                    //we timed out on the send
                    XPLogger.TsysHarrisLog.FatalFormat("TsysHarris request timed out for transaction ID [{0}].", transactionId);
                    CommonUtility.Email.SendEmail(string.Format("{0} - TsysHarris PROXY SERVER", Environment.MachineName), string.Format("TsysHarris request timed out for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    throw new TsysHarrisException(string.Format("TsysHarris request timed out for transaction ID [{0}].", transactionId), 11001);
                }
            }
            catch (SocketException ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("A Socket Exception has occurred while sending a P74V request to TsysHarris: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (TsysHarrisException ex)
            {
                //we're catching and throwing only because we have a base exception below us. if we don't have a catch
                //for CompassException then it'll just fall down to the Exception catch and we don't want that because
                //we want to be able to notify the caller and have him handle the CompassException exception
                throw ex;
            }
            catch (Exception ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred while sending a P74V request to TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }

            return response;
        }

        /// <summary>
        /// callback method for p74v request sent to TsysHarris
        /// </summary>
        /// <param name="asyn"></param>
        private static void OnDataSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _TsysHarrisSocket.EndSend(asyn);

                XPLogger.TsysHarrisLog.InfoFormat("request ({0} bytes) sent to TsysHarris.", bytesSent);
            }
            catch (SocketException ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("A Socket Exception has occurred on request sent to TsysHarris: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred on request sent to TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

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
                _ConnectionState = ClientState.CONNECTED;

                //CommonUtility.Email.SendEmail(string.Format("{0} - TsysHarris PROXY SERVER", Environment.MachineName), "TsysHarris Gateway online.", Processor.NotifyFromEmail, Processor.NotifyToEmail);

                XPLogger.TsysHarrisLog.Info("Connection to TsysHarris established, TsysHarris Gateway online.");
                XPLogger.EmailInfoLog.Info("Connection to TsysHarris established, TsysHarris Gateway online.");

                //instantiate the TsysHarris socket data object so we can keep track of all the data we've received
                TsysHarrisSocketData state = new TsysHarrisSocketData(_TsysHarrisSocket.ReceiveBufferSize);

                //Begin receiving the data from the remote device.
                XPLogger.TsysHarrisLog.Info("Receiving data from TsysHarris......");

                _TsysHarrisSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
            }
            catch (SocketException ex)
            {
                //socket exceptions are muy mal. we're going to assume the connection is corrupted or disconnected.
                //so we'll clean up the socket connection by closing it on our end and then we'll fire up the
                //reconnect timer to try to reopen the socket connection
                XPLogger.TsysHarrisLog.ErrorFormat("A Socket Exception has occurred on connection to TsysHarris: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.CONNECTION_FAILED;

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //i don't like catching a general exception but i need to handle exceptions or else this static
                //class will be responsible for crashing the thread or even worse, process. in here i'm going to
                //assume the socket object caused the exception so i'll just close the socket and attempt to 
                //reconnect to TsysHarris
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred on connection to TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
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

                    // need a method to determine if we've received a full message from TsysHarris
                    if (SaveResponse(state))
                    {
                        //POTENTIAL BUG ALERT!
                        //there is a potential bug here that could arise. there may be a scenario where 
                        //we do have a complete packet but there may be more data to read. this can happen
                        //coincedently or in the case where we've reached are limit on the receive buffer
                        //which is set to 8192 by default. we can fix this potential bug if there is some
                        //sort of flag or sentinel at the end of the byte array that indicates no more
                        //reads are required.

                        XPLogger.TsysHarrisLog.Info("Response packet complete.");
                    }
                    else
                    {
                        XPLogger.CompassRootLog.Info("Response packet incomplete, re-reading response.......");
                    }

                    //lets keep this reading rainbow alive!
                    _TsysHarrisSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
                }
                else
                {
                    //holy heart failure, Batman! our socket is disconnected.
                    //close the connection on our end and fire up the reconnect timer 
                    XPLogger.TsysHarrisLog.Info("TsysHarris socket disconnected!");

                    CloseConnection(true);
                }
            }
            catch (ArgumentException ex)
            {
                if (_ConnectionState == ClientState.INITIALIZING || _ConnectionState == ClientState.RESTARTING)
                    return;

                XPLogger.TsysHarrisLog.ErrorFormat("An ArgumentException has occurred while receiving data from TsysHarris: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (SocketException ex)
            {
                //what the heo? how'd i get in here? well at least i know it's a socket exception. let's clean up and fire up
                //the reconnect timer
                XPLogger.TsysHarrisLog.ErrorFormat("A Socket Exception has occurred while receiving data from TsysHarris: {0}", ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //knowing which exception you belong to, priceless...for every other exception, there's the base exception class.
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred while receiving data from TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }

        /// <summary>
        /// closes the socket connection and fires up the reconnect timer if reconnect parameter is set
        /// to true
        /// </summary>
        /// <param name="reconnect">true to attempt to reconnect to TsysHarris</param>
        private static void CloseConnection(bool reconnect)
        {
            if (_ConnectionState == ClientState.INITIALIZING
                || _ConnectionState == ClientState.RESTARTING
                || _ConnectionState == ClientState.DISCONNECTED)
                return;

            try
            {
                CommonUtility.Email.SendEmail(string.Format("{0} - TSYSHARRIS PROXY SERVER", Environment.MachineName), "TsysHarris Gateway offline.", Processor.NotifyFromEmail, Processor.NotifyToEmail);

                //kill the connection to TsysHarris here
                XPLogger.TsysHarrisLog.Info("Closing TsysHarris connection......");

                _ConnectionState = ClientState.DISCONNECTED;
                _TsysHarrisSocket.Close(1);

                XPLogger.TsysHarrisLog.Info("TsysHarris connection closed.");
                XPLogger.EmailInfoLog.Info("TsysHarris connection closed.");
            }
            catch (Exception ex)
            {
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred while disconnecting from TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            finally
            {
                if (reconnect)
                {
                    _ReconnectTimer.Start();

                    XPLogger.TsysHarrisLog.Info("Reconnect timer started.");
                }
            }
        }

        /// <summary>
        /// detects to see if we have a complete response and saves the response
        /// </summary>
        /// <param name="state">TsysHarrisSocketData object used to store data received from TsysHarris</param>
        /// <returns>true if we have a complete response message</returns>
        private static bool SaveResponse(TsysHarrisSocketData state)
        {
            string response = "";

            try
            {
               //1. check to see if we have a complete response message from Tsys
                //if we dont have a complete response, return false so that the caller
                //can keep reading until we have a full response

                //2. assuming we have full response message, parse response received in byte array 
                //and get the transaction id. we need this so we can reference the dictionary and get
                //the waithandle

                //3. get the wait handler. fill the byte array in the dictionary object so we can pass 
                //it back to the calling thread and signal that re received the response

                //4. return true
            }
            catch (Exception ex)
            {
                //we shouldn't have an exception thrown in this method. right now i can't figure out what would throw an exception.
                //i'll need to identify cases that can cause exceptions before i can figure out how to handle exceptions. so for now
                //i'm going to log the exception and let the received method continue
                XPLogger.TsysHarrisLog.ErrorFormat("An Exception [{0}] has occurred while processing response(s) from TsysHarris: {1}", ex.GetType().Name, ex.Message);
                XPLogger.TsysHarrisLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                XPLogger.TsysHarrisLog.FatalFormat("Response Data: {0}", response);
            }

            return true;
        }

     
    }
}
