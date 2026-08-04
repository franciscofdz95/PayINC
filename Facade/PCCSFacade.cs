using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.DataObjects;
using PaymentXP.PCCS.Models;

namespace PaymentXP.PCCS
{
    public class PCCSFacade
    {
        //public bool UpdateConsentDetailfromResponse(PCCSResponseData resData, HttpResponse response)
        //{
        //    bool isUpdated = false;
        //    try
        //    {
        //        DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
        //        isUpdated = transactiondao.UpdateConsentDetailfromResponse(resData.transaction.paymentXpTransactionId, resData.transaction.frontendGatewayTransactionId, resData.consentId, resData.status, response.StatusCode.ToString());
        //    }
        //    catch (SqlException exc)
        //    {
        //        isUpdated = false;
        //        return isUpdated;
               
        //    }
        //    return isUpdated;
        //}

        //public bool AddPCCSLOgs(PCCSResponseData resData, HttpResponse response)
        //{
        //    bool isAdded = false;
        //    try
        //    {
        //        DataCreditCardTransaction transactiondao = DataAccess.DataCreditCardTransactionDao;
        //        Hashtable prms = new Hashtable();
        //        prms.Add("@IsSuccessStatusCode", response.IsSuccessStatusCode);
        //        prms.Add("@StatusCode", response.StatusCode);
        //        prms.Add("@HttpMethod", response.HttpMethod);
        //        prms.Add("@RequestUri", response.RequestUri);
        //        prms.Add("@ConsentID", resData.consentId);
        //        prms.Add("@PXPTransactionID", resData.transaction.paymentXpTransactionId);
        //        prms.Add("@GatewayTransactionID", resData.transaction.frontendGatewayTransactionId);
        //        prms.Add("@RequestJson", response.RequestJson);
        //        prms.Add("@ResponseJson", response.ResponseJson);
        //        //prms.Add("@Error", response.ResponseError);
        //        //prms.Add("@Code", response.ResponseError.Code);
        //        //prms.Add("@Message", response.ResponseError.Message);
        //        prms.Add("@CreatedDate", DateTime.Now);
        //        prms.Add("@CreatedBy", response.CreatedBy);
        //      isAdded=transactiondao.AddPCCSLogs(prms);
        //    }
        //    catch (SqlException exc)
        //    {
        //        isAdded = false;
        //        return isAdded;
        //    }
        //    return isAdded;
        //}
    }
}
