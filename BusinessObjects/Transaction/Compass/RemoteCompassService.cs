using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.BusinessObjects.Compass
{
    public class RemoteCompassService : IRemoteCompassService
    {
        public byte[] SendRequest(long transId, string orderNumber, byte[] cTransRequest)
        {
            return CompassClient.SendCompassRequest(cTransRequest, orderNumber, transId);
        }

        public string GetConnectionStatus()
        {
            return CompassClient.ConnectionState;
        }

        public bool RestartConnection()
        {
            CompassClient.RestartConnection();
            Thread.Sleep(1);

            return CompassClient.ConnectionState.Equals(ClientState.CONNECTED.ToString());
        }

        public string GetStats()
        {
            return CompassClient.GetStatistics();
        }

        public byte[] GetQueuedTransaction(string orderNumber)
        {
            return CompassClient.GetTransaction(orderNumber);
        }

        public void TestEmailNotification(bool errorLog, string message)
        {
            if (errorLog)
                XPLogger.CompassLog.FatalFormat(message);
            else
                XPLogger.EmailInfoLog.Info(message);
        }


        public bool TestSMSNotification(string smsAddress, string subject, string message)
        {
            return false;
        }

        public void Disconnect()
        {
            CompassClient.DestroyConnection();
        }
    }
}
