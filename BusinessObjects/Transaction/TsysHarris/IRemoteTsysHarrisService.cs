using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using PaymentXP.BusinessObjects.TsysHarris.Exceptions;

namespace PaymentXP.BusinessObjects.TsysHarris
{
     [ServiceContract]
    public interface IRemoteTsysHarrisService
    {
        [OperationContract]
        [FaultContract(typeof(TsysHarrisFault))]
        [FaultContract(typeof(TsysHarrisValidationFault))]
        byte[] SendRequest(long transId, string orderNumber, byte[] cTransRequest);

        [OperationContract]
        string GetConnectionStatus();

        [OperationContract]
        [FaultContract(typeof(TsysHarrisFault))]
        bool RestartConnection();

        [OperationContract]
        string GetStats();

        [OperationContract]
        byte[] GetQueuedTransaction(string orderNumber);

        [OperationContract]
        void TestEmailNotification(bool errorLog, string message);

        [OperationContract]
        bool TestSMSNotification(string smsAddress, string subject, string message);

        [OperationContract]
        void Disconnect();
    }
}
