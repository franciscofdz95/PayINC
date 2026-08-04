using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
using PaymentXP.BusinessObjects.Compass.Exceptions;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.BusinessObjects.Compass
{
    public static class CompassClient
    {
        /// <summary>
        /// socket used to connect to compass, it's static because we don't want to make multiple socket connections
        /// to compass by instatiating a class with a global socket variable. we've got to be careful here and make
        /// sure our socket connection is thread safe and handle all exceptions or else we can crash the process
        /// calling this class.
        /// </summary>
        private static Socket _CompassSocket;

        /// <summary>
        /// timer for sending heartbeats every minute to compass to check to see if the socket is still connected 
        /// </summary>
        private static Timer _HeartbeatTimer = new Timer(15000);

        /// <summary>
        /// timer used to reconnect to compass every 15 seconds when the socket is disconnected
        /// </summary>
        private static Timer _ReconnectTimer = new Timer(15000);

        /// <summary>
        /// heartbeat sequence number gets incremented everytime we receive a heartbeat repsonse
        /// from compass
        /// </summary>
        private static uint _HeartbeatSequence = 1;

        /// <summary>
        /// heartbeat flag gets set to true everytime we receive a heartbeat response, we'll set it
        /// to true by default so that we can send the first heartbeat. we'll set it to false before
        /// we send the heartbeat on the timer elapsed and set it back to true on the response
        /// </summary>
        private static bool _HeartbeatResponseRecv = true;

        private static Dictionary<string, ResponseHandle> _ResponseCollection = new Dictionary<string, ResponseHandle>();

        /// <summary>
        /// indicates whether or not we're connected to Compass. this flag's primary purpose is to detect whether or not
        /// the caller is attempting to send a request on a disconnected socket
        /// </summary>
        private static ClientState _ConnectionState = ClientState.NOT_INITIALIZED;

        private static string _IPAddress;
        private static int _Port;

        /// <summary>
        /// timeout in milliseconds for socket sends
        /// </summary>
        private static int _SendTimeout = 5000;

        /// <summary>
        /// timeout in milliseconds for socket receives
        /// </summary>
        private static int _ResponseTimeout = 5000;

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

        static CompassClient()
        {
            _StartTime = DateTime.UtcNow;
        }

        private static void OpenConnection(string ip, int port)
        {
            XPLogger.CompassLog.Info("Initiating Compass Client......");

            //wire up the timers
            _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            _ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            InitializeConnection();

            XPLogger.CompassLog.Info("Compass Client initiated.");
        }

        public static void DestroyConnection()
        {
            XPLogger.CompassLog.Info("Disconnecting Compass Client......");

            //wire up the timers
            _HeartbeatTimer.Elapsed -= new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
            _ReconnectTimer.Elapsed -= new ElapsedEventHandler(_ReconnectTimer_Elapsed);

            try
            {
                //disconnect socket
                _CompassSocket.Disconnect(true);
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

                XPLogger.CompassLog.Info("Compass Client disconnected.");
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
                XPLogger.CompassLog.Info("Restarting Compass Client......");

                //disconnect socket
                if (_CompassSocket != null)
                    _CompassSocket.Close(1);

                _HeartbeatTimer.Elapsed += new ElapsedEventHandler(_HeartbeatTimer_Elapsed);
                _ReconnectTimer.Elapsed += new ElapsedEventHandler(_ReconnectTimer_Elapsed);

                //init connection
                InitializeConnection();

                XPLogger.CompassLog.Info("Compass Client restarted.");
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
        /// initializes socket connection to compass
        /// </summary>
        private static void InitializeConnection()
        {
            try
            {
                XPLogger.CompassLog.Info("Initiating Compass Client......");

                _ConnectionState = ClientState.INITIALIZING;

                string filePath = Util.GetConfigFilePath("CompassConfig");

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

                XPLogger.CompassLog.Info("************************************COMPASS CONFIGURATION************************************");
                XPLogger.CompassLog.InfoFormat("Compass IP Address: {0}", _IPAddress);
                XPLogger.CompassLog.InfoFormat("Compass Port: {0}", _Port);
                XPLogger.CompassLog.InfoFormat("Connection Timout: {0}", connTimeout);
                XPLogger.CompassLog.InfoFormat("Send Timout: {0}", _SendTimeout);
                XPLogger.CompassLog.InfoFormat("Response Timeout: {0}", _ResponseTimeout);
                XPLogger.CompassLog.InfoFormat("Heartbeat Period: {0}", hbPeriod);
                XPLogger.CompassLog.InfoFormat("Reconnect Period: {0}", reconnPeriod);
                XPLogger.CompassLog.Info("*********************************************************************************************");

                //make sure the hearbeat timer is off, because if we're in this method it means we're not connected to compass yet
                _HeartbeatTimer.Interval = hbPeriod;
                _HeartbeatTimer.Stop();
                XPLogger.CompassLog.Info("Heartbeat timer stopped.");

                //stop the timer so we can connect with compass
                _ReconnectTimer.Interval = reconnPeriod;
                _ReconnectTimer.Stop();
                XPLogger.CompassLog.Info("Reconnect timer stopped.");

                XPLogger.CompassLog.InfoFormat("Attempting to connect to Compass at {0}:{1}......", _IPAddress, _Port);

                _CompassSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IAsyncResult res = _CompassSocket.BeginConnect(IPAddress.Parse(_IPAddress), _Port, new AsyncCallback(OnCompassConnection), null);

                if (!res.AsyncWaitHandle.WaitOne(connTimeout))
                {
                    //connection timed out
                    XPLogger.CompassLog.FatalFormat("Connection to Compass Gateway timed out.");
                    throw new CompassException("Connection to Compass timed out.", 11004);
                }
            }
            catch (SocketException ex)
            {
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred while initiating a connection to Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.DISCONNECTED;

                _ReconnectTimer.Start();

                XPLogger.CompassLog.Info("Reconnect timer started.");
            }
            catch (CompassException)
            {
                _ConnectionState = ClientState.DISCONNECTED;

                _ReconnectTimer.Start();

                XPLogger.CompassLog.Info("Reconnect timer started.");
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred while connecting to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.DISCONNECTED;

                //i don't care what exception is thrown, i'm going to assume we're not connected because of the exception.
                //so based on this assumption i'm going to fire up the reconnect timer. i'll reconsider the ramifications
                //of this assumption later and see if i need to refactor my exception handling
                _ReconnectTimer.Start();

                XPLogger.CompassLog.Info("Reconnect timer started.");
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
                _CompassSocket.EndConnect(asyn);
                _ConnectionState = ClientState.CONNECTED;

                CommonUtility.Email.SendEmail(string.Format("{0} - COMPASS PROXY SERVER", Environment.MachineName), "Compass Gateway online.", Processor.NotifyFromEmail, Processor.NotifyToEmail);

                XPLogger.CompassLog.Info("Connection to Compass established, Compass Gateway online.");
                XPLogger.EmailInfoLog.Info("Connection to Compass established, Compass Gateway online.");

                SendHeartbeatRequest();

                //now we can fire up the heartbeat timer to check to see if our connection is alive
                //_HeartbeatTimer.Start();
                //XPLogger.CompassLog.Info("Heartbeat timer started.");

                //instantiate the compass socket data object so we can keep track of all the data we've received
                CompassSocketData state = new CompassSocketData(_CompassSocket.ReceiveBufferSize);

                //Begin receiving the data from the remote device.
                XPLogger.CompassLog.Info("Receiving data from Compass......");

                _CompassSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
            }
            catch (SocketException ex)
            {
                //socket exceptions are muy mal. we're going to assume the connection is corrupted or disconnected.
                //so we'll clean up the socket connection by closing it on our end and then we'll fire up the
                //reconnect timer to try to reopen the socket connection
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred on connection to Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                _ConnectionState = ClientState.CONNECTION_FAILED;

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //i don't like catching a general exception but i need to handle exceptions or else this static
                //class will be responsible for crashing the thread or even worse, process. in here i'm going to
                //assume the socket object caused the exception so i'll just close the socket and attempt to 
                //reconnect to compass
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred on connection to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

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
                CompassSocketData state = asyn.AsyncState as CompassSocketData;

                // Read data from the remote device.
                int bytesRead = _CompassSocket.EndReceive(asyn);

                XPLogger.CompassRootLog.InfoFormat("Received {0} bytes from Compass.", bytesRead);

                if (bytesRead > 0)
                {
                    // There might be more data, so  store the data received so far.
                    state.AppendData(bytesRead);

                    // need a method to determine if we've received a full message from compass
                    if (SaveResponse(state))
                    {
                        //POTENTIAL BUG ALERT!
                        //there is a potential bug here that could arise. there may be a scenario where 
                        //we do have a complete packet but there may be more data to read. this can happen
                        //coincedently or in the case where we've reached are limit on the receive buffer
                        //which is set to 8192 by default. we can fix this potential bug if there is some
                        //sort of flag or sentinel at the end of the byte array that indicates no more
                        //reads are required.

                        XPLogger.CompassRootLog.Info("Response packet complete.");
                    }
                    else
                    {
                        XPLogger.CompassRootLog.Info("Response packet incomplete, re-reading response.......");
                    }

                    //lets keep this reading rainbow alive!
                    _CompassSocket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
                }
                else
                {
                    //holy heart failure, Batman! our socket is disconnected.
                    //close the connection on our end and fire up the reconnect timer 
                    XPLogger.CompassLog.Info("Compass socket disconnected!");

                    CloseConnection(true);
                }
            }
            catch (ArgumentException ex)
            {
                if (_ConnectionState == ClientState.INITIALIZING || _ConnectionState == ClientState.RESTARTING)
                    return;

                XPLogger.CompassLog.ErrorFormat("An ArgumentException has occurred while receiving data from Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (SocketException ex)
            {
                //what the heo? how'd i get in here? well at least i know it's a socket exception. let's clean up and fire up
                //the reconnect timer
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred while receiving data from Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                //knowing which exception you belong to, priceless...for every other exception, there's the base exception class.
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred while receiving data from Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }

        /// <summary>
        /// callback method for p74v request sent to compass
        /// </summary>
        /// <param name="asyn"></param>
        private static void OnDataSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _CompassSocket.EndSend(asyn);

                XPLogger.CompassLog.InfoFormat("P74V request ({0} bytes) sent to Compass.", bytesSent);
            }
            catch (SocketException ex)
            {
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred on P74V request sent to Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred on P74V request sent to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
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
                int bytesSent = _CompassSocket.EndSend(asyn);

                XPLogger.CompassRootLog.InfoFormat("Heartbeat request ({0} bytes) sent to Compass.", bytesSent);

                _HeartbeatTimer.Start();
            }
            catch (SocketException ex)
            {
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred on heartbeat request sent to Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred on heartbeat request sent to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

        private static void OnHbResponseSent(IAsyncResult asyn)
        {
            try
            {
                int bytesSent = _CompassSocket.EndSend(asyn);

                XPLogger.CompassRootLog.InfoFormat("Heartbeat response ({0} bytes) sent to Compass.", bytesSent);
            }
            catch (SocketException ex)
            {
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred on heartbeat response sent to Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred on heartbeat response sent to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

        /// <summary>
        /// closes the socket connection and fires up the reconnect timer if reconnect parameter is set
        /// to true
        /// </summary>
        /// <param name="reconnect">true to attempt to reconnect to compass</param>
        private static void CloseConnection(bool reconnect)
        {
            if (_ConnectionState == ClientState.INITIALIZING
                || _ConnectionState == ClientState.RESTARTING
                || _ConnectionState == ClientState.DISCONNECTED)
                return;

            try
            {
                CommonUtility.Email.SendEmail(string.Format("{0} - COMPASS PROXY SERVER", Environment.MachineName), "Compass Gateway offline.", Processor.NotifyFromEmail, Processor.NotifyToEmail);

                //kill the connection to compass here
                XPLogger.CompassLog.Info("Closing Compass connection......");

                _ConnectionState = ClientState.DISCONNECTED;
                _CompassSocket.Close(1);

                XPLogger.CompassLog.Info("Compass connection closed.");
                XPLogger.EmailInfoLog.Info("Compass connection closed.");
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred while disconnecting from Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            finally
            {
                if (reconnect)
                {
                    _ReconnectTimer.Start();

                    XPLogger.CompassLog.Info("Reconnect timer started.");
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
                //that the connection is dead. clean up the connection and reconnect to compass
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

                XPLogger.CompassRootLog.InfoFormat("Sending heartbeat request [{0}] to Compass......", System.Text.Encoding.ASCII.GetString(hbReq));

                _CompassSocket.BeginSend(hbReq, 0, hbReq.Length, SocketFlags.None, new AsyncCallback(OnHeartBeatSent), null);
            }
            catch (SocketException ex)
            {
                XPLogger.CompassRootLog.ErrorFormat("A Socket Exception has occurred while sending a heartbeat request to Compass: {0}", ex.Message);
                XPLogger.CompassRootLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.CompassRootLog.ErrorFormat("An Exception [{0}] has occurred while sending a heartbeat request to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
        }

        /// <summary>
        /// gets heartbeat request based on Compass Online Specification Ver 2.10
        /// </summary>
        /// <returns></returns>
        private static byte[] GetHeartbeatRequest()
        {
            byte[] hbReq = new byte[20];

            //constant "MI" letters
            hbReq[0] = 77;
            hbReq[1] = 73;

            //constant "1" number
            hbReq[2] = 49;

            //sequence number bytes 3 - 10
            //i'm assuming compass wants the ascii string representation of the sequence number. my second assumption
            //would be that compass wants the byte array representation on the sequence number. i'm going with my first
            //assumption because the specs say they work with ascii codes and if i convert my seq number to a byte array
            //compass can get a byte that represents an extended character (n > 122) which they are not expecting and 
            //can't handle. so i'll convert my seq number to a string and pad it left with zeroes and copy it to my
            //heartbeat byte array.
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(_HeartbeatSequence.ToString().PadLeft(8, '0')), 0, hbReq, 3, 8);

            //current gmt time bytes 11 - 18
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(DateTime.UtcNow.ToString("ddHHmmss")), 0, hbReq, 11, 8);

            //carriage time EOF
            hbReq[19] = 13;

            return hbReq;
        }

        private static void SendHeartBeatResponse(string hbReq)
        {
            try
            {
                byte[] hbRes = new byte[20];

                //constant "HI" letters
                hbRes[0] = 72;
                hbRes[1] = 73;

                //constant "1" number
                hbRes[2] = 49;

                //sequence number bytes 3 - 10
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(hbReq.Substring(3, 8)), 0, hbRes, 3, 8);

                //current gmt time bytes 11 - 18
                Buffer.BlockCopy(Encoding.ASCII.GetBytes(DateTime.UtcNow.ToString("ddHHmmss")), 0, hbRes, 11, 8);

                //carriage time EOF
                hbRes[19] = 13;

                XPLogger.CompassRootLog.InfoFormat("Sending heartbeat response: {0}", System.Text.Encoding.ASCII.GetString(hbRes));

                _CompassSocket.BeginSend(hbRes, 0, hbRes.Length, SocketFlags.None, new AsyncCallback(OnHbResponseSent), null);
            }
            catch (SocketException ex)
            {
                XPLogger.CompassRootLog.ErrorFormat("A Socket Exception has occurred while sending a heartbeat response to Compass: {0}", ex.Message);
                XPLogger.CompassRootLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (Exception ex)
            {
                XPLogger.CompassRootLog.ErrorFormat("An Exception [{0}] has occurred while sending a heartbeat response to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassRootLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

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
        /// <param name="state">CompassSocketData object used to store data received from Compass</param>
        /// <returns>true if we have a complete response message</returns>
        private static bool SaveResponse(CompassSocketData state)
        {
            string response = "";

            try
            {
                //convert our byte array to ascii string
                response = System.Text.Encoding.ASCII.GetString(state.Data);

                XPLogger.CompassRootLog.InfoFormat("Response data received {0} bytes.", state.Data.Length);

                //according Compass Online Specification Ver. 2.10 all messages have a carriage return as 
                //sentinel to delineate EOF (hex - 0D). i'm going on to make this assumption, compass will 
                //never have a carriage return as an allowable character in their response. based on this
                //assumption, all i need to do is check if the last byte equals carriage return to determine
                //whether or not i have a complete message(s)
                if (state.Data[state.Data.Length - 1] != (char)13)
                {
                    //if last byte doesnt equal return carriage, then it means we don't have a full message.
                    //return a false and keep on reading from the socket
                    XPLogger.CompassRootLog.Info("Incomplete response data received.");

                    return false;
                }

                //split the responses by the carriage return so that we can handle each response individually
                string[] responses = response.Split((char)13);
                int responseLength = 0;

                foreach (string resp in responses)
                {
                    if (!string.IsNullOrEmpty(resp))
                    {
                        //got to take the sentinel character into account when removing from the data buffer
                        responseLength = resp.Length + 1;

                        if (resp.Substring(0, 2).Equals("MO"))
                        {
                            XPLogger.CompassRootLog.InfoFormat("Processing response data: {0}", resp);
                            XPLogger.CompassRootLog.Info("Heartbeat response received.");

                            _HeartbeatResponseRecv = true;
                        }
                        else if (resp.Substring(0, 2).Equals("HO"))
                        {
                            XPLogger.CompassRootLog.InfoFormat("Processing response data: {0}", resp);
                            XPLogger.CompassRootLog.Info("Heartbeat request received.");

                            //Compass initiated heartbeat request, need to reply withhb response
                            SendHeartBeatResponse(resp);
                        }
                        //PXP-11102 & PXP-11105 Modified By Asheesh
                        else if (resp.Substring(0, 4).Equals("T74V") && resp.Length >= 84)
                        {
                            //T74V response received, need to mask card number for logging security purposes
                            LogT74VResponse(resp);

                            //get merchant order number = trans id
                            string merchanNumber = resp.Substring(4, 22);

                            _TransProcessed++;

                            //signal that the response has been received
                            ResponseHandle rh;

                            lock (_ResponseCollection)
                            {
                                if (_ResponseCollection.TryGetValue(merchanNumber, out rh))
                                {
                                    rh.ResponseBytes = Encoding.ASCII.GetBytes(resp);
                                    rh.WaitHandle.Set();
                                }
                            }
                        }
                        else
                        {
                            //unknown response format received
                            XPLogger.CompassLog.Warn("Unknown response format received.");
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
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred while processing response(s) from Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                XPLogger.CompassLog.FatalFormat("Response Data: {0}", response);
            }

            return true;
        }

        public static byte[] SendCompassRequest(byte[] request, string orderNumber, long transactionId)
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
                //if the socket is disconnected do i just cache the request and tell the caller that their request timed out?
                XPLogger.CompassLog.FatalFormat("Unable to send request for transaction ID [{0}]: Disconnected from Compass Gateway.", transactionId);
                CommonUtility.Email.SendEmail(string.Format("{0} - COMPASS PROXY SERVER", Environment.MachineName), string.Format("Unable to send request for transaction ID [{0}]: Disconnected from Compass Gateway.", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                throw new CompassException("Unable to send request.", 11000);
            }

            //check for null parameters
            if (request == null)
            {
                throw new CompassValidationException("Request data unavailable.", 12008);
            }
            else if (orderNumber == null)
            {
                throw new CompassValidationException("Order number unavailable.", 12009);
            }

            try
            {
                //send request through the socket here
                XPLogger.CompassLog.Info("Sending P74V request to Compass......");

                System.Threading.ManualResetEvent waitHandle = new System.Threading.ManualResetEvent(false);

                lock (_ResponseCollection)
                {
                    _ResponseCollection.Add(orderNumber, new ResponseHandle(transactionId.ToString(), waitHandle));
                }

                LogP74VRequest(request);

                IAsyncResult res = _CompassSocket.BeginSend(request, 0, request.Length, SocketFlags.None, new AsyncCallback(OnDataSent), null);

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
                                XPLogger.CompassLog.FatalFormat("Unable to retrieve response from collection for transaction ID [{0}].", transactionId);
                                CommonUtility.Email.SendEmail(string.Format("{0} - COMPASS PROXY SERVER", Environment.MachineName), string.Format("Unable to retrieve response from collection for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                                throw new CompassException(string.Format("Unable to retrieve response for transaction ID [{0}].", transactionId), 11003);
                            }
                        }
                    }
                    else
                    {
                        //we timed out on the response
                        XPLogger.CompassLog.FatalFormat("Compass response timed out for transaction ID [{0}].", transactionId);
                        CommonUtility.Email.SendEmail(string.Format("{0} - COMPASS PROXY SERVER", Environment.MachineName), string.Format("Compass response timed out for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                        throw new CompassException(string.Format("Compass response timed out for transaction ID [{0}].", transactionId), 11002);
                    }
                }
                else
                {
                    //we timed out on the send
                    XPLogger.CompassLog.FatalFormat("Compass request timed out for transaction ID [{0}].", transactionId);
                    CommonUtility.Email.SendEmail(string.Format("{0} - COMPASS PROXY SERVER", Environment.MachineName), string.Format("Compass request timed out for transaction ID [{0}].", transactionId), Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    throw new CompassException(string.Format("Compass request timed out for transaction ID [{0}].", transactionId), 11001);
                }
            }
            catch (SocketException ex)
            {
                XPLogger.CompassLog.ErrorFormat("A Socket Exception has occurred while sending a P74V request to Compass: {0}", ex.Message);
                XPLogger.CompassLog.ErrorFormat("Socket Exception Error Code: {0}, Socket Error Code: {1}", ex.ErrorCode, ex.SocketErrorCode.GetHashCode());
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }
            catch (CompassException ex)
            {
                //we're catching and throwing only because we have a base exception below us. if we don't have a catch
                //for CompassException then it'll just fall down to the Exception catch and we don't want that because
                //we want to be able to notify the caller and have him handle the CompassException exception
                throw ex;
            }
            catch (Exception ex)
            {
                XPLogger.CompassLog.ErrorFormat("An Exception [{0}] has occurred while sending a P74V request to Compass: {1}", ex.GetType().Name, ex.Message);
                XPLogger.CompassLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                CloseConnection(true);
            }

            return response;
        }

        #region Logging Methods

        private static void LogP74VRequest(byte[] request)
        {
            try
            {
                XPLogger.CompassLog.InfoFormat("Request data {0} bytes", request.Length);

                string sRequest = System.Text.Encoding.ASCII.GetString(request);
                XPLogger.CompassLog.InfoFormat("Merchant Order Number: {0}", sRequest.Substring(4, 22));
                XPLogger.CompassLog.InfoFormat("Method of Payment: {0}", sRequest.Substring(26, 2));
                XPLogger.CompassLog.InfoFormat("Card Number: {0}", sRequest.Substring(28, 19).MaskCC());
                XPLogger.CompassLog.InfoFormat("Exp Date: {0}", sRequest.Substring(47, 4));
                XPLogger.CompassLog.InfoFormat("Division Number: {0}", sRequest.Substring(51, 10));
                XPLogger.CompassLog.InfoFormat("Amount: {0}", sRequest.Substring(61, 12));
                XPLogger.CompassLog.InfoFormat("Currency Code: {0}", sRequest.Substring(73, 3));
                XPLogger.CompassLog.InfoFormat("Transaction Type: {0}", sRequest[76]);
                XPLogger.CompassLog.InfoFormat("Action Code: {0}", sRequest.Substring(81, 2));

                if (request.Length > 84)
                {
                    int curIndex = 84;
                    string formatIndicator = "";
                    string data = "";

                    while (curIndex + 1 <= request.Length)
                    {
                        formatIndicator = sRequest.Substring(curIndex, 2);

                        switch (formatIndicator)
                        {
                            case "AB": //AVS record = 139 length

                                data = sRequest.Substring(curIndex, 139);
                                XPLogger.CompassLog.InfoFormat("AVS Address: {0}", data.Substring(47, 30));
                                XPLogger.CompassLog.InfoFormat("AVS Zip Code: {0}", data.Substring(129));
                                curIndex += 139;

                                break;

                            case "FR": //CVV record = 7 length, we can't log this because it's goes against PCI-Compliance

                                curIndex += 7;
                                break;

                            case "SM": //Soft Descriptor Record = 139 length

                                data = sRequest.Substring(curIndex, 139);
                                XPLogger.CompassLog.InfoFormat("Soft Descriptor Name: {0}", data.Substring(2, 38));
                                curIndex += 139;

                                break;

                            case "TP": //TP Record = 8 length, no need to log this because its pretty static

                                curIndex += 8;
                                break;

                            case "PA": //Prior Auth Record = 22 length, only gets called for voids

                                data = sRequest.Substring(curIndex, 22);
                                XPLogger.CompassLog.InfoFormat("PA Response Date: {0}", data.Substring(2, 6));
                                XPLogger.CompassLog.InfoFormat("PA Auth Code: {0}", data.Substring(8, 6));
                                curIndex += 22;

                                break;

                            case "SC": //SC Stored Credential Record = 5 Length
                                data = sRequest.Substring(curIndex, 5);
                                XPLogger.CompassLog.InfoFormat("SC Data: {0}", data);
                                curIndex += 5;
                                break;

                            case "OR": //PXP-11102 & PXP-11105 By Fady Massoud
                                data = sRequest.Substring(curIndex, 3);
                                XPLogger.CompassLog.InfoFormat("OR Data: {0}", data);
                                curIndex += 3;
                                break;
                            case "VO": //PXP-11102 & PXP-11105 By Fady Massoud
                                data = sRequest.Substring(curIndex, 17);
                                XPLogger.CompassLog.InfoFormat("OR Data Initial Id: {0}", data);
                                curIndex += 17;
                                break;
                            case "DO": //PXP-11102 & PXP-11105 By Fady Massoud
                                data = sRequest.Substring(curIndex, 29);
                                XPLogger.CompassLog.InfoFormat("OR Data Initial Id: {0}", data);
                                curIndex += 29;
                                break;
                            case "BN": //PXP-11102 & PXP-11105 By Fady Massoud
                                data = sRequest.Substring(curIndex, 18);
                                XPLogger.CompassLog.InfoFormat("OR Data Initial Id: {0}", data);
                                curIndex += 18;
                                break;
                            default:
                                //if we have an unhandled or unknown format then 
                                //we're going to break out of this loop. this prevents
                                //from being stuck in the classic infinite loop
                                XPLogger.CompassLog.WarnFormat("Unknown Format Indicator: {0}", formatIndicator);
                                return;
                        }
                    }
                }
            }
            catch
            {
                //suppress any exceptions here, we don't want an error on loggint to affect
                //transaction processing so it's ok for us to suppress it
            }
        }

        private static void LogT74VResponse(string sResponse)
        {
            try
            {
                XPLogger.CompassLog.InfoFormat("Response data {0} bytes", sResponse.Length);
                XPLogger.CompassLog.InfoFormat("Merchant Order Number: {0}", sResponse.Substring(4, 22));
                XPLogger.CompassLog.InfoFormat("Response Code: {0}", sResponse.Substring(26, 3));
                XPLogger.CompassLog.InfoFormat("Response Date: {0}", sResponse.Substring(29, 6));
                XPLogger.CompassLog.InfoFormat("Auth Code: {0}", sResponse.Substring(35, 6));
                XPLogger.CompassLog.InfoFormat("AVS Response Code: {0}", sResponse.Substring(41, 2));
                XPLogger.CompassLog.InfoFormat("CVV/CSV Response: {0}", sResponse[43]);
                XPLogger.CompassLog.InfoFormat("Card Number: {0}", sResponse.Substring(44, 19).MaskCC());
                XPLogger.CompassLog.InfoFormat("Exp Date: {0}", sResponse.Substring(63, 4));
                XPLogger.CompassLog.InfoFormat("Method of Payment: {0}", sResponse.Substring(67, 2));
                XPLogger.CompassLog.InfoFormat("Amount: {0}", sResponse.Substring(72, 12));
                XPLogger.CompassLog.Info("T74V response received.");
            }
            catch
            {
                //suppress exception because we're only in here for logging purposes
                //logging should not affect transaction processing ever
            }
        }

        private static string MaskCC(this string cardNumber)
        {
            string maskedCC = "";

            try
            {
                maskedCC = cardNumber.Trim();
                maskedCC = maskedCC.Substring(maskedCC.Length - 5).PadLeft(maskedCC.Length, '*');
            }
            catch
            {
                //suppress exception because we're only calling this method for logging purposes
                //and don't want it to trip up the transaction if an error occurs in here
            }

            return maskedCC;
        }

        #endregion

        #region Diagnostic and Reporting

        public static string GetStatistics()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("{");
            sb.AppendFormat(@"""startTime"": ""{0}"",", _StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendFormat(@"""connectionState"": ""{0}"",", _ConnectionState.ToString());
            sb.AppendFormat(@"""ipAddress"": ""{0}"",", _IPAddress);
            sb.AppendFormat(@"""port"": {0},", _Port);
            sb.AppendFormat(@"""transactionsProcessed"": {0},", _TransProcessed);

            sb.Append(@"""transactionsQueued"": [");

            List<long> transIds = new List<long>();

            foreach (string transId in _ResponseCollection.Keys)
            {
                transIds.Add(long.Parse(transId));
            }

            sb.Append(string.Join(",", transIds));
            sb.Append("]");

            sb.Append("}");

            return sb.ToString();
        }

        public static byte[] GetTransaction(string orderNumber)
        {
            ResponseHandle rh;

            if (_ResponseCollection.TryGetValue(orderNumber, out rh))
            {
                return rh.ResponseBytes;
            }

            return new byte[0];
        }

        #endregion
    }
}
