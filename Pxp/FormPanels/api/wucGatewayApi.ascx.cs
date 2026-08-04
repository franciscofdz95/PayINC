using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Api;
using PaymentXP.DataObjects.Api;

namespace pxp.FormPanels.api
{
    public partial class wucGatewayApi : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Gateway API
            List<ApiResource> liResources = new List<ApiResource>();
            liResources = DataApi.GetApiResources((int)ApiGroups.WEBHOST);

            #region token

            // Get Token CC
            wucApiGetTokenCC.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenCC));
            wucApiGetTokenCC.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenCC));
            wucApiGetTokenCC.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenCC));

            // Get Token ACH
            wucApiGetTokenACH.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenACH));
            wucApiGetTokenACH.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenACH));
            wucApiGetTokenACH.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenACH));

            // Get Token Hosted Payment
            wucApiGetTokenPaymentHosted.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenPaymentHosted));
            wucApiGetTokenPaymentHosted.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenPaymentHosted));
            wucApiGetTokenPaymentHosted.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenPaymentHosted));

            // Get Token Customer Hosted
            wucApiGetTokenCusomerHosted.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenCustomerHosted));
            wucApiGetTokenCusomerHosted.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenCustomerHosted));
            wucApiGetTokenCusomerHosted.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetTokenCustomerHosted));

            #endregion


            #region credit card

            wucApiCreditCardAuthorization.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardAuthorization));
            wucApiCreditCardAuthorization.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardAuthorization));
            wucApiCreditCardAuthorization.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardAuthorization));

            wucApiCreditCardCapture.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCapture));
            wucApiCreditCardCapture.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCapture));
            wucApiCreditCardCapture.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCapture));

            wucApiCreditCardCharge.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCharge));
            wucApiCreditCardCharge.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCharge));
            wucApiCreditCardCharge.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCharge));

            wucApiCreditCardCredit.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCredit));
            wucApiCreditCardCredit.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCredit));
            wucApiCreditCardCredit.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCredit));

            wucApiCreditCardVoid.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardVoid));
            wucApiCreditCardVoid.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardVoid));
            wucApiCreditCardVoid.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardVoid));
            //PXP-13410
            wucApiCreditCardCreditReversal.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCreditReversal));
            wucApiCreditCardCreditReversal.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCreditReversal));
            wucApiCreditCardCreditReversal.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCreditReversal));

            wucApiCreditCardAdjust.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardAdjust));
            wucApiCreditCardAdjust.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardAdjust));
            wucApiCreditCardAdjust.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardAdjust));

            wucApiCreditCardCaptureOnly.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCaptureOnly));
            wucApiCreditCardCaptureOnly.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCaptureOnly));
            wucApiCreditCardCaptureOnly.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCaptureOnly));

            wucApiCreditCardCreditBlind.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCreditBlind));
            wucApiCreditCardCreditBlind.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCreditBlind));
            wucApiCreditCardCreditBlind.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCreditBlind));

            wucApiCreditCardCloseBatch.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCloseBatch));
            wucApiCreditCardCloseBatch.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCloseBatch));
            wucApiCreditCardCloseBatch.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardCloseBatch));

            wucApiAddCustomerCCCharge.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerCCCharge));
            wucApiAddCustomerCCCharge.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerCCCharge));
            wucApiAddCustomerCCCharge.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerCCCharge));

            wucApiCreditCardHosted.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardHosted));
            wucApiCreditCardHosted.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardHosted));
            wucApiCreditCardHosted.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardHosted));

            wucApiCreditCardReBill.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardReBill));
            wucApiCreditCardReBill.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardReBill));
            wucApiCreditCardReBill.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardReBill));

            wucApiCreditCardRecurringCharge.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardRecurringCharge));
            wucApiCreditCardRecurringCharge.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardRecurringCharge));
            wucApiCreditCardRecurringCharge.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardRecurringCharge));

            wucApiCreditCardRecurringUpdate.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardRecurringUpdate));
            wucApiCreditCardRecurringUpdate.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardRecurringUpdate));
            wucApiCreditCardRecurringUpdate.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CreditCardRecurringUpdate));

            wucApiGetCreditCardTransaction.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetCreditCardTransaction));
            wucApiGetCreditCardTransaction.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetCreditCardTransaction));
            wucApiGetCreditCardTransaction.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetCreditCardTransaction));



            #endregion

            #region ach
            wucApiACHDebit.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.ACHDebit));
            wucApiACHDebit.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.ACHDebit));
            wucApiACHDebit.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.ACHDebit));

            wucApiACHCredit.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.ACHCredit));
            wucApiACHCredit.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.ACHCredit));
            wucApiACHCredit.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.ACHCredit));

            wucApiACHRefund.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.ACHRefund));
            wucApiACHRefund.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.ACHRefund));
            wucApiACHRefund.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.ACHRefund));

            wucApiACHVoid.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.ACHVoid));
            wucApiACHVoid.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.ACHVoid));
            wucApiACHVoid.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.ACHVoid));

            wucApiAddCustomerACHDebit.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerACHDebit));
            wucApiAddCustomerACHDebit.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerACHDebit));
            wucApiAddCustomerACHDebit.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerACHDebit));

            wucApiAddCustomerACHCredit.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerACHCredit));
            wucApiAddCustomerACHCredit.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerACHCredit));
            wucApiAddCustomerACHCredit.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomerACHCredit));

            wucApiGetAchTransaction.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetAchTransaction));
            wucApiGetAchTransaction.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetAchTransaction));
            wucApiGetAchTransaction.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetAchTransaction));

            wucApiACHRecurringDebitInsert.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.ACHRecurringDebitInsert));
            wucApiACHRecurringDebitInsert.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.ACHRecurringDebitInsert));
            wucApiACHRecurringDebitInsert.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.ACHRecurringDebitInsert));

            wucApiACHRecurringDebitUpdate.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.ACHRecurringDebitUpdate));
            wucApiACHRecurringDebitUpdate.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.ACHRecurringDebitUpdate));
            wucApiACHRecurringDebitUpdate.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.ACHRecurringDebitUpdate));

            #endregion

            #region customer

            wucApiAddCustomer.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomer));
            wucApiAddCustomer.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomer));
            wucApiAddCustomer.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.AddCustomer));

            wucApiUpdateCustomer.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.UpdateCustomer));
            wucApiUpdateCustomer.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.UpdateCustomer));
            wucApiUpdateCustomer.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.UpdateCustomer));

            wucApiGetCustomer.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.GetCustomer));
            wucApiGetCustomer.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.GetCustomer));
            wucApiGetCustomer.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.GetCustomer));

            wucApiCustomerHosted.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CustomerHosted));
            wucApiCustomerHosted.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CustomerHosted));
            wucApiCustomerHosted.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CustomerHosted));

            wucApiCardNumberHosted.SetResource(liResources.Find(a => a.ApiResourceID == (int)PaymentXP.BusinessObjects.eApiResourceID.CardNumberHosted));
            wucApiCardNumberHosted.SetRequest(DataApi.GetApiParam((int)PaymentXP.BusinessObjects.eApiResourceID.CardNumberHosted));
            wucApiCardNumberHosted.SetResponse(DataApi.GetApiField((int)PaymentXP.BusinessObjects.eApiResourceID.CardNumberHosted));



            #endregion
        }
    }
}