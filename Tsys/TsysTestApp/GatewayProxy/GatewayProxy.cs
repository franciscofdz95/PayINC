using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Configuration;
using System.IO;


namespace TsysTestApp.Gateway
{
    class GatewayProxy : MarshalByRefObject
    {
        private static string _DefaultTsysPostUrl = "";

        private string _TsysPostUrl = "";

        //TO DO: adding logging to this class and create exception handling and fault handling for remote calls
        //we going to have issues here for sure if we're using remoting objects because the client that will be 
        //instantiating this class will need to reference and will need to be converted to the 4.5 framework. 
        //this isn't good becuase we need to use framework 4.0 for the facade and businessobjects or we'd have 
        //to force it to use 4.5 just so we can work with tls 1.2 on 4.5 framework.

        static GatewayProxy()
        {
            //force use TLS 1.2
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            if (ConfigurationManager.AppSettings["TsysPostUrl"] != null)
            {
                GatewayProxy._DefaultTsysPostUrl = ConfigurationManager.AppSettings["TsysPostUrl"];
            }
            else
            {
                throw new Exception("Tsys Post URL not configured");
            }
        }


        public GatewayProxy()
        {
            //use default tsys post url
            this._TsysPostUrl = _DefaultTsysPostUrl;
        }

        public GatewayProxy(string tsysPostUrl)
        {
            this._TsysPostUrl = tsysPostUrl;
        }

        public string TsysPostUrl
        {
            get
            {
                return this._TsysPostUrl;
            }
        }

        /// <summary>
        /// sends trans request to Tsys
        /// </summary>
        /// <param name="req">request string</param>
        /// <returns>response</returns>
        public string SendRequest(string req)
        {
            return this.Post(this._TsysPostUrl, req);
        }

        private string Post(string uri, string request)
        {
            HttpWebRequest webRequest = null;
            string response = null;

            try
            {
                Uri uriTsys = new Uri(uri);

                webRequest = (HttpWebRequest)WebRequest.Create(uriTsys);
                webRequest.Method = "POST";

                webRequest.ContentType = "x-Visa-II/x-auth";
                webRequest.ContentLength = request.Length;

                byte[] byteArray = Encoding.UTF8.GetBytes(request);

                Stream postStream = webRequest.GetRequestStream();
                postStream.Write(byteArray, 0, request.Length);
                postStream.Close();

                using (WebResponse webResponse = webRequest.GetResponse())
                {
                    if (webResponse == null)
                        return null;

                    using (StreamReader sr = new StreamReader(webResponse.GetResponseStream()))
                    {
                        response = sr.ReadToEnd().Trim();
                    }
                }
            }
            catch (WebException ex)
            {
                //handle exception here
            }
            catch (Exception ex)
            {
                //handle exception here
            }

            return response;
        }
    }
}

