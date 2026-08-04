using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;



namespace TsysTestApp.Gateway
{

    class RequestObject
    {
        public RequestObject(string req)
        {
            this.Request = req;
        }
        
        public string Request;
    }
    /// <summary>
    /// ClientProxy is used to connect to our middle tier service (GatewayProxy) which will forward our request 
    /// to the Tsys gateway to process transaction requests
    /// </summary>
    class ClientProxy
    {

        private static string _URL = ConfigurationManager.AppSettings["TASRestServiceURL"];

        public ClientProxy(string url)
        {
            _URL = url;
        }

        public ClientProxy()
        {
        }

        public string CallGateWayProxy(string request)
        {
            string response = string.Empty;
            try
            {
                RequestObject reqobj = new RequestObject(Base64Encode(request));
                string json = ConvertToJSON(reqobj);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(_URL);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    response = result.ToString();
                }


                return Base64Decode(response);
            }

            catch (Exception exc)
            {
                return null;
            }
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public Stream GenerateStreamFromString(string s)
        {
            MemoryStream stream = new MemoryStream();
            StreamWriter writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        public string ConvertToJSON(object obj)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            string json = js.Serialize(obj);

            return json;
        }
        //public static String GetHttpPostResponse(HttpWebRequest httpWebRequest, String serializedPayload)
        //{
        //    httpWebRequest.Method = "GET";
        //    httpWebRequest.ContentType = "text/json";
        //    httpWebRequest.ContentLength = serializedPayload.Length;

        //    StreamWriter streamOut = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.ASCII);
        //    streamOut.Write(serializedPayload);
        //    streamOut.Close();

        //    StreamReader streamIn = new StreamReader(httpWebRequest.GetResponse().GetResponseStream());

        //    string strResponse = streamIn.ReadToEnd();
        //    streamIn.Close();

        //    return strResponse;
        //}
    }
}
