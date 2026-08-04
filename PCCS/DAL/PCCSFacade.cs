using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.DataObjects;
using PaymentXP.PCCS.Models;
using Newtonsoft.Json;

namespace PaymentXP.PCCS
{
    public class PCCSFacade
    {
        public bool UpdatePCCSConsent(PCCSResponseData resData, HttpRequest request, string HttpStatusCode)
        {
            bool isUpdated = false;
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                // if Response Data is Not NULL Update PXP Transaction & PCCS Consent
                if (resData != null)
                {
                    isUpdated = transactiondao.UpdatePCCSConsent(request.Id, resData.status, HttpStatusCode, request.IsRetry, request.RetryCount, request.DateRetryLastModified, request.UpdatedBy);
                    if (isUpdated)
                    {
                        transactiondao.UpdatePCCSConsentDetailInPXPTransaction(resData.transaction.paymentXpTransactionId, resData.consentId, resData.status, string.Empty);
                    }
                }
                else
                    // if Response Data is NULL (From RETRY) Update PCCS Consent
                    transactiondao.UpdatePCCSConsent(request.Id, request.ConsentStatus, HttpStatusCode, request.IsRetry, request.RetryCount, request.DateRetryLastModified, request.UpdatedBy);
            }
            catch (SqlException exc)
            {
                isUpdated = false;
                return isUpdated;

            }
            return isUpdated;
        }

        public int AddPCCSConsent(PCCSRequestData request, HttpRequest httprequest)
        {
            int pccsConsentId = 0;
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                Hashtable prms = new Hashtable();

                prms.Add("@ConsentID", request.consentId);
                prms.Add("@PXPTransactionID", request.transaction.paymentXpTransactionId);
                prms.Add("@GatewayTransactionID", request.transaction.frontendGatewayTransactionId);
                prms.Add("@CRMOrderID", request.transaction.crmOrderId);
                prms.Add("@RequestJson", httprequest.RequestJson);
                prms.Add("@CreatedBy", httprequest.CreatedBy);
                pccsConsentId = transactiondao.AddPCCSConsent(prms);
            }
            catch (SqlException exc)
            {
                pccsConsentId = -1;

            }
            return pccsConsentId;
        }

        public int AddPCCSConsentLog(PCCSRequestData request, HttpRequest httpRequest)
        {
            int pccsConsentLogId = 0;
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                Hashtable prms = new Hashtable();
                string requestJson = JsonConvert.SerializeObject(request);

                prms.Add("@ConsentID", request.consentId);
                prms.Add("@RequestUri", httpRequest.RequestUri);
                prms.Add("@HTTPMethod", httpRequest.HttpMethod);
                prms.Add("@RequestJson", httpRequest.RequestJson);
                prms.Add("@PCCSConsentId", httpRequest.PCCSConsentLogId);
                prms.Add("@CreatedDate", DateTime.Now);
                prms.Add("@CreatedBy", httpRequest.CreatedBy);
                pccsConsentLogId = transactiondao.AddPCCSConsentLog(prms);
            }
            catch (SqlException exc)
            {
                pccsConsentLogId = 0;
                return pccsConsentLogId;
            }
            return pccsConsentLogId;
        }

        public bool UpdatePCCSConsentLog(HttpRequest httpRequest, HttpResponse httpResponse)
        {
            bool isAdded = false;
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                Hashtable prms = new Hashtable();
                prms.Add("@PCCSConsentLogId", httpRequest.PCCSConsentLogId);
                prms.Add("@IsSuccessStatusCode", httpResponse.IsSuccessStatusCode);
                prms.Add("@ResponseJson", httpResponse.ResponseJson);
                prms.Add("@HttpStatusCode", httpResponse.StatusCode);
                prms.Add("@RequestUri", httpRequest.RequestUri);
                prms.Add("@ModifiedDate", DateTime.Now);
                prms.Add("@ModifiedBy", httpRequest.UpdatedBy);
                isAdded = transactiondao.UpdatePCCSConsentLog(prms);
            }
            catch (SqlException exc)
            {
                isAdded = false;
                return isAdded;
            }
            return isAdded;
        }

        /// <summary>
        /// Fady Massoud
        /// 08/06/2020
        /// PXP-14509 PCCS Retry Scheduled Job
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public IEnumerable<HttpRequest> GetRetryPCCSConsent()
        {
            IEnumerable<HttpRequest> _returnList = new List<HttpRequest>();
            try
            {
                DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
                _returnList = transactiondao.GetRetryPCCSConsent();
            }
            catch (SqlException exc)
            {

            }
            return _returnList;
        }
    }
}
