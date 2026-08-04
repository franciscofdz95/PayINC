using PaymentXP.BusinessObjects;
using PaymentXP.PCCS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Globalization;
using Newtonsoft.Json;
using PaymentXP.DataObjects;

namespace PaymentXP.PCCS
{
    internal static class InternalExtension
    {
        #region Validation
        #region Shared Validation
        internal static bool IsValid(this object value)
        {
            return value != null ? true : false;
        }
        internal static bool IsValid(this string value)
        {
            return (!string.IsNullOrEmpty(value) || value.Trim() != "") ? true : false;
        }
        #endregion

        #region Config Validation
        internal static bool IsValid(this PCCSConfig Config)
        {
            return Config != null ? (IsValid(Config.ApiBaseUrl) && IsValid(Config.Token) ? true : false) : false;
        }
        #endregion

        #region RequestData Validation
        internal static bool IsValid(this PCCSRequestData value)
        {
            return IsValid(value.merchant) && IsValid(value.transaction) && IsValid(value.crm) && IsValid(value.customer) ? true : false;
        }
        #region PCCSRequestData Each Validation
        private static bool IsValid(this PCCSCustomer value)
        {
            return IsValid(value) ? true : false; // need to check each variable inside Customer
        }
        private static bool IsValid(this PCCSSubscription value)
        {
            return IsValid(value) ? true : false; // need to check each variable inside subscription
        }
        private static bool IsValid(this PCCSTransaction value)
        {
            return IsValid(value) ? (IsValid(value.billingDetails) ? true : false) : false; // need to check each variable inside subscription
        }
        private static bool IsValid(this PCCSBillingDetails value)
        {
            return IsValid(value) ? ((IsValid(value.Name) && IsValid(value.street) && IsValid(value.state) && IsValid(value.city) && IsValid(value.country)) ? true : false) : false;
        }
        private static bool IsValid(this PCCSMerchant value)
        {
            return IsValid(value) ? ((IsValid(value.id) && IsValid(value.name) && IsValid(value.website) && IsValid(value.customerServicePhoneNumber)) ? true : false) : false;
        }
        #endregion
        #endregion
        #endregion

        #region Inputs
        internal static string GetSecretKey(this DataCreditCardTransaction DataCreditCard,string SecretKey)
        {
            string _return = string.Empty;
            try
            {
                _return = DataCreditCard.GetSecretKeys().Where(x => x.ItemText == SecretKey).Select(x => x.ItemValue).FirstOrDefault();
            }
            catch
            {
            }
            return  !string.IsNullOrEmpty( _return) ? _return: null;
        }
        

        #region PCCS Request Input
        internal static PCCSRequestData CreatePCCSRequest(this CreditCardTransaction CCTrans)
        {
            PCCSRequestData pxpPCCSRequest = new PCCSRequestData();
            pxpPCCSRequest.consentId = CCTrans.ConsentId;
            pxpPCCSRequest.merchant = GetTransMerchant(CCTrans);
            pxpPCCSRequest.transaction = GetTransactionDetail(CCTrans);
            pxpPCCSRequest.crm = GetCrmDetail(CCTrans);
            pxpPCCSRequest.subscription = GetSubscriptionDetail(CCTrans);
            pxpPCCSRequest.customer = GetCustomerDetail(CCTrans);

            return pxpPCCSRequest;
        }

        internal static PCCSCustomer GetCustomerDetail(CreditCardTransaction CCTrans)
        {
            PCCSCustomer cus = new PCCSCustomer();
            //cus.id = CCTrans.CustomerID;
            //PXP-14843 - Ani
            //For customer.name
            //1. if CCTrans.CustomerName is available use that
            //2. otehrwise concate BillingFirstName and LastName
            if (!string.IsNullOrEmpty(CCTrans.CustomerName))
                cus.name = CCTrans.CustomerName;
            else if (!string.IsNullOrEmpty(CCTrans.BillingFirstName) && !string.IsNullOrEmpty(CCTrans.BillingLastName))
                cus.name = CCTrans.BillingFirstName + " " + CCTrans.BillingLastName;

            cus.phone = !string.IsNullOrEmpty(CCTrans.BillingPhone) ? CCTrans.BillingPhone : null;
            cus.email = !string.IsNullOrEmpty(CCTrans.BillingEmail) ? CCTrans.BillingEmail : null;
            return cus;
        }

        internal static PCCSSubscription GetSubscriptionDetail(CreditCardTransaction CCTrans)
        {
            PCCSSubscription subs = new PCCSSubscription();
            subs.id = !string.IsNullOrEmpty(CCTrans.CRMSubscriptionId) ? CCTrans.CRMSubscriptionId : null;
            subs.cancelUrl = !string.IsNullOrEmpty(CCTrans.SubscriptionCancelUrl) ? CCTrans.SubscriptionCancelUrl : null;

            string crmSubscriptionAmount = (Convert.ToDouble(CCTrans.m_CRMSubscriptionAmount) * 100).ToString();
            subs.amount = !string.IsNullOrEmpty(crmSubscriptionAmount) ? crmSubscriptionAmount : null;

            subs.startDate = CCTrans.CRMSubscriptionStartDate.ToString("yyyy-MM-dd");
            
            //PXP-14843 - Ani
            if (CCTrans.CRMSubscriptionSecondaryBillingDate != DateTime.MinValue)
                subs.secondaryBillingDate = CCTrans.CRMSubscriptionSecondaryBillingDate.ToString("yyyy-MM-dd");

            subs.itemQuantity = !string.IsNullOrEmpty(CCTrans.CRMSubscriptionItemQuantity) ? CCTrans.CRMSubscriptionItemQuantity : null;
            //PXP-14843 - Ani-End
            subs.trial = GetTrial(CCTrans);
            //PXP-14843 - Ani
            subs.unitCost = (Convert.ToDouble(CCTrans.CRMSubscriptionUnitCost) * 100).ToString();

            return subs;

        }

        internal static PCCSTrial GetTrial(CreditCardTransaction CCTrans)
        {
            PCCSTrial trial = new PCCSTrial();
            trial.amount = (Convert.ToDouble(CCTrans.Amount) * 100).ToString();
            if (CCTrans.CRMSubscriptionTrialStartDate != DateTime.MinValue)
                trial.startDate = CCTrans.CRMSubscriptionTrialStartDate.ToString("yyyy-MM-dd");

            trial.endDate = CCTrans.CRMSubscriptionTrialEndDate.ToString("yyyy-MM-dd");
            return trial;
        }
        internal static PCCSCrm GetCrmDetail(CreditCardTransaction CCTrans)
        {
            PCCSCrm crm = new PCCSCrm();
            crm.vendorId = !string.IsNullOrEmpty(CCTrans.Merchant.NMIVendorUID) ? CCTrans.Merchant.NMIVendorUID : null; 
            crm.vendorName = !string.IsNullOrEmpty(CCTrans.Merchant.NMIProviderName) ? CCTrans.Merchant.NMIProviderName : null;
            return crm;

        }

        internal static PCCSTransaction GetTransactionDetail(this CreditCardTransaction CCTrans)
        {
            PCCSTransaction pccsTrans = new PCCSTransaction();

            pccsTrans.amount = (Convert.ToDouble(CCTrans.Amount) * 100).ToString();

            pccsTrans.authCode = CCTrans.TransactionResponse.AuthorizationCode;


            pccsTrans.paymentXpTransactionId = CCTrans.TransID.ToString();

            pccsTrans.crmOrderId =!string.IsNullOrEmpty( CCTrans.CRMOrderID) ?  CCTrans.CRMOrderID : null;
            pccsTrans.descriptor = !string.IsNullOrEmpty(CCTrans.Merchant.PCCSHighRiskMerchantDescriptor) ? CCTrans.Merchant.PCCSHighRiskMerchantDescriptor : null;

            if (CCTrans.BillingMethod.ToUpper() == "INITIAL_RECURRING")
                pccsTrans.billingMethod = "TRIAL";
            else
            pccsTrans.billingMethod = CCTrans.BillingMethod.ToUpper();         

            pccsTrans.currencyCode = !string.IsNullOrEmpty(CCTrans.Merchant.PCCSCurrency) ? CCTrans.Merchant.PCCSCurrency : null;

            pccsTrans.frontendGateway = DataAccess.DataCreditCardTransactionDao.GetSecretKey(CCTrans.SecretKey);

            pccsTrans.frontendGatewayTransactionId = CCTrans.GatewayTransID;

           string ccTransPostedDate =  TimeZoneInfo.ConvertTimeToUtc(Convert.ToDateTime( CCTrans.PostedDate)).ToString("s") + "Z";
           pccsTrans.txnTime = !string.IsNullOrEmpty(ccTransPostedDate) ? ccTransPostedDate : null;
           
            pccsTrans.card = GetCardDetail(CCTrans);
            pccsTrans.billingDetails = GetTransactionBillingDetails(CCTrans);
            pccsTrans.shippingDetails = GetTransactionShippingDetails(CCTrans);

            return pccsTrans;

        }
        internal static PCCSCard GetCardDetail(this CreditCardTransaction CCTrans)
        {
            PCCSCard card = new PCCSCard();
            card.lastDigits = CCTrans.CardNumber.Substring(CCTrans.CardNumber.Length - 4, 4);
            switch (CCTrans.CardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_15_16:
                case CardType.CT_305_MasterCard_36_16:
                    card.type = "MC";
                    break;
                case CardType.CT_306_VISA_04_16:
                    card.type = "VI";
                    break;

                default:
                    break;
            }

            return card;
        }

        internal static PCCSBillingDetails GetTransactionBillingDetails(this CreditCardTransaction CCTrans)
        {
            PCCSBillingDetails billingDetails = new PCCSBillingDetails();

            //PXP-14843 - Ani
            //For billingDetails.Name
            //1. if CCTrans.CustomerName is available use that
            //2. otehrwise concate BillingFirstName and LastName
            if (!string.IsNullOrEmpty(CCTrans.CustomerName))
                billingDetails.Name = CCTrans.CustomerName;
            else if (!string.IsNullOrEmpty(CCTrans.BillingFirstName) && !string.IsNullOrEmpty(CCTrans.BillingLastName))
                billingDetails.Name = CCTrans.BillingFirstName + " " + CCTrans.BillingLastName;

            billingDetails.street = !string.IsNullOrEmpty(CCTrans.BillingAddress) ? CCTrans.BillingAddress : null;

            if (CCTrans.BillingState.Length> 1)
                billingDetails.state = !string.IsNullOrEmpty(CCTrans.BillingState) ? CCTrans.BillingState.Substring(0, 2) : null;

            billingDetails.city = !string.IsNullOrEmpty(CCTrans.BillingCity) ? CCTrans.BillingCity : null;

            if (CCTrans.BillingCountry.Length > 1)
                billingDetails.country = !string.IsNullOrEmpty(CCTrans.BillingCountry) ? CCTrans.BillingCountry.Substring(0, 2) : null;

            billingDetails.zip = !string.IsNullOrEmpty(CCTrans.BillingZip)? CCTrans.BillingZip : null;

            return billingDetails;
        }


        internal static PCCSShippingDetails GetTransactionShippingDetails(this CreditCardTransaction CCTrans)
        {
            PCCSShippingDetails shippingDetails = new PCCSShippingDetails();
            //PXP-14843 - Ani
            //For shippingDetails.recipientName
            //1. if Shipping first and Last name is available use that
            //2. if not check for Billing name availability
            //3. if not concate BillingFirstName and LastName 
            if (!string.IsNullOrEmpty(CCTrans.ShippingFirstName) && !string.IsNullOrEmpty(CCTrans.ShippingLastName))
                shippingDetails.recipientName = CCTrans.ShippingFirstName + " " + CCTrans.ShippingLastName;
            else if (!string.IsNullOrEmpty(CCTrans.CustomerName))
                shippingDetails.recipientName = CCTrans.CustomerName;
            else if (!string.IsNullOrEmpty(CCTrans.BillingFirstName) && !string.IsNullOrEmpty(CCTrans.BillingLastName))
                shippingDetails.recipientName = CCTrans.BillingFirstName + " " + CCTrans.BillingLastName;
            //PXP-14843 - Ani - End

             
            shippingDetails.street = !string.IsNullOrEmpty(CCTrans.ShippingAddress) ? CCTrans.ShippingAddress : null;

            shippingDetails.street2 = !string.IsNullOrEmpty(CCTrans.ShippingAddress2) ? CCTrans.ShippingAddress2 : null;

            if (CCTrans.ShippingState.Length > 1)
                shippingDetails.state = !string.IsNullOrEmpty(CCTrans.ShippingState) ? CCTrans.ShippingState.Substring(0, 2) : null;

            shippingDetails.city = !string.IsNullOrEmpty(CCTrans.ShippingCity)? CCTrans.ShippingCity:null;

            if(CCTrans.ShippingCountry.Length > 1)
                shippingDetails.country = !string.IsNullOrEmpty(CCTrans.ShippingCountry) ? CCTrans.ShippingCountry.Substring(0, 2) : null;

            shippingDetails.zip = !string.IsNullOrEmpty(CCTrans.ShippingZip)? CCTrans.ShippingZip:null;

            return shippingDetails;
        }

        internal static PCCSMerchant GetTransMerchant(this CreditCardTransaction CCTrans)
        {

            PCCSMerchant merchant = new PCCSMerchant();
            merchant.id = CCTrans.Merchant.SettlePlatformMid;
            merchant.name = CCTrans.Merchant.BusinessDBAName;
            merchant.website = !string.IsNullOrEmpty(CCTrans.Merchant.PCCSBusinessWebsite) ? CCTrans.Merchant.PCCSBusinessWebsite : null;
            merchant.customerServicePhoneNumber = !string.IsNullOrEmpty(CCTrans.Merchant.CustomerServicePhone) ? CCTrans.Merchant.CustomerServicePhone : null;
            return merchant;
        }
        #endregion

        #endregion

        #region Http Config
        internal static void Configure(this HttpClient httpClient, PCCSConfig Config)
        {
            if (httpClient.DefaultRequestHeaders.CacheControl == null)
            {
                httpClient.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue();
            }

            httpClient.DefaultRequestHeaders.CacheControl.NoCache = true;
            //httpClient.DefaultRequestHeaders.IfModifiedSince = DateTime.UtcNow;
            httpClient.DefaultRequestHeaders.CacheControl.NoStore = true;

            httpClient.Timeout = new TimeSpan(0, 0, 30);

            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string BaseUrl = Config.ApiBaseUrl;
            if (!BaseUrl.EndsWith("/"))
                BaseUrl = BaseUrl + "/";

            httpClient.BaseAddress = new Uri(BaseUrl);

            httpClient.DefaultRequestHeaders.Add("Authorization", string.Format(CultureInfo.InvariantCulture, "Basic {0}", Config.Token));
            //Added for Akamai tesing of Status Code 304
            if(Config.IsEnabledPragmaHeaders)
                httpClient.DefaultRequestHeaders.Add("Pragma", "akamai-x-cache-on, akamai-x-cache-remote-on, akamai-x-check-cacheable, akamai-x-get-cache-key, akamai-x-get-extracted-values, akamai-x-get-true-cache-key, akamai-x-serial-no, akamai-x-get-request-id, akamai-x-get-client-ip");
       
        }

        internal static async Task<ProcessEntity<T>> ProcessResponse<T>(this HttpResponseMessage response)
        {
            if (response == null)
                return new ProcessEntity<T> { ErrorMessage = "HttpResponseMessage Response is Null", Exception = new ArgumentNullException("Response") };

            ProcessEntity<T> _return = new ProcessEntity<T>()
            {
                IsSuccessStatusCode = response.IsSuccessStatusCode,
                StatusCode = response.StatusCode,
                ModifiedBy = "PCCS System"
            };
            try
            {
                var rawResponseContent = await response.Content.ReadAsStringAsync();
                _return.ResponseJson = rawResponseContent;

                if (typeof(T) == (typeof(bool)))
                    _return.Data = (T)(object)response.IsSuccessStatusCode;


                if (response.IsSuccessStatusCode)
                {
                    var jsonSerializerSettings = new JsonSerializerSettings()
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    };
                    _return.Data = JsonConvert.DeserializeObject<T>(rawResponseContent, jsonSerializerSettings);
                }

            }
            catch (Exception ex)
            {
                _return.Exception = new InvalidOperationException("Http API Call did not completed susccsfully or response parse error occurred", ex);
            }
            return _return;
        }
        #endregion
    }
}
