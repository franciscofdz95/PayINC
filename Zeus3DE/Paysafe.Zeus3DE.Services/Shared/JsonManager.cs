using CommonUtility;
using Newtonsoft.Json;
using Paysafe.Zeus3DE.Data;
using Paysafe.Zeus3DE.Model;
using Paysafe.Zeus3DE.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Paysafe.Zeus3DE.Services
{
    public static class JsonManager
    {
        public static JavaScriptSerializer Serializer = new JavaScriptSerializer();      

        public static Zeus3DERequest PostZeus3DERequest(Zeus3DERequest zeus3derequest)
        {
            Logging.LogFile = Logging.LoggerName.Zeus3DE_ServiceRequest;
            Logging.Info("PostJson() Zeus3DERequest");
            //Call = new CallStack() { ActionName = "PostJson()" };
            try
            {
                string jsonresponse = string.Empty;
                Crypto crypto = new Crypto();

                 ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //Required for SSL certificate validation.
                System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (se, cert, chain, sslerror) =>
                {
                    return true;
                };

                //TO DO: Move to COnfig when the token is final.
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["endpoint3de"]);
                string encryptedToken = ConfigurationManager.AppSettings["Token3de"];
                string token = crypto.Decrypt(encryptedToken);
                string bearerKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings["BearerKey"]) == true ? "Bearer" : ConfigurationManager.AppSettings["BearerKey"].ToString();//Added for PXP-18321 
                if (!string.IsNullOrEmpty(token))
                {
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    
                    request.Headers.Add("Authorization", bearerKey + token);
                   
                    try
                    {
                        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                        {
                            streamWriter.Write(zeus3derequest.JsonRequest);
                            streamWriter.Flush();
                            streamWriter.Close();
                        }

                        ServicePointManager.Expect100Continue = true;
                        //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                        try
                        {
                            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                            {
                                if (response.StatusCode == HttpStatusCode.Accepted)
                                {
                                    using (Stream responseStream = response.GetResponseStream())
                                    {
                                        StreamReader reader = new StreamReader(responseStream, Encoding.UTF8);
                                        jsonresponse = reader.ReadToEnd();
                                        zeus3derequest = MapperManager.Get_Ack3DERequest(zeus3derequest, jsonresponse);
                                    }
                                }
                            }
                            //Call.ErrorStatus = false;
                        }
                        catch (Exception aEx)
                        {
                            Logging.Exception("JsonManager.PostZeus3DERequest().TargetSite: " + aEx.TargetSite.ToString());
                            Logging.Exception("JsonManager.PostZeus3DERequest().Message: " + aEx.Message);
                            Logging.Exception("JsonManager.PostZeus3DERequest().StackTrace: " + aEx.StackTrace);
                        }
                       
                    }
                    catch (WebException ex)
                    {
                        WebResponse errorResponse = ex.Response;
                        using (Stream responseStream = errorResponse.GetResponseStream())
                        {
                            StreamReader reader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8"));
                            jsonresponse = reader.ReadToEnd();
                            zeus3derequest = MapperManager.Get_AckErrortoZeus3DERequest(zeus3derequest, jsonresponse);
                        }
                        //Call.ErrorStatus = true;
                        //Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                    }
                }
                //Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Logging.Exception("PostJson() Zeus3DERequest", ex);

                // Call.ErrorStatus = true;
                // Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            //Feedback.CallStackList.Add(Call);
            return zeus3derequest;
        }

        

        public static Response GetJson(Logging.LoggerName loggerName, string url)
        {
            Logging.LogFile = loggerName;
            Logging.Info("GetJson() json");
            string jsonresponse = string.Empty;
            Response _return = new Response();
            try
            {
                MemoryStream memoryStream = new MemoryStream();
                string responseData = string.Empty;
                Crypto crypto = new Crypto();

                ServicePointManager.ServerCertificateValidationCallback +=
               (se, cert, chain, sslerror) =>
               {
                   return true;
               };

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/json; charset=utf-8";

                string encryptedToken = ServerConfiguration.Token;
                string token = crypto.Decrypt(encryptedToken);
                string bearerKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings["BearerKey"]) == true ? "Bearer" : ConfigurationManager.AppSettings["BearerKey"].ToString();//Added for PXP-18321 
                if (!string.IsNullOrEmpty(token))
                {
                    httpWebRequest.Headers.Add("Authorization", bearerKey + token);
                    using (HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse())
                    {
                        if (response.StatusCode == HttpStatusCode.OK)
                        {                                                  
                            using (StreamReader reader =new StreamReader(response.GetResponseStream()))
                            {                                
                                jsonresponse = reader.ReadToEnd();                               
                            }
                            _return = Serializer.Deserialize<Response>(jsonresponse);                                                                    
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("GetJson() URL# " + url, ex);
            }
            return _return;
        }

        public static byte[] ReadToEnd(System.IO.Stream stream)
        {
            long originalPosition = 0;

            if (stream.CanSeek)
            {
                originalPosition = stream.Position;
                stream.Position = 0;
            }

            try
            {
                byte[] readBuffer = new byte[4096];

                int totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = stream.Read(readBuffer, totalBytesRead, readBuffer.Length - totalBytesRead)) > 0)
                {
                    totalBytesRead += bytesRead;

                    if (totalBytesRead == readBuffer.Length)
                    {
                        int nextByte = stream.ReadByte();
                        if (nextByte != -1)
                        {
                            byte[] temp = new byte[readBuffer.Length * 2];
                            Buffer.BlockCopy(readBuffer, 0, temp, 0, readBuffer.Length);
                            Buffer.SetByte(temp, totalBytesRead, (byte)nextByte);
                            readBuffer = temp;
                            totalBytesRead++;
                        }
                    }
                }

                byte[] buffer = readBuffer;
                if (readBuffer.Length != totalBytesRead)
                {
                    buffer = new byte[totalBytesRead];
                    Buffer.BlockCopy(readBuffer, 0, buffer, 0, totalBytesRead);
                }
                return buffer;
            }
            finally
            {
                if (stream.CanSeek)
                {
                    stream.Position = originalPosition;
                }
            }
        }

        // was Commented Before
        //public static bool PostJsonAsync(string json, Zeus3DERequest zeus3derequest)
        //{
        //    string _URL = ConfigurationManager.AppSettings["endpoint3de"];
        //    string _RequestURI = "";
        //    try
        //    {
        //        using (var client = new HttpClient())
        //        {
        //            client.BaseAddress = new Uri(_URL);
        //            client.DefaultRequestHeaders.Accept.Clear();

        //            // Add an Accept header for JSON format.
        //            client.DefaultRequestHeaders.Accept.Add(
        //            new MediaTypeWithQualityHeaderValue("application/json"));

        //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //            //Make a JSON Async call.
        //            HttpResponseMessage response = client.PostAsync(_RequestURI, zeus3derequest).Result;  // Blocking call!

        //            //Check if the Post was successful
        //            if (response.StatusCode == HttpStatusCode.OK)
        //            {
        //                var temp = response.Content.ReadAsync<RootObject>();
        //                if (temp.Result.isSuccess)
        //                {
        //                    JobLog.InfoFormat("API Call Success with Message: {0}", temp.Result.message);
        //                    return true;
        //                }
        //                else
        //                {
        //                    JobLog.InfoFormat("API Call Failure with Message: {0}", temp.Result.message);
        //                    InsertAPICallLog(mbcapiobj.MBCAPICallListID, Convert.ToInt32(mbcapiobj.UniqueID), temp.Result.message);

        //                    return false;
        //                }
        //            }

        //            //Connection Failed
        //            else
        //            {
        //                JobLog.ErrorFormat("API Connection Failed with Status code: {0}", response.StatusCode);
        //                throw new MBCAPIException("MBC API Call Failed", APIErrorCode.APIConnectionFailed);

        //            }
        //        }
        //    }

        //    catch (Exception exc)
        //    {
        //        JobLog.ErrorFormat("A {0} has occurred while making an API call: {1}", exc.GetType().Name, exc.Message);
        //        JobLog.ErrorFormat("Stack Trace: {0}", exc.StackTrace);
        //        throw new MBCAPIException("MBC API Call Failed", exc.InnerException, APIErrorCode.APIResponseFailure);
        //    }
        //}
    }
}
