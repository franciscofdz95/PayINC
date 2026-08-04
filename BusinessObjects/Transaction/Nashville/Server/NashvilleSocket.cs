using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;


namespace PaymentXP.BusinessObjects.Nashville
{
    public enum SOCKETSTATE
    {
        UNKNOWN,
        CONNECTED,
        DISCONNECTED,
        ERROR
    }   

    public class NashvilleSocket: Socket
    {
        //public SOCKETSTATE socketState = SOCKETSTATE.DISCONNECTED;
        public string strIPAddress = string.Empty;
        public string portNum = string.Empty;

        public int ID = -1;


        public NashvilleSocket(AddressFamily InterNetwork, SocketType Stream, ProtocolType Tcp):base( InterNetwork,  Stream,  Tcp)
        {
            
        }

        public void OpenSocket()
        {
            IPAddress ip = IPAddress.Parse(strIPAddress);
            IPEndPoint ipend = new IPEndPoint(ip, int.Parse(portNum));   
            try
            {
                NashvilleLogger.LogEvent("NashvilleSocket.OpenSocket -> Attempt to open IP:" + ip + "; Port:" + portNum);
                this.Connect(ipend);
                NashvilleLogger.LogEvent("NashvilleSocket.OpenSocket -> Sucessfully open IP:" + ip + "; Port:" + portNum);
            }
            catch (Exception exc)
            {
              //  NashvilleLogger.LogError("OpenSocket fail on ->" + ip + " has error ->" + ex.Message);              
                string error = "SocketManager.OpenSocket -> " + exc.Message;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }
    }

    public class SocketManager
    {
        public NashvilleSocket socketMain = null;
        public NashvilleSocket socketBackup = null;
        public NashvilleSocket mySocket;

        public static int CurrentID = -1;
        private static string filePath = Util.GetConfigFilePath("NashvilleConfig");

        private static int iAttemps = 0;

        public static SocketManager m_Instance;

        public static SocketManager GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new SocketManager();

            return m_Instance;
        }

        public SocketManager()
        {
            try
            {
                InitializeSockets();
                mySocket = socketMain;
                mySocket.OpenSocket();
            }
            catch (Exception exc)
            {
                string error = "SocketManager.SocketManager.Constructor -> " + exc.Message;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
		}

        

        private void InitializeSockets()
        {
            try
            {
                NashvilleLogger.LogEvent("SocketManager.InitializeSockets -> Begin");

                socketMain = new NashvilleSocket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);                
                socketMain.ID = 1;
                socketMain.strIPAddress = Util.GetConfigValue(filePath, "IPAddress");                
                socketMain.portNum = Util.GetConfigValue(filePath, "PortNum");                

                socketBackup = new NashvilleSocket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);                
                socketBackup.ID = 2;
                socketBackup.strIPAddress = Util.GetConfigValue(filePath, "IPAddressBackup");                
                socketBackup.portNum = Util.GetConfigValue(filePath, "PortNumBackup");                
                //DM-1371
                int tempTryToConnect = int.Parse(Util.GetConfigValue(filePath, "TryToConnect"));                
                if (Constants.TOR_ENABLED)
                {
                    if (string.IsNullOrEmpty(Util.GetConfigValue(filePath, "TryToConnectTor")))
                        NashvilleLogger.LogEvent("(Reversal) TOR is enabled but TryToConnectTor is empty");
                    else
                        tempTryToConnect = int.Parse(Util.GetConfigValue(filePath, "TryToConnectTor"));
                }

                iAttemps = tempTryToConnect;                

                NashvilleLogger.LogEvent("SocketManager.InitializeSockets -> End");
            }
            catch (Exception exc)
            {
                string error = "SocketManager.InitializeSockets -> " + exc.Message;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

        }


        public void CloseSocket()
        {
            try
            {
                NashvilleLogger.LogEvent("SocketManager.CloseSocket -> Begin");
                //mySocket.Shutdown(SocketShutdown.Both);
                //mySocket.Shutdown(SocketShutdown.Both);
                mySocket.Close();
                mySocket = null;

                NashvilleLogger.LogEvent("SocketManager.CloseSocket -> End");
            }
            catch (SocketException exc)
            {
                string error = "SocketManager.CloseSocket -> Error Code: " + exc.ErrorCode + ". Error Message: " + exc.Message;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                this.InitializeSockets();
            }
        }

        public NashvilleSocket GetSocket()
        {
            try
            {
                for (int i = 0; i < iAttemps; ++i)
                {

                    if (mySocket.Connected == false)
                    {
                        if (mySocket.ID == 2)
                        {
                            NashvilleLogger.LogEvent("SocketManager.GetSocket -> Open socket 1 Begin");
                            CloseSocket();
                            
                            mySocket = socketMain;
                            mySocket.OpenSocket();

                            NashvilleLogger.LogEvent("SocketManager.GetSocket -> Open socket 1 End");
                        }
                        else if (mySocket.ID == 1)
                        {
                            NashvilleLogger.LogEvent("SocketManager.GetSocket -> Open socket 2 Begin");
                            CloseSocket();
                            
                            mySocket = socketBackup;
                            mySocket.OpenSocket();

                            NashvilleLogger.LogEvent("SocketManager.GetSocket -> Open socket 2 End");
                        }
                    }


                }

                CurrentID = mySocket.ID;
                
                return mySocket;
            }
            catch (Exception exc)
            {
                string error = "SocketManager.GetSocket -> " + exc.Message;
                NashvilleLogger.LogEvent(error);
                NashvilleEmail.SendEmail("NASHVILLE ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
                return null;
            }

        }
    }
}
