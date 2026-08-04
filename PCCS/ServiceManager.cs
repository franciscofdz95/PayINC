using Newtonsoft.Json;
using PaymentXP.PCCS.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using CommonUtility.Logging;

namespace PaymentXP.PCCS
{
    internal static class ServiceManager
    {
        #region GET
        internal static async Task<ProcessEntity<T>> HttpGet<T>(this PCCSClient Client, string ActionName, Dictionary<string, string> Parameters = null)
        {
            ProcessEntity<T> _return = new ProcessEntity<T>();
            try
            {
                string ParameterString = string.Empty;
                if (Parameters != null)
                {
                    // ParameterString = Parameters.Count > 0 ? "?" : string.Empty;
                    foreach (var _info in Parameters)
                    {
                        ParameterString += _info.Value.ToString() + "&";
                    }
                    ParameterString = ParameterString.TrimEnd('&');
                }
                string url = string.Format(CultureInfo.InvariantCulture, "{0}{1}", ActionName, ParameterString);

                using (var httpClient = new HttpClient())
                {
                    httpClient.Configure(Client.Config);
                    try
                    {
                        //to fix job on the server Running
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                        var response = await httpClient.GetAsync(url);
                        _return = response.ProcessResponse<T>().GetAwaiter().GetResult();
                    }
                    catch (Exception ex)
                    {
                        Log.Error("Http Client Exception HttpGet() " + ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Exception("Exception HttpGet() ", ex);
                _return.Exception = new InvalidOperationException("HttpGet did not run successfully or response parse error occurred", ex);
            }
            return _return;

        }
        #endregion

        #region POST
        internal static Task<ProcessEntity<T>> HttpPost<T>(this PCCSClient Client, string ActionName, T model)
        {
            return HttpPost<T, T>(Client, ActionName, model);
        }
        internal static async Task<ProcessEntity<T>> HttpPost<T, TT>(this PCCSClient Client, string ActionName, TT model)
        {
            ProcessEntity<T> _return = new ProcessEntity<T>();
            try
            {
                var jsonSerializerSettings = new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };
                var content = new StringContent(
                    JsonConvert.SerializeObject(model, jsonSerializerSettings), UnicodeEncoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    httpClient.Configure(Client.Config);
                    try
                    {
                        //to fix job on the server Running
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                        var response = await httpClient.PostAsync(ActionName, content);
                        _return = response.ProcessResponse<T>().GetAwaiter().GetResult();
                        if (Client.Config.IsEnabledPragmaHeaders)
                        {
                            Log.Info("Request.Headers ==> " + httpClient.DefaultRequestHeaders.ToString());
                            Log.Info("Response.RequestMessage.Headers ==> " + response.RequestMessage.Headers.ToString());
                            Log.Info("Response.Headers ==> " + response.Headers.ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Exception("Http Client Exception HttpPost() ", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Exception("Exception HttpPost() ", ex);
                _return.ErrorMessage = ex.Message;
                if (ex.InnerException is TimeoutException)
                {
                    _return.Exception = new TimeoutException("PostAsync TimeoutException", ex.InnerException);
                }
                else if (ex is TaskCanceledException)
                {
                    if ((ex as TaskCanceledException).CancellationToken == null || (ex as TaskCanceledException).CancellationToken.IsCancellationRequested == false)
                    {
                        //
                    }
                    _return.Exception = new TaskCanceledException("PostAsync TaskCanceledException", ex.InnerException);
                }
                else
                {
                    _return.Exception = new InvalidOperationException("PostAsync did not run successfully or response parse error occurred", ex.InnerException);
                }
            }
            return _return;
        }


        internal static ProcessEntity<T> SyncHttpPost<T, TT>(this PCCSClient Client, string ActionName, TT model)
        {
            ProcessEntity<T> _return = new ProcessEntity<T>();
            try
            {
                //to fix job on the server Running
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                string baseUrl = Client.Config.ApiBaseUrl + ActionName;

                var httpWebRequest = WebRequest.CreateHttp(baseUrl);
                httpWebRequest.ContentType = "application/json; charset=utf-8";
                httpWebRequest.Method = "POST";
                httpWebRequest.Headers.Add("Authorization", string.Format(CultureInfo.InvariantCulture, "bearer {0}", Client.Config.Token));
                //var content = new StringContent(
                //        JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                //        Encoding.UTF8,
                //        "application/json");

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = JsonConvert.SerializeObject(model);
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var responseText = streamReader.ReadToEnd();
                    _return.ResponseJson = responseText;
                }
            }
            catch (Exception ex)
            {
                _return.ErrorMessage = ex.Message;
                if (ex.InnerException is TimeoutException)
                {
                    _return.Exception = new TimeoutException("PostAsync TimeoutException", ex.InnerException);
                }
                else if (ex is TaskCanceledException)
                {
                    if ((ex as TaskCanceledException).CancellationToken == null || (ex as TaskCanceledException).CancellationToken.IsCancellationRequested == false)
                    {
                        //
                    }
                    _return.Exception = new TaskCanceledException("PostAsync TaskCanceledException", ex.InnerException);
                }
                else
                {
                    _return.Exception = new InvalidOperationException("PostAsync did not run successfully or response parse error occurred", ex.InnerException);
                }
            }
            return _return;
        }

        #endregion


        #region PUT
        internal static Task<ProcessEntity<T>> HttpPut<T>(this PCCSClient Client, string ActionName, T model)
        {
            return PutAsync<T, T>(Client, ActionName, model);
        }
        internal static Task<ProcessEntity<T>> HttpPut<T, TT>(this PCCSClient Client, string ActionName, TT model)
        {
            return PutAsync<T, TT>(Client, ActionName, model);
        }
        private static async Task<ProcessEntity<T>> PutAsync<T, TT>(this PCCSClient Client, string ActionName, TT model)
        {
            ProcessEntity<T> _return = new ProcessEntity<T>();
            try
            {
                var jsonSerializerSettings = new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };
                var content = new StringContent(
                    JsonConvert.SerializeObject(model, jsonSerializerSettings), UnicodeEncoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    httpClient.Configure(Client.Config);
                    //to fix job on the server Running
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                    var response = await httpClient.PutAsync(ActionName, content);
                    _return = await response.ProcessResponse<T>().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _return.Exception = new InvalidOperationException("PutAsync did not run successfully or response parse error occurred", ex);
            }
            return _return;
        }
        #endregion

        #region DELETE
        internal static async Task<ProcessEntity<T>> DeleteSync<T, TT>(this PCCSClient Client, string ActionName, Dictionary<string, string> Parameters = null)
        {
            ProcessEntity<T> _return = new ProcessEntity<T>();
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Configure(Client.Config);
                    //to fix job on the server Running
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    var content = new FormUrlEncodedContent(Parameters);
                    var response = await httpClient.DeleteAsync(string.Format(CultureInfo.InvariantCulture, ActionName, content));
                    _return = await response.ProcessResponse<T>().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _return.Exception = new InvalidOperationException("DeleteSync did not run successfully or response parse error occurred", ex);
            }
            return _return;
        }
        #endregion

    }
}
