using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Text;

using PaymentXP.BusinessObjects;
using System.Reflection;

namespace PaymentXP.DataObjects
{
    [Serializable]
    public class MerchantAppOnline
    {
        #region Members
        //private Dictionary<string, string> z_Fields;
        private string z_AgentKey;
        private string z_AgentName;
        private string z_AgentPhone;
        private string z_AgentDBA;
        private string z_AgentPhoneNumber;
        private string z_AgentEmailAddress;
        private string z_UID;
        private string z_SourceApp;
        private string z_ErrorMessage;
        private string z_ContactName;
        private string z_ContactEmail;
        private string z_ContactPhone;

        private bool z_Enabled = false;
        private bool z_AgentKeyValid;
        private bool z_EmailAgent;
        private bool z_EmailMerchant;
        private bool z_IsDirty;

        private int z_TabStop;
        private int z_AgentID;
        private int z_RetrievalID;


        private string z_ReferenceNumber;
        private int z_OwnershipType;
        private string z_StateFiled;
        private string z_BusinessLegalName;
        private string z_BusinessDBAName;
        private string z_BusinessAddress;
        private string z_BusinessCity;
        private string z_BusinessState;
        private string z_BusinessZip;
        private string z_BusinessContact;
        private string z_BusinessEmailAddress;
        private string z_BusinessPhone;
        private string z_BusinessFax;
        private string z_BusinessWebsite;
        private DateTime z_BusinessStartDate;
        private string z_BusinessTaxID;
        private string z_CardHolderDescriptor;
        private string z_BillingAddress;
        private string z_BillingCity;
        private string z_BillingState;
        private string z_BillingZip;
        private string z_CustomerServicePhone;
        private string z_MerchantSells;
        private string z_Owner1FullName;
        private string z_Owner1Title;
        private decimal z_Owner1Percent;
        private DateTime z_Owner1DOB;
        private string z_Owner1DLNumber;
        private string z_Owner1DLState;
        private string z_Owner1SSN;
        private string z_Owner1Address;
        private string z_Owner1City;
        private string z_Owner1State;
        private string z_Owner1Zip;
        private string z_Owner1Phone;
        private string z_Owner2FullName;
        private string z_Owner2Title;
        private decimal z_Owner2Percent;
        private DateTime z_Owner2DOB;
        private string z_Owner2DLNumber;
        private string z_Owner2DLState;
        private string z_Owner2SSN;
        private string z_Owner2Address;
        private string z_Owner2City;
        private string z_Owner2State;
        private string z_Owner2Zip;
        private string z_Owner2Phone;
        private decimal z_TinfoAverageMonthlyVMCVolume;
        private decimal z_TinfoAverageVMCTicket;
        private decimal z_TinfoHighestTicketAmount;
        private decimal z_TinfoStoreFrontSwipedPercent;
        private decimal z_TinfoInterntPercent;
        private decimal z_TinfoMailOrderPercent;
        private decimal z_TinfoTelephoneOrderPercent;
        private string z_BankName;
        private string z_BankContact;
        private string z_BankPhone;
        private string z_RoutingNumber;
        private string z_AccountNumber;
        private decimal z_VisaQualifiedRate;
        private decimal z_VisaQualifiedFee;
        private decimal z_MCQualifiedRate;
        private decimal z_MCQualifiedFee;
        private decimal z_DiscoverQualifiedRate;
        private decimal z_DiscoverQualifiedFee;
        private decimal z_VoiceAuthFee;
        private decimal z_AvsVoiceAuthFee;
        private decimal z_VruAruFee;
        private decimal z_ChargeBackFee;
        private decimal z_ACHBatchFee;
        private decimal z_MonthlyMinimumFee;
        private decimal z_ServiceFee;
        private decimal z_RetrievalRequestFee;
        private decimal z_MerchantClub;
        private decimal z_ApplicationFee;
        private decimal z_WirelessSetupFee;
        private decimal z_WirelessPerTrans;
        private decimal z_WirelessDataMonthlyFee;
        private decimal z_GatewaySetupFee;
        private decimal z_GatewayMonthlyFee;
        private decimal z_GatewayTransFee;
        private decimal z_MidQualifyingRatePercent;
        private decimal z_NonQualifyingRatePercent;
        private decimal z_ErrVisaDiscountRate;
        private decimal z_ErrVisaNonQualRate;
        private decimal z_ERRVisaAuthFee;
        private decimal z_ErrMCDiscountRate;
        private decimal z_ErrMCNonQualRate;
        private decimal z_ERRMCAuthFee;
        private decimal z_ERRDiscoverDiscount;
        private decimal z_ERRDiscoverNonQualFee;
        private decimal z_ERRDiscoverAuthFee;
        private string z_IPAddress;
        private DateTime z_DateCreated;
        private DateTime z_DateUpdated;
        private DateTime z_DateSubmitted;
        private DateTime z_DateSigned;
        private DateTime z_DateExpiration;
        private int EmailCount;
        private DateTime z_DateProgramGuideAgree;
        private DateTime z_DateTermsAndConditionsAgree;
        private DateTime z_CancelledDate;

        private string z_io_ResultCode;
        private string z_io_Reason;
        private long z_io_DeviceID;
        private string z_io_BeginBlackbox;
        private string z_io_EndBlackbox;
        private long z_io_TrackingNumber;
        private string z_io_EndUserIP;
        private int z_mm_countryMatch;
        private string z_mm_countryCode;
        private string z_mm_highRiskCountry;
        private int z_mm_distance;
        private string z_mm_ip_region;
        private string z_mm_ip_city;
        private decimal z_mm_ip_latitude;
        private decimal z_mm_ip_longitude;
        private string z_mm_ip_isp;
        private string z_mm_ip_org;
        private int z_mm_anonymousProxy;
        private decimal z_mm_proxyScore;
        private int z_mm_isTransProxy;
        private int z_mm_freeMail;
        private int z_mm_carderEmail;
        private int z_mm_highRiskUsername;
        private int z_mm_highRiskPassword;
        private int z_mm_binMatch;
        private string z_mm_binCountry;
        private int z_mm_binNameMatch;
        private string z_mm_binName;
        private int z_mm_binPhoneMatch;
        private string z_mm_binPhone;
        private int z_mm_custPhoneInBillingLoc;
        private int z_mm_shipForward;
        private int z_mm_cityPostalMatch;
        private int z_mm_shipCityPostalMatch;
        private decimal z_mm_score;
        private string z_mm_explanation;
        private decimal z_mm_riskScore;
        private string z_mm_maxmindID;
        private string z_mm_response;
        private string z_ErrorLog;
        private decimal z_InterchangePlus;
        private decimal z_InterchangePerItem;
        private string z_PricingType;
        private string z_Owner1FirstName;
        private string z_Owner1LastName;
        private string z_Owner2FirstName;
        private string z_Owner2LastName;
        private string z_ActivationCode;
        private string z_SpecialRequests;
        private string z_MerchantAppTypeUID;
        private bool z_IncludeACH;
        string m_MerchantAppTypeUID;
        bool m_IncludeACH;
        string m_ReturnPoliciesUID;
        decimal m_AchTransFee;
        decimal m_AchReturnFee;
        decimal m_AchOverdraftFee;
        decimal m_AchDiscountFee;
        decimal m_AchMonthlyMinFee;
        decimal m_AchStatementFee;

        private string _LocationTypesUID;
        private string _SquareFootageUID;
        private string _AreaZonesUID;

        private string _IRSReporting;

        #endregion

        #region Public Properties

        public string ReturnPoliciesUID { get { return m_ReturnPoliciesUID; } set { m_ReturnPoliciesUID = value; } }
        public decimal AchTransFee { get { return m_AchTransFee; } set { m_AchTransFee = value; } }
        public decimal AchReturnFee { get { return m_AchReturnFee; } set { m_AchReturnFee = value; } }
        public decimal AchOverdraftFee { get { return m_AchOverdraftFee; } set { m_AchOverdraftFee = value; } }
        public decimal AchDiscountFee { get { return m_AchDiscountFee; } set { m_AchDiscountFee = value; } }
        public decimal AchMonthlyMinFee { get { return m_AchMonthlyMinFee; } set { m_AchMonthlyMinFee = value; } }
        public decimal AchStatementFee { get { return m_AchStatementFee; } set { m_AchStatementFee = value; } }


        public string MerchantAppTypeUID { get { return z_MerchantAppTypeUID; } set { z_MerchantAppTypeUID = value; } }
        public bool IncludeACH { get { return z_IncludeACH; } set { z_IncludeACH = value; } }
        public string SpecialRequests { get { return z_SpecialRequests; } set { z_SpecialRequests = value; } }
        public string ActivationCode { get { return z_ActivationCode; } set { z_ActivationCode = value; } }
        public string AgentPhoneNumber { get { return z_AgentPhoneNumber; } set { z_AgentPhoneNumber = value; } }
        public string ContactName { get { return z_ContactName; } set { z_ContactName = value; } }
        public string ContactEmail { get { return z_ContactEmail; } set { z_ContactEmail = value; } }
        public string ContactPhone { get { return z_ContactPhone; } set { z_ContactPhone = value; } }
        public string AgentName { get { return z_AgentName; } set { z_AgentName = value; } }
        public string AgentPhone { get { return z_AgentPhone; } set { z_AgentPhone = value; } }
        public string ReferenceNumber { get { return z_ReferenceNumber; } set { z_ReferenceNumber = value; } }
        public int OwnershipType { get { return z_OwnershipType; } set { z_OwnershipType = value; } }
        public string StateFiled { get { return z_StateFiled; } set { z_StateFiled = value; } }
        public string BusinessLegalName { get { return z_BusinessLegalName; } set { z_BusinessLegalName = value; } }
        public string BusinessDBAName { get { return z_BusinessDBAName; } set { z_BusinessDBAName = value; } }
        public string BusinessAddress { get { return z_BusinessAddress; } set { z_BusinessAddress = value; } }
        public string BusinessCity { get { return z_BusinessCity; } set { z_BusinessCity = value; } }
        public string BusinessState { get { return z_BusinessState; } set { z_BusinessState = value; } }
        public string BusinessZip { get { return z_BusinessZip; } set { z_BusinessZip = value; } }
        public string BusinessContact { get { return z_BusinessContact; } set { z_BusinessContact = value; } }
        public string BusinessEmailAddress { get { return z_BusinessEmailAddress; } set { z_BusinessEmailAddress = value; } }
        public string BusinessPhone { get { return z_BusinessPhone; } set { z_BusinessPhone = value; } }
        public string BusinessFax { get { return z_BusinessFax; } set { z_BusinessFax = value; } }
        public string BusinessWebsite { get { return z_BusinessWebsite; } set { z_BusinessWebsite = value; } }
        public DateTime BusinessStartDate { get { return z_BusinessStartDate; } set { z_BusinessStartDate = value; } }
        public string BusinessTaxID { get { return z_BusinessTaxID; } set { z_BusinessTaxID = value; } }
        public string CardHolderDescriptor { get { return z_CardHolderDescriptor; } set { z_CardHolderDescriptor = value; } }
        public string BillingAddress { get { return z_BillingAddress; } set { z_BillingAddress = value; } }
        public string BillingCity { get { return z_BillingCity; } set { z_BillingCity = value; } }
        public string BillingState { get { return z_BillingState; } set { z_BillingState = value; } }
        public string BillingZip { get { return z_BillingZip; } set { z_BillingZip = value; } }
        public string CustomerServicePhone { get { return z_CustomerServicePhone; } set { z_CustomerServicePhone = value; } }
        public string MerchantSells { get { return z_MerchantSells; } set { z_MerchantSells = value; } }
        public string Owner1FullName { get { return z_Owner1FullName; } set { z_Owner1FullName = value; } }
        public string Owner1Title { get { return z_Owner1Title; } set { z_Owner1Title = value; } }
        public decimal Owner1Percent { get { return z_Owner1Percent; } set { z_Owner1Percent = value; } }
        public DateTime Owner1DOB { get { return z_Owner1DOB; } set { z_Owner1DOB = value; } }
        public string Owner1DLNumber { get { return z_Owner1DLNumber; } set { z_Owner1DLNumber = value; } }
        public string Owner1DLState { get { return z_Owner1DLState; } set { z_Owner1DLState = value; } }
        public string Owner1SSN { get { return z_Owner1SSN; } set { z_Owner1SSN = value; } }
        public string Owner1Address { get { return z_Owner1Address; } set { z_Owner1Address = value; } }
        public string Owner1City { get { return z_Owner1City; } set { z_Owner1City = value; } }
        public string Owner1State { get { return z_Owner1State; } set { z_Owner1State = value; } }
        public string Owner1Zip { get { return z_Owner1Zip; } set { z_Owner1Zip = value; } }
        public string Owner1Phone { get { return z_Owner1Phone; } set { z_Owner1Phone = value; } }
        public string Owner2FullName { get { return z_Owner2FullName; } set { z_Owner2FullName = value; } }
        public string Owner2Title { get { return z_Owner2Title; } set { z_Owner2Title = value; } }
        public decimal Owner2Percent { get { return z_Owner2Percent; } set { z_Owner2Percent = value; } }
        public DateTime Owner2DOB { get { return z_Owner2DOB; } set { z_Owner2DOB = value; } }
        public string Owner2DLNumber { get { return z_Owner2DLNumber; } set { z_Owner2DLNumber = value; } }
        public string Owner2DLState { get { return z_Owner2DLState; } set { z_Owner2DLState = value; } }
        public string Owner2SSN { get { return z_Owner2SSN; } set { z_Owner2SSN = value; } }
        public string Owner2Address { get { return z_Owner2Address; } set { z_Owner2Address = value; } }
        public string Owner2City { get { return z_Owner2City; } set { z_Owner2City = value; } }
        public string Owner2State { get { return z_Owner2State; } set { z_Owner2State = value; } }
        public string Owner2Zip { get { return z_Owner2Zip; } set { z_Owner2Zip = value; } }
        public string Owner2Phone { get { return z_Owner2Phone; } set { z_Owner2Phone = value; } }
        public decimal TinfoAverageMonthlyVMCVolume { get { return z_TinfoAverageMonthlyVMCVolume; } set { z_TinfoAverageMonthlyVMCVolume = value; } }
        public decimal TinfoAverageVMCTicket { get { return z_TinfoAverageVMCTicket; } set { z_TinfoAverageVMCTicket = value; } }
        public decimal TinfoHighestTicketAmount { get { return z_TinfoHighestTicketAmount; } set { z_TinfoHighestTicketAmount = value; } }
        public decimal TinfoStoreFrontSwipedPercent { get { return z_TinfoStoreFrontSwipedPercent; } set { z_TinfoStoreFrontSwipedPercent = value; } }
        public decimal TinfoInterntPercent { get { return z_TinfoInterntPercent; } set { z_TinfoInterntPercent = value; } }
        public decimal TinfoMailOrderPercent { get { return z_TinfoMailOrderPercent; } set { z_TinfoMailOrderPercent = value; } }
        public decimal TinfoTelephoneOrderPercent { get { return z_TinfoTelephoneOrderPercent; } set { z_TinfoTelephoneOrderPercent = value; } }
        public string BankName { get { return z_BankName; } set { z_BankName = value; } }
        public string BankContact { get { return z_BankContact; } set { z_BankContact = value; } }
        public string BankPhone { get { return z_BankPhone; } set { z_BankPhone = value; } }
        public string RoutingNumber { get { return z_RoutingNumber; } set { z_RoutingNumber = value; } }
        public string AccountNumber { get { return z_AccountNumber; } set { z_AccountNumber = value; } }
        public decimal VisaQualifiedRate { get { return z_VisaQualifiedRate; } set { z_VisaQualifiedRate = value; } }
        public decimal VisaQualifiedFee { get { return z_VisaQualifiedFee; } set { z_VisaQualifiedFee = value; } }
        public decimal MCQualifiedRate { get { return z_MCQualifiedRate; } set { z_MCQualifiedRate = value; } }
        public decimal MCQualifiedFee { get { return z_MCQualifiedFee; } set { z_MCQualifiedFee = value; } }
        public decimal DiscoverQualifiedRate { get { return z_DiscoverQualifiedRate; } set { z_DiscoverQualifiedRate = value; } }
        public decimal DiscoverQualifiedFee { get { return z_DiscoverQualifiedFee; } set { z_DiscoverQualifiedFee = value; } }
        public decimal VoiceAuthFee { get { return z_VoiceAuthFee; } set { z_VoiceAuthFee = value; } }
        public decimal AvsVoiceAuthFee { get { return z_AvsVoiceAuthFee; } set { z_AvsVoiceAuthFee = value; } }
        public decimal VruAruFee { get { return z_VruAruFee; } set { z_VruAruFee = value; } }
        public decimal ChargeBackFee { get { return z_ChargeBackFee; } set { z_ChargeBackFee = value; } }
        public decimal ACHBatchFee { get { return z_ACHBatchFee; } set { z_ACHBatchFee = value; } }
        public decimal MonthlyMinimumFee { get { return z_MonthlyMinimumFee; } set { z_MonthlyMinimumFee = value; } }
        public decimal ServiceFee { get { return z_ServiceFee; } set { z_ServiceFee = value; } }
        public decimal RetrievalRequestFee { get { return z_RetrievalRequestFee; } set { z_RetrievalRequestFee = value; } }
        public decimal MerchantClub { get { return z_MerchantClub; } set { z_MerchantClub = value; } }
        public decimal ApplicationFee { get { return z_ApplicationFee; } set { z_ApplicationFee = value; } }
        public decimal WirelessSetupFee { get { return z_WirelessSetupFee; } set { z_WirelessSetupFee = value; } }
        public decimal WirelessPerTrans { get { return z_WirelessPerTrans; } set { z_WirelessPerTrans = value; } }
        public decimal WirelessDataMonthlyFee { get { return z_WirelessDataMonthlyFee; } set { z_WirelessDataMonthlyFee = value; } }
        public decimal GatewaySetupFee { get { return z_GatewaySetupFee; } set { z_GatewaySetupFee = value; } }
        public decimal GatewayMonthlyFee { get { return z_GatewayMonthlyFee; } set { z_GatewayMonthlyFee = value; } }
        public decimal GatewayTransFee { get { return z_GatewayTransFee; } set { z_GatewayTransFee = value; } }
        public decimal MidQualifyingRatePercent { get { return z_MidQualifyingRatePercent; } set { z_MidQualifyingRatePercent = value; } }
        public decimal NonQualifyingRatePercent { get { return z_NonQualifyingRatePercent; } set { z_NonQualifyingRatePercent = value; } }
        public decimal ErrVisaDiscountRate { get { return z_ErrVisaDiscountRate; } set { z_ErrVisaDiscountRate = value; } }
        public decimal ErrVisaNonQualRate { get { return z_ErrVisaNonQualRate; } set { z_ErrVisaNonQualRate = value; } }
        public decimal ERRVisaAuthFee { get { return z_ERRVisaAuthFee; } set { z_ERRVisaAuthFee = value; } }
        public decimal ErrMCDiscountRate { get { return z_ErrMCDiscountRate; } set { z_ErrMCDiscountRate = value; } }
        public decimal ErrMCNonQualRate { get { return z_ErrMCNonQualRate; } set { z_ErrMCNonQualRate = value; } }
        public decimal ERRMCAuthFee { get { return z_ERRMCAuthFee; } set { z_ERRMCAuthFee = value; } }
        public decimal ERRDiscoverDiscount { get { return z_ERRDiscoverDiscount; } set { z_ERRDiscoverDiscount = value; } }
        public decimal ERRDiscoverNonQualFee { get { return z_ERRDiscoverNonQualFee; } set { z_ERRDiscoverNonQualFee = value; } }
        public decimal ERRDiscoverAuthFee { get { return z_ERRDiscoverAuthFee; } set { z_ERRDiscoverAuthFee = value; } }
        public string IPAddress { get { return z_IPAddress; } set { z_IPAddress = value; } }
        public DateTime DateCreated { get { return z_DateCreated; } set { z_DateCreated = value; } }
        public DateTime DateUpdated { get { return z_DateUpdated; } set { z_DateUpdated = value; } }
        public DateTime DateSubmitted { get { return z_DateSubmitted; } set { z_DateSubmitted = value; } }
        public DateTime DateSigned { get { return z_DateSigned; } set { z_DateSigned = value; } }
        public DateTime DateExpiration { get { return z_DateExpiration; } set { z_DateExpiration = value; } }
        // public int EmailCount { get { return z_EmailCount; } set { z_EmailCount = value; } }
        public DateTime DateProgramGuideAgree { get { return z_DateProgramGuideAgree; } set { z_DateProgramGuideAgree = value; } }
        public DateTime DateTermsAndConditionsAgree { get { return z_DateTermsAndConditionsAgree; } set { z_DateTermsAndConditionsAgree = value; } }
        public DateTime CancelledDate { get { return z_CancelledDate; } set { z_CancelledDate = value; } }
        public string io_ResultCode { get { return z_io_ResultCode; } set { z_io_ResultCode = value; } }
        public string io_Reason { get { return z_io_Reason; } set { z_io_Reason = value; } }
        public long io_DeviceID { get { return z_io_DeviceID; } set { z_io_DeviceID = value; } }
        public string io_BeginBlackbox { get { return z_io_BeginBlackbox; } set { z_io_BeginBlackbox = value; } }
        public string io_EndBlackbox { get { return z_io_EndBlackbox; } set { z_io_EndBlackbox = value; } }
        public long io_TrackingNumber { get { return z_io_TrackingNumber; } set { z_io_TrackingNumber = value; } }
        public string io_EndUserIP { get { return z_io_EndUserIP; } set { z_io_EndUserIP = value; } }
        public int mm_countryMatch { get { return z_mm_countryMatch; } set { z_mm_countryMatch = value; } }
        public string mm_countryCode { get { return z_mm_countryCode; } set { z_mm_countryCode = value; } }
        public string mm_highRiskCountry { get { return z_mm_highRiskCountry; } set { z_mm_highRiskCountry = value; } }
        public int mm_distance { get { return z_mm_distance; } set { z_mm_distance = value; } }
        public string mm_ip_region { get { return z_mm_ip_region; } set { z_mm_ip_region = value; } }
        public string mm_ip_city { get { return z_mm_ip_city; } set { z_mm_ip_city = value; } }
        public decimal mm_ip_latitude { get { return z_mm_ip_latitude; } set { z_mm_ip_latitude = value; } }
        public decimal mm_ip_longitude { get { return z_mm_ip_longitude; } set { z_mm_ip_longitude = value; } }
        public string mm_ip_isp { get { return z_mm_ip_isp; } set { z_mm_ip_isp = value; } }
        public string mm_ip_org { get { return z_mm_ip_org; } set { z_mm_ip_org = value; } }
        public int mm_anonymousProxy { get { return z_mm_anonymousProxy; } set { z_mm_anonymousProxy = value; } }
        public decimal mm_proxyScore { get { return z_mm_proxyScore; } set { z_mm_proxyScore = value; } }
        public int mm_isTransProxy { get { return z_mm_isTransProxy; } set { z_mm_isTransProxy = value; } }
        public int mm_freeMail { get { return z_mm_freeMail; } set { z_mm_freeMail = value; } }
        public int mm_carderEmail { get { return z_mm_carderEmail; } set { z_mm_carderEmail = value; } }
        public int mm_highRiskUsername { get { return z_mm_highRiskUsername; } set { z_mm_highRiskUsername = value; } }
        public int mm_highRiskPassword { get { return z_mm_highRiskPassword; } set { z_mm_highRiskPassword = value; } }
        public int mm_binMatch { get { return z_mm_binMatch; } set { z_mm_binMatch = value; } }
        public string mm_binCountry { get { return z_mm_binCountry; } set { z_mm_binCountry = value; } }
        public int mm_binNameMatch { get { return z_mm_binNameMatch; } set { z_mm_binNameMatch = value; } }
        public string mm_binName { get { return z_mm_binName; } set { z_mm_binName = value; } }
        public int mm_binPhoneMatch { get { return z_mm_binPhoneMatch; } set { z_mm_binPhoneMatch = value; } }
        public string mm_binPhone { get { return z_mm_binPhone; } set { z_mm_binPhone = value; } }
        public int mm_custPhoneInBillingLoc { get { return z_mm_custPhoneInBillingLoc; } set { z_mm_custPhoneInBillingLoc = value; } }
        public int mm_shipForward { get { return z_mm_shipForward; } set { z_mm_shipForward = value; } }
        public int mm_cityPostalMatch { get { return z_mm_cityPostalMatch; } set { z_mm_cityPostalMatch = value; } }
        public int mm_shipCityPostalMatch { get { return z_mm_shipCityPostalMatch; } set { z_mm_shipCityPostalMatch = value; } }
        public decimal mm_score { get { return z_mm_score; } set { z_mm_score = value; } }
        public string mm_explanation { get { return z_mm_explanation; } set { z_mm_explanation = value; } }
        public decimal mm_riskScore { get { return z_mm_riskScore; } set { z_mm_riskScore = value; } }
        public string mm_maxmindID { get { return z_mm_maxmindID; } set { z_mm_maxmindID = value; } }
        public string mm_response { get { return z_mm_response; } set { z_mm_response = value; } }
        public string ErrorLog { get { return z_ErrorLog; } set { z_ErrorLog = value; } }
        public decimal InterchangePlus { get { return z_InterchangePlus; } set { z_InterchangePlus = value; } }
        public decimal InterchangePerItem { get { return z_InterchangePerItem; } set { z_InterchangePerItem = value; } }
        public string PricingType { get { return z_PricingType; } set { z_PricingType = value; } }
        public string Owner1FirstName { get { return z_Owner1FirstName; } set { z_Owner1FirstName = value; } }
        public string Owner1LastName { get { return z_Owner1LastName; } set { z_Owner1LastName = value; } }
        public string Owner2FirstName { get { return z_Owner2FirstName; } set { z_Owner2FirstName = value; } }
        public string Owner2LastName { get { return z_Owner2LastName; } set { z_Owner2LastName = value; } }

        public string LocationTypesUID
        {
            get { return _LocationTypesUID; }
            set { _LocationTypesUID = value; }
        }


        public string SquareFootageUID
        {
            get { return _SquareFootageUID; }
            set { _SquareFootageUID = value; }
        }



        public string AreaZonesUID
        {
            get { return _AreaZonesUID; }
            set { _AreaZonesUID = value; }
        }

        public string IRSReporting
        {
            get { return _IRSReporting; }
            set { _IRSReporting = value; }
        }



        #endregion

        public MerchantAppOnline(string agentKey, string businessContact, string email, string phone, string ActivationCode)
        {
            this.AgentKey = agentKey;
            this.BusinessContact = businessContact;
            this.BusinessEmailAddress = email;
            this.BusinessPhone = phone;
            //this.Fields = new Dictionary<string, string>();
            this.IsDirty = false;
            this.ErrorMessage = string.Empty;

            this.ContactName = this.BusinessContact;
            this.ContactEmail = this.BusinessEmailAddress;
            this.ContactPhone = this.BusinessPhone;
            this.ActivationCode = ActivationCode;

            //this.Fields.Add("BusinessContact", this.ContactName);
            //this.z_Fields.Add("BusinessEmailAddress", this.ContactEmail);
            //this.z_Fields.Add("BusinessPhone", this.ContactPhone);
            //this.z_Fields.Add("AgentKey", agentKey);
            //this.z_Fields.Add("AgentID", this.AgentID.ToString());

            this.SourceApp = "OA";

            // this is the index where the client last left off.
            this.TabStop = 0;

            this.AgentKeyValid = false;
            this.GetAgentFees();
        }

        public MerchantAppOnline(string agentKey, int retrievalID)
        {
            this.AgentKey = agentKey;
            this.RetrievalID = retrievalID;
        }

        public string ErrorMessage
        {
            get { return this.z_ErrorMessage; }
            set { this.z_ErrorMessage = value; }
        }

        //private DataTable GetAgentFees()
        //{
        //    if (string.IsNullOrEmpty(this.z_AgentKey))
        //    {
        //        this.z_AgentKeyValid = false;
        //        this.z_ErrorMessage = "AGENT KEY NOT PROVIDED";
        //        return null;
        //    }

        //    if (!CommonUtility.Util.IsValidGuid(this.z_AgentKey))
        //    {
        //        this.z_AgentKeyValid = false;
        //        this.z_ErrorMessage = "INVALID AGENT KEY";
        //        return null;
        //    }

        //    DataTable dt = new DataTable();

        //    try
        //    {
        //        Hashtable prms = new Hashtable();
        //        prms.Add("@AgentKey", this.z_AgentKey);

        //        SqlDataReader sdr = DataAgent2.GetMerchantAppsOnlineAgentFeesReader(prms);

        //        if (sdr.Read())
        //        {
        //            DataTable schema = sdr.GetSchemaTable();

        //            string dbType = string.Empty;
        //            string dbColName = string.Empty;

        //            for (int i = 0; i < sdr.FieldCount; i++)
        //            {
        //                dbColName = schema.Rows[i][0].ToString();
        //                dbType = schema.Rows[i][23].ToString();

        //                switch (dbType)
        //                {
        //                    case "System.Data.SqlTypes.SqlMoney":
        //                        //this.AddField(dbColName, DataLayer.Field2Dec(sdr[sdr.GetOrdinal(dbColName)]).ToString("C").Replace("$", ""));
        //                        break;

        //                    default:
        //                        //this.AddField(dbColName, sdr.GetValue(sdr.GetOrdinal(dbColName)).ToString());
        //                        //this.AgentEmail = schema.Rows[i]["AgentEmailAddress"].ToString();
        //                        //this.AgentName = this.GetValue("AgentName");
        //                        //this.AgentPhone = this.GetValue("AgentPhone");
        //                        //this.AgentDBA = this.GetValue("AgentDBA");
        //                        //this.AgentPhoneNumber = this.GetValue("AgentPhoneNumber");
        //                        //this.AgentID = DataLayer.Field2Int(this.GetValue("AgentID"));
        //                        //this.Enabled = Convert.ToBoolean(this.GetValue("Enabled"));
        //                        //this.EmailMerchant = Convert.ToBoolean(this.GetValue("EmailMerchant"));
        //                        //this.EmailAgent = Convert.ToBoolean(this.GetValue("EmailAgent"));
        //                        break;
        //                }
        //            }

        //            //this.z_AgentEmail = this.GetValue("AgentEmailAddress");
        //            //this.z_AgentName = this.GetValue("AgentName");
        //            //this.z_AgentPhone = this.GetValue("AgentPhone");
        //            //this.z_AgentDBA = this.GetValue("AgentDBA");
        //            //this.z_AgentPhoneNumber = this.GetValue("AgentPhoneNumber");
        //            //this.z_AgentID = DataLayer.Field2Int(this.GetValue("AgentID"));
        //            //this.z_Enabled = Convert.ToBoolean(this.GetValue("Enabled"));
        //            //this.z_EmailMerchant = Convert.ToBoolean(this.GetValue("EmailMerchant"));
        //            //this.z_EmailAgent = Convert.ToBoolean(this.GetValue("EmailAgent"));
        //            //this.z_AgentKeyValid = true;

        //            this.AgentKeyValid = true;
        //        }
        //        sdr.Close();

        //    }
        //    catch (Exception ex)
        //    {
        //        if (this.AgentKey == "43E8281A-3F8B-4858-96F1-7F4D5A0A3D6A")
        //            this.ErrorMessage = "There was an error in processing your request. Please contact Capo Customer Service at (888)866-0611.";
        //        else
        //            this.ErrorMessage = "There was an error in processing your request. Please contact Meritus Customer Service at (888)866-0611.";
        //        dt = null;
        //    }

        //    return dt;
        //}

        private DataTable GetAgentFees()
        {
            if (string.IsNullOrEmpty(this.AgentKey))
            {
                this.AgentKeyValid = false;
                this.ErrorMessage = "AGENT KEY NOT PROVIDED";
                return null;
            }

            if (!CommonUtility.Util.IsValidGuid(this.AgentKey))
            {
                this.AgentKeyValid = false;
                this.ErrorMessage = "INVALID AGENT KEY";
                return null;
            }

            DataTable dt = new DataTable();

            try
            {
                Hashtable prms = new Hashtable();
                prms.Add("@AgentKey", this.AgentKey);

                dt = DataAgent.GetMerchantAppsOnlineAgentFeesReaderDT(prms);

                string dbType = string.Empty;
                string dbColName = string.Empty;
                Type objType = this.GetType();
                PropertyInfo[] objPropertiesArray = objType.GetProperties();

                foreach (PropertyInfo prop in objPropertiesArray)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        dbColName = dt.Columns[i].ColumnName;
                        dbType = dt.Columns[i].DataType.FullName;


                        if (prop.Name == dbColName)
                        {


                            switch (dbType)
                            {
                                case "System.Data.SqlTypes.SqlMoney":
                                case "System.Decimal":
                                    //this.AddField(dbColName, DataLayer.Field2Dec(sdr[sdr.GetOrdinal(dbColName)]).ToString("C").Replace("$", ""));
                                    prop.SetValue(this, DataLayer.Field2Dec(dt.Rows[0][i].ToString()), null);

                                    break;

                                case "System.Int32":
                                    prop.SetValue(this, DataLayer.Field2Int(dt.Rows[0][i].ToString()), null);

                                    break;

                                case "System.Boolean":
                                    prop.SetValue(this, DataLayer.Field2Bool(dt.Rows[0][i].ToString()), null);

                                    break;

                                default:
                                    //this.AddField(dbColName, sdr.GetValue(sdr.GetOrdinal(dbColName)).ToString());
                                    prop.SetValue(this, dt.Rows[0][i].ToString(), null);

                                    break;
                            }
                        }
                    }
                }

                this.AgentKeyValid = true;
            }
            catch (Exception ex)
            {
                if (this.AgentKey == "43E8281A-3F8B-4858-96F1-7F4D5A0A3D6A")
                    this.ErrorMessage = "There was an error in processing your request. Please contact Capo Customer Service at (888)866-0611.";
                else
                    this.ErrorMessage = "There was an error in processing your request. Please contact Meritus Customer Service at (888)866-0611.";
                dt = null;
            }

            return dt;
        }

        public int TabStop
        {
            get { return this.z_TabStop; }
            set { this.z_TabStop = value; }
        }

        public string AgentKey
        {
            get { return this.z_AgentKey; }
            set { this.z_AgentKey = value; }
        }

        public bool Enabled
        {
            get { return this.z_Enabled; }
            set { this.z_Enabled = value; }
        }

        public bool AgentKeyValid
        {
            get { return this.z_AgentKeyValid; }
            set { this.z_AgentKeyValid = value; }
        }

        public string AgentEmailAddress
        {
            get { return this.z_AgentEmailAddress; }
            set { this.z_AgentEmailAddress = value; }
        }

        //public Dictionary<string, string> Fields
        //{
        //    get { return this.z_Fields; }
        //}

        public string SourceApp
        {
            get { return this.z_SourceApp; }
            set { this.z_SourceApp = value; }
        }

        public bool IsDirty
        {
            get { return this.z_IsDirty; }
            set { this.z_IsDirty = value; }
        }

        public bool EmailAgent
        {
            get { return this.z_EmailAgent; }
            set { this.z_EmailAgent = value; }
        }

        public bool EmailMerchant
        {
            get { return this.z_EmailMerchant; }
            set { this.z_EmailMerchant = value; }
        }

        public string UID
        {
            get { return this.z_UID; }
            set { this.z_UID = value; }
        }

        public int RetrievalID
        {
            get { return this.z_RetrievalID; }
            set { this.z_RetrievalID = value; }
        }

        public int AgentID
        {
            get { return this.z_AgentID; }
            set { this.z_AgentID = value; }

        }

        //public void AddField(string key, string value)
        //{
        //    if (this.z_Fields.ContainsKey(key))
        //        this.z_Fields.Remove(key);

        //    this.z_Fields.Add(key, value);
        //}

        //public string GetValue(string key)
        //{
        //    if (this.z_Fields.ContainsKey(key))
        //        return this.z_Fields[key];

        //    return string.Empty;
        //}

        //public bool RemoveValue(string key)
        //{
        //    if (this.z_Fields.ContainsKey(key))
        //        return this.z_Fields.Remove(key);

        //    return false;
        //}

        //public int FieldCount()
        //{
        //    return this.z_Fields.Count;
        //}

        public bool EmailApp(ArrayList files)
        {
            bool emailed = false;

            string to = "", bcc = "";

            if (this.EmailMerchant)
                to = this.ContactEmail;
            //if (this.EmailAgent)
            //    to +=   ","+this.AgentEmail;

            bcc = "applications@merituspayment.com,";
            if (this.EmailAgent)
                bcc += this.AgentEmailAddress;

            if (to != string.Empty)
            {
                string from = "ClientServices@merituspayment.com";

                string subject = "Meritus Payment Solutions Online Merchant Application - SIGNED";
                string company = string.Empty;

                if (this.AgentID == 1733 || this.AgentID == 1734 || this.AgentID == 1767)
                {
                    company = "Focuspay powered by ";
                    from = "Focuspay@merituspayment.com";
                    subject = company + subject;
                }

                StringBuilder sb = new StringBuilder();

                sb.Append("Dear ");
                sb.Append(this.ContactName);
                sb.Append(",<br /><br />");

                sb.Append("Success! Thank you for considering " + company + "Meritus Payment Solutions for your merchant processing needs.<br /><br />");
                sb.Append("Your Merchant Application has been signed and submitted for processing. Within the next two days your application will be verified and reviewed.");
                sb.Append(" If there are any additional items required, we will reach out to you via phone at ");
                sb.Append(this.ContactPhone);
                sb.Append(" or email at ");
                sb.Append(this.ContactEmail + ".");
                sb.Append(" Please keep your Retrieval Number: ");
                sb.Append(this.RetrievalID);
                sb.Append(" for future reference if you have any questions regarding your application status.<br /><br />");
                sb.Append("If you would like additional assistance, please feel free to contact ");
                //sb.Append(this.AgentDBA);
                sb.Append("us at ");
                sb.Append(this.FormatPhoneNumber(this.AgentPhoneNumber));
                sb.Append(". We are available to answer any questions you may have.<br /><br />");
                sb.Append("Thank you very much,");
                sb.Append("<br /><br /><br /><br />");
                sb.Append(company + "Meritus Payment Solutions");

                //(888)869-0469
                System.Net.Mail.Attachment[] attachments = new System.Net.Mail.Attachment[files.Count];

                for (int i = 0; i < files.Count; i++)
                {
                    attachments[i] = new System.Net.Mail.Attachment(files[i].ToString());
                }




                emailed = CommonUtility.Email.SendEmail(subject, sb.ToString(), sb.ToString(), from, to, "applications@merituspayment.com", bcc, attachments);
            }

            return emailed;
        }

        public bool EmailLink()
        {
            string to = string.Empty, bcc = "";

            if (this.EmailMerchant)
                to = this.ContactEmail;
            //if (this.EmailAgent)
            //    to += "," + this.AgentEmail;

            if (this.EmailAgent)
                bcc = this.AgentEmailAddress;

            if (to != string.Empty)
            {
                string from = "ClientServices@merituspayment.com";
                string company = string.Empty;
                string subject = "Meritus Payment Solutions Online Merchant Application";

                if (this.AgentID == 1733 || this.AgentID == 1734 || this.AgentID == 1767)
                {
                    from = "Focuspay@merituspayment.com";
                    company = "Focuspay powered by ";
                    subject = company + subject;
                }

                StringBuilder sb = new StringBuilder();

                sb.Append("Dear ");
                sb.Append(this.ContactName);
                sb.Append(",<br /><br />");

                sb.Append("Thank you for considering " + company + "Meritus Payment Solutions for your merchant processing needs.<br /><br />");
                sb.Append("If you have already completed your online application with us, please disregard this email.");
                sb.Append(" Otherwise, in the event you were unable to complete the application previously, you may continue where you left off by clicking ");
                sb.Append("<a href='");
                sb.Append(ConfigurationManager.AppSettings.Get("EmailAppPath"));
                sb.Append("key=");
                sb.Append(this.AgentKey);
                sb.Append("&rid=");
                sb.Append(this.RetrievalID);
                sb.Append("' ;title='Online Merchant Application'; target='_blank'>HERE</a>");
                sb.Append(". You can also contact us directly by referring to your Retrieval Number: ");
                sb.Append(this.RetrievalID);
                sb.Append(" for future reference.<br /><br />");
                sb.Append("If you would like additional assistance, please feel free to contact ");
                //sb.Append(this.AgentDBA);
                sb.Append("us at ");
                sb.Append(this.FormatPhoneNumber(this.AgentPhoneNumber));
                sb.Append(". We are also available to answer any questions you may have.<br /><br />");
                sb.Append("Thank you very much,");
                sb.Append("<br /><br /><br /><br />");
                sb.Append(company + "Meritus Payment Solutions");

                return CommonUtility.Email.SendEmail(subject, string.Empty, sb.ToString(), from, to, string.Empty, bcc, new Hashtable());
            }
            return false;
        }

        public bool CapoEmailApp(string filePath)
        {
            bool emailed = false;

            if (System.IO.File.Exists(filePath))
            {

                string to = "", bcc = "";

                if (this.EmailMerchant)
                    to = this.ContactEmail;
                //if (this.EmailAgent)
                //    to +=  "," + this.AgentEmail;

                bcc = "applications@merituspayment.com,";
                if (this.EmailAgent)
                    bcc += this.AgentEmailAddress;

                if (to != string.Empty)
                {
                    string from = "ClientServices@capopayments.com";

                    string subject = "Capo Payments Online Merchant Application - SIGNED";

                    StringBuilder sb = new StringBuilder();

                    sb.Append("Dear ");
                    sb.Append(this.ContactName);
                    sb.Append(",<br /><br />");

                    sb.Append("Thank You for considering Capo Payments for your merchant processing needs.<br /><br />");
                    sb.Append("Your Merchant Application has been signed, submitted and approved.");
                    sb.Append(" Please keep your Retrieval Number: ");
                    sb.Append(this.RetrievalID);
                    sb.Append(" for future reference.<br /><br />");
                    sb.Append("If you have any questions please contact your Sales Agent ");
                    sb.Append(this.AgentName);
                    sb.Append(" at ");
                    sb.Append(this.FormatPhoneNumber(this.AgentPhone));
                    sb.Append(" or Capo Customer Service at (888)866-0611.<br /><br />");
                    sb.Append("Thank you,");
                    sb.Append("<br /><br /><br /><br />");
                    sb.Append("Capo Payments");

                    //(888)869-0469
                    System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(filePath);

                    System.Net.Mail.Attachment[] attachments = new System.Net.Mail.Attachment[1];
                    attachments[0] = attachment;

                    emailed = CommonUtility.Email.SendEmail(subject, sb.ToString(), sb.ToString(), from, to, string.Empty, bcc, attachments);
                }
            }
            return emailed;
        }

        public bool CapoEmailLink()
        {
            string to = "", bcc = "";

            if (this.EmailMerchant)
                to = this.ContactEmail;
            //if (this.EmailAgent)
            //    to += "," + this.AgentEmail;

            if (this.EmailAgent)
                bcc = this.AgentEmailAddress;

            if (to != string.Empty)
            {
                string from = "ClientServices@capopayments.com";

                string subject = "Capo Payments Online Merchant Application";

                StringBuilder sb = new StringBuilder();

                sb.Append("Dear ");
                sb.Append(this.ContactName);
                sb.Append(",<br /><br />");

                sb.Append("Thank you for considering Capo Payments for your merchant processing needs.<br /><br />");
                sb.Append("If you would like to update or complete your merchant application please click ");
                sb.Append("<a href='");
                sb.Append(ConfigurationManager.AppSettings.Get("EmailCapoAppPath"));
                sb.Append("?key=");
                sb.Append(this.AgentKey);
                sb.Append("&rid=");
                sb.Append(this.RetrievalID);
                sb.Append("' ;title='Online Merchant Application' ;target='_blank'>HERE</a>");
                sb.Append(" to continue. Please keep your Retrieval Number: ");
                sb.Append(this.RetrievalID);
                sb.Append(" for future reference.<br /><br />");
                sb.Append("If you have any questions please contact your Sales Agent ");
                sb.Append(this.AgentName);
                sb.Append(" at ");
                sb.Append(this.FormatPhoneNumber(this.AgentPhone));
                sb.Append(" or Capo Customer Service at (888)866-0611.<br /><br />");
                sb.Append("Thank you,");
                sb.Append("<br /><br /><br /><br />");
                sb.Append("Capo Payments");

                return CommonUtility.Email.SendEmail(subject, string.Empty, sb.ToString(), from, to, string.Empty, bcc, new Hashtable());
            }
            return false;
        }

        public static MerchantAppOnline Get(string agentKey, string retrievalID)
        {
            MerchantAppOnline app = null;

            try
            {
                if (string.IsNullOrEmpty(agentKey) || string.IsNullOrEmpty(retrievalID))
                    return null;

                if (!CommonUtility.Util.IsValidGuid(agentKey) || !CommonUtility.Util.IsValidInt32(retrievalID))
                    return null;

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchMerchantAppsOnline";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AgentKey", agentKey));
                cmd.Parameters.Add(new SqlParameter("@RetrievalID", retrievalID));

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    app = new MerchantAppOnline(agentKey, dr["BusinessContact"].ToString(), dr["BusinessEmailAddress"].ToString(), dr["BusinessPhone"].ToString(), dr["ActivationCode"].ToString());
                    app.RetrievalID = Int32.Parse(retrievalID);
                    app.IsDirty = true;  // do not allow insert but allow update

                    // at this point the merchant fees are taken by default using the AgentUID
                    // but since this app was already filled out with existing agent id,
                    app.ActivationCode = dr["ActivationCode"].ToString();
                    app.io_DeviceID = DataLayer.Field2Long(dr["io_DeviceID"]);
                    app.io_TrackingNumber = DataLayer.Field2Long(dr["io_TrackingNumber"]);
                    app.StateFiled = dr["StateFiled"].ToString();
                    app.BusinessState = dr["BusinessState"].ToString();
                    app.Owner1DLState = dr["Owner1DLState"].ToString();
                    app.Owner1State = dr["Owner1State"].ToString();
                    app.Owner2DLState = dr["Owner2DLState"].ToString();
                    app.Owner2State = dr["Owner2State"].ToString();
                    app.PricingType = dr["PricingType"].ToString();
                    app.BusinessStartDate = DataLayer.Field2Date(dr["BusinessStartDate"]);
                    app.Owner1DOB = DataLayer.Field2Date(dr["Owner1DOB"]);
                    app.Owner2DOB = DataLayer.Field2Date(dr["Owner2DOB"]);
                    app.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                    app.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                    app.DateSubmitted = DataLayer.Field2Date(dr["DateSubmitted"]);
                    app.DateSigned = DataLayer.Field2Date(dr["DateSigned"]);
                    app.DateExpiration = DataLayer.Field2Date(dr["DateExpiration"]);
                    app.DateProgramGuideAgree = DataLayer.Field2Date(dr["DateProgramGuideAgree"]);
                    app.DateTermsAndConditionsAgree = DataLayer.Field2Date(dr["DateTermsAndConditionsAgree"]);
                    //app.CancelledDate = DataLayer.Field2Date(dr["CancelledDate"]);
                    //app.ZeusImportDate = DataLayer.Field2Date(dr["ZeusImportDate"]);
                    app.Owner1Percent = DataLayer.Field2Dec(dr["Owner1Percent"]);
                    app.Owner2Percent = DataLayer.Field2Dec(dr["Owner2Percent"]);
                    app.TinfoStoreFrontSwipedPercent = DataLayer.Field2Dec(dr["TinfoStoreFrontSwipedPercent"]);
                    app.TinfoInterntPercent = DataLayer.Field2Dec(dr["TinfoInterntPercent"]);
                    app.TinfoMailOrderPercent = DataLayer.Field2Dec(dr["TinfoMailOrderPercent"]);
                    app.TinfoTelephoneOrderPercent = DataLayer.Field2Dec(dr["TinfoTelephoneOrderPercent"]);
                    app.VisaQualifiedRate = DataLayer.Field2Dec(dr["VisaQualifiedRate"]);
                    app.MCQualifiedRate = DataLayer.Field2Dec(dr["MCQualifiedRate"]);
                    app.DiscoverQualifiedRate = DataLayer.Field2Dec(dr["DiscoverQualifiedRate"]);
                    app.MidQualifyingRatePercent = DataLayer.Field2Dec(dr["MidQualifyingRatePercent"]);
                    app.NonQualifyingRatePercent = DataLayer.Field2Dec(dr["NonQualifyingRatePercent"]);
                    app.ErrVisaDiscountRate = DataLayer.Field2Dec(dr["ErrVisaDiscountRate"]);
                    app.ErrVisaNonQualRate = DataLayer.Field2Dec(dr["ErrVisaNonQualRate"]);
                    app.ErrMCDiscountRate = DataLayer.Field2Dec(dr["ErrMCDiscountRate"]);
                    app.ErrMCNonQualRate = DataLayer.Field2Dec(dr["ErrMCNonQualRate"]);
                    app.ERRDiscoverDiscount = DataLayer.Field2Dec(dr["ERRDiscoverDiscount"]);
                    app.ERRDiscoverNonQualFee = DataLayer.Field2Dec(dr["ERRDiscoverNonQualFee"]);
                    app.mm_ip_latitude = DataLayer.Field2Dec(dr["mm_ip_latitude"]);
                    app.mm_ip_longitude = DataLayer.Field2Dec(dr["mm_ip_longitude"]);
                    app.mm_proxyScore = DataLayer.Field2Dec(dr["mm_proxyScore"]);
                    app.mm_score = DataLayer.Field2Dec(dr["mm_score"]);
                    app.mm_riskScore = DataLayer.Field2Dec(dr["mm_riskScore"]);
                    app.InterchangePlus = DataLayer.Field2Dec(dr["InterchangePlus"]);
                    app.RetrievalID = DataLayer.Field2Int(dr["RetrievalID"]);
                    app.OwnershipType = DataLayer.Field2Int(dr["OwnershipType"]);
                    app.EmailCount = DataLayer.Field2Int(dr["EmailCount"]);
                    app.mm_countryMatch = DataLayer.Field2Int(dr["mm_countryMatch"]);
                    app.mm_distance = DataLayer.Field2Int(dr["mm_distance"]);
                    app.mm_anonymousProxy = DataLayer.Field2Int(dr["mm_anonymousProxy"]);
                    app.mm_isTransProxy = DataLayer.Field2Int(dr["mm_isTransProxy"]);
                    app.mm_freeMail = DataLayer.Field2Int(dr["mm_freeMail"]);
                    app.mm_carderEmail = DataLayer.Field2Int(dr["mm_carderEmail"]);
                    app.mm_highRiskUsername = DataLayer.Field2Int(dr["mm_highRiskUsername"]);
                    app.mm_highRiskPassword = DataLayer.Field2Int(dr["mm_highRiskPassword"]);
                    app.mm_binMatch = DataLayer.Field2Int(dr["mm_binMatch"]);
                    app.mm_binNameMatch = DataLayer.Field2Int(dr["mm_binNameMatch"]);
                    app.mm_binPhoneMatch = DataLayer.Field2Int(dr["mm_binPhoneMatch"]);
                    app.mm_custPhoneInBillingLoc = DataLayer.Field2Int(dr["mm_custPhoneInBillingLoc"]);
                    app.mm_shipForward = DataLayer.Field2Int(dr["mm_shipForward"]);
                    app.mm_cityPostalMatch = DataLayer.Field2Int(dr["mm_cityPostalMatch"]);
                    app.mm_shipCityPostalMatch = DataLayer.Field2Int(dr["mm_shipCityPostalMatch"]);
                    app.TinfoAverageMonthlyVMCVolume = DataLayer.Field2Dec(dr["TinfoAverageMonthlyVMCVolume"]);
                    app.TinfoAverageVMCTicket = DataLayer.Field2Dec(dr["TinfoAverageVMCTicket"]);
                    app.TinfoHighestTicketAmount = DataLayer.Field2Dec(dr["TinfoHighestTicketAmount"]);
                    app.io_ResultCode = dr["io_ResultCode"].ToString();
                    app.mm_countryCode = dr["mm_countryCode"].ToString();
                    app.mm_ip_region = dr["mm_ip_region"].ToString();
                    app.mm_binCountry = dr["mm_binCountry"].ToString();
                    app.SourceApp = dr["SourceApp"].ToString();
                    app.ReferenceNumber = dr["ReferenceNumber"].ToString();
                    app.BusinessLegalName = dr["BusinessLegalName"].ToString();
                    app.BusinessDBAName = dr["BusinessDBAName"].ToString();
                    app.BusinessAddress = dr["BusinessAddress"].ToString();
                    app.BusinessCity = dr["BusinessCity"].ToString();
                    app.BusinessZip = dr["BusinessZip"].ToString();
                    app.BusinessContact = dr["BusinessContact"].ToString();
                    app.BusinessEmailAddress = dr["BusinessEmailAddress"].ToString();
                    app.BusinessPhone = dr["BusinessPhone"].ToString();
                    app.BusinessFax = dr["BusinessFax"].ToString();
                    app.BusinessWebsite = dr["BusinessWebsite"].ToString();
                    app.BusinessTaxID = dr["BusinessTaxID"].ToString();
                    app.CardHolderDescriptor = dr["CardHolderDescriptor"].ToString();
                    app.BillingAddress = dr["BillingAddress"].ToString();
                    app.BillingCity = dr["BillingCity"].ToString();
                    app.BillingState = dr["BillingState"].ToString();
                    app.BillingZip = dr["BillingZip"].ToString();
                    app.CustomerServicePhone = dr["CustomerServicePhone"].ToString();
                    app.MerchantSells = dr["MerchantSells"].ToString();
                    app.Owner1FullName = dr["Owner1FullName"].ToString();
                    app.Owner1Title = dr["Owner1Title"].ToString();
                    app.Owner1DLNumber = dr["Owner1DLNumber"].ToString();
                    app.Owner1SSN = dr["Owner1SSN"].ToString();
                    app.Owner1Address = dr["Owner1Address"].ToString();
                    app.Owner1City = dr["Owner1City"].ToString();
                    app.Owner1Zip = dr["Owner1Zip"].ToString();
                    app.Owner1Phone = dr["Owner1Phone"].ToString();
                    app.Owner2FullName = dr["Owner2FullName"].ToString();
                    app.Owner2Title = dr["Owner2Title"].ToString();
                    app.Owner2DLNumber = dr["Owner2DLNumber"].ToString();
                    app.Owner2SSN = dr["Owner2SSN"].ToString();
                    app.Owner2Address = dr["Owner2Address"].ToString();
                    app.Owner2City = dr["Owner2City"].ToString();
                    app.Owner2Zip = dr["Owner2Zip"].ToString();
                    app.Owner2Phone = dr["Owner2Phone"].ToString();
                    app.BankName = dr["BankName"].ToString();
                    app.BankContact = dr["BankContact"].ToString();
                    app.BankPhone = dr["BankPhone"].ToString();
                    app.RoutingNumber = dr["RoutingNumber"].ToString();
                    app.AccountNumber = dr["AccountNumber"].ToString();
                    app.IPAddress = dr["IPAddress"].ToString();
                    app.io_BeginBlackbox = dr["io_BeginBlackbox"].ToString();
                    app.io_EndBlackbox = dr["io_EndBlackbox"].ToString();
                    app.Owner1FirstName = dr["Owner1FirstName"].ToString();
                    app.Owner1LastName = dr["Owner1LastName"].ToString();
                    app.Owner2FirstName = dr["Owner2FirstName"].ToString();
                    app.Owner2LastName = dr["Owner2LastName"].ToString();
                    app.VisaQualifiedFee = DataLayer.Field2Dec(dr["VisaQualifiedFee"]);
                    app.MCQualifiedFee = DataLayer.Field2Dec(dr["MCQualifiedFee"]);
                    app.DiscoverQualifiedFee = DataLayer.Field2Dec(dr["DiscoverQualifiedFee"]);
                    app.VoiceAuthFee = DataLayer.Field2Dec(dr["VoiceAuthFee"]);
                    app.AvsVoiceAuthFee = DataLayer.Field2Dec(dr["AvsVoiceAuthFee"]);
                    app.VruAruFee = DataLayer.Field2Dec(dr["VruAruFee"]);
                    app.ChargeBackFee = DataLayer.Field2Dec(dr["ChargeBackFee"]);
                    app.ACHBatchFee = DataLayer.Field2Dec(dr["ACHBatchFee"]);
                    app.MonthlyMinimumFee = DataLayer.Field2Dec(dr["MonthlyMinimumFee"]);
                    app.ServiceFee = DataLayer.Field2Dec(dr["ServiceFee"]);
                    app.RetrievalRequestFee = DataLayer.Field2Dec(dr["RetrievalRequestFee"]);
                    app.MerchantClub = DataLayer.Field2Dec(dr["MerchantClub"]);
                    app.ApplicationFee = DataLayer.Field2Dec(dr["ApplicationFee"]);
                    app.WirelessSetupFee = DataLayer.Field2Dec(dr["WirelessSetupFee"]);
                    app.WirelessPerTrans = DataLayer.Field2Dec(dr["WirelessPerTrans"]);
                    app.WirelessDataMonthlyFee = DataLayer.Field2Dec(dr["WirelessDataMonthlyFee"]);
                    app.GatewaySetupFee = DataLayer.Field2Dec(dr["GatewaySetupFee"]);
                    app.GatewayMonthlyFee = DataLayer.Field2Dec(dr["GatewayMonthlyFee"]);
                    app.GatewayTransFee = DataLayer.Field2Dec(dr["GatewayTransFee"]);
                    app.ERRVisaAuthFee = DataLayer.Field2Dec(dr["ERRVisaAuthFee"]);
                    app.ERRMCAuthFee = DataLayer.Field2Dec(dr["ERRMCAuthFee"]);
                    app.ERRDiscoverAuthFee = DataLayer.Field2Dec(dr["ERRDiscoverAuthFee"]);
                    app.InterchangePerItem = DataLayer.Field2Dec(dr["InterchangePerItem"]);
                    app.UID = dr["UID"].ToString();
                    app.AgentKey = dr["AgentKey"].ToString();
                    app.io_Reason = dr["io_Reason"].ToString();
                    app.io_EndUserIP = dr["io_EndUserIP"].ToString();
                    app.mm_highRiskCountry = dr["mm_highRiskCountry"].ToString();
                    app.mm_ip_city = dr["mm_ip_city"].ToString();
                    app.mm_ip_isp = dr["mm_ip_isp"].ToString();
                    app.mm_ip_org = dr["mm_ip_org"].ToString();
                    app.mm_binName = dr["mm_binName"].ToString();
                    app.mm_binPhone = dr["mm_binPhone"].ToString();
                    app.mm_explanation = dr["mm_explanation"].ToString();
                    app.mm_maxmindID = dr["mm_maxmindID"].ToString();
                    app.mm_response = dr["mm_response"].ToString();
                    app.ErrorLog = dr["ErrorLog"].ToString();
                    app.AgentID = Convert.ToInt32(dr["AgentID"]);
                    app.SpecialRequests = dr["SpecialRequests"].ToString();
                    app.MerchantAppTypeUID = dr["MerchantAppTypeUID"].ToString();
                    app.IncludeACH = DataLayer.Field2Bool(dr["IncludeACH"]);
                    app.ReturnPoliciesUID = dr["ReturnPoliciesUID"].ToString();
                    app.AchTransFee = DataLayer.Field2Dec(dr["AchTransFee"]);
                    app.AchReturnFee = DataLayer.Field2Dec(dr["AchReturnFee"]);
                    app.AchOverdraftFee = DataLayer.Field2Dec(dr["AchOverdraftFee"]);
                    app.AchDiscountFee = DataLayer.Field2Dec(dr["AchDiscountFee"]);
                    app.AchMonthlyMinFee = DataLayer.Field2Dec(dr["AchMonthlyMinFee"]);
                    app.AchStatementFee = DataLayer.Field2Dec(dr["AchStatementFee"]);
                    app.LocationTypesUID = dr["LocationTypesUID"].ToString();
                    app.SquareFootageUID = dr["SquareFootageUID"].ToString();
                    app.AreaZonesUID = dr["AreaZonesUID"].ToString();
                    app.IRSReporting = dr["IRSReporting"].ToString();


                    if (dr["TabStop"] != null && !string.IsNullOrEmpty(dr["TabStop"].ToString()))
                    {
                        if (CommonUtility.Util.IsValidInt32(dr["TabStop"].ToString()))
                            app.TabStop = Int32.Parse(dr["TabStop"].ToString());
                    }
                }
            }
            catch
            {
                app = null;
            }
            finally
            {

            }

            return app;
        }

        public int Insert()
        {
            int rowsAffected = 0;

            if (!this.IsDirty && this.AgentKeyValid && this.ErrorMessage.Trim().Length == 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertMerchantAppsOnline";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prm = new SqlParameter("@RetrievalID", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                cmd.Parameters.Add(new SqlParameter("@AgentKey", this.AgentKey));
                cmd.Parameters.Add(new SqlParameter("@SourceApp", this.SourceApp));
                cmd.Parameters.Add(new SqlParameter("@BusinessContact", this.BusinessContact));
                cmd.Parameters.Add(new SqlParameter("@BusinessEmailAddress", this.BusinessEmailAddress));
                cmd.Parameters.Add(new SqlParameter("@ActivationCode", this.ActivationCode));

                string businesPhone = this.BusinessPhone;
                businesPhone = businesPhone.Replace("(", "");
                businesPhone = businesPhone.Replace(")", "");
                businesPhone = businesPhone.Replace("-", "");
                businesPhone = businesPhone.Replace(" ", "");

                cmd.Parameters.Add(new SqlParameter("@BusinessPhone", businesPhone));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rowsAffected > 0)
                {
                    this.UID = cmd.Parameters["@UID"].Value.ToString();
                    this.RetrievalID = Int32.Parse(cmd.Parameters["@RetrievalID"].Value.ToString());
                    this.IsDirty = true;
                }
            }

            return rowsAffected;

        }

        public int Update(MerchantAppOnline app)
        {
            int rowsAffected = -1;
            try
            {

                if (this.IsDirty && this.AgentKeyValid && this.ErrorMessage.Trim().Length == 0)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_UpdateMerchantAppsOnline2";
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add(new SqlParameter("@RetrievalID", this.RetrievalID));
                    //cmd.Parameters.Add(new SqlParameter("@AgentKey", this.AgentKey));                    

                    //foreach (KeyValuePair<string, string> field in this.Fields)
                    //{
                    //    if (field.Key.IndexOf("[del]") == -1)
                    //    {
                    //        if (field.Value.Trim().Length != 0)
                    //            cmd.Parameters.Add(new SqlParameter("@" + field.Key, System.DBNull.Value));
                    //        else
                    //            cmd.Parameters.Add(new SqlParameter("@" + field.Key, field.Value));
                    //    }
                    //}

                    cmd.Parameters.Add(new SqlParameter("@AgentKey", DataLayer.UID2Field(app.AgentKey)));
                    cmd.Parameters.Add(new SqlParameter("@RetrievalID", app.z_RetrievalID.ToString()));
                    cmd.Parameters.Add(new SqlParameter("@BusinessContact", app.BusinessContact));
                    cmd.Parameters.Add(new SqlParameter("@BusinessEmailAddress", app.BusinessEmailAddress));
                    string businesPhone = app.BusinessPhone;
                    businesPhone = businesPhone.Replace("(", "");
                    businesPhone = businesPhone.Replace(")", "");
                    businesPhone = businesPhone.Replace("-", "");
                    businesPhone = businesPhone.Replace(" ", "");
                    cmd.Parameters.Add(new SqlParameter("@BusinessPhone", businesPhone));

                    if (!string.IsNullOrEmpty(app.ReferenceNumber))
                        cmd.Parameters.Add(new SqlParameter("@ReferenceNumber", app.ReferenceNumber));

                    if (!string.IsNullOrEmpty(app.OwnershipType.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@OwnershipType", DataLayer.Int2Field(app.OwnershipType)));

                    if (!string.IsNullOrEmpty(app.StateFiled))
                        cmd.Parameters.Add(new SqlParameter("@StateFiled", app.StateFiled));

                    if (!string.IsNullOrEmpty(app.BusinessLegalName))
                        cmd.Parameters.Add(new SqlParameter("@BusinessLegalName", app.BusinessLegalName));

                    if (!string.IsNullOrEmpty(app.BusinessDBAName))
                        cmd.Parameters.Add(new SqlParameter("@BusinessDBAName", app.BusinessDBAName));

                    if (!string.IsNullOrEmpty(app.BusinessAddress))
                        cmd.Parameters.Add(new SqlParameter("@BusinessAddress", app.BusinessAddress));

                    if (!string.IsNullOrEmpty(app.BusinessCity))
                        cmd.Parameters.Add(new SqlParameter("@BusinessCity", app.BusinessCity));

                    if (!string.IsNullOrEmpty(app.BusinessState))
                        cmd.Parameters.Add(new SqlParameter("@BusinessState", app.BusinessState));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BusinessState", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BusinessZip))
                        cmd.Parameters.Add(new SqlParameter("@BusinessZip", app.BusinessZip));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BusinessZip", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BusinessFax))
                        cmd.Parameters.Add(new SqlParameter("@BusinessFax", app.BusinessFax));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BusinessFax", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BusinessWebsite))
                        cmd.Parameters.Add(new SqlParameter("@BusinessWebsite", app.BusinessWebsite));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BusinessWebsite", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BusinessStartDate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@BusinessStartDate", DataLayer.Date2Field(app.BusinessStartDate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BusinessStartDate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BusinessTaxID))
                        cmd.Parameters.Add(new SqlParameter("@BusinessTaxID", app.BusinessTaxID));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BusinessTaxID", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.CardHolderDescriptor))
                        cmd.Parameters.Add(new SqlParameter("@CardHolderDescriptor", app.CardHolderDescriptor));
                    else
                        cmd.Parameters.Add(new SqlParameter("@CardHolderDescriptor", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BillingAddress))
                        cmd.Parameters.Add(new SqlParameter("@BillingAddress", app.BillingAddress));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BillingAddress", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BillingCity))
                        cmd.Parameters.Add(new SqlParameter("@BillingCity", app.BillingCity));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BillingCity", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BillingState))
                        cmd.Parameters.Add(new SqlParameter("@BillingState", app.BillingState));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BillingState", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BillingZip))
                        cmd.Parameters.Add(new SqlParameter("@BillingZip", app.BillingZip));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BillingZip", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.CustomerServicePhone))
                        cmd.Parameters.Add(new SqlParameter("@CustomerServicePhone", app.CustomerServicePhone));
                    else
                        cmd.Parameters.Add(new SqlParameter("@CustomerServicePhone", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.MerchantSells))
                        cmd.Parameters.Add(new SqlParameter("@MerchantSells", app.MerchantSells));
                    else
                        cmd.Parameters.Add(new SqlParameter("@MerchantSells", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1FullName))
                        cmd.Parameters.Add(new SqlParameter("@Owner1FullName", app.Owner1FullName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1FullName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1FirstName))
                        cmd.Parameters.Add(new SqlParameter("@Owner1FirstName", app.Owner1FirstName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1FirstName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1LastName))
                        cmd.Parameters.Add(new SqlParameter("@Owner1LastName", app.Owner1LastName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1LastName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1Title))
                        cmd.Parameters.Add(new SqlParameter("@Owner1Title", app.Owner1Title));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1Title", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1Percent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@Owner1Percent", DataLayer.Decimal2Field(app.Owner1Percent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1Percent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1DOB.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@Owner1DOB", DataLayer.Date2Field(app.Owner1DOB)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1DOB", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1DLNumber))
                        cmd.Parameters.Add(new SqlParameter("@Owner1DLNumber", app.Owner1DLNumber));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1DLNumber", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1DLState))
                        cmd.Parameters.Add(new SqlParameter("@Owner1DLState", app.Owner1DLState));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1DLState", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1SSN))
                        cmd.Parameters.Add(new SqlParameter("@Owner1SSN", app.Owner1SSN));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1SSN", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1Address))
                        cmd.Parameters.Add(new SqlParameter("@Owner1Address", app.Owner1Address));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1Address", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1City))
                        cmd.Parameters.Add(new SqlParameter("@Owner1City", app.Owner1City));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1City", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1State))
                        cmd.Parameters.Add(new SqlParameter("@Owner1State", app.Owner1State));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1State", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1Zip))
                        cmd.Parameters.Add(new SqlParameter("@Owner1Zip", app.Owner1Zip));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1Zip", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner1Phone))
                        cmd.Parameters.Add(new SqlParameter("@Owner1Phone", app.Owner1Phone));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner1Phone", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2FullName))
                        cmd.Parameters.Add(new SqlParameter("@Owner2FullName", app.Owner2FullName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2FullName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2FirstName))
                        cmd.Parameters.Add(new SqlParameter("@Owner2FirstName", app.Owner2FirstName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2FirstName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2LastName))
                        cmd.Parameters.Add(new SqlParameter("@Owner2LastName", app.Owner2LastName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2LastName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2Title))
                        cmd.Parameters.Add(new SqlParameter("@Owner2Title", app.Owner2Title));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2Title", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2Percent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@Owner2Percent", DataLayer.Decimal2Field(app.Owner2Percent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2Percent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2DOB.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@Owner2DOB", DataLayer.Date2Field(app.Owner2DOB)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2DOB", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2DLNumber))
                        cmd.Parameters.Add(new SqlParameter("@Owner2DLNumber", app.Owner2DLNumber));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2DLNumber", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2DLState))
                        cmd.Parameters.Add(new SqlParameter("@Owner2DLState", app.Owner2DLState));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2DLState", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2SSN))
                        cmd.Parameters.Add(new SqlParameter("@Owner2SSN", app.Owner2SSN));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2SSN", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2Address))
                        cmd.Parameters.Add(new SqlParameter("@Owner2Address", app.Owner2Address));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2Address", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2City))
                        cmd.Parameters.Add(new SqlParameter("@Owner2City", app.Owner2City));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2City", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2State))
                        cmd.Parameters.Add(new SqlParameter("@Owner2State", app.Owner2State));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2State", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2Zip))
                        cmd.Parameters.Add(new SqlParameter("@Owner2Zip", app.Owner2Zip));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2Zip", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Owner2Phone))
                        cmd.Parameters.Add(new SqlParameter("@Owner2Phone", app.Owner2Phone));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Owner2Phone", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoAverageMonthlyVMCVolume.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoAverageMonthlyVMCVolume", DataLayer.Decimal2Field(app.TinfoAverageMonthlyVMCVolume)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoAverageMonthlyVMCVolume", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoAverageVMCTicket.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoAverageVMCTicket", DataLayer.Decimal2Field(app.TinfoAverageVMCTicket)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoAverageVMCTicket", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoHighestTicketAmount.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoHighestTicketAmount", DataLayer.Decimal2Field(app.TinfoHighestTicketAmount)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoHighestTicketAmount", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoStoreFrontSwipedPercent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoStoreFrontSwipedPercent", DataLayer.Decimal2Field(app.TinfoStoreFrontSwipedPercent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoStoreFrontSwipedPercent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoInterntPercent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoInterntPercent", DataLayer.Decimal2Field(app.TinfoInterntPercent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoInterntPercent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoMailOrderPercent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoMailOrderPercent", DataLayer.Decimal2Field(app.TinfoMailOrderPercent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoMailOrderPercent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TinfoTelephoneOrderPercent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TinfoTelephoneOrderPercent", DataLayer.Decimal2Field(app.TinfoTelephoneOrderPercent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TinfoTelephoneOrderPercent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BankName))
                        cmd.Parameters.Add(new SqlParameter("@BankName", app.BankName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BankName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BankContact))
                        cmd.Parameters.Add(new SqlParameter("@BankContact", app.BankContact));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BankContact", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.BankPhone))
                        cmd.Parameters.Add(new SqlParameter("@BankPhone", app.BankPhone));
                    else
                        cmd.Parameters.Add(new SqlParameter("@BankPhone", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.RoutingNumber))
                        cmd.Parameters.Add(new SqlParameter("@RoutingNumber", app.RoutingNumber));
                    else
                        cmd.Parameters.Add(new SqlParameter("@RoutingNumber", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.AccountNumber))
                        cmd.Parameters.Add(new SqlParameter("@AccountNumber", app.AccountNumber));
                    else
                        cmd.Parameters.Add(new SqlParameter("@AccountNumber", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.VisaQualifiedRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@VisaQualifiedRate", DataLayer.Decimal2Field(app.VisaQualifiedRate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@VisaQualifiedRate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.VisaQualifiedFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@VisaQualifiedFee", DataLayer.Decimal2Field(app.VisaQualifiedFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@VisaQualifiedFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.MCQualifiedRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@MCQualifiedRate", DataLayer.Decimal2Field(app.MCQualifiedRate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@MCQualifiedRate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.MCQualifiedFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@MCQualifiedFee", DataLayer.Decimal2Field(app.MCQualifiedFee)));

                    if (!string.IsNullOrEmpty(app.DiscoverQualifiedRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@DiscoverQualifiedRate", DataLayer.Decimal2Field(app.DiscoverQualifiedRate)));

                    if (!string.IsNullOrEmpty(app.DiscoverQualifiedFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@DiscoverQualifiedFee", DataLayer.Decimal2Field(app.DiscoverQualifiedFee)));

                    if (!string.IsNullOrEmpty(app.VoiceAuthFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@VoiceAuthFee", DataLayer.Decimal2Field(app.VoiceAuthFee)));

                    if (!string.IsNullOrEmpty(app.AvsVoiceAuthFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AVSVoiceAuthFee", DataLayer.Decimal2Field(app.AvsVoiceAuthFee)));

                    if (!string.IsNullOrEmpty(app.VruAruFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@VruAruFee", DataLayer.Decimal2Field(app.VruAruFee)));

                    if (!string.IsNullOrEmpty(app.ChargeBackFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ChargeBackFee", DataLayer.Decimal2Field(app.ChargeBackFee)));

                    if (!string.IsNullOrEmpty(app.ACHBatchFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ACHBatchFee", DataLayer.Decimal2Field(app.ACHBatchFee)));

                    if (!string.IsNullOrEmpty(app.MonthlyMinimumFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@MonthlyMinimumFee", DataLayer.Decimal2Field(app.MonthlyMinimumFee)));

                    if (!string.IsNullOrEmpty(app.ServiceFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ServiceFee", DataLayer.Decimal2Field(app.ServiceFee)));

                    if (!string.IsNullOrEmpty(app.RetrievalRequestFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@RetrievalRequestFee", DataLayer.Decimal2Field(app.RetrievalRequestFee)));

                    if (!string.IsNullOrEmpty(app.MerchantClub.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@MerchantClub", DataLayer.Decimal2Field(app.MerchantClub)));

                    if (!string.IsNullOrEmpty(app.ApplicationFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ApplicationFee", DataLayer.Decimal2Field(app.ApplicationFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ApplicationFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.WirelessSetupFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@WirelessSetupFee", DataLayer.Decimal2Field(app.WirelessSetupFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@WirelessSetupFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.WirelessPerTrans.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@WirelessPerTrans", DataLayer.Decimal2Field(app.WirelessPerTrans)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@WirelessPerTrans", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.WirelessDataMonthlyFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@WirelessDataMonthlyFee", DataLayer.Decimal2Field(app.WirelessDataMonthlyFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@WirelessDataMonthlyFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.GatewaySetupFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@GatewaySetupFee", DataLayer.Decimal2Field(app.GatewaySetupFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@GatewaySetupFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.GatewayMonthlyFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@GatewayMonthlyFee", DataLayer.Decimal2Field(app.GatewayMonthlyFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@GatewayMonthlyFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.GatewayTransFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@GatewayTransFee", DataLayer.Decimal2Field(app.GatewayTransFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@GatewayTransFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.MidQualifyingRatePercent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@MidQualifyingRatePercent", DataLayer.Decimal2Field(app.MidQualifyingRatePercent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@MidQualifyingRatePercent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.NonQualifyingRatePercent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@NonQualifyingRatePercent", DataLayer.Decimal2Field(app.NonQualifyingRatePercent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@NonQualifyingRatePercent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ErrVisaDiscountRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ErrVisaDiscountRate", DataLayer.Decimal2Field(app.ErrVisaDiscountRate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ErrVisaDiscountRate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ErrVisaNonQualRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ErrVisaNonQualRate", DataLayer.Decimal2Field(app.ErrVisaNonQualRate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ErrVisaNonQualRate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ERRVisaAuthFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ERRVisaAuthFee", DataLayer.Decimal2Field(app.ERRVisaAuthFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ERRVisaAuthFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ErrMCDiscountRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ErrMCDiscountRate", DataLayer.Decimal2Field(app.ErrMCDiscountRate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ErrMCDiscountRate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ErrMCNonQualRate.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ErrMCNonQualRate", DataLayer.Decimal2Field(app.ErrMCNonQualRate)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ErrMCNonQualRate", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ERRMCAuthFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ERRMCAuthFee", DataLayer.Decimal2Field(app.ERRMCAuthFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ERRMCAuthFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ERRDiscoverDiscount.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ERRDiscoverDiscount", DataLayer.Decimal2Field(app.ERRDiscoverDiscount)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ERRDiscoverDiscount", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ERRDiscoverNonQualFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ERRDiscoverNonQualFee", DataLayer.Decimal2Field(app.ERRDiscoverNonQualFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ERRDiscoverNonQualFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.ERRDiscoverAuthFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@ERRDiscoverAuthFee", DataLayer.Decimal2Field(app.ERRDiscoverAuthFee)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@ERRDiscoverAuthFee", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.IPAddress))
                        cmd.Parameters.Add(new SqlParameter("@IPAddress", app.IPAddress));
                    else
                        cmd.Parameters.Add(new SqlParameter("@IPAddress", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.DateSubmitted.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@DateSubmitted", DataLayer.Date2Field(app.DateSubmitted)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@DateSubmitted", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.DateSigned.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@DateSigned", DataLayer.Date2Field(app.DateSigned)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@DateSigned", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.DateProgramGuideAgree.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@DateProgramGuideAgree", DataLayer.Date2Field(app.DateProgramGuideAgree)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@DateProgramGuideAgree", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.DateTermsAndConditionsAgree.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@DateTermsAndConditionsAgree", DataLayer.Date2Field(app.DateTermsAndConditionsAgree)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@DateTermsAndConditionsAgree", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.EmailCount.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@EmailCount", app.EmailCount));
                    else
                        cmd.Parameters.Add(new SqlParameter("@EmailCount", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.AgentEmailAddress))
                        cmd.Parameters.Add(new SqlParameter("@AgentEmailAddress", app.AgentEmailAddress));
                    else
                        cmd.Parameters.Add(new SqlParameter("@AgentEmailAddress", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.AgentName))
                        cmd.Parameters.Add(new SqlParameter("@AgentName", app.AgentName));
                    else
                        cmd.Parameters.Add(new SqlParameter("@AgentName", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.AgentPhone))
                        cmd.Parameters.Add(new SqlParameter("@AgentPhone", app.AgentPhone));
                    else
                        cmd.Parameters.Add(new SqlParameter("@AgentPhone", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.TabStop.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@TabStop", DataLayer.Int2Field(app.TabStop)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@TabStop", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.Enabled.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@Enabled", DataLayer.Bool2Field(app.Enabled)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@Enabled", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.EmailAgent.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@EmailAgent", DataLayer.Bool2Field(app.EmailAgent)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@EmailAgent", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.EmailMerchant.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@EmailMerchant", DataLayer.Bool2Field(app.EmailMerchant)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@EmailMerchant", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.AgentID.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AgentID", DataLayer.Int2Field(app.AgentID)));

                    if (!string.IsNullOrEmpty(app.io_ResultCode))
                        cmd.Parameters.Add(new SqlParameter("@io_ResultCode", app.io_ResultCode));

                    if (!string.IsNullOrEmpty(app.io_Reason))
                        cmd.Parameters.Add(new SqlParameter("@io_Reason", app.io_Reason));

                    if (!string.IsNullOrEmpty(app.io_DeviceID.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@io_DeviceID", app.io_DeviceID));

                    if (!string.IsNullOrEmpty(app.io_BeginBlackbox))
                        cmd.Parameters.Add(new SqlParameter("@io_BeginBlackbox", app.io_BeginBlackbox));

                    if (!string.IsNullOrEmpty(app.io_EndBlackbox))
                        cmd.Parameters.Add(new SqlParameter("@io_EndBlackbox", app.io_EndBlackbox));

                    if (!string.IsNullOrEmpty(app.io_TrackingNumber.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@io_TrackingNumber", app.io_TrackingNumber));

                    if (!string.IsNullOrEmpty(app.io_EndUserIP))
                        cmd.Parameters.Add(new SqlParameter("@io_EndUserIP", app.io_EndUserIP));

                    if (!string.IsNullOrEmpty(app.mm_countryMatch.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_countryMatch", DataLayer.Int2Field(app.mm_countryMatch)));

                    if (!string.IsNullOrEmpty(app.mm_countryCode))
                        cmd.Parameters.Add(new SqlParameter("@mm_countryCode", app.mm_countryCode));

                    if (!string.IsNullOrEmpty(app.mm_highRiskCountry))
                        cmd.Parameters.Add(new SqlParameter("@mm_highRiskCountry", app.mm_highRiskCountry));

                    if (!string.IsNullOrEmpty(app.mm_distance.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_distance", DataLayer.Int2Field(app.mm_distance)));

                    if (!string.IsNullOrEmpty(app.mm_ip_region))
                        cmd.Parameters.Add(new SqlParameter("@mm_ip_region", app.mm_ip_region));

                    if (!string.IsNullOrEmpty(app.mm_ip_city))
                        cmd.Parameters.Add(new SqlParameter("@mm_ip_city", app.mm_ip_city));

                    if (!string.IsNullOrEmpty(app.mm_ip_latitude.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_ip_latitude", DataLayer.Decimal2Field(app.mm_ip_latitude)));

                    if (!string.IsNullOrEmpty(app.mm_ip_longitude.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_ip_longitude", DataLayer.Decimal2Field(app.mm_ip_longitude)));

                    if (!string.IsNullOrEmpty(app.mm_ip_isp))
                        cmd.Parameters.Add(new SqlParameter("@mm_ip_isp", app.mm_ip_isp));

                    if (!string.IsNullOrEmpty(app.mm_ip_org))
                        cmd.Parameters.Add(new SqlParameter("@mm_ip_org", app.mm_ip_org));

                    if (!string.IsNullOrEmpty(app.mm_anonymousProxy.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_anonymousProxy", DataLayer.Int2Field(app.mm_anonymousProxy)));

                    if (!string.IsNullOrEmpty(app.mm_proxyScore.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_proxyScore", DataLayer.Decimal2Field(app.mm_proxyScore)));

                    if (!string.IsNullOrEmpty(app.mm_isTransProxy.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_isTransProxy", DataLayer.Int2Field(app.mm_isTransProxy)));

                    if (!string.IsNullOrEmpty(app.mm_freeMail.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_freeMail", DataLayer.Int2Field(app.mm_freeMail)));

                    if (!string.IsNullOrEmpty(app.mm_carderEmail.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_carderEmail", DataLayer.Int2Field(app.mm_carderEmail)));

                    if (!string.IsNullOrEmpty(app.mm_highRiskUsername.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_highRiskUsername", DataLayer.Int2Field(app.mm_highRiskUsername)));

                    if (!string.IsNullOrEmpty(app.mm_highRiskPassword.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_highRiskPassword", DataLayer.Int2Field(app.mm_highRiskPassword)));

                    if (!string.IsNullOrEmpty(app.mm_binMatch.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_binMatch", DataLayer.Int2Field(app.mm_binMatch)));
                    else
                        cmd.Parameters.Add(new SqlParameter("@mm_binMatch", DBNull.Value));

                    if (!string.IsNullOrEmpty(app.mm_binCountry))
                        cmd.Parameters.Add(new SqlParameter("@mm_binCountry", app.mm_binCountry));

                    if (!string.IsNullOrEmpty(app.mm_binNameMatch.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_binNameMatch", DataLayer.Int2Field(app.mm_binNameMatch)));

                    if (!string.IsNullOrEmpty(app.mm_binName))
                        cmd.Parameters.Add(new SqlParameter("@mm_binName", app.mm_binName));

                    if (!string.IsNullOrEmpty(app.mm_binPhoneMatch.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_binPhoneMatch", DataLayer.Int2Field(app.mm_binPhoneMatch)));

                    if (!string.IsNullOrEmpty(app.mm_binPhone))
                        cmd.Parameters.Add(new SqlParameter("@mm_binPhone", app.mm_binPhone));

                    if (!string.IsNullOrEmpty(app.mm_custPhoneInBillingLoc.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_custPhoneInBillingLoc", DataLayer.Int2Field(app.mm_custPhoneInBillingLoc)));

                    if (!string.IsNullOrEmpty(app.mm_shipForward.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_shipForward", DataLayer.Int2Field(app.mm_shipForward)));

                    if (!string.IsNullOrEmpty(app.mm_cityPostalMatch.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_cityPostalMatch", DataLayer.Int2Field(app.mm_cityPostalMatch)));

                    if (!string.IsNullOrEmpty(app.mm_shipCityPostalMatch.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_shipCityPostalMatch", DataLayer.Int2Field(app.mm_shipCityPostalMatch)));

                    if (!string.IsNullOrEmpty(app.mm_score.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_score", DataLayer.Decimal2Field(app.mm_score)));

                    if (!string.IsNullOrEmpty(app.mm_explanation))
                        cmd.Parameters.Add(new SqlParameter("@mm_explanation", app.mm_explanation));

                    if (!string.IsNullOrEmpty(app.mm_riskScore.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@mm_riskScore", DataLayer.Decimal2Field(app.mm_riskScore)));

                    if (!string.IsNullOrEmpty(app.mm_maxmindID))
                        cmd.Parameters.Add(new SqlParameter("@mm_maxmindID", app.mm_maxmindID));

                    if (!string.IsNullOrEmpty(app.mm_response))
                        cmd.Parameters.Add(new SqlParameter("@mm_response", app.mm_response));

                    if (!string.IsNullOrEmpty(app.ErrorLog))
                        cmd.Parameters.Add(new SqlParameter("@ErrorLog", app.ErrorLog));

                    if (!string.IsNullOrEmpty(app.InterchangePlus.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@InterchangePlus", DataLayer.Decimal2Field(app.InterchangePlus)));

                    if (!string.IsNullOrEmpty(app.InterchangePerItem.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@InterchangePerItem", DataLayer.Decimal2Field(app.InterchangePerItem)));

                    if (!string.IsNullOrEmpty(app.PricingType))
                        cmd.Parameters.Add(new SqlParameter("@PricingType", app.PricingType));

                    if (!string.IsNullOrEmpty(app.ActivationCode))
                        cmd.Parameters.Add(new SqlParameter("@ActivationCode", app.ActivationCode));



                    if (!string.IsNullOrEmpty(app.MerchantAppTypeUID))
                        cmd.Parameters.Add(new SqlParameter("@MerchantAppTypeUID", app.MerchantAppTypeUID));

                    if (app.IncludeACH != null && app.IncludeACH)
                        cmd.Parameters.Add(new SqlParameter("@IncludeACH", app.IncludeACH));

                    if (!string.IsNullOrEmpty(app.ReturnPoliciesUID))
                        cmd.Parameters.Add(new SqlParameter("@ReturnPoliciesUID", app.ReturnPoliciesUID));

                    if (!string.IsNullOrEmpty(app.AchDiscountFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AchDiscountFee", app.AchDiscountFee));

                    if (!string.IsNullOrEmpty(app.AchMonthlyMinFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AchMonthlyMinFee", app.AchMonthlyMinFee));

                    if (!string.IsNullOrEmpty(app.AchOverdraftFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AchOverdraftFee", app.AchOverdraftFee));

                    if (!string.IsNullOrEmpty(app.AchReturnFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AchReturnFee", app.AchReturnFee));

                    if (!string.IsNullOrEmpty(app.AchStatementFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AchStatementFee", app.AchStatementFee));

                    if (!string.IsNullOrEmpty(app.AchTransFee.ToString()))
                        cmd.Parameters.Add(new SqlParameter("@AchTransFee", app.AchTransFee));



                    if (!string.IsNullOrEmpty(app.LocationTypesUID))
                        cmd.Parameters.Add(new SqlParameter("@LocationTypesUID", app.LocationTypesUID));

                    if (!string.IsNullOrEmpty(app.SquareFootageUID))
                        cmd.Parameters.Add(new SqlParameter("@SquareFootageUID", app.SquareFootageUID));

                    if (!string.IsNullOrEmpty(app.AreaZonesUID))
                        cmd.Parameters.Add(new SqlParameter("@AreaZonesUID", app.AreaZonesUID));

                    if (!string.IsNullOrEmpty(app.IRSReporting))
                        cmd.Parameters.Add(new SqlParameter("@IRSReporting", app.IRSReporting));

                    rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                    this.IsDirty = true;
                }

                return 0;
            }
            catch (Exception ex)
            {
                rowsAffected = -1;
                CommonUtility.Email.SendEmail("ApplicationXP Error", ex.StackTrace, "admin@merituspayment.com", "developers@merituspayment.com");

            }
            finally
            {

            }

            return rowsAffected;
        }

        private string CleanUpString(string value)
        {
            value = value.Replace("/", "");
            value = value.Replace("-", "");
            //value = value.Replace("(", "");
            //value = value.Replace(")", "");

            return value;
        }

        private string FormatPhoneNumber(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                value = value.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");

                if (value.Length == 10)
                {
                    // (888)123-4567
                    value = value.Insert(0, "(");
                    value = value.Insert(4, ")");
                    value = value.Insert(8, "-");
                }
            }
            else
            {
                value = string.Empty;
            }

            return value;
        }

        public static DataSet GetValues(string agentKey, string retrievalID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppsOnline";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentKey", agentKey));
            cmd.Parameters.Add(new SqlParameter("@RetrievalID", retrievalID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static int GetAgentID(string agentkey)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentKey", agentkey));

            return DataLayer.Field2Int(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
        }

    }
}
