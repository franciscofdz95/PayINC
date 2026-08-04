using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace CommonUtility
{
    public class APIHandler
    {
        // POST a JSON string
        public static void JSONPOST(string url, string jsonContent)
        {
            try
            {
                // Fady Massoud 11/14/2017
                // PXP-2980 TLS1.2:  Webhost
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";

                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                Byte[] byteArray = encoding.GetBytes(jsonContent);

                request.ContentLength = byteArray.Length;
                request.ContentType = @"application/json";

                using (Stream dataStream = request.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }

                long length = 0;
                try
                {
                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    {
                        length = response.ContentLength;
                    }
                }
                catch //(WebException ex)
                {
                    // Log exception and throw as for GET example above
                }
            }
            catch (Exception exc)
            {

            }
        }
        public static void SetHeaders(HttpWebRequest httpWebRequest, Dictionary<string, string> headers, ILog logger = null)
        {
            if(headers == null)
            {
                logger.ErrorFormat("Dictionary headers is null");
                return;
            }

            if(headers.Count == 0)
            {
                logger.ErrorFormat("Dictionary headers contains 0 items to add");
                return;
            }

            if (httpWebRequest == null)
            {
                logger.ErrorFormat("Web Request is not set");
                return;
            }

            foreach (var key in headers)
                httpWebRequest.Headers.Add(key.Key, key.Value);
        }
    }
}
