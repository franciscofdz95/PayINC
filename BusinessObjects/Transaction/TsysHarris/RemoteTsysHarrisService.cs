using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.BusinessObjects.TsysHarris
{
    class RemoteTsysHarrisService
    {
        public byte[] SendRequest(long transId, string orderNumber, byte[] cTransRequest)
        {
            return TsysHarrisClient.SendTsysHarrisRequest(cTransRequest, orderNumber, transId);
        }

        public string GetConnectionStatus()
        {
            return TsysHarrisClient.ConnectionState;
        }

        public bool RestartConnection()
        {
            TsysHarrisClient.RestartConnection();
            Thread.Sleep(1);

            return TsysHarrisClient.ConnectionState.Equals(ClientState.CONNECTED.ToString());
        }

        //public string GetStats()
        //{
        //   // return TsysHarrisClient.GetStatistics();
        //}

        //public byte[] GetQueuedTransaction(string orderNumber)
        //{
        //   // return TsysHarrisClient.GetTransaction(orderNumber);
        //}

        public void TestEmailNotification(bool errorLog, string message)
        {
            if (errorLog)
                XPLogger.TsysHarrisLog.FatalFormat(message);
            else
                XPLogger.EmailInfoLog.Info(message);
        }

        public void Disonnect()
        {
            TsysHarrisClient.DestroyConnection();
        }
    }
}
