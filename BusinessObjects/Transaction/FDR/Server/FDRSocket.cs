using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;


namespace PaymentXP.BusinessObjects.FDR
{
    public enum SOCKETSTATE
    {
        UNKNOWN,
        CONNECTED,
        DISCONNECTED,
        ERROR
    }   

    public class FDRSocket: Socket
    {
        //public SOCKETSTATE socketState = SOCKETSTATE.DISCONNECTED;
        public string strIPAddress = string.Empty;
        public string portNum = string.Empty;

        public int ID = -1;

        public FDRSocket(AddressFamily InterNetwork, SocketType Stream, ProtocolType Tcp):base( InterNetwork,  Stream,  Tcp)
        {
            
        }

        public void OpenSocket()
        {
            IPAddress ip = IPAddress.Parse(strIPAddress);
            IPEndPoint ipend = new IPEndPoint(ip, int.Parse(portNum));   
            try
            {
                FDRLogger.LogEvent("FDRSocket.OpenSocket -> Attempt to open IP:" + ip + "; Port:" + portNum);
                this.Connect(ipend);
                FDRLogger.LogEvent("FDRSocket.OpenSocket -> Sucessfully open IP:" + ip + "; Port:" + portNum);
            }
            catch (Exception exc)
            {
              //  FDRLogger.LogError("OpenSocket fail on ->" + ip + " has error ->" + ex.Message);              
                string error = "SocketManager.OpenSocket -> " + exc.Message;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
        }

    }

    public class SocketManager
    {
      //  public static Dictionary<int, FDRSocket> socketPool = new Dictionary<int, FDRSocket>();

        public FDRSocket socketMain = null;
        public FDRSocket socketBackup = null;
        public FDRSocket mySocket;

        public static int CurrentID = -1;
        private static string filePath = Util.GetConfigFilePath("FDRConfig");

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

                //socketMain = new FDRSocket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                //socketMain.ID = 1;
                //socketMain.strIPAddress = Util.GetConfigValue(filePath, "IPAddress");
                //socketMain.portNum = Util.GetConfigValue(filePath, "PortNum");

                //socketBackup = new FDRSocket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                //socketBackup.ID = 2;
                //socketBackup.strIPAddress = Util.GetConfigValue(filePath, "IPAddressBackup");
                //socketBackup.portNum = Util.GetConfigValue(filePath, "PortNumBackup");

                //iAttemps = int.Parse(Util.GetConfigValue(filePath, "TryToConnect"));
            }
            catch (Exception exc)
            {
                string error = "SocketManager.SocketManager.Constructor -> " + exc.Message;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

            //int heartBeatTimeOut = int.Parse(Util.GetConfigValue(filePath, "heartBeatTimeOut")); //10;
            //heartBeat = new Timer(new TimerCallback(TimerHeartBeat), null, 1000 * heartBeatTimeOut, 1000 * heartBeatTimeOut);
		}

        private void InitializeSockets()
        {
            try
            {
                FDRLogger.LogEvent("SocketManager.InitializeSockets -> Begin");

                socketMain = new FDRSocket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socketMain.ID = 1;
                socketMain.strIPAddress = Util.GetConfigValue(filePath, "IPAddress");
                socketMain.portNum = Util.GetConfigValue(filePath, "PortNum");

                socketBackup = new FDRSocket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socketBackup.ID = 2;
                socketBackup.strIPAddress = Util.GetConfigValue(filePath, "IPAddressBackup");
                socketBackup.portNum = Util.GetConfigValue(filePath, "PortNumBackup");

                iAttemps = int.Parse(Util.GetConfigValue(filePath, "TryToConnect"));

                FDRLogger.LogEvent("SocketManager.InitializeSockets -> End");

            }
            catch (Exception exc)
            {
                string error = "SocketManager.InitializeSockets -> " + exc.Message;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

        }

        public void CloseSocket()
        {
            try
            {
                FDRLogger.LogEvent("SocketManager.CloseSocket -> Begin");
                //mySocket.Shutdown(SocketShutdown.Both);
                //mySocket.Shutdown(SocketShutdown.Both);
                mySocket.Close();
                mySocket = null;

                FDRLogger.LogEvent("SocketManager.CloseSocket -> End");
            }
            catch (SocketException exc)
            {
                string error = "SocketManager.CloseSocket -> Error Code: " + exc.ErrorCode + ". Error Message: " + exc.Message;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }
            finally
            {
                this.InitializeSockets();
            }
        }

        public FDRSocket GetSocket()
        {
           // FDRSocket mySocket = socketMain;  
            try
            {
                for (int i = 0; i < iAttemps; ++i)
                {

                    if (mySocket.Connected == false)
                    {
                        if (mySocket.ID == 2)
                        {
                            FDRLogger.LogEvent("SocketManager.GetSocket -> Open socket 1 Begin");
                            CloseSocket();
                            //InitializeSockets();
                            mySocket = socketMain;
                            mySocket.OpenSocket();
                            FDRLogger.LogEvent("SocketManager.GetSocket -> Open socket 1 End");
                        }
                        else if (mySocket.ID == 1)
                        {
                            FDRLogger.LogEvent("SocketManager.GetSocket -> Open socket 2 Begin");
                            CloseSocket();
                            //InitializeSockets();
                            mySocket = socketBackup;
                            mySocket.OpenSocket();

                            //if (mySocket.Connected == false)
                            //{
                            //    FDRLogger.LogEvent("SocketManager.GetSocket -> Recreate object Begin");
                            //    if (SocketManager.GetInstance().GetSocket() != null)
                            //    {
                            //        CloseSocket();
                            //        m_Instance = null;
                            //        FDRLogger.LogEvent("SocketManager.GetSocket -> Recreate object End");
                            //    }
                            //}
                            FDRLogger.LogEvent("SocketManager.GetSocket -> Open socket 2 End");
                        }
                    }


                }

                CurrentID = mySocket.ID;
                //FDRLogger.LogEvent("GetSocket ID:" + CurrentID);
                return mySocket;
            }
            catch (Exception exc)
            {
                string error = "SocketManager.GetSocket -> " + exc.Message;
                FDRLogger.LogEvent(error);
                FDREmail.SendEmail("OMAHA ERROR STATUS - SOCKET MANAGER", error, Processor.NotifyFromEmail, Processor.NotifyToEmail);
            }

            return null;
        }
    }
}
