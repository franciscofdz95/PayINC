using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Meritus.Common
{
    /// <summary>
    /// WebClient implements methods to communitcate via HTTP protocol to a web service,
    /// REST API, or any website
    /// </summary>
    public static class WebClient
    {
        public enum MediaType
        {
            JSON = 1,
            Xml = 2,
            FormUrlEncoded = 3,
            Text = 4,
            Html = 5,
        }

        /// <summary>
        /// Issues a Get request from website url
        /// </summary>
        /// <param name="url">URL to perform get</param>
        /// <param name="mediaType">the media type or format of the request/response payload</param>
        /// <param name="headers">headers to add to request</param>
        /// <returns>HttpResponseMessage</returns>
        public static async Task<HttpResponseMessage> GetAsync(string url, MediaType mediaType, Dictionary<string, string> headers, string token)
        {
            using (var client = new HttpClient())
            {
                //create http request message
                HttpRequestMessage reqMessage = new HttpRequestMessage(HttpMethod.Get, url);
                client.DefaultRequestHeaders.Accept.Clear();

                reqMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                //add custom headers
                if (headers != null)
                {
                    foreach (string key in headers.Keys)
                    {
                        reqMessage.Headers.Add(key, headers[key]);
                    }
                }

                
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(WebClient.GetMediaTypeStr(mediaType)));
                
                HttpResponseMessage response = await client.SendAsync(reqMessage);

                return response;
            }
        }

        /// <summary>
        /// Issues a Post request to url
        /// </summary>
        /// <param name="url">URL to perform post</param>
        /// <param name="request">request string payload</param>
        /// <param name="mediaType">the media type or format of the request/response payload</param>
        /// <param name="headers">headers to add to request</param>
        /// <returns>HttpResponseMessage</returns>
        public static async Task<HttpResponseMessage> PostAsync(string url, string request, MediaType mediaType, Dictionary<string, string> headers)
        {
            using (var client = new HttpClient())
            {
                //create http request message
                HttpRequestMessage reqMessage = new HttpRequestMessage(HttpMethod.Post, url);

                //add custom headers
                if (headers != null)
                {
                    foreach (string key in headers.Keys)
                    {
                        reqMessage.Headers.Add(key, headers[key]);
                    }
                }

                reqMessage.Content = new StringContent(request);

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(WebClient.GetMediaTypeStr(mediaType)));

                HttpResponseMessage response = await client.SendAsync(reqMessage);

                return response;
            }
        }

        /// <summary>
        /// Issues a Put request to url
        /// </summary>
        /// <param name="url">URL to perform put</param>
        /// <param name="request">request string payload</param>
        /// <param name="mediaType">the media type or format of the request/response payload</param>
        /// <param name="headers">headers to add to request</param>
        /// <returns>HttpResponseMessage</returns>
        public static async Task<HttpResponseMessage> PutAsync(string url, string request, MediaType mediaType, Dictionary<string, string> headers)
        {
            using (var client = new HttpClient())
            {
                //create http request message
                HttpRequestMessage reqMessage = new HttpRequestMessage(HttpMethod.Put, url);

                //add custom headers
                if (headers != null)
                {
                    foreach (string key in headers.Keys)
                    {
                        reqMessage.Headers.Add(key, headers[key]);
                    }
                }

                reqMessage.Content = new StringContent(request);

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(WebClient.GetMediaTypeStr(mediaType)));

                HttpResponseMessage response = await client.SendAsync(reqMessage);

                return response;
            }
        }

        private static string GetMediaTypeStr(MediaType mediaType)
        {
            switch (mediaType)
            {
                case MediaType.JSON:
                    return "application/json";
                case MediaType.FormUrlEncoded:
                    return "application/x-www-form-urlencoded";
                case MediaType.Xml:
                    return "application/xml";
                case MediaType.Text:
                    return "text/plain";
                case MediaType.Html:
                    return "text/html";
                default:
                    return "";
            }
        }
    }
}
