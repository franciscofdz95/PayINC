using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Text;
using System.Net;
using System.Net.Sockets;


namespace PaymentXP.BusinessObjects.FDR
{
    /// <summary>
    /// Stores the state object when receiving data from Omaha socket connection
    /// </summary>
    internal class FDRStateObject : SocketData
    {
        public FDRStateObject(int bufferSize)
        {
            this.ReceiveBuffer = new byte[bufferSize];
            this.Data = new byte[0];
        }

        public string DataToHexString()
        {
            string[] byteData = new string[this.Data.Length];

            for (int i = 0; i < byteData.Length; i++)
                byteData[i] = string.Format("{0:x2}", this.Data[i]);

            return string.Join(" ", byteData);
        }
    }

    public class RemServerObject : MarshalByRefObject
    {
        private static Dictionary<long, byte[]> m_response_col;
        private static Timer heartBeat;
        private static FDRSocket socket = null;

        private static string filePath = Util.GetConfigFilePath("FDRConfig");

        private static Dictionary<string, ResponseHandle> _ResponseCollection = new Dictionary<string, ResponseHandle>();
        private static ClientState _ConnectionState = ClientState.NOT_INITIALIZED;
        private static int _ResponseTimeout = 5000;
        private static int _TryToGetSocket = 1;

        static RemServerObject()
        {
            try
            {
                FDRLogger.LogEvent("Omaha RemServerObject static Constructor Initialized!");
                RemServerObject.m_response_col = new Dictionary<long, byte[]>();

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
                FDRLogger.LogEvent("Initializing Omaha socket connection......");

                RemServerObject._ConnectionState = ClientState.INITIALIZING;

                socket = SocketManager.GetInstance().GetSocket();

                if (socket.Connected)
                {
                    RemServerObject._ConnectionState = ClientState.CONNECTED;
                }

                RemServerObject._ResponseTimeout = Int32.Parse(Util.GetConfigValue(filePath, "TimeToWait")) * 1000;
                RemServerObject._TryToGetSocket = int.Parse(Util.GetConfigValue(filePath, "TryToGetSocket"));

                int heartBeatTimeOut = int.Parse(Util.GetConfigValue(filePath, "heartBeatTimeOut")); // 10
                heartBeat = new Timer(new TimerCallback(TimerHeartBeat), null, 1000 * heartBeatTimeOut, 1000 * heartBeatTimeOut);
            }
            catch (Exception exc)
            {
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                SocketManager.GetInstance().CloseSocket();

                string error = "RemServerObject.RemServerObject -> " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }

        private static void TimerHeartBeat(object state)
        {
            try
            {
                FDRLogger.LogEvent("TimerHB");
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

                //SocketManager.CloseSocket();
                string error = "RemServerObject.TimerHeartBeat -> " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                //FDRLogger.LogEvent("TimerHeartBeat -> " + se.Message);
            }
        }

        private static void SendHeartBeat(object state)
        {
            try
            {
                FDRLogger.LogEvent("Before HB");

                byte[] byData = new byte[2];
                byData[0] = 0;
                byData[1] = 0;

                if (socket.Connected)
                {
                    int x = socket.Send(byData);
                    FDRLogger.LogEvent("After HB x = " + x);
                }

            }
            catch (SocketException exc)
            {
                //FDRLogger.LogEvent("SendHeartBeat -> " + se.Message);
                RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                SocketManager.GetInstance().CloseSocket();

                string error = "RemServerObject.SendHeartBeat -> " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }

        private static string GetTraceNumber(long transId)
        {
            if (transId % 1000000 == 0)
                transId = long.Parse(transId.ToString().Substring(0, 6));

            string strTraceNum = transId.ToString();

            if ((strTraceNum.Length) < 6)
                strTraceNum = strTraceNum.PadLeft(6, '0');
            else if (strTraceNum.Length > 6)
                strTraceNum = strTraceNum.Substring(strTraceNum.Length - 6, 6);

            return strTraceNum;
        }

        public RemServerObject()
        {
            
        }
        
        #region Exposed Methods

        /// <summary>
        /// SendRequest will send the transaction request to Omaha and return a true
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
            FDRLogger.LogEvent("Remoting: SendRequest() was called [length=" + length.ToString() + "] transid=" + transID.ToString());

            if (RemServerObject._ConnectionState == ClientState.NOT_INITIALIZED)
            {
                //need to initial connection before proceeding. this code should
                //only be called on the first request made to this static class
                InitConnection();
            }

            bool bReturn = true;

            try
            {

                for (int i = 0; i < RemServerObject._TryToGetSocket; ++i)
                {
                    socket = SocketManager.GetInstance().GetSocket();

                    if (SocketManager.GetInstance().GetSocket().Connected)
                    {
                        FDRLogger.LogEvent2("Remoting: SendRequest() socket connected to " + socket.ID + "; [length=" + length.ToString() + "] transid=" + transID.ToString());

                        socket.Send(cTransRequest, 0, length, SocketFlags.None);

                        this.WaitForData();

                        break;
                    }
                    else
                    {
                        bReturn = false;

                        RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                        SocketManager.GetInstance().CloseSocket();

                        string error = "RemServerObject.SendRequest -> Socket Not Connected";
                        FDRLogger.LogEvent(error);
                        FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    }
                }
            }
            catch (Exception exc)
            {
                bReturn = false;

                string error = "RemServerObject.SendRequest -> Socket Status: " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                FDRLogger.LogEvent("Remoting: Response Collection Count: " + m_response_col.Count);
            }

            return bReturn;
        }

        /// <summary>
        /// SendRecvTransaction will replace the SendRequest method. Instead or returning
        /// a bool, the method will return the response received from Omaha. This method
        /// is preferable because the consumer only needs to call one method to send and 
        /// receive req/resp. The legacy method requires a call to SendRequest and
        /// GetResponse to send and receive req/resp.
        /// </summary>
        /// <param name="transId">the internal Meritus Transaction ID</param>
        /// <param name="request">the request bytes</param>
        /// <returns>byte[]: response</returns>
        public byte[] SendRecvTransaction(long transId, byte[] request)
        {
            FDRLogger.LogEvent("Remoting: SendRecvTransaction() was called [length=" + request.Length + "] transid=" + transId);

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
                        FDRLogger.LogEvent("Remoting: SendRecvTransaction() socket connected to " + socket.ID + "; [length=" + request.Length + "] transid=" + transId);

                        string traceNumber = RemServerObject.GetTraceNumber(transId);

                        ManualResetEvent waitHandle = new ManualResetEvent(false);

                        //just to be safe, make sure the trace number doesn't exist in out collection
                        if (!RemServerObject._ResponseCollection.ContainsKey(traceNumber))
                        {
                            lock (RemServerObject._ResponseCollection)
                            {
                                RemServerObject._ResponseCollection.Add(traceNumber, new ResponseHandle(traceNumber, waitHandle));

                                FDRLogger.LogEvent(string.Format("Transaction ID [{0}] added to Response Handle Collection, Count: {1}", transId, RemServerObject._ResponseCollection.Count));
                            }

                            socket.Send(request, 0, request.Length, SocketFlags.None);

                            this.WaitForData();

                            //wait for the read to complete
                            if (waitHandle.WaitOne(RemServerObject._ResponseTimeout))
                            {
                                ResponseHandle rh;

                                //get the byte response and remove the order number from the cache
                                if (RemServerObject._ResponseCollection.TryGetValue(traceNumber, out rh))
                                {
                                    response = rh.ResponseBytes;

                                    lock (RemServerObject._ResponseCollection)
                                    {
                                        RemServerObject._ResponseCollection.Remove(traceNumber);
                                    }
                                }
                                else
                                {
                                    //we got issues if we're in here
                                    FDRLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Unable to retrieve response from collection for transaction ID [{0}].", transId));
                                }
                            }
                            else
                            {
                                //read timed out!
                                FDRLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Response timed out for transaction ID [{0}].", transId));
                            }
                            
                        }
                        else
                        {
                            //transaction id already exists!
                            FDRLogger.LogEvent(string.Format("RemServerObject.SendRecvTransaction(): Transaction ID [{0}] already exist in the Response Handle collection.", transId));
                        }

                        break;
                    }
                    else
                    {
                        RemServerObject._ConnectionState = ClientState.DISCONNECTED;
                        SocketManager.GetInstance().CloseSocket();

                        string error = "RemServerObject.SendRecvTransaction -> Socket Not Connected";
                        FDRLogger.LogEvent(error);
                        FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                    }
                }
            }
            catch (Exception exc)
            {
                string error = "RemServerObject.SendRecvTransaction -> Socket Status: " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                FDRLogger.LogEvent("Remoting: Legacy Response Collection Count: " + RemServerObject.m_response_col.Count);
                FDRLogger.LogEvent("Remoting: Response Handle Collection Count: " + RemServerObject._ResponseCollection.Count);
            }

            return response;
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
        /// received from Omaha
        /// </summary>
        /// <param name="transid">the internal Meritus Transaction ID used to get the respone from the response collection</param>
        /// <returns>byte[]: response</returns>
        public byte[] GetResponse(long transid)
        {
            byte[] presponse = null;

            if (transid == 0)
                return presponse;

            if (transid % 1000000 == 0)
            {
                FDREmail.SendEmail("FDR INFO: Transaction ID " + transid + " % 1000000 ", "Transaction ID [" + transid + "] system trace modified for request and response.", Processor.NotifyFromEmail, Processor.NotifyToEmail);
                transid = long.Parse(transid.ToString().Substring(0, 6));
            }

            FDRLogger.LogEvent("Begin Collections GetResponse() TransID: " + transid.ToString());

            transid = this.GetTransID(transid.ToString());

            DateTime max = DateTime.Now.AddMilliseconds(RemServerObject._ResponseTimeout);

            FDRLogger.LogEvent("Before Loop Collections GetResponse() TransID: " + transid.ToString() + "; Collection Count: " + m_response_col.Count);

            while (DateTime.Now <= max)
            {
                if (m_response_col.TryGetValue(transid, out presponse) )
                {
                    FDRLogger.LogEvent("Collections GetResponse() TransID: " + transid.ToString() + " removed!");
                    m_response_col.Remove(transid);
                    break;
                }
                else
                {
                    FDRLogger.LogEvent("Collections GetResponse() TransID: " + transid.ToString() + " still looking!");
                }

                System.Threading.Thread.Sleep(250);
            }

            FDRLogger.LogEvent("After Loop Collections GetResponse() TransID: " + transid.ToString() + "; Collection Count: " + m_response_col.Count);
            FDRLogger.LogEvent("GetResponse(): Response Handle Collection Count: " + RemServerObject._ResponseCollection.Count);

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

                        FDRLogger.LogEvent("Collections Response TransID: " + kvp.Key + " - length=" + length + " - sample data: " + responsed);
                    }
                }
            }
            catch (Exception exc)
            {
                string error = "RemServerObject.GetResponse -> Collections Response TransID: Could not retrieve byte[] values. " + exc.Message + " - " + exc.StackTrace;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);

                presponse = null;
            }

            return presponse;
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

        /// <summary>
        /// saves the data byte array into an FDRServerObject object and saves the response(s) in a dictionary
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private bool SaveResponseReceived(FDRStateObject obj)
        {
            try
            {
                FDRLogger.LogEvent("SaveResponseReceived() - Data: " + obj.DataToHexString());
                FDRLogger.LogEvent("SaveResponseReceived() - Data Length: " + obj.Data.Length);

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
                        FDRLogger.LogEvent("SaveResponseReceived() - Incomplete response packet, unable to determine data response length.");

                        return false;
                    }

                    //this code is safe because we verified that the temp data array has at least 2 bytes
                    length = (Convert.ToInt32(temp[i]) * 256) + (Convert.ToInt32(temp[i + 1]));
                    FDRLogger.LogEvent("SaveResponseReceived() - Response Length: " + length);

                    //now that we have the length of the response, let's check to see if we have complete data 
                    //before we process the byte buffer and save the response
                    if (length > temp.Length)
                    {
                        //if the length plus 2 (header length) is greater than the total
                        //length of byte we read, it means we have incomplete data and we
                        //cannot save the response yet until we have complete data. so let's
                        //return a false and keep reading
                        FDRLogger.LogEvent(string.Format("SaveResponseReceived() - Incomplete response packet, response length [={0}] is greater than read data array [={1}].", length, temp.Length));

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

                    FDRLogger.LogEvent2("SaveResponseReceived() - tid=" + tID + "; traceaudit=" + fdr2.ResponseSystemTraceAudit);
                    FDRLogger.LogEvent("---------------------");

                    ResponseHandle rh;

                    //get the byte response and remove the order number from the cache
                    if (RemServerObject._ResponseCollection.TryGetValue(fdr2.ResponseSystemTraceAudit, out rh))
                    {
                        rh.ResponseBytes = buffer;
                        rh.WaitHandle.Set();
                    }
                    else
                    {
                        long respSystemTraceAudit;

                        if (!long.TryParse(fdr2.ResponseSystemTraceAudit, out respSystemTraceAudit))
                        {
                            FDRLogger.LogEvent("SaveResponseReceived() - Unable to parse ResponseSystemTraceAudit");
                        }

                        if (m_response_col.ContainsKey(respSystemTraceAudit))
                        {
                            FDRLogger.LogEvent("SaveResponseReceived() - if   response TransID=" + fdr2.ResponseSystemTraceAudit + " already exists!");
                        }
                        else
                        {
                            FDRLogger.LogEvent("SaveResponseReceived() - if   response TransID=" + fdr2.ResponseSystemTraceAudit + " added.");
                            m_response_col.Add(respSystemTraceAudit, buffer);
                        }
                    }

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
                FDREmail.SendEmail("OMAHA ERROR STATUS - REMOTE SERVER OBJECT", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

            return false;
        }

        private void WaitForData()
        {
            FDRStateObject state = new FDRStateObject(socket.ReceiveBufferSize);

            // Begin receiving the data from the remote device.
            socket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
        }

        private void OnDataReceived(IAsyncResult asyn)
        {
            FDRStateObject state = (FDRStateObject)asyn.AsyncState;

            // Read data from the remote device.
            int bytesRead = socket.EndReceive(asyn);

            FDRLogger.LogEvent("OnDataReceived(): Total bytes read: " + bytesRead);

            if (bytesRead > 0)
            {
                // There might be more data, so store the data received so far.
                state.AppendData(bytesRead);

                // Get the rest of the data.
                //if (this.IsPacketComplete(state.response, state.length))
                if (this.SaveResponseReceived(state))
                {
                    FDRLogger.LogEvent("OnDataReceived():  Response packet complete.");
                }
                else
                {
                    //if we're in here it means we have an incomplete response and will need to read more data
                    FDRLogger.LogEvent("OnDataReceived():  Incomplete response, re-reading data......");

                    // more data comming
                    socket.BeginReceive(state.ReceiveBuffer, 0, state.ReceiveBuffer.Length, SocketFlags.None, new AsyncCallback(OnDataReceived), state);
                }
            }
            else
            {
                //socket disconnected
                FDRLogger.LogEvent("OnDataReceived(): Socket Disconnected!");
            }

        }

        #endregion

    }


}
