using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Zeus
{
    public class ConsentAPIResponse
    {
        public int ResponseCode { get; set; }
        public string ResponseMsg { get; set; }
        public Merchant Merchant { get; set; }
        public ConsentAPI_Subscription Subscription { get; set; }
        public List<NotificationHistory> NotificationHistory { get; set; }
        public List<ConsumerAction> ConsumerActions { get; set; }
    }
    public class Merchant
    {
        public string CRMID { get; set; }
        public string NMILogon { get; set; }
        public string MerchantName { get; set; }
        public string MerchantWebsiteUrl { get; set; }
        public string CustomerServicePhone { get; set; }
        //PXP-12164 by Sanidhya Kumar
        public string BillingDescriptor { get; set; }
        public string CancelSubscriptionURL { get; set; }
    }

    public class ConsentAPI_Subscription
    {
        public string SubscriptionPlanID { get; set; }
        public double TrialAmount { get; set; }
        public double SubscriptionAmount { get; set; }
        public string TokenValue { get; set; }
        public string ProductDescription { get; set; }
        public string StartTrialDate { get; set; }
        public string EndTrialDate { get; set; }
        public string StartSubscriptionDate { get; set; }
        public int SubscriptionDuration { get; set; }
        public string SubscriptionFrequency { get; set; }
        public string ProposedPrimaryRebillDate { get; set; }
        public string ProposedSecondaryRebillDate { get; set; }
        public string NMITransactionIDTrial { get; set; }
        public string OrderIDTrial { get; set; }
    }
    [Serializable]
    public class NotificationHistory
    {
        public string NotificationDateTime { get; set; }
        public string NotificationType { get; set; }
        public string NotificationMethod { get; set; }
        public string OrderID { get; set; }
        public string NMITransactionID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        //PXP-12164 by Sanidhya Kumar
        public string NotificationContent { get; set; }
    }
    [Serializable]
    public class ConsumerAction
    {
        public string ActionDatetime { get; set; }
        public string ActionType { get; set; }
        public string ActionMethod { get; set; }
        public string ActionSource { get; set; }
        public string ActionOutcome { get; set; }

    }

}
