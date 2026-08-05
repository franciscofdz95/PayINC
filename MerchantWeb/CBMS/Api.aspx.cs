using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using API;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Api;
using PaymentXP.DataObjects.Api;

namespace MerchantWeb.CBMS
{
    public partial class Api : ApiBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            this.FormShow();

        }

        public void FormShow()
        {

            List<ApiResource> liResources = new List<ApiResource>();
            liResources = DataApi.GetApiResources((int)ApiGroups.CBMS);


            // Search
            wucApiSearch.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.Search));
            wucApiSearch.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.Search));
            wucApiSearch.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.Search));

            // new
            wucApiQueueNew.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.NewCases));
            wucApiQueueNew.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.NewCases));
            wucApiQueueNew.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.NewCases));

            // pending
            wucApiQueueWorking.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.PendingCases));
            wucApiQueueWorking.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.PendingCases));
            wucApiQueueWorking.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.PendingCases));

            // sent
            wucApiQueueSent.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.SentToBank));
            wucApiQueueSent.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.SentToBank));
            wucApiQueueSent.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.SentToBank));

            // won
            wucApiQueueWon.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.CasesWon));
            wucApiQueueWon.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.CasesWon));
            wucApiQueueWon.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.CasesWon));

            // lost
            wucApiQueueLost.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.CasesLost));
            wucApiQueueLost.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.CasesLost));
            wucApiQueueLost.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.CasesLost));

            // accepted
            wucApiQueueAccepted.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.CasesAccepted));
            wucApiQueueAccepted.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.CasesAccepted));
            wucApiQueueAccepted.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.CasesAccepted));

            // cases: view
            wucApiCasesView.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.ViewCase));
            wucApiCasesView.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.ViewCase));
            wucApiCasesView.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.ViewCase));

            // cases: dispute
            wucApiCasesDispute.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.DisputeCase));
            wucApiCasesDispute.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.DisputeCase));
            wucApiCasesDispute.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.DisputeCase));

            // cases: accept
            wucApiCasesAccept.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.AcceptCase));
            wucApiCasesAccept.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.AcceptCase));
            wucApiCasesAccept.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.AcceptCase));

            // cases: update
            wucApiCasesUpdate.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.UpdateCase));
            wucApiCasesUpdate.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.UpdateCase));
            wucApiCasesUpdate.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.UpdateCase));

            // cases: submit
            wucApiCasesSubmit.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.SubmitCase));
            wucApiCasesSubmit.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.SubmitCase));
            wucApiCasesSubmit.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.SubmitCase));

            // cases: view case doc
            wucApiCasesViewCaseDoc.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.ViewCaseDocument));
            wucApiCasesViewCaseDoc.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.ViewCaseDocument));
            

            // get file listing
            wucApiGetFileListing.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.GetFiles));
            wucApiGetFileListing.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.GetFiles));
            wucApiGetFileListing.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.GetFiles));

            // add a file
            wucApiAddAFile.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.AddFile));
            wucApiAddAFile.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.AddFile));
            wucApiAddAFile.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.AddFile));

            // get file binary
            wucApiGetFileBinary.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.GetFile));
            wucApiGetFileBinary.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.GetFile));
            
            // delete a file
            wucApiDeleteAFile.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.DeleteFile));
            wucApiDeleteAFile.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.DeleteFile));
            wucApiDeleteAFile.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.DeleteFile));

            // get file info
            wucApiGetFileInfo.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.GetFileInfo));
            wucApiGetFileInfo.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.GetFileInfo));
            wucApiGetFileInfo.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.GetFileInfo));

            // update file info
            wucApiUpdateFileInfo.SetResource(liResources.Find(a => a.ApiResourceID == (int)CBMSCommon.Enums.eApiResourceID.UpdateFileInfo));
            wucApiUpdateFileInfo.SetRequest(DataApi.GetApiParam((int)CBMSCommon.Enums.eApiResourceID.UpdateFileInfo));
            wucApiUpdateFileInfo.SetResponse(DataApi.GetApiField((int)CBMSCommon.Enums.eApiResourceID.UpdateFileInfo));





        }


    }
}