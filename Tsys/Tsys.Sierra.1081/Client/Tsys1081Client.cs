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
using Tsys.Sierra1081.Logging;



namespace Tsys.Sierra1081.Client
{
    /// <summary>
    /// Connects to Tsys Gateway via authenticated SSL/TLS connection and and is implemented based on EIS_1052v3.3 specs. 
    /// </summary>
    public class Tsys1081Client : TsysClient
    {
        public const byte STX = 2;
        public const byte ETX = 3;
        public const byte EOT = 4;
        public const byte ENQ = 5;
        public const byte ACK = 6;
        public const byte BEL = 7;
        public const byte DC2 = 18;
        public const byte NAK = 21;
        public const byte ETB = 23;

        private ILogging _Logger = new TASLogging();
        private int _ReadBufferLength = 512;

        public Tsys1081Client(string host, int port)
            : base(host, port)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            {

            }
        }

        public Tsys1081Client(string host, int port, bool ignoreCertificateErrors)
            : base(host, port, ignoreCertificateErrors)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            {

            }
        }

        public Tsys1081Client(string host, int port, ILogging log)
            : base(host, port)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                this._Logger = log;
            }
            catch (Exception ex)
            {

            }            
        }

        public Tsys1081Client(string host, int port, bool ignoreCertificateErrors, ILogging log)
            : base(host, port, ignoreCertificateErrors)
        {            
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                this._Logger = log;
            }
            catch (Exception ex)
            {

            }
        }


        /// <summary>
        /// get/set: the read buffer length
        /// </summary>
        public int ReadBufferLength
        {
            get
            {
                return this._ReadBufferLength;
            }
            set
            {
                this._ReadBufferLength = value;
            }
        }

        public override void Connect()
        {
            try
            {
                this._Logger.InfoFormat("Connecting to '{0}' on port '{1}'......", this._HostName, this._Port);

                //make connection to tsys, first build tcp client
                this._Client = new TcpClient(this._HostName, this._Port);

                this._Logger.InfoFormat("Opening SSL Stream......");

                //instantiate ssl stream
                this._SSLStream = new SslStream(_Client.GetStream(), false, new RemoteCertificateValidationCallback(ValidateServerCertificate), null);

                this._Logger.InfoFormat("Authenticating SSL Stream......");

                //now we need to authenticate the ssl stream
                this._SSLStream.AuthenticateAsClient(this._HostName, null, SslProtocols.Tls12, false);

                //according to tsys specs, we should get an 'ENQ' after a connection is made
                byte[] buffer = new byte[this.ReadBufferLength];

                int bytesRead = this._SSLStream.Read(buffer, 0, buffer.Length);

                this._Logger.InfoFormat("Bytes read after connection established: {0}", bytesRead);

                if (bytesRead > 0)
                {
                    this._Logger.InfoFormat("Data read: {0}", Tsys1081Client.DataToHexString(buffer, bytesRead));

                    //if the first byte equals ENQ, then we going to celebrate like its 1999!
                    if (buffer[0] != ENQ)
                    {
                        throw new TsysClientException("Invalid response read after connection established", 185003);
                    }
                    
                    //connection established!
                    this._Logger.InfoFormat("Connection successfully established!");
                }
                else
                {
                    this._Logger.ErrorFormat("No bytes read after connection established.");
                    throw new TsysClientException("No bytes read after connection established.", 185000);
                }

            }
            catch (IOException ex)
            {
                this._Logger.ErrorFormat("An IOException was thrown: {0}", ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TsysClientException("Failed to receive response after connection established.", ex, 185001);
            }
            catch (AuthenticationException ex)
            {
                this._Logger.ErrorFormat("An AuthenticationException was thrown: {0}", ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TsysClientException(string.Format("Failed to authenticate SSL stream to host '{0}'.", this._HostName), ex, 185002);
            }
            catch (TsysClientException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Logger.ErrorFormat("A {0} was thrown while establishing connection: {1}", ex.GetType().Name, ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TsysClientException("Failed to connect.", ex, 185004);
            }
        }

        public override byte[] SendRequest(string req)
        {
            try
            {
                this._Logger.InfoFormat("Sending request, length={0}......", req.Length);

                byte[] reqBytes = Encoding.UTF8.GetBytes(req);

                this._SSLStream.Write(reqBytes);
                this._SSLStream.Flush();

                this._Logger.InfoFormat("Request sent");

                return this.Read();
            }
            catch (TsysClientException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Logger.ErrorFormat("A {0} was thrown while sending request to server: {1}", ex.GetType().Name, ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TsysClientException("Failed to send request.", ex, 185007);
            }
        }

        public override byte[] SendRequest(byte[] req)
        {
            try
            {
                this._Logger.InfoFormat("Sending request, length={0}......", req.Length);
 
                this._SSLStream.Write(req);
                this._SSLStream.Flush();

                this._Logger.InfoFormat("Request sent");

                return Read();
            }
            catch (TsysClientException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Logger.ErrorFormat("A {0} was thrown while sending request to server: {1}", ex.GetType().Name, ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TsysClientException("Failed to send request.", ex, 185007);
            }
        }

        private byte[] Read()
        {
            try
            {
                // Read response from
                byte[] buffer = new byte[this.ReadBufferLength];

                int bytesRead = this._SSLStream.Read(buffer, 0, buffer.Length);

                this._Logger.InfoFormat("Bytes read after sent request: {0}", bytesRead);

                if (bytesRead > 0)
                {
                    this._Logger.InfoFormat("Data read: {0}", Tsys1081Client.DataToHexString(buffer, bytesRead));

                    //create resp byte array based on the number of bytes read to be returned by this method
                    byte[] resp = new byte[bytesRead];
                    Buffer.BlockCopy(buffer, 0, resp, 0, bytesRead);

                    if (bytesRead == 1)
                    {
                        switch (resp[0])
                        {
                            case STX:
                                this._Logger.InfoFormat("Response: STX");
                                return resp;

                            case EOT:
                                this._Logger.InfoFormat("Response: EOT");
                                return resp;

                            case ENQ:
                                this._Logger.InfoFormat("Response: ENQ");
                                return resp;

                            case ACK:
                                this._Logger.InfoFormat("Response: ACK");
                                return resp;

                            case BEL:
                                this._Logger.InfoFormat("Response: BEL");
                                return resp;

                            case DC2:
                                this._Logger.InfoFormat("Response: DC2");

                                //DC2 is the response we receive after submitting the trailer record
                                //we have to read again, to get the batch response
                                return Read();

                            case NAK:
                                this._Logger.InfoFormat("Response: NAK");
                                return resp;

                            case ETB:
                                this._Logger.InfoFormat("Response: ETB");
                                return resp;

                            default:
                                this._Logger.ErrorFormat("Unknown response: {0}", (char)resp[0]);
                                throw new TsysClientException("Unknown response read from server", 185005);
                        }
                    }
                    else
                    {
                        string respStr = Encoding.UTF8.GetString(resp);

                        this._Logger.InfoFormat("UTF Response: {0}", respStr);

                        
                        //TO DO: gotta keep reading if we don't have a full payload

                        return resp;
                    }
                }
                else
                {
                    throw new TsysClientException("No bytes read.", 185000);
                }
            }
            catch (TsysClientException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Logger.ErrorFormat("A {0} was thrown while reading response: {1}", ex.GetType().Name, ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TsysClientException("Failed to read response", ex, 185006);
            }
        }

        public override void Disconnect()
        {
            try
            {
                this._Logger.InfoFormat("Disconnecting from host '{0}'......", this._HostName);

                this._SSLStream.Dispose();
                this._Client.Close();

                this._Logger.InfoFormat("Disconnected.");
            }
            catch (Exception ex)
            {
                this._Logger.ErrorFormat("A {0} was thrown while disconnecting: {1}", ex.GetType().Name, ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
            }
        }

        public override void Dispose()
        {
            try
            {
                this._Logger.DebugFormat("Disposing SSL stream......");

                //close any open ssl streams
                if(this._SSLStream != null)
                {
                    this._SSLStream.Dispose();
                }

                this._Logger.DebugFormat("SSL stream disposed.");
                this._Logger.DebugFormat("Disposing TCP client......");

                if(this._Client != null)
                {
                    this._Client.Close();
                }

                this._Logger.DebugFormat("TCP client disposed.");
            }
            catch
            {
                //suppress exception
            }
        }

        // The following method is invoked by the RemoteCertificateValidationDelegate.
        private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            this._Logger.InfoFormat("Validating certificate......");

            if (sslPolicyErrors == SslPolicyErrors.None)
            {
                this._Logger.InfoFormat("Certificate is valid");

                return true;
            }

            this._Logger.ErrorFormat("Certificate error: {0}", sslPolicyErrors);
            this._Logger.ErrorFormat("Ignore certificate errors: {0}", this._IgnoreSSLErrors);

            if (this._IgnoreSSLErrors)
            {
                //we're going to ignore the SSL errors and just let the client communicate with the unauthenticated server (i dunno man...)
                return true;
            }

            //Do not allow this client to communicate with unauthenticated servers.
            return false;
        }

    }
}
