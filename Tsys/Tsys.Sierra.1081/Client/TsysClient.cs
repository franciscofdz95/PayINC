using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.IO;

namespace Tsys.Sierra1081.Client
{
    public abstract class TsysClient : ITsysClient
    {
        protected string _HostName = "";
        protected int _Port = 0;

        protected TcpClient _Client;
        protected SslStream _SSLStream;
        protected bool _IgnoreSSLErrors = false;

        public TsysClient(string host, int port)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                this._HostName = host;
                this._Port = port;
            }
            catch (Exception ex)
            {

            }           
        }

        public TsysClient(string host, int port, bool ignoreCertificateErrors)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                this._HostName = host;
                this._Port = port;
                this._IgnoreSSLErrors = ignoreCertificateErrors;
            }
            catch (Exception ex)
            {

            }            
        }

        public string HostName
        {
            get
            {
                return this._HostName;
            }
        }

        public int Port
        {
            get
            {
                return this._Port;
            }
        }

        public abstract void Connect();

        public abstract void Disconnect();

        public abstract byte[] SendRequest(byte[] req);

        public abstract byte[] SendRequest(string req);

        public abstract void Dispose();

        public static string DataToHexString(byte[] buffer, int bufferReadLen)
        {
            if (buffer == null || buffer.Length == 0)
            {
                return "";
            }

            if (bufferReadLen > buffer.Length)
            {
                throw new ArgumentException("Buffer read length can't be greater than buffer array length");
            }

            string[] byteData = new string[bufferReadLen];

            for (int i = 0; i < bufferReadLen; i++)
                byteData[i] = string.Format("{0:x2}", buffer[i]);

            return string.Join(" ", byteData);
        }
    
    }
}
