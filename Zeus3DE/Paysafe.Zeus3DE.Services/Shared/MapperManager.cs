using CommonUtility;
using Paysafe.Zeus3DE.Data;
using Paysafe.Zeus3DE.Model;
using Paysafe.Zeus3DE.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Services
{
    public static class MapperManager
    {
        //public static RequestOut Get_3DERequest(Request request, int runID)
        //{
        //    Logging.Info("MapperManager.Get_3DERequest()");
        //    RequestOut _request = new RequestOut();
        //    try
        //    {
        //        _request.merchantReferenceId = request.merchantReferenceId;
        //        _request.runId = runID;
        //        _request.salesAgent = request.salesAgent;
        //        _request.callbackUrl = request.callbackUrl;
        //        _request.bankInformation = request.bankInformation;
        //        _request.businessInformation = request.businessInformation;
        //        _request.businessOwners = request.businessOwners;
        //        _request.vendorSearches = request.vendorSearches;
        //        _request.tenantInformation = request.tenantInformation;
        //        _request.underwritingAgent = request.underwritingAgent;
        //    }
        //    catch (Exception ex)
        //    {
        //        Logging.Exception("MapperManager.Get_3DERequest() ZID " + request.merchantReferenceId, ex);
        //    }
        //    return _request;
        //}

        public static Zeus3DERequest Get_3DERequest(RequestData request, string jsonRequest)
        {
            // Logging.LogFile = Logging.LoggerName.Zeus3DERestServiceRequest;
            Logging.Info("MapperManager.Get_3DERequest()");

            Zeus3DERequest _Request = new Zeus3DERequest();
            try
            {
                _Request.JsonRequest = jsonRequest;
                _Request.ZID = Convert.ToInt32(request.merchantReferenceId);
                _Request.MultiLinkDecisionId = Convert.ToInt32(request.multiLinkDecisionId);
                _Request.RequestSentBy = "Zeus3DE"; //replace it with username                              
            }
            catch (Exception ex)
            {
                Logging.Exception("MapperManager.Get_3DERequest() ZID# " + request.merchantReferenceId, ex);
            }
            return _Request;
        }

        public static Zeus3DERequest Get_Ack3DERequest(Zeus3DERequest zeus3DERequest, string jsonAcknowledgement)
        {
            Logging.Info("MapperManager.Get_Ack3DERequest()");
            try
            {
                //JavaScriptSerializer serializer = new JavaScriptSerializer();
                SuccessResponse ackObject = ServiceManager.Serializer.Deserialize<SuccessResponse>(jsonAcknowledgement);

                zeus3DERequest.AcknowledgeReceivedDate = System.DateTime.Now;
                zeus3DERequest.DateUpdated = System.DateTime.Now;
                zeus3DERequest.RequestMessage = ackObject.message;
                zeus3DERequest.RequestStatusCode = (int)Constants.RequestStatus.Accepted;
                zeus3DERequest.JsonAcknowledgement = jsonAcknowledgement;
            }
            catch (Exception ex)
            {
                Logging.Exception("MapperManager.Get_Ack3DERequest() ZID " + zeus3DERequest.ZID, ex);
            }
            return zeus3DERequest;
        }

        public static Zeus3DERequest Get_AckErrortoZeus3DERequest(Zeus3DERequest zeus3DERequest, string jsonAcknowledgement)
        {
            Logging.Info("MapperManager.Get_AckErrortoZeus3DERequest()");
            try
            {
                ErrorResponse ackErrorObject = ServiceManager.Serializer.Deserialize<ErrorResponse>(jsonAcknowledgement);
                zeus3DERequest.AcknowledgeReceivedDate = System.DateTime.Now;
                zeus3DERequest.DateUpdated = System.DateTime.Now;
                zeus3DERequest.RequestMessage = ackErrorObject.error.message;
                zeus3DERequest.RequestStatusCode = (int)Constants.RequestStatus.InternalError;  //TO DO  - Change it from constants
                zeus3DERequest.JsonAcknowledgement = jsonAcknowledgement;

            }
            catch (Exception ex)
            {
                Logging.Exception("MapperManager.Get_AckErrortoZeus3DERequest() ZID " + zeus3DERequest.ZID, ex);
            }
            return zeus3DERequest;
        }

        public static Zeus3DEResponse Get_3DEResponse(Response responseData, string jsonResponse)
        {
            Logging.Info("Mapping.Get_3DEResponse()");
            Zeus3DEResponse zeus3DEResponse = new Zeus3DEResponse();

            try
            {
                zeus3DEResponse.JsonResponse = jsonResponse;
                zeus3DEResponse.ZID = Convert.ToInt32(responseData.merchantReferenceId);
                zeus3DEResponse.RequestID = ServiceManager.GetRequestId(responseData);
                zeus3DEResponse.VolumeLevel = responseData.volume;
                zeus3DEResponse.RunID = responseData.runId;
                zeus3DEResponse.ResponseMessage = responseData.status;
                zeus3DEResponse.PCILevel =Convert.ToInt32(responseData.pciLevel);

                /*Added by Chandra for PXP-2716 - receive the new fields aggregated cc/ach monthly volumes and YTD volume from response Json*/
                zeus3DEResponse.AggregatedCCVolume = CommonUtility.Util.if_dec(responseData.aggregatedCcVolume,0M);
                zeus3DEResponse.AggregatedACHVolume = CommonUtility.Util.if_dec(responseData.aggregatedAchVolume,0M);
                zeus3DEResponse.AggregatedYTDVolume = CommonUtility.Util.if_dec(responseData.aggregatedYtdVolume,0M);
                /******** end of PXP-2716 **************/

                switch (responseData.status.ToUpper())
                {
                    case Constants.RESPONSE_STATUS_CU_APPROVED:
                        zeus3DEResponse.ResponseStatusCode = (int)Constants.ResponseStatus.cu_approved;
                        break;
                    case Constants.RESPONSE_STATUS_CU_RECEIVED:
                        zeus3DEResponse.ResponseStatusCode = (int)Constants.ResponseStatus.cu_received;
                        break;
                    case Constants.RESPONSE_STATUS_CU_DECLINED:
                        zeus3DEResponse.ResponseStatusCode = (int)Constants.ResponseStatus.cu_declined;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("Mapping.Get_3DEResponse() ZID " + responseData.merchantReferenceId, ex);
            }
            return zeus3DEResponse;
        }

        public static Zeus3DECaseNote Get_CaseNote(string jsonResponse, Response responseData)
        {
            Logging.Info("MapperManager.Get_CaseNote()");
            Zeus3DECaseNote _CaseNote = new Zeus3DECaseNote();
            try
            {
                _CaseNote.ZID = Convert.ToInt32(responseData.merchantReferenceId);
                _CaseNote.CaseNote = responseData.content;
                _CaseNote.Category = responseData.category;
                _CaseNote.UserName = responseData.userId;

                DateTime clientDT = DateTime.MinValue;
                if (DateTime.TryParse(responseData.timestamp, out clientDT))
                    _CaseNote.CaseNoteTimeStamp = clientDT.ConvertUserTimeToPST(TimeZones.UTC);
            }
            catch (Exception ex)
            {
                Logging.Exception("MapperManager.Get_CaseNote() ZID# " + _CaseNote.ZID, ex);
            }
            return _CaseNote;
        }

        public static Zeus3DECaseAction Get_CaseAction(string jsonResponse, Response responseData)
        {
            Logging.Info("MapperManager.Get_CaseAction()");
            Zeus3DECaseAction _CaseAction = new Zeus3DECaseAction();
            try
            {

                _CaseAction.ZID = Convert.ToInt32(responseData.merchantReferenceId);

                switch (responseData.status.ToUpper())
                {
                    case Constants.RESPONSE_STATUS_CU_APPROVED:
                        _CaseAction.StatusUID = Guid.Parse(Constants.CU_APPROVE);
                        _CaseAction.ResponseStatusCode = (int)Constants.ResponseStatus.cu_approved;
                        break;
                    case Constants.RESPONSE_STATUS_CU_DECLINED:
                        _CaseAction.StatusUID = Guid.Parse(Constants.CU_DECLINED);
                        _CaseAction.ResponseStatusCode = (int)Constants.ResponseStatus.cu_declined;
                        break;
                    default:
                        break;
                }
                _CaseAction.IsManualOverride = responseData.isManualOverride;
                _CaseAction.UserName = responseData.userId;
                _CaseAction.DateUpdated = System.DateTime.Now;

                DateTime clientDT = DateTime.MinValue;
                if (DateTime.TryParse(responseData.timestamp, out clientDT))
                    _CaseAction.CaseActionTimeStamp = clientDT.ConvertUserTimeToPST(TimeZones.UTC);
            }
            catch (Exception ex)
            {
                Logging.Exception("MapperManager.Get_CaseAction() ZID# " + _CaseAction.ZID, ex);
            }
            return _CaseAction;
        }
    }
}
