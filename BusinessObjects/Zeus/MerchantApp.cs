using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System.Linq;
using PaymentXP.BusinessObjects.Zeus;

namespace PaymentXP.BusinessObjects
{
    //We are using the MerchantBrand enum for Agent Branding as well, to avoid duplicate enum.
    //Branding was initially created for Merchants and later applied to Agents as well.
    //10/20/2015 - On the front end Meritus is 3rd Party and Optimal is Netbanx (US 8884)
    public enum MerchantBrand
    {
        None = 3,
        Meritus = 1,
        Optimal = 2
    }

    public enum MCPIndicator
    {
        None = 0,
        Settlement = 1,
        Processing = 2,
    }

    public class MerchantApp : System.Attribute, ICloneable
    {
        #region Implementing ICloneable

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public MerchantApp Clone()
        {
            return (MerchantApp)this.MemberwiseClone();
        }

        public MerchantApp MerchantAppClone = null;

        public void CloneMerchantApp()
        {
            this.MerchantAppClone = (MerchantApp)this.MemberwiseClone();
        }

        #endregion

        #region Properties

        public decimal CheckCardMCPercent
        {
            get;
            set;
        }

        public decimal CheckCardDiscPercent
        {
            get;
            set;
        }

        public LevelDataFields LevelDataSettings
        {
            get;
            set;
        }

        public string FuelManMID
        {
            get;
            set;
        }

        public string GiftCardMID
        {
            get;
            set;
        }

        public string DeploymentNotes
        {
            get;
            set;
        }

        public string AgentTypeUID
        {
            set;
            get;
        }




        // 1. MERCHANT INFORMATION VARIABLES
        int m_AchID = 0; int m_AgentID = 0;
        string m_DSCFeeAcctUID = string.Empty;
        string m_AssignToUID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_MerchantKey = string.Empty;
        string m_ID = string.Empty;
        string m_LeadsUID = string.Empty;
        string m_StatusUID = string.Empty;
        string m_StatusName = string.Empty;
        string m_ReportStatusGroup = string.Empty;
        string m_MerchantAppTypeUID = string.Empty;
        string m_AgentUID = string.Empty;
        string m_AgentDBA = string.Empty;
        string m_AgentFirstLastName = string.Empty;
        string m_AgentPhone = string.Empty;
        string m_PrivateLabelUID = string.Empty;
        string m_GatewayModeUID = string.Empty;
        string m_Descriptor = string.Empty;
        string m_AltDescriptor = string.Empty;
        string m_Source = string.Empty;
        string m_Referral = string.Empty;
        string m_ETFAssessed = string.Empty;
        string m_RiskCategoryUID = string.Empty;
        string m_BusinessLegalName = string.Empty;
        string m_BusinessDBAName = string.Empty;
        string m_BusinessAddress = string.Empty;
        string m_BusinessAddressLine2 = string.Empty;
        string m_BusinessCity = string.Empty;
        string m_BusinessCounty = string.Empty;
        string m_BusinessCountry = string.Empty;
        string m_BusinessState = string.Empty;
        string m_BusinessProvince { get; set; }
        string m_BusinessZip = string.Empty;
        string m_BusinessMailingAddress = string.Empty;
        string m_BusinessMailingAddressLine2 = string.Empty;
        string m_BusinessMailingCity = string.Empty;
        string m_BusinessMailingCounty = string.Empty;
        string m_BusinessMailingCountry = string.Empty;
        string m_BusinessMailingState = string.Empty;
        string m_BusinessMailingZip = string.Empty;
        string m_BusinessMailingProvince { get; set; }
        string m_BusinessPhone = string.Empty;
        string m_BusinessDBAPhone = string.Empty;
        //Added for phone Country Code and Extention 
        private string m_BusinessDBAPhoneCountryCode = string.Empty;
        private string m_BusinessDBAPhoneExt = string.Empty;
        private string m_CustomerServicePhone = string.Empty;
        private string m_CustomerServicePhoneCallingCode = string.Empty;
        private string m_CustomerServicePhoneExt = string.Empty;
        private string m_CustomerServiceEmail = string.Empty;
        string m_BusinessFax = string.Empty;
        private string m_BusinessFaxCountryCode = string.Empty;
        private string m_BusinessFaxExt = string.Empty;
        string m_BusinessContact = string.Empty;
        string m_BusinessContactTitle = string.Empty;
        string m_BusinessTaxID = string.Empty;
        string m_BusinessLicense = string.Empty;
        string m_BusinessStateFiled = string.Empty;
        string m_BusinessWebsite = string.Empty;
        string m_BusinessEmailAddress = string.Empty;
        string m_BusinessAccessLevel = string.Empty;
        string m_BusinessType = string.Empty;
        string m_ReasonChangesUID = string.Empty;
        string m_SicCode = string.Empty;
        string m_SicCodeDesc = string.Empty;
        string m_UWNotes = string.Empty;
        string m_Notes = string.Empty;
        string m_AgentMemo = string.Empty;
        string m_HostUserName = string.Empty;
        string m_HostPassword = string.Empty;
        bool m_GatewayAllowCC = false;
        bool m_GatewayAllowACH = false;
        bool m_GatewayAllowC21 = false;
        bool m_GatewayAllowPayPal = false;
        bool m_PlacedOnMATCH = false;
        bool m_UWOverride = false;
        bool m_HighRisk = false;
        bool m_PeformVelocityCheck = false;
        DateTime m_BusinessStartDate;
        //bool m_ChangeOfOwnership = false;
        //bool m_Reprogram = false;
        //bool m_FreeTerminal = false;
        //bool m_IsDSC = false;
        //Code added by Koshlendra for PXP-12932 start
        string m_VisaSicCode = string.Empty;
        string m_VisaSicCodeDesc = string.Empty;
        //Code added by Koshlendra for PXP-12932 End

        // 2. ADDITIONAL BUSINESS AND SITE INSPECTION INFORMATION
        string m_BusinessStructureUID = string.Empty;
        string m_MerchantSells = string.Empty;
        string m_ReturnPoliciesUID = string.Empty;
        string m_AuthPlatformUID = string.Empty;
        string m_SettlePlatformUID = string.Empty;
        string m_AuthPlatformMid = string.Empty;
        string m_SettlePlatformMid = string.Empty;
        string m_BIN = string.Empty;
        string m_CAID = string.Empty;
        string m_SettlePlatformTermID = string.Empty;
        string m_TID = string.Empty;
        string m_SettlementSchedule = string.Empty;

        // 3. TRADE REFERENCES
        IList<TradeReference> m_TradeReferences = null;

        // 4. OWNERSHIP INFORMATION
        IList<Owner> m_Owners = new List<Owner>();
        Owner m_CorpBuzOwner = new Owner();

        // 5. CREDIT / DEBIT AUTHORIZATION
        string m_BankName = string.Empty;
        string m_AccountName = string.Empty;
        string m_RoutingNumber = string.Empty;
        string m_AccountNumber = string.Empty;
        string m_AccountNumberMask = string.Empty;
        //field added for PXP-13771 by koshlendra
        string m_AccountNumberHashed = string.Empty;

        // 6. EQUIPMENT
        //IList<Equipment> m_Equipments = null;
        IList<PendingTerminal> m_Equipments = null;
        string m_ApplicationTypeUID = string.Empty;

        // 7. OTHER SERVICES ORDERED
        string m_CheckServicesMid = string.Empty;
        string m_OtherService = string.Empty;
        bool m_AmericanExpress = false;
        bool m_DiscoverNovus = false;
        bool m_Diners = false;
        bool m_Jcb = false;
        bool m_Voyager = false;
        bool m_WEX = false;
        bool m_EBTFoodStamps = false;
        bool m_ACH = false;
        bool m_AllowBlindCredits = false;
        bool m_Visa = false;
        bool m_VisaElectron = false;
        bool m_MasterCard = false;
        bool m_PinDebit = false;
        bool m_Gatewayonly = false;

        bool m_SalesFlag = false;
        //bool m_StoredValuePrograms = false;
        //bool m_AdditionalLocation = false;
        //bool m_AddTerminal = false;
        //bool m_VisaMasterCard = false;
        //bool m_AtmDebit = false;
        //bool m_Ebt = false;
        //bool m_MediFAX = false;       
        //bool m_Checks = false;
        //bool m_NMCMerClub = false;
        //bool m_Internet = false;
        //bool m_GiftCards = false;
        //bool m_PrePaidPhone = false;
        //bool m_ACH_EFT = false;
        //bool m_Others = false;
        //bool m_EBTCashback = false;
        //bool m_NMCGateway = false;
        //bool m_Wireless = false;


        // 8. TRANSACTION INFORMATION
        decimal m_TinfoGrossYearlySalesVolume = 0;
        decimal m_TinfoAverageYearlyVMCVolume = 0;
        decimal m_TinfoAverageMonthlyVMCVolume = 0;
        decimal m_TinfoAverageVMCTicket = 0;
        decimal m_TinfoHighestTicketAmount = 0;
        decimal m_TinfoSesonalHighestVolume = 0;
        decimal m_TinfoStoreFrontSwipedPercent = 0;
        decimal m_TinfoInterntPercent = 0;
        decimal m_TinfoMailOrderPercent = 0;
        decimal m_TinfoTelephoneOrderPercent = 0;
        //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.
        decimal m_TinfoOffPremisePercent = 0;
        decimal m_TinfoTradeShowPercent = 0;
        decimal m_TinfoOtherPercent = 0;
        decimal m_TinfoElectronicDataCaptureSwipedPercent = 0;
        decimal m_TinfoManualEntryWithImprintPercent = 0;
        decimal m_TinfoManualEntryNoCardNoImprintPercent = 0;
        decimal m_TinfoVoiceAuthPercent = 0;
        decimal m_AMEXDiscountRate = 0;
        decimal m_JCBDiscountRate = 0;
        decimal m_DiscoverDiscountRate = 0;
        int m_MonthlyTransCount = 0;
        string m_Specify = string.Empty;

        // 9. SCHEDULE OF CHARGES / FEES        
        string m_DiscoverMid = string.Empty;
        string m_AMEXMid = string.Empty;
        string m_JCBMid = string.Empty;
        string m_OtherFeeName1 = string.Empty;
        string m_OtherFeeName2 = string.Empty;
        string m_OtherFeeName3 = string.Empty;
        string m_OtherFeeName4 = string.Empty;
        string m_IEFSMid = string.Empty;
        string m_EBTFCSMid = string.Empty;
        string m_PetroleumWEXMid = string.Empty;
        string m_PetroleumVoyagerMid = string.Empty;
        decimal m_VisaDiscountPercent = 0;
        decimal m_VisaTransFee = 0;
        decimal m_MCDiscountPercent = 0;
        decimal m_MCTransFee = 0;
        decimal m_DiscoverTransFee = 0;
        decimal m_AMEXTransFee = 0;
        decimal m_JCBTransFee = 0;
        decimal m_OtherFeeAmount1 = 0;
        decimal m_OtherFeeAmount2 = 0;
        decimal m_OtherFeeAmount3 = 0;
        decimal m_OtherFeeAmount4 = 0;
        decimal m_MidQualifyingRatePercent = 0;
        decimal m_NonQualifyingRatePercent = 0;
        decimal m_EBTCashBackMax = 0;
        decimal m_EBTTransFee = 0;
        decimal m_DebitTransFee = 0;
        decimal m_DebitAccessFee = 0;
        decimal m_DebitMonthlyFee = 0;
        decimal m_DebitCashBackMax = 0;
        decimal m_ErrVisaDiscountRate = 0;
        decimal m_ErrVisaNonQualRate = 0;
        decimal m_ErrMCDiscountRate = 0;
        decimal m_ErrMCNonQualRate = 0;
        decimal m_PetroleumWEXTransFee = 0;
        decimal m_PetroleumVoyagerTransFee = 0;
        decimal m_ChargeBackFee = 0;
        decimal m_ACHBatchFee = 0;
        decimal m_AvsVoiceAuthFee = 0;
        decimal m_AvsFee = 0;
        decimal m_StatementFee = 0;
        decimal m_RetrievalRequestFee = 0;
        decimal m_MerchantClub = 0;
        decimal m_MonthlyMinimumFee = 0;
        decimal m_WirelessPerTrans = 0;
        decimal m_WirelessServiceFee = 0;
        decimal m_ApplicationFee = 0;
        decimal m_AnnualFee = 0;
        decimal m_VoiceAuthFee = 0;
        decimal m_ReturnItemFee = 0;
        decimal m_ReservePercent = 0;
        decimal m_PCIFee = 0;
        decimal m_InterchangePlus = 0;
        decimal m_InterchangePerItem = 0;
        decimal m_CheckCardDiscountRate = 0;
        decimal m_CheckCardTransFee = 0;
        decimal m_GatewayMonthlyFee = 0;
        decimal m_GatewayTransFee = 0;
        decimal m_GatewaySetupFee = 0;
        //ANI : START : PXP-6123
        decimal m_ThirdPartyMonthlyFee = 0;
        decimal m_ThirdPartyTransFee = 0;
        decimal m_ThirdPartySetupFee = 0;
        //Ani : End : PXP-6123
        int m_HighRiskMonitoringFee = 0; //PXP-18232

        decimal m_FraudXPTransFee = 0;
        decimal m_FraudXPMonthlyFee = 0;
        decimal m_FraudXPSetupFee = 0;
        decimal m_DebitDiscount = 0;
        decimal m_UpfrontReserve = 0;

        decimal m_CBMSMonthly1 = 0;
        decimal m_CBMSMonthly2 = 0;
        decimal m_CBMSSetupFee = 0;


        // 10. OTHER  
        int m_PCILevel = 0;
        string m_PLCompanyName = string.Empty;
        string m_PLLogo = string.Empty;
        string m_PLEmail = string.Empty;
        string m_PLWebsite = string.Empty;
        string m_PLPhone = string.Empty;
        string m_NamePhoneVerification = string.Empty;
        string m_NameAddressTINVerification = string.Empty;
        string m_AddressSSNVerification = string.Empty;
        string m_BVIVerifcation = string.Empty;
        string m_InstantIDRiskCode = string.Empty;
        string m_NegativeConsumer = string.Empty;
        string m_DandB = string.Empty;
        string m_DelaysApproved = string.Empty;
        int m_DaysHoldTypeID = 0;
        string m_AgentEmail = string.Empty;
        string m_MerchantClosureCodeUID = string.Empty;
        string m_ReleaseMethodUID = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        bool m_MonthendApproved = false;
        bool m_PLEnabled = false;
        DateTime m_DateCreated;
        DateTime m_DateUpdated;

        // velocity checks (PrimusPayments..MerchantRisk)
        //int m_DuplicateThreshold;
        int m_PostAddressActive = 1;  // Active post address default is 1.        
        //int m_DuplicateDeviceThreshold = 0;
        int m_HighTicketDeviceThreshold = 0;
        int m_Score = 0;
        int m_RiskScore = 0;
        //decimal m_ProxyScore = 0;
        int m_HighTicketIPGeoThreshold = 0;
        int m_TCID = 0;
        IList<TermsCondition> m_TermsConditions = null;
        IDictionary<string, WebsiteURL> m_WebsiteURL = null;

        //string m_AVSDeclineCodes = string.Empty;
        //string m_CVVDeclineCodes = string.Empty;
        string m_PostAddress1 = string.Empty;
        string m_PostAddress2 = string.Empty;
        string m_URLReferrer = string.Empty;
        string m_HostIPAddress = string.Empty;
        string m_DeviceCheckOptions = "N";
        //bool m_EnableDeviceBlocking = false;
        string m_DeviceDeclineCodes = string.Empty;
        string m_IPGeoCheckOptions = string.Empty;
        string m_URLPostback = string.Empty;
        //string m_CustPhoneInBillingLocOptions = string.Empty;
        //string m_ShipForwardOptions = string.Empty;
        string m_Classification = string.Empty;
        string m_ReasonForDecline = string.Empty;
        string m_MultiAccLinkInfo = string.Empty;

        bool m_RequiredName = false;
        bool m_RequiredAddress = false;
        bool m_RequiredCity = false;
        bool m_RequiredState = false;
        bool m_RequiredZipcode = false;
        bool m_RequiredCountry = false;
        bool m_RequiredPhone = false;
        bool m_RequiredEmail = false;
        bool m_RequiredCVV = false;
        bool m_RequiredIP = false;

        bool m_RequiredReferenceNo = false;
        bool m_RequiredOrderDesc = false;
        bool m_RequiredPurchaseNo = false;
        bool m_RequiredShippingAmt = false;
        bool m_RequiredTaxAmt = false;
        bool m_RequiredMDF1 = false;
        bool m_RequiredMDF2 = false;
        bool m_RequiredMDF3 = false;
        bool m_RequiredMDF4 = false;
        bool m_RequiredMDF5 = false;
        bool m_RequiredMDF6 = false;
        bool m_RequiredMDF7 = false;
        bool m_RequiredMDF8 = false;
        bool m_RequiredMDF9 = false;
        bool m_RequiredMDF10 = false;
        bool m_RequiredMDF11 = false;
        bool m_RequiredMDF12 = false;
        bool m_RequiredMDF13 = false;
        bool m_RequiredMDF14 = false;
        bool m_RequiredMDF15 = false;
        bool m_RequiredMDF16 = false;
        bool m_RequiredMDF17 = false;
        bool m_RequiredMDF18 = false;
        bool m_RequiredMDF19 = false;
        bool m_RequiredMDF20 = false;
        bool m_DisplayAddress = false;
        bool m_DisplayCity = false;
        bool m_DisplayCountry = false;
        bool m_DisplayCVV = false;
        bool m_DisplayEmail = false;
        bool m_DisplayIP = false;
        bool m_DisplayName = false;
        bool m_DisplayPhone = false;
        bool m_DisplayState = false;
        bool m_DisplayZipcode = false;
        bool m_DisplayReferenceNo = false;
        bool m_DisplayOrderDesc = false;
        bool m_DisplayPurchaseNo = false;
        bool m_DisplayShippingAmt = false;
        bool m_DisplayTaxAmt = false;
        bool m_DisplayMDF1 = false;
        bool m_DisplayMDF2 = false;
        bool m_DisplayMDF3 = false;
        bool m_DisplayMDF4 = false;
        bool m_DisplayMDF5 = false;
        bool m_DisplayMDF6 = false;
        bool m_DisplayMDF7 = false;
        bool m_DisplayMDF8 = false;
        bool m_DisplayMDF9 = false;
        bool m_DisplayMDF10 = false;
        bool m_DisplayMDF11 = false;
        bool m_DisplayMDF12 = false;
        bool m_DisplayMDF13 = false;
        bool m_DisplayMDF14 = false;
        bool m_DisplayMDF15 = false;
        bool m_DisplayMDF16 = false;
        bool m_DisplayMDF17 = false;
        bool m_DisplayMDF18 = false;
        bool m_DisplayMDF19 = false;
        bool m_DisplayMDF20 = false;

        string m_NameMDF1 = string.Empty;
        string m_NameMDF2 = string.Empty;
        string m_NameMDF3 = string.Empty;
        string m_NameMDF4 = string.Empty;
        string m_NameMDF5 = string.Empty;
        string m_NameMDF6 = string.Empty;
        string m_NameMDF7 = string.Empty;
        string m_NameMDF8 = string.Empty;
        string m_NameMDF9 = string.Empty;
        string m_NameMDF10 = string.Empty;
        string m_NameMDF11 = string.Empty;
        string m_NameMDF12 = string.Empty;
        string m_NameMDF13 = string.Empty;
        string m_NameMDF14 = string.Empty;
        string m_NameMDF15 = string.Empty;
        string m_NameMDF16 = string.Empty;
        string m_NameMDF17 = string.Empty;
        string m_NameMDF18 = string.Empty;
        string m_NameMDF19 = string.Empty;
        string m_NameMDF20 = string.Empty;

        bool m_DisplayShippingInfo = false;
        //bool m_DuplicateCheck = false;
        bool m_OverrideDuplicateCheck = false;
        bool m_OverrideRequiredFields = false;
        bool m_OverrideAVS = false;
        bool m_OverrideCVV2 = false;
        //bool m_IsPrepaidCard = false;
        bool m_MeritusDeclineRule = false;
        bool m_ShowMeritusDeclineRule = false;
        bool m_URLReferrerValidate = false;
        bool m_HostIPAddressValidate = false;
        bool m_ReceiptEmailCustomer = false;
        bool m_ReceiptEmailMerchant = false;
        //bool m_EnableDuplicateDeviceThreshold = false;
        //bool m_EnableCountryBINBlock = false;
        //bool m_CountryNoMatch = false;
        //bool m_HighRiskCountry = false;
        //bool m_AnonymousProxy = false;
        bool m_TransProxy = false;
        //bool m_FreeEmail = false;
        //bool m_CarderEmail = false;
        //bool m_HighRiskUserName = false;
        //bool m_HighRiskPassword = false;
        //bool m_CityPostalNoMatch = false;
        //bool m_ShipCityPostalNoMatch = false;
        //bool m_EnableCountryIPBlock = false;
        //bool m_EnableDuplicateIPThreshold = false;
        //int m_DuplicateIPThreshold = 0;
        //bool m_EnableIPBlocking = false;
        //bool m_EnableCardNumberBlocking = false;
        bool m_EnableWebsiteMonitoring = false;
        bool m_UWMultOverride = false;
        bool m_AdvPymtAgreement = false;
        bool m_CrossCorpGty = false;
        bool m_MultiAccLink = false;
        bool m_VTCardSwiper = false;

        //decimal m_TransAmt = 0;
        //decimal m_DailyTransAmt = 0;
        //int m_DailyTransCnt = 0;
        //decimal m_WeeklyTransAmt = 0;
        //int m_WeeklyTransCnt = 0;
        //int m_IPDistance = 0;

        string m_FraudXPSubscribedBy = string.Empty;
        DateTime m_FraudXPSubscriberDate;
        bool m_FraudXPOn = false;
        bool m_UploadBatch = false;
        string m_MerchantTag = string.Empty;
        string m_ETCTypeUID = string.Empty;

        string m_TrainingBy = string.Empty;
        DateTime m_TrainingDate;

        bool m_NoEquipment = false;
        bool m_WelcomeKitSent = false;
        bool m_QAPerformed = false;
        bool m_ConditionalApproval = false;
        bool m_ConditionalApprovalAP = false;
        DateTime m_ConditionalDueDate;
        bool m_HasConditions = false;

        string m_NotificationEmails = string.Empty;
        decimal m_MonthlyProfit = 0;

        IDictionary<int, AgentAlerts> m_AgentAlerts = null;
        bool m_InvoiceSystemOn = false;
        string m_LeadsID = string.Empty;

        bool m_AllowCredits = false;
        bool m_AllowSales = false;
        string m_Bank = string.Empty;
        bool m_FirstTeam = false;
        string m_FirstTeamNotes = string.Empty;
        int m_ParentID = 0;
        bool m_MediaFunding = false;
        string m_URLSilentPost = string.Empty;
        string m_SearchField = "customername";   // set default.
        string m_MerchantPIN = string.Empty;
        bool m_Maestro = false;
        string m_ActivationCode = string.Empty;
        bool m_UseCBMS = false;
        string m_Tsys_MerchantNumber = string.Empty;
        string m_Tsys_AcquirerBin = string.Empty;
        string m_Tsys_StoreNumber = string.Empty;
        string m_Tsys_LocationNumber = string.Empty;
        string m_Tsys_TerminalNumber = string.Empty;
        string m_Tsys_AgentBank = string.Empty;
        string m_Tsys_AgentChain = string.Empty;
        /// <summary>
        /// AhmerBashir 16-03-2026
        /// DM-7315
        /// </summary>
        string m_Tsys_TID = string.Empty;
        string m_PayPalEmail = string.Empty;
        string m_PayPalPermToken = string.Empty;
        string m_PrimaryContactUID = string.Empty;
        string m_SSQRep = string.Empty;
        decimal m_EarlyTerminationFee = 0.0M;
        decimal m_WirelessStmntFee = 0.0M;
        bool m_AllowTips = false;
        string m_SpecialRequest = string.Empty;
        decimal m_VRUARUFee = 0.0M;
        string m_FirstTeamRep = string.Empty;
        string m_FirstTeamRepUID = string.Empty;
        string m_AccountGroups = string.Empty;
        string m_BankIBAN = string.Empty;
        string m_BankSwiftID = string.Empty;
        string m_BankTransitNumber = string.Empty;
        string m_BankCode = string.Empty;
        string m_BankBranchCode = string.Empty;
        bool m_IsInCollection = false;
        bool m_IsNewVertical = false; //PXP-8253: Add New Vertical Checkbox in profile page By Ali Khan
        bool m_IsWithAgency = false; //Added for PXP-15331
        int m_ChannelSalesManagerID = 0;
        bool m_DisputeViaEResponse = false;
        //  IList<CommonUtility.Util.Offices> m_MOfficeAccess = new List<CommonUtility.Util.Offices>();
        IList<int> m_MOfficeAccess = new List<int>();

        //PXP-11701
        private string m_BillingMethodUID = string.Empty;
        private bool m_SuppressProcessingStatements = false;
        private bool m_ChargebackExcessiveFeeWaived = false;
        private bool m_WaiveOtherItemFee = false;
        //PXP-11701
        string m_PCCSBusinessWebsite = string.Empty;
        string m_PCCSHighRiskMerchantDescriptor = string.Empty;

        string m_HighRiskDescriptor = string.Empty; // DM-3671

        private bool _AccountUpdaterOn = false;

        private long _FMAID;

        IList<UserPortal> m_SubscribedPortals = null;
        public IList<UserPortal> SubscribedPortals
        {
            get { return m_SubscribedPortals; }
            set { m_SubscribedPortals = value; }
        }

        bool m_AmexOP = false;
        bool m_AmexOB = false;

        //string m_AmexOnePoint = string.Empty;

        decimal m_CBMSPlusMerchantCosts = 0M;

        int m_RiskStatus = 0;

        //DM-2957 ini
        private decimal m_RDRTransFee = 0;
        private decimal m_RDRMonthlyFee = 0;
        private decimal m_RDRSetupFee = 0;
        private decimal m_RDRHandlingFee = 0;
        private bool m_RDRTransWaived = false;
        private bool m_RDRMonthlyWaived = false;
        private bool m_RDRSetupWaived = false;
        private bool m_RDRHandlingWaived = false;
        //DM-2957 end
        private bool m_IsRDRSubscribed = false; // DM-3314
        private bool m_IsRDRChecked = false;     // DM-2947
        private bool m_DisableSendRDRVerifi = false; // DM-4606
        private string m_OktaUserID = string.Empty;
        private bool m_IsMFAEnabled = false;
        private string m_MFAGroupID = string.Empty;
        private string m_UserEmail = string.Empty;

        public decimal CBMSPlusMerchantCosts
        {
            get { return m_CBMSPlusMerchantCosts; }
            set { m_CBMSPlusMerchantCosts = value; }
        }

        public string MerchantClosureCode
        {
            set;
            get;
        }

        public string PrimaryContactEmail
        {
            set;
            get;
        }

        public bool AmexOP
        {
            get { return m_AmexOP; }
            set { m_AmexOP = value; }
        }

        public bool AmexOB
        {
            get { return m_AmexOB; }
            set { m_AmexOB = value; }
        }

        //public string AmexOnePoint
        //{
        //    get { return m_AmexOnePoint; }
        //    set { m_AmexOnePoint = value; }
        //}

        IDictionary<int, MerchantAlerts> m_MerchantAlerts = null;

        public IDictionary<int, MerchantAlerts> MerchantAlerts
        {
            get { return m_MerchantAlerts; }
            set { m_MerchantAlerts = value; }
        }


        public string FirstTeamRepUID
        {
            get { return m_FirstTeamRepUID; }
            set { m_FirstTeamRepUID = value; }
        }

        public string FirstTeamRep
        {
            get { return m_FirstTeamRep; }
            set { m_FirstTeamRep = value; }
        }

        public decimal VRUARUFee
        {
            get { return m_VRUARUFee; }
            set { m_VRUARUFee = value; }
        }

        public string SpecialRequest
        {
            get { return m_SpecialRequest; }
            set { m_SpecialRequest = value; }
        }

        public decimal WirelessStmntFee
        {
            get { return m_WirelessStmntFee; }
            set { m_WirelessStmntFee = value; }
        }

        public bool AllowTips
        {
            get { return m_AllowTips; }
            set { m_AllowTips = value; }
        }

        public decimal EarlyTerminationFee
        {
            get { return m_EarlyTerminationFee; }
            set { m_EarlyTerminationFee = value; }
        }

        bool m_HasMerchantPin = false;

        public bool HasMerchantPin
        {
            get { return m_HasMerchantPin; }
            set { m_HasMerchantPin = value; }
        }

        public string PrimaryContactUID
        {
            get { return m_PrimaryContactUID; }
            set { m_PrimaryContactUID = value; }
        }

        public string SSQRep
        {
            get { return m_SSQRep; }
            set { m_SSQRep = value; }
        }

        public string PayPalEmail
        {
            get { return m_PayPalEmail; }
            set { m_PayPalEmail = value; }
        }

        public string PayPalPermToken
        {
            get { return m_PayPalPermToken; }
            set { m_PayPalPermToken = value; }
        }

        public bool UseCBMS
        {
            get { return m_UseCBMS; }
            set { m_UseCBMS = value; }
        }

        bool m_UseAdvancedReporting = false;

        public bool UseAdvancedReporting
        {
            get { return m_UseAdvancedReporting; }
            set { m_UseAdvancedReporting = value; }
        }

        public string ActivationCode
        {
            get { return m_ActivationCode; }
            set { m_ActivationCode = value; }
        }

        public bool Maestro
        {
            get { return m_Maestro; }
            set { m_Maestro = value; }
        }

        public string MerchantPIN
        {
            get { return m_MerchantPIN; }
            set { m_MerchantPIN = value; }
        }

        //bool m_EnableDeviceCheck = false;
        //bool m_EnableHighTicketDeviceCheck = false;   

        public MerchantApp() { }

        // 1. MERCHANT INFORMATION PROPERTIES
        public string DSCFeeAcctUID
        {
            get { return m_DSCFeeAcctUID; }
            set { m_DSCFeeAcctUID = value; }
        }

        public string AssignToUID
        {
            get { return m_AssignToUID; }
            set { m_AssignToUID = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public string MerchantKey
        {
            get { return m_MerchantKey; }
            set { m_MerchantKey = value; }
        }

        public int AchID
        {
            get { return m_AchID; }
            set { m_AchID = value; }
        }

        public string ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public string MerchantAppTypeUID
        {
            get { return m_MerchantAppTypeUID; }
            set { m_MerchantAppTypeUID = value; }
        }

        public string StatusUID
        {
            get { return m_StatusUID; }
            set { m_StatusUID = value; }
        }

        public string StatusName
        {
            get { return m_StatusName; }
            set { m_StatusName = value; }
        }

        public string ReportStatusGroup
        {
            get { return m_ReportStatusGroup; }
            set { m_ReportStatusGroup = value; }
        }

        public string LeadsUID
        {
            get { return m_LeadsUID; }
            set { m_LeadsUID = value; }
        }

        public string LeadsID
        {
            get { return m_LeadsID; }
            set { m_LeadsID = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }

        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        public string AgentDBA
        {
            get { return m_AgentDBA; }
            set { m_AgentDBA = value.Trim(); }
        }

        public string AgentFirstLastName
        {
            get { return m_AgentFirstLastName; }
            set { m_AgentFirstLastName = value; }
        }

        public string AgentPhone
        {
            get { return m_AgentPhone; }
            set { m_AgentPhone = value; }
        }

        public string PrivateLabelUID
        {
            get { return m_PrivateLabelUID; }
            set { m_PrivateLabelUID = value; }
        }

        public string GatewayModeUID
        {
            get { return m_GatewayModeUID; }
            set { m_GatewayModeUID = value; }
        }

        public bool PeformVelocityCheck
        {
            get { return m_PeformVelocityCheck; }
            set { m_PeformVelocityCheck = value; }
        }

        public string RiskCategoryUID
        {
            get { return m_RiskCategoryUID; }
            set { m_RiskCategoryUID = value; }
        }

        public bool HighRisk
        {
            get { return m_HighRisk; }
            set { m_HighRisk = value; }
        }

        public string Descriptor
        {
            get { return m_Descriptor; }
            set { m_Descriptor = value; }
        }

        public string AltDescriptor
        {
            get { return m_AltDescriptor; }
            set { m_AltDescriptor = value; }
        }

        public string Source
        {
            get { return m_Source; }
            set { m_Source = value; }
        }

        public string Referral
        {
            get { return m_Referral; }
            set { m_Referral = value; }
        }

        public string ETFAssessed
        {
            get { return m_ETFAssessed; }
            set { m_ETFAssessed = value; }
        }

        public bool PlacedOnMATCH
        {
            get { return m_PlacedOnMATCH; }
            set { m_PlacedOnMATCH = value; }
        }

        public bool UWOverride
        {
            get { return m_UWOverride; }
            set { m_UWOverride = value; }
        }

        public string BusinessLegalName
        {
            get { return m_BusinessLegalName; }
            set { m_BusinessLegalName = value.Trim(); }
        }

        public string BusinessDBAName
        {
            get { return m_BusinessDBAName; }
            set { m_BusinessDBAName = value.Trim(); }
        }

        public string BusinessAddress
        {
            get { return m_BusinessAddress; }
            set { m_BusinessAddress = value.Trim(); }
        }

        public string BusinessAddressLine2
        {
            get { return m_BusinessAddressLine2; }
            set { m_BusinessAddressLine2 = value.Trim(); }
        }

        public string BusinessCity
        {
            get { return m_BusinessCity; }
            set { m_BusinessCity = value.Trim(); }
        }

        public string BusinessCounty
        {
            get { return m_BusinessCounty; }
            set { m_BusinessCounty = value; }
        }

        public string BusinessCountry
        {
            get { return m_BusinessCountry; }
            set { m_BusinessCountry = value; }
        }

        public string BusinessProvince
        {
            get { return m_BusinessProvince; }
            set { m_BusinessProvince = value; }
        }




        public string BusinessState
        {
            get { return m_BusinessState; }
            set { m_BusinessState = value; }
        }

        public string BusinessZip
        {
            get { return m_BusinessZip; }
            set { m_BusinessZip = value.Trim(); }
        }

        public string BusinessMailingAddress
        {
            get { return m_BusinessMailingAddress; }
            set { m_BusinessMailingAddress = value.Trim(); }
        }

        public string BusinessMailingAddressLine2
        {
            get { return m_BusinessMailingAddressLine2; }
            set { m_BusinessMailingAddressLine2 = value.Trim(); }
        }

        public string BusinessMailingCity
        {
            get { return m_BusinessMailingCity; }
            set { m_BusinessMailingCity = value.Trim(); }
        }

        public string BusinessMailingCounty
        {
            get { return m_BusinessMailingCounty; }
            set { m_BusinessMailingCounty = value; }
        }

        public string BusinessMailingCountry
        {
            get { return m_BusinessMailingCountry; }
            set { m_BusinessMailingCountry = value; }
        }

        public string BusinessMailingState
        {
            get { return m_BusinessMailingState; }
            set { m_BusinessMailingState = value; }
        }

        public string BusinessMailingProvince
        {
            get { return m_BusinessMailingProvince; }
            set { m_BusinessMailingProvince = value; }
        }

        public string BusinessMailingZip
        {
            get { return m_BusinessMailingZip; }
            set { m_BusinessMailingZip = value.Trim(); }
        }

        public string BusinessPhone
        {
            get { return m_BusinessPhone; }
            set { m_BusinessPhone = value; }
        }

        public string BusinessDBAPhone
        {
            get { return m_BusinessDBAPhone; }
            set { m_BusinessDBAPhone = value; }
        }

        public string CustomerServicePhone
        {
            get { return this.m_CustomerServicePhone; }
            set { this.m_CustomerServicePhone = value; }
        }

        public string CustomerServicePhoneCallingCode
        {
            get { return this.m_CustomerServicePhoneCallingCode; }
            set { this.m_CustomerServicePhoneCallingCode = value; }
        }

        //Added for DBA phone country code
        public string BusinessDBAPhoneCountryCode
        {
            get { return this.m_BusinessDBAPhoneCountryCode; }
            set { this.m_BusinessDBAPhoneCountryCode = value; }
        }

        //Added for DBA phone extention
        public string BusinessDBAPhoneExt
        {
            get { return this.m_BusinessDBAPhoneExt; }
            set { this.m_BusinessDBAPhoneExt = value; }
        }

        //Added for Customer service phone extention
        public string CustomerServicePhoneExt
        {
            get { return this.m_CustomerServicePhoneExt; }
            set { this.m_CustomerServicePhoneExt = value; }
        }

        public string CustomerServiceEmail
        {
            get { return this.m_CustomerServiceEmail; }
            set { this.m_CustomerServiceEmail = value; }
        }

        public string BusinessFax
        {
            get { return m_BusinessFax; }
            set { m_BusinessFax = value; }
        }

        //Added for Business Fax Country code
        public string BusinessFaxCountryCode
        {
            get { return this.m_BusinessFaxCountryCode; }
            set { this.m_BusinessFaxCountryCode = value; }
        }

        //Added for Business Fax extention
        public string BusinessFaxExt
        {
            get { return this.m_BusinessFaxExt; }
            set { this.m_BusinessFaxExt = value; }
        }

        public string BusinessContact
        {
            get { return m_BusinessContact; }
            set { m_BusinessContact = value; }
        }

        public string BusinessContactTitle
        {
            get { return m_BusinessContactTitle; }
            set { m_BusinessContactTitle = value; }
        }

        public string BusinessTaxID
        {
            get { return m_BusinessTaxID; }
            set { m_BusinessTaxID = value.Trim(); }
        }

        public string BusinessLicense
        {
            get { return m_BusinessLicense; }
            set { m_BusinessLicense = value; }
        }

        public string BusinessStateFiled
        {
            get { return m_BusinessStateFiled; }
            set { m_BusinessStateFiled = value; }
        }

        public DateTime BusinessStartDate
        {
            get { return m_BusinessStartDate; }
            set { m_BusinessStartDate = value; }
        }

        public string BusinessWebsite
        {
            get { return m_BusinessWebsite; }
            set { m_BusinessWebsite = value; }
        }

        public string BusinessEmailAddress
        {
            get { return m_BusinessEmailAddress; }
            set { m_BusinessEmailAddress = value; }
        }
        //PXP-3688
        public string BusinessAccessLevel
        {
            get { return m_BusinessAccessLevel; }
            set { m_BusinessAccessLevel = value; }
        }

        public string BusinessType
        {
            get { return m_BusinessType; }
            set { m_BusinessType = value; }
        }

        public string ReasonChangesUID
        {
            get { return m_ReasonChangesUID; }
            set { m_ReasonChangesUID = value; }
        }

        public string SicCode
        {
            get { return m_SicCode; }
            set { m_SicCode = value; }
        }

        public string SicCodeDesc
        {
            get { return m_SicCodeDesc; }
            set { m_SicCodeDesc = value; }
        }

        public string UWNotes
        {
            get { return m_UWNotes; }
            set { m_UWNotes = value; }
        }

        public string Notes
        {
            get { return m_Notes; }
            set { m_Notes = value; }
        }

        public string AgentMemo
        {
            get { return m_AgentMemo; }
            set { m_AgentMemo = value; }
        }


        public bool GatewayAllowPayPal
        {
            get { return m_GatewayAllowPayPal; }
            set { m_GatewayAllowPayPal = value; }
        }

        public bool GatewayAllowCC
        {
            get { return m_GatewayAllowCC; }
            set { m_GatewayAllowCC = value; }
        }

        public bool GatewayAllowC21
        {
            get { return m_GatewayAllowC21; }
            set { m_GatewayAllowC21 = value; }
        }

        public bool GatewayAllowACH
        {
            get { return m_GatewayAllowACH; }
            set { m_GatewayAllowACH = value; }
        }

        //code added for PXP-12932 by Koshlendra Start

        public string VisaSicCode
        {
            get { return m_VisaSicCode; }
            set { m_VisaSicCode = value; }
        }

        public string VisaSicCodeDesc
        {
            get { return m_VisaSicCodeDesc; }
            set { m_VisaSicCodeDesc = value; }
        }

        //code added for PXP-12932 by Koshlendra End

        //public bool ChangeOfOwnership
        //{
        //    get { return m_ChangeOfOwnership; }
        //    set { m_ChangeOfOwnership = value; }
        //}
        //public bool Reprogram
        //{
        //    get { return m_Reprogram; }
        //    set { m_Reprogram = value; }
        //}
        //public bool IsDSC
        //{
        //    get { return m_IsDSC; }
        //    set { m_IsDSC = value; }
        //}
        //public bool FreeTerminal
        //{
        //    get { return m_FreeTerminal; }
        //    set { m_FreeTerminal = value; }
        //}


        // 2. ADDITIONAL BUSINESS AND SITE INSPECTION INFORMATION PROPERTIES
        public string BusinessStructureUID
        {
            get { return m_BusinessStructureUID; }
            set { m_BusinessStructureUID = value; }
        }
        public string MerchantSells
        {
            get { return m_MerchantSells; }
            set { m_MerchantSells = value; }
        }
        public string ReturnPoliciesUID
        {
            get { return m_ReturnPoliciesUID; }
            set { m_ReturnPoliciesUID = value; }
        }
        public string AuthPlatformUID
        {
            get { return m_AuthPlatformUID; }
            set { m_AuthPlatformUID = value; }
        }
        public string SettlePlatformUID
        {
            get { return m_SettlePlatformUID; }
            set { m_SettlePlatformUID = value; }
        }
        public string AuthPlatformMid
        {
            get { return m_AuthPlatformMid; }
            set { m_AuthPlatformMid = value; }
        }
        public string SettlePlatformMid
        {
            get { return m_SettlePlatformMid; }
            set { m_SettlePlatformMid = value; }
        }
        public string BIN
        {
            get { return m_BIN; }
            set { m_BIN = value; }
        }
        public string CAID
        {
            get { return m_CAID; }
            set { m_CAID = value; }
        }
        public string SettlePlatformTermID
        {
            get { return m_SettlePlatformTermID; }
            set { m_SettlePlatformTermID = value; }
        }
        public string TID
        {
            get { return m_TID; }
            set { m_TID = value.Trim(); }
        }
        public string SettlementSchedule
        {
            get { return m_SettlementSchedule; }
            set { m_SettlementSchedule = value; }
        }

        // 3. TRADE REFERENCES PROPERTIES
        public IList<TradeReference> TradeReferences
        {
            get { return m_TradeReferences; }
            set { m_TradeReferences = value; }
        }

        // 4. OWNERSHIP INFORMATION PROPERTIES
        public IList<Owner> Owners
        {
            get { return m_Owners; }
            set { m_Owners = value; }
        }

        public Owner CorpBuzOwners
        {
            get { return m_CorpBuzOwner; }
            set { m_CorpBuzOwner = value; }
        }
        // 5. CREDIT / DEBIT AUTHORIZATION PROPERTIES
        public string BankName
        {
            get { return m_BankName; }
            set { m_BankName = value; }
        }
        public string AccountName
        {
            get { return m_AccountName; }
            set { m_AccountName = value; }
        }
        public string RoutingNumber
        {
            get { return m_RoutingNumber; }
            set { m_RoutingNumber = value; }
        }
        public string AccountNumber
        {
            get { return m_AccountNumber; }
            set { m_AccountNumber = value; }
        }
        public string AccountNumberMask
        {
            get { return m_AccountNumberMask; }
            set { m_AccountNumberMask = value; }
        }

        //Field added for PXP-13771 by koshlendra
        public string AccountNumberHashed
        {
            get { return m_AccountNumberHashed; }
            set { m_AccountNumberHashed = value; }
        }
        // 6. EQUIPMENT PROPERTIES
        //public IList<Equipment> Equipments
        //{
        //    get { return m_Equipments; }
        //    set { m_Equipments = value; }
        //}

        public IList<PendingTerminal> Equipments
        {
            get { return m_Equipments; }
            set { m_Equipments = value; }
        }
        public string ApplicationTypeUID
        {
            get { return m_ApplicationTypeUID; }
            set { m_ApplicationTypeUID = value; }
        }

        // 7. OTHER SERVICES ORDERED PROPERTIES
        public string CheckServicesMid
        {
            get { return m_CheckServicesMid; }
            set { m_CheckServicesMid = value; }
        }
        public bool AmericanExpress
        {
            get { return m_AmericanExpress; }
            set { m_AmericanExpress = value; }
        }
        public bool DiscoverNovus
        {
            get { return m_DiscoverNovus; }
            set { m_DiscoverNovus = value; }
        }
        public bool Diners
        {
            get { return m_Diners; }
            set { m_Diners = value; }
        }
        public bool Jcb
        {
            get { return m_Jcb; }
            set { m_Jcb = value; }
        }
        public bool Voyager
        {
            get { return m_Voyager; }
            set { m_Voyager = value; }
        }
        public bool WEX
        {
            get { return m_WEX; }
            set { m_WEX = value; }
        }
        public string OtherService
        {
            get { return m_OtherService; }
            set { m_OtherService = value; }
        }
        public bool EBTFoodStamps
        {
            get { return m_EBTFoodStamps; }
            set { m_EBTFoodStamps = value; }
        }
        public bool ACH
        {
            get { return m_ACH; }
            set { m_ACH = value; }
        }
        public bool AllowBlindCredits
        {
            get { return m_AllowBlindCredits; }
            set { m_AllowBlindCredits = value; }
        }
        public bool Visa
        {
            get { return m_Visa; }
            set { m_Visa = value; }
        }
        public bool VisaElectron
        {
            get { return m_VisaElectron; }
            set { m_VisaElectron = value; }
        }
        public bool MasterCard
        {
            get { return m_MasterCard; }
            set { m_MasterCard = value; }
        }

        public bool PinDebit
        {
            get { return m_PinDebit; }
            set { m_PinDebit = value; }
        }

        public decimal TinfoGrossYearlySalesVolume
        {
            get { return m_TinfoGrossYearlySalesVolume; }
            set { m_TinfoGrossYearlySalesVolume = value; }
        }
        public decimal TinfoAverageYearlyVMCVolume
        {
            get { return m_TinfoAverageYearlyVMCVolume; }
            set { m_TinfoAverageYearlyVMCVolume = value; }
        }
        public decimal TinfoAverageMonthlyVMCVolume
        {
            get { return m_TinfoAverageMonthlyVMCVolume; }
            set { m_TinfoAverageMonthlyVMCVolume = value; }
        }
        public decimal TinfoAverageVMCTicket
        {
            get { return m_TinfoAverageVMCTicket; }
            set { m_TinfoAverageVMCTicket = value; }
        }
        public decimal TinfoHighestTicketAmount
        {
            get { return m_TinfoHighestTicketAmount; }
            set { m_TinfoHighestTicketAmount = value; }
        }
        public decimal TinfoSesonalHighestVolume
        {
            get { return m_TinfoSesonalHighestVolume; }
            set { m_TinfoSesonalHighestVolume = value; }
        }
        public decimal TinfoStoreFrontSwipedPercent
        {
            get { return m_TinfoStoreFrontSwipedPercent; }
            set { m_TinfoStoreFrontSwipedPercent = value; }
        }
        public decimal TinfoInterntPercent
        {
            get { return m_TinfoInterntPercent; }
            set { m_TinfoInterntPercent = value; }
        }
        public decimal TinfoMailOrderPercent
        {
            get { return m_TinfoMailOrderPercent; }
            set { m_TinfoMailOrderPercent = value; }
        }
        public decimal TinfoTelephoneOrderPercent
        {
            get { return m_TinfoTelephoneOrderPercent; }
            set { m_TinfoTelephoneOrderPercent = value; }
        }
        //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.
        public decimal TinfoOffPremisePercent
        {
            get { return m_TinfoOffPremisePercent; }
            set { m_TinfoOffPremisePercent = value; }
        }
        public decimal TinfoTradeShowPercent
        {
            get { return m_TinfoTradeShowPercent; }
            set { m_TinfoTradeShowPercent = value; }
        }
        public decimal TinfoOtherPercent
        {
            get { return m_TinfoOtherPercent; }
            set { m_TinfoOtherPercent = value; }
        }
        public string Specify
        {
            get { return m_Specify; }
            set { m_Specify = value; }
        }
        public decimal TinfoElectronicDataCaptureSwipedPercent
        {
            get { return m_TinfoElectronicDataCaptureSwipedPercent; }
            set { m_TinfoElectronicDataCaptureSwipedPercent = value; }
        }
        public decimal TinfoManualEntryWithImprintPercent
        {
            get { return m_TinfoManualEntryWithImprintPercent; }
            set { m_TinfoManualEntryWithImprintPercent = value; }
        }
        public decimal TinfoManualEntryNoCardNoImprintPercent
        {
            get { return m_TinfoManualEntryNoCardNoImprintPercent; }
            set { m_TinfoManualEntryNoCardNoImprintPercent = value; }
        }
        public decimal TinfoVoiceAuthPercent
        {
            get { return m_TinfoVoiceAuthPercent; }
            set { m_TinfoVoiceAuthPercent = value; }
        }
        public decimal AMEXDiscountRate
        {
            get { return m_AMEXDiscountRate; }
            set { m_AMEXDiscountRate = value; }
        }
        public decimal DiscoverDiscountRate
        {
            get { return m_DiscoverDiscountRate; }
            set { m_DiscoverDiscountRate = value; }
        }
        public int MonthlyTransCount
        {
            get { return m_MonthlyTransCount; }
            set { m_MonthlyTransCount = value; }
        }
        public decimal JCBDiscountRate
        {
            get { return m_JCBDiscountRate; }
            set { m_JCBDiscountRate = value; }
        }

        // 8. TRANSACTION INFORMATION PROPERTIES

        // 9. SCHEDULE OF CHARGES / FEES PROPERTIES

        public decimal VisaDiscountPercent
        {
            get { return m_VisaDiscountPercent; }
            set { m_VisaDiscountPercent = value; }
        }
        public decimal VisaTransFee
        {
            get { return m_VisaTransFee; }
            set { m_VisaTransFee = value; }
        }
        public decimal MCDiscountPercent
        {
            get { return m_MCDiscountPercent; }
            set { m_MCDiscountPercent = value; }
        }
        public decimal MCTransFee
        {
            get { return m_MCTransFee; }
            set { m_MCTransFee = value; }
        }
        public string AMEXMid
        {
            get { return m_AMEXMid; }
            set { m_AMEXMid = value; }
        }
        public decimal AMEXTransFee
        {
            get { return m_AMEXTransFee; }
            set { m_AMEXTransFee = value; }
        }
        public string DiscoverMid
        {
            get { return m_DiscoverMid; }
            set { m_DiscoverMid = value; }
        }
        public decimal DiscoverTransFee
        {
            get { return m_DiscoverTransFee; }
            set { m_DiscoverTransFee = value; }
        }
        public string JCBMid
        {
            get { return m_JCBMid; }
            set { m_JCBMid = value; }
        }
        public decimal JCBTransFee
        {
            get { return m_JCBTransFee; }
            set { m_JCBTransFee = value; }
        }
        public string OtherFeeName1
        {
            get { return m_OtherFeeName1; }
            set { m_OtherFeeName1 = value; }
        }
        public decimal OtherFeeAmount1
        {
            get { return m_OtherFeeAmount1; }
            set { m_OtherFeeAmount1 = value; }
        }
        public string OtherFeeName2
        {
            get { return m_OtherFeeName2; }
            set { m_OtherFeeName2 = value; }
        }
        public decimal OtherFeeAmount2
        {
            get { return m_OtherFeeAmount2; }
            set { m_OtherFeeAmount2 = value; }
        }
        public decimal MidQualifyingRatePercent
        {
            get { return m_MidQualifyingRatePercent; }
            set { m_MidQualifyingRatePercent = value; }
        }
        public decimal NonQualifyingRatePercent
        {
            get { return m_NonQualifyingRatePercent; }
            set { m_NonQualifyingRatePercent = value; }
        }
        public string IEFSMid
        {
            get { return m_IEFSMid; }
            set { m_IEFSMid = value; }
        }
        public string EBTFCSMid
        {
            get { return m_EBTFCSMid; }
            set { m_EBTFCSMid = value; }
        }
        public string PetroleumWEXMid
        {
            get { return m_PetroleumWEXMid; }
            set { m_PetroleumWEXMid = value; }
        }
        public string PetroleumVoyagerMid
        {
            get { return m_PetroleumVoyagerMid; }
            set { m_PetroleumVoyagerMid = value; }
        }

        public decimal EBTCashBackMax
        {
            get { return m_EBTCashBackMax; }
            set { m_EBTCashBackMax = value; }
        }
        public decimal EBTTransFee
        {
            get { return m_EBTTransFee; }
            set { m_EBTTransFee = value; }
        }
        public decimal DebitTransFee
        {
            get { return m_DebitTransFee; }
            set { m_DebitTransFee = value; }
        }
        public decimal DebitAccessFee
        {
            get { return m_DebitAccessFee; }
            set { m_DebitAccessFee = value; }
        }
        public decimal DebitMonthlyFee
        {
            get { return m_DebitMonthlyFee; }
            set { m_DebitMonthlyFee = value; }
        }
        public decimal DebitCashBackMax
        {
            get { return m_DebitCashBackMax; }
            set { m_DebitCashBackMax = value; }
        }
        public decimal ErrVisaDiscountRate
        {
            get { return m_ErrVisaDiscountRate; }
            set { m_ErrVisaDiscountRate = value; }
        }
        public decimal ErrVisaNonQualRate
        {
            get { return m_ErrVisaNonQualRate; }
            set { m_ErrVisaNonQualRate = value; }
        }
        public decimal ErrMCDiscountRate
        {
            get { return m_ErrMCDiscountRate; }
            set { m_ErrMCDiscountRate = value; }
        }
        public decimal ErrMCNonQualRate
        {
            get { return m_ErrMCNonQualRate; }
            set { m_ErrMCNonQualRate = value; }
        }
        public decimal PetroleumWEXTransFee
        {
            get { return m_PetroleumWEXTransFee; }
            set { m_PetroleumWEXTransFee = value; }
        }
        public decimal PetroleumVoyagerTransFee
        {
            get { return m_PetroleumVoyagerTransFee; }
            set { m_PetroleumVoyagerTransFee = value; }
        }
        public decimal ChargeBackFee
        {
            get { return m_ChargeBackFee; }
            set { m_ChargeBackFee = value; }
        }
        public decimal ACHBatchFee
        {
            get { return m_ACHBatchFee; }
            set { m_ACHBatchFee = value; }
        }
        public decimal AvsVoiceAuthFee
        {
            get { return m_AvsVoiceAuthFee; }
            set { m_AvsVoiceAuthFee = value; }
        }
        public decimal AvsFee
        {
            get { return m_AvsFee; }
            set { m_AvsFee = value; }
        }

        public decimal StatementFee
        {
            get { return m_StatementFee; }
            set { m_StatementFee = value; }
        }
        public decimal RetrievalRequestFee
        {
            get { return m_RetrievalRequestFee; }
            set { m_RetrievalRequestFee = value; }
        }
        public decimal MerchantClub
        {
            get { return m_MerchantClub; }
            set { m_MerchantClub = value; }
        }
        public decimal MonthlyMinimumFee
        {
            get { return m_MonthlyMinimumFee; }
            set { m_MonthlyMinimumFee = value; }
        }
        //PXP-18232 Start
        public int HighRiskMonitoringFee
        {
            get { return m_HighRiskMonitoringFee; }
            set { m_HighRiskMonitoringFee = value; }
        }
        //PXP-18232 end
        public decimal WirelessPerTrans
        {
            get { return m_WirelessPerTrans; }
            set { m_WirelessPerTrans = value; }
        }
        public decimal WirelessServiceFee
        {
            get { return m_WirelessServiceFee; }
            set { m_WirelessServiceFee = value; }
        }
        public decimal ApplicationFee
        {
            get { return m_ApplicationFee; }
            set { m_ApplicationFee = value; }
        }
        public decimal AnnualFee
        {
            get { return m_AnnualFee; }
            set { m_AnnualFee = value; }
        }
        public decimal VoiceAuthFee
        {
            get { return m_VoiceAuthFee; }
            set { m_VoiceAuthFee = value; }
        }
        public decimal ReturnItemFee
        {
            get { return m_ReturnItemFee; }
            set { m_ReturnItemFee = value; }
        }
        public decimal ReservePercent
        {
            get { return m_ReservePercent; }
            set { m_ReservePercent = value; }
        }

        public decimal PCIFee
        {
            get { return m_PCIFee; }
            set { m_PCIFee = value; }
        }
        public decimal InterchangePlus
        {
            get { return m_InterchangePlus; }
            set { m_InterchangePlus = value; }
        }
        public decimal InterchangePerItem
        {
            get { return m_InterchangePerItem; }
            set { m_InterchangePerItem = value; }
        }
        public decimal CheckCardDiscountRate
        {
            get { return m_CheckCardDiscountRate; }
            set { m_CheckCardDiscountRate = value; }
        }
        public decimal CheckCardTransFee
        {
            get { return m_CheckCardTransFee; }
            set { m_CheckCardTransFee = value; }
        }
        public decimal GatewayMonthlyFee
        {
            get { return m_GatewayMonthlyFee; }
            set { m_GatewayMonthlyFee = value; }
        }
        public decimal GatewayTransFee
        {
            get { return m_GatewayTransFee; }
            set { m_GatewayTransFee = value; }
        }
        public decimal GatewaySetupFee
        {
            get { return m_GatewaySetupFee; }
            set { m_GatewaySetupFee = value; }
        }

        //Ani : START : PXP-6123

        public decimal ThirdPartyMonthlyFee
        {
            get { return m_ThirdPartyMonthlyFee; }
            set { m_ThirdPartyMonthlyFee = value; }
        }
        public decimal ThirdPartyTransFee
        {
            get { return m_ThirdPartyTransFee; }
            set { m_ThirdPartyTransFee = value; }
        }
        public decimal ThirdPartySetupFee
        {
            get { return m_ThirdPartySetupFee; }
            set { m_ThirdPartySetupFee = value; }
        }
        //Ani: END : PXP-6123
        public decimal FraudXPTransFee { get { return m_FraudXPTransFee; } set { m_FraudXPTransFee = value; } }
        public decimal FraudXPMonthlyFee { get { return m_FraudXPMonthlyFee; } set { m_FraudXPMonthlyFee = value; } }
        public decimal FraudXPSetupFee { get { return m_FraudXPSetupFee; } set { m_FraudXPSetupFee = value; } }
        public decimal DebitDiscount { get { return m_DebitDiscount; } set { m_DebitDiscount = value; } }

        public decimal CBMSMonthly1 { get { return m_CBMSMonthly1; } set { m_CBMSMonthly1 = value; } }
        public decimal CBMSMonthly2 { get { return m_CBMSMonthly2; } set { m_CBMSMonthly2 = value; } }
        public decimal CBMSSetupFee { get { return m_CBMSSetupFee; } set { m_CBMSSetupFee = value; } }

        public bool PLEnabled { get { return m_PLEnabled; } set { m_PLEnabled = value; } }
        public string AgentEmail { get { return m_AgentEmail; } set { m_AgentEmail = value; } }
        public string MerchantClosureCodeUID { get { return m_MerchantClosureCodeUID; } set { m_MerchantClosureCodeUID = value; } }
        public string ReleaseMethodUID { get { return m_ReleaseMethodUID; } set { m_ReleaseMethodUID = value; } }
        public string PLCompanyName { get { return m_PLCompanyName; } set { m_PLCompanyName = value; } }
        public string PLLogo { get { return m_PLLogo; } set { m_PLLogo = value; } }
        public string PLEmail { get { return m_PLEmail; } set { m_PLEmail = value; } }
        public string PLWebsite { get { return m_PLWebsite; } set { m_PLWebsite = value; } }
        public string PLPhone { get { return m_PLPhone; } set { m_PLPhone = value; } }
        public string NamePhoneVerification { get { return m_NamePhoneVerification; } set { m_NamePhoneVerification = value; } }
        public string NameAddressTINVerification { get { return m_NameAddressTINVerification; } set { m_NameAddressTINVerification = value; } }
        public string AddressSSNVerification { get { return m_AddressSSNVerification; } set { m_AddressSSNVerification = value; } }
        public string BVIVerifcation { get { return m_BVIVerifcation; } set { m_BVIVerifcation = value; } }
        public string InstantIDRiskCode { get { return m_InstantIDRiskCode; } set { m_InstantIDRiskCode = value; } }
        public string NegativeConsumer { get { return m_NegativeConsumer; } set { m_NegativeConsumer = value; } }
        public string DandB { get { return m_DandB; } set { m_DandB = value; } }
        public string DelaysApproved { get { return m_DelaysApproved; } set { m_DelaysApproved = value; } }
        public int DaysHoldTypeID { get { return m_DaysHoldTypeID; } set { m_DaysHoldTypeID = value; } }
        public int PCILevel { get { return m_PCILevel; } set { m_PCILevel = value; } }
        public bool MonthendApproved { get { return m_MonthendApproved; } set { m_MonthendApproved = value; } }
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
        public string HostUserName
        {
            get { return m_HostUserName; }
            set { m_HostUserName = value; }
        }
        public string HostPassword
        {
            get { return m_HostPassword; }
            set { m_HostPassword = value; }
        }
        public bool RequiredName
        {
            get { return m_RequiredName; }
            set { m_RequiredName = value; }
        }
        public bool RequiredAddress
        {
            get { return m_RequiredAddress; }
            set { m_RequiredAddress = value; }
        }
        public bool RequiredCity
        {
            get { return m_RequiredCity; }
            set { m_RequiredCity = value; }
        }
        public bool RequiredState
        {
            get { return m_RequiredState; }
            set { m_RequiredState = value; }
        }
        public bool RequiredZipcode
        {
            get { return m_RequiredZipcode; }
            set { m_RequiredZipcode = value; }
        }
        public bool RequiredCountry
        {
            get { return m_RequiredCountry; }
            set { m_RequiredCountry = value; }
        }
        public bool RequiredPhone
        {
            get { return m_RequiredPhone; }
            set { m_RequiredPhone = value; }
        }
        public bool RequiredEmail
        {
            get { return m_RequiredEmail; }
            set { m_RequiredEmail = value; }
        }
        public bool RequiredIP
        {
            get { return m_RequiredIP; }
            set { m_RequiredIP = value; }
        }
        public bool RequiredCVV
        {
            get { return m_RequiredCVV; }
            set { m_RequiredCVV = value; }
        }

        public bool RequiredReferenceNo { get { return m_RequiredReferenceNo; } set { m_RequiredReferenceNo = value; } }
        public bool RequiredOrderDesc { get { return m_RequiredOrderDesc; } set { m_RequiredOrderDesc = value; } }
        public bool RequiredPurchaseNo { get { return m_RequiredPurchaseNo; } set { m_RequiredPurchaseNo = value; } }
        public bool RequiredShippingAmt { get { return m_RequiredShippingAmt; } set { m_RequiredShippingAmt = value; } }
        public bool RequiredTaxAmt { get { return m_RequiredTaxAmt; } set { m_RequiredTaxAmt = value; } }
        public bool RequiredMDF1 { get { return m_RequiredMDF1; } set { m_RequiredMDF1 = value; } }
        public bool RequiredMDF2 { get { return m_RequiredMDF2; } set { m_RequiredMDF2 = value; } }
        public bool RequiredMDF3 { get { return m_RequiredMDF3; } set { m_RequiredMDF3 = value; } }
        public bool RequiredMDF4 { get { return m_RequiredMDF4; } set { m_RequiredMDF4 = value; } }
        public bool RequiredMDF5 { get { return m_RequiredMDF5; } set { m_RequiredMDF5 = value; } }
        public bool RequiredMDF6 { get { return m_RequiredMDF6; } set { m_RequiredMDF6 = value; } }
        public bool RequiredMDF7 { get { return m_RequiredMDF7; } set { m_RequiredMDF7 = value; } }
        public bool RequiredMDF8 { get { return m_RequiredMDF8; } set { m_RequiredMDF8 = value; } }
        public bool RequiredMDF9 { get { return m_RequiredMDF9; } set { m_RequiredMDF9 = value; } }
        public bool RequiredMDF10 { get { return m_RequiredMDF10; } set { m_RequiredMDF10 = value; } }
        public bool RequiredMDF11 { get { return m_RequiredMDF11; } set { m_RequiredMDF11 = value; } }
        public bool RequiredMDF12 { get { return m_RequiredMDF12; } set { m_RequiredMDF12 = value; } }
        public bool RequiredMDF13 { get { return m_RequiredMDF13; } set { m_RequiredMDF13 = value; } }
        public bool RequiredMDF14 { get { return m_RequiredMDF14; } set { m_RequiredMDF14 = value; } }
        public bool RequiredMDF15 { get { return m_RequiredMDF15; } set { m_RequiredMDF15 = value; } }
        public bool RequiredMDF16 { get { return m_RequiredMDF16; } set { m_RequiredMDF16 = value; } }
        public bool RequiredMDF17 { get { return m_RequiredMDF17; } set { m_RequiredMDF17 = value; } }
        public bool RequiredMDF18 { get { return m_RequiredMDF18; } set { m_RequiredMDF18 = value; } }
        public bool RequiredMDF19 { get { return m_RequiredMDF19; } set { m_RequiredMDF19 = value; } }
        public bool RequiredMDF20 { get { return m_RequiredMDF20; } set { m_RequiredMDF20 = value; } }
        public bool DisplayAddress { get { return m_DisplayAddress; } set { m_DisplayAddress = value; } }
        public bool DisplayCity { get { return m_DisplayCity; } set { m_DisplayCity = value; } }
        public bool DisplayCountry { get { return m_DisplayCountry; } set { m_DisplayCountry = value; } }
        public bool DisplayCVV { get { return m_DisplayCVV; } set { m_DisplayCVV = value; } }
        public bool DisplayEmail { get { return m_DisplayEmail; } set { m_DisplayEmail = value; } }
        public bool DisplayIP { get { return m_DisplayIP; } set { m_DisplayIP = value; } }
        public bool DisplayName { get { return m_DisplayName; } set { m_DisplayName = value; } }
        public bool DisplayPhone { get { return m_DisplayPhone; } set { m_DisplayPhone = value; } }
        public bool DisplayState { get { return m_DisplayState; } set { m_DisplayState = value; } }
        public bool DisplayZipcode { get { return m_DisplayZipcode; } set { m_DisplayZipcode = value; } }
        public bool DisplayReferenceNo { get { return m_DisplayReferenceNo; } set { m_DisplayReferenceNo = value; } }
        public bool DisplayOrderDesc { get { return m_DisplayOrderDesc; } set { m_DisplayOrderDesc = value; } }
        public bool DisplayPurchaseNo { get { return m_DisplayPurchaseNo; } set { m_DisplayPurchaseNo = value; } }
        public bool DisplayShippingAmt { get { return m_DisplayShippingAmt; } set { m_DisplayShippingAmt = value; } }
        public bool DisplayTaxAmt { get { return m_DisplayTaxAmt; } set { m_DisplayTaxAmt = value; } }
        public bool DisplayMDF1 { get { return m_DisplayMDF1; } set { m_DisplayMDF1 = value; } }
        public bool DisplayMDF2 { get { return m_DisplayMDF2; } set { m_DisplayMDF2 = value; } }
        public bool DisplayMDF3 { get { return m_DisplayMDF3; } set { m_DisplayMDF3 = value; } }
        public bool DisplayMDF4 { get { return m_DisplayMDF4; } set { m_DisplayMDF4 = value; } }
        public bool DisplayMDF5 { get { return m_DisplayMDF5; } set { m_DisplayMDF5 = value; } }
        public bool DisplayMDF6 { get { return m_DisplayMDF6; } set { m_DisplayMDF6 = value; } }
        public bool DisplayMDF7 { get { return m_DisplayMDF7; } set { m_DisplayMDF7 = value; } }
        public bool DisplayMDF8 { get { return m_DisplayMDF8; } set { m_DisplayMDF8 = value; } }
        public bool DisplayMDF9 { get { return m_DisplayMDF9; } set { m_DisplayMDF9 = value; } }
        public bool DisplayMDF10 { get { return m_DisplayMDF10; } set { m_DisplayMDF10 = value; } }
        public bool DisplayMDF11 { get { return m_DisplayMDF11; } set { m_DisplayMDF11 = value; } }
        public bool DisplayMDF12 { get { return m_DisplayMDF12; } set { m_DisplayMDF12 = value; } }
        public bool DisplayMDF13 { get { return m_DisplayMDF13; } set { m_DisplayMDF13 = value; } }
        public bool DisplayMDF14 { get { return m_DisplayMDF14; } set { m_DisplayMDF14 = value; } }
        public bool DisplayMDF15 { get { return m_DisplayMDF15; } set { m_DisplayMDF15 = value; } }
        public bool DisplayMDF16 { get { return m_DisplayMDF16; } set { m_DisplayMDF16 = value; } }
        public bool DisplayMDF17 { get { return m_DisplayMDF17; } set { m_DisplayMDF17 = value; } }
        public bool DisplayMDF18 { get { return m_DisplayMDF18; } set { m_DisplayMDF18 = value; } }
        public bool DisplayMDF19 { get { return m_DisplayMDF19; } set { m_DisplayMDF19 = value; } }
        public bool DisplayMDF20 { get { return m_DisplayMDF20; } set { m_DisplayMDF20 = value; } }
        public string NameMDF1 { get { return m_NameMDF1; } set { m_NameMDF1 = value; } }
        public string NameMDF2 { get { return m_NameMDF2; } set { m_NameMDF2 = value; } }
        public string NameMDF3 { get { return m_NameMDF3; } set { m_NameMDF3 = value; } }
        public string NameMDF4 { get { return m_NameMDF4; } set { m_NameMDF4 = value; } }
        public string NameMDF5 { get { return m_NameMDF5; } set { m_NameMDF5 = value; } }
        public string NameMDF6 { get { return m_NameMDF6; } set { m_NameMDF6 = value; } }
        public string NameMDF7 { get { return m_NameMDF7; } set { m_NameMDF7 = value; } }
        public string NameMDF8 { get { return m_NameMDF8; } set { m_NameMDF8 = value; } }
        public string NameMDF9 { get { return m_NameMDF9; } set { m_NameMDF9 = value; } }
        public string NameMDF10 { get { return m_NameMDF10; } set { m_NameMDF10 = value; } }
        public string NameMDF11 { get { return m_NameMDF11; } set { m_NameMDF11 = value; } }
        public string NameMDF12 { get { return m_NameMDF12; } set { m_NameMDF12 = value; } }
        public string NameMDF13 { get { return m_NameMDF13; } set { m_NameMDF13 = value; } }
        public string NameMDF14 { get { return m_NameMDF14; } set { m_NameMDF14 = value; } }
        public string NameMDF15 { get { return m_NameMDF15; } set { m_NameMDF15 = value; } }
        public string NameMDF16 { get { return m_NameMDF16; } set { m_NameMDF16 = value; } }
        public string NameMDF17 { get { return m_NameMDF17; } set { m_NameMDF17 = value; } }
        public string NameMDF18 { get { return m_NameMDF18; } set { m_NameMDF18 = value; } }
        public string NameMDF19 { get { return m_NameMDF19; } set { m_NameMDF19 = value; } }
        public string NameMDF20 { get { return m_NameMDF20; } set { m_NameMDF20 = value; } }
        public bool DisplayShippingInfo { get { return m_DisplayShippingInfo; } set { m_DisplayShippingInfo = value; } }

        //public string AVSDeclineCodes
        //{
        //    get { return m_AVSDeclineCodes; }
        //    set { m_AVSDeclineCodes = value; }
        //}
        //public string CVVDeclineCodes
        //{
        //    get { return m_CVVDeclineCodes; }
        //    set { m_CVVDeclineCodes = value; }
        //}
        //public bool DuplicateCheck
        //{
        //    get { return m_DuplicateCheck; }
        //    set { m_DuplicateCheck = value; }
        //}
        //public int DuplicateThreshold
        //{
        //    get { return m_DuplicateThreshold; }
        //    set { m_DuplicateThreshold = value; }
        //}
        public bool OverrideDuplicateCheck
        {
            get { return m_OverrideDuplicateCheck; }
            set { m_OverrideDuplicateCheck = value; }
        }
        public bool OverrideRequiredFields
        {
            get { return m_OverrideRequiredFields; }
            set { m_OverrideRequiredFields = value; }
        }
        public bool OverrideAVS
        {
            get { return m_OverrideAVS; }
            set { m_OverrideAVS = value; }
        }
        public bool OverrideCVV2
        {
            get { return m_OverrideCVV2; }
            set { m_OverrideCVV2 = value; }
        }

        public string PostAddress1
        {
            get { return this.m_PostAddress1; }
            set { this.m_PostAddress1 = value; }
        }
        public string PostAddress2
        {
            get { return this.m_PostAddress2; }
            set { this.m_PostAddress2 = value; }
        }
        public int PostAddressActive
        {
            get { return this.m_PostAddressActive; }
            set { this.m_PostAddressActive = value; }
        }
        //public bool IsPrepaidCard
        //{
        //    get { return this.m_IsPrepaidCard; }
        //    set { this.m_IsPrepaidCard = value; }
        //}
        public bool MeritusDeclineRule
        {
            get { return m_MeritusDeclineRule; }
            set { m_MeritusDeclineRule = value; }
        }
        public bool ShowMeritusDeclineRule
        {
            get { return m_ShowMeritusDeclineRule; }
            set { m_ShowMeritusDeclineRule = value; }
        }
        public string URLReferrer
        {
            get { return this.m_URLReferrer; }
            set { this.m_URLReferrer = value; }
        }
        public bool URLReferrerValidate
        {
            get { return this.m_URLReferrerValidate; }
            set { this.m_URLReferrerValidate = value; }
        }
        public string HostIPAddress
        {
            get { return this.m_HostIPAddress; }
            set { this.m_HostIPAddress = value; }
        }
        public bool HostIPAddressValidate
        {
            get { return this.m_HostIPAddressValidate; }
            set { this.m_HostIPAddressValidate = value; }
        }
        public string URLPostback
        {
            get { return this.m_URLPostback; }
            set { this.m_URLPostback = value; }
        }
        public bool ReceiptEmailCustomer
        {
            get { return m_ReceiptEmailCustomer; }
            set { m_ReceiptEmailCustomer = value; }
        }
        public bool ReceiptEmailMerchant
        {
            get { return m_ReceiptEmailMerchant; }
            set { m_ReceiptEmailMerchant = value; }
        }
        public string DeviceCheckOptions
        {
            get { return m_DeviceCheckOptions; }
            set { m_DeviceCheckOptions = value; }
        }
        //public bool EnableDeviceBlocking
        //{
        //    get { return m_EnableDeviceBlocking; }
        //    set { m_EnableDeviceBlocking = value; }
        //}

        public string DeviceDeclineCodes
        {
            get { return m_DeviceDeclineCodes; }
            set { m_DeviceDeclineCodes = value; }
        }

        public int HighTicketDeviceThreshold
        {
            get { return m_HighTicketDeviceThreshold; }
            set { m_HighTicketDeviceThreshold = value; }
        }

        public string IPGeoCheckOptions
        {
            get { return m_IPGeoCheckOptions; }
            set { m_IPGeoCheckOptions = value; }
        }

        public bool TransProxy
        {
            get { return m_TransProxy; }
            set { m_TransProxy = value; }
        }

        public int Score
        {
            get { return m_Score; }
            set { m_Score = value; }
        }
        public int RiskScore
        {
            get { return m_RiskScore; }
            set { m_RiskScore = value; }
        }

        public int HighTicketIPGeoThreshold
        {
            get { return m_HighTicketIPGeoThreshold; }
            set { m_HighTicketIPGeoThreshold = value; }
        }

        public string Classification
        {
            get { return m_Classification; }
            set { m_Classification = value; }
        }

        public bool EnableWebsiteMonitoring
        {
            get { return m_EnableWebsiteMonitoring; }
            set { m_EnableWebsiteMonitoring = value; }
        }

        public int TCID
        {
            get { return m_TCID; }
            set { m_TCID = value; }
        }

        public IList<TermsCondition> TermsConditions
        {
            get { return m_TermsConditions; }
            set { m_TermsConditions = value; }
        }

        public IDictionary<string, WebsiteURL> WebsiteURL
        {
            get { return m_WebsiteURL; }
            set { m_WebsiteURL = value; }
        }

        public string ReasonForDecline
        {
            get { return m_ReasonForDecline; }
            set { m_ReasonForDecline = value; }
        }

        public string MultiAccLinkInfo
        {
            get { return m_MultiAccLinkInfo; }
            set { m_MultiAccLinkInfo = value; }
        }

        public bool VTCardSwiper
        {
            get { return m_VTCardSwiper; }
            set { m_VTCardSwiper = value; }
        }

        public bool UWMultOverride
        {
            get { return m_UWMultOverride; }
            set { m_UWMultOverride = value; }
        }

        public bool AdvPymtAgreement
        {
            get { return m_AdvPymtAgreement; }
            set { m_AdvPymtAgreement = value; }
        }

        public bool CrossCorpGty
        {
            get { return m_CrossCorpGty; }
            set { m_CrossCorpGty = value; }
        }

        public bool MultiAccLink
        {
            get { return m_MultiAccLink; }
            set { m_MultiAccLink = value; }
        }

        public string FraudXPSubscribedBy { get { return m_FraudXPSubscribedBy; } set { m_FraudXPSubscribedBy = value; } }

        public DateTime FraudXPSubscriberDate { get { return m_FraudXPSubscriberDate; } set { m_FraudXPSubscriberDate = value; } }

        public bool FraudXPOn { get { return m_FraudXPOn; } set { m_FraudXPOn = value; } }

        public bool UploadBatch { get { return m_UploadBatch; } set { m_UploadBatch = value; } }

        public string MerchantTag
        {
            get { return m_MerchantTag; }
            set { m_MerchantTag = value; }
        }

        public string ETCTypeUID
        {
            get { return m_ETCTypeUID; }
            set { m_ETCTypeUID = value; }
        }

        public string TrainingBy
        {
            get { return m_TrainingBy; }
            set { m_TrainingBy = value; }
        }

        public DateTime TrainingDate
        {
            get { return m_TrainingDate; }
            set { m_TrainingDate = value; }
        }

        public bool NoEquipment
        {
            get { return m_NoEquipment; }
            set { m_NoEquipment = value; }
        }

        public bool WelcomeKitSent
        {
            get { return m_WelcomeKitSent; }
            set { m_WelcomeKitSent = value; }
        }

        public bool QAPerformed
        {
            get { return m_QAPerformed; }
            set { m_QAPerformed = value; }
        }

        public bool ConditionalApproval
        {
            get { return m_ConditionalApproval; }
            set { m_ConditionalApproval = value; }
        }

        public bool ConditionalApprovalAP
        {
            get { return m_ConditionalApprovalAP; }
            set { m_ConditionalApprovalAP = value; }
        }

        public DateTime ConditionalDueDate
        {
            get { return m_ConditionalDueDate; }
            set { m_ConditionalDueDate = value; }
        }

        public IDictionary<int, AgentAlerts> AgentAlerts
        {
            get { return m_AgentAlerts; }
            set { m_AgentAlerts = value; }
        }

        public bool HasConditions
        {
            get { return m_HasConditions; }
            set { m_HasConditions = value; }
        }

        public string NotificationEmails
        {
            get { return m_NotificationEmails; }
            set { m_NotificationEmails = value; }
        }

        public bool InvoiceSystemOn
        {
            get { return m_InvoiceSystemOn; }
            set { m_InvoiceSystemOn = value; }
        }

        public decimal MonthlyProfit
        {
            get { return m_MonthlyProfit; }
            set { m_MonthlyProfit = value; }
        }

        public bool AllowCredits
        {
            get { return m_AllowCredits; }
            set { m_AllowCredits = value; }
        }

        public bool AllowSales
        {
            get { return m_AllowSales; }
            set { m_AllowSales = value; }
        }
        /// <summary>
        /// Fady Massoud 03-02-2021
        /// PXP-16276
        /// </summary>
        bool m_AllowAmount = false;
        public bool AllowAmount
        {
            get { return m_AllowAmount; }
            set { m_AllowAmount = value; }
        }
        /// <summary>
        /// Fady Massoud 03-02-2021
        /// PXP-16276
        /// </summary>
        decimal m_MinAllowedAmount = default(decimal);
        public decimal MinAllowedAmount
        {
            get { return m_MinAllowedAmount; }
            set { m_MinAllowedAmount = value; }
        }

        public string Bank
        {
            get { return m_Bank; }
            set { m_Bank = value; }
        }

        public bool FirstTeam
        {
            get { return m_FirstTeam; }
            set { m_FirstTeam = value; }
        }

        public string FirstTeamNotes
        {
            get { return m_FirstTeamNotes; }
            set { m_FirstTeamNotes = value; }
        }

        public int ParentID
        {
            get { return m_ParentID; }
            set { m_ParentID = value; }
        }

        public string Tsys_MerchantNumber { get { return m_Tsys_MerchantNumber; } set { m_Tsys_MerchantNumber = value; } }

        public string Tsys_AcquirerBin { get { return m_Tsys_AcquirerBin; } set { m_Tsys_AcquirerBin = value; } }

        public string Tsys_StoreNumber { get { return m_Tsys_StoreNumber; } set { m_Tsys_StoreNumber = value; } }

        public string Tsys_LocationNumber { get { return m_Tsys_LocationNumber; } set { m_Tsys_LocationNumber = value; } }

        public string Tsys_TerminalNumber { get { return m_Tsys_TerminalNumber; } set { m_Tsys_TerminalNumber = value; } }

        public string Tsys_AgentBank { get { return m_Tsys_AgentBank; } set { m_Tsys_AgentBank = value; } }

        public string Tsys_AgentChain { get { return m_Tsys_AgentChain; } set { m_Tsys_AgentChain = value; } }

        /// <summary>
        /// AhmerBashir 16-03-2026
        /// DM-7315
        /// </summary>
        public string Tsys_TID { get { return m_Tsys_TID; } set { m_Tsys_TID = value; } }

        public bool MediaFunding
        {
            get { return m_MediaFunding; }
            set { m_MediaFunding = value; }
        }

        public string URLSilentPost { get { return m_URLSilentPost; } set { m_URLSilentPost = value; } }

        public string SearchField { get { return m_SearchField; } set { m_SearchField = value; } }

        public decimal UpfrontReserve
        {
            get { return m_UpfrontReserve; }
            set { m_UpfrontReserve = value; }
        }

        public string OtherFeeName3
        {
            get { return m_OtherFeeName3; }
            set { m_OtherFeeName3 = value; }
        }

        public decimal OtherFeeAmount3
        {
            get { return m_OtherFeeAmount3; }
            set { m_OtherFeeAmount3 = value; }
        }

        public string OtherFeeName4
        {
            get { return m_OtherFeeName4; }
            set { m_OtherFeeName4 = value; }
        }

        public decimal OtherFeeAmount4
        {
            get { return m_OtherFeeAmount4; }
            set { m_OtherFeeAmount4 = value; }
        }

        /// <summary>
        /// A Merchant may have a list of configurations to retry recurring transactions if they fail.
        /// </summary>
        private List<BillRetry> m_BillRetryList = null;
        public List<BillRetry> BillRetryList
        {
            get { return m_BillRetryList; }
            set { m_BillRetryList = value; }
        }

        /// <summary>
        /// After BillRetries have all failed, a list of BillRetryActions get executed if configured.
        /// A Merchant may have a list of BillRetryActions.
        /// </summary>
        private List<BillRetryAction> m_BillRetryActionList = null;
        public List<BillRetryAction> BillRetryActionList
        {
            get { return m_BillRetryActionList; }
            set { m_BillRetryActionList = value; }
        }

        /// <summary>
        /// These Decline Codes pertain to Bill Retries for recurring payments.
        /// Bill Retries only get executed if the ResponseCode equals one of the Merchant's Decline Codes
        /// e.g.: If Recurring Payment comes back as NSF, only if the Merchant subscribed to CC's NSF Decline Code, will we retry the billing.
        /// </summary>
        private List<DeclineCode> m_BillRetryDeclineCodes = null;
        public List<DeclineCode> BillRetryDeclineCodes
        {
            get { return m_BillRetryDeclineCodes; }
            set { m_BillRetryDeclineCodes = value; }
        }

        /// <summary>
        /// ReccurringLog tracks each transaction that has been tried. Whether it succeeds or fails.
        /// A Merchant may have a list of Transactions that are billed on a recurring schedule.
        /// </summary>
        private List<RecurringLog> m_RecurringLogList = null;
        public List<RecurringLog> RecurringLogList
        {
            get { return m_RecurringLogList; }
            set { m_RecurringLogList = value; }
        }

        private List<Contact> m_ContactList = null;
        public List<Contact> ContactList
        {
            get
            {
                return m_ContactList;
            }
            set
            {
                m_ContactList = value;
            }
        }

        private IDictionary<string, FXPMerchantFilter> m_FraudFilters = new Dictionary<string, FXPMerchantFilter>();
        public IDictionary<string, FXPMerchantFilter> FraudFilters
        {
            get { return m_FraudFilters; }
        }

        private List<FXPRuleSet> _FXPRuleSets = new List<FXPRuleSet>();
        public List<FXPRuleSet> FXPRuleSets
        {
            get { return this._FXPRuleSets; }
        }

        /// <summary>
        /// gets only filters that are associated with ACH transactions
        /// </summary>
        public List<FXPRuleSet> ACHRuleSets
        {
            get
            {
                List<FXPRuleSet> achRuleSets = this._FXPRuleSets.FindAll(t => t.FXPRules.Count(p => p.PaymentType == FraudXPPaymentType.ACH) > 0).ToList<FXPRuleSet>();
                return achRuleSets;
            }
        }

        private FXPSetting _FraudXPSetting = new FXPSetting();
        public FXPSetting FraudXPSetting
        {
            get { return this._FraudXPSetting; }
        }

        private List<MerchantCardCurrency> _AvailableCardCurrencies = new List<MerchantCardCurrency>();
        public List<MerchantCardCurrency> AvailableCardCurrencies
        {
            get { return this._AvailableCardCurrencies; }
        }

        public string GatewayMode
        {
            get
            {
                switch (this.GatewayModeUID.ToUpper())
                {
                    case Constants.GATEWAY_MODE_TEST:
                        return "TEST";

                    case Constants.GATEWAY_MODE_LIVE:
                        return "LIVE";

                    default:
                        return string.Empty;
                }
            }
        }

        private Platform _AuthPlatform;

        public Platform AuthPlatform
        {
            get
            {
                return this._AuthPlatform;
            }
            set
            {
                this._AuthPlatform = value;
            }
        }

        private string _DivisionNumber = "";

        /// <summary>
        /// get/set: Compass Platform specific field. Used to retrieve the Merchant info on the First Data side.
        /// This field is absolutely REQUIRED if the merchant is processing transaction on Compass for authorizations
        /// and/or settlement. This field is A.K.A. External Number on First Data's POS Management Web app
        /// </summary>
        public string DivisionNumber
        {
            get
            {
                return this._DivisionNumber;
            }
            set
            {
                this._DivisionNumber = value;
            }
        }

        public bool L2L3Data
        {
            get;
            set;
        }

        private int m_PricingTypeID;
        public int PricingTypeID
        {
            get
            {
                return this.m_PricingTypeID;
            }
            set
            {
                this.m_PricingTypeID = value;
            }
        }


        public bool CBRefundOn { get; set; }


        public int ChainID
        {
            get;
            set;
        }

        public bool AccountUpdaterOn
        {
            get
            {
                return this._AccountUpdaterOn;
            }
            set
            {
                this._AccountUpdaterOn = value;
            }
        }

        string m_ReasonForWithdrawn = string.Empty;
        public string ReasonForWithdrawn
        {
            get { return m_ReasonForWithdrawn; }
            set { m_ReasonForWithdrawn = value; }
        }

        public int RiskStatus
        {
            get { return m_RiskStatus; }
            set { m_RiskStatus = value; }
        }

        /// <summary>
        /// DM-2403 Emanuel Tellez
        /// </summary>
        public int CRMID
        {
            get;
            set;
        }

        //DM-2957 ini
        public decimal RDRTransFee
        {
            get { return m_RDRTransFee; }
            set { m_RDRTransFee = value; }
        }
        public decimal RDRMonthlyFee
        {
            get { return m_RDRMonthlyFee; }
            set { m_RDRMonthlyFee = value; }
        }
        public decimal RDRSetupFee
        {
            get { return m_RDRSetupFee; }
            set { m_RDRSetupFee = value; }
        }
        public decimal RDRHandlingFee
        {
            get { return m_RDRHandlingFee; }
            set { m_RDRHandlingFee = value; }
        }
        public bool RDRTransWaived
        {
            get { return m_RDRTransWaived; }
            set { m_RDRTransWaived = value; }
        }
        public bool RDRMonthlyWaived
        {
            get { return m_RDRMonthlyWaived; }
            set { m_RDRMonthlyWaived = value; }
        }
        public bool RDRSetupWaived
        {
            get { return m_RDRSetupWaived; }
            set { m_RDRSetupWaived = value; }
        }
        public bool RDRHandlingWaived
        {
            get { return m_RDRHandlingWaived; }
            set { m_RDRHandlingWaived = value; }
        }
        //DM-2957 end
        #endregion
        public bool IsRDRSubscribed
        {
            get { return m_IsRDRSubscribed; }
            set { m_IsRDRSubscribed = value; }
        }
        //DM-2947
        public bool IsRDRChecked
        {
            get { return m_IsRDRChecked; }
            set { m_IsRDRChecked = value; }
        }
        //DM-4606 .- Propertie
        public bool DisableRDRVerifi
        {
            get { return m_DisableSendRDRVerifi; }
            set { m_DisableSendRDRVerifi = value; }
        }
        #region Methods

        public string GetChangedValues()
        {
            if (this.MerchantAppClone == null)
                return null;


            StringBuilder sb = new StringBuilder();

            sb.Append(this.LogIfDifferent("ReceiptEmailCustomer", this.MerchantAppClone.ReceiptEmailCustomer, this.ReceiptEmailCustomer));
            sb.Append(this.LogIfDifferent("ReceiptEmailMerchant", this.MerchantAppClone.ReceiptEmailMerchant, this.ReceiptEmailMerchant));

            sb.Append(this.LogIfDifferent("RequiredName", this.MerchantAppClone.RequiredName, this.RequiredName));
            sb.Append(this.LogIfDifferent("DisplayName", this.MerchantAppClone.DisplayName, this.DisplayName));
            sb.Append(this.LogIfDifferent("RequiredAddress", this.MerchantAppClone.RequiredAddress, this.RequiredAddress));
            sb.Append(this.LogIfDifferent("DisplayAddress", this.MerchantAppClone.DisplayAddress, this.DisplayAddress));
            sb.Append(this.LogIfDifferent("RequiredCity", this.MerchantAppClone.RequiredCity, this.RequiredCity));
            sb.Append(this.LogIfDifferent("DisplayCity", this.MerchantAppClone.DisplayCity, this.DisplayCity));
            sb.Append(this.LogIfDifferent("RequiredState", this.MerchantAppClone.RequiredState, this.RequiredState));
            sb.Append(this.LogIfDifferent("DisplayState", this.MerchantAppClone.DisplayState, this.DisplayState));
            sb.Append(this.LogIfDifferent("RequiredZipcode", this.MerchantAppClone.RequiredZipcode, this.RequiredZipcode));
            sb.Append(this.LogIfDifferent("DisplayZipcode", this.MerchantAppClone.DisplayZipcode, this.DisplayZipcode));
            sb.Append(this.LogIfDifferent("RequiredCountry", this.MerchantAppClone.RequiredCountry, this.RequiredCountry));
            sb.Append(this.LogIfDifferent("DisplayCountry", this.MerchantAppClone.DisplayCountry, this.DisplayCountry));
            sb.Append(this.LogIfDifferent("RequiredPhone", this.MerchantAppClone.RequiredPhone, this.RequiredPhone));
            sb.Append(this.LogIfDifferent("DisplayPhone", this.MerchantAppClone.DisplayPhone, this.DisplayPhone));
            sb.Append(this.LogIfDifferent("RequiredEmail", this.MerchantAppClone.RequiredEmail, this.RequiredEmail));
            sb.Append(this.LogIfDifferent("DisplayEmail", this.MerchantAppClone.DisplayEmail, this.DisplayEmail));
            sb.Append(this.LogIfDifferent("RequiredCVV", this.MerchantAppClone.RequiredCVV, this.RequiredCVV));
            sb.Append(this.LogIfDifferent("DisplayCVV", this.MerchantAppClone.DisplayCVV, this.DisplayCVV));
            sb.Append(this.LogIfDifferent("RequiredIP", this.MerchantAppClone.RequiredIP, this.RequiredIP));

            sb.Append(this.LogIfDifferent("RequiredMDF1", this.MerchantAppClone.RequiredMDF1, this.RequiredMDF1));
            sb.Append(this.LogIfDifferent("DisplayMDF1", this.MerchantAppClone.DisplayMDF1, this.DisplayMDF1));
            sb.Append(this.LogIfDifferent("NameMDF1", this.MerchantAppClone.NameMDF1, this.NameMDF1));
            sb.Append(this.LogIfDifferent("RequiredMDF2", this.MerchantAppClone.RequiredMDF2, this.RequiredMDF2));
            sb.Append(this.LogIfDifferent("DisplayMDF2", this.MerchantAppClone.DisplayMDF2, this.DisplayMDF2));
            sb.Append(this.LogIfDifferent("NameMDF2", this.MerchantAppClone.NameMDF2, this.NameMDF2));
            sb.Append(this.LogIfDifferent("RequiredMDF3", this.MerchantAppClone.RequiredMDF3, this.RequiredMDF3));
            sb.Append(this.LogIfDifferent("DisplayMDF3", this.MerchantAppClone.DisplayMDF3, this.DisplayMDF3));
            sb.Append(this.LogIfDifferent("NameMDF3", this.MerchantAppClone.NameMDF3, this.NameMDF3));
            sb.Append(this.LogIfDifferent("RequiredMDF4", this.MerchantAppClone.RequiredMDF4, this.RequiredMDF4));
            sb.Append(this.LogIfDifferent("DisplayMDF4", this.MerchantAppClone.DisplayMDF4, this.DisplayMDF4));
            sb.Append(this.LogIfDifferent("NameMDF4", this.MerchantAppClone.NameMDF4, this.NameMDF4));
            sb.Append(this.LogIfDifferent("RequiredMDF5", this.MerchantAppClone.RequiredMDF5, this.RequiredMDF5));
            sb.Append(this.LogIfDifferent("DisplayMDF5", this.MerchantAppClone.DisplayMDF5, this.DisplayMDF5));
            sb.Append(this.LogIfDifferent("NameMDF5", this.MerchantAppClone.NameMDF5, this.NameMDF5));
            sb.Append(this.LogIfDifferent("RequiredMDF6", this.MerchantAppClone.RequiredMDF6, this.RequiredMDF6));
            sb.Append(this.LogIfDifferent("DisplayMDF6", this.MerchantAppClone.DisplayMDF6, this.DisplayMDF6));
            sb.Append(this.LogIfDifferent("NameMDF6", this.MerchantAppClone.NameMDF6, this.NameMDF6));
            sb.Append(this.LogIfDifferent("RequiredMDF7", this.MerchantAppClone.RequiredMDF7, this.RequiredMDF7));
            sb.Append(this.LogIfDifferent("DisplayMDF7", this.MerchantAppClone.DisplayMDF7, this.DisplayMDF7));
            sb.Append(this.LogIfDifferent("NameMDF7", this.MerchantAppClone.NameMDF7, this.NameMDF7));
            sb.Append(this.LogIfDifferent("RequiredMDF8", this.MerchantAppClone.RequiredMDF8, this.RequiredMDF8));
            sb.Append(this.LogIfDifferent("DisplayMDF8", this.MerchantAppClone.DisplayMDF8, this.DisplayMDF8));
            sb.Append(this.LogIfDifferent("NameMDF8", this.MerchantAppClone.NameMDF8, this.NameMDF8));
            sb.Append(this.LogIfDifferent("RequiredMDF9", this.MerchantAppClone.RequiredMDF9, this.RequiredMDF9));
            sb.Append(this.LogIfDifferent("DisplayMDF9", this.MerchantAppClone.DisplayMDF9, this.DisplayMDF9));
            sb.Append(this.LogIfDifferent("NameMDF9", this.MerchantAppClone.NameMDF9, this.NameMDF9));
            sb.Append(this.LogIfDifferent("RequiredMDF10", this.MerchantAppClone.RequiredMDF10, this.RequiredMDF10));
            sb.Append(this.LogIfDifferent("DisplayMDF10", this.MerchantAppClone.DisplayMDF10, this.DisplayMDF10));
            sb.Append(this.LogIfDifferent("NameMDF10", this.MerchantAppClone.NameMDF10, this.NameMDF10));
            sb.Append(this.LogIfDifferent("RequiredMDF11", this.MerchantAppClone.RequiredMDF11, this.RequiredMDF11));
            sb.Append(this.LogIfDifferent("DisplayMDF11", this.MerchantAppClone.DisplayMDF11, this.DisplayMDF11));
            sb.Append(this.LogIfDifferent("NameMDF11", this.MerchantAppClone.NameMDF11, this.NameMDF11));
            sb.Append(this.LogIfDifferent("RequiredMDF12", this.MerchantAppClone.RequiredMDF12, this.RequiredMDF12));
            sb.Append(this.LogIfDifferent("DisplayMDF12", this.MerchantAppClone.DisplayMDF12, this.DisplayMDF12));
            sb.Append(this.LogIfDifferent("NameMDF12", this.MerchantAppClone.NameMDF12, this.NameMDF12));
            sb.Append(this.LogIfDifferent("RequiredMDF13", this.MerchantAppClone.RequiredMDF13, this.RequiredMDF13));
            sb.Append(this.LogIfDifferent("DisplayMDF13", this.MerchantAppClone.DisplayMDF13, this.DisplayMDF13));
            sb.Append(this.LogIfDifferent("NameMDF13", this.MerchantAppClone.NameMDF13, this.NameMDF13));
            sb.Append(this.LogIfDifferent("RequiredMDF14", this.MerchantAppClone.RequiredMDF14, this.RequiredMDF14));
            sb.Append(this.LogIfDifferent("DisplayMDF14", this.MerchantAppClone.DisplayMDF14, this.DisplayMDF14));
            sb.Append(this.LogIfDifferent("NameMDF14", this.MerchantAppClone.NameMDF14, this.NameMDF14));
            sb.Append(this.LogIfDifferent("RequiredMDF15", this.MerchantAppClone.RequiredMDF15, this.RequiredMDF15));
            sb.Append(this.LogIfDifferent("DisplayMDF15", this.MerchantAppClone.DisplayMDF15, this.DisplayMDF15));
            sb.Append(this.LogIfDifferent("NameMDF15", this.MerchantAppClone.NameMDF15, this.NameMDF15));
            sb.Append(this.LogIfDifferent("RequiredMDF16", this.MerchantAppClone.RequiredMDF16, this.RequiredMDF16));
            sb.Append(this.LogIfDifferent("DisplayMDF16", this.MerchantAppClone.DisplayMDF16, this.DisplayMDF16));
            sb.Append(this.LogIfDifferent("NameMDF16", this.MerchantAppClone.NameMDF16, this.NameMDF16));
            sb.Append(this.LogIfDifferent("RequiredMDF17", this.MerchantAppClone.RequiredMDF17, this.RequiredMDF17));
            sb.Append(this.LogIfDifferent("DisplayMDF17", this.MerchantAppClone.DisplayMDF17, this.DisplayMDF17));
            sb.Append(this.LogIfDifferent("NameMDF17", this.MerchantAppClone.NameMDF17, this.NameMDF17));
            sb.Append(this.LogIfDifferent("RequiredMDF18", this.MerchantAppClone.RequiredMDF18, this.RequiredMDF18));
            sb.Append(this.LogIfDifferent("DisplayMDF18", this.MerchantAppClone.DisplayMDF18, this.DisplayMDF18));
            sb.Append(this.LogIfDifferent("NameMDF18", this.MerchantAppClone.NameMDF18, this.NameMDF18));
            sb.Append(this.LogIfDifferent("RequiredMDF19", this.MerchantAppClone.RequiredMDF19, this.RequiredMDF19));
            sb.Append(this.LogIfDifferent("DisplayMDF19", this.MerchantAppClone.DisplayMDF19, this.DisplayMDF19));
            sb.Append(this.LogIfDifferent("NameMDF19", this.MerchantAppClone.NameMDF19, this.NameMDF19));
            sb.Append(this.LogIfDifferent("RequiredMDF20", this.MerchantAppClone.RequiredMDF20, this.RequiredMDF20));
            sb.Append(this.LogIfDifferent("DisplayMDF20", this.MerchantAppClone.DisplayMDF20, this.DisplayMDF20));
            sb.Append(this.LogIfDifferent("NameMDF20", this.MerchantAppClone.NameMDF20, this.NameMDF20));

            sb.Append(this.LogIfDifferent("URLPostback", this.MerchantAppClone.URLPostback, this.URLPostback));
            sb.Append(this.LogIfDifferent("URLSilentPost", this.MerchantAppClone.URLSilentPost, this.URLSilentPost));
            sb.Append(this.LogIfDifferent("SearchField", this.MerchantAppClone.SearchField, this.SearchField));

            sb.Append(this.LogIfDifferent("RequiredReferenceNo", this.MerchantAppClone.RequiredReferenceNo, this.RequiredReferenceNo));
            sb.Append(this.LogIfDifferent("RequiredOrderDesc", this.MerchantAppClone.RequiredOrderDesc, this.RequiredOrderDesc));
            sb.Append(this.LogIfDifferent("RequiredPurchaseNo", this.MerchantAppClone.RequiredPurchaseNo, this.RequiredPurchaseNo));
            sb.Append(this.LogIfDifferent("RequiredShippingAmt", this.MerchantAppClone.RequiredShippingAmt, this.RequiredShippingAmt));
            sb.Append(this.LogIfDifferent("RequiredTaxAmt", this.MerchantAppClone.RequiredTaxAmt, this.RequiredTaxAmt));

            sb.Append(this.LogIfDifferent("DisplayReferenceNo", this.MerchantAppClone.DisplayReferenceNo, this.DisplayReferenceNo));
            sb.Append(this.LogIfDifferent("DisplayOrderDesc", this.MerchantAppClone.DisplayOrderDesc, this.DisplayOrderDesc));
            sb.Append(this.LogIfDifferent("DisplayPurchaseNo", this.MerchantAppClone.DisplayPurchaseNo, this.DisplayPurchaseNo));
            sb.Append(this.LogIfDifferent("DisplayShippingAmt", this.MerchantAppClone.DisplayShippingAmt, this.DisplayShippingAmt));
            sb.Append(this.LogIfDifferent("DisplayTaxAmt", this.MerchantAppClone.DisplayTaxAmt, this.DisplayTaxAmt));
            sb.Append(this.LogIfDifferent("DisplayShippingInfo", this.MerchantAppClone.DisplayShippingInfo, this.DisplayShippingInfo));

            //log changes for gateway mode
            sb.Append(this.LogIfDifferent("GatewayMode", this.MerchantAppClone.GatewayMode, this.GatewayMode));

            sb.Append(this.LogIfDifferent("CustomerServicePhone", this.MerchantAppClone.CustomerServicePhone, this.CustomerServicePhone));
            sb.Append(this.LogIfDifferent("CustomerServiceEmail", this.MerchantAppClone.CustomerServiceEmail, this.CustomerServiceEmail));
            sb.Append(this.LogIfDifferent("IsRolloverAccount", this.MerchantAppClone.IsRolloverAccount, this.IsRolloverAccount));
            //DM-5125
            sb.Append(this.LogIfDifferent("IsDMAllocation", this.MerchantAppClone.IsDMAllocation, this.IsDMAllocation));

            return sb.ToString();
        }

        protected string LogIfDifferent(string PropertyName, bool CloneValue, bool OriginalValue)
        {
            return this.LogIfDifferent(PropertyName, CloneValue.ToString(), OriginalValue.ToString());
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

        private void AddFilter(IDictionary<string, FXPMerchantFilter> collection, string key, FXPMerchantFilter fxp)
        {
            if (collection.ContainsKey(key))
            {
                //prevents hash collision, we'll just overwrite the previous filter. 
                //Theoretically, this should never happen unless there are duplicate
                //key names in the Fraud XP Filter table
                collection[key] = fxp;
            }
            else
            {
                collection.Add(key, fxp);
            }
        }

        public void AddFraudFilter(string key, FXPMerchantFilter fxp)
        {
            this.AddFilter(this.m_FraudFilters, key, fxp);
        }

        public Contact GetPrimaryContact()
        {
            Contact retC = null;

            if (this.ContactList != null)
            {
                foreach (Contact c in this.ContactList)
                {
                    if (c.IsPrimary)
                    {
                        retC = c;
                        break;
                    }
                }
            }

            return retC;
        }

        public bool HasAccessToPortal(string portalUID)
        {
            if (this.SubscribedPortals == null) { return false; }
            foreach (UserPortal x in this.SubscribedPortals)
            {
                if (x.PortalID == portalUID)
                {
                    if (x.Enabled)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool HasViewAccess(Dictionary<int, MerchantClass> merchantClass, User currentUser)
        {
            MerchantClass mc = null;

            mc = merchantClass.Where(c => c.Key == Convert.ToInt32(this.ID)).FirstOrDefault().Value;


            if (mc != null)
            {


                switch (mc.MerchantClassID)
                {
                    case 1: //Test
                        break;
                    default:
                        if (!mc.AuthorizedUsers.Contains(currentUser.UserName.ToUpper()))
                            return false;

                        break;

                }
            }

            return true;
        }

        #endregion

        public DateTime CancellationDate { get; set; }

        public int SalesForceID { get; set; }

        bool m_ACHGuardOn;
        public bool ACHGuardOn { get { return m_ACHGuardOn; } set { m_ACHGuardOn = value; } }


        decimal m_RegulatoryFee = 0;

        public decimal RegulatoryFee
        {
            get { return m_RegulatoryFee; }
            set { m_RegulatoryFee = value; }
        }

        decimal m_ACHGuardTransFee = 0;

        public decimal ACHGuardTransFee
        {
            get { return m_ACHGuardTransFee; }
            set { m_ACHGuardTransFee = value; }
        }

        decimal m_ACHGuardMonthlyFee = 0;

        public decimal ACHGuardMonthlyFee
        {
            get { return m_ACHGuardMonthlyFee; }
            set { m_ACHGuardMonthlyFee = value; }
        }

        decimal m_ACHGuardSetupFee = 0;

        public decimal ACHGuardSetupFee
        {
            get { return m_ACHGuardSetupFee; }
            set { m_ACHGuardSetupFee = value; }
        }

        //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
        decimal m_AUPerMatchFee = 0;

        public decimal AUPerMatchFee
        {
            get { return m_AUPerMatchFee; }
            set { m_AUPerMatchFee = value; }
        }
        //Ani:END: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]

        decimal m_AUTransFee = 0;

        public decimal AUTransFee
        {
            get { return m_AUTransFee; }
            set { m_AUTransFee = value; }
        }

        decimal m_AUTransFeePercent = 0;

        public decimal AUTransFeePercent
        {
            get { return m_AUTransFeePercent; }
            set { m_AUTransFeePercent = value; }
        }

        decimal m_AUMonthlyFee = 0;

        public decimal AUMonthlyFee
        {
            get { return m_AUMonthlyFee; }
            set { m_AUMonthlyFee = value; }
        }

        decimal m_AUSetupFee = 0;

        public decimal AUSetupFee
        {
            get { return m_AUSetupFee; }
            set { m_AUSetupFee = value; }
        }

        public int DeclineReasonID { get; set; }

        public bool AllowDescriptorOverride { get; set; }

        public string Currency { get; set; }
        public string BankCurrency { get; set; }

        public long FMAID
        {
            set
            {
                this._FMAID = value;
            }
            get
            {
                return this._FMAID;
            }
        }

        private MerchantAccountFee _AccountFee = null;

        public MerchantAccountFee AccountFee
        {
            get;
            set;
        }

        public MerchantProcessingFee MerchantProcessingFee { get; set; }

        //default merchant brand to Meritus because we may have other Meritus portals that may create
        //merchant apps and if they do, we want them to automatically assign the brand to Meritus. 
        //Optimal merchants will be created in Zeus and the user will have a drop down to select the
        //required merchant brand value
        private MerchantBrand _Brand = MerchantBrand.Meritus;

        /// <summary>
        /// THE attribute that determines whether a merchant is a Meritus or Optimal merchant. Use this
        /// attribute to run any merchant brand specific logic but do not update this property. this
        /// property must only be set when inserting a merchant app to PrimusPayments or set when
        /// reading a merchant app from the DAO
        /// </summary>
        public MerchantBrand Brand
        {
            get
            {
                return this._Brand;
            }
            set
            {
                this._Brand = value;
            }
        }

        private CommonUtility.Util.Offices _Office = CommonUtility.Util.Offices.Irvine;
        public CommonUtility.Util.Offices Office
        {
            get
            {
                return this._Office;
            }
            set
            {
                this._Office = value;
            }
        }


        public bool Gatewayonly
        {
            get { return m_Gatewayonly; }
            set { m_Gatewayonly = value; }
        }

        public string AccountGroups
        {
            get { return m_AccountGroups; }
            set { m_AccountGroups = value; }
        }

        //english by default
        private int _LanguageID = 1;

        public int LanguageID
        {
            get
            {
                return this._LanguageID;
            }
            set
            {
                this._LanguageID = value;
            }
        }

        private int _LegalEntityID = 0;

        public int LegalEntityID
        {
            get
            {
                return this._LegalEntityID;
            }
            set
            {
                this._LegalEntityID = value;
            }
        }

        private bool _FuelMan = false;
        private bool _GETI = false;
        private bool _Telecheck = false;
        private string _AmexOPID = "";
        private string _AmexOBID = "";

        private bool _EBTFCS = false;

        public bool FuelMan
        {
            get
            {
                return this._FuelMan;
            }
            set
            {
                this._FuelMan = value;
            }
        }


        public bool GETI
        {
            get
            {
                return this._GETI;
            }
            set
            {
                this._GETI = value;
            }
        }


        public bool Telecheck
        {
            get
            {
                return this._Telecheck;
            }
            set
            {
                this._Telecheck = value;
            }
        }

        public bool EBTFCS
        {
            get
            {
                return this._EBTFCS;
            }
            set
            {
                this._EBTFCS = value;
            }
        }

        public string AmexOPID
        {
            get
            {
                return this._AmexOPID;
            }
            set
            {
                this._AmexOPID = value;
            }
        }

        public string AmexOBID
        {
            get
            {
                return this._AmexOBID;
            }
            set
            {
                this._AmexOBID = value;
            }
        }

        private MCPIndicator _MCPIndicator = MCPIndicator.None;

        public MCPIndicator MCPIndicator
        {
            get
            {
                return this._MCPIndicator;
            }
            set
            {
                this._MCPIndicator = value;
            }
        }

        public string BankIBAN
        {
            set { m_BankIBAN = value; }
            get { return m_BankIBAN;}
        }
        public string BankSwiftID
        {
            set { m_BankSwiftID = value; }
            get { return m_BankSwiftID;}
        }

        public string BankCode
        {
            get { return (string.IsNullOrEmpty(m_BankTransitNumber) || m_BankTransitNumber.Length < 9) ? null : m_BankTransitNumber.Substring(0, 4).Trim(); }
            set { m_BankCode = value; }
        }

        public string BankBranchCode
        {
            get { return (string.IsNullOrEmpty(m_BankTransitNumber) || m_BankTransitNumber.Length < 9) ? null : m_BankTransitNumber.Substring(4, 5).Trim(); }
            set { m_BankBranchCode = value; }
        }

        public string BankTransitNumber
        {
            get { return string.Concat(m_BankCode, m_BankBranchCode); }
            set { m_BankTransitNumber = value; }
        }

        public string ParentUID { get; set; }

        public object ParentBusinessDBAName { get; set; }

        public string ACHStatus { get; set; }

        //new fee added to merchant fee table
        private decimal m_WirelessPerDeviceFee;
        public decimal WirelessPerDeviceFee
        {
            get { return m_WirelessPerDeviceFee; }
            set { m_WirelessPerDeviceFee = value; }
        }
        // new colum added in Merchnat App Table 
        public bool SalesFlag
        {
            get { return m_SalesFlag; }
            set { m_SalesFlag = value; }
        }

        public bool IsInCollection
        {
            get { return m_IsInCollection; }
            set { m_IsInCollection = value; }
        }

        //PXP-8253:START: Add New Vertical Checkbox in profile page By Ali Khan
        public bool IsNewVertical
        {
            get { return m_IsNewVertical; }
            set { m_IsNewVertical = value; }
        }
        //PXP-8253:END: Add New Vertical Checkbox in profile page By Ali Khan

        public IList<int> listOfficeAccess
        {
            get { return m_MOfficeAccess; }
            set
            {
                m_MOfficeAccess = value;
            }
        }

        private bool m_IsRollverAccount = false;

        public bool IsRolloverAccount
        {
            get
            {
                return this.m_IsRollverAccount;
            }
            set
            {
                this.m_IsRollverAccount = value;
            }
        }
        //DM-5125 ini
        private bool m_IsDMAllocation = false;

        public bool IsDMAllocation
        {
            get
            {
                return this.m_IsDMAllocation;
            }
            set
            {
                this.m_IsDMAllocation = value;
            }
        }
        //DM-5125 end

        //Added by Chandra: For PXP-7447 [Add Nutra merchant checkbox on profile page]
        private bool m_IsNutraMerchant = false;

        public bool IsNutraMerchant
        {
            get
            {
                return this.m_IsNutraMerchant;
            }
            set
            {
                this.m_IsNutraMerchant = value;
            }
        }

        //PXP-14480: by Satyajit [Add PCCS checkbox on Profile & Deployment page]
        private bool m_IsPCCSSwitch = false;

        public bool IsPCCSSwitch
        {
            get
            {
                return this.m_IsPCCSSwitch;
            }
            set
            {
                this.m_IsPCCSSwitch = value;
            }
        }

        // Added by Koshlendra: For PXP-9145[Create Check box 'Master MRP' on Credit page ] start
        private bool m_MasterMRP = false;

        public bool MasterMRP
        {
            get { return m_MasterMRP; }
            set { m_MasterMRP = value; }
        }
        // Added by Koshlendra: For PXP-9145[Create Check box 'Master MRP' on Credit page ] end

        //PXP-11670 & PXP-11671  >> Rthakur
        private string m_RegisteredURLs;
        public string RegisteredURLs
        {
            get { return m_RegisteredURLs; }
            set { m_RegisteredURLs = value; }
        }

        // Added by Alik: For PXP-11487
        private string m_AlternateEmail = string.Empty;

        public string AlternateEmail
        {
            get { return m_AlternateEmail; }
            set { m_AlternateEmail = value; }
        }

        private string m_AdditionalRecipients = string.Empty;

        public string AdditionalRecipients
        {
            get { return m_AdditionalRecipients; }
            set { m_AdditionalRecipients = value; }
        }
        // Added by Alik: For PXP-11487

        // Added by Koshlendra: For PXP-9310[Generate and save High Risk Merchant registration request in csv format] start
        private bool m_SendMRPRequest = false;

        public bool SendMRPRequest
        {
            get { return m_SendMRPRequest; }
            set { m_SendMRPRequest = value; }
        }
        private DateTime m_MRPDateSubmitted;
        public DateTime MRPDateSubmitted
        {
            get { return m_MRPDateSubmitted; }
            set { m_MRPDateSubmitted = value; }
        }
        // Added by Koshlendra: For PXP-9310[Generate and save High Risk Merchant registration request in csv format] start
        //PXP-3014
        private string m_EMVComplianceMerchant = string.Empty;
        public string EMVComplianceMerchant
        {
            get { return m_EMVComplianceMerchant; }
            set { m_EMVComplianceMerchant = value; }
        }
        //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
        bool m_RequiredShippingAddress = false;
        bool m_RequiredShippingCity = false;
        bool m_RequiredShippingState = false;
        bool m_RequiredShippingZip = false;
        bool m_RequiredShippingCountry = false;

        public bool RequiredShippingAddress
        {
            get { return m_RequiredShippingAddress; }
            set { m_RequiredShippingAddress = value; }
        }
        public bool RequiredShippingCity
        {
            get { return m_RequiredShippingCity; }
            set { m_RequiredShippingCity = value; }
        }
        public bool RequiredShippingState
        {
            get { return m_RequiredShippingState; }
            set { m_RequiredShippingState = value; }
        }
        public bool RequiredShippingZip
        {
            get { return m_RequiredShippingZip; }
            set { m_RequiredShippingZip = value; }
        }
        public bool RequiredShippingCountry
        {
            get { return m_RequiredShippingCountry; }
            set { m_RequiredShippingCountry = value; }
        }
        //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end
        /// <summary>
        /// Added for 6182 start
        /// </summary>
        private string m_WFReturnPoliciesUID = string.Empty; //Bug Fix in Zeus Application Update save button (Page handler [sp_UpdateMerchantAppZeus]   Fady Massoud 08/23/2018
        public string WFReturnPoliciesUID
        {
            get { return m_WFReturnPoliciesUID; }
            set { m_WFReturnPoliciesUID = value; }
        }

        private string m_returncancelpolicy = string.Empty;
        public string ReturnCancelPolicy
        {
            get { return m_returncancelpolicy; }
            set { m_returncancelpolicy = value; }
        }

        private string m_refundpolicyawareness = string.Empty;
        public string RefundPolicyAwareness
        {
            get { return m_refundpolicyawareness; }
            set { m_refundpolicyawareness = value; }
        }
        private string m_refundpolicyawarenessreason = string.Empty;
        public string RefundPolicyAwarenessReason
        {
            get { return m_refundpolicyawarenessreason; }
            set { m_refundpolicyawarenessreason = value; }
        }
        private decimal m_delivery07 = 0.0M;
        public decimal Delivery07
        {
            get { return m_delivery07; }
            set { m_delivery07 = value; }
        }

        private decimal m_delivery08 = 0.0M;
        public decimal Delivery08
        {
            get { return m_delivery08; }
            set { m_delivery08 = value; }
        }

        private decimal m_delivery15 = 0.0M;
        public decimal Delivery15
        {
            get { return m_delivery15; }
            set { m_delivery15 = value; }
        }

        private decimal m_delivery30 = 0.0M;
        public decimal Delivery30
        {
            get { return m_delivery30; }
            set { m_delivery30 = value; }
        }

        private string m_GeographicAreas = string.Empty;
        public string GeographicAreas
        {
            get
            {
                return m_GeographicAreas;
            }
            set
            {
                m_GeographicAreas = value;
            }
        }

        decimal m_Deposit_FutureServices = 0;
        public decimal Deposit_FutureServices
        {
            get { return m_Deposit_FutureServices; }
            set { m_Deposit_FutureServices = value; }
        }
        decimal m_Cash_Carry = 0;
        public decimal Cash_Carry
        {
            get { return m_Cash_Carry; }
            set { m_Cash_Carry = value; }
        }
        /// <summary>
        /// Added for 6182 end
        /// </summary>
        /// <returns></returns>
        /// 

        //Added by Chandra for PXP-7450
        string m_NMIVendorUID;
        public string NMIVendorUID
        {
            get { return m_NMIVendorUID; }
            set { m_NMIVendorUID = value; }
        }

        string m_NMIProviderName;
        public string NMIProviderName
        {
            get { return m_NMIProviderName; }
            set { m_NMIProviderName = value; }
        }

        //Added by Sanidhya for PXP-8409

        string m_CRMStatus;
        public string CRMStatus
        {
            get { return m_CRMStatus; }
            set { m_CRMStatus = value; }
        }

        int m_CRMCount;
        public int CRMCount
        {
            get { return m_CRMCount; }
            set { m_CRMCount = value; }
        }
        bool m_CRMAcceptTransactions;
        public bool CRMAcceptTransactions
        {
            get { return m_CRMAcceptTransactions; }
            set { m_CRMAcceptTransactions = value; }
        }
        //Niranjan : PXP-9312
        private bool m_HighRiskRegistered = false;

        public bool HighRiskRegistered
        {
            get
            {
                return this.m_HighRiskRegistered;
            }
            set
            {
                this.m_HighRiskRegistered = value;
            }
        }
        //START:Added by Abarua for PXP-7866
        private int m_LockdownNMIId;
        public int LockdownNMIId
        {
            get{ return m_LockdownNMIId; }
            set{ this.m_LockdownNMIId = value; }
        }

        private int m_AffiliateNMIId;
        public int AffiliateNMIId
        {
            get { return m_AffiliateNMIId; }
            set { this.m_AffiliateNMIId = value; }
        }

        private string m_LockdownPlanId;
        public string LockdownPlanId
        {
            get { return m_LockdownPlanId; }
            set { this.m_LockdownPlanId = value; }
        }

        private string m_AffiliatePlanId;
        public string AffiliatePlanId
        {
            get { return m_AffiliatePlanId; }
            set { this.m_AffiliatePlanId = value; }
        }

        private string m_LockdownNMIUsername;
        public string LockdownNMIUsername
        {
            get { return m_LockdownNMIUsername; }
            set { this.m_LockdownNMIUsername = value; }
        }

        private string m_LockdownKey;
        public string LockdownKey
        {
            get { return m_LockdownKey; }
            set { this.m_LockdownKey = value; }
        }

        private DateTime m_LockdownDate;
        public DateTime LockdownDate
        {
            get { return m_LockdownDate; }
            set { this.m_LockdownDate = value; }
        }

        private string m_AffiliateUsername;
        public string AffiliateUsername
        {
            get { return m_AffiliateUsername; }
            set { this.m_AffiliateUsername = value; }
        }

        private string m_AffiliateKey;
        public string AffiliateKey
        {
            get { return m_AffiliateKey; }
            set { this.m_AffiliateKey = value; }
        }

        private DateTime m_AffiliateDate;
        public DateTime AffiliateDate
        {
            get { return m_AffiliateDate; }
            set { this.m_AffiliateDate = value; }
        }

        public bool chkNMIAffiliate
        {
            get
            {
                return this.AffiliateNMIId > 0;
            }
            set
            {

            }
        }
        public bool chkNMILockDown
        {
            get
            {
                return this.LockdownNMIId > 0;
            }
            set
            {

            }
        }
        //END:Added by Abarua for PXP-7866


        //PXP-11701

        public string BillingMethodUID { get { return this.m_BillingMethodUID; } set { this.m_BillingMethodUID = value; } }
        public bool SuppressProcessingStatements { get { return this.m_SuppressProcessingStatements; } set { this.m_SuppressProcessingStatements = value; } }
        public bool ChargebackExcessiveFeeWaived { get { return this.m_ChargebackExcessiveFeeWaived; } set { this.m_ChargebackExcessiveFeeWaived = value; } }
        public bool WaiveOtherItemFee{ get{return this.m_WaiveOtherItemFee;} set{this.m_WaiveOtherItemFee = value;}}
        //PXP-11701

        //PXP-13342 by Satyajit
        Dictionary<string, bool> m_VerticalMarketBillingTypes = null;

        public Dictionary<string, bool> VerticalMarket_BillingTypes
        {
            get { return m_VerticalMarketBillingTypes; }
            set { m_VerticalMarketBillingTypes = value; }
        }

        // Start code for PXP-13345
        private bool m_AccountClosureRisk = false;

        public bool AccountClosureRisk
        {
            get
            {
                return this.m_AccountClosureRisk;
            }
            set
            {
                this.m_AccountClosureRisk = value;
            }
        }
        //End Start code for PXP-13345

        public string PCCSHighRiskMerchantDescriptor
        {
            get { return m_PCCSHighRiskMerchantDescriptor; }
            set { m_PCCSHighRiskMerchantDescriptor = value; }
        }
        public string HighRiskDescriptor
        {
            get { return m_HighRiskDescriptor; }
            set { m_HighRiskDescriptor = value; }
        }


        public string PCCSBusinessWebsite
        {
            get { return m_PCCSBusinessWebsite; }
            set { m_PCCSBusinessWebsite = value; }
        }

        public string PCCSCurrency { get; set; }

        //Start Code added for PXP-15331
        public bool IsWithAgency
        {
            get { return m_IsWithAgency; }
            set { m_IsWithAgency = value; }
        }
        //End Code added for PXP-15331

        //Start code for PXP-17188
        public int ChannelSalesManagerID
        {
            get { return m_ChannelSalesManagerID; }
            set { this.m_ChannelSalesManagerID = value; }
        }
        //End code for PXP-17188

        //PXP-15753 - Visa enchance descriptor
        public bool DisableVisaDesc
        {
            get;
            set;
        }
        public bool DisputeViaEResponse
        {
            get { return m_DisputeViaEResponse; }
            set { m_DisputeViaEResponse = value; }
        }

        //DM-851 and DM-852 - Add Flag IsCOFEnabled
        public bool IsCOFEnabled { get; set; }

        public int NashvilleAPIVersion { get; set; }

        //DM-1628
        public bool IsOnlineRefundEnabled { get; set; }

        //DM-2364
        public bool IsPartialAuthEnabled { get; set; }

        private bool m_MasterVIRP = false;

        public bool MasterVIRP
        {
            get { return m_MasterVIRP; }
            set { m_MasterVIRP = value; }
        }

        private bool m_SendVIRPRequest = false;

        public bool SendVIRPRequest
        {
            get { return m_SendVIRPRequest; }
            set { m_SendVIRPRequest = value; }
        }
        private DateTime m_VIRPDateSubmitted;
        public DateTime VIRPDateSubmitted
        {
            get { return m_VIRPDateSubmitted; }
            set { m_VIRPDateSubmitted = value; }
        }
        private string m_VIRPRegisteredURLs;
        public string VIRPRegisteredURLs
        {
            get { return m_VIRPRegisteredURLs; }
            set { m_VIRPRegisteredURLs = value; }
        }
        private bool m_VIRPHighRiskRegistered;
        public bool VIRPHighRiskRegistered
        {
            set { m_VIRPHighRiskRegistered = value; }
            get { return m_VIRPHighRiskRegistered; }
        }

        private bool m_TransRateLimiterOn;
        public bool TransRateLimiterOn
        {
            get { return m_TransRateLimiterOn; }
            set { m_TransRateLimiterOn = value; }
        }

        private List<TransLimitFilters> m_TransLimitFilters = new List<TransLimitFilters>();
        public List<TransLimitFilters> TransLimitFilters
        {
            get { return this.m_TransLimitFilters; }
        }
        public string OktaUserID
        {
            get { return m_OktaUserID; }
            set { m_OktaUserID = value; }
        }
        public bool IsMFAEnabled
        {
            get { return m_IsMFAEnabled; }
            set { m_IsMFAEnabled = value; }
        }
        public string MFAGroupID
        {
            get { return m_MFAGroupID; }
            set { m_MFAGroupID = value; }
        }
        public string UserEmail
        {
            get { return m_UserEmail; }
            set { m_UserEmail = value; }
        }
        //DM-5745 --raul vazquez
        private bool _SOSDivertStatus = false;
        public bool SOSDivertStatus
        {
            get { return _SOSDivertStatus; }
            set { _SOSDivertStatus = value; }
        }
        private bool _RiskDivertStatus = false;
        public bool RiskDivertStatus
        {
            get { return _RiskDivertStatus; }
            set { _RiskDivertStatus = value; }
        }

        private string m_AssociationNumber;
        public string AssociationNumber
        {
            get
            {
                if (!string.IsNullOrEmpty(m_AssociationNumber) && m_AssociationNumber.Length < 6)
                {
                    int associationNumber;
                    if (int.TryParse(m_AssociationNumber, out associationNumber))
                    {
                        associationNumber = Convert.ToInt32(m_AssociationNumber);
                        m_AssociationNumber = associationNumber.ToString("D6");
                    }
                }
                return m_AssociationNumber;
            }
            set { m_AssociationNumber = value; }
        }

        private bool _DualPricing = false;
        public bool DualPricing
        {
            get
            {
                return this._DualPricing;
            }
            set
            {
                this._DualPricing = value;
            }
        }

        // DM-7160 --Ahmer Bashir
        private string pHQ_Username;
        public string PHQUsername
        {
            get { return pHQ_Username; }
            set { this.pHQ_Username = value; }
        }

        private string pHQ_Password;
        public string PHQPassword
        {
            get { return pHQ_Password; }
            set { this.pHQ_Password = value; }
        }

        private string pHQ_DeviceId;
        public string PHQDeviceId
        {
            get { return pHQ_DeviceId; }
            set { this.pHQ_DeviceId = value; }
        }

        // DM-7217 --Ahmer Bashir
        private string depositAccountName;
        public string DepositAccountName
        {
            get { return depositAccountName; }
            set { this.depositAccountName = value; }
        }
        private string depositBankName;
        public string DepositBankName
        {
            get { return depositBankName; }
            set { this.depositBankName = value; }
        }

        private string depositRoutingNumber;
        public string DepositRoutingNumber
        {
            get { return depositRoutingNumber; }
            set { this.depositRoutingNumber = value; }
        }
        private string depositAccountNumber;
        public string DepositAccountNumber
        {
            get { return depositAccountNumber; }
            set { this.depositAccountNumber = value; }
        }
        private string depositBankCurrency;
        public string DepositBankCurrency
        {
            get { return depositBankCurrency; }
            set { this.depositBankCurrency = value; }
        }
        private string depositAccountNumberMask;
        public string DepositAccountNumberMask
        {
            get { return depositAccountNumberMask; }
            set { depositAccountNumberMask = value; }
        }

        //DM-7233 -- Nisha Magnani
        bool m_IsTilled = false;
        public bool IsTilled
        {
            get { return m_IsTilled; }
            set { m_IsTilled = value; }
        }
    }
}
