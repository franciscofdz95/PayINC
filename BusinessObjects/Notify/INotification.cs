using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Notify
{
    public enum NotificationType
    {
        Unknown = 0,
        ClientServiceUpdate = 1,
        RiskUpdate = 2,
        Collections = 3,
        ApplicationPending = 4,
        AgentTicketCreated = 5,
        AgentTicketNoteAdded = 6,
        AgentTicketClosed = 7,
        AgentTicketReopned = 8,
        MerchantTicketCreated = 9,
        MerchantTicketNoteAdded = 10,
        MerchantTicketClosed = 11,
        MerchantTicketReopened = 12,
        ApplicationReceived = 13,
        ApplicationReview = 14,
        ApplicationWithdrawn = 15,
        ApplicationApproved = 16,
        ApplicationDeclined = 17,
        ApplicationCSReceived = 18,
        WelcomeCallConducted = 19,
        AccountClosed = 20,
        ApplicationConditionalApprove = 21,
        ApplicationIncomplete = 22,
        NewLeadAssigned = 23,
        MSConductedWelcomeCall = 24,
        ApprovedVolumeWarning = 25,
        LowActivity = 26,
        NoActivity = 27,
        AppPendingReminder = 28,
        HighSalesDay = 29,
        ActiveMerchant = 30,
        Chargebacks = 31,
        AppXPAppReviewMerchant = 32,
        AppXPAppReviewAgent = 33,
        AppXPAppComplete = 34,
        AppXPCompleteAppReminder = 35,
        AppXPAppCompleteAgent = 36,
        AppXPSessionTimeout = 37,
        ProductSubscription = 38,
        ProductSubscriptionUpdateXP = 39,
        InsightAccount = 40,
        InsightPassword = 41,
        PaymentXPLogin = 42,
        PaymentXPPassword = 43,
        ZeusResetPassword = 44,
        // ApplicationOPReceived = 45,  //***US12121***
    }

    /// <summary>
    /// notification interface used to generate email notifications for various contact entities
    /// </summary>
    public interface INotification
    {
        /// <summary>
        /// get/set: notification name
        /// </summary>
        string Name
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: header for message
        /// </summary>
        string Header
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: footer for message
        /// </summary>
        string Footer
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: from address of email notification
        /// </summary>
        string FromAddress
        {
            get;
            set;
        }

        /// <summary>
        /// get: collection of addresses to send notification to
        /// </summary>
        string ToAddresses
        {
            get;
        }

        /// <summary>
        /// get: collection of cc addresses to send notification to
        /// </summary>
        string CCAddresses
        {
            get;
        }

        /// <summary>
        /// get: string of bcc addreses to send notification to
        /// </summary>
        string BccAddresses
        {
            get;
        }

        /// <summary>
        /// get: the notification type
        /// </summary>
        NotificationType NotificationType
        {
            get;
        }

        /// <summary>
        /// get: indicates whether notification is enabled
        /// </summary>
        bool Enabled
        {
            get;
        }

        /// <summary>
        /// get/set: identifies the merchant UID assigned to notification
        /// </summary>
        string MerchantUID
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: identifies the merchant ZID assigned to the notification
        /// </summary>
        int ZID
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: identifies the agent UID assigned to the notification
        /// </summary>
        string AgentUID
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: identifies the agent ID assigned to the notification
        /// </summary>
        int AgentID
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: user name that initiates notification
        /// </summary>
        string UserName
        {
            get;
            set;
        }

        /// <summary>
        /// get: contains key, value of custom message values
        /// </summary>
        Dictionary<string, string> MessageParameters
        {
            get;
        }

        /// <summary>
        /// get: contains key, value of custom subject values
        /// </summary>
        Dictionary<string, string> SubjectParameters
        {
            get;
        }

        /// <summary>
        /// get/set: datetime when notification is queued in the Outbox
        /// </summary>
        DateTime TimeQueuedUTC
        {
            get;
            set;
        }

        /// <summary>
        /// adds email recipient to email notification
        /// </summary>
        /// <param name="email">email address</param>
        void AddRecipient(string email);

        /// <summary>
        /// removes email recipient if email address exists in the TO collection 
        /// </summary>
        /// <param name="email"></param>
        void RemoveRecipient(string email);

        /// <summary>
        /// adds email CC recipient to email notification
        /// </summary>
        /// <param name="email"></param>
        void AddCCRecipient(string email);

        /// <summary>
        /// removes email CC recipient if email address exists in CC collection
        /// </summary>
        /// <param name="email"></param>
        void RemoveCCRecepient(string email);

        void AddBccRecipient(string email);

        void RemoveBccRecipient(string email);

        /// <summary>
        /// add additional notifications to send 
        /// </summary>
        /// <param name="notification"></param>
        void AddNotification(Notification notification);

        /// <summary>
        /// add notification message to notification
        /// </summary>
        /// <param name="message"></param>
        void AddMessage(INotificationMessage message);

        /// <summary>
        /// renders and returns notification message
        /// </summary>
        /// <returns></returns>
        string GetMessage();

        /// <summary>
        /// renders and returns notification subject
        /// </summary>
        /// <returns></returns>
        string GetSubject();

        /// <summary>
        /// sets message parameter values read from paramObj properties
        /// </summary>
        /// <param name="paramObj"></param>
        void SetMessageParameter(object paramObj);

        /// <summary>
        /// sets subject parameter values read from paramObj properties
        /// </summary>
        /// <param name="paramObj"></param>
        void SetSubjectParameter(object paramObj);

    }
}
