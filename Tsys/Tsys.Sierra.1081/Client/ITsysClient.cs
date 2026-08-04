using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Client
{
    public interface ITsysClient : IDisposable 
    {
        /// <summary>
        /// get: port of server to connect to
        /// </summary>
        string HostName
        {
            get;
        }

        /// <summary>
        /// get: host name of server to connect to
        /// </summary>
        int Port
        {
            get;
        }

        /// <summary>
        /// establishes connection with host server
        /// </summary>
        void Connect();

        /// <summary>
        /// disconnects from host server
        /// </summary>
        void Disconnect();

        /// <summary>
        /// sends request to server and returns response from server
        /// </summary>
        /// <param name="req">request string</param>
        /// <returns>response from server</returns>
        byte[] SendRequest(string req);

        /// <summary>
        /// sends request to server and returns response from server
        /// </summary>
        /// <param name="req">request bytes</param>
        /// <returns>response from server</returns>
        byte[] SendRequest(byte[] req);
    }
}
