using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Reflection;
using System.Linq;

namespace PaymentXP.BusinessObjects
{
    public enum HTTPRequestType
    {
        POST = 0,
        GET = 1
    }

    public enum Pad
    {
        Unknown = 0,
        Left = 1,
        Right = 2
    }

    public enum CardType
    {
        Unknown = 0,
        CT_302_Discover_06_16 = 302,
        CT_305_MasterCard_05_16 = 305,
        CT_315_MasterCard_07_16 = 315,
        CT_305_MasterCard_36_16 = 3051,
        CT_306_VISA_04_16 = 306,
        CT_307_AMEX_03_15 = 307,
        CT_309_JCB_03_16 = 309,
        CT_310_Diners_03_14 = 310,
        CT_305_MasterCard_15_16 = 315
    }

    public enum BankAccountType
    {
        None = 0,
        Checking = 1,
        Saving = 2
    }

    public enum TransactionType
    {
        None = 0,
        Sale = 1,
        Refund = 2,
        ACHRefund = 3,
        ACHVoid = 4,
        ACHDebitAddCustomer = 5,
        ACHCreditAddCustomer = 6,
        GetACHTransaction = 7,
        ACHRecurringDebitInsert = 8,
        ACHRecurringDebitUpdate = 9,
        ACHRelease = 33
    }

    public enum TransTypeID
    {
        None = 0,
        ACHCheckingCredit = 22,
        ACHCheckingPreAuth = 28,
        ACHCheckingDebit = 27,
        ACHSavingsCredit = 32,
        ACHSavingsPreAuth = 38,
        ACHSavingsDebit = 37,
        CCAuthorize = 310,
        CCSettle = 311,
        CCCharge = 312,
        CCChargeRecurring = 325,
        CCChargeRecurringUpdate = 329,
        CCVoid = 313,
        CCReturn = 314,
        CCCommTest = 315,
        CCTimeoutReversal = 316,
        CCVoidTrans = 317,
        CCRebill = 318,
        CCRefund = 319,
        DCAuthorize = 320,
        DCSettle = 321,
        DCCharge = 322,
        DCVoid = 323,
        DCCredit = 324,
        CCReturnBlind = 326,
        AddCustomerCCCharge = 327,
        CCSettleVerbalAuth = 328,
        CCAuthorizePartial = 330,
        CCCaptureOnly = 331,
        CCAdjust = 333,
        CCCloseBatch = 334,
        CCRelease,
        AddCustomerPayPalCharge = 427,
        PayPalSale = 412,
        PayPalAuth = 410,
        PayPalCapture = 411,
        PayPalVoid = 413,
        PayPalCredit = 414,
        PayPalRebill = 418,
        PayPalOrder = 450,
        PayPalGet = 462,
        PayPalDo = 463,
        IsSettleCheck = 421,
        VoidCreditCheck = 422,
        AddCustomer = 800,
        UpdateCustomer = 801,
        GetCustomer = 802,
        GetACHTransaction = 803,
        GetCCTransaction = 804,
        CustomerHosted = 805,
        GetMerchantProfile = 806,
        CCChargeInstallment = 807,
        CCCreditReversal=343,
    }

    public enum TransStatus
    {
        ACHOpen = 0,
        ACHCancel = 3,
        ACHClosed = 4,
        ACHDeclined = 19,
        ACHReturned = 9,
        ACHCorrection = 10,
        ACHRejected = 11,
    }

    public enum CheckType
    {
        None = 0,
        Personal = 1,      //PPD
        Business = 2      //CCD
        //Web,            //WEB
        //Telephone,      //TEL
        //RePresentment   //RCK
    }

    public enum ApplicationType
    {
        //EEF505E5-CD91-4B35-AF56-471CECE2BF5E	Retail	                1
        //7033F360-69EC-450A-9AC9-2342D2663809	Petroleum	            2
        //B44D8E49-FEAD-42D3-AD86-7A1DA15FCC60	Hospitality / Lodging	3
        //16797C45-85F2-4BBF-A6AF-659A260997FD	Mail Order / Internet	4
        //8E8C5F97-565F-4FE4-AA53-615345AEFB46	Restaurant w/ Tips	    5
        //2F7EFEE9-C9BF-4B48-9DD7-A9729FFBCA51	Restaurant w/o Tips	    6
        //007874B2-635A-4C55-876B-6B16C3B885A7	Check                   7
        //FDF490AD-7AAF-49AB-B7ED-D8E476F1A9F7	Stored Value	        8

        Retail = 1,
        Petroleum = 2,
        HospitalityLodging = 3,
        MailOrderInternet = 4,
        RestaurantWTips = 5,
        RestaurantWOTips = 6,
        Check = 7,
        StoredValue = 8
    }



    //Recurring Constants
    public enum BillingCycles
    {
        /// <summary>
        /// continue billing forever, no end date
        /// </summary>
        Auto = 1,

        /// <summary>
        /// fixed number of charges
        /// </summary>
        Fixed = 2,

        /// <summary>
        /// bill until this date
        /// </summary>
        EndDate = 3,
    }

    //Recurring Constants
    public enum OccurenceOptions
    {
        None = 0,
        Daily = 1,
        Monthly = 2
    }
    //----------------------------------------------------------------------------------------------------------------
    //Applies to OccurenceOptions #2
    public enum MontlyOptions
    {
        None = 0,
        Day = 1, //day of the month
        The = 2  // ex. the 1st Monday of every month
    }
    //----------------------------------------------------------------------------------------------------------------
    //Applies to OccurenceOptions #2, MontlyOptions #2
    public enum WeekOptions
    {
        None = 0,
        First = 1,
        Second = 2,
        Third = 3,
        Fourth = 4,
        Last = 5
    }
    //----------------------------------------------------------------------------------------------------------------
    //Applies to OccurenceOptions #2, MontlyOptions #2
    public enum WeekdayOptions
    {
        None = 0,
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }
    //----------------------------------------------------------------------------------------------------------------
    //Applies to OccurenceOptions #2, MontlyOptions # 1 and 2
    public enum MonthOfYearOptions
    {
        None = 0,
        One = 1,
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Eleven = 11,
        Twelve = 12
    }
    //----------------------------------------------------------------------------------------------------------------
    //Applies to OccurenceOptions #2, MontlyOptions #1
    public enum DayOfMonthOptions
    {
        None = 0,
        One = 1,
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Eleven = 11,
        Twelve = 12,
        Thirteen = 13,
        Fourteen = 14,
        Fifteen = 15,
        Sixteen = 16,
        Seventeen = 17,
        Eighteen = 18,
        Nineteen = 19,
        Twenty = 20,
        TwentyOne = 21,
        TwentyTwo = 22,
        TwentyThree = 23,
        TwentyFour = 24,
        TwentyFive = 25,
        TwentySix = 26,
        TwentySeven = 27,
        TwentyEight = 28,
        TwentyNine = 29,
        Thirty = 30,
        ThirtyOne = 31
    }

    public enum DailyOptions
    {
        None = 0,
        
        /// <summary>
        /// the number of days apart to execute recurring charge
        /// </summary>
        DaysApart = 1, 

        /// <summary>
        /// the selected week days (Mon, Tue, Wed, Thu, Fri, Sat, Sun) to execute recurring charge 
        /// </summary>
        WeekDays = 2,
    }

    public enum PaymentTypes
    {
        CC, /* Credit Card */
        ACH, /* ACH (Bank)  */
        Undefined /* there is no default so support Undefined */
    }

    public enum Alerts
    {
        None = 0,
        MerchantTickets = 1,
        HighSalesDay = 2,
        ClientServiceUpdate = 3,
        BatchDeposit = 4,
        StatusNotification = 5,
        ApprovedVolumeWarning = 6,
        AccountPendingReminder = 7,
        AccountPending = 8,
        NewsPromotional = 9,
        ActiveMerchant = 10,
        ClosedAccount = 11,
        Collections = 12,
        StatementReady = 13,
        Chargebacks = 14,
        LowActivity = 15,
        RiskUpdate = 16,
        FraudXPReview = 17,
        Financial = 18,
        MonthEndBatchDeposit = 19,
        FraudXPDailySummary = 20,
        DailyActivitySummary = 21,
        Retrievals = 22,
        NoActivity = 23,
        RecurringTransactionReport = 24,        
        DailyAutoReleaseOrVoidReport = 25,
        CBDefenderActivity = 26,
        CBDefenderReport = 27,
        UpdateXPUpdates = 28,
        UpcomingRecurringNotifications = 29
    }

    public enum AlertsCategory
    {
        None = 0,
        Thresholds = 7,
        Activity = 5,
        Basic = 1,
        Reports = 6,
        MerchantActivity = 4,
        FraudXP = 8,
        WorkFlow = 2,
        Financial = 3,
        UpcomingRecurringNotifications = 11,
        CBMSPlus = 9,
        UpdateXP = 10

    }

    public enum ePortals : int
    {
        ZEUS = 1,
        MERCHANT = 2,
        AGENT = 3,
        PAYMENTXP = 4,
        AppXP = 5
    }

    /// <summary>
    /// FraudXPEmailTo is used to indicate which user object to send email 
    /// notifications to for Fraud XP alerts
    /// </summary>
    [Flags]
    public enum FraudXPEmailTo
    {
        NONE = 0,
        MERCHANT = 2,
        CUSTOMER = 4,
        USER = 8
    }

    /// <summary>
    /// Api groups are the different APi systems that are defined by Meritus
    /// </summary>
    public enum ApiGroups
    {
        CBMS = 1,
        WEBHOST = 2
    }

    public enum eApiResourceID : int
    {
        Search = 1,
        NewCases = 2,
        PendingCases = 3,
        SentToBank = 4,
        CasesWon = 5,
        CasesLost = 6,
        CasesAccepted = 7,
        ViewCase = 8,
        DisputeCase = 9,
        AcceptCase = 10,
        UpdateCase = 11,
        SubmitCase = 12,
        ViewCaseDocument = 13,
        GetFile = 14,
        GetFileInfo = 15,
        GetFiles = 16,
        DeleteFile = 17,
        AddFile = 18,
        UpdateFileInfo = 19,
        GetTokenCC = 20,
        GetTokenACH = 21,
        GetTokenPaymentHosted = 22,
        GetTokenCustomerHosted = 23,
        CreditCardAuthorization = 24,
        CreditCardCapture = 25,
        CreditCardCharge = 26,
        CreditCardCredit = 27,
        CreditCardVoid = 28,
        CreditCardAdjust = 29,
        CreditCardCaptureOnly = 30,
        CreditCardCreditBlind = 31,
        CreditCardCloseBatch = 32,
        AddCustomerCCCharge = 33,
        CreditCardHosted = 34,
        CreditCardReBill = 35,
        CreditCardRecurringCharge = 36,
        GetCreditCardTransaction = 37,
        ACHDebit = 38,
        ACHCredit = 39,
        ACHRefund = 40,
        ACHVoid = 41,
        AddCustomerACHDebit = 42,
        AddCustomerACHCredit = 43,
        GetAchTransaction = 44,
        AddCustomer = 45,
        UpdateCustomer = 46,
        GetCustomer = 47,
        CustomerHosted = 48,
        CardNumberHosted = 49,
        ACHRecurringDebitInsert = 50,
        ACHRecurringDebitUpdate = 51,
        CreditCardRecurringUpdate = 52,
        //PXP-13410
        CreditCardCreditReversal = 53
    }


    public enum eGatewayPage
    {
        PXPPostSalePage = 1,
        CustomerHostedPage = 2,
        HostedPaymentPage = 3,
        L2L3Page = 4,
        AppxpSettingsPage = 5,
        ReceiptOptionsPage = 6,
        UpcomingRecurringNotification = 7,
        ZeusDeploymentPage = 8,
        MobileHostedPage = 9,
    }

    public enum eGatewayPageFieldCategory
    {
        NotSet = 0,
        CustomerInformation = 1,
        OrderInformation = 2,
        CustomFieldInformation = 3,
        BillingAddress = 4,
        ShippingAddress = 5,
        BankInformation = 6,
        CreditCardInformation = 7,
        PaymentInformation = 8,
        L2Data = 9,
        L3Data = 10,
        LineItemInformation = 11,
        BusinessInformation = 12,
        ProcessingVolume = 13,
        TradeReference = 14,
        AdditionalInformation = 15,
        MerchantProfile = 16,
        MOTOInternetQuestionnaire = 17,
        TransactionInformation = 18,
        UpcomingRecurringNotificationSettings = 19,
        EditableHostedPageFields = 20,
        MobileHostedPagePaymentDetails = 21,
        ACHProcessing = 22
    }

    public enum eGatewayPageField
    {
        CustomerName_CustomerInformation = 1,
        BillingAddress_CustomerInformation = 2,
        BillingCity_CustomerInformation = 3,
        BillingState_CustomerInformation = 4,
        BillingZip_CustomerInformation = 5,
        BillingCountry_CustomerInformation = 6,
        Phone_CustomerInformation = 7,
        Email_CustomerInformation = 8,
        CVV_CustomerInformation = 9,
        IPAddress_CustomerInformation = 10,
        ReferenceNumber_OrderInformation = 11,
        OrderDescription_OrderInformation = 12,
        PurchaseOrderNumber_OrderInformation = 13,
        ShippingAmount_OrderInformation = 14,
        TaxAmount_OrderInformation = 15,
        ShippingInfo_OrderInformation = 16,
        CustomField1_CustomFieldInformation = 17,
        CustomField2_CustomFieldInformation = 18,
        CustomField3_CustomFieldInformation = 19,
        CustomField4_CustomFieldInformation = 20,
        CustomField5_CustomFieldInformation = 21,
        CustomField6_CustomFieldInformation = 22,
        CustomField7_CustomFieldInformation = 23,
        CustomField8_CustomFieldInformation = 24,
        CustomField9_CustomFieldInformation = 25,
        CustomField10_CustomFieldInformation = 26,
        CustomField11_CustomFieldInformation = 27,
        CustomField12_CustomFieldInformation = 28,
        CustomField13_CustomFieldInformation = 29,
        CustomField14_CustomFieldInformation = 30,
        CustomField15_CustomFieldInformation = 31,
        CustomField16_CustomFieldInformation = 32,
        CustomField17_CustomFieldInformation = 33,
        CustomField18_CustomFieldInformation = 34,
        CustomField19_CustomFieldInformation = 35,
        CustomField20_CustomFieldInformation = 36,
        FirstName_CustomerInformation = 37,
        LastName_CustomerInformation = 38,
        Fax_CustomerInformation = 39,
        ShippingAddress_ShippingAddress = 40,
        ShippingCity_ShippingAddress = 41,
        ShippingState_ShippingAddress = 42,
        ShippingZip_ShippingAddress = 43,
        ShippingCountry_ShippingAddress = 44,
        BankName_BankInformation = 45,
        AccountName_BankInformation = 46,
        RoutingNumber_BankInformation = 47,
        AccountNumber_BankInformation = 48,
        BankAccountType_BankInformation = 49,
        CardNumber_CreditCardInformation = 50,
        CardExpDate_CreditCardInformation = 51,
        BillingAddress_BillingAddress = 52,
        BillingCity_BillingAddress = 53,
        BillingZip_BillingAddress = 54,
        BillingState_BillingAddress = 55,
        BillingCountry_BillingAddress = 56,
        CustomerRefNumber_L2Data = 57,
        SalesTaxAmount_L2Data = 58,
        FreightAmount_L3Data = 59,
        DutyAmount_L3Data = 60,
        DestinationZipCode_L3Data = 61,
        DestinationCountryCode_L3Data = 62,
        ShipFromZip_L3Data = 63,
        Description_LineItemInformation = 64,
        ProductCode_LineItemInformation = 65,
        Quantity_LineItemInformation = 66,
        TaxRate_LineItemInformation = 67,
        Merchantsells_BusinessInformation = 68,
        LocationTypesUID_BusinessInformation = 69,
        SquareFootageUID_BusinessInformation = 70,
        AreaZonesUID_BusinessInformation = 71,
        TinfoAverageMonthlyVMCVolume_ProcessingVolume = 72,
        //PXP-5087 abarua
        TinfoAverageMonthlyAMEXVolume_ProcessingVolume = 145,
        //ReturnCancelPolicy_AdditionalInformation=140,
        RefundPolicyAwareness_AdditionalInformation = 138,
        RefundPolicyAwarenessReason_AdditionalInformation=139,
        BusinessBankruptcy_AdditionalInformation = 147,
        AssociatedPrincipalTerminated_AdditionalInformation = 146,
        //PXP-5933 abarua
        BusinessBankruptcyReason_AdditionalInformation=174,
        AssociatedPrincipalTerminatedReason_AdditionalInformation = 156,

        TinfoAverageVMCTicket_ProcessingVolume = 73,
        TinfoHighestTicketAmount_ProcessingVolume = 74,
        VendorName_TradeReference = 75,
        PhoneNumber_TradeReference = 76,
        SalesMethod_AdditionalInformation = 77,
        ReturnPoliciesUID_AdditionalInformation = 78,
        cbxExistingAMEX_AdditionalInformation = 79,
        Network_AdditionalInformation = 80,
        Website_AdditionalInformation = 81,
        ProductSold_MerchantProfile = 82,
        ThirdParty_MerchantProfile = 83,
        Software_MerchantProfile = 84,
        DeliveryTime_MerchantProfile = 85,
        InternationalSales_MerchantProfile = 86,
        ProductOwner_MerchantProfile = 87,
        Consumers_MerchantProfile = 88,
        Fulfillment_MerchantProfile = 89,
        CRMvendor_MerchantProfile=116,
        CRM_Name_MerchantProfile = 117,
        CallCenter_MerchantProfile = 118,
        Call_Name_MerchantProfile = 119,
        VendorList_MerchantProfile = 90,
        Advertise_MerchantProfile = 91,
        Warranty_MerchantProfile = 92,
        Seasonal_MerchantProfile = 93,
        SeasonalMonths_MerchantProfile = 94,
        AMEXMID_MerchantProfile = 95,
        BusinessWebsite_MerchantProfile = 96,
        ConsumersDeposit_MerchantProfile = 97,
        FulfilmentHouse_MerchantProfile = 98,
        Vendors_MerchantProfile = 99,
        AmexStatement_AdditionalInformation = 100,
        ProcessMethod_AdditionalInformation = 108,
        UpcomingRecurringNotification_NotificationID = 109,
        UpcomingRecurringNotification_NotificationDays = 110,
        UpcomingRecurringNotification_EnableSilentPost = 111,
        ProductFulfillment_MerchantProfile = 113,
        EditableTransAmount = 114,
        R_Transaction_Amount = 101,
        R_Transaction_DateTime = 102,
        R_Transaction_Type = 103,
        R_Transaction_Status = 104,
        R_Payment_Information = 105,
        R_AuthCode = 106,
        R_TransID = 107,
        R_Mask_CardNumber = 115,

        //PXP-4988 and PXP-4954 Rohit Thakur
        OtherLocation_BusinessInformation = 129,
        StoreFrontNameMatchDBA_BusinessInformation = 130,
        StoreFrontNameMatchExplain_BusinessInformation = 131,
        InventoryByBusinessType_BusinessInformation = 132,
        InventoryByBusinessTypeReason_BusinessInformation = 133,
        BusinessHoursFrom_BusinessInformation = 134,
        BusinessHoursTo_BusinessInformation = 135,
        NumberOfEmployees_BusinessInformation = 136,
        TimeZone_BusinessInformation = 137,
        RefundPolicyAwareness_BusinessInformation = 138,
        RefundPolicyAwarenessReason_BusinessInformation = 139,
        ReturnCancelPolicy_AdditionalInformation = 140,
        //PXP-4950 abarua
        ThirdPartyCardDataAcess_MerchantProfile = 141,
        ThirdPartyCardDataAcessList_MerchantProfile = 142,
        CBMS_MerchantProfile = 143,
        CBMSList_MerchantProfile = 144,
        IncrementalPayments_MerchantProfile = 150,
        IncrementalDeposit1_MerchantProfile = 151,
        IncrementalDeposit2_MerchantProfile = 152,
        IncrementalDeposit3_MerchantProfile = 153,
        IncrementalDeposit4_MerchantProfile = 154,
        OtherAdvertise_MerchantProfile = 155,
        GuarantorBy_MerchantProfile = 173,
        AmexProcessingVolume_ProcessingVolume = 145,
        AssociatedPrincipalTerminated_ProcessingVolume = 146,
        BusinessBankruptcy_ProcessingVolume = 147,
        MCCSICCode_BusinessInformation = 148,
        BusinessClassification_BusinessInformation = 149,

        AvgProcessingMonth_AchProcessing =157,
        AvgProcessingTrans_AchProcessing =158,
        HighestProcessingTrans_AchProcessing = 159,
        EstimatedMonthlyTrans_AchProcessing = 160,
        EstimatedMonthlyReturns_AchProcessing = 161,
        EstimatedMonthlyCredits_AchProcessing = 162,
        TransMethods_AchProcessing = 163,
        TransMethodWritten_AchProcessing = 164,
        TransMethodInternet_AchProcessing = 165,
        InternetInitiatedURL_AchProcessing = 166,
        TransMethodTelephone_AchProcessing = 167,
        ProductsSoldTo_AchProcessing = 168,
        ProductsSoldConsumers_AchProcessing = 169,
        ProductsSoldBusiness_AchProcessing = 170,
        TransProcessedPrev_AchProcessing = 171,
        TransProcessedPrevReason_AchProcessing = 172,
         //Abarua PXP-6019

        ShippingServices_MerchantProfile = 175,
        // Added by koshlendra for PXP-6016 start
         GeographicAreas_AdditionalInformation  =176,
        // Added by koshlendra for PXP-6016 start
        OtherShippingServices_MerchantProfile = 177,
         //Ani: PXP-6018
        MOTOInternet_CustomerPaidInFull = 178,
                //Niranjan : PXP-6027 APEX/APPXP - MPA Question #17 needs to be added to AppXP and a drop down with the date references.  
        Authmerchandise_Moto = 179,
        //Code added by Amit for PXP-6009
        Amex_MarketingMaterials = 180,
        // Added by koshlendra for PXP-6013 start
        PurchaseProducts_AdditionalInformation = 181,
        // Added by koshlendra for PXP-6013 end

        // Start  PXP-6055  Fady Massoud 7/25/2018
        ShoppingCart_MOTOInternet = 182,
        ShoppingCartName_MOTOInternet = 183,
        // End   PXP-6055  Fady Massoud  7/25/2018

         // Start  PXP-6511  abarua 
        DepositsFutureServices_AdditionalInformation = 184,
        BusinessCashCarry_AdditionalInformation = 185,
        // End   PXP-6511  abarua
        //PXP-8043  Sanidhya Kumar Start
        Other_CRMVendorName=186
        //PXP-8043 Sanidhya Kumar End
}

    public enum eGatewayPageFieldMapping
    {
        Zeus_EditableTransAmount = 169,
        R_MaskCardNumber = 170
    }

    public enum DataType
    {
        Decimal = 1,
        String = 2,
        Number = 3,
        Boolean = 4,
        Collection = 5,
        ByteArray = 6,
        Percentage = 7,
        Phone = 8
    }

    public enum eRDBReserveType : int
    {
        NotSet = 0,

        /// <summary>
        /// Divert = 1
        /// </summary>
        Divert = 1,

        /// <summary>
        /// Reserve = 2
        /// </summary>
        Reserve = 2
    }

    public enum eRDBTransactionMethodType : int
    {
        NotSet = 0,

        /// <summary>
        /// All = 1
        /// </summary>
        All = 1,

        /// <summary>
        /// Release = 2
        /// </summary>
        Release = 2,

        /// <summary>
        /// Manual = 3
        /// </summary>
        Manual = 3
    }



    public enum eRDBTransactionType : int
    {
        NotSet = 0,

        /// <summary>
        /// Pay to Meritus, 1
        /// </summary>
        Meritus = 1,

        /// <summary>
        /// Pay to Merchant, 2
        /// </summary>
        Merchant = 2,

        /// <summary>
        /// Pay to Government, 3
        /// </summary>
        Government = 3,

        /// <summary>
        /// Pay to Receiver, 4
        /// </summary>
        Receiver = 4,

        /// <summary>
        /// Collect from Merchant, 5
        /// </summary>
        CollectReserve = 5,

        /// <summary>
        /// Void Transaction, 6
        /// </summary>
        Void = 6,

        /// <summary>
        /// Void Transaction (Pay to Meritus), 7
        /// </summary>
        VoidMeritusOps = 7,

        /// <summary>
        /// Void Transaction (Pay to Government), 8
        /// </summary>
        VoidGovernment = 8,

        /// <summary>
        /// Void Transaction (Pay to Receiver), 9
        /// </summary>
        VoidReceiver = 9,

        /// <summary>
        /// Void Transaction (Collect Reserve), 10
        /// </summary>
        VoidCollectReserve = 10,

        /// <summary>
        /// Release from Reserves Held at Meritus, 11. Automatically set by import.
        /// </summary>
        ReservesHeldAtMeritus = 11,
    }

    public enum eRDBBank : int
    {
        NotSet = 0,

        /// <summary>
        /// BankID = 1
        /// </summary>
        Wells = 1,

        /// <summary>
        /// BankID = 2
        /// </summary>
        Woodforest = 2,

        /// <summary>
        /// BankID = 3
        /// </summary>
        BankofAmerica = 3,

        /// <summary>
        /// BankID = 4
        /// </summary>
        Chase = 4,

        /// <summary>
        /// BankID = 5
        /// </summary>
        Ncal = 5,

        /// <summary>
        /// Reserves Held At Meritus = 6, a combination of banks.
        /// </summary>
        ReservesHeldAtMeritus = 6
    }

    public enum eRDBTransactionMethod : int
    {
        NotSet = 0,

        /// <summary>
        /// ACH = 1
        /// </summary>
        ACH = 1,

        /// <summary>
        /// Check = 2 
        /// </summary>
        Check = 2,

        /// <summary>
        /// Wire = 3
        /// </summary>
        Wire = 3,

        /// <summary>
        /// represents a manual ACH
        /// </summary>
        ACHManual = 5,

        /// <summary>
        /// Deposit = 7
        /// </summary>
        Deposit = 7,

        /// <summary>
        /// VoidedRelease = 8
        /// </summary>
        VoidedRelease = 8
    }

    public enum eRDBDivertCategory : int
    {

        /// <summary>
        /// ETC MRCH WITH ACH FLAG OFF, 16
        /// </summary>
        BatchDepositETC = 16,

        /// <summary>
        /// TAPE MRCH WITH ACH FLAG OFF, 17
        /// </summary>
        BatchDepositTAPE = 17,

        /// <summary>
        /// PAPER MRCH WITH ACH FLAG OFF, 18
        /// </summary>
        BatchDepositPAPER = 18,

        /// <summary>
        /// ADJUSTMENT RECS WITH ACH FLAG OFF, 19
        /// </summary>
        Adjustment = 19,

        /// <summary>
        /// DISCOUNT RECS WITH ACH FLAG OFF, 20
        /// </summary>
        DiscountFees = 20
    }

    public enum eRDBReserveSourceID : int
    {
        NotSet = 0,

        /// <summary>
        /// Daily SD-077 reserve captures. 100
        /// </summary>
        FundsWithheldDepositHoldbackPercentage = 100,

        /// <summary>
        /// Divert portion of daily SD-077 reserve captures , 101
        /// </summary>
        WithheldDepositReserve = 101,

        /// <summary>
        /// Deposit applied to reserve via MD-050 diversion, 102
        /// </summary>
        DivertedDeposit = 102,

        /// <summary>
        /// Adjustment applied to reserve via MD-050 diversion, 103
        /// </summary>
        DivertedAdjustment = 103,

        /// <summary>
        /// Discount applied to reserve via MD-050 diversion, 104
        /// </summary>
        DivertedProcesssingFees = 104,

        /// <summary>
        /// Funds Withheld (Monthly Batch Dep Holdback %) , 105
        /// </summary>
        FundsWithheldMonthlyBatchDepHoldbackPercentage = 105,

        /// <summary>
        /// Apply Diverted Activity to Merchant DDA, 106
        /// </summary>
        ApplyDivertedActivitytoMerchantDDA = 106,

        /// <summary>
        /// Apply Diverted Activity to Meritus Ops DDA, 107
        /// </summary>
        ApplyDivertedActivitytoMeritusOpsDDA = 107,

        /// <summary>
        /// Offset For Same Day Reserve Activity, 108
        /// </summary>
        OffsetForSameDayReserveActivity = 108,

        /// <summary>
        /// Release of reserve or divert, 200
        /// </summary>
        ReleaseOfFunds = 200,

        /// <summary>
        /// Release of reserve or divert to Meritus Ops, 202
        /// </summary>
        ReleaseFundsToMeritusOps = 202,

        /// <summary>
        /// Release of reserve or divert to Merchant, 203
        /// </summary>
        ReleaseFundsToMerchant = 203,

        /// <summary>
        /// Release of reserve or divert to Receiver, 204
        /// </summary>
        ReleaseFundsToReceiver = 204,

        /// <summary>
        /// Release of reserve or divert to Government, 205
        /// </summary>
        ReleaseFundsToGovernment = 205,

        /// <summary>
        /// Collect Reserve, 206
        /// </summary>
        CollectReserve = 206,

        /// <summary>
        /// Manual (irregular) reserve adjustment, 300
        /// </summary>
        ManualReserve = 300,

        /// <summary>
        /// Transfer of divert to reserve, 301	
        /// </summary>
        TransferDivertedFundsToReserve = 301,

        /// <summary>
        /// Void entry of release to merchant, 302
        /// </summary>
        ReleaseFundsToMerchantVOID = 302,

        /// <summary>
        /// Void entry of release to meritus, 303
        /// </summary>
        ReleaseFundsToMeritusVOID = 303,

        /// <summary>
        /// Cash Advance, 304
        /// </summary>
        CashAdvance = 304,

        /// <summary>
        /// Void entry of release to Receiver, 305
        /// </summary>
        ReleaseFundsToReceiverVOID = 305,

        /// <summary>
        /// Void entry of release to Government, 306
        /// </summary>
        ReleaseFundsToGovernmentVOID = 306,

        /// <summary>
        /// Reserve Adjustment, 307
        /// </summary>
        ReserveAdjustment = 307,

        /// <summary>
        /// Collect Reserve Void, 308
        /// </summary>
        CollectReserveVOID = 308,

        /// <summary>
        /// ReserveDeposit = 309, send to meritus to hold. we might split it amoung differnet banks.
        /// </summary>
        ReserveDeposit = 309,

        /// <summary>
        /// ACH rejected from merchants DDA, 400
        /// </summary>
        ACHReject = 400,

    }

    public enum eRDBReserveUploadTypeID : int
    {
        NotSet = 0,
        ACHRejects = 1,
        Releases = 2,
        ReservesHeldAtMeritus = 3,
        ADR060 = 4
    }

    public enum eRDBDiversionTypeID : int
    {
        [Description("Select")]
        NotSet = 0,

        [Description("Daily Deposit Disbursement")]
        DailyDepositDisbursement = 1,

        [Description("Reserve Plan")]
        ReservePlan = 2,

        [Description("Settlement DDA = Reserve DDA")]
        SettlementDDAEqualsReserveDDA = 3,

        [Description("Daily Adjustment Disbursement")]
        DailyAdjustmentDisbursement = 4
    }

    public enum FraudXPTransTypeID : int
    {
        CC = 1,
        ACH = 2,
    }

    /// <summary>
    /// enum for agent group ids to be used to identify type of Sales partner
    /// this references the table AgentGroup in database
    /// </summary>
    public enum SalesPartnerGroupID
    {        
        MidMarket = 1,
        DirectSales = 2,
        IndependentContractor = 3,
        House = 4,
        StrategicAlliance = 5,
        UnAssigned = 6,
    }



    ///enums for the Financial score card page
    ///Financial Score card categories
    public enum eScoreCardCategory
    {
        NotSet = 0,
        LiquidityRatios = 1,
        ProfitabilityRatios = 2,
        EfficiencyRatios = 3,
        CashFlow = 4
    }

    public enum eScoreCardItem
    {
        LiquidityRatios_TimePeriod = 1,
        LiquidityRatios_CurrentRatio = 2,
        LiquidityRatios_CurrentAssets = 3,
        LiquidityRatios_CurrentLiabilities = 4,
        LiquidityRatios_Inventory = 5,
        LiquidityRatios_QuickRatio = 6,
        LiquidityRatios_QuickAssets = 7,
        LiquidityRatios_DebtRatio = 8,
        LiquidityRatios_TotalAssets = 9,
        LiquidityRatios_TotalLiabilities = 10,
        LiquidityRatios_WorkingCapital = 11,
        LiquidityRatios_NetTangibleAssets = 12,
        LiquidityRatios_NetAssets = 13,
        LiquidityRatios_IntangibleAssets = 14,
        ProfitabilityRatios_ReturnonSales = 15,
        ProfitabilityRatios_GrossProfit = 16,
        ProfitabilityRatios_NetProfit = 17,
        ProfitabilityRatios_NetSales = 18,
        ProfitabilityRatios_ReturnonTotalAssets = 19,
        ProfitabilityRatios_ReturnonNetAssets = 20,
        EfficiencyRatios_TotalAssetsTurnoverRatio = 21,
        EfficiencyRatios_NetAssetsTurnoverRatio = 22,
        EfficiencyRatios_InventoryTurnoverRatio = 23,
        EfficiencyRatios_AccountsReceivabletoSalesRatio = 24,
        EfficiencyRatios_AccountsReceivables = 25,
        EfficiencyRatios_AccountsPayabletoSalesRatio = 26,
        EfficiencyRatios_AccountsPayables = 27,
        CashFlow_Netcashprovidedbyoperations = 28,
        CashFlow_Netcashusedininvesting = 29,
        CashFlow_Netcashprovidedbyfinancingactivities = 30,
        CashFlow_Effectofexchangeratechanges = 31,
        CashFlow_Netincreaseincashandcashequivalents = 32,
        CashFlow_Cashandcashequivalentsatbeginningofperiod = 33,
        CashFlow_Cashandcashequivalentsatendofperiod = 34
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class ActionAttribute : Attribute
    {
        public string ActionText { get; private set; }
        public string HistoryFieldName { get; private set; }
        public ActionAttribute(string action, string historyFieldName)
        {
            ActionText = action;
            HistoryFieldName = historyFieldName;
        }
    }

    public static class EnumExtensions
    {
        public static T GetAttribute<T>(this Enum enumValue) where T : Attribute
        {
            T attribute;
            MemberInfo memberInfo = enumValue.GetType().GetMember(enumValue.ToString()).FirstOrDefault();

            if (memberInfo != null)
            {
                attribute = (T)memberInfo.GetCustomAttributes(typeof(T), false).FirstOrDefault();
                return attribute;
            }
            return null;
        }
    }

    public enum SubscriptionAction
    {
        [Action("Enrollment", "Enroll")]
        Enrollment,
        [Action("Unenrollment", "Unenroll")]
        Unenrollment,
        [Action("Rule Change", "Rule Change")]
        Maintenance
    }

    public enum ProductRuleHistoryFilter
    {
        Status = 1,
        Rules = 2
    }

    public enum AchBankInfo
    {
        GOLDMAN_SACHS = 1,
        PAY_MY_BILL = 6,
        QUAN_COMM = 7,
        NCT = 10,
        NCAL = 11,
        FIFTH_THIRD = 12,
        KBT = 13,
        FDR = 14,
        CHASE = 15,
        WELLS = 17,
        MB_FINANCIAL = 18,
        FPS = 19,
        ABN_AMRO = 31,
        AIB = 32,
        BARDD = 33,
        BMO = 34,
        BRV = 35,
        CCC = 36,
        CPC = 37,
        CRA = 38,
        CTN = 39,
        ECHO = 40,
        EPX = 41,
        HAR = 42,
        MER = 43,
        MJP = 44,
        MRDN = 45,
        NBC = 46,
        PET = 47,
        PPRO = 48,
        VAN = 49,
        VCY = 50,
        DHB = 51,
        APT_PAY = 54
    }
}


