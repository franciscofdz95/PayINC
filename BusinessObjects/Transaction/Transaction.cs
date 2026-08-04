using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

using PaymentXP.BusinessObjects.FDR;
using System.Configuration;
// PAYPAL BREADCRUMB
//using com.paypal.sdk.profiles;

namespace PaymentXP.BusinessObjects
{
   

    [Serializable]
    public class Transaction : iTransaction
    {
        string m_UID;
        string m_MerchantUID;
        string m_MerchantID;
        string m_MerchantKey;
        string m_MerchantName;
        MerchantApp m_Merchant;
        string m_Action = string.Empty;
        private FDRUtil m_FDRutil = new FDRUtil();

        long m_TransID;
        long m_RecurID;
        int m_StatusID = 0; //Default status open
        int m_BatchID = 0;
        string m_StatusName = string.Empty;

        protected TransTypeID m_TransTypeID = TransTypeID.None;

        decimal m_Amount;
        decimal m_PartialAuthAmount;

        string m_ReferenceNumber;
        string m_Description = string.Empty;
        string m_CompanyName = string.Empty;
        DateTime m_PostedDate;
        DateTime m_TransactionDate;
        Response m_TransactionResponse = new Response();

        string m_Email = string.Empty;
        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;


        //Search fields
        DateTime m_SearchBeginDate;
        DateTime m_SearchEndDate;

        string m_CustomerID = string.Empty;
        string m_CustomerName = string.Empty;
        string m_CustomerIP = string.Empty;

        string m_CustomInfo1 = string.Empty;
        string m_CustomInfo2 = string.Empty;
        string m_CustomInfo3 = string.Empty;
        string m_CustomInfo4 = string.Empty;
        string m_CustomInfo5 = string.Empty;
        string m_CustomInfo6 = string.Empty;
        string m_CustomInfo7 = string.Empty;
        string m_CustomInfo8 = string.Empty;
        string m_CustomInfo9 = string.Empty;
        string m_CustomInfo10 = string.Empty;
        string m_CustomInfo11 = string.Empty;
        string m_CustomInfo12 = string.Empty;
        string m_CustomInfo13 = string.Empty;
        string m_CustomInfo14 = string.Empty;
        string m_CustomInfo15 = string.Empty;
        string m_CustomInfo16 = string.Empty;
        string m_CustomInfo17 = string.Empty;
        string m_CustomInfo18 = string.Empty;
        string m_CustomInfo19 = string.Empty;
        string m_CustomInfo20 = string.Empty;

        string m_MerchantIP = string.Empty;
        string m_MerchantData = string.Empty;	 //optional info from the merchant to be sent in the online response
        string m_URLReferrer = string.Empty;
        string m_PostbackURL = string.Empty;

        string m_FreightAmount = string.Empty;
        string m_TaxAmount = string.Empty;
        string m_TaxIndicator = string.Empty;
        string m_PurchaseCode = string.Empty;
        string m_ProductDesc = string.Empty;


        //Billing Info
        string m_BillingFirstName = string.Empty;
        string m_BillingLastName = string.Empty;
        string m_BillingAddress = string.Empty;
        string m_BillingCity = string.Empty;
        string m_BillingState = string.Empty;
        string m_BillingZip = string.Empty;
        string m_BillingCountry = string.Empty;
        string m_BillingPhone = string.Empty;
        string m_BillingFax = string.Empty;
        string m_BillingEmail = string.Empty;

        //Shipping Info
        bool m_SameAsBilling;
        string m_ShippingFirstName = string.Empty;
        string m_ShippingLastName = string.Empty;
        string m_ShippingAddress = string.Empty;
        string m_ShippingAddress2 = string.Empty;
        string m_ShippingCity = string.Empty;
        string m_ShippingState = string.Empty;
        string m_ShippingZip = string.Empty;
        string m_ShippingCountry = string.Empty;
        string m_SequenceNo = string.Empty;
        Schedule m_Schedule;
        bool m_SendEmail = false;
        decimal m_OriginalAmount;
        decimal m_TotalCreditAmount;
        string m_Partner = string.Empty;
        decimal m_TotalCaptureAmount;

        string m_BaseUrl = string.Empty;
        Transaction m_OrigTransaction;
        string m_VoidDate = string.Empty;
        string m_LogRequestID = string.Empty;
        string m_SSLProtocol = string.Empty;
        string m_SSLCipher = string.Empty;
        string m_AkamaiSessionID = string.Empty;

        bool m_IsRecurring = false;
        private RecurringLog m_RecurringPaymentRetry = null;
        public RecurringLog RecurringPaymentRetry
        {
            get { return m_RecurringPaymentRetry; }
            set { m_RecurringPaymentRetry = value; }
        }

        public string VoidDate
        {
            get { return m_VoidDate; }
            set { if (value != null) m_VoidDate = value; }
        }
        /// <summary>
        /// Typically the value of WebUtil.GetBaseUrl(). useful for paypal. when redirecting back from paypal to meritus
        /// we must supply paypal with the currect return url.
        /// </summary>
        public string BaseUrl
        {
            get { return m_BaseUrl; }
            set { m_BaseUrl = value; }
        }

        public Transaction OrigTransaction
        {
            get { return m_OrigTransaction; }
            set { m_OrigTransaction = value; }
        }

        public string Partner
        {
            get { return m_Partner; }
            set { m_Partner = value; }
        }

        private bool m_HasItems = false;

        public bool HasItems
        {
            get { return m_HasItems; }
            set { m_HasItems = value; }
        }

        private Token m_Token;

        public Token Token
        {
            get { return m_Token; }
            set { m_Token = value; }
        }

        //Iovation
        string m_IovationBlackBox = string.Empty;
        string m_ClientIovationBlackBox = string.Empty;

        CheckTransaction m_IovationRequest = null;
        CheckTransactionResponse m_IovationResponse = null;

        //MaxMind
        //MaxMindRequest m_MaxMindRequest = null;
        MaxMindResponse m_MaxMindResponse = null;

        //Usercreated Information
        string m_UserName = string.Empty;
        string m_GatewayModeUID = string.Empty;

        //Invoice
        int m_InvoiceID;


        // PAYPAL BREADCRUMB
        //private IAPIProfile m_profile = null;

        //public IAPIProfile Profile
        //{
        //    get { return m_profile; }
        //    set { m_profile = value; }
        //}

        private int m_ReleasedBy = 0;

        public int ReleasedBy
        {
            get { return m_ReleasedBy; }
            set { m_ReleasedBy = value; }
        }

        private string m_ReleasedByUser = "";
        
        public string ReleasedByUser
        {
            get { return m_ReleasedByUser; }
            set { m_ReleasedByUser = value; }
        }

        private string m_VoidedByUser = "";

        public string VoidedByUser
        {
            get { return m_VoidedByUser; }
            set { m_VoidedByUser = value; }
        }

        public Transaction()
        { }

        string m_SendUserEmail = string.Empty;
        public string SendUserEmail
        {
            set { m_SendUserEmail = value; }
            get { return m_SendUserEmail; }
        }

        public string UserName
        {
            set { m_UserName = value; }
            get { return m_UserName; }
        }

        public string GatewayModeUID
        {
            set { m_GatewayModeUID = value; }
            get { return m_GatewayModeUID; }
        }

        public decimal OriginalAmount
        {
            get { return m_OriginalAmount; }
            set { m_OriginalAmount = value; }
        }

        public decimal TotalCreditAmount
        {
            get { return m_TotalCreditAmount; }
            set { m_TotalCreditAmount = value; }
        }

        public decimal TotalCaptureAmount
        {
            get { return m_TotalCaptureAmount; }
            set { m_TotalCaptureAmount = value; }
        }

        public int InvoiceID
        {
            get
            {
                return m_InvoiceID;
            }
            set
            {
                m_InvoiceID = value;
            }
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }
        public string MerchantUID
        {
            get { return m_MerchantUID; }
            set { m_MerchantUID = value; }
        }
        public string MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }
        public string MerchantKey
        {
            get { return m_MerchantKey; }
            set { m_MerchantKey = value; }
        }
        public string MerchantName
        {
            get { return m_MerchantName; }
            set { m_MerchantName = value; }
        }

        public MerchantApp Merchant
        {
            get { return m_Merchant; }
            set { m_Merchant = value; }
        }

        public string Action
        {
            get { return m_Action; }

            set { m_Action = value; }
        }

        public long TransID
        {
            get
            {
                return m_TransID;
            }
            set
            {
                m_TransID = value;
            }
        }

        public long RecurID
        {
            get
            {
                return m_RecurID;
            }
            set
            {
                m_RecurID = value;
            }
        }


        public int StatusID
        {
            get
            {
                return m_StatusID;
            }
            set
            {
                m_StatusID = value;
            }
        }

        public int BatchID
        {
            get
            {
                return m_BatchID;
            }
            set
            {
                m_BatchID = value;
            }
        }

        public string StatusName
        {
            get { return m_StatusName; }

            set { m_StatusName = value; }
        }

        public virtual TransTypeID TransTypeID
        {
            get
            {
                return m_TransTypeID;
            }
            set { m_TransTypeID = value; }

        }


        public decimal Amount
        {
            get
            {
                return m_Amount;
            }
            set
            {
                m_Amount = value;
            }
        }

        public decimal PartialAuthAmount
        {
            get
            {
                return m_PartialAuthAmount;
            }
            set
            {
                m_PartialAuthAmount = value;
            }
        }

        public string ReferenceNumber
        {
            get
            {
                return m_ReferenceNumber;
            }
            set
            {
                m_ReferenceNumber = value;
            }
        }

        public string Description
        {
            get
            {
                return m_Description;
            }
            set
            {
                m_Description = value;
            }
        }

        public string CompanyName
        {
            get
            {
                return m_CompanyName;
            }
            set
            {
                m_CompanyName = value;
            }
        }


        public DateTime PostedDate
        {
            get { return m_PostedDate; }
            set { m_PostedDate = value; }
        }

        public DateTime TransactionDate
        {
            get { return m_TransactionDate; }
            set { m_TransactionDate = value ;}
        }

        public Response TransactionResponse
        {
            get { return m_TransactionResponse; }
            set { m_TransactionResponse = value; }
        }



        public DateTime SearchBeginDate
        {
            get { return m_SearchBeginDate; }
            set { m_SearchBeginDate = value; }
        }
        public DateTime SearchEndDate
        {
            get { return m_SearchEndDate; }
            set { m_SearchEndDate = value; }
        }

        public string Email
        {
            get { return m_Email; }
            set { m_Email = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        public string CustomerID
        {
            get
            {
                return m_CustomerID;
            }
            set
            {
                m_CustomerID = value;
            }
        }

        public string CustomerName
        {
            get { return m_CustomerName; }
            set { m_CustomerName = value; }
        }

        public string CustomerIP
        {
            get { return m_CustomerIP; }
            set { if (value != null) m_CustomerIP = value; }
        }

        public string MerchantIP
        {
            get { return m_MerchantIP; }
            set { if (value != null) m_MerchantIP = value; }
        }

        public string MerchantData
        {
            get { return m_MerchantData; }
            set { if (value != null) m_MerchantData = value; }
        }

        public string URLReferrer
        {
            get { return this.m_URLReferrer; }
            set { this.m_URLReferrer = value; }
        }

        /// <summary>
        /// used during enterpayment -> enterpayent_response cycle, if this url is set, then it will post TO this url. (remote post)
        /// </summary>
        public string PostbackURL
        {
            get { return m_PostbackURL; }
            set { m_PostbackURL = value; }
        }

        public string FreightAmount { get { return m_FreightAmount; } set { m_FreightAmount = value; } }
        public string TaxAmount { get { return m_TaxAmount; } set { m_TaxAmount = value; } }
        public string TaxIndicator { get { return m_TaxIndicator; } set { m_TaxIndicator = value; } }
        public string PurchaseCode { get { return m_PurchaseCode; } set { m_PurchaseCode = value; } }
        public string ProductDesc { get { return m_ProductDesc; } set { m_ProductDesc = value; } }


        public string CustomInfo1
        {
            get { return m_CustomInfo1; }
            set { if (value != null) m_CustomInfo1 = value; }
        }
        public string CustomInfo2
        {
            get { return m_CustomInfo2; }
            set { if (value != null) m_CustomInfo2 = value; }
        }
        public string CustomInfo3
        {
            get { return m_CustomInfo3; }
            set { if (value != null) m_CustomInfo3 = value; }
        }
        public string CustomInfo4 { get { return m_CustomInfo4; } set { m_CustomInfo4 = value; } }
        public string CustomInfo5 { get { return m_CustomInfo5; } set { m_CustomInfo5 = value; } }
        public string CustomInfo6 { get { return m_CustomInfo6; } set { m_CustomInfo6 = value; } }
        public string CustomInfo7 { get { return m_CustomInfo7; } set { m_CustomInfo7 = value; } }
        public string CustomInfo8 { get { return m_CustomInfo8; } set { m_CustomInfo8 = value; } }
        public string CustomInfo9 { get { return m_CustomInfo9; } set { m_CustomInfo9 = value; } }
        public string CustomInfo10 { get { return m_CustomInfo10; } set { m_CustomInfo10 = value; } }
        public string CustomInfo11 { get { return m_CustomInfo11; } set { m_CustomInfo11 = value; } }
        public string CustomInfo12 { get { return m_CustomInfo12; } set { m_CustomInfo12 = value; } }
        public string CustomInfo13 { get { return m_CustomInfo13; } set { m_CustomInfo13 = value; } }
        public string CustomInfo14 { get { return m_CustomInfo14; } set { m_CustomInfo14 = value; } }
        public string CustomInfo15 { get { return m_CustomInfo15; } set { m_CustomInfo15 = value; } }
        public string CustomInfo16 { get { return m_CustomInfo16; } set { m_CustomInfo16 = value; } }
        public string CustomInfo17 { get { return m_CustomInfo17; } set { m_CustomInfo17 = value; } }
        public string CustomInfo18 { get { return m_CustomInfo18; } set { m_CustomInfo18 = value; } }
        public string CustomInfo19 { get { return m_CustomInfo19; } set { m_CustomInfo19 = value; } }
        public string CustomInfo20 { get { return m_CustomInfo20; } set { m_CustomInfo20 = value; } }


        public string BillingFirstName
        {
            get
            {
                return m_BillingFirstName;
            }
            set
            {
                m_BillingFirstName = value;
            }
        }

        public string BillingLastName
        {
            get
            {
                return m_BillingLastName;
            }
            set
            {
                m_BillingLastName = value;
            }
        }

        public string BillingAddress
        {
            get
            {
                return m_BillingAddress;
            }
            set
            {

                m_BillingAddress = m_FDRutil.MakeIntoAlphaNumericPeriodSpace(value);
            }
        }

        public string BillingCity
        {
            get
            {
                return m_BillingCity;
            }
            set
            {
                m_BillingCity = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingState
        {
            get
            {
                return m_BillingState;
            }
            set
            {
                m_BillingState = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingZip
        {
            get
            {
                return m_BillingZip;
            }
            set
            {
                //m_BillingZip = m_FDRutil.MakeIntoNumeric(value);
                m_BillingZip = m_FDRutil.MakeIntoAlphaNumericNoPeriodWithSpace(value);
            }
        }

        public string BillingCountry
        {
            get
            {
                return m_BillingCountry;
            }
            set
            {
                m_BillingCountry = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingPhone
        {
            get
            {
                return m_BillingPhone;
            }
            set
            {
                m_BillingPhone = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingFax
        {
            get
            {
                return m_BillingFax;
            }
            set
            {
                m_BillingFax = value;
            }
        }

        public string BillingEmail
        {
            get
            {
                return m_BillingEmail;
            }
            set
            {
                m_BillingEmail = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public bool SameAsBilling
        {
            get { return m_SameAsBilling; }
            set { m_SameAsBilling = value; }
        }

        public string ShippingFirstName
        {
            get
            {
                return m_ShippingFirstName;
            }
            set
            {
                m_ShippingFirstName = value;
            }
        }

        public string ShippingLastName
        {
            get
            {
                return m_ShippingLastName;
            }
            set
            {
                m_ShippingLastName = value;
            }
        }

        public string ShippingAddress
        {
            get
            {
                return m_ShippingAddress;
            }
            set
            {
                m_ShippingAddress = value;
            }
        }

        public string ShippingAddress2
        {
            get
            {
                return m_ShippingAddress2;
            }
            set
            {
                m_ShippingAddress2 = value;
            }
        }

        public string ShippingCity
        {
            get
            {
                return m_ShippingCity;
            }
            set
            {
                m_ShippingCity = value;
            }
        }

        public string ShippingState
        {
            get
            {
                return m_ShippingState;
            }
            set
            {
                m_ShippingState = value;
            }
        }

        public string ShippingZip
        {
            get
            {
                return m_ShippingZip;
            }
            set
            {
                m_ShippingZip = value;
            }
        }

        public string ShippingCountry
        {
            get
            {
                return m_ShippingCountry;
            }
            set
            {
                m_ShippingCountry = value;
            }
        }

        public string SequenceNo
        {
            get { return m_SequenceNo; }
            set { m_SequenceNo = value; }
        }

        public Schedule Schedule
        {
            get
            {
                if (m_Schedule == null)
                    m_Schedule = new Schedule();

                return m_Schedule;
            }
            set
            {
                m_Schedule = value;
            }
        }
        public bool SendEmail
        {
            get { return m_SendEmail; }
            set { m_SendEmail = value; }
        }

        public string IovationBlackBox
        {
            get { return m_IovationBlackBox; }
            set { m_IovationBlackBox = value; }
        }

        public string ClientIovationBlackBox
        {
            get { return m_ClientIovationBlackBox; }
            set { m_ClientIovationBlackBox = value; }
        }

        public CheckTransaction IovationRequest
        {
            get { return m_IovationRequest; }
            set { m_IovationRequest = value; }
        }
        public CheckTransactionResponse IovationResponse
        {
            get { return m_IovationResponse; }
            set { m_IovationResponse = value; }
        }


        //public MaxMindRequest MaxMindRequest
        //{
        //    get { return m_MaxMindRequest; }
        //    set { m_MaxMindRequest = value; }
        //}

        public MaxMindResponse MaxMindResponse
        {
            get { return m_MaxMindResponse; }
            protected set { m_MaxMindResponse = value; }
        }


        private string m_PayPalEmail;

        public string PayPalEmail
        {
            get { return m_PayPalEmail; }
            set { m_PayPalEmail = value; }
        }

        private string m_PayPalBillingID;

        public string PayPalBillingID
        {
            get { return m_PayPalBillingID; }
            set { m_PayPalBillingID = value; }
        }

        private bool m_PayPalBillingIDDisabled;

        public bool PayPalBillingIDDisabled
        {
            get { return m_PayPalBillingIDDisabled; }
            set { m_PayPalBillingIDDisabled = value; }
        }


        public int BillToMerchantID { get; set; }

        public string BillToMerchantKey { get; set; }

        private List<TransactionItem> m_TransactionItems;

        public List<TransactionItem> TransactionItems
        {
            get { return m_TransactionItems; }
            set { m_TransactionItems = value; }
        }

        public string LogRequestID
        {
            get { return m_LogRequestID; }
            set { m_LogRequestID = value; }
        }

        /// <summary>
        /// When True, will UrlEncode all Values (in Key/Value pairs) when returning the Response String
        /// </summary>
        public bool EncodeResponse { get; set; }

        DateTime m_ReleaseDate = DateTime.MinValue;

        public DateTime ReleaseDate
        {
            get { return m_ReleaseDate; }
            set { m_ReleaseDate = value; }
        }

        DateTime m_SuspendedDate = DateTime.MinValue;

        /// <summary>
        /// The date FraudXP got a hold of this transaction (and set the Status to either Decline or Review)
        /// </summary>
        public DateTime SuspendedDate
        {
            get { return m_SuspendedDate; }
            set { m_SuspendedDate = value; }
        }

        private FraudXPEmailTo _FraudXPEmail = FraudXPEmailTo.NONE;

        /// <summary>
        /// Used to determine user type to send real-time Fraud XP alerts to for fraud xp transactions
        /// placed in review, voided or released
        /// </summary>
        public FraudXPEmailTo FraudXPUserEmail
        {
            get { return this._FraudXPEmail; }
            set { this._FraudXPEmail = value; }
        }

        public string SSLProtocol
        {
            get { return this.m_SSLProtocol; }
            set { this.m_SSLProtocol = value; }
        }

        public string SSLCipher
        {
            get { return this.m_SSLCipher; }
            set { this.m_SSLCipher = value; }
        }

        public string AkamaiSessionID
        {
            get { return this.m_AkamaiSessionID; }
            set { this.m_AkamaiSessionID = value; }
        }

        //Ani:Start

        /// <summary>
        /// used to flag a credit card charge as a recurring transaction so that we can send
        /// the correct recurring/rebill flags to FDR. this flag is only applicable for
        /// Nashville front-end users
        /// </summary>
        public bool IsRecurring
        {
            get
            {
                return this.m_IsRecurring;
            }
            set
            {
                this.m_IsRecurring = value;
            }
        }

        public string OnlineRefundEnabledCardTypes
        {
            get
            {
                string _value = ConfigurationManager.AppSettings["OnlineRefundEnabledCardTypes"].ToString();
                return string.IsNullOrEmpty(_value) ? string.Empty : _value;
            }
        }

        public string PCCSEnabledCardTypes
        {
            get
            {
                string _value = ConfigurationManager.AppSettings["PCCSEnabledCardTypes"].ToString();
                return string.IsNullOrEmpty(_value) ? string.Empty : _value;
            }
        } 
        //Ani:End

        //PXP-15890

        private bool isCardTypeDisabled = false;
        public bool IsCardTypeDisabled 
        {
            get { return isCardTypeDisabled; } 
            set { isCardTypeDisabled = value;}
        }
        
        //Methods
        public virtual bool Validate()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        //Methods
        public virtual bool ValidateRequiredFields()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        //Methods
        public string GetShortTransTypeDesc()
        {
            string transtype = string.Empty;


            switch (this.TransTypeID)
            {
                case TransTypeID.ACHCheckingDebit:
                case TransTypeID.ACHCheckingPreAuth:
                case TransTypeID.ACHSavingsDebit:
                case TransTypeID.CCAuthorize:
                case TransTypeID.CCCharge:
                    transtype = "SALE";
                    break;
                case TransTypeID.ACHCheckingCredit:
                case TransTypeID.ACHSavingsCredit:
                case TransTypeID.CCReturn:
                case TransTypeID.CCReturnBlind:
                    transtype = "CREDIT";
                    break;
                default:
                    transtype = "UNKNOWN";
                    break;
            }


            return transtype;
        }

        public static Uri GetUri(string url)
        {
            Uri uri = null;

            try
            {
                uri = new Uri(url);
            }
            catch { }

            return uri;
        }

        public static string GetURLNoQuery(string url)
        {
            string rURL = string.Empty;
            try
            {
                Uri uri = Transaction.GetUri(url);
                if (uri != null)
                {
                    string query = uri.Query;
                    rURL = url.Substring(0, url.Length - query.Length);
                }
            }
            catch
            {

            }

            return rURL;
        }


        public static bool ValidIPAddress(string ip)
        {
            bool perform = false;
            try
            {
                string IPMatchExp = @"\b(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\b";
                
                //incorrect regex string for ip address. can pass in any number for ip in the range (0-999)
                //string IPMatchExp = @"(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3})";
                System.Text.RegularExpressions.Match theMatch = System.Text.RegularExpressions.Regex.Match(ip, IPMatchExp);


                perform = theMatch.Success;
            }
            catch (Exception exc)
            {
                perform = false;
            }

            return perform;

        }


        protected string LogIfDifferent(string PropertyName, string CloneValue, string OriginalValue)
        {
            if (CloneValue.Trim() != OriginalValue.Trim())
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, CloneValue, OriginalValue));
            }
            else
            {
                return string.Empty;
            }
        }

    }
}
