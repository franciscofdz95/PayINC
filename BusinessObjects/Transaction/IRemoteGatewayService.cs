using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// eluxa 2013.05.02: public interface for WCF Auth Remoting Services. Server and Clients will use
    /// this interface as a contract. This interface will be used primarily for Omaha and Nashville
    /// Gateways
    /// </summary>
    [ServiceContract]
    public interface IRemoteGatewayService
    {
        /// <summary>
        /// Retrieves the response from Auth Gateway that implements this method
        /// </summary>
        /// <param name="transid">Transaction ID to retrieve response for</param>
        /// <returns></returns>
        [OperationContract]
        byte[] GetResponse(long transid);

        /// <summary>
        /// Sends a Credit Card transaction request to the Auth Gateway that implements this method
        /// </summary>
        /// <param name="transID">MPS assigned Transaction ID</param>
        /// <param name="cTransRequest">Auth Gateway request to be sent</param>
        /// <param name="length">length of request</param>
        /// <returns></returns>
        [OperationContract]
        bool SendRequest(long transID, byte[] cTransRequest, int length);
    }
}
