using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
using System.Xml;
using System.Xml.Linq;

namespace Paysafe.RapidConnect.Utility
{
    public static class RapidConnectClient
    {
        private static string ORDERNUM = string.Empty;

        /// <summary>
        /// socket used to connect to rapid connect, it's static because we don't want to make multiple socket connections
        /// to rapid connect by instatiating a class with a global socket variable. we've got to be careful here and make
        /// sure our socket connection is thread safe and handle all exceptions or else we can crash the process
        /// calling this class.
        /// </summary>
        private static Socket _RapidConnectSocket;

        /// <summary>
        /// timer for sending heartbeats every minute to rapid connect to check to see if the socket is still connected 
        /// </summary>
        private static Timer _HeartbeatTimer = new Timer(15000);

        /// <summary>
        /// timer used to reconnect to rapid connect every 15 seconds when the socket is disconnected
        /// </summary>
        private static Timer _ReconnectTimer = new Timer(15000);

        /// <summary>
        /// heartbeat sequence number gets incremented everytime we receive a heartbeat repsonse
        /// from rapid connect
        /// </summary>
        private static uint _HeartbeatSequence = 1;

        /// <summary>
        /// heartbeat flag gets set to true everytime we receive a heartbeat response, we'll set it
        /// to true by default so that we can send the first heartbeat. we'll set it to false before
        /// we send the heartbeat on the timer elapsed and set it back to true on the response
        /// </summary>
        private static bool _HeartbeatResponseRecv = true;

        private static Dictionary<string, ResponseHandler> _ResponseCollection = new Dictionary<string, ResponseHandler>();

        /// <summary>
        /// indicates whether or not we're connected to RapidConnect. this flag's primary purpose is to detect whether or not
        /// the caller is attempting to send a request on a disconnected socket
        /// </summary>
        private static ClientState _ConnectionState = ClientState.NOT_INITIALIZED;

        private static string _IPAddress;
        private static int _Port;

        private static int maxConnect = 0;

        /// <summary>
        /// timeout in milliseconds for socket sends
        /// </summary>
        private static int _SendTimeout = 45000;

        /// <summary>
        /// timeout in milliseconds for socket receives
        /// </summary>
        private static int _ResponseTimeout = 45000;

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

        static RapidConnectClient()
        {
            _StartTime = DateTime.UtcNow;
        }


        private static void OpenConnection(string ip, int port)
        {
            RCLogger.RapidConnectLog.Info("Initiating RapidConnect Client......");

            //wire up the timers
            _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            _ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            InitializeConnection();

            RCLogger.RapidConnectLog.Info("RapidConnect Client initiated.");
        }

        public static void DestroyConnection()
        {
            RCLogger.RapidConnectLog.Info("Disconnecting RapidConnect Client......");

            //wire up the timers
            _HeartbeatTimer.Elapsed -= new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            _ReconnectTimer.Elapsed -= new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            try
            {
                //disconnect socket
                _RapidConnectSocket.Disconnect(true);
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

                RCLogger.RapidConnectLog.Info("RapidConnect Client disconnected.");
            }
        }

        public static void RestartConnection()
        {
            _ConnectionState = ClientState.RESTARTING;

            //stop timers
            _HeartbeatTimer.Elapsed -= new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            _ReconnectTimer.Elapsed -= new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            try
            {
                RCLogger.RapidConnectLog.Info("Restarting RapidConnect Client......");

                //disconnect socket
                if (_RapidConnectSocket != null)
                    _RapidConnectSocket.Close(1);

                _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
                _ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

                //init connection
                InitializeConnection();

                RCLogger.RapidConnectLog.Info("RapidConnect Client restarted.");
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
        /// initializes socket connection to rapid connect
        /// </summary>
        private static void InitializeConnection()
        {
            try
            {
                RCLogger.RapidConnectLog.Info("Initiating RapidConnect Client......");

                _ConnectionState = ClientState.INITIALIZING;

                string filePath = RCValidator.GetConfigFilePath("RapidConnectConfig");

                _IPAddress = RCValidator.GetConfigValue(filePath, "IPAddress");
                _Port = int.Parse(RCValidator.GetConfigValue(filePath, "PortNum"));

                if (!int.TryParse(RCValidator.GetConfigValue(filePath, "SendTimeout"), out _SendTimeout))
                    _SendTimeout = 45000;

                if (!int.TryParse(RCValidator.GetConfigValue(filePath, "ResponseTimeout"), out _ResponseTimeout))
                    _ResponseTimeout = 45000;

                int hbPeriod;
                if (!int.TryParse(RCValidator.GetConfigValue(filePath, "HeartBeatPeriod"), out hbPeriod))
                    hbPeriod = 15000;

                int reconnPeriod;
                if (!int.TryParse(RCValidator.GetConfigValue(filePath, "ReconnectPeriod"), out reconnPeriod))
                    reconnPeriod = 15000;

                int connTimeout;
                if (!int.TryParse(RCValidator.GetConfigValue(filePath, "ConnectionTimeout"), out connTimeout))
                    connTimeout = 30000;


                maxConnect = int.Parse(RCValidator.GetConfigValue(filePath, "MaxNoToConnect"));

                RCLogger.RapidConnectLog.Info("************************************RAPID CONNECT CONFIGURATION************************************");
                RCLogger.RapidConnectLog.InfoFormat("RapidConnect IP Address: {0}", _IPAddress);
                RCLogger.RapidConnectLog.InfoFormat("RapidConnect Port: {0}", _Port);
                RCLogger.RapidConnectLog.InfoFormat("Connection Timout: {0}", connTimeout);
                RCLogger.RapidConnectLog.InfoFormat("Send Timout: {0}", _SendTimeout);
                RCLogger.RapidConnectLog.InfoFormat("Response Timeout: {0}", _ResponseTimeout);
                RCLogger.RapidConnectLog.InfoFormat("Heartbeat Period: {0}", hbPeriod);
                RCLogger.RapidConnectLog.InfoFormat("Reconnect Period: {0}", reconnPeriod);
                RCLogger.RapidConnectLog.Info("*********************************************************************************************");

                //make sure the hearbeat timer is off, because if we're in this method it means we're not connected to rapid connect yet
                _HeartbeatTimer.Interval = hbPeriod;
                _HeartbeatTimer.Stop();
                RCLogger.RapidConnectLog.Info("Heartbeat timer stopped.");

                //stop the timer so we can connect with rapid connect
                _ReconnectTimer.Interval = reconnPeriod;
                _ReconnectTimer.Stop();
                RCLogger.RapidConnectLog.Info("Reconnect timer stopped.");

                RCLogger.RapidConnectLog.InfoFormat("Attempting to connect to RapidConnect at {0}:{1}......", _IPAddress, _Port);

                _RapidConnectSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                IAsyncResult res = _RapidConnectSocket.BeginConnect(IPAddress.Parse(_IPAddress), _Port, new AsyncCallback(OnRapidConnectConnection), null);

                if (!res.AsyncWaitHandle.WaitOne(connTimeout))
                {
                    //connection timed out
                    RCLogger.RapidConnectLog.FatalFormat("Connection to RapidConnect Gateway timed out.");
                }
            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred while initiating a connection to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
                _ConnectionState = ClientState.DISCONNECTED;

                //_ReconnectTimer.Start();
                RestartConnection();

                RCLogger.RapidConnectLog.Info("Reconnect timer started.");
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred while connecting to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.DISCONNECTED;

               // _ReconnectTimer.Start();
                RestartConnection();

                RCLogger.RapidConnectLog.Info("Reconnect timer started.");
            }
        }

        /// <summary>
        /// callback method for aysnc connection to rapid connect
        /// </summary>
        /// <param name="asyn">async result object</param>
        private static void OnRapidConnectConnection(IAsyncResult asyn)
        {
            try
            {
                //we're connected! villagers rejoice!
                _RapidConnectSocket.EndConnect(asyn);
                _ConnectionState = ClientState.CONNECTED;

                RCLogger.RapidConnectLog.Info("Connection to RapidConnect established, RapidConnect Gateway online.");
                SendHeartbeatRequest();

                //instantiate the rapid connect socket data object so we can keep track of all the data we've received
                RCSocketData state = new RCSocketData(_RapidConnectSocket.ReceiveBufferSize);

                //Begin receiving the data from the remote device.
                RCLogger.RapidConnectLog.Info("Receiving data from RapidConnect......");

                _RapidConnectSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
            }
            catch (SocketException ex)
            {
                //socket exceptions are muy mal. we're going to assume the connection is corrupted or disconnected.
                //so we'll clean up the socket connection by closing it on our end and then we'll fire up the
                //reconnect timer to try to reopen the socket connection

                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred on connection to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.CONNECTION_FAILED;

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //i don't like catching a general exception but i need to handle exceptions or else this static
                //class will be responsible for crashing the thread or even worse, process. in here i'm going to
                //assume the socket object caused the exception so i'll just close the socket and attempt to 
                //reconnect to rapid connect
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred on connection to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }

        /// <summary>
        /// callback method for data received from RapidConnect. this method will check to see if we have a complete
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
                RCSocketData state = asyn.AsyncState as RCSocketData;

                // Read data from the remote device.
                int bytesRead = _RapidConnectSocket.EndReceive(asyn);

                RCLogger.RapidConnectRootLog.InfoFormat("Received {0} bytes from RapidConnect.", bytesRead);

                if (bytesRead > 0)
                {
                    // There might be more data, so  store the data received so far.
                    state.AppendData(bytesRead);

                    // need a method to determine if we've received a full message from RapidConnect
                    if (SaveResponse(state))
                    {
                        RCLogger.RapidConnectRootLog.Info("Response packet complete.");
                    }
                    else
                    {
                        RCLogger.RapidConnectRootLog.Info("Response packet incomplete, re-reading response.......");
                    }

                    //lets keep this reading rainbow alive!
                    _RapidConnectSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);

                }
                else
                {
                    //holy heart failure, Batman! our socket is disconnected.
                    //close the connection on our end and fire up the reconnect timer 
                    RCLogger.RapidConnectLog.Info("RapidConnect socket disconnected!");
                    CloseConnection(true);
                }

            }
            catch (ArgumentException ex)
            {
                if (_ConnectionState == ClientState.INITIALIZING || _ConnectionState == ClientState.RESTARTING)
                    return;

                RCLogger.RapidConnectLog.ErrorFormat("An ArgumentException has occurred while receiving data from RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (SocketException ex)
            {
                //what the heck? how'd i get in here? well at least i know it's a socket exception. let's clean up and fire up
                //the reconnect timer
                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred while receiving data from RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //knowing which exception you belong to, priceless...for every other exception, there's the base exception class.

                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred while receiving data from RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                CloseConnection(true);
            }
        }

        /// <summary>
        /// callback method for the request sent to rapid connect
        /// </summary>
        /// <param name="asyn"></param>
        private static void OnDataSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _RapidConnectSocket.EndSend(asyn);

                RCLogger.RapidConnectLog.InfoFormat("Request ({0} bytes) sent to RapidConnect.", bytesSent);

            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred on request sent to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred on request sent to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

        /// <summary>
        /// callback method for heartbeat request sent to rapid connect
        /// </summary>
        /// <param name="asyn">aynch result object</param>
        private static void OnHeartBeatSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _RapidConnectSocket.EndSend(asyn);

                RCLogger.RapidConnectRootLog.InfoFormat("Heartbeat request ({0} bytes) sent to RapidConnect.", bytesSent);

                _HeartbeatTimer.Start();
            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred on heartbeat request sent to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred on heartbeat request sent to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

        private static void OnHbResponseSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _RapidConnectSocket.EndSend(asyn);

                RCLogger.RapidConnectRootLog.InfoFormat("Heartbeat response ({0} bytes) sent to RapidConnect.", bytesSent);
            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred on heartbeat response sent to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred on heartbeat response sent to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

        /// <summary>
        /// closes the socket connection and fires up the reconnect timer if reconnect parameter is set
        /// to true
        /// </summary>
        /// <param name="reconnect">true to attempt to reconnect to rapid connect</param>
        private static void CloseConnection(bool reconnect)
        {           

            try
            {
                //try to reconnect for 3 times and if it is not successful then disconnect and set timer.

                if (_ConnectionState != ClientState.CONNECTED || !_RapidConnectSocket.Connected)
                {
                    for (int i = 0; i < maxConnect; ++i)
                    {
                        RCLogger.RapidConnectLog.Info("Initializing Connection..");
                        InitializeConnection();

                        RCLogger.RapidConnectLog.InfoFormat("RapidConnect Connection status: {0}.", _RapidConnectSocket.Connected);

                        if (_ConnectionState == ClientState.CONNECTED) break;
                    }
                }

                //kill the connection to rapid connect here
                if (_ConnectionState != ClientState.CONNECTED)
                {
                    _ConnectionState = ClientState.DISCONNECTED;
                    _RapidConnectSocket.Close(1);

                    RCLogger.RapidConnectLog.Info("RapidConnect connection closed.");
                }

            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred while disconnecting from RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            finally
            {
                if (reconnect)
                {
                    if(_ConnectionState == ClientState.DISCONNECTED)
                        _ReconnectTimer.Start();

                    RCLogger.RapidConnectLog.Info("Reconnect timer started.");
                }
            }
        }

        private static void _HeartbeatTimer_Elapsed(object source, ElapsedEventArgs e)
        {
            //stop the heartbeat timer
            _HeartbeatTimer.Stop();


            if (_HeartbeatResponseRecv)
            {
                SendHeartbeatRequest();
            }
            else
            {
                //we didn't get a heartbeat response on the last heartbeat request so we gotta assume 
                //that the connection is dead. clean up the connection and reconnect to rapid connect
                CloseConnection(true);
            }

            _HeartbeatSequence++;
        }


        private static void SendHeartbeatRequest()
        {
            try
            {
                byte[] hbReq = GetHeartbeatRequest();

                //reset the heartbeat response flag to false
                _HeartbeatResponseRecv = false;

                RCLogger.RapidConnectRootLog.InfoFormat("Sending heartbeat request [{0}] to RapidConnect......", "hr");//System.Text.Encoding.ASCII.GetString(hbReq));

                _RapidConnectSocket.BeginSend(hbReq, 0, hbReq.Length, SocketFlags.None, new AsyncCallback(OnHeartBeatSent), null);
            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectRootLog.ErrorFormat("A Socket Exception has occurred while sending a heartbeat request to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectRootLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectRootLog.ErrorFormat("An Exception [{0}] has occurred while sending a heartbeat request to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }


        /// <summary>
        /// gets heartbeat request based on RapidConnect Online Specification Ver 2.10
        /// </summary>
        /// <returns></returns>
        private static byte[] GetHeartbeatRequest()
        {
            string request = "<?xml version=\"1.0\" encoding=\"utf-8\"?><GMF xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"com/firstdata/Merchant/gmfV7.06\"><AdminRequest><CommonGrp><TxnType>EchoTest</TxnType><LocalDateTime>20180214000000</LocalDateTime><TrnmsnDateTime>20180214000000</TrnmsnDateTime><STAN>318645</STAN><RefNum>31864545</RefNum><OrderNum>987654321</OrderNum><TPPID>RPA083</TPPID><TermID>001</TermID><MerchID>RCTST0000055962</MerchID><GroupID>10001</GroupID></CommonGrp></AdminRequest></GMF>";
            byte[] message = Encoding.ASCII.GetBytes(request);

            int len = message.Length;
            string strlen = len.ToString("X");

            // Byte array to hold final TCP request message, including 6 byte header and 4 byte trailer 
            byte[] outBytes = new byte[6 + len + 4];

            if (strlen.Length == 1)
                strlen = "000" + strlen;
            if (strlen.Length == 2)
                strlen = "00" + strlen;
            if (strlen.Length == 3)
                strlen = "0" + strlen;

            // Header bytes - [STX][F][D][STX]
            byte[] header = new byte[] { 0X02, 0X46, 0X44, 0X02 };
            // Trailer bytes - [ETX][F][D][ETX]
            byte[] trailer = new byte[] { 0X03, 0X46, 0X44, 0X03 };

            // Convert first two hex string of message length into char 
            string s1 = strlen.Substring(0, 2);
            string s2 = strlen.Substring(2, 2);
            int i1 = Convert.ToInt32(s1, 16);
            int i2 = Convert.ToInt32(s2, 16);

            // Copy header bytes to final TCP request message 
            Buffer.BlockCopy(header, 0, outBytes, 0, 4);
            outBytes[4] = (byte)i1; //copy first byte length to TCP request
            outBytes[5] = (byte)i2; //copy second byte length to TCP request

            // Copy GMF payload in bytes into final TCP request message, starting after first 6 positions 
            int idx = 6;
            Buffer.BlockCopy(message, 0, outBytes, idx, len);

            idx = idx + len; //increment byte array index

            // Copy trailer bytes to final TCP request message 
            Buffer.BlockCopy(trailer, 0, outBytes, idx, 4);

            return outBytes;
        }

        private static void SendHeartBeatResponse(string hbReq)
        {
            try
            {

                string request = "<?xml version=\"1.0\" encoding=\"utf-8\"?><GMF xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"com/firstdata/Merchant/gmfV7.06\"><AdminRequest><CommonGrp><TxnType>EchoTest</TxnType><LocalDateTime>20180214000000</LocalDateTime><TrnmsnDateTime>20180214000000</TrnmsnDateTime><STAN>318645</STAN><RefNum>31864545</RefNum><OrderNum>123456789</OrderNum><TPPID>RPA083</TPPID><TermID>001</TermID><MerchID>RCTST0000055962</MerchID><GroupID>10001</GroupID></CommonGrp></AdminRequest></GMF>";
                byte[] message = Encoding.ASCII.GetBytes(request);

                int len = message.Length;
                string strlen = len.ToString("X");

                // Byte array to hold final TCP request message, including 6 byte header and 4 byte trailer 
                byte[] outBytes = new byte[6 + len + 4];

                if (strlen.Length == 1)
                    strlen = "000" + strlen;
                if (strlen.Length == 2)
                    strlen = "00" + strlen;
                if (strlen.Length == 3)
                    strlen = "0" + strlen;

                // Header bytes - [STX][F][D][STX]
                byte[] header = new byte[] { 0X02, 0X46, 0X44, 0X02 };
                // Trailer bytes - [ETX][F][D][ETX]
                byte[] trailer = new byte[] { 0X03, 0X46, 0X44, 0X03 };

                // Convert first two hex string of message length into char 
                string s1 = strlen.Substring(0, 2);
                string s2 = strlen.Substring(2, 2);
                int i1 = Convert.ToInt32(s1, 16);
                int i2 = Convert.ToInt32(s2, 16);

                // Copy header bytes to final TCP request message 
                Buffer.BlockCopy(header, 0, outBytes, 0, 4);
                outBytes[4] = (byte)i1; //copy first byte length to TCP request
                outBytes[5] = (byte)i2; //copy second byte length to TCP request

                // Copy GMF payload in bytes into final TCP request message, starting after first 6 positions 
                int idx = 6;
                Buffer.BlockCopy(message, 0, outBytes, idx, len);

                idx = idx + len; //increment byte array index

                // Copy trailer bytes to final TCP request message 
                Buffer.BlockCopy(trailer, 0, outBytes, idx, 4);

                RCLogger.RapidConnectRootLog.InfoFormat("Sending heartbeat response: {0}", "hr resp");//System.Text.Encoding.ASCII.GetString(outBytes));

                _RapidConnectSocket.BeginSend(outBytes, 0, outBytes.Length, SocketFlags.None, new AsyncCallback(OnHbResponseSent), null);

            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectRootLog.ErrorFormat("A Socket Exception has occurred while sending a heartbeat response to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectRootLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectRootLog.ErrorFormat("An Exception [{0}] has occurred while sending a heartbeat response to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }

        private static void _ReconnectTimer_Elapsed(object source, ElapsedEventArgs e)
        {
            //init connection
            InitializeConnection();
        }

        /// <summary>
        /// detects to see if we have a complete response and saves the response
        /// </summary>
        /// <param name="state">RCSocketData object used to store data received from Rapid Connect</param>
        /// <returns>true if we have a complete response message</returns>
        private static bool SaveResponse(RCSocketData state)
        {
            string response = "";

            try
            {
                //convert our byte array to ascii string
                response = System.Text.Encoding.ASCII.GetString(state.Data);

                RCLogger.RapidConnectRootLog.InfoFormat("Response data received {0} bytes.", state.Data.Length);

                //Acccording to the document from Rapid connect all messages end with a trailer
                byte[] trailer = new byte[] { 0X03, 0X46, 0X44, 0X03 };

                byte[] last4 = new byte[4];
                Array.Copy(state.Data, state.Data.Length - 4, last4, 0, 4);

                if (!Encoding.ASCII.GetString(last4).Equals(Encoding.ASCII.GetString(trailer)))
                {
                    //if last byte doesnt equal return carriage, then it means we don't have a full message.
                    //return a false and keep on reading from the socket
                    RCLogger.RapidConnectRootLog.Info("Incomplete response data received.");

                    return false;
                }

                string strEnd = Encoding.ASCII.GetString(trailer);
                //split the responses by the carriage return so that we can handle each response individually
                string[] responses = response.Split(new string[] { strEnd }, StringSplitOptions.None);
                int responseLength = 0;

                foreach (string resp in responses)
                {
                    if (!string.IsNullOrEmpty(resp) && resp.Length > 6)
                    {
                        responseLength = resp.Length + 4;

                        string ordernumber = "";

                        string csEndTag = "</GMF>";

                        XmlDocument doc = new XmlDocument();

                        /* Parse the response and take only the XML response only */
                        if (resp.Length > 6)
                        {
                            string response2 = resp.Substring(6, resp.Length - 6);

                            int iLoc = response2.IndexOf(csEndTag);

                            if (iLoc > 0)
                                response2 = response2.Substring(0, iLoc + csEndTag.Length);

                            if (!response2.Contains("<RejectResponse>"))
                                doc.LoadXml(response2);
                            else
                                return false;
                        }

                        XmlNodeList ndOrderNum = doc.GetElementsByTagName("OrderNum");
                        if (ndOrderNum.Count > 0)
                        {
                            ordernumber = ndOrderNum[0].InnerText;
                        }

                        if (response.Contains("<AdminResponse>"))
                        {
                            if (ordernumber.Equals("123456789"))
                            {
                                RCLogger.RapidConnectRootLog.InfoFormat("Processing response data: {0}", "HR-Res");
                                RCLogger.RapidConnectRootLog.Info("Heartbeat response received.");

                                _HeartbeatResponseRecv = true;
                            }
                            else
                            {
                                RCLogger.RapidConnectRootLog.InfoFormat("Processing response data: {0}", "HR-Req");
                                RCLogger.RapidConnectRootLog.Info("Heartbeat request received.");

                                //Rapid Connect initiated heartbeat request
                                SendHeartBeatResponse(response);
                            }
                        }
                        else if (!resp.Contains("<RejectResponse>"))
                        {
                            // response received, need to mask card number for logging security purposes
                            LogResponse(resp);

                            _TransProcessed++;

                            //signal that the response has been received
                            ResponseHandler rh;

                            lock (_ResponseCollection)
                            {
                                if (_ResponseCollection.TryGetValue(ORDERNUM, out rh))
                                {
                                    rh.ResponseBytes = Encoding.ASCII.GetBytes(resp);
                                    rh.WaitHandle.Set();
                                }
                            }
                        }
                        else
                        {
                            //unknown response format received
                            RCLogger.RapidConnectLog.Warn("Reject response received.");
                        }

                        //remove message from buffer
                        state.RemoveData(responseLength);
                    }
                }
            }
            catch (Exception ex)
            {
                //we shouldn't have an exception thrown in this method. right now i can't figure out what would throw an exception.
                //i'll need to identify cases that can cause exceptions before i can figure out how to handle exceptions. so for now
                //i'm going to log the exception and let the received method continue
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred while processing response(s) from RC: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                RCLogger.RapidConnectLog.FatalFormat("Response Data: {0}", response);
            }

            return true;
        }

        public static byte[] SendRapidConnectRequest(byte[] request, string orderNumber, long transactionId)
        {
            byte[] response = null;

            if (_ConnectionState == ClientState.NOT_INITIALIZED)
            {
                //need to initial connection before proceeding. this code should
                //only be called on the first request made to this static class

                //wire up timers
                _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
                _ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

                InitializeConnection();
            }
            else if (_ConnectionState == ClientState.DISCONNECTED || _ConnectionState == ClientState.INITIALIZING || _ConnectionState == ClientState.CONNECTION_FAILED)
            {
                //if the socket is disconnected throw exception
                RCLogger.RapidConnectLog.FatalFormat("Unable to send request for transaction ID [{0}]: Disconnected from RapidConnect Gateway.", transactionId);
                //CommonUtility.Email.SendEmail(string.Format("{0} - RAPIDCONNECT PROXY SERVER", Environment.MachineName), string.Format("Unable to send request for transaction ID [{0}]: Disconnected from RapidConnect Gateway.", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                throw new RCException("Unable to send request.", 11000);
            }


            //check for null parameters
            if (request == null)
            {
                throw new RCValidationException("Request data unavailable.", 12008);
            }
            else if (orderNumber == null)
            {
                throw new RCValidationException("Order number unavailable.", 12009);
            }

            try
            {
                //send request through the socket here
                RCLogger.RapidConnectLog.Info("Sending request to RapidConnect......");

                System.Threading.ManualResetEvent waitHandle = new System.Threading.ManualResetEvent(false);

                ORDERNUM = orderNumber;

                lock (_ResponseCollection)
                {
                    _ResponseCollection.Add(orderNumber, new ResponseHandler(transactionId.ToString(), waitHandle));
                }

                LogRequest(request);

                //instantiate the rapid connect socket data object so we can keep track of all the data we've received
                RCSocketData state = new RCSocketData(_RapidConnectSocket.ReceiveBufferSize);

                IAsyncResult res = _RapidConnectSocket.BeginSend(request, 0, request.Length, SocketFlags.None, new AsyncCallback(OnDataSent), null);

                RCLogger.RapidConnectLog.InfoFormat("Request sent to RapidConnect:  ({0}).", Encoding.ASCII.GetString(request));
                
                if (res.AsyncWaitHandle.WaitOne(_SendTimeout))
                {
                    if (waitHandle.WaitOne(_ResponseTimeout))
                    {
                        lock (_ResponseCollection)
                        {
                            ResponseHandler rh;

                            //get the byte response and remove the order number from the cache
                            if (_ResponseCollection.TryGetValue(orderNumber, out rh))
                            {
                                response = rh.ResponseBytes;
                                _ResponseCollection.Remove(orderNumber);
                            }
                            else
                            {
                                //we got issues if we're in here
                                RCLogger.RapidConnectLog.FatalFormat("Unable to retrieve response from collection for transaction ID [{0}].", transactionId);
                                //CommonUtility.Email.SendEmail(string.Format("{0} - RAPIDCONNECT PROXY SERVER", Environment.MachineName), string.Format("Unable to retrieve response from collection for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                                throw new RCException(string.Format("Unable to retrieve response for transaction ID [{0}].", transactionId), 11003);
                            }
                        }
                    }
                    else
                    {
                        //we timed out on the response
                        RCLogger.RapidConnectLog.FatalFormat("RapidConnect response timed out for transaction ID [{0}].", transactionId);
                        // CommonUtility.Email.SendEmail(string.Format("{0} - RAPIDCONNECT PROXY SERVER", Environment.MachineName), string.Format("RapidConnect response timed out for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                        throw new Exception(string.Format("RapidConnect response timed out for transaction ID [{0}].", transactionId));
                    }
                }
                else
                {
                    //we timed out on the send
                    RCLogger.RapidConnectLog.FatalFormat("RapidConnect request timed out for transaction ID [{0}].", transactionId);
                    throw new RCException(string.Format("RapidConnect request timed out for transaction ID [{0}].", transactionId), 11001);
                    throw new Exception(string.Format("RapidConnect request timed out for transaction ID [{0}].", transactionId));
                }
            }
            catch (SocketException ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("A Socket Exception has occurred while sending a request to RapidConnect: {0}", ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                RCLogger.RapidConnectLog.ErrorFormat("An Exception [{0}] has occurred while sending a request to RapidConnect: {1}", ex.GetType().Name, ex.Message);
                RCLogger.RapidConnectLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }

            return response;
        }

        #region Logging Methods

        private static void LogRequest(byte[] request)
        {
            try
            {
                RCLogger.RapidConnectLog.InfoFormat("Request data {0} bytes", request.Length);
            }
            catch
            {
                //suppress any exceptions here, we don't want an error on loggint to affect
                //transaction processing so it's ok for us to suppress it
            }
        }

        private static void LogResponse(string sResponse)
        {
            RCLogger.RapidConnectLog.InfoFormat("Response data {0} bytes", sResponse.Length);
            sResponse = sResponse.Substring(6, sResponse.Length - 6);

            sResponse = MaskCCLogData(sResponse);

            RCLogger.RapidConnectLog.InfoFormat("Response: {0}", sResponse);
        }

        /// <returns>masked string</returns>
        private static string MaskCCLogData(string xml)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);

            string cardNumber = string.Empty;
            string cardCVV2 = string.Empty;
            string cardExpiryDate = string.Empty;

            if (doc.GetElementsByTagName("AcctNum").Count > 0)
            {
                cardNumber = doc.GetElementsByTagName("AcctNum")[0].InnerText;
            }
            if (doc.GetElementsByTagName("CCVData").Count > 0)
            {
                cardCVV2 = doc.GetElementsByTagName("CCVData")[0].InnerText;
            }

            if (doc.GetElementsByTagName("CardExpiryDate").Count > 0)
            {
                cardExpiryDate = doc.GetElementsByTagName("CardExpiryDate")[0].InnerText;
            }

            if (!string.IsNullOrEmpty(cardNumber) && cardNumber.Length > 4)
                xml = xml.Replace(string.Format("<AcctNum>{0}</AcctNum>", cardNumber), string.Format("<AcctNum>*********{0}</AcctNum>", cardNumber.Substring(cardNumber.Length - 4)));

            //mask the cvv and exp date
            xml = xml.Replace(string.Format("<CVC2>{0}</CVC2>", cardCVV2), "<CVC2>***</CVC2>");
            xml = xml.Replace(string.Format("<ExpDate>{0}</ExpDate>", cardExpiryDate), "<ExpDate>****</ExpDate>");

            return xml;
        }

        #endregion




    }
}