using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Lifetime;
using PaymentXP.BusinessObjects.FDR;

namespace PaymentXP.BusinessObjects.Nashville
{
    public enum NashvilleResponseStatus
    {
        NotInitialized = 0,
        NashvilleReceiveTimeout = 1,
        NashvilleSendTimeout = 2,
        RequestFailed = 3,
        Success = 4,
        DuplicateTrans = 5,
        GatewayDisconnected = 6,
        TransDoesNotExist = 7,
    }


    public interface INashvilleResponse
    {
        byte[] Response
        {
            get;
        }

        NashvilleResponseStatus Status
        {
            get;
        }

        int ResendCount
        {
            get;
        }
    }

    public class RemServerObject : MarshalByRefObject
    {
        private static Dictionary<long, byte[]> m_response_col;
        private static Timer heartBeat;
        private static NashvilleSocket socket = null;

        private static Dictionary<string, ResponseHandle> _ResponseCollection = new Dictionary<string, ResponseHandle>();
        private static Dictionary<string, ResponseHandle> _ReversalResponseCollection = new Dictionary<string, ResponseHandle>();
        private static ClientState _ConnectionState = ClientState.NOT_INITIALIZED;
        private static int _ResponseTimeout = 5000;
        private static int _TryToGetSocket = 1;

        private static string filePath = Util.GetConfigFilePath("NashvilleConfig");

        //code changes by Chandra for PXP-8872 Write request response payloads for FDR Nashville to log file  
        private long _transid = 0;
        
        public RemServerObject()
        {
            try
            {
                // Fady Massoud 12/06/2017
                // PXP-2979 TLS 1.2 PaymentXP
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception exc)
            {

            }
        }


        static RemServerObject()
        {
            try
            {

                NashvilleLogger.LogEvent("Nashville RemServerObject static Constructor Initialized!");

                m_response_col = new Dictionary<long, byte[]>();

                // Fady Massoud 12/06/2017
                // PXP-2979 TLS 1.2 PaymentXP
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception exc)
            {

            }
        }


        private static void InitConnection()
        {
            try
            {
                NashvilleLogger.LogEvent("Initializing Nashville socket connection......");

                RemServerObject._ConnectionState = ClientState.INITIALIZING;

                socket = SocketManager.GetInstance().GetSocket();

                if (socket.Connected)
                {
                    RemServerObject._ConnectionState = ClientState.CONNECTED;
                }

                //DM-1371
                NashvilleLogger.LogEvent("Timeout Reversal Flag Enabled: " + Constants.TOR_ENABLED.ToString());
                int tempTimeToWait = int.Parse(Util.GetConfigValue(filePath, "TimeToWait"));
                int tempTryToGetSocket = int.Parse(Util.GetConfigValue(filePath, "TryToGetSocket"));

                if (Constants.TOR_ENABLED)
                {
                    if (string.IsNullOrEmpty(Util.GetConfigValue(filePath, "TimeToWaitTor")))
                        NashvilleLogger.LogEvent("(Reversal) TOR is enabled but TimeToWaitTor is empty");
                    else
                        tempTimeToWait = int.Parse(Util.GetConfigValue(filePath, "TimeToWaitTor"));

                    if (string.IsNullOrEmpty(Util.GetConfigValue(filePath, "TryToGetSocketTor")))
                        NashvilleLogger.LogEvent("(Reversal) TOR is enabled but TryToGetSocketTor is empty");
                    else
                        tempTryToGetSocket = int.Parse(Util.GetConfigValue(filePath, "TryToGetSocketTor"));
                }

                RemServerObject._ResponseTimeout = tempTimeToWait;
                RemServerObject._TryToGetSocket = tempTryToGetSocket;

                int heartBeatTimeOut = int.Parse(Util.GetConfigValue(filePath, "heartBeatTimeOut")); // 10
                heartBeat = new Timer(new TimerCallback(TimerHeartBeat), null, 1000 * heartBeatTimeOut, 1000 * heartBeatTimeOut);
            }
            catch (Exception exc)
            {
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                SocketManager.GetInstance().CloseSocket();

                string error = "RemServerObject.RemServerObject -> " + exc.Message + " - " + exc.StackTrace;
                NashvilleLogger.LogEvent(error);

                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }



        private static void TimerHeartBeat(object state)
        {
            try
            {
                NashvilleLogger.LogEvent("TimerHB");
                socket = SocketManager.GetInstance().GetSocket();

                if (socket.Connected)
                {
                    ThreadPool.QueueUserWorkItem(new WaitCallback(SendHeartBeat), null);
                }
            }
            catch (Exception exc)
            {
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                SocketManager.GetInstance().CloseSocket();

                string error = "RemServerObject.TimerHeartBeat -> " + exc.Message + " - " + exc.StackTrace;
                NashvilleLogger.LogEvent(error);

                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }

        private static void SendHeartBeat(object state)
        {
            try
            {
                NashvilleLogger.LogEvent("Before HB");

                byte[] byData = new byte[2];
                byData[0] = 0;
                byData[1] = 0;

                if (socket.Connected)
                {
                    int x = socket.Send(byData);
                    NashvilleLogger.LogEvent("After HB x = " + x);
                }

            }
            catch (SocketException exc)
            {
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                SocketManager.GetInstance().CloseSocket();

                string error = "RemServerObject.SendHeartBeat -> " + exc.Message + " - " + exc.StackTrace;
                NashvilleLogger.LogEvent(error);

                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }

        private static void SendCallback(IAsyncResult asyn)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket client = (Socket)asyn.AsyncState;

                // Complete sending the data to the remote device.
                int bytesSent = client.EndSend(asyn);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }


        /// <summary>
        /// GetResponse doesn't do anything and is completely useless but we can't remove it or
        /// else we'll break backwards compatility with the middle-tier Remote Server Object and
        /// an exception will get thrown that will fail transaction processing
        /// </summary>
        /// <returns></returns>
        public byte[] GetResponse()
        {
            return null;
        }

        /// <summary>
        /// GetResponse must be called after SendRequest and will return the response bytes
        /// received from Nashville
        /// </summary>
        /// <param name="transid">the internal Meritus Transaction ID used to get the respone from the response collection</param>
        /// <returns>byte[]: response</returns>
        public byte[] GetResponse(long transid)
        {
            byte[] presponse = null;

            if (transid == 0)
                return presponse;
            
            int wait = Int32.Parse(Util.GetConfigValue(filePath, "TimeToWait"));

            //DM-1371
            if (Constants.TOR_ENABLED)
            {
                if (string.IsNullOrEmpty(Util.GetConfigValue(filePath, "TimeToWaitTor")))
                    NashvilleLogger.LogEvent("(Reversal) TOR is enabled but TimeToWaitTor is empty");
                else
                    wait = int.Parse(Util.GetConfigValue(filePath, "TimeToWaitTor"));
                
            }            

            NashvilleLogger.LogEvent("Begin Collections GetResponse() TransID: " + transid.ToString());

            transid = this.GetTransID(transid.ToString());

            //sleep for 4 minutes to simulate timeout
            //Thread.Sleep(240000);

            DateTime max = DateTime.Now.AddMilliseconds(wait);

            NashvilleLogger.LogEvent("Before Loop Collections GetResponse() TransID: " + transid.ToString() + "; Collection Count: " + m_response_col.Count);

            bool found = false;

            while (DateTime.Now <= max)
            {
                if (m_response_col.TryGetValue(transid, out presponse))
                {
                    NashvilleLogger.LogEvent("Collections GetResponse() TransID: " + transid.ToString() + " removed!");

                    lock (m_response_col)
                    {
                        m_response_col.Remove(transid);
                    }

                    found = true;
                    break;
                }

                //System.Threading.Thread.Sleep(250);
            }

            if (found)
                NashvilleLogger.LogEvent("Collections GetResponse() TransID: " + transid.ToString() + " found!");
            else
                NashvilleLogger.LogEvent("Collections GetResponse() TransID: " + transid.ToString() + " not found!");

            NashvilleLogger.LogEvent("After Loop Collections GetResponse() TransID: " + transid.ToString() + "; Collection Count: " + m_response_col.Count);
            NashvilleLogger.LogEvent("GetResponse(): Response Handle Collection Count: " + RemServerObject._ResponseCollection.Count);

            try
            {
                if (m_response_col.Count == 10)
                {
                    foreach (KeyValuePair<long, byte[]> kvp in m_response_col)
                    {
                        int length = 0;
                        string responsed = string.Empty;

                        if (kvp.Value != null && kvp.Value.Length > 0)
                        {
                            length = kvp.Value.Length;

                            for (int i = 0; i < length; i++)
                            {
                                responsed += System.Convert.ToString(kvp.Value[i]) + ",";

                                if (i == 10)
                                    break;
                            }
                        }

                        NashvilleLogger.LogEvent("Collections Response TransID: " + kvp.Key + " - length=" + length + " - sample data: " + responsed);
                    }
                }
            }
            catch (Exception exc)
            {
                string error = "RemServerObject.GetResponse -> Collections Response TransID: Could not retrieve byte[] values. " + exc.Message + " - " + exc.StackTrace;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                presponse = null;
            }

            return presponse;
        }

        /// <summary>
        /// SendRequest will send the transaction request to Nashville and return a true
        /// to indicate the request was successfully sent. This method has to be followed 
        /// up immediately with a GetResponse call or else we'll start leaking memory.
        /// SendRequest will be deprecated, use SendRecvTransaction instead
        /// </summary>
        /// <param name="transID">the internal Meritus Transaction ID</param>
        /// <param name="cTransRequest">the request bytes</param>
        /// <param name="length">length of cTransRequest</param>
        /// <returns>bool: true if req was successfully sent</returns>
        public bool SendRequest(long transID, byte[] cTransRequest, int length)
        {
            NashvilleLogger.LogEvent("Remoting: SendRequest() was called [length=" + length.ToString() + "] transid=" + transID.ToString());

            if (RemServerObject._ConnectionState == ClientState.NOT_INITIALIZED)
            {
                //need to initial connection before proceeding. this code should
                //only be called on the first request made to this static class
                RemServerObject.InitConnection();
            }

            bool bReturn = true;

            try
            {
                for (int i = 0; i < RemServerObject._TryToGetSocket; ++i)
                {
                    socket = SocketManager.GetInstance().GetSocket();

                    if (SocketManager.GetInstance().GetSocket().Connected)
                    {
                        NashvilleLogger.LogEvent("Remoting: SendRequest() socket connected to " + socket.ID + "; [length=" + length.ToString() + "] transid=" + transID.ToString());

                        //socket.Send(cTransRequest, 0, length, SocketFlags.None);
                        // Begin sending the data to the remote device.
                        socket.BeginSend(cTransRequest, 0, cTransRequest.Length, 0, new AsyncCallback(SendCallback), socket);

                        this.WaitForData();

                        break;
                    }
                    else
                    {
                        bReturn = false;

                        SocketManager.GetInstance().CloseSocket();

                        string error = "RemServerObject.SendRequest -> Socket Not Connected";
                        NashvilleLogger.LogEvent(error);
                        NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    }
                }
            }
            catch (Exception exc)
            {
                bReturn = false;

                string error = "RemServerObject.SendRequest -> Socket Status: " + exc.Message + " - " + exc.StackTrace;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                NashvilleLogger.LogEvent("Remoting: Response Collection Count: " + m_response_col.Count);
            }

            return bReturn;
        }

        /// <summary>
        /// SendRecvTransaction will replace the SendRequest method. Instead or returning
        /// a bool, the method will return the response received from Nashville. This method
        /// is preferable because the consumer only needs to call one method to send and 
        /// receive req/resp. The legacy method requires a call to SendRequest and
        /// GetResponse to send and receive req/resp.
        /// </summary>
        /// <param name="transId">the internal Meritus Transaction ID</param>
        /// <param name="request">the request bytes</param>
        /// <returns>byte[]: response</returns>
        public byte[] SendRecvTransaction(long transId, byte[] request)
        {
            NashvilleLogger.LogEvent("Remoting: SendRecvTransaction() was called [length=" + request.Length + "] transid=" + transId);

            byte[] response = null;

            if (RemServerObject._ConnectionState == ClientState.NOT_INITIALIZED)
            {
                RemServerObject.InitConnection();
            }

            try
            {
                for (int i = 0; i < RemServerObject._TryToGetSocket; ++i)
                {
                    socket = SocketManager.GetInstance().GetSocket();

                    if (SocketManager.GetInstance().GetSocket().Connected)
                    {
                        NashvilleLogger.LogEvent("Remoting: SendRecvTransaction() socket connected to " + socket.ID + "; [length=" + request.Length + "] transid=" + transId);

                        string traceNumber = this.GetTransID(transId);

                        ManualResetEvent waitHandle = new ManualResetEvent(false);

                        //just to be safe, make sure the trace number doesn't exist in out collection
                        if (!RemServerObject._ResponseCollection.ContainsKey(traceNumber))
                        {
                            lock (RemServerObject._ResponseCollection)
                            {
                                RemServerObject._ResponseCollection.Add(traceNumber, new ResponseHandle(traceNumber, waitHandle));

                                NashvilleLogger.LogEvent(string.Format("Transaction ID [{0}] added to Response Handle Collection, Count: {1}", transId, RemServerObject._ResponseCollection.Count));
                            }

                            IAsyncResult res = socket.BeginSend(request, 0, request.Length, 0, new AsyncCallback(SendCallback), socket);

                            if (res.AsyncWaitHandle.WaitOne(RemServerObject._ResponseTimeout))
                            {
                                //read the response from nashville
                                this.WaitForData();

                                //wait for the read to complete
                                if (waitHandle.WaitOne(RemServerObject._ResponseTimeout))
                                {
                                    ResponseHandle rh;

                                    //get the byte response and remove the order number from the cache
                                    if (_ResponseCollection.TryGetValue(traceNumber, out rh))
                                    {
                                        response = rh.ResponseBytes;
                                        NashvilleLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): get the byte response and remove the order number from the cache for transaction ID [{0}] ***.", transId));

                                        lock (RemServerObject._ResponseCollection)
                                        {
                                            RemServerObject._ResponseCollection.Remove(traceNumber);
                                        }
                                    }
                                    else
                                    {
                                        //we got issues if we're in here
                                        NashvilleLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Unable to retrieve response from collection for transaction ID [{0}].", transId));
                                    }
                                }
                                else
                                {
                                    //read timed out!
                                    NashvilleLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Response timed out for transaction ID [{0}].", transId));
                                }
                            }
                            else
                            {
                                //send timed out!
                                NashvilleLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Request timed out for transaction ID [{0}].", transId));
                            }
                        }
                        else
                        {
                            //transaction id already exists!
                            NashvilleLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Transaction ID [{0}] already exist in the Response Handle collection.", transId));
                        }

                        break;
                    }
                    else
                    {
                        RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                        SocketManager.GetInstance().CloseSocket();

                        string error = "RemServerObject.SendRecvTransaction -> Socket Not Connected";
                        NashvilleLogger.LogEvent(error);
                        NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    }
                }
            }
            catch (Exception exc)
            {
                string error = "RemServerObject.SendRecvTransaction -> Socket Status: " + exc.Message + " - " + exc.StackTrace;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                NashvilleLogger.LogEvent("Remoting: Legacy Response Collection Count: " + RemServerObject.m_response_col.Count);
                NashvilleLogger.LogEvent("Remoting: Response Handle Collection Count: " + RemServerObject._ResponseCollection.Count);
            }

            return response;
        }

        public INashvilleResponse SendRecvTransactionStatus(long transId, byte[] request)
        {
            NashvilleLogger.LogEvent(string.Format("TransID [{0}]: Remoting - SendRecvTransactionStatus was called [length={1}]", transId, request.Length));
            _transid = transId;

            NashvilleResponse nResp = new NashvilleResponse();

            if (RemServerObject._ConnectionState == ClientState.NOT_INITIALIZED)
            {
                NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + transId + " before call to remServerObject.InitConnection()");
                RemServerObject.InitConnection();
                NashvilleLogger.LogEvent("NashvilleServerObject.cs -> " + transId + " after call to remServerObject.InitConnection()");

                NashvilleLogger.LogEvent(string.Format("TransID [{0}]: Remoting - Connection State: {1}", transId, RemServerObject._ConnectionState));
            }

            try
            {
                if (RemServerObject._ConnectionState == ClientState.CONNECTED)
                {
                    for (int i = 0; i < RemServerObject._TryToGetSocket; ++i)
                    {
                        NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " before call to SocketManager.GetInstance().GetSocket()");
                        socket = SocketManager.GetInstance().GetSocket();
                        NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " after call to SocketManager.GetInstance().GetSocket()");

                        if (SocketManager.GetInstance().GetSocket().Connected)
                        {
                            NashvilleLogger.LogEvent(string.Format("TransID [{0}]: Remoting - SendRecvTransactionStatus socket connected to {1}; [length={2}]", transId, socket.ID, request.Length));

                            string traceNumber = this.GetTransID(transId);

                            ManualResetEvent waitHandle = new ManualResetEvent(false);

                            //just to be safe, make sure the trace number doesn't exist in out collection
                            if (!RemServerObject._ResponseCollection.ContainsKey(traceNumber))
                            {
                                lock (RemServerObject._ResponseCollection)
                                {
                                    RemServerObject._ResponseCollection.Add(traceNumber, new ResponseHandle(traceNumber, waitHandle));

                                    NashvilleLogger.LogEvent(string.Format("TransID [{0}]: Transaction added to Response Handle Collection, Count: {1}", transId, RemServerObject._ResponseCollection.Count));
                                }
                                NashvilleLogger.LogEvent(string.Format("TransID [{0}]: Transaction Sending over socket", transId));

                                IAsyncResult res = socket.BeginSend(request, 0, request.Length, 0, new AsyncCallback(SendCallback), socket);
                                NashvilleLogger.LogEvent(string.Format("TransID [{0}]: Transaction sent over socket and moving to AsyncWaitHandle", transId));

                                if (res.AsyncWaitHandle.WaitOne(RemServerObject._ResponseTimeout))
                                {
                                    NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " before call to WaitForData()");
                                    //read the response from nashville
                                    this.WaitForData();
                                    NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " after call to WaitForData()");

                                    //wait for the read to complete
                                    if (waitHandle.WaitOne(RemServerObject._ResponseTimeout))
                                    {
                                        ResponseHandle rh;

                                        //get the byte response and remove the order number from the cache
                                        if (_ResponseCollection.TryGetValue(traceNumber, out rh))
                                        {
                                            NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " before getting the byte response");
                                            nResp.Response = rh.ResponseBytes;
                                            nResp.Status = NashvilleResponseStatus.Success;
                                            NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " after getting the byte response");

                                            lock (RemServerObject._ResponseCollection)
                                            {
                                                NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " before removing the order number from the cache");
                                                RemServerObject._ResponseCollection.Remove(traceNumber);
                                                NashvilleLogger.LogEvent("remServerObject.cs -> " + transId + " after removing the order number from the cache");
                                            }
                                        }
                                        else
                                        {
                                            //we got issues if we're in here
                                            NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Unable to retrieve response from collection for transaction.", transId));
                                        }
                                    }
                                    else
                                    {
                                        //read timed out!
                                        NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Response timed out for transaction.", transId));

                                        nResp.Status = NashvilleResponseStatus.NashvilleReceiveTimeout;
                                    }
                                }
                                else
                                {
                                    //send timed out!
                                    NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Request timed out for transaction.", transId));

                                    nResp.Status = NashvilleResponseStatus.NashvilleSendTimeout;
                                }
                            }
                            else
                            {
                                //transaction id already exists!
                                NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Transaction already exist in the Response Handle collection.", transId));

                                nResp.Status = NashvilleResponseStatus.DuplicateTrans;
                            }

                            break;
                        }
                        else
                        {
                            RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                            SocketManager.GetInstance().CloseSocket();

                            nResp.Status = NashvilleResponseStatus.GatewayDisconnected;

                            string error = string.Format("TransID [{0}] RemServerObject.SendRecvTransactionStatus -> Socket Not Connected", transId);
                            NashvilleLogger.LogEvent(error);
                            NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                        }
                    }
                }
                else
                {
                    nResp.Status = NashvilleResponseStatus.GatewayDisconnected;
                }
            }
            catch (Exception exc)
            {
                nResp.Status = NashvilleResponseStatus.RequestFailed;

                string error = string.Format("TransID [{0}]: RemServerObject.SendRecvTransactionStatus -> {1} - {2}", transId, exc.Message, exc.StackTrace);
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                NashvilleLogger.LogEvent("Remoting: Legacy Response Collection Count: " + RemServerObject.m_response_col.Count);
                NashvilleLogger.LogEvent("Remoting: Response Handle Collection Count: " + RemServerObject._ResponseCollection.Count);
            }

            return nResp;
        }

        public INashvilleResponse RetrieveNashvilleResponse(long transId, int resendCount)
        {
            NashvilleResponse nResp = new NashvilleResponse();

            try
            {
                string traceNumber = this.GetTransID(transId);

                ResponseHandle rh;

                NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.RetrieveNashvilleResponse - Retrieving transaction response on attempt {1}......", transId, resendCount));

                //get the byte response and remove the order number from the cache
                if (_ResponseCollection.TryGetValue(traceNumber, out rh))
                {
                    if (nResp.Response != null || rh.WaitHandle.WaitOne(RemServerObject._ResponseTimeout))
                    {
                        nResp.Response = rh.ResponseBytes;
                        nResp.Status = NashvilleResponseStatus.Success;

                        lock (RemServerObject._ResponseCollection)
                        {
                            RemServerObject._ResponseCollection.Remove(traceNumber);
                        }

                        NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.RetrieveNashvilleResponse - Response for transaction retrieved.", transId));
                    }
                    else
                    {
                        NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.RetrieveNashvilleResponse - Still waiting for Nashville response for transaction.", transId));
                        nResp.Status = NashvilleResponseStatus.NashvilleReceiveTimeout;
                    }
                }
                else
                {
                    NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.RetrieveNashvilleResponse - Transaction does not exist in collection.", transId));
                    nResp.Status = NashvilleResponseStatus.TransDoesNotExist;
                }
            }
            catch (Exception exc)
            {
                NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.RetrieveNashvilleResponse -> Error Message/Stack Trace: {1} - {2}", transId, exc.Message, exc.StackTrace));

                nResp.Status = NashvilleResponseStatus.RequestFailed;
            }
            NashvilleLogger.LogEvent(string.Format("TransID [{0}]: RemServerObject.RetrieveNashvilleResponse - RetrieveNashvilleResponse Completed ***.", transId));

            return nResp;
        }        

        private long GetTransID(string transid)
        {
            string bufTransID = transid;

            if ((transid.Length) < 6)
                bufTransID = transid.PadLeft(6, '0');
            else
                if (transid.Length > 6)
                    bufTransID = transid.Substring(transid.Length - 6, 6);
                else
                    bufTransID = transid;

            return long.Parse(bufTransID);
        }

        private string GetTransID(long transid)
        {
            string bufTransID = transid.ToString();

            if ((bufTransID.Length) < 6)
            {
                bufTransID = bufTransID.PadLeft(6, '0');
            }
            else if (bufTransID.Length > 6)
            {
                bufTransID = bufTransID.Substring(bufTransID.Length - 6, 6);
            }

            return bufTransID;
        }

        private bool SaveResponseReceived(FDRStateObject obj)
        {
            try
            {
                //code changes by Chandra for PXP-8872 Write request response payloads for FDR Nashville to log file                
                NashvilleLogger.LogEvent(string.Format("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: TransID: {0}", _transid));

                NashvilleLogger.LogEvent(string.Format("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Response Data: {0}", obj.DataToHexString()));
                NashvilleLogger.LogEvent(string.Format("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Data Length - {0} bytes.", obj.Data.Length));

                //we at least need 6 bytes (4 byte header + 2 byte length) to proceed
                if (obj.Data.Length < 6)
                {
                    NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, response packet less than 6 bytes.");
                    return false;
                }

                //copy the data array into a temp array so that we can remove bytes from
                //the data array as we loop through the responses
                byte[] temp = new byte[obj.Data.Length];
                Buffer.BlockCopy(obj.Data, 0, temp, 0, obj.Data.Length);

                for (int i = 0; i < temp.Length; )
                {
                    //check to see if we can read the first 6 bytes (4 byte header + 2 byte length)
                    if (i + 6 >= temp.Length)
                    {
                        //if we're in here this means we have incomplete data so we'll 
                        //return a false to indicate we need to keep on reading from the socket
                        NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, current response packet less than 6 bytes.");

                        return false;
                    }

                    byte hdr0 = temp[i];
                    byte hdr1 = temp[i + 1];
                    byte hdr2 = temp[i + 2];
                    byte hdr3 = temp[i + 3];

                    //we're going on the assumption that the first 4 bytes container the header or else we have bad data
                    if (Convert.ToInt32(hdr0) == 2 && Convert.ToInt32(hdr1) == 70 && Convert.ToInt32(hdr2) == 68 && Convert.ToInt32(hdr3) == 2)
                    {
                        //header data is good, now let's get the length of the response data
                        byte lgt0 = temp[i + 4];
                        byte lgt1 = temp[i + 5];

                        //length of the transaction data
                        int transLength = (Convert.ToInt32(lgt0) * 256) + (Convert.ToInt32(lgt1));

                        //total length of current complete response packet
                        int totalCurrentPacketLength = 4 + 2 + transLength + 4;

                        //check to see if we have a complete response packet
                        if (i + totalCurrentPacketLength > temp.Length)
                        {
                            //if we're in here it means we don't have the total current packet length
                            //in the temp array. this means we need to re-read data.
                            NashvilleLogger.LogEvent(string.Format("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, Total Data Length: {0}, Current Index: {1}, Current Packet Length: {2}", temp.Length, i, totalCurrentPacketLength));

                            return false;
                        }

                        byte[] buffer = new byte[totalCurrentPacketLength];

                        //should the offset be at the header or the start of the transaction data?
                        //for now I'm going to assume the offset will be at the start of the header
                        Buffer.BlockCopy(temp, i, buffer, 0, totalCurrentPacketLength);
                        //Buffer.BlockCopy(temp, i, buffer, 0, transLength);

                        BaseNashvilleServerObject nashville = BaseNashvilleServerObject.GetVersionOrDefault();
                        nashville.TransactionResponse = buffer;
                        nashville.setTransactionMsgResponse('D');

                        //version 2.0 collection: the new collection uses a thread wait handle to signal the response was received
                        ResponseHandle rh;

                        //if it exists in v2 response collection then the requestor must be using the v2 implementation
                        //of the remote server object
                        if (RemServerObject._ResponseCollection.TryGetValue(nashville.ResponseSystemTraceAudit, out rh))
                        {
                            rh.ResponseBytes = buffer;
                            rh.WaitHandle.Set();
                        }
                        else
                        {
                            //version 1.0 collection: we're keeping this code to maintain backwards compatibility
                            if (m_response_col.ContainsKey(long.Parse(nashville.ResponseSystemTraceAudit)))
                            {
                                NashvilleLogger.LogEvent("SaveResponseReceived() - if response TransID=" + nashville.ResponseSystemTraceAudit + " already exists!");
                            }
                            else
                            {
                                NashvilleLogger.LogEvent("SaveResponseReceived() - if response TransID=" + nashville.ResponseSystemTraceAudit + " added.");
                                lock (m_response_col)
                                {
                                    m_response_col.Add(long.Parse(nashville.ResponseSystemTraceAudit), buffer);
                                }
                            }
                        }

                        i += totalCurrentPacketLength;

                        //remove data
                        obj.RemoveData(totalCurrentPacketLength);
                    }
                    else
                    {
                        NashvilleLogger.LogEvent(string.Format("PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, incorrect header data.", obj.Data.Length));

                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = "RemServerObject.SaveResponseReceived() -> " + ex.Message + " - " + ex.StackTrace;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

            return true;
        }

        private void WaitForData()
        {
            FDRStateObject state = new FDRStateObject(socket.ReceiveBufferSize);

            // Begin receiving the data from the remote device.
            socket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
        }

        private void OnDataReceived(IAsyncResult asyn)
        {
            FDRStateObject state = asyn.AsyncState as FDRStateObject;

            // Read data from the remote device.
            int bytesRead = socket.EndReceive(asyn);

            NashvilleLogger.LogEvent(string.Format("PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: {0} bytes received.", bytesRead));

            if (bytesRead > 0)
            {
                // There might be more data, so store the data received so far.
                state.AppendData(bytesRead);

                //save the response if possible
                if (this.SaveResponseReceived(state))
                {
                    //POTENTIAL BUG ALERT!
                    //there is a potential bug here that could arise. there may be a scenario where 
                    //we do have a complete packet but there may be more data to read. this can happen
                    //coincedently or in the case where we've reached are limit on the receive buffer
                    //which is set to 8192 by default. we can fix this potential bug if there is some
                    //sort of flag or sentinel at the end of the byte array that indicates no more
                    //reads are required.
                    NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Response packet complete.");
                }
                else
                {
                    NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Response packet incomplete, re-reading response...... ");

                    // more data coming
                    socket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
                    NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Response packet incomplete, re-reading response completed.***");
                }
            }
            else
            {
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Socket DISCONNECTED!");
            }
            NashvilleLogger.LogEvent("PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: completed.***");
        }

        #region Reversal Transaction
        public INashvilleResponse SendReversalTransaction(long transId, byte[] request)
        {
            NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: Remoting - SendRecvTransactionStatus was called [length={1}]", transId, request.Length));
            _transid = transId;

            NashvilleResponse nResp = new NashvilleResponse();

            if (RemServerObject._ConnectionState == ClientState.NOT_INITIALIZED)
            {
                NashvilleLogger.LogEvent("(Reversal) -> " + transId + " before call to remServerObject.InitConnection()");
                RemServerObject.InitConnection();
                NashvilleLogger.LogEvent("(Reversal) -> " + transId + " after call to remServerObject.InitConnection()");

                NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: Remoting - Connection State: {1}", transId, RemServerObject._ConnectionState));
            }

            try
            {
                if (RemServerObject._ConnectionState == ClientState.CONNECTED)
                {
                    for (int i = 0; i < RemServerObject._TryToGetSocket; ++i)
                    {
                        NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " before call to SocketManager.GetInstance().GetSocket()");
                        socket = SocketManager.GetInstance().GetSocket();
                        NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " after call to SocketManager.GetInstance().GetSocket()");

                        if (SocketManager.GetInstance().GetSocket().Connected)
                        {
                            NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: Remoting - SendRecvTransactionStatus socket connected to {1}; [length={2}]", transId, socket.ID, request.Length));

                            string traceNumber = this.GetTransID(transId);

                            //To be safe, make sure the trace number doesn't exist in reversal out collection
                            if (RemServerObject._ReversalResponseCollection.ContainsKey(traceNumber))
                            {
                                //Forget previous reversal response and just wait for new request/response
                                lock (RemServerObject._ReversalResponseCollection)
                                {
                                    NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " before removing the order number from the cache");
                                    RemServerObject._ReversalResponseCollection.Remove(traceNumber);
                                    NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " after removing the order number from the cache");
                                }
                            }

                            ManualResetEvent waitHandle = new ManualResetEvent(false);
                            lock (RemServerObject._ReversalResponseCollection)
                            {
                                RemServerObject._ReversalResponseCollection.Add(traceNumber, new ResponseHandle(traceNumber, waitHandle));
                                NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: Transaction added to Reversal Response Handle Collection, Count: {1}", transId, RemServerObject._ReversalResponseCollection.Count));
                            }

                            NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: Transaction Sending over socket", transId));
                            IAsyncResult res = socket.BeginSend(request, 0, request.Length, 0, new AsyncCallback(SendCallback), socket);
                            NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: Transaction sent over socket and moving to AsyncWaitHandle", transId));

                            if (res.AsyncWaitHandle.WaitOne(RemServerObject._ResponseTimeout))
                            {
                                NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " before call to WaitForData()");
                                //read the response from nashville
                                this.WaitForReversalData();
                                NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " after call to WaitForData()");

                                //wait for the read to complete
                                if (waitHandle.WaitOne(RemServerObject._ResponseTimeout))
                                {
                                    ResponseHandle rh;

                                    //get the byte response and remove the order number from the cache
                                    if (_ReversalResponseCollection.TryGetValue(traceNumber, out rh))
                                    {
                                        NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " before getting the byte response");
                                        nResp.Response = rh.ResponseBytes;
                                        nResp.Status = NashvilleResponseStatus.Success;
                                        NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " after getting the byte response");

                                        lock (RemServerObject._ReversalResponseCollection)
                                        {
                                            NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " before removing the order number from the cache");
                                            RemServerObject._ReversalResponseCollection.Remove(traceNumber);
                                            NashvilleLogger.LogEvent("(Reversal) remServerObject.cs -> " + transId + " after removing the order number from the cache");
                                        }
                                    }
                                    else
                                    {
                                        //we got issues if we're in here
                                        NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Unable to retrieve response from collection for transaction.", transId));
                                    }
                                }
                                else
                                {
                                    //read timed out!
                                    NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Response timed out for transaction.", transId));

                                    nResp.Status = NashvilleResponseStatus.NashvilleReceiveTimeout;
                                }
                            }
                            else
                            {
                                //send timed out!
                                NashvilleLogger.LogEvent(string.Format("(Reversal) TransID [{0}]: RemServerObject.SendRecvTransactionStatus - Request timed out for transaction.", transId));

                                nResp.Status = NashvilleResponseStatus.NashvilleSendTimeout;
                            }


                            break;
                        }
                        else
                        {
                            RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                            SocketManager.GetInstance().CloseSocket();

                            nResp.Status = NashvilleResponseStatus.GatewayDisconnected;

                            string error = string.Format("(Reversal) TransID [{0}] RemServerObject.SendRecvTransactionStatus -> Socket Not Connected", transId);
                            NashvilleLogger.LogEvent(error);
                        }
                    }
                }
                else
                {
                    nResp.Status = NashvilleResponseStatus.GatewayDisconnected;
                }
            }
            catch (Exception exc)
            {
                nResp.Status = NashvilleResponseStatus.RequestFailed;

                string error = string.Format("(Reversal) TransID [{0}]: RemServerObject.SendRecvTransactionStatus -> {1} - {2}", transId, exc.Message, exc.StackTrace);
                NashvilleLogger.LogEvent(error);
            }
            finally
            {
                NashvilleLogger.LogEvent("(Reversal) Remoting: Legacy Response Collection Count: " + RemServerObject.m_response_col.Count);
                NashvilleLogger.LogEvent("(Reversal) Remoting: Response Handle Collection Count: " + RemServerObject._ReversalResponseCollection.Count);
            }

            return nResp;
        }

        private void WaitForReversalData()
        {
            FDRStateObject state = new FDRStateObject(socket.ReceiveBufferSize);

            // Begin receiving the data from the remote device.
            socket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnReversalDataReceived), state);
        }

        private void OnReversalDataReceived(IAsyncResult asyn)
        {
            FDRStateObject state = asyn.AsyncState as FDRStateObject;

            // Read data from the remote device.
            int bytesRead = socket.EndReceive(asyn);

            NashvilleLogger.LogEvent(string.Format("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: {0} bytes received.", bytesRead));

            if (bytesRead > 0)
            {
                // There might be more data, so store the data received so far.
                state.AppendData(bytesRead);

                //save the response if possible
                if (this.SaveReversalResponseReceived(state))
                {
                    //POTENTIAL BUG ALERT!
                    //there is a potential bug here that could arise. there may be a scenario where 
                    //we do have a complete packet but there may be more data to read. this can happen
                    //coincedently or in the case where we've reached are limit on the receive buffer
                    //which is set to 8192 by default. we can fix this potential bug if there is some
                    //sort of flag or sentinel at the end of the byte array that indicates no more
                    //reads are required.
                    NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Response packet complete.");
                }
                else
                {
                    NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Response packet incomplete, re-reading response...... ");

                    // more data coming
                    socket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnReversalDataReceived), state);
                    NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Response packet incomplete, re-reading response completed.***");
                }
            }
            else
            {
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: Socket DISCONNECTED!");
            }
            NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.OnDataReceived: completed.***");
        }

        private bool SaveReversalResponseReceived(FDRStateObject obj)
        {
            try
            {
                //code changes by Chandra for PXP-8872 Write request response payloads for FDR Nashville to log file                
                NashvilleLogger.LogEvent(string.Format("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: TransID: {0}", _transid));

                NashvilleLogger.LogEvent(string.Format("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Response Data: {0}", obj.DataToHexString()));
                NashvilleLogger.LogEvent(string.Format("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Data Length - {0} bytes.", obj.Data.Length));

                //we at least need 6 bytes (4 byte header + 2 byte length) to proceed
                if (obj.Data.Length < 6)
                {
                    NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, response packet less than 6 bytes.");
                    return false;
                }

                //copy the data array into a temp array so that we can remove bytes from
                //the data array as we loop through the responses
                byte[] temp = new byte[obj.Data.Length];
                Buffer.BlockCopy(obj.Data, 0, temp, 0, obj.Data.Length);

                for (int i = 0; i < temp.Length;)
                {
                    //check to see if we can read the first 6 bytes (4 byte header + 2 byte length)
                    if (i + 6 >= temp.Length)
                    {
                        //if we're in here this means we have incomplete data so we'll 
                        //return a false to indicate we need to keep on reading from the socket
                        NashvilleLogger.LogEvent("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, current response packet less than 6 bytes.");

                        return false;
                    }

                    byte hdr0 = temp[i];
                    byte hdr1 = temp[i + 1];
                    byte hdr2 = temp[i + 2];
                    byte hdr3 = temp[i + 3];

                    //we're going on the assumption that the first 4 bytes container the header or else we have bad data
                    if (Convert.ToInt32(hdr0) == 2 && Convert.ToInt32(hdr1) == 70 && Convert.ToInt32(hdr2) == 68 && Convert.ToInt32(hdr3) == 2)
                    {
                        //header data is good, now let's get the length of the response data
                        byte lgt0 = temp[i + 4];
                        byte lgt1 = temp[i + 5];

                        //length of the transaction data
                        int transLength = (Convert.ToInt32(lgt0) * 256) + (Convert.ToInt32(lgt1));

                        //total length of current complete response packet
                        int totalCurrentPacketLength = 4 + 2 + transLength + 4;

                        //check to see if we have a complete response packet
                        if (i + totalCurrentPacketLength > temp.Length)
                        {
                            //if we're in here it means we don't have the total current packet length
                            //in the temp array. this means we need to re-read data.
                            NashvilleLogger.LogEvent(string.Format("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, Total Data Length: {0}, Current Index: {1}, Current Packet Length: {2}", temp.Length, i, totalCurrentPacketLength));

                            return false;
                        }

                        byte[] buffer = new byte[totalCurrentPacketLength];

                        //should the offset be at the header or the start of the transaction data?
                        //for now I'm going to assume the offset will be at the start of the header
                        Buffer.BlockCopy(temp, i, buffer, 0, totalCurrentPacketLength);
                        //Buffer.BlockCopy(temp, i, buffer, 0, transLength);

                        BaseNashvilleServerObject nashville = BaseNashvilleServerObject.GetVersionOrDefault();
                        nashville.TransactionResponse = buffer;
                        nashville.setTransactionMsgResponse('D');

                        //version 2.0 collection: the new collection uses a thread wait handle to signal the response was received
                        ResponseHandle rh;

                        //if it exists in v4 response collection then the requestor must be using the v4 implementation
                        //of the remote server object
                        if (RemServerObject._ReversalResponseCollection.TryGetValue(nashville.ResponseSystemTraceAudit, out rh))
                        {
                            NashvilleLogger.LogEvent("(Reversal) SaveResponseReceived() - if response TransID=" + nashville.ResponseSystemTraceAudit);
                            rh.ResponseBytes = buffer;
                            rh.WaitHandle.Set();
                        }

                        i += totalCurrentPacketLength;

                        //remove data
                        obj.RemoveData(totalCurrentPacketLength);
                    }
                    else
                    {
                        NashvilleLogger.LogEvent(string.Format("(Reversal) PaymentXP.BusinessObjects.Nashville.RemServerObject.SaveResponseReceived: Incomplete response packet received, incorrect header data.", obj.Data.Length));

                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = "(Reversal) RemServerObject.SaveResponseReceived() -> " + ex.Message + " - " + ex.StackTrace;
                NashvilleLogger.LogEvent(error);                
            }

            return true;
        }
        #endregion

        [Serializable]
        public class NashvilleResponse : INashvilleResponse
        {
            public NashvilleResponse()
            {
                this.Status = NashvilleResponseStatus.NotInitialized;
                this.ResendCount = 0;
            }

            public byte[] Response
            {
                get;
                set;
            }

            public NashvilleResponseStatus Status
            {
                get;
                set;
            }

            public int ResendCount
            {
                get;
                set;
            }
        }
    }


}
