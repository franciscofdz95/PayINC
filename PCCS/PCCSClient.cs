using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.BusinessObjects;
using PaymentXP.PCCS.Models;
using CommonUtility.Logging;
using Newtonsoft.Json;
using System.Net.Http;

namespace PaymentXP.PCCS
{
    public class PCCSClient : IPCCSClient
    {
        public PCCSConfig Config { get; private set; }
        public bool IsValidConfig { get; private set; }
        public bool IsValidRequest { get; private set; }

        internal PCCSRequestData Request { get; private set; }

        public PCCSClient()
        {
            Config = new PCCSConfig();
            IsValidConfig = Config.IsValid();
            Log.LogFile = Log.LoggerName.PCCS;
        }

        public async Task RetryPostPCCS()
        {
            Log.LogFile = Log.LoggerName.PCCS_RetryJob;
            Log.Info(" Starting RetryPostPCCS()");
            // Get http Request from DB 
            PCCSFacade pccsfacade = new PCCSFacade();
            ProcessEntity<PCCSResponseData> _Response = new ProcessEntity<PCCSResponseData>();
            IEnumerable<HttpRequest> _requestList = pccsfacade.GetRetryPCCSConsent();
            if (_requestList.Count() > 0)
            {
                foreach (HttpRequest httprequest in _requestList)
                {
                    try
                    {
                        httprequest.RequestUri = Config.ApiBaseUrl + Config.PostAPI;
                        httprequest.RetryCount += 1;
                        httprequest.UpdatedBy = "Retry Job";
                        httprequest.DateRetryLastModified = DateTime.Now;
                        httprequest.HttpMethod = "POST";
                        Log.Info("pccsConsentLogId= " + httprequest.PCCSConsentLogId);
                        Log.Info("HttpMethod " + httprequest.HttpMethod);
                        Log.Info("RequestUri to " + httprequest.RequestUri);

                        var options = new JsonSerializerSettings()
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };
                        this.Request = JsonConvert.DeserializeObject<PCCSRequestData>(httprequest.RequestJson, options);
                        Log.Info("Json Request " + httprequest.RequestJson);
                        //Add Log
                        httprequest.PCCSConsentLogId = AddPostRequestLog(this.Request, httprequest);
                        // New Post to PCCS 
                        _Response = await this.HttpPost<PCCSResponseData, PCCSRequestData>(Config.PostAPI, this.Request);

                        Log.Info("Json Response " + _Response.ResponseJson);
                        switch (_Response.StatusCode)
                        {
                            case System.Net.HttpStatusCode.OK:         //200
                            case System.Net.HttpStatusCode.BadRequest: //400
                                httprequest.IsRetry = false;
                                break;
                            default:
                                httprequest.IsRetry = true;
                                break;
                        }
                        if (_Response.Data != null)
                        {
                            if (_Response.Data.ResponseError != null)
                                Log.Error("Json Response Error: " + JsonConvert.SerializeObject(_Response.Data.ResponseError));
                        }
                        else
                        {
                            Log.Warn("Response Data is NULL");
                        }

                        UpdateResponse(_Response.Data, httprequest, (HttpResponse)_Response);
                    }
                    catch (Exception ex)
                    {
                        Log.Exception("Exception RetryPostPCCS() PCCSConsentLogId " + httprequest.PCCSConsentLogId, ex);
                    }
                }
            }
            else
                Log.Warn("There is no Retry Request Jobs to run");

            Log.Info(" Ending RetryPostPCCS()", true);
        }

        public async Task<bool> PostPCCS(CreditCardTransaction CTrans, string CreatedBy)
        {
            try
            {
                Log.Info("Starting PostPCCS()");
                this.Request = CTrans.CreatePCCSRequest();
                // this.IsValidRequest = this.Request.IsValid();

                HttpRequest httprequest = new HttpRequest(Config.ApiBaseUrl + Config.PostAPI, "POST", CreatedBy, this.Request);

                Log.Info("pccsConsentLogId= " + httprequest.PCCSConsentLogId);
                Log.Info("RequestUri to " + httprequest.RequestUri);
                Log.Info("Json Request " + httprequest.RequestJson);
                //Id
                httprequest.Id = AddPostRequest(this.Request, httprequest);
                //Log Id
                httprequest.PCCSConsentLogId = AddPostRequestLog(this.Request, httprequest);
                ProcessEntity<PCCSResponseData> _Response = await this.HttpPost<PCCSResponseData, PCCSRequestData>(Config.PostAPI, this.Request);
                Log.Info("Json StatusCode " + _Response.StatusCode.ToString() + " Response" + _Response.ResponseJson);
                switch (_Response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK:         //200
                    case System.Net.HttpStatusCode.BadRequest: //400
                        httprequest.IsRetry = false;
                        break;
                    default:
                        httprequest.IsRetry = true;
                        break;
                }
                if (_Response.Data != null)
                {
                    httprequest.IsRetry = false;
                    if (_Response.Data.ResponseError != null)
                    {
                        Log.Error("Json Response Error: " + JsonConvert.SerializeObject(_Response.Data.ResponseError));
                    }
                }
                else
                {
                    httprequest.IsRetry = true;
                    Log.Warn("Response Data is NULL");
                }
                UpdateResponse(_Response.Data, httprequest, (HttpResponse)_Response);

                Log.Info("Ending PostPCCS()", true);
                return true;
            }
            catch (Exception ex)
            {
                Log.Exception("Exception PostPCCS() ", ex);
                return false;
            }
        }

        public PCCSResponseData GetPCCS(string Id, string CreatedBy)
        {
            PCCSResponseData _return = new PCCSResponseData();
            try
            {
                Log.Info("Starting GetPCCS()");
                HttpRequest httprequest = new HttpRequest(Config.ApiBaseUrl + Config.GetAPI, "GET", CreatedBy, this.Request);

                PCCSRequestData requestData = new PCCSRequestData() { consentId = Id };
                httprequest.PCCSConsentLogId = AddGetRequestLog(requestData, httprequest);
                Log.Info("pccsConsentLogId= " + httprequest.PCCSConsentLogId);
                Log.Info("RequestUri to " + httprequest.RequestUri);
                Log.Info("Get ConsentId " + Id);
                ProcessEntity<PCCSResponseData> _Response = this.HttpGet<PCCSResponseData>(Config.GetAPI, new Dictionary<string, string>() { { "Id", Id } }).GetAwaiter().GetResult();
                Log.Info("Json Response " + _Response.ResponseJson);
                if (_Response.Data != null)
                {
                    if (_Response.Data.ResponseError != null)
                    {
                        Log.Error("Json Response Error: " + JsonConvert.SerializeObject(_Response.Data.ResponseError));
                    }
                }
                else
                {
                    Log.Warn("Response Data is NULL");
                }

                UpdateResponse(_Response.Data, httprequest, (HttpResponse)_Response);
                _return = _Response.Data;
            }
            catch (Exception ex)
            {
                Log.Exception("Exception GetPCCS() ", ex);
            }
            Log.Info("Ending GetPCCS()", true);
            return _return;
        }

        //added new method where we will use PCCSConsent table ID and also the Consent ID
        public PCCSResponseData GetPCCS(string ConsentId, string CreatedBy, int PCCSConsentID)
        {
            PCCSResponseData _return = new PCCSResponseData();
            try
            {
                Log.Info("Starting GetPCCS()");

                PCCSRequestData requestData = new PCCSRequestData() { consentId = ConsentId };

                HttpRequest httprequest = new HttpRequest(Config.ApiBaseUrl + Config.GetAPI, "GET", CreatedBy, requestData);
                httprequest.ConsentID = ConsentId;
                httprequest.Id = PCCSConsentID;

                httprequest.PCCSConsentLogId = AddGetRequestLog(requestData, httprequest);
                Log.Info("pccsConsentLogId= " + httprequest.PCCSConsentLogId);
                Log.Info("RequestUri to " + httprequest.RequestUri);
                Log.Info("Get ConsentId " + ConsentId);
                ProcessEntity<PCCSResponseData> _Response = this.HttpGet<PCCSResponseData>(Config.GetAPI, new Dictionary<string, string>() { { "Id", ConsentId } }).GetAwaiter().GetResult();
                Log.Info("Json Response " + _Response.ResponseJson);
                if (_Response.Data != null)
                {
                    if (_Response.Data.ResponseError != null)
                    {
                        Log.Error("Json Response Error: " + JsonConvert.SerializeObject(_Response.Data.ResponseError));
                    }
                }
                else
                {
                    Log.Warn("Response Data is NULL");
                }

                UpdateResponse(_Response.Data, httprequest, (HttpResponse)_Response);
                _return = _Response.Data;
            }
            catch (Exception ex)
            {
                Log.Exception("Exception GetPCCS() ", ex);
            }
            Log.Info("Ending GetPCCS()", true);
            return _return;
        }

        private void UpdateResponse(PCCSResponseData ResponseData, HttpRequest HttpRequest, HttpResponse HttpResponse)
        {
            Log.Info("UpdateResponse()");
            try
            {
                PCCSFacade pccsfacade = new PCCSFacade();

                Log.Info("DB UpdatePCCSConsent()");
                pccsfacade.UpdatePCCSConsent(ResponseData, HttpRequest, ((Int32)HttpResponse.StatusCode).ToString());

                Log.Info("DB UpdatePCCSConsentLog()");
                pccsfacade.UpdatePCCSConsentLog(HttpRequest, HttpResponse);
            }
            catch (Exception ex)
            {
                Log.Exception("Exception UpdateResponse() ", ex);
            }
        }
        private int AddPostRequest(PCCSRequestData RequestData, HttpRequest HttpRequest)
        {
            int _return = 0;
            try
            {
                Log.Info("AddPostRequest() =");
                PCCSFacade pccsfacade = new PCCSFacade();
                Log.Info("DB AddPCCSConsent() ");
                _return = pccsfacade.AddPCCSConsent(RequestData, HttpRequest);
            }
            catch (Exception ex)
            {
                Log.Exception("Exception AddPostRequest() ", ex);
            }
            return _return;
        }
        private int AddPostRequestLog(PCCSRequestData RequestData, HttpRequest HttpRequest)
        {
            int _return = 0;
            try
            {
                Log.Info("AddPostRequestLog() =");
                PCCSFacade pccsfacade = new PCCSFacade();
                Log.Info("DB AddPCCSConsentLog() ");
                _return = pccsfacade.AddPCCSConsentLog(RequestData, HttpRequest);
            }
            catch (Exception ex)
            {
                Log.Exception("Exception AddPostRequestLog() ", ex);
            }
            return _return;
        }

        private int AddGetRequestLog(PCCSRequestData RequestData, HttpRequest HttpRequest)
        {
            int _return = 0;
            try
            {
                Log.Info("AddGetRequest()");
                int pccsConsentId = 0;
                PCCSFacade pccsfacade = new PCCSFacade();
                Log.Info("DB AddPCCSConsentLog() ");
                _return = pccsfacade.AddPCCSConsentLog(RequestData, HttpRequest);
            }
            catch (Exception ex)
            {
                Log.Exception("Exception AddGetRequest() ", ex);
            }
            return _return;
        }

    }
}
