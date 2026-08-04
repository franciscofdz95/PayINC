using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using CommonUtility;
using Paysafe.Zeus3DE.Data;
using Paysafe.Zeus3DE.Model;
using Paysafe.Zeus3DE.Util;
using Newtonsoft.Json;
using Zeus3DERestService.Model;
using System.Reflection;
using System.ComponentModel;

namespace Paysafe.Zeus3DE.Services
{
    /// <summary>
    /// Service manager That is responsible for shared functions , log & trace all Method Call and their status
    /// </summary>
    public static class ServiceManager
    {
        #region Members
        #region Zeus3DE Services
        public static Zeus3DERequestService Request = new Zeus3DERequestService();
        private static Zeus3DEResponseService Response = new Zeus3DEResponseService();

        private static Zeus3DEVendorResponseService VendorResponse = new Zeus3DEVendorResponseService();
        private static Zeus3DEVendorReportService VendorReport = new Zeus3DEVendorReportService();

        private static ZeusMerchantAppService MerchantApp = new ZeusMerchantAppService();
        private static ZeusStatusHistoryService StatusHistory = new ZeusStatusHistoryService();

        private static ZeusRoleDocumentService RoleDocument = new ZeusRoleDocumentService();
        private static DocumentService Doc = new DocumentService();

        private static Zeus3DECaseNoteService CaseNote = new Zeus3DECaseNoteService();
        private static ZeusMerchantUWNotesService Note = new ZeusMerchantUWNotesService();
        private static Zeus3DECaseActionService Action = new Zeus3DECaseActionService();
        private static ZeusUWMerchantCheckListService CheckList = new ZeusUWMerchantCheckListService();

        private static Zeus3DECaseActionService CaseAction = new Zeus3DECaseActionService();
        #endregion

        public static JavaScriptSerializer Serializer = new JavaScriptSerializer();
        private static Feedback Feedback = new Feedback();
        private static CallStack Call = new CallStack();

        private static bool CheckManualOverride
        {
            get
            {
                try
                {
                    bool test = false;
                    Boolean.TryParse(ConfigurationManager.AppSettings["Check_ManualOverride"].ToString(), out test);
                    return test;
                }
                catch
                {
                    return false;
                }
            }
        }

        #endregion

        #region Mapper Methods

        public static List<Zeus3DEVendorResponse> MaptoZeus3DEVendorResponse(string jsonResponse, int responseID, Response responseData)
        {
            //Logging.LogFile = Logging.LoggerName.Zeus3DERestServiceResponse;
            Logging.Info("MaptoZeus3DEVendorResponse() 3DE_RESPONSE ID# " + responseID);
            int counter = 0;
            Call = new CallStack() { ActionName = "MaptoZeus3DEVendorResponse()", ErrorStatus = false };
            List<Zeus3DEVendorResponse> Zeus3DEVendorResponses = new List<Zeus3DEVendorResponse>();
            try
            {
                foreach (VendorSearch vendorSearch in responseData.vendorSearches)
                {
                    Zeus3DEVendorResponse zeus3DEVndrResp = new Zeus3DEVendorResponse();
                    CallStack ChildCall = new CallStack() { ActionName = "Adding Vendor Responses ZID# " + responseData.merchantReferenceId + " 3DE_RESPONSE ID# " + responseID };

                    try
                    {
                        zeus3DEVndrResp.ZID = Convert.ToInt32(responseData.merchantReferenceId);
                        zeus3DEVndrResp.ResponseID = responseID;
                        zeus3DEVndrResp.StatusDetail = vendorSearch.statusDetail;

                        //Get 3DEVendorID from vendor name
                        zeus3DEVndrResp.VendorID = Get3DEVendorID(vendorSearch.name);

                        //Get 3DERequestStatusID from vendor status
                        zeus3DEVndrResp.VendorResponseStatusID = Get3DEVendorResponseStatusID(vendorSearch.status);

                        Logging.Info("Adding Vendor Responses ZID# " + responseData.merchantReferenceId + " 3DE_RESPONSE ID# " + responseID + " VENDOR_ID# " + zeus3DEVndrResp.VendorID + " " + responseData.vendorSearches[counter].name);

                        ChildCall.ActionName += " VENDOR_ID# " + zeus3DEVndrResp.VendorID + " " + responseData.vendorSearches[counter].name;

                        Zeus3DEVendorResponses.Add(zeus3DEVndrResp);

                        ChildCall.ErrorStatus = zeus3DEVndrResp.VendorResponseStatusID > 0 ? false : true;
                    }
                    catch (Exception ex)
                    {
                        Call.ErrorStatus = true;
                        ChildCall.ErrorStatus = true;
                        ChildCall.ErrorMessage.Add(ErrorService.GetError("", ex));
                    }
                    counter++;
                    Feedback.CallStackList.Add(ChildCall);
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("MaptoZeus3DEVendorResponse 3DE_RESPONSE ID# " + responseID + " ZID# " + responseData.merchantReferenceId, ex);

                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            Feedback.CallStackList.Add(Call);
            return Zeus3DEVendorResponses;
        }

        public static List<Zeus3DEVendorReport> MaptoZeus3DEVendorReport(string jsonResponse, List<Zeus3DEVendorResponse> vendorResponses, Response responseData)
        {
            int counter = 0;
            //Logging.LogFile = Logging.LoggerName.Zeus3DERestServiceResponse;
            Logging.Info("MaptoZeus3DEVendorReport()");
            Call = new CallStack() { ActionName = "MaptoZeus3DEVendorReport()", ErrorStatus = false };
            List<Zeus3DEVendorReport> Zeus3DEVendorReports = new List<Zeus3DEVendorReport>();
            try
            {
                foreach (Zeus3DEVendorResponse vndrResp in vendorResponses)
                {
                    Zeus3DEVendorReport zues3DEVndrRpt = new Zeus3DEVendorReport();

                    CallStack ChildCall = new CallStack() { ActionName = "Adding Vendor Report ZID# " + responseData.merchantReferenceId + " 3DE_VENDOR_RESPONSEID# " + vndrResp.VendorResponseID + " VENDOR_ID# " + vndrResp.VendorID + " " + responseData.vendorSearches[counter].name };
                    try
                    {
                        zues3DEVndrRpt.ZID = Convert.ToInt32(responseData.merchantReferenceId);
                        zues3DEVndrRpt.VendorResponseID = vndrResp.VendorResponseID;
                        zues3DEVndrRpt.ReportURL = responseData.vendorSearches[counter].report;

                        // Check If Vendor Report and document Doesn't Exist
                        if (!VendorReport.IsExist(zues3DEVndrRpt.ZID, zues3DEVndrRpt.ReportURL ))
                        {
                            if (!String.IsNullOrEmpty(zues3DEVndrRpt.ReportURL) && !zues3DEVndrRpt.ReportURL.Contains("null") && !IsDocumentuploaded(zues3DEVndrRpt.ZID,responseData.vendorSearches[counter].name))
                            {
                                //Download the vendor report
                                DownloadZeus3DEVendorReport(zues3DEVndrRpt.ZID, responseData.vendorSearches[counter].name, zues3DEVndrRpt.ReportURL);

                                Zeus3DEVendorReports.Add(zues3DEVndrRpt);
                                Logging.Info("Adding Vendor Report ZID# " + responseData.merchantReferenceId + " VENDOR_ID# " + vndrResp.VendorID + " " + responseData.vendorSearches[counter].name + "\r\n ReportURL# " + zues3DEVndrRpt.ReportURL);
                            }
                        }
                        else
                        {
                            Logging.Info("Already Exist Not Adding Vendor Report ZID# " + responseData.merchantReferenceId + " VENDOR_ID# " + vndrResp.VendorID + " " + responseData.vendorSearches[counter].name + "\r\n ReportURL# " + zues3DEVndrRpt.ReportURL);
                        }
                        ChildCall.ErrorStatus = String.IsNullOrEmpty(zues3DEVndrRpt.ReportURL) ? true : false;
                    }
                    catch (Exception ex)
                    {
                        Call.ErrorStatus = true;
                        ChildCall.ErrorStatus = true;
                        ChildCall.ErrorMessage.Add(ErrorService.GetError("", ex));
                    }
                    counter++;
                    Feedback.CallStackList.Add(ChildCall);
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("MaptoZeus3DEVendorReport ZID# " + responseData.merchantReferenceId + " " + responseData.vendorSearches[counter].name, ex);

                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            Feedback.CallStackList.Add(Call);
            return Zeus3DEVendorReports;
        }

        public static bool UpdateMerchantStatusFrom3DEResponse(Zeus3DEResponse zeus3DEResponse)
        {
            Logging.Info("UpdateMerchantStatusFrom3DEResponse() ZID " + zeus3DEResponse.ZID);
            Call = new CallStack() { ActionName = "UpdateMerchantStatusFrom3DEResponse()" };
            try
            {
                ZeusMerchantApp zeusMerchantApp = ServiceManager.MerchantApp.GetByZID(zeus3DEResponse.ZID);

                if (!String.IsNullOrEmpty(zeusMerchantApp.UID.ToString()))
                {
                    List<ZeusStatusHistory> zeusStatusHistoryList = ServiceManager.StatusHistory.GetList(zeusMerchantApp.UID).ToList();

                    switch (zeus3DEResponse.ResponseMessage.ToUpper())
                    {
                        case Constants.RESPONSE_STATUS_CU_APPROVED:
                        case Constants.RESPONSE_STATUS_CU_RECEIVED:
                        case Constants.RESPONSE_STATUS_CU_DECLINED:
                        case Constants.RESPONSE_STATUS_CU_3DEDECISION:
                            ZeusStatusHistory zSH = zeusStatusHistoryList.Find(h => (h.StatusUID == Guid.Parse(Constants.CU_APPROVE)) || (h.StatusUID == Guid.Parse(Constants.CU_3DEDECISION)));
                            if (zSH == null)
                                zeusMerchantApp.StatusUID = Guid.Parse(Constants.CU_3DEDECISION);
                            break;
                        default:
                            zeusMerchantApp.StatusUID = Guid.Empty;
                            break;
                    }
                    zeusMerchantApp.UserUpdated = "3DE";
                    ZeusStatusHistory zshPCILevel = zeusStatusHistoryList.Find(h => (h.StatusUID == Guid.Parse(Constants.CU_APPROVE)));
                    if (zshPCILevel == null)
                        zeusMerchantApp.PCILevel = zeus3DEResponse.PCILevel;
                    if (ServiceManager.MerchantApp.Update(zeusMerchantApp))
                        Call.ErrorStatus = false;
                    else
                    {
                        Call.ErrorStatus = true;
                        Call.ErrorMessage.Add(ErrorService.GetError("ServiceManager.MerchantApp.Update() Failed To Update zeusMerchantApp Status From 3DEResponse"));
                    }
                }
                else
                {
                    Call.ErrorStatus = true;
                    Call.ErrorMessage.Add(ErrorService.GetError("ServiceManager.MerchantApp.GetByZID() Failed To Get zeusMerchantApp UID From ZID"));
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("UpdateMerchantStatusFrom3DEResponse ZID " + zeus3DEResponse.ZID, ex);

                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            Feedback.CallStackList.Add(Call);
            return !Call.ErrorStatus;
        }

        public static bool UpdateMerchantStatusFrom3DECaseAction(Response jsonResponse)
        {
            Logging.Info("UpdateMerchantStatusFrom3DECaseAction() ZID " + jsonResponse.merchantReferenceId);
            Call = new CallStack() { ActionName = "UpdateMerchantStatusFrom3DECaseAction()" };
            try
            {
                ZeusMerchantApp zeusMerchantApp = ServiceManager.MerchantApp.GetByZID(Convert.ToInt32(jsonResponse.merchantReferenceId));

                if (CheckManualOverride)
                {
                    if (!String.IsNullOrEmpty(zeusMerchantApp.UID.ToString()))
                    {
                        List<ZeusStatusHistory> zeusStatusHistoryList = ServiceManager.StatusHistory.GetList(zeusMerchantApp.UID).ToList();

                        if ((jsonResponse.isManualOverride) && ((zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_RECEIVED)) || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_RECEIVED_PD))
                                                                                        || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_PENDING)) || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_SUBMITTED_TO_BANK)) || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_BANK_REQUEST))
                                                                                        || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_IN_REVIEW)) || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_APPROVE)) || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_DECLINED))
                                                                                        || (zeusMerchantApp.StatusUID == Guid.Parse(Constants.CU_Withdrawn))))
                        {
                            zeusMerchantApp.StatusUID = Guid.Parse(Constants.CU_3DEDECISION);
                        }
                        // Currently This entire call is disabled but when we re-enable this we need to uncomment below line as well.
                        zeusMerchantApp.UserUpdated = "System";
                        if (ServiceManager.MerchantApp.Update(zeusMerchantApp))
                            Call.ErrorStatus = false;
                        else
                        {
                            Call.ErrorStatus = true;
                            Call.ErrorMessage.Add(ErrorService.GetError("ServiceManager.MerchantApp.Update() Failed To Update zeusMerchantApp Status From Zeus3DECaseAction"));
                        }
                    }
                    else
                    {
                        Call.ErrorStatus = true;
                        Call.ErrorMessage.Add(ErrorService.GetError("ServiceManager.MerchantApp.GetByZID() Failed To Get zeusMerchantApp UID From ZID"));
                    }
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("UpdateMerchantStatusFrom3DECaseAction ZID " + jsonResponse.merchantReferenceId, ex);

                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            Feedback.CallStackList.Add(Call);
            return !Call.ErrorStatus;
        }

        #endregion

        #region Web Methods
        #region Public
        public static Feedback Post3DRequest(RequestData jsonRequest)
        {
            Logging.LogFile = Logging.LoggerName.Zeus3DE_ServiceRequest;
            Logging.Info("Post3DRequest()");
            CallStack Call = new CallStack() { ActionName = "Post3DRequest()" };

            try
            {
                Feedback = new Feedback()
                {
                    Type = Constants.FeedbackType.Request,
                    Merchant = new ZeusMerchant()
                    {
                        merchantReferenceId = jsonRequest.merchantReferenceId
                    }
                };

                var _jsonData = JsonConvert.SerializeObject(jsonRequest);
                Zeus3DERequest zeus3DERequest = MapperManager.Get_3DERequest(jsonRequest, _jsonData);

                //Add Zeus 3DE request
                Logging.Info("Request.Add() ");
                if (Request.Add(zeus3DERequest))
                {

                    Call.ErrorStatus = false;
                    //Map to 3DE payload object                
                    //RequestOut requestdata3de = MapperManager.Get_3DERequest(jsonRequest, zeus3DERequest.RunID);                                                           

                    zeus3DERequest.RunID = Request.GetNextRunID(zeus3DERequest.ZID);
                    jsonRequest.runId = zeus3DERequest.RunID;

                    _jsonData = JsonConvert.SerializeObject(jsonRequest);
                    zeus3DERequest.JsonRequest = _jsonData;
                    //Post to 3DE.
                    zeus3DERequest = JsonManager.PostZeus3DERequest(zeus3DERequest);

                    //Update Zeus 3DE request                 
                    Logging.Info("Request.Update() ZID# " + zeus3DERequest.ZID + " RunID# " + zeus3DERequest.RunID);
                    if (Request.Update(zeus3DERequest))
                        Call.ErrorStatus = false;
                    else
                    {
                        Call.ErrorStatus = true;
                        Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To UPDATE zeus3DERequest"));
                    }
                }
                else
                {
                    Call.ErrorStatus = true;
                    Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To ADD zeus3DERequest"));
                }
            }
            catch (Exception ex)
            {
                // Log Error
                Logging.Exception("Post3DERequest() ZID " + jsonRequest.merchantReferenceId, ex);
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            Logging.Info(Call.ErrorStatus ? "FAILED REQUEST CALL " : "SUCCESS REQUEST CALL ");
            // Set Feedback Status based on Call Status 
            Feedback.Status = Call.ErrorStatus ? Constants.FeedbackStatus.ErrorRequest : Constants.FeedbackStatus.SuccessRequest;
            Feedback.CallStackList.Add(Call);
            return Feedback;
        }

        public static Feedback Post3DResponse(Response jsonResponse)
        {
            Logging.LogFile = Logging.LoggerName.Zeus3DE_ServiceResponse;
            Logging.Info("Post3DResponse()");
            CallStack Call = new CallStack() { ActionName = "Post3DResponse()" };

            try
            {
                Feedback = new Feedback()
                {
                    Type = Constants.FeedbackType.Response,
                    Merchant = new ZeusMerchant()
                    {
                        merchantReferenceId = jsonResponse.merchantReferenceId,
                        runId = jsonResponse.runId.ToString(),
                        volume = jsonResponse.volume
                    }
                };

                var _responseData = JsonConvert.SerializeObject(jsonResponse);
                Logging.Info("[Response Data]: " + _responseData);

                if (String.IsNullOrEmpty(jsonResponse.eventType))
                    jsonResponse.eventType = Constants.Event_Type_VENDOR_SEARCH_RESPONSE;

                switch (jsonResponse.eventType.ToUpper())
                {
                    case Constants.Event_Type_CASE_NOTE:
                        {
                            Logging.Info("Event_Type_CASE_NOTE ");
                            #region CASE NOTES
                            Logging.Info("CaseNote.Add()");
                            CaseNote.Add(MapperManager.Get_CaseNote(_responseData, jsonResponse));

                            Logging.Info("MerchantApp.GetMerchantAppUIDFromID()");
                            Guid merchantAppUid = MerchantApp.GetMerchantAppUIDFromID(Convert.ToInt32(jsonResponse.merchantReferenceId));

                            System.DateTime clientDT = System.DateTime.MinValue;
                            System.DateTime.TryParse(jsonResponse.timestamp, out clientDT);
                            string seperator = " : ";
                            string UWNotes = clientDT.ConvertUserTimeToPST(TimeZones.UTC) + seperator + jsonResponse.userId + seperator + jsonResponse.content;
                            if (jsonResponse.category.Equals(Constants.Event_Type_CASE_NOTE_COMMON))
                            {
                                Logging.Info("Note.Get()");

                                IEnumerable<ZeusMerchantUWNotes> zeusMerchantUWNotes = Note.Get(X => X.MerchantAppUID == merchantAppUid);
                                zeusMerchantUWNotes.FirstOrDefault().Notes += Environment.NewLine + UWNotes;

                                Logging.Info("Note.Update()");
                                Note.Update(zeusMerchantUWNotes.FirstOrDefault());
                            }
                            else
                            {
                                Logging.Info("CheckList.Get()");
                                //   zuesUWMerchantCheckListService.GetUWMerchantCheckListByAppUID(merchantAppUid, UWNotes, jsonData.category);
                                IEnumerable<ZeusMerchantCheckList> zeusMerchantUWNotes = CheckList.Get(X => X.MerchantAppUID == merchantAppUid);

                                string checkListUIDFromJsonResponseCategory = Constants.GetCheckListUIDFromJsonResponseCategory(jsonResponse.category);
                                foreach (var _Note in zeusMerchantUWNotes)
                                {
                                    if ((Constants.GetVendorDescription(jsonResponse.category) != Constants.VendorName.Undefined)
                                        && (checkListUIDFromJsonResponseCategory.Equals(_Note.CheckListUID.ToString().ToUpper()))
                                        )
                                    {
                                        UpdateCaseNotesToSpecificVendor(UWNotes, _Note);
                                    }
                                }
                            }
                            #endregion
                            break;
                        }
                    case Constants.Event_Type_CASE_ACTION:
                        {
                            Logging.Info("Event_Type_CASE_Action ");
                            #region CASE ACTION

                            Logging.Info("CaseAction.Add()");

                            if (CaseAction.Add(MapperManager.Get_CaseAction(_responseData, jsonResponse)))
                            {
                                UpdateMerchantStatusFrom3DECaseAction(jsonResponse);
                            }
                            else
                            {
                                Call.ErrorStatus = true;
                                Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To ADD CaseAction"));
                            }
                            #endregion
                            break;
                        }
                    case Constants.Event_Type_VENDOR_SEARCH_RESPONSE:
                    default:
                        {
                            #region VENDOR RESPONSE
                            Logging.Info("Event_Type_VENDOR_SEARCH_RESPONSE ");
                            //Map  JSON To Response Data                
                            Zeus3DEResponse zeus3DEResponse = MapperManager.Get_3DEResponse(jsonResponse, _responseData);

                            //Add response                     
                            if (zeus3DEResponse.ResponseStatusCode > 0)
                            {
                                Logging.Info("Response.Add() zeus3DEResponse.ResponseStatusCode " + zeus3DEResponse.ResponseStatusCode);
                                if (Response.Add(zeus3DEResponse))
                                {
                                    // 1. Update Request ResponseReceive Date from 3DEResponse   
                                    Logging.Info("Request.Update() -- Update Request ResponseReceivedDate = Response Date Created");
                                    Zeus3DERequest zeus3DERequest = Request.Find(zeus3DEResponse.RequestID);
                                    zeus3DERequest.ResponseReceivedDate = zeus3DEResponse.DateCreated;


                                    //1.2 Update 3DERequestStatusCode in 3DERequest to 203 if we received 3DEResponse without an Acknowledgement Message
                                    if (zeus3DERequest.RequestStatusCode.Equals(200))
                                        zeus3DERequest.RequestStatusCode = 203;

                                    if (Request.Update(zeus3DERequest))
                                    {
                                        // 2. Update Merchant Status from 3DEResponse                    
                                        if (UpdateMerchantStatusFrom3DEResponse(zeus3DEResponse))
                                        {
                                            List<Zeus3DEVendorResponse> vendorResponses = MaptoZeus3DEVendorResponse(_responseData, zeus3DEResponse.ResponseID, jsonResponse);

                                            // 3. Add Vendor Responses 
                                            Logging.Info("VendorResponse.AddList() ZID " + jsonResponse.merchantReferenceId);
                                            if (VendorResponse.AddList(vendorResponses))
                                            {
                                                List<Zeus3DEVendorReport> List = MaptoZeus3DEVendorReport(_responseData, vendorResponses, jsonResponse);

                                                if (List.Count() > 0)
                                                {
                                                    // 4. Add Vendor Reports 
                                                    Logging.Info("VendorReport.AddList() ZID " + jsonResponse.merchantReferenceId);
                                                    if (VendorReport.AddList(List))
                                                    { }
                                                    else
                                                    {
                                                        Call.ErrorStatus = true;
                                                        Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To ADD VendorReports List"));
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Call.ErrorStatus = true;
                                                Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To ADD VendorResponses List"));
                                            }
                                        }
                                        else
                                        {
                                            Call.ErrorStatus = true;
                                            Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To UpdateMerchantStatusFrom3DEResponse() RequestID# " + zeus3DEResponse.RequestID));
                                        }
                                    }
                                    else
                                    {
                                        Call.ErrorStatus = true;
                                        Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To Update zeus3DERequest With ResponseReceivedDate = Response.DateCreated"));
                                    }

                                }
                                else
                                {
                                    Call.ErrorStatus = true;
                                    Call.ErrorMessage.Add(ErrorService.GetError("DB Failed To Add zeus3DEResponse"));
                                }
                            }
                            else
                            {
                                Call.ErrorStatus = true;
                                Call.ErrorMessage.Add(ErrorService.GetError("Business Rules Invalid to Add zeus3DEResponse as zeus3DEResponse.ResponseStatusCode is 0 "));
                            }
                            #endregion

                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                //Log Error
                Logging.Exception("Post3DResponse ZID " + jsonResponse.merchantReferenceId, ex);

                //return a Error feedback.                 
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            // SET LOG 
            Logging.Info(Call.ErrorStatus ? "FAILED RESPONSE CALL " : "SUCCESS RESPONSE CALL ");
            // Set Feedback Status based on Call Status 
            Feedback.Status = Call.ErrorStatus ? Constants.FeedbackStatus.ErrorResponse : Constants.FeedbackStatus.SuccessResponse;
            Feedback.CallStackList.Add(Call);
            return Feedback;
        }



        private static void UpdateCaseNotesToSpecificVendor(string UWNotes, ZeusMerchantCheckList _Note)
        {
            _Note.Notes += Environment.NewLine + UWNotes;
            Logging.Info("CheckList.Update() CheckListUID# " + _Note.CheckListUID + " UID# " + _Note.UID);
            CheckList.Update(_Note);
        }

        public static Feedback Get3DEResponse(string zid)
        {
            Logging.LogFile = Logging.LoggerName.Zeus3DE_RefreshResponse;
            Logging.Info("Get3DEResponse() ZID# " + zid);
            CallStack Call = new CallStack() { ActionName = "Get3DEResponse()" };
            int _zid = 0, _runId = 0;
            string URL = string.Empty;
            try
            {
                Feedback = new Feedback()
                {
                    Type = Constants.FeedbackType.Response,
                    Merchant = new ZeusMerchant()
                    {
                        merchantReferenceId = zid
                    }
                };

                if (int.TryParse(zid, out  _zid))
                {
                    _runId = Request.GetLatestRunID(_zid);
                    if (_runId > 0)
                    {
                        Logging.Info("JsonManager.GetJson() ZID#  " + zid);
                        URL = ServerConfiguration.Get3DEResponseURL.Replace("{merchantReferenceId}/{runId}", _zid + "/" + _runId);
                        Response _Response = JsonManager.GetJson(Logging.LoggerName.Zeus3DE_RefreshResponse, URL);
                        // Posting the Response
                        if (!String.IsNullOrEmpty(_Response.merchantReferenceId))
                            Post3DResponse(_Response);
                        else
                        {
                            Logging.Exception("Response From JsonManager.GetJson() is Empty URL#  " + URL);
                            Call.ErrorStatus = true;
                            Call.ErrorMessage.Add(ErrorService.GetError("Response From JsonManager.GetJson() is Empty URL# " + URL));
                        }
                    }
                    else
                    {
                        Logging.Exception("No Request Found No RunID  ZID#  " + zid);
                        Call.ErrorStatus = true;
                        Call.ErrorMessage.Add(ErrorService.GetError("No Request Found No RunID  ZID# " + zid));
                    }
                }
                else
                {
                    Logging.Exception("ZID failed to parsed to an Integer  ZID#  " + zid);
                    Call.ErrorStatus = true;
                    Call.ErrorMessage.Add(ErrorService.GetError("ZID failed to parsed to an Integer ZID# " + zid));

                }
            }
            catch (Exception ex)
            {
                // SET LOG 
                Logging.LogFile = Logging.LoggerName.Zeus3DE_RefreshResponse;
                Logging.Exception("Get3DEResponse() ZID# " + zid, ex);

                //return a Error feedback.                 
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
            }
            // SET LOG 
            Logging.LogFile = Logging.LoggerName.Zeus3DE_RefreshResponse;
            Logging.Info(Call.ErrorStatus ? "FAILED Get RESPONSE REFRESH CALL " : "SUCCESS Get RESPONSE REFRESH CALL ");
            // Set Feedback Status based on Call Status 
            Feedback.Status = Call.ErrorStatus ? Constants.FeedbackStatus.ErrorResponse : Constants.FeedbackStatus.SuccessResponse;
            Feedback.CallStackList.Add(Call);
            return Feedback;
        }

        public static ZeusModel GetZeusModel(string zid)
        {
            int _zid = 0, _runID = 0;
            ZeusModel _model = new ZeusModel();
            Logging.LogFile = Logging.LoggerName.Zeus3DE_RefreshResponse;
            Logging.Info("GetZeusModel() ZID# " + zid);
            try
            {
                if (int.TryParse(zid, out _zid))
                {
                    Logging.Info("zid # " + _zid);
                    if (ServiceManager.Request.IsRequestSend(_zid))
                    {
                        Logging.Info("Request Exist TRUE ");
                        _runID = Request.GetLatestRunID(_zid);

                        _model.RunIDTest = _runID;
                        if (Request.IsResponseRecieved(_zid, _runID))
                        {
                            Logging.Info("Response Exist TRUE ");
                            _model.Request3DE_Btn = true;
                            _model.Response3DE_Btn = false;
                        }
                        else
                        {
                            Logging.Info("Response Exist FALSE ");
                            _model.Request3DE_Btn = false;
                            _model.Response3DE_Btn = true;
                        }
                    }
                    else
                    {
                        Logging.Info("Request Exist FALSE ");
                        _model.Request3DE_Btn = true;
                        _model.Response3DE_Btn = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logging.Exception("GetZeusModel() ZID# " + zid, ex);
            }
            return _model;
        }
        #endregion

        #region private
        public static int GetRequestId(Response responseData)
        {
            Logging.Info("GetRequestId() ZID " + responseData.merchantReferenceId);
            int _return = 0;
            try
            {
                _return = Request.GetRequestIdByRunid(Convert.ToInt32(responseData.merchantReferenceId), Convert.ToInt32(responseData.runId));
                Logging.Info("Request ID# " + _return);
                Call.ActionName += " Request ID # " + _return;
                Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("GetRequestId() ZID " + responseData.merchantReferenceId, ex);
            }
            Feedback.CallStackList.Add(Call);
            return _return;
        }

        private static int Get3DEDocTypeFromVendor(string vendorName)
        {
            Logging.Info("Get3DEDocTypeFromVendor() " + vendorName);
            int mDocType = 0;
            Call = new CallStack() { ActionName = "Get3DEDocTypeFromVendor()" };
            try
            {
                switch (vendorName.ToUpper())
                {
                    case Constants.MATCH:
                        mDocType = (int)Constants.MDocType.MATCH;
                        break;
                    case Constants.LEXIS_NEXIS_BUSINESS_INSTANT_ID:
                        mDocType = (int)Constants.MDocType.Lexis_Nexis_Business_Instant_ID;
                        break;
                    case Constants.LEXIS_NEXIS_OFAC_PEP_SANCTIONS:
                        mDocType = (int)Constants.MDocType.Lexis_Nexis_OFAC_PEP_or_Sanctions;
                        break;
                    case Constants.EXPERIAN_PREMIER:
                        mDocType = (int)Constants.MDocType.Experian_Premier;
                        break;
                    case Constants.EXPERIAN_BUSINESS_OWNER:
                        mDocType = (int)Constants.MDocType.Experian_Business_Owner;
                        break;
                    case Constants.INVESTIGATE_WEB_SHIELD:
                        mDocType = (int)Constants.MDocType.InvestiGate_Web_Shield;
                        break;
                    case Constants.GIACT:
                        mDocType = (int)Constants.MDocType.Giact;
                        break;
                    case Constants.MAC_ALERTS:
                        mDocType = (int)Constants.MDocType.MacAlerts;                       
                        break;
                    //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
                    case Constants.TRANSUNION:
                        mDocType = (int)Constants.MDocType.TRANSUNION;
                        break;
                    case Constants.DUNBRADSTREET:
                        mDocType = (int)Constants.MDocType.DunBradstreet;
                        break;
                    case Constants.TINCHECK:
                        mDocType = (int)Constants.MDocType.TINCheck;
                        break;
                    default:
                        mDocType = 100;
                        break;
                }
                Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("Get3DEDocTypeFromVendor " + vendorName, ex);
            }
            Feedback.CallStackList.Add(Call);
            return mDocType;
        }

        private static bool DownloadZeus3DEVendorReport(int zid, string vendorName, string reportURL)
        {
            Logging.Info("DownloadZeus3DEVendorReport()");
            Call = new CallStack() { ActionName = "DownloadZeus3DEVendorReport()", ErrorStatus = false };
            try
            {
                string fileName = vendorName + "-Verification-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";
                //MemoryStream memoryStream = new MemoryStream();
                string responseData = string.Empty;
                Crypto crypto = new Crypto();

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                ServicePointManager.ServerCertificateValidationCallback +=
               (se, cert, chain, sslerror) =>
               {
                   return true;
               };

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(reportURL);
                httpWebRequest.Method = "GET";

                string encryptedToken = ConfigurationManager.AppSettings["Token3de"];
                string token = crypto.Decrypt(encryptedToken);
                string bearerKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings["BearerKey"]) == true ? "Bearer" : ConfigurationManager.AppSettings["BearerKey"].ToString();//Added for PXP-18321 
                if (!string.IsNullOrEmpty(token))
                {
                    httpWebRequest.Headers.Add("Authorization", bearerKey + token);
                    HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse();

                    using (Stream responseStream = response.GetResponseStream())
                    {
                        var bytes = default(byte[]);
                        bytes = JsonManager.ReadToEnd(responseStream);
                        //Upload the vendor report to Zeus Documents
                        UploadFile(fileName, bytes, Convert.ToInt32(zid), vendorName);
                    }
                    // For Testing From POSTMAN
                    //responseData = Convert.ToBase64String(File.ReadAllBytes(reportURL));
                    //UploadFile(fileName, responseData, Convert.ToInt32(zid), vendorName);
                }
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("DownloadZeus3DEVendorReport ZID " + zid + " " + vendorName + " REPORT URL " + reportURL, ex);
            }
            Feedback.CallStackList.Add(Call);
            return !Call.ErrorStatus;
        }

     //Added for find document for vendor
       private static bool IsDocumentuploaded(int merchantapp_id,string vendorName)
       {
           bool isExist=false;
             Logging.Info("IsDocumentuploaded()");
            Call = new CallStack() { ActionName = "IsDocumentuploaded()" };
            try
            {
                Guid merchantapp_uid = MerchantApp.GetMerchantAppUIDFromID(merchantapp_id);
                int doctypeid = Get3DEDocTypeFromVendor(vendorName);

                Document doc = new Document()
                {
                    MerchantID = merchantapp_id,
                    MerchantAppUID = merchantapp_uid,
                    DocTypeID = doctypeid,
                    AgentID = 0,
                    AgentUID = Guid.Empty,                  
                    Source = Constants.ZEUS3DE,
                    ConditionID = doctypeid,
                    Description = vendorName,
                    PrimaryKeyUID = Guid.Empty,
                    PrimaryKeyID = 0,
                    SourceID = Constants.MDocSourceID_3DE,
                    UserCreated = Constants.ZEUS3DE
                };

                int DocID = (Doc.Find(doc)).DocID;
               
                if (DocID > 0)
                {
                   isExist= true;
                }
                else
                    isExist= false;

                
            }
            catch (Exception ex)
            {                
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("IsDocumentuploaded forVendor and ZID " + merchantapp_id + " " + vendorName, ex);
            }
           return isExist;

       }

        private static void UpdatePrivateMDoc(int docID, bool isPrivate)
        {
            Logging.Info("UpdatePrivateMDoc() docID " + docID);
            Call = new CallStack() { ActionName = "UpdatePrivateMDoc()" };
            try
            {
                List<ZeusRoleDocument> zeusRoleDocs = new List<ZeusRoleDocument>();
                for (int i = 0; i <= 2; i++)
                {
                    ZeusRoleDocument roleDoc = new ZeusRoleDocument();
                    Guid roleUID = Guid.Empty;
                    if (Guid.TryParse(Constants.PrivateRoleDocumentUID[i], out roleUID))
                        roleDoc.RoleUID = roleUID;
                    roleDoc.DocID = docID;

                    zeusRoleDocs.Add(roleDoc);
                }

                Logging.Info("RoleDocument.AddList()");
                RoleDocument.AddList(zeusRoleDocs);
                Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("UpdatePrivateMDoc docID " + docID, ex);
            }
            Feedback.CallStackList.Add(Call);
        }

        private static void UploadFile(string filename, byte[] document, int merchantapp_id, string vendorName)
        {
            Logging.Info("UploadFile()");
            Call = new CallStack() { ActionName = "UploadFile()" };
            try
            {
                Guid merchantapp_uid = MerchantApp.GetMerchantAppUIDFromID(merchantapp_id);
                int doctypeid = Get3DEDocTypeFromVendor(vendorName);

                Document doc = new Document()
                {
                    FileBytes = document,
                    MerchantID = merchantapp_id,
                    MerchantAppUID = merchantapp_uid,
                    DocTypeID = doctypeid,
                    AgentID = 0,
                    AgentUID = Guid.Empty,
                    FileName = filename,
                    Source = Constants.ZEUS3DE,
                    ConditionID = doctypeid,
                    Description = vendorName,
                    PrimaryKeyUID = Guid.Empty,
                    PrimaryKeyID = 0,
                    SourceID = Constants.MDocSourceID_3DE,
                    UserCreated = Constants.ZEUS3DE
                };

                int responseDocID = Doc.AddDocument(doc);
                doc.DocID = responseDocID;
                if (responseDocID > 0)
                {
                    UpdatePrivateMDoc(responseDocID, true);
                    Doc.Update(doc);
                }
                Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("UploadFile ZID " + merchantapp_id + " " + vendorName, ex);
            }
            Feedback.CallStackList.Add(Call);
        }

        private static int Get3DEVendorResponseStatusID(string vendorStatus)
        {
            Logging.Info("Get3DEVendorResponseStatusID()");
            int _returnStatusID = 0;
            Call = new CallStack() { ActionName = "Get3DEVendorResponseStatusID()" };
            try
            {
                switch (vendorStatus.ToUpper())
                {
                    case Constants.VENDOR_RESPONSE_STATUS_PASS:
                        _returnStatusID = (int)Constants.VendorResponseStatus.Pass;
                        break;
                    case Constants.VENDOR_RESPONSE_STATUS_FAIL:
                        _returnStatusID = (int)Constants.VendorResponseStatus.Fail;
                        break;
                    case Constants.VENDOR_RESPONSE_STATUS_DECLINE:
                        _returnStatusID = (int)Constants.VendorResponseStatus.CU_Decline;
                        break;
                    case Constants.VENDOR_RESPONSE_STATUS_REQUESTERROR:
                        _returnStatusID = (int)Constants.VendorResponseStatus.RequestError;
                        break;
                    //Ani: START: PXP-2750
                         case Constants.VENDOR_RESPONSE_STATUS_DATAERROR:
                        _returnStatusID = (int)Constants.VendorResponseStatus.DataError;
                        break;
                         case Constants.VENDOR_RESPONSE_STATUS_SYSTEMERROR:
                        _returnStatusID = (int)Constants.VendorResponseStatus.SystemError;
                        break;
                         case Constants.VENDOR_RESPONSE_STATUS_VENDORERROR:
                        _returnStatusID = (int)Constants.VendorResponseStatus.VendorError;
                        break;
                    default:
                        _returnStatusID = (int)Constants.VendorResponseStatus.UNKNOWN;
                        break;
                    //Ani: END: PXP-2750
                }
                Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("Get3DEVendorResponseStatusID() VendorResponseStatusID# " + vendorStatus, ex);
            }
            Feedback.CallStackList.Add(Call);
            return _returnStatusID;
        }

        private static int Get3DEVendorID(string Vendorname)
        {
            Logging.Info("Get3DEVendorID()");
            int _ReturnId = 0;
            Call = new CallStack() { ActionName = "Get3DEVendorID()" };
            try
            {
                switch (Vendorname.ToUpper())
                {
                    case Constants.MATCH: //"MATCH":
                        _ReturnId = (int)Constants.VendorName.MATCH;
                        break;
                    case Constants.LEXIS_NEXIS_BUSINESS_INSTANT_ID:
                        _ReturnId = (int)Constants.VendorName.Lexis_Nexis_Business_Instant_ID;
                        break;
                    case Constants.LEXIS_NEXIS_OFAC_PEP_SANCTIONS:
                        _ReturnId = (int)Constants.VendorName.Lexis_Nexis_OFAC_PEP_or_Sanctions;
                        break;
                    case Constants.EXPERIAN_PREMIER:
                        _ReturnId = (int)Constants.VendorName.Experian_Premier;
                        break;
                    case Constants.EXPERIAN_BUSINESS_OWNER:
                        _ReturnId = (int)Constants.VendorName.Experian_Business_Owner;
                        break;
                    case Constants.INVESTIGATE_WEB_SHIELD:
                        _ReturnId = (int)Constants.VendorName.InvestiGate_Web_Shield;
                        break;
                    case Constants.GIACT:
                        _ReturnId = (int)Constants.VendorName.Giact;
                        break;
                    case Constants.MAC_ALERTS:
                        _ReturnId = (int)Constants.VendorName.MAC_Alerts;
                        break;
                    case Constants.ZEUS_MULTIPLE_ACCOUNT_LINKS:
                        _ReturnId = (int)Constants.VendorName.Zeus_Multiple_Account_Links;                        
                        break;
                    //Niranjan:PXP-4864 AD: Capture 3DE Response Logs for TransUnion credit report
                    case Constants.TRANSUNION:
                        _ReturnId = (int)Constants.VendorName.TRANSUNION;
                        break;
                    case Constants.DUNBRADSTREET:
                        _ReturnId = (int)Constants.VendorName.DunBradstreet;
                        break;
                    case Constants.TINCHECK:
                        _ReturnId = (int)Constants.VendorName.TINCheck;
                        break;
                    default:
                        _ReturnId = 0;
                        break;
                }
                Call.ErrorStatus = false;
            }
            catch (Exception ex)
            {
                Call.ErrorStatus = true;
                Call.ErrorMessage.Add(ErrorService.GetError("", ex));
                Logging.Exception("Get3DEVendorID() Vendor_ID# " + _ReturnId + " " + Vendorname, ex);
            }
            Feedback.CallStackList.Add(Call);
            return _ReturnId;
        }

        #endregion

        #endregion
    }
}
