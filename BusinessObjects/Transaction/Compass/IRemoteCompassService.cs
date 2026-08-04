using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using PaymentXP.BusinessObjects.Compass.Exceptions;

namespace PaymentXP.BusinessObjects.Compass
{
    [ServiceContract]
    public interface IRemoteCompassService
    {
        [OperationContract]
        [FaultContract(typeof(CompassFault))]
        [FaultContract(typeof(CompassValidationFault))]
        byte[] SendRequest(long transId, string orderNumber, byte[] cTransRequest);

        [OperationContract]
        string GetConnectionStatus();

        [OperationContract]
        [FaultContract(typeof(CompassFault))]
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
