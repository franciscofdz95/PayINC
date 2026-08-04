using System;
using System.Collections.Generic;
using System.Text;

namespace Tsys.Sierra1081
{


    public enum CVV2ResponseCode
    {
        /// <summary>
        /// M CVV2/CVC2/CID - Match
        /// </summary>
        CVV2Match = 77,

        /// <summary>
        /// N CVV2/CVC2/CID - No Match
        /// </summary>
        CVV2NoMatch = 78,

        /// <summary>
        /// P Not Processed
        /// </summary>
        NotProcessed = 80,

        /// <summary>
        /// S Merchant has indicated that Verification Code is not present on card
        /// </summary>
        CVV2NotPresentOnCard = 83,

        /// <summary>
        /// U Issuer is not certified and/or has not provided Visa encryption keys
        /// </summary>
        IssuerNotCertified = 85,
    }

    public enum CardType
    {
        Unknown = 0,
        CT_302_Discover_06_16 = 302,
        CT_305_MasterCard_05_16 = 305,
        CT_305_MasterCard_36_16 = 3051,
        CT_306_VISA_04_16 = 306,
        CT_307_AMEX_03_15 = 307,
        CT_309_JCB_03_16 = 309,
        CT_310_Diners_03_14 = 310,
        CT_315_MasterCard_07_16 = 315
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
        Refund = 2
    }

    public enum TransTypeID
    {
        None = 0,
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
        IsSettleCheck = 421,
        VoidCreditCheck = 422,
        AddCustomer = 800,
        UpdateCustomer = 801,
        GetCustomer = 802,
        GetCCTransaction = 804,
        CustomerHosted = 805,
        GetMerchantProfile = 806,
        CCChargeInstallment = 807
    }

    public enum RecordFormat
    {
        HR = 0, //Header record
        PR = 1, //Paramter record
        DR = 2, //Detail record
        LI = 3, //LineItem record
        TR = 4  //Trailer record
    }

    public enum ErrorType
    {
        REQUIRED = 0,
        LENGTH = 1,
        INVALID = 2
    }

    public enum AccountDataSource
    {
        /// <summary>
        /// Unknown
        /// </summary>
        ADS_UK = 0,

        /// <summary>
        /// Manually keyed, Track 2 capable
        /// </summary>
        ADS_T = 1,

        /// <summary>
        /// Manually keyed, Track 1 capable
        /// </summary>
        ADS_X = 2,

        /// <summary>
        /// Manually keyed, terminal has no card reading capability
        /// </summary>
        ADS_AT = 3
    }

    //public enum TransactionCode
    //{
    //    /// <summary>
    //    /// Unknown
    //    /// </summary>
    //    TC_UK = 0,

    //    /// <summary>
    //    /// Purchase/Card Not Present (Online or Offline)
    //    /// </summary>
    //    TC_56 = 1,

    //    /// <summary>
    //    /// Bill Payment Transaction
    //    /// </summary>
    //    TC_5B = 2,

    //    /// <summary>
    //    /// Account Funding Purchase/Card Not Present (Online or Offline)
    //    /// </summary>
    //    TC_5H = 3,

    //    /// <summary>
    //    /// Cardholder Funds Transfer/Card Not Present (Online or Offline)
    //    /// </summary>
    //    TC_5K = 4,

    //    /// <summary>
    //    /// Credit/Return (Capture Only)
    //    /// </summary>
    //    TC_CR = 5,

    //    /// <summary>
    //    /// Private Label: Card Not Present - Private Issue Card
    //    /// </summary>
    //    TC_86 = 6,

    //    /// <summary>
    //    /// Account Funding Credit/Return (Capture Only)
    //    /// </summary>
    //    TC_FR = 7,

    //    /// <summary>
    //    /// Cardholder Funds Transfer Credit/Return (Capture Only)
    //    /// </summary>
    //    TC_TR = 8,

    //    /// <summary>
    //    /// Authorization Reversal
    //    /// </summary>
    //    TC_59 = 9,


    //    /// <summary>
    //    /// Retail
    //    /// </summary>
    //    TC_54 = 10
    //}

    public enum CardholderIdentificationCode
    {
        /// <summary>
        /// Unknown
        /// </summary>
        CIC_UK = 0,

        /// <summary>
        /// Address Verification Data, CPS/Card Not Present, or Electronic Commerce
        /// </summary>
        CIC_N = 1
    }

    public enum AuthorizationSourceCode
    {
        /// <summary>
        /// Unknown
        /// </summary>
        ACS_UK = 0,

        /// <summary>
        /// STIP (Stand-In Processing): time-out response
        /// </summary>
        ACS_1 = 1,

        /// <summary>
        /// STIP: amount below issuer limit
        /// </summary>
        ACS_2 = 2,

        /// <summary>
        /// STIP: issuer in Suppress Inquiry mode
        /// </summary>
        ACS_3 = 3,

        /// <summary>
        /// Direct Connect Issuer Generated Response (MasterCard, American Express) or STIP: issuer unavailable
        /// </summary>
        ACS_4 = 4,

        /// <summary>
        /// Issuer Generated Response
        /// </summary>
        ACS_5 = 5,

        /// <summary>
        /// POS system generated authorization code
        /// </summary>
        ACS_6 = 6,

        /// <summary>
        /// Acquirer approval: BASE I unavailable
        /// </summary>
        ACS_7 = 7,

        /// <summary>
        /// Acquirer approval of a referral
        /// </summary>
        ACS_8 = 8,

        /// <summary>
        /// Not Authorized (Includes Credits/Refunds)
        /// </summary>
        ACS_9 = 9,

        /// <summary>
        /// Referral: authorization code manually keyed
        /// </summary>
        ACS_D = 10,

        /// <summary>
        /// Offline voice center or chip-approved transaction, manually keyed approval code (for example, referrals)
        /// </summary>
        ACS_E = 11,

        /// <summary>
        /// CAFIS Interface Offline Post-Auth NOTE Currently in use by Japan Acquirer Services (JAS)
        /// </summary>
        ACS_F = 12,

        /// <summary>
        /// Issuer Approval, Post-Auth
        /// </summary>
        ACS_G = 13
    }

    public enum TransactionStatusCode
    {
        /// <summary>
        /// No Authorization Reversal Transmitted
        /// </summary>        
        TSC_00_AuthorizationReversal = 0,

        /// <summary>
        /// An Authorization Reversal Was Transmitted
        /// </summary>
        TSC_10_AuthorizationReversal = 1
    }

        /// <summary>
    /// Returned Authorization Characteristics Indicator (ACI).
    /// See section 5.152, table 5.71 for more details
    /// </summary>
    public enum ReturnedACI
    {
        /// <summary>
        /// A CPS qualified
        /// </summary>
        CPSQualified = 65,

        /// <summary>
        ///B Tokenized e-commerce with mobile device
        /// </summary>
        Tokenized_Ecommerce_With_MobileDevice = 66,

        /// <summary>
        ///E CPS qualified and Card Acceptor Data was supplied in the authorization request
        /// </summary>
        CPSQualified_CardAcceptorDataSupplied = 69,

        /// <summary>
        ///F CPS qualified for Visa Account Funding Transactions
        /// </summary>
        CPSqualified_VisaAccount_FundingTransactions = 70,

        /// <summary>
        ///I CPS qualified incremental authorization request
        /// </summary>
        CPSQualified_IncrementalAuthRequest = 73,

        /// <summary>
        ///J Card Not Present, Recurring Bill Payment
        /// </summary>
        CardNotPresent_RecurringBillPayment = 74,

        /// <summary>
        ///C CPS qualified for a self-service automated fuel dispense
        /// </summary>
        CPSQualified_SelfServiceAutomatedFuelDispense = 67,

        /// <summary>
        ///K CPS qualified and included an address verification request in the authorization request (Unable to read magnetic stripe)
        /// </summary>
        CPSQualified_IncludedAddressVerification_RequestAuthorizationRequest = 75,

        /// <summary>
        ///M Meets national payment service requirements with no addressverification: Direct Marketing
        /// </summary>
        MeetsNationalPaymentServiceRequirements = 77,

        /// <summary>
        ///N Not CPS qualified
        /// </summary>
        NotCPSqualified = 78,

        /// <summary>
        ///P CPS qualified and accepted for Preferred Customer qualificationor 3D Secure validation failure for T&E transaction
        /// </summary>
        CPSQualified_3DSecureValidationFailure = 80,

        /// <summary>
        ///R Recurring or Installment Payments
        /// </summary>
        Recurring_InstallmentPayments = 82,

        /// <summary>
        ///S CPS attempted for Preferred e-Commerce (3D Secure)
        /// </summary>
        CPSAttempted_PreferredECommerce = 83,

        /// <summary>
        ///T Transaction cannot participate in CPS
        /// </summary>
        CPSCannotParticipate = 84,

        /// <summary>
        ///U CPS qualified for Preferred e-Commerce (3D Secure)
        /// </summary>
        CPSQualified_PreferredECommerce = 85,

        /// <summary>
        ///V CPS qualified and included an address verification request in the authorization request
        /// </summary>
        CPSQualified_IncludedAddressVerification = 86,

        /// <summary>
        ///W CPS qualified for Basic e-Commerce (Non-3D Secure)
        /// </summary>
        CPSQualified_BasicEcommerce = 87,

        /// <summary>
        ///<SPACE> If “Y” sent and transaction not qualified (VAS downgrade)
        /// </summary>
        NotQualified_VASDownGrade = 32,

    }

    public enum AuthSourceCode
    {
        /// <summary>
        /// 1 STIP (Stand-In Processing): time-out response
        /// </summary>
        TimeOutResponse = 49,

        /// <summary>
        /// 2 STIP: amount below issuer limit
        /// </summary>
        AmountBelowIssuerLimit = 50,

        /// <summary>
        ///3 STIP: issuer in Suppress Inquiry mode
        /// </summary>
        SuppressInquiryMode = 51,

        /// <summary>
        /// 4 Direct Connect Issuer Generated Response (MasterCard, AmericanExpress), or STIP: issuer unavailable
        /// </summary>
        Issuer_Unavailable = 52,

        /// <summary>
        ///<SPACE> 5 Issuer Generated Response
        /// </summary>
        Issuer_GeneratedResponse = 53,

        /// <summary>
        /// 6 Off line approval, POS device generated
        /// </summary>
        OffLineApproval = 54,

        /// <summary>
        /// 7 Acquirer approval: BASE I unavailable
        /// </summary>
        AcquirerApproval = 55,

        /// <summary>
        /// 8 Acquirer approval of a referral
        /// </summary>
        AcquirerApproval_Referral = 56,

        /// <summary>
        /// 9 Use for non-authorized transactions; such as credit card credits
        /// </summary>
        NonAuthorizedTransaction = 57,

        /// <summary>
        /// D Referral: authorization code manually keyed
        /// </summary>
        Referral = 68,

        /// <summary>
        /// E Off line approval: authorization code manually keyed
        /// </summary>
        OffLineApproval_ManuallyKeyed = 69,

        /// <summary>
        /// F CAFIS Interface Off Line Post-Auth (currently in use by Japan Acquirer Services, JAS)
        /// </summary>
        CAFIS_Interface = 70,

        /// <summary>
        /// G Issuer Approval, Post-Auth
        /// </summary>
        Issuer_Approval = 71,
    }

    public enum AVSResultCode
    {
        /// <summary>
        /// 0 Approved
        /// </summary>
        Approved = 48,

        /// <summary>
        /// A Address Match
        /// </summary>
        AddressMatch = 65,

        /// <summary>
        /// B Address Match
        /// </summary>
        AddressMatch_International = 66,

        /// <summary>
        /// C Serv Unavailable
        /// </summary>
        Serv_Unavailable = 67,

        /// <summary>
        /// D Exact Match international transaction
        /// </summary>
        ExactMatch_International = 68,

        /// <summary>
        /// F Street Address and Postal Code Match. Applies to UK only
        /// </summary>
        ExactMatch_UK = 70,


        /// <summary>
        /// G Ver Unavailable Non US Issuer
        /// </summary>
        Ver_Unavailable_NonUSIssuer = 71,

        /// <summary>
        /// I Ver Unavailable Address information not verified for international transaction
        /// </summary>
        Ver_Unavailable_International = 73,

        /// <summary>
        /// M Street Address match for international transaction
        /// </summary>
        ExactMatch = 77,

        /// <summary>
        /// N No Match
        /// </summary>
        NoMatch = 78,

        /// <summary>
        /// P Zip Match
        /// </summary>
        ZipMatch = 80,

        /// <summary>
        /// R Retry
        /// </summary>
        Retry = 82,

        /// <summary>
        /// S ServUnavailable Service not supported
        /// </summary>
        Serv_Unavailable_ServiceNotSupported = 83,

        /// <summary>
        /// U Ver Unavailable Address unavailable
        /// </summary>
        Ver_Unavilable_AddressUnavailable = 85,

        /// <summary>
        /// W Zip Match - Nine Charechters
        /// </summary>
        ZipMatch_Nine = 87,

        /// <summary>
        /// X Exact match, nine character numeric ZIP
        /// </summary>
        ZIP_ExactMatch_Nine = 88,

        /// <summary>k
        /// Y Exact match, five character numeric ZIP
        /// </summary>
        ZIP_ExactMatch_five = 89,

        /// <summary>
        /// 1 AMEX Cardholder name and ZIP match
        /// </summary>
        AMEX_NameZIP_Match = 49,

        /// <summary>
        /// 2 AMEX Cardholder name, address,and ZIP match
        /// </summary>
        AMEX_NameAddressZIP_Match = 50,

        /// <summary>
        /// 3 AMEX Cardholder name and address match
        /// </summary>
        AMEX_NameAddress_Match = 51,

        /// <summary>
        /// 4 AMEX Cardholder name  match
        /// </summary>
        AMEX_Name_Match = 52,

        /// <summary>
        /// 5 AMEX Cardholder nameincorrect ZIP match
        /// </summary>
        AMEX_NameIncorrect_ZIP_Match = 53,

        /// <summary>
        /// 6 AMEX Cardholder nameincorrect, Address and ZIP match
        /// </summary>
        AMEX_NameIncorrect_AddressZIP_Match = 54,

        /// <summary>
        /// 7 AMEX Cardholder nameincorrect, Address and ZIP match
        /// </summary>
        AMEX_NameIncorrect_Address_Match = 55,

        /// <summary>
        /// 8 Cardholder, all do not match
        /// </summary>
        AMEX_NoMatch = 56,
    }

}

