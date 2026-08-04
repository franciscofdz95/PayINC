using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Apps
    {

        private string uid;
        public string UID
        {
            get { return uid; }
            set { uid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private int? retrievalid;
        public int? RetrievalID
        {
            get { return retrievalid; }
            set { retrievalid = value; }
        }

        private string feeuid;
        public string FeeUID
        {
            get { return feeuid; }
            set { feeuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string merchantapptypeuid;
        public string MerchantAppTypeUID
        {
            get { return merchantapptypeuid; }
            set { merchantapptypeuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string applicationtypeuid;
        public string ApplicationTypeUID
        {
            get { return applicationtypeuid; }
            set { applicationtypeuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string businessownershiptype;
        public string BusinessOwnershipType
        {
            get { return businessownershiptype; }
            set { businessownershiptype = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string businessstatefiled;
        public string BusinessStateFiled
        {
            get { return businessstatefiled; }
            set { businessstatefiled = value; }
        }

        //koshlendra singh start

        private int businessPreferredProcessor;
        public int BusinessPreferredProcessor
        {
            get { return businessPreferredProcessor; }
            set { businessPreferredProcessor = value; }
        }

        private int? businessNoOFLocation;
        public int? BusinessNoOfLocation
        {
            get { return businessNoOFLocation; }
            set { businessNoOFLocation = value; }
        }


        private bool? businessAdditionalLocation;
        public bool? BusinessAdditionalLocation
        {
            get { return businessAdditionalLocation; }
            set { businessAdditionalLocation = value; }
        }

        private string businessMainMID;
        public string BusinessMainMID
        {
            get { return businessMainMID; }
            set { businessMainMID = value; }
        }

        private string customerServiceEmail;
        public string CustomerServiceEmail
        {
            get { return customerServiceEmail; }
            set { customerServiceEmail = value; }
        }
        private int contactAccessLevelID;
        public int ContactAccessLevelID
        {
            get { return contactAccessLevelID; }
            set { contactAccessLevelID = value; }
        }
        private string bankingContact;
        public string BankingContact
        {
            get { return bankingContact; }
            set { bankingContact = value; }
        }

        //koshlendra singh end
        //48972 start


        private string otherLocation;
        public string OtherLocation
        {
            get { return otherLocation; }
            set { otherLocation = value; }
        }
        private int storeFrontNameMatchDBA;
        public int StoreFrontNameMatchDBA
        {
            get { return storeFrontNameMatchDBA; }
            set { storeFrontNameMatchDBA = value; }
        }

        private string storeFrontNameMatchDBAExplain;
        public string StoreFrontNameMatchDBAExplain
        {
            get { return storeFrontNameMatchDBAExplain; }
            set { storeFrontNameMatchDBAExplain = value; }
        }
        private int displayConsistentTypeofBusiness;
        public int DisplayConsistentTypeofBusiness
        {
            get { return displayConsistentTypeofBusiness; }
            set { displayConsistentTypeofBusiness = value; }
        }

        private string displayConsistentTypeofBusinessExplain;
        public string DisplayConsistentTypeofBusinessExplain
        {
            get { return displayConsistentTypeofBusinessExplain; }
            set { displayConsistentTypeofBusinessExplain = value; }
        }

        private string businessHourFrom;
        public string BusinessHourFrom
        {
            get { return businessHourFrom; }
            set { businessHourFrom = value; }
        }
        private string businessHourTo;
        public string BusinessHourTo
        {
            get { return businessHourTo; }
            set { businessHourTo = value; }
        }
        private string numberOfEmployees;
        public string NumberOfEmployees
        {
            get { return numberOfEmployees; }
            set { numberOfEmployees = value; }
        }
        private string mCCSICCode;
        public string MCCSICCode
        {
            get { return mCCSICCode; }
            set { mCCSICCode = value; }

        }

        private int timeZone;
        public int TimeZone
        {
            get { return timeZone; }
            set { timeZone = value; }
        }


        private int businessClassification;
        public int BusinessClassification
        {
            get { return businessClassification; }
            set { businessClassification = value; }
        }


        //48972 end
        private string riskcategoryuid;
        public string RiskCategoryUID
        {
            get { return riskcategoryuid; }
            set { riskcategoryuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string statusuid;
        public string StatusUID
        {
            get { return statusuid; }
            set { statusuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string reasonchangesuid;
        public string ReasonChangesUID
        {
            get { return reasonchangesuid; }
            set { reasonchangesuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string returnpoliciesuid;
        public string ReturnPoliciesUID
        {
            get { return returnpoliciesuid; }
            set { returnpoliciesuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string businesslegalname;
        public string BusinessLegalName
        {
            get { return businesslegalname; }
            set { businesslegalname = value; }
        }

        private string businessdbaname;
        public string BusinessDBAName
        {
            get { return businessdbaname; }
            set { businessdbaname = value; }
        }
        private string businessaddress;
        public string BusinessAddress
        {
            get { return businessaddress; }
            set { businessaddress = value; }
        }

        private string businessaddress2;
        public string BusinessAddress2
        {
            get { return businessaddress2; }
            set { businessaddress2 = value; }
        }

        private string businesscity;
        public string BusinessCity
        {
            get { return businesscity; }
            set { businesscity = value; }
        }

        private string businesscounty;
        public string BusinessCounty
        {
            get { return businesscounty; }
            set { businesscounty = value; }
        }

        private string businessstate;
        public string BusinessState
        {
            get { return businessstate; }
            set { businessstate = value; }
        }

        private string businesszip;
        public string BusinessZip
        {
            get { return businesszip; }
            set { businesszip = value; }
        }

        private string businessmailingaddress;
        public string BusinessMailingAddress
        {
            get { return businessmailingaddress; }
            set { businessmailingaddress = value; }
        }

        private string businessmailingcity;
        public string BusinessMailingCity
        {
            get { return businessmailingcity; }
            set { businessmailingcity = value; }
        }

        private string businessmailingcounty;
        public string BusinessMailingCounty
        {
            get { return businessmailingcounty; }
            set { businessmailingcounty = value; }
        }

        private string businessmailingstate;
        public string BusinessMailingState
        {
            get { return businessmailingstate; }
            set { businessmailingstate = value; }
        }

        private string businessmailingzip;
        public string BusinessMailingZip
        {
            get { return businessmailingzip; }
            set { businessmailingzip = value; }
        }

        private string businessphone;
        public string BusinessPhone
        {
            get { return businessphone; }
            set { businessphone = value; }
        }

        private string businessdbaphone;
        public string BusinessDBAPhone
        {
            get { return businessdbaphone; }
            set { businessdbaphone = value; }
        }

        private string businessfax;
        public string BusinessFax
        {
            get { return businessfax; }
            set { businessfax = value; }
        }

        private string businesscontact;
        public string BusinessContact
        {
            get { return businesscontact; }
            set { businesscontact = value; }
        }

        private string businesscontacttitle;
        public string BusinessContactTitle
        {
            get { return businesscontacttitle; }
            set { businesscontacttitle = value; }
        }

        private string businessemailaddress;
        public string BusinessEmailAddress
        {
            get { return businessemailaddress; }
            set { businessemailaddress = value; }
        }

        private string businesswebsite;
        public string BusinessWebsite
        {
            get { return businesswebsite; }
            set { businesswebsite = value; }
        }

        private string businesstaxid;
        public string BusinessTaxID
        {
            get { return businesstaxid; }
            set { businesstaxid = value; }
        }

        private string businesslicense;
        public string BusinessLicense
        {
            get { return businesslicense; }
            set { businesslicense = value; }
        }

        private DateTime? businessstartdate;
        public DateTime? BusinessStartDate
        {
            get { return businessstartdate; }
            set { businessstartdate = value; }
        }

        private string bankname;
        public string BankName
        {
            get { return bankname; }
            set { bankname = value; }
        }

        private string accountname;
        public string AccountName
        {
            get { return accountname; }
            set { accountname = value; }
        }

        private string routingnumber;
        public string RoutingNumber
        {
            get { return routingnumber; }
            set { routingnumber = value; }
        }

        private string accountnumber;
        public string AccountNumber
        {
            get { return accountnumber; }
            set { accountnumber = value; }
        }

        private string encryptaccountnumber;
        public string EncryptAccountNumber
        {
            get { return encryptaccountnumber; }
            set { encryptaccountnumber = value; }
        }

        private string siccode;
        public string SicCode
        {
            get { return siccode; }
            set { siccode = value; }
        }

        private string notes;
        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }

        private string merchantsells;
        public string MerchantSells
        {
            get { return merchantsells; }
            set { merchantsells = value; }
        }

        private DateTime? datecreated;
        public DateTime? DateCreated
        {
            get { return datecreated; }
            set { datecreated = value; }
        }

        private string usercreated;
        public string UserCreated
        {
            get { return usercreated; }
            set { usercreated = value; }
        }

        private DateTime? dateupdated;
        public DateTime? DateUpdated
        {
            get { return dateupdated; }
            set { dateupdated = value; }
        }

        private string userupdated;
        public string UserUpdated
        {
            get { return userupdated; }
            set { userupdated = value; }
        }

        private bool? riskflag;
        public bool? RiskFlag
        {
            get { return riskflag; }
            set { riskflag = value; }
        }

        private decimal? tinfogrossyearlysalesvolume;
        public decimal? TinfoGrossYearlySalesVolume
        {
            get { return tinfogrossyearlysalesvolume; }
            set { tinfogrossyearlysalesvolume = value; }
        }

        private decimal? tinfoaverageyearlyvmcvolume;
        public decimal? TinfoAverageYearlyVMCVolume
        {
            get { return tinfoaverageyearlyvmcvolume; }
            set { tinfoaverageyearlyvmcvolume = value; }
        }

        private decimal? tinfoaveragemonthlyvmcvolume;
        public decimal? TinfoAverageMonthlyVMCVolume
        {
            get { return tinfoaveragemonthlyvmcvolume; }
            set { tinfoaveragemonthlyvmcvolume = value; }
        }
        //PXP-5087 abarua
        private decimal? tinfoaveragemonthlyamexvolume;
        public decimal? TinfoAverageMonthlyAMEXVolume
        {
            get { return tinfoaveragemonthlyamexvolume; }
            set { tinfoaveragemonthlyamexvolume = value; }
        }


        private decimal? tinfoaveragevmcticket;
        public decimal? TinfoAverageVMCTicket
        {
            get { return tinfoaveragevmcticket; }
            set { tinfoaveragevmcticket = value; }
        }

        private decimal? tinfohighestticketamount;
        public decimal? TinfoHighestTicketAmount
        {
            get { return tinfohighestticketamount; }
            set { tinfohighestticketamount = value; }
        }

        private decimal? tinfosesonalhighestvolume;
        public decimal? TinfoSesonalHighestVolume
        {
            get { return tinfosesonalhighestvolume; }
            set { tinfosesonalhighestvolume = value; }
        }

        private decimal? tinfostorefrontswipedpercent = decimal.Zero;
        public decimal? TinfoStoreFrontSwipedPercent
        {
            get { return tinfostorefrontswipedpercent; }
            set { tinfostorefrontswipedpercent = value; }
        }

        private decimal? tinfointerntpercent = decimal.Zero;
        public decimal? TinfoInterntPercent
        {
            get { return tinfointerntpercent; }
            set { tinfointerntpercent = value; }
        }

        private decimal? tinfomailorderpercent = decimal.Zero;
        public decimal? TinfoMailOrderPercent
        {
            get { return tinfomailorderpercent; }
            set { tinfomailorderpercent = value; }
        }

        private decimal? tinfotelephoneorderpercent = decimal.Zero;
        public decimal? TinfoTelephoneOrderPercent
        {
            get { return tinfotelephoneorderpercent; }
            set { tinfotelephoneorderpercent = value; }
        }


        //PXP-4950 ABARUA
        private string thirdpartycarddataacess = string.Empty;
        public string ThirdPartyCardDataAcess
        {
            get { return thirdpartycarddataacess; }
            set { thirdpartycarddataacess = value; }
        }
        private string thirdpartycarddataacesslist = string.Empty;
        public string ThirdPartyCardDataAcessList
        {
            get { return thirdpartycarddataacesslist; }
            set { thirdpartycarddataacesslist = value; }
        }
        private string cbms = string.Empty;
        public string CBMS
        {
            get { return cbms; }
            set { cbms = value; }
        }
        private string cbmslist = string.Empty;
        public string CBMSList
        {
            get { return cbmslist; }
            set { cbmslist = value; }
        }
        private string guarantorby = string.Empty;
        public string GuarantorBy
        {
            get { return guarantorby; }
            set { guarantorby = value; }
        }
        private bool? incrementalpayments;
        public bool? IncrementalPayments
        {
            get { return incrementalpayments; }
            set { incrementalpayments = value; }
        }
        private decimal incrementaldeposit1 = decimal.Zero;
        public decimal IncrementalDeposit1
        {
            get { return incrementaldeposit1; }
            set { incrementaldeposit1 = value; }
        }
        private decimal incrementaldeposit2 = decimal.Zero;
        public decimal IncrementalDeposit2
        {
            get { return incrementaldeposit2; }
            set { incrementaldeposit2 = value; }
        }
        private decimal incrementaldeposit3 = decimal.Zero;
        public decimal IncrementalDeposit3
        {
            get { return incrementaldeposit3; }
            set { incrementaldeposit3 = value; }
        }
        private decimal incrementaldeposit4 = decimal.Zero;
        public decimal IncrementalDeposit4
        {
            get { return incrementaldeposit4; }
            set { incrementaldeposit4 = value; }
        }
        private string otheradvertise = string.Empty;
        public string OtherAdvertise
        {
            get { return otheradvertise; }
            set { otheradvertise = value; }
        }
        //PXP-6019 abarua
        private string othershippingservices = string.Empty;
        public string OtherShippingServices
        {
            get { return othershippingservices; }
            set { othershippingservices = value; }
        }

        //PXP-6511 abarua
        private decimal depositsfutureservices = decimal.Zero;
        public decimal DepositsFutureServices
        {
            get { return depositsfutureservices; }
            set { depositsfutureservices = value; }
        }
        private decimal businesscashcarry = decimal.Zero;
        public decimal BusinessCashCarry
        {
            get { return businesscashcarry; }
            set { businesscashcarry = value; }
        }

        //PXP-5087
        private decimal? tinfooffpremisepercent = decimal.Zero;
        public decimal? TinfoOffPremisePercent
        {
            get { return tinfooffpremisepercent; }
            set { tinfooffpremisepercent = value; }
        }
        private string returncancelpolicy = string.Empty;
        public string ReturnCancelPolicy
        {
            get { return returncancelpolicy; }
            set { returncancelpolicy = value; }
        }
        private string refundpolicyawareness = string.Empty;
        public string RefundPolicyAwareness
        {
            get { return refundpolicyawareness; }
            set { refundpolicyawareness = value; }
        }
        private string refundpolicyawarenessreason = string.Empty;
        public string RefundPolicyAwarenessReason
        {
            get { return refundpolicyawarenessreason; }
            set { refundpolicyawarenessreason = value; }
        }
        private string businessbankruptcy = string.Empty;
        public string BusinessBankruptcy
        {
            get { return businessbankruptcy; }
            set { businessbankruptcy = value; }
        }
        private string businessbankruptcyreason = string.Empty;
        public string BusinessBankruptcyReason
        {
            get { return businessbankruptcyreason; }
            set { businessbankruptcyreason = value; }
        }
        private string associatedprincipalterminated = string.Empty;
        public string AssociatedPrincipalTerminated
        {
            get { return associatedprincipalterminated; }
            set { associatedprincipalterminated = value; }
        }
        private string associatedprincipalterminatedreason = string.Empty;
        public string AssociatedPrincipalTerminatedReason
        {
            get { return associatedprincipalterminatedreason; }
            set { associatedprincipalterminatedreason = value; }
        }

        private string statementmonths = string.Empty;
        public string StatementMonths
        {
            get { return statementmonths; }
            set { statementmonths = value; }
        }


        private decimal? tinfotradeshowpercent = decimal.Zero;
        public decimal? TinfoTradeShowPercent
        {
            get { return tinfotradeshowpercent; }
            set { tinfotradeshowpercent = value; }
        }
        private decimal? tinfootherpercent = decimal.Zero;
        public decimal? TinfoOtherPercent
        {
            get { return tinfootherpercent; }
            set { tinfootherpercent = value; }
        }
        private string specify = string.Empty;
        public string Specify
        {
            get { return specify; }
            set { specify = value; }
        }

        private decimal? tinfoelectronicdatacaptureswipedpercent = decimal.Zero;
        public decimal? TinfoElectronicDataCaptureSwipedPercent
        {
            get { return tinfoelectronicdatacaptureswipedpercent; }
            set { tinfoelectronicdatacaptureswipedpercent = value; }
        }

        private decimal? tinfomanualentrywithimprintpercent = decimal.Zero;
        public decimal? TinfoManualEntryWithImprintPercent
        {
            get { return tinfomanualentrywithimprintpercent; }
            set { tinfomanualentrywithimprintpercent = value; }
        }

        private decimal? tinfomanualentrynocardnoimprintpercent = decimal.Zero;
        public decimal? TinfoManualEntryNoCardNoImprintPercent
        {
            get { return tinfomanualentrynocardnoimprintpercent; }
            set { tinfomanualentrynocardnoimprintpercent = value; }
        }

        private decimal? tinfovoiceauthpercent;
        public decimal? TinfoVoiceAuthPercent
        {
            get { return tinfovoiceauthpercent; }
            set { tinfovoiceauthpercent = value; }
        }

        private decimal? amexdiscountrate;
        public decimal? AMEXDiscountRate
        {
            get { return amexdiscountrate; }
            set { amexdiscountrate = value; }
        }

        private decimal? jcbdiscountrate;
        public decimal? JCBDiscountRate
        {
            get { return jcbdiscountrate; }
            set { jcbdiscountrate = value; }
        }

        private decimal? discoverdiscountrate;
        public decimal? DiscoverDiscountRate
        {
            get { return discoverdiscountrate; }
            set { discoverdiscountrate = value; }
        }

        private int? achid;
        public int? AchID
        {
            get { return achid; }
            set { achid = value; }
        }

        private bool? achbatchupload;
        public bool? AchBatchUpload
        {
            get { return achbatchupload; }
            set { achbatchupload = value; }
        }

        private string feename;
        [ParameterIgnore()]
        public string FeeName
        {
            get { return feename; }
            set { feename = value; }
        }

        private string otherfeename1;
        public string OtherFeeName1
        {
            get { return otherfeename1; }
            set { otherfeename1 = value; }
        }

        private string otherfeename2;
        public string OtherFeeName2
        {
            get { return otherfeename2; }
            set { otherfeename2 = value; }
        }

        private string iefsmid;
        public string IEFSMID
        {
            get { return iefsmid; }
            set { iefsmid = value; }
        }

        private string ebtfcsmid;
        public string EBTFCSMID
        {
            get { return ebtfcsmid; }
            set { ebtfcsmid = value; }
        }

        private string petroleumwexmid;
        public string PetroleumWEXMid
        {
            get { return petroleumwexmid; }
            set { petroleumwexmid = value; }
        }

        private string petroleumvoyagermid;
        public string PetroleumVoyagerMid
        {
            get { return petroleumvoyagermid; }
            set { petroleumvoyagermid = value; }
        }

        private string checkservicesmid;
        public string CheckServicesMID
        {
            get { return checkservicesmid; }
            set { checkservicesmid = value; }
        }

        private bool? changeofownership;
        public bool? ChangeOfOwnership
        {
            get { return changeofownership; }
            set { changeofownership = value; }
        }

        private bool? reprogram;
        public bool? Reprogram
        {
            get { return reprogram; }
            set { reprogram = value; }
        }

        private bool? storedvalueprograms;
        public bool? StoredValuePrograms
        {
            get { return storedvalueprograms; }
            set { storedvalueprograms = value; }
        }

        private bool? additionallocation;
        public bool? AdditionalLocation
        {
            get { return additionallocation; }
            set { additionallocation = value; }
        }

        private bool? addterminal;
        public bool? AddTerminal
        {
            get { return addterminal; }
            set { addterminal = value; }
        }

        private bool? visamastercard;
        public bool? VisaMasterCard
        {
            get { return visamastercard; }
            set { visamastercard = value; }
        }

        private bool? atmdebit;
        public bool? AtmDebit
        {
            get { return atmdebit; }
            set { atmdebit = value; }
        }

        private string americanexpress;
        public string AmericanExpress
        {
            get { return americanexpress; }
            set { americanexpress = value; }
        }

        private bool? discovernovus;
        public bool? DiscoverNovus
        {
            get { return discovernovus; }
            set { discovernovus = value; }
        }

        private bool? diners;
        public bool? Diners
        {
            get { return diners; }
            set { diners = value; }
        }

        private bool? jcb;
        public bool? Jcb
        {
            get { return jcb; }
            set { jcb = value; }
        }

        private bool? voyager;
        public bool? Voyager
        {
            get { return voyager; }
            set { voyager = value; }
        }

        private bool? ebt;
        public bool? Ebt
        {
            get { return ebt; }
            set { ebt = value; }
        }

        private bool? medifax;
        public bool? MediFAX
        {
            get { return medifax; }
            set { medifax = value; }
        }

        private bool? wex;
        public bool? WEX
        {
            get { return wex; }
            set { wex = value; }
        }

        private bool? checks;
        public bool? Checks
        {
            get { return checks; }
            set { checks = value; }
        }

        private bool? nmcmerclub;
        public bool? NMCMerClub
        {
            get { return nmcmerclub; }
            set { nmcmerclub = value; }
        }

        private bool? internet;
        public bool? Internet
        {
            get { return internet; }
            set { internet = value; }
        }

        private bool? giftcards;
        public bool? GiftCards
        {
            get { return giftcards; }
            set { giftcards = value; }
        }

        private bool? prepaidphone;
        public bool? PrePaidPhone
        {
            get { return prepaidphone; }
            set { prepaidphone = value; }
        }

        private bool? ach_eft;
        public bool? ACH_EFT
        {
            get { return ach_eft; }
            set { ach_eft = value; }
        }

        private bool? others;
        public bool? Others
        {
            get { return others; }
            set { others = value; }
        }

        private string otherservice;
        public string OtherService
        {
            get { return otherservice; }
            set { otherservice = value; }
        }

        private bool? ebtfoodstamps;
        public bool? EBTFoodStamps
        {
            get { return ebtfoodstamps; }
            set { ebtfoodstamps = value; }
        }

        private bool? ebtcashback;
        public bool? EBTCashback
        {
            get { return ebtcashback; }
            set { ebtcashback = value; }
        }

        private bool? nmcgateway;
        public bool? NMCGateway
        {
            get { return nmcgateway; }
            set { nmcgateway = value; }
        }
        private bool? wireless;
        public bool? Wireless
        {
            get { return wireless; }
            set { wireless = value; }
        }
        private bool? ach;
        public bool? ACH
        {
            get { return ach; }
            set { ach = value; }
        }
        private bool? allowblindcredits;
        public bool? AllowBlindCredits
        {
            get { return allowblindcredits; }
            set { allowblindcredits = value; }
        }
        private string merchantkey;
        public string MerchantKey
        {
            get { return merchantkey; }
            set { merchantkey = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string privatelabeluid;
        public string PrivateLabelUID
        {
            get { return privatelabeluid; }
            set { privatelabeluid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string namephoneverification;
        public string NamePhoneVerification
        {
            get { return namephoneverification; }
            set { namephoneverification = value; }
        }
        private string nameaddresstinverification;
        public string NameAddressTINVerification
        {
            get { return nameaddresstinverification; }
            set { nameaddresstinverification = value; }
        }
        private string addressssnverification;
        public string AddressSSNVerification
        {
            get { return addressssnverification; }
            set { addressssnverification = value; }
        }
        private string bviverifcation;
        public string BVIVerifcation
        {
            get { return bviverifcation; }
            set { bviverifcation = value; }
        }
        private string instantidriskcode;
        public string InstantIDRiskCode
        {
            get { return instantidriskcode; }
            set { instantidriskcode = value; }
        }
        private string negativeconsumer;
        public string NegativeConsumer
        {
            get { return negativeconsumer; }
            set { negativeconsumer = value; }
        }
        private string dandb;
        public string DandB
        {
            get { return dandb; }
            set { dandb = value; }
        }
        private string delaysapproved;
        public string DelaysApproved
        {
            get { return delaysapproved; }
            set { delaysapproved = value; }
        }
        private int? pcilevel;
        public int? PCILevel
        {
            get { return pcilevel; }
            set { pcilevel = value; }
        }
        private bool? monthendapproved;
        public bool? MonthendApproved
        {
            get { return monthendapproved; }
            set { monthendapproved = value; }
        }
        private string assigntouid;
        public string AssignToUID
        {
            get { return assigntouid; }
            set { assigntouid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string dscfeeacctuid;
        public string DSCFeeAcctUID
        {
            get { return dscfeeacctuid; }
            set { dscfeeacctuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string uwnotes;
        public string UWNotes
        {
            get { return uwnotes; }
            set { uwnotes = value; }
        }
        private bool? isdsc;
        public bool? IsDSC
        {
            get { return isdsc; }
            set { isdsc = value; }
        }
        private string merchantclosurecodeuid;
        public string MerchantClosureCodeUID
        {
            get { return merchantclosurecodeuid; }
            set { merchantclosurecodeuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string releasemethoduid;
        public string ReleaseMethodUID
        {
            get { return releasemethoduid; }
            set { releasemethoduid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private bool? gatewayallowcc;
        public bool? GatewayAllowCC
        {
            get { return gatewayallowcc; }
            set { gatewayallowcc = value; }
        }
        private bool? gatewayallowach;
        public bool? GatewayAllowACH
        {
            get { return gatewayallowach; }
            set { gatewayallowach = value; }
        }
        private string hostusername;
        public string HostUserName
        {
            get { return hostusername; }
            set { hostusername = value; }
        }
        private string hostpassword;
        public string HostPassword
        {
            get { return hostpassword; }
            set { hostpassword = value; }
        }
        private string merchantpin;
        public string MerchantPin
        {
            get { return merchantpin; }
            set { merchantpin = value; }
        }
        private string gatewaymodeuid;
        public string GatewayModeUID
        {
            get { return gatewaymodeuid; }
            set { gatewaymodeuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private bool? highrisk;
        public bool? HighRisk
        {
            get { return highrisk; }
            set { highrisk = value; }
        }
        private bool? freeterminal;
        public bool? FreeTerminal
        {
            get { return freeterminal; }
            set { freeterminal = value; }
        }
        private bool? gatewayallowc21;
        public bool? GatewayAllowC21
        {
            get { return gatewayallowc21; }
            set { gatewayallowc21 = value; }
        }
        private string etfassessed;
        public string ETFAssessed
        {
            get { return etfassessed; }
            set { etfassessed = value; }
        }
        private bool? placedonmatch;
        public bool? PlacedOnMATCH
        {
            get { return placedonmatch; }
            set { placedonmatch = value; }
        }
        private bool? uwoverride;
        public bool? UWOverride
        {
            get { return uwoverride; }
            set { uwoverride = value; }
        }
        private string tid;
        public string TID
        {
            get { return tid; }
            set { tid = value; }
        }
        private string settlementschedule;
        public string SettlementSchedule
        {
            get { return settlementschedule; }
            set { settlementschedule = value; }
        }
        private string descriptor;
        public string Descriptor
        {
            get { return descriptor; }
            set { descriptor = value; }
        }
        private string referral;
        public string Referral
        {
            get { return referral; }
            set { referral = value; }
        }
        private string source;
        public string Source
        {
            get { return source; }
            set { source = value; }
        }
        private bool? receiptemailcustomer;
        public bool? ReceiptEmailCustomer
        {
            get { return receiptemailcustomer; }
            set { receiptemailcustomer = value; }
        }
        private bool? receiptemailmerchant;
        public bool? ReceiptEmailMerchant
        {
            get { return receiptemailmerchant; }
            set { receiptemailmerchant = value; }
        }
        private bool? mastercard;
        public bool? MasterCard
        {
            get { return mastercard; }
            set { mastercard = value; }
        }
        private bool? visa;
        public bool? Visa
        {
            get { return visa; }
            set { visa = value; }
        }
        private string naics;
        public string NAICS
        {
            get { return naics; }
            set { naics = value; }
        }
        private bool? uwmultoverride;
        public bool? UWMultOverride
        {
            get { return uwmultoverride; }
            set { uwmultoverride = value; }
        }
        private bool? advpymtagreement;
        public bool? AdvPymtAgreement
        {
            get { return advpymtagreement; }
            set { advpymtagreement = value; }
        }
        private bool? crosscorpgty;
        public bool? CrossCorpGty
        {
            get { return crosscorpgty; }
            set { crosscorpgty = value; }
        }
        private string reasonfordecline;
        public string ReasonForDecline
        {
            get { return reasonfordecline; }
            set { reasonfordecline = value; }
        }
        private bool? multiacclink;
        public bool? MultiAccLink
        {
            get { return multiacclink; }
            set { multiacclink = value; }
        }
        private string merchanttag;
        public string MerchantTag
        {
            get { return merchanttag; }
            set { merchanttag = value; }
        }
        private string discountmethod;
        public string DiscountMethod
        {
            get { return discountmethod; }
            set { discountmethod = value; }
        }
        private string etctypeuid;
        public string ETCTypeUID
        {
            get { return etctypeuid; }
            set { etctypeuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }
        private string trainingby;
        public string TrainingBy
        {
            get { return trainingby; }
            set { trainingby = value; }
        }
        private DateTime? rescheduletrainingdate;
        public DateTime? RescheduleTrainingDate
        {
            get { return rescheduletrainingdate; }
            set { rescheduletrainingdate = value; }
        }
        private bool? noequipment;
        public bool? NoEquipment
        {
            get { return noequipment; }
            set { noequipment = value; }
        }
        private bool? conditionalapproval;
        public bool? ConditionalApproval
        {
            get { return conditionalapproval; }
            set { conditionalapproval = value; }
        }
        private bool? conditionalapprovalap;
        public bool? ConditionalApprovalAP
        {
            get { return conditionalapprovalap; }
            set { conditionalapprovalap = value; }
        }
        private DateTime? conditionalduedate;
        public DateTime? ConditionalDueDate
        {
            get { return conditionalduedate; }
            set { conditionalduedate = value; }
        }
        private bool? hasconditions;
        public bool? HasConditions
        {
            get { return hasconditions; }
            set { hasconditions = value; }
        }
        private string notificationemails;
        public string NotificationEmails
        {
            get { return notificationemails; }
            set { notificationemails = value; }
        }
        private decimal? monthlyprofit;
        public decimal? MonthlyProfit
        {
            get { return monthlyprofit; }
            set { monthlyprofit = value; }
        }
        private string altdescriptor;
        public string AltDescriptor
        {
            get { return altdescriptor; }
            set { altdescriptor = value; }
        }
        private bool? firstteam;
        public bool? FirstTeam
        {
            get { return firstteam; }
            set { firstteam = value; }
        }
        private string firstteamnotes;
        public string FirstTeamNotes
        {
            get { return firstteamnotes; }
            set { firstteamnotes = value; }
        }
        private bool? maestro;
        public bool? Maestro
        {
            get { return maestro; }
            set { maestro = value; }
        }
        private string activationcode;
        public string ActivationCode
        {
            get { return activationcode; }
            set { activationcode = value; }
        }
        private bool? suppressnetworkfees;
        public bool? SuppressNetworkFees
        {
            get { return suppressnetworkfees; }
            set { suppressnetworkfees = value; }
        }
        private bool? suppressachfees;
        public bool? SuppressACHFees
        {
            get { return suppressachfees; }
            set { suppressachfees = value; }
        }
        private decimal? atmmthlyaccfee;
        public decimal? AtmMthlyAccFee
        {
            get { return atmmthlyaccfee; }
            set { atmmthlyaccfee = value; }
        }
        private decimal? atmtransfee;
        public decimal? AtmTransFee
        {
            get { return atmtransfee; }
            set { atmtransfee = value; }
        }
        private decimal? atmcashbackfee;
        public decimal? AtmCashBackFee
        {
            get { return atmcashbackfee; }
            set { atmcashbackfee = value; }
        }
        private decimal? atmmaxdollarfee;
        public decimal? AtmMaxDollarFee
        {
            get { return atmmaxdollarfee; }
            set { atmmaxdollarfee = value; }
        }
        private decimal? atmsurchargefee;
        public decimal? AtmSurchargeFee
        {
            get { return atmsurchargefee; }
            set { atmsurchargefee = value; }
        }
        private decimal? ebtcashbackmax;
        public decimal? EBTCashBackMax
        {
            get { return ebtcashbackmax; }
            set { ebtcashbackmax = value; }
        }
        private decimal? ebttransfee;
        public decimal? EBTTransFee
        {
            get { return ebttransfee; }
            set { ebttransfee = value; }
        }
        private decimal? debittransfee;
        public decimal? DebitTransFee
        {
            get { return debittransfee; }
            set { debittransfee = value; }
        }
        private decimal? debitaccessfee;
        public decimal? DebitAccessFee
        {
            get { return debitaccessfee; }
            set { debitaccessfee = value; }
        }
        private decimal? debitmonthlyfee;
        public decimal? DebitMonthlyFee
        {
            get { return debitmonthlyfee; }
            set { debitmonthlyfee = value; }
        }
        private decimal? debitcashbackmax;
        public decimal? DebitCashBackMax
        {
            get { return debitcashbackmax; }
            set { debitcashbackmax = value; }
        }
        private decimal? errvisadiscountrate;
        public decimal? ErrVisaDiscountRate
        {
            get { return errvisadiscountrate; }
            set { errvisadiscountrate = value; }
        }
        private decimal? errvisanonqualrate;
        public decimal? ErrVisaNonQualRate
        {
            get { return errvisanonqualrate; }
            set { errvisanonqualrate = value; }
        }
        private decimal? errmcdiscountrate;
        public decimal? ErrMCDiscountRate
        {
            get { return errmcdiscountrate; }
            set { errmcdiscountrate = value; }
        }
        private decimal? errmcnonqualrate;
        public decimal? ErrMCNonQualRate
        {
            get { return errmcnonqualrate; }
            set { errmcnonqualrate = value; }
        }
        private decimal? petroleumwextransfee;
        public decimal? PetroleumWEXTransFee
        {
            get { return petroleumwextransfee; }
            set { petroleumwextransfee = value; }
        }
        private decimal? petroleumvoyagertransfee;
        public decimal? PetroleumVoyagerTransFee
        {
            get { return petroleumvoyagertransfee; }
            set { petroleumvoyagertransfee = value; }
        }
        private decimal? visadiscountpercent;
        public decimal? VisaDiscountPercent
        {
            get { return visadiscountpercent; }
            set { visadiscountpercent = value; }
        }
        private decimal? visatransfee;
        public decimal? VisaTransFee
        {
            get { return visatransfee; }
            set { visatransfee = value; }
        }
        //PXP-4948 abarua
        private decimal? settlementfee;
        public decimal? SettlementFee
        {
            get { return settlementfee; }
            set { settlementfee = value; }
        }
        private decimal? amexsettlementfee;
        public decimal? AmexSettlementFee
        {
            get { return amexsettlementfee; }
            set { amexsettlementfee = value; }
        }
        private string customfeefield1;
        public string CustomFeeField1
        {
            get { return customfeefield1; }
            set { customfeefield1 = value; }
        }
        private string customfeefield2;
        public string CustomFeeField2
        {
            get { return customfeefield2; }
            set { customfeefield2 = value; }
        }
        private decimal? customfee1;
        public decimal? CustomFee1
        {
            get { return customfee1; }
            set { customfee1 = value; }
        }
        private decimal? customfee2;
        public decimal? CustomFee2
        {
            get { return customfee2; }
            set { customfee2 = value; }
        }
        private decimal? mcdiscountpercent;
        public decimal? MCDiscountPercent
        {
            get { return mcdiscountpercent; }
            set { mcdiscountpercent = value; }
        }
        private decimal? mctransfee;
        public decimal? MCTransFee
        {
            get { return mctransfee; }
            set { mctransfee = value; }
        }
        private decimal? amextransfee;
        public decimal? AmexTransFee
        {
            get { return amextransfee; }
            set { amextransfee = value; }
        }
        private decimal? discovertransfee;
        public decimal? DiscoverTransFee
        {
            get { return discovertransfee; }
            set { discovertransfee = value; }
        }
        private decimal? jcbtransfee;
        public decimal? JCBTransFee
        {
            get { return jcbtransfee; }
            set { jcbtransfee = value; }
        }
        private decimal? otherfeeamount1;
        public decimal? OtherFeeAmount1
        {
            get { return otherfeeamount1; }
            set { otherfeeamount1 = value; }
        }
        private decimal? otherfeeamount2;
        public decimal? OtherFeeAmount2
        {
            get { return otherfeeamount2; }
            set { otherfeeamount2 = value; }
        }
        private decimal? monthlyvolumebudget;
        public decimal? MonthlyVolumeBudget
        {
            get { return monthlyvolumebudget; }
            set { monthlyvolumebudget = value; }
        }
        private decimal? monthlyvolumeactual;
        public decimal? MonthlyVolumeActual
        {
            get { return monthlyvolumeactual; }
            set { monthlyvolumeactual = value; }
        }
        private decimal? averageticketbudget;
        public decimal? AverageTicketBudget
        {
            get { return averageticketbudget; }
            set { averageticketbudget = value; }
        }

        private decimal? averageticketactual;
        public decimal? AverageTicketActual
        {
            get { return averageticketactual; }
            set { averageticketactual = value; }
        }

        private decimal? achbatchfee;
        public decimal? ACHBatchFee
        {
            get { return achbatchfee; }
            set { achbatchfee = value; }
        }

        private decimal? voiceauthfee;
        public decimal? VoiceAuthFee
        {
            get { return voiceauthfee; }
            set { voiceauthfee = value; }
        }

        private decimal? avsvoiceauthfee;
        public decimal? AvsVoiceAuthFee
        {
            get { return avsvoiceauthfee; }
            set { avsvoiceauthfee = value; }
        }

        private decimal? avsfee;
        public decimal? AvsFee
        {
            get { return avsfee; }
            set { avsfee = value; }
        }

        private decimal? chargebackfee;
        public decimal? ChargeBackFee
        {
            get { return chargebackfee; }
            set { chargebackfee = value; }
        }

        private decimal fraudDisputeFee = decimal.Zero;
        public decimal FraudDisputeFee
        {
            get { return fraudDisputeFee; }
            set { fraudDisputeFee = value; }
        }

        //PXP-6183 abarua
        private decimal? wEXauthorizationfee;
        public decimal? WEXAuthorizationFee
        {
            get { return wEXauthorizationfee; }
            set { wEXauthorizationfee = value; }
        }
        private decimal? eBTtransactionfee;
        public decimal? EBTTransactionFee
        {
            get { return eBTtransactionfee; }
            set { eBTtransactionfee = value; }
        }

        private decimal? retrievalrequestfee;
        public decimal? RetrievalRequestFee
        {
            get { return retrievalrequestfee; }
            set { retrievalrequestfee = value; }
        }

        private decimal? returnitemfee;
        public decimal? ReturnItemFee
        {
            get { return returnitemfee; }
            set { returnitemfee = value; }
        }

        private decimal? monthlyminimumfee;
        public decimal? MonthlyMinimumFee
        {
            get { return monthlyminimumfee; }
            set { monthlyminimumfee = value; }
        }

        private decimal? statementfee;
        public decimal? StatementFee
        {
            get { return statementfee; }
            set { statementfee = value; }
        }

        private int highRiskMonitoringFee;
        public int HighRiskMonitoringFee
        {
            get { return highRiskMonitoringFee;  }
            set { highRiskMonitoringFee = value; }
        }

		private decimal? customizedstmtsetupfee;
        public decimal? CustomizedStmtSetupFee
        {
            get { return customizedstmtsetupfee; }
            set { customizedstmtsetupfee = value; }
        }

        private decimal? customizedstmtmonthlyfee;
        public decimal? CustomizedStmtMonthlyFee
        {
            get { return customizedstmtmonthlyfee; }
            set { customizedstmtmonthlyfee = value; }
        }
        private decimal? midqualifyingratepercent;
        public decimal? MidQualifyingRatePercent
        {
            get { return midqualifyingratepercent; }
            set { midqualifyingratepercent = value; }
        }

        private decimal? midqualifyingratefee;
        public decimal? MidQualifyingRateFee
        {
            get { return midqualifyingratefee; }
            set { midqualifyingratefee = value; }
        }

        private decimal? nonqualifyingratepercent;
        public decimal? NonQualifyingRatePercent
        {
            get { return nonqualifyingratepercent; }
            set { nonqualifyingratepercent = value; }
        }

        private decimal? nonqualifyingratefee;
        public decimal? NonQualifyingRateFee
        {
            get { return nonqualifyingratefee; }
            set { nonqualifyingratefee = value; }
        }

        private decimal? annualfee;
        public decimal? AnnualFee
        {
            get { return annualfee; }
            set { annualfee = value; }
        }

        private decimal? applicationfee;
        public decimal? ApplicationFee
        {
            get { return applicationfee; }
            set { applicationfee = value; }
        }

        private decimal? merchantclub;
        public decimal? MerchantClub
        {
            get { return merchantclub; }
            set { merchantclub = value; }
        }

        private decimal? maintenancefee;
        public decimal? MaintenanceFee
        {
            get { return maintenancefee; }
            set { maintenancefee = value; }
        }

        private decimal? giftcardtransfeelocal;
        public decimal? GiftCardTransFeeLocal
        {
            get { return giftcardtransfeelocal; }
            set { giftcardtransfeelocal = value; }
        }

        private decimal? giftcardtransfee800;
        public decimal? GiftCardTransFee800
        {
            get { return giftcardtransfee800; }
            set { giftcardtransfee800 = value; }
        }

        private decimal? giftcardachfee;
        public decimal? GiftCardAchFee
        {
            get { return giftcardachfee; }
            set { giftcardachfee = value; }
        }

        private decimal? giftcardstatementfee;
        public decimal? GiftCardStatementFee
        {
            get { return giftcardstatementfee; }
            set { giftcardstatementfee = value; }
        }

        private decimal? callcardtransfeelocal;
        public decimal? CallCardTransFeeLocal
        {
            get { return callcardtransfeelocal; }
            set { callcardtransfeelocal = value; }
        }

        private decimal? callcardachfee;
        public decimal? CallCardAchFee
        {
            get { return callcardachfee; }
            set { callcardachfee = value; }
        }

        private decimal? callcardstatementfee;
        public decimal? CallCardStatementFee
        {
            get { return callcardstatementfee; }
            set { callcardstatementfee = value; }
        }

        private decimal? callcardcommissionpercent;
        public decimal? CallCardCommissionPercent
        {
            get { return callcardcommissionpercent; }
            set { callcardcommissionpercent = value; }
        }

        private decimal? internettransfee;
        public decimal? InternetTransFee
        {
            get { return internettransfee; }
            set { internettransfee = value; }
        }

        private decimal? internetgatewayfee;
        public decimal? InternetGatewayFee
        {
            get { return internetgatewayfee; }
            set { internetgatewayfee = value; }
        }

        private decimal? internethostingfee;
        public decimal? InternetHostingFee
        {
            get { return internethostingfee; }
            set { internethostingfee = value; }
        }

        private decimal? internetdesignfeehr;
        public decimal? InternetDesignFeeHr
        {
            get { return internetdesignfeehr; }
            set { internetdesignfeehr = value; }
        }

        private decimal? internetshoppingcartfee;
        public decimal? InternetShoppingCartFee
        {
            get { return internetshoppingcartfee; }
            set { internetshoppingcartfee = value; }
        }

        private decimal? internetmonthlyfee;
        public decimal? InternetMonthlyFee
        {
            get { return internetmonthlyfee; }
            set { internetmonthlyfee = value; }
        }

        private decimal? loyaltytransactionfeelocal;
        public decimal? LoyaltyTransactionFeeLocal
        {
            get { return loyaltytransactionfeelocal; }
            set { loyaltytransactionfeelocal = value; }
        }

        private decimal? loyaltytransfee800;
        public decimal? LoyaltyTransFee800
        {
            get { return loyaltytransfee800; }
            set { loyaltytransfee800 = value; }
        }

        private decimal? loyaltyachfee;
        public decimal? LoyaltyAchFee
        {
            get { return loyaltyachfee; }
            set { loyaltyachfee = value; }
        }

        private decimal? loyaltystatementfee;
        public decimal? LoyaltyStatementFee
        {
            get { return loyaltystatementfee; }
            set { loyaltystatementfee = value; }
        }

        private decimal? privatecarddesignfee;
        public decimal? PrivateCardDesignFee
        {
            get { return privatecarddesignfee; }
            set { privatecarddesignfee = value; }
        }

        private decimal? privatecardcosthr;
        public decimal? PrivateCardCostHr
        {
            get { return privatecardcosthr; }
            set { privatecardcosthr = value; }
        }

        private decimal? visaifapercent;
        public decimal? VisaIFAPercent
        {
            get { return visaifapercent; }
            set { visaifapercent = value; }
        }

        private decimal? visaifafee;
        public decimal? VisaIFAFee
        {
            get { return visaifafee; }
            set { visaifafee = value; }
        }

        private decimal? mastercardifapercent;
        public decimal? MasterCardIFAPercent
        {
            get { return mastercardifapercent; }
            set { mastercardifapercent = value; }
        }

        private decimal? mastercardifafee;
        public decimal? MasterCardIFAFee
        {
            get { return mastercardifafee; }
            set { mastercardifafee = value; }
        }

        private decimal? wirelessstmntfee;
        public decimal? WirelessStmntFee
        {
            get { return wirelessstmntfee; }
            set { wirelessstmntfee = value; }
        }

        private DateTime? effectivedate;
        public DateTime? EffectiveDate
        {
            get { return effectivedate; }
            set { effectivedate = value; }
        }

        private string lastupdatedby;
        public string LastUpdatedBy
        {
            get { return lastupdatedby; }
            set { lastupdatedby = value; }
        }

        private DateTime? lastupdated;
        public DateTime? LastUpdated
        {
            get { return lastupdated; }
            set { lastupdated = value; }
        }

        private decimal? giftcardpertransfee;
        public decimal? GiftCardPerTransFee
        {
            get { return giftcardpertransfee; }
            set { giftcardpertransfee = value; }
        }

        private decimal? amexdiscapprovedfee;
        public decimal? AmexDiscApprovedFee
        {
            get { return amexdiscapprovedfee; }
            set { amexdiscapprovedfee = value; }
        }

        private decimal? amexdiscactivationfee;
        public decimal? AmexDiscActivationFee
        {
            get { return amexdiscactivationfee; }
            set { amexdiscactivationfee = value; }
        }

        private decimal? amexdiscmemberfee;
        public decimal? AmexDiscMemberFee
        {
            get { return amexdiscmemberfee; }
            set { amexdiscmemberfee = value; }
        }

        private decimal? discoverdiscrate;
        public decimal? DiscoverDiscRate
        {
            get { return discoverdiscrate; }
            set { discoverdiscrate = value; }
        }

        private decimal? giftcardreturnitemfee;
        public decimal? GiftCardReturnItemFee
        {
            get { return giftcardreturnitemfee; }
            set { giftcardreturnitemfee = value; }
        }

        private decimal? svtransfeeactivate;
        public decimal? SVTransFeeActivate
        {
            get { return svtransfeeactivate; }
            set { svtransfeeactivate = value; }
        }

        private decimal? svtransfeerecharge;
        public decimal? SVTransFeeRecharge
        {
            get { return svtransfeerecharge; }
            set { svtransfeerecharge = value; }
        }

        private decimal? svtransfeereturn;
        public decimal? SVTransFeeReturn
        {
            get { return svtransfeereturn; }
            set { svtransfeereturn = value; }
        }

        private decimal? svtransfeesales;
        public decimal? SVTransFeeSales
        {
            get { return svtransfeesales; }
            set { svtransfeesales = value; }
        }

        private decimal? svtransfeebalinq;
        public decimal? SVTransFeeBalInq
        {
            get { return svtransfeebalinq; }
            set { svtransfeebalinq = value; }
        }

        private decimal? svtransfeedeclines;
        public decimal? SVTransFeeDeclines
        {
            get { return svtransfeedeclines; }
            set { svtransfeedeclines = value; }
        }

        private bool? suppressnmcintfees;
        public bool? SuppressNmcIntFees
        {
            get { return suppressnmcintfees; }
            set { suppressnmcintfees = value; }
        }

        private decimal? gatewayfee;
        public decimal? GatewayFee
        {
            get { return gatewayfee; }
            set { gatewayfee = value; }
        }
        private decimal? mfservicefee;
        public decimal? MFServiceFee
        {
            get { return mfservicefee; }
            set { mfservicefee = value; }
        }

        private decimal? wirelessservicefee;
        public decimal? WirelessServiceFee
        {
            get { return wirelessservicefee; }
            set { wirelessservicefee = value; }
        }

        private decimal? wirelesspertrans;
        public decimal? WirelessPerTrans
        {
            get { return wirelesspertrans; }
            set { wirelesspertrans = value; }
        }

        private decimal? verisignservicefee;
        public decimal? VerisignServiceFee
        {
            get { return verisignservicefee; }
            set { verisignservicefee = value; }
        }

        private decimal? verisignpertrans;
        public decimal? VerisignPerTrans
        {
            get { return verisignpertrans; }
            set { verisignpertrans = value; }
        }

        private decimal? vmcdiscountreserve;
        public decimal? vmcDiscountReserve
        {
            get { return vmcdiscountreserve; }
            set { vmcdiscountreserve = value; }
        }

        private decimal? reservepercent;
        public decimal? ReservePercent
        {
            get { return reservepercent; }
            set { reservepercent = value; }
        }

        private decimal? pcifee;
        public decimal? PCIFee
        {
            get { return pcifee; }
            set { pcifee = value; }
        }

        private decimal? interchangeplus;
        public decimal? InterchangePlus
        {
            get { return interchangeplus; }
            set { interchangeplus = value; }
        }

        private decimal? interchangeperitem;
        public decimal? InterchangePerItem
        {
            get { return interchangeperitem; }
            set { interchangeperitem = value; }
        }

        private decimal? checkcarddiscountrate;
        public decimal? CheckCardDiscountRate
        {
            get { return checkcarddiscountrate; }
            set { checkcarddiscountrate = value; }
        }

        private decimal? checkcardtransfee;
        public decimal? CheckCardTransFee
        {
            get { return checkcardtransfee; }
            set { checkcardtransfee = value; }
        }

        private decimal? gatewaymonthlyfee;
        public decimal? GatewayMonthlyFee
        {
            get { return gatewaymonthlyfee; }
            set { gatewaymonthlyfee = value; }
        }

        private decimal? gatewaytransfee;
        public decimal? GatewayTransFee
        {
            get { return gatewaytransfee; }
            set { gatewaytransfee = value; }
        }

        private decimal? gatewaysetupfee;
        public decimal? GatewaySetupFee
        {
            get { return gatewaysetupfee; }
            set { gatewaysetupfee = value; }
        }

        private decimal? fraudxptransfee;
        public decimal? FraudXPTransFee
        {
            get { return fraudxptransfee; }
            set { fraudxptransfee = value; }
        }

        private decimal? fraudxpmonthlyfee;
        public decimal? FraudXPMonthlyFee
        {
            get { return fraudxpmonthlyfee; }
            set { fraudxpmonthlyfee = value; }
        }

        private decimal? fraudxpsetupfee;
        public decimal? FraudXPSetupFee
        {
            get { return fraudxpsetupfee; }
            set { fraudxpsetupfee = value; }
        }

        private decimal? debitdiscount;
        public decimal? DebitDiscount
        {
            get { return debitdiscount; }
            set { debitdiscount = value; }
        }

        private decimal? upfrontreserve;
        public decimal? UpfrontReserve
        {
            get { return upfrontreserve; }
            set { upfrontreserve = value; }
        }

        private bool? includeach;
        public bool? IncludeACH
        {
            get { return includeach; }
            set { includeach = value; }
        }

        private decimal? achtransfee;
        public decimal? AchTransFee
        {
            get { return achtransfee; }
            set { achtransfee = value; }
        }

        private decimal? achreturnfee;
        public decimal? AchReturnFee
        {
            get { return achreturnfee; }
            set { achreturnfee = value; }
        }

        private decimal? achoverdraftfee;
        public decimal? AchOverdraftFee
        {
            get { return achoverdraftfee; }
            set { achoverdraftfee = value; }
        }

        private decimal? achdiscountfee;
        public decimal? AchDiscountFee
        {
            get { return achdiscountfee; }
            set { achdiscountfee = value; }
        }
        //PXP-2680
        private decimal? achdiscountfee_dollar;
        public decimal? AchDiscountFee_Dollar
        {
            get { return achdiscountfee_dollar; }
            set { achdiscountfee_dollar = value; }
        }

        private decimal? achmonthlyminfee;
        public decimal? AchMonthlyMinFee
        {
            get { return achmonthlyminfee; }
            set { achmonthlyminfee = value; }
        }

        private decimal? achstatementfee;
        public decimal? AchStatementFee
        {
            get { return achstatementfee; }
            set { achstatementfee = value; }
        }

        private string locationtypesuid;
        public string LocationTypesUID
        {
            get { return locationtypesuid; }
            set { locationtypesuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string squarefootageuid;
        public string SquareFootageUID
        {
            get { return squarefootageuid; }
            set { squarefootageuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string areazonesuid;
        public string AreaZonesUID
        {
            get { return areazonesuid; }
            set { areazonesuid = CommonUtility.Util.IsValidGuid(value) ? value : null; }
        }

        private string irsreporting;
        public string IRSReporting
        {
            get { return irsreporting; }
            set { irsreporting = value; }
        }

        private int? laststep;
        public int? LastStep
        {
            get { return laststep; }
            set { laststep = value; }
        }

        private bool? productionmode;
        public bool? ProductionMode
        {
            get { return productionmode; }
            set { productionmode = value; }
        }

        private decimal? wirelesssetupfee;
        public decimal? WirelessSetupFee
        {
            get { return wirelesssetupfee; }
            set { wirelesssetupfee = value; }
        }

        private string pricingtype;
        public string PricingType
        {
            get { return pricingtype; }
            set { pricingtype = value; }
        }

        private string ipAddress;
        public string IPAddress
        {
            get { return ipAddress; }
            set { ipAddress = value; }
        }

        private int? themeid;
        public int? ThemeID
        {
            get { return themeid; }
            set { themeid = value; }
        }

        private string amexmid;
        public string AMEXMID
        {
            get { return amexmid; }
            set { amexmid = value; }
        }

        private string guarantor;
        public string Guarantor
        {
            get { return guarantor; }
            set { guarantor = value; }
        }

        private string specialrequest;
        public string SpecialRequest
        {
            get { return specialrequest; }
            set { specialrequest = value; }
        }

        private decimal? productssoldtoconsumers;
        public decimal? ProductsSoldToConsumers
        {
            get { return productssoldtoconsumers; }
            set { productssoldtoconsumers = value; }
        }

        private decimal? productsoldtobusinesses;
        public decimal? ProductsSoldToBusinesses
        {
            get { return productsoldtobusinesses; }
            set { productsoldtobusinesses = value; }
        }

        [ParameterIgnore()]
        public string LastStepText
        {
            get
            {
                switch (LastStep)
                {
                    case 0:
                        return "Business";

                    case 1:
                        return "Owners";

                    case 2:
                        return "Processing";

                    case 3:
                        return "Merchant Bank";

                    case 4:
                        return "Documents";

                    case 5:
                        return "Summary";

                    //case 6:
                    //    return "Program Guide";

                    //case 7:
                    //    return "Application";

                    case 6:
                        return "Completed";

                    default:
                        return null;
                }
            }
        }

        private string theme;
        [ParameterIgnore()]
        public string Theme
        {
            get { return theme; }
            set { theme = value; }
        }

        private decimal internationalsales = 0.0M;
        public decimal InternationalSales
        {
            get { return internationalsales; }
            set { internationalsales = value; }
        }

        private decimal consumersdeposit = 0.0M;
        public decimal ConsumersDeposit
        {
            get { return consumersdeposit; }
            set { consumersdeposit = value; }
        }

        private string productowner;
        public string ProductOwner
        {
            get { return productowner; }
            set { productowner = value; }
        }

        private string fulfilmenthouse;
        public string FulfilmentHouse
        {
            get { return fulfilmenthouse; }
            set { fulfilmenthouse = value; }
        }
        /// <summary>
        /// US-3170 AppXP: Add question 12 and 13 in MOTO/Internet Questionaire
        /// </summary>
        private string m_CRM_Name;
        public string CRM_Name
        {
            get { return m_CRM_Name; }
            set { m_CRM_Name = value; }
        }
        //PXP-7899 Sanidhya Start
        private string m_OtherCRM_Name;
        public string OtherCRM_Name
        {
            get { return m_OtherCRM_Name; }
            set { m_OtherCRM_Name = value; }
        }
        //DM-2404 Emanuel Enriquez
        private int? m_CRMID;
        public int? CRMID
        {
            get { return m_CRMID; }
            set { m_CRMID = value; }
        }
        //PXP-7899 Sanidhya End
        //PXP-8408 Sanidhya Start
        private string m_CRMVendorUID;
        public string CRMVendorUID
        {
            get { return m_CRMVendorUID; }
            set { m_CRMVendorUID = value; }
        }
        //PXP-8408 Sanidhya End
        private string m_Call_Name;
        public string Call_Name
        {
            get { return m_Call_Name; }
            set { m_Call_Name = value; }
        }


        private string purchasecomplete;
        public string PurchaseComplete
        {
            get { return purchasecomplete; }
            set { purchasecomplete = value; }
        }

        private string timeofauthorization;
        public string TimeofAuthorization
        {
            get { return timeofauthorization; }
            set { timeofauthorization = value; }
        }

        private string vendors;
        public string Vendors
        {
            get { return vendors; }
            set { vendors = value; }
        }

        private string warranty;
        public string Warranty
        {
            get { return warranty; }
            set { warranty = value; }
        }

        private string previousprocessor;
        public string PreviousProcessor
        {
            get { return previousprocessor; }
            set { previousprocessor = value; }
        }

        private DateTime? terminationdate;
        public DateTime? TerminationDate
        {
            get { return terminationdate; }
            set { terminationdate = value; }
        }

        private string software;
        public string Software
        {
            get { return software; }
            set { software = value; }
        }

        private string network;
        public string Network
        {
            get { return network; }
            set { network = value; }
        }

        private decimal delivery07 = 0.0M;
        public decimal Delivery07
        {
            get { return delivery07; }
            set { delivery07 = value; }
        }

        private decimal delivery08 = 0.0M;
        public decimal Delivery08
        {
            get { return delivery08; }
            set { delivery08 = value; }
        }

        private decimal delivery15 = 0.0M;
        public decimal Delivery15
        {
            get { return delivery15; }
            set { delivery15 = value; }
        }

        private decimal delivery30 = 0.0M;
        public decimal Delivery30
        {
            get { return delivery30; }
            set { delivery30 = value; }
        }

        private decimal? vruarufee = decimal.Zero;
        public decimal? VRUARUFee
        {
            get { return vruarufee; }
            set { vruarufee = value; }
        }
        private decimal? regulatoryfee = decimal.Zero;
        public decimal? RegulatoryFee
        {
            get { return regulatoryfee; }
            set { regulatoryfee = value; }
        }
        private int zid;
        [ParameterIgnore()]
        public int ZID
        {
            get { return zid; }
            set { zid = value; }
        }

        private string referencenumber;
        public string ReferenceNumber
        {
            get { return referencenumber; }
            set { referencenumber = value; }
        }

        private DateTime? completeddate;
        public DateTime? CompletedDate
        {
            get { return completeddate; }
            set { completeddate = value; }
        }

        private decimal? errvisaauthfee = decimal.Zero;
        public decimal? ErrVisaAuthFee
        {
            get { return errvisaauthfee; }
            set { errvisaauthfee = value; }
        }

        private decimal? visaInterchangebaserate = decimal.Zero;
        public decimal? VisaInterchangeBaseRate
        {
            get { return visaInterchangebaserate; }
            set { visaInterchangebaserate = value; }
        }

        private decimal? mcInterchangebaserate = decimal.Zero;
        public decimal? MCInterchangeBaseRate
        {
            get { return mcInterchangebaserate; }
            set { mcInterchangebaserate = value; }
        }

        private decimal? discInterchangebaserate = decimal.Zero;
        public decimal? DiscInterchangeBaseRate
        {
            get { return discInterchangebaserate; }
            set { discInterchangebaserate = value; }
        }

        private string salesMethod;
        [ParameterIgnore()]
        public string SalesMethod
        {
            get { return salesMethod; }
            set { salesMethod = value; }
        }

        private int? leadid;
        public int? LeadID
        {
            get { return leadid; }
            set { leadid = value; }
        }

        private bool reviewapp;
        public bool ReviewApp
        {
            get { return reviewapp; }
            set { reviewapp = value; }

        }

        private int fileid;
        [ParameterIgnore()]
        public int FileID
        {
            get { return fileid; }
            set { fileid = value; }
        }

        private int agentbankfileid;
        public int AgentBankFileID
        {
            get { return agentbankfileid; }
            set { agentbankfileid = value; }
        }

        public int EquipmentProviderID
        {
            set;
            get;
        }

        public int EquipmentSetupTypeID
        {
            set;
            get;
        }

        private string m_TerminalModel = string.Empty;
        public string TerminalModel
        {
            set
            {
                m_TerminalModel = value;
            }
            get
            {
                return m_TerminalModel;
            }
        }

        public int TerminalConnectionID
        {
            set;
            get;
        }

        private string m_IsPinDebitRequired = string.Empty;
        public string IsPinDebitRequired
        {
            set
            {
                m_IsPinDebitRequired = value;
            }
            get
            {
                return m_IsPinDebitRequired;
            }
        }

        private string m_IsPinPadNeeded = string.Empty;
        public string IsPinPadNeeded
        {
            set
            {
                m_IsPinPadNeeded = value;
            }
            get
            {
                return m_IsPinPadNeeded;
            }
        }

        private string m_IsWirelessTerminalRequired = string.Empty;
        public string IsWirelessTerminalRequired
        {
            set
            {
                m_IsWirelessTerminalRequired = value;
            }
            get
            {
                return m_IsWirelessTerminalRequired;
            }
        }

        private string m_IsCheckServiceRequired = string.Empty;
        public string IsCheckServiceRequired
        {
            set
            {
                m_IsCheckServiceRequired = value;
            }
            get
            {
                return m_IsCheckServiceRequired;
            }
        }

        private string m_IsThereExistingVendor = string.Empty;
        public string IsThereExistingVendor
        {
            set
            {
                m_IsThereExistingVendor = value;
            }
            get
            {
                return m_IsThereExistingVendor;
            }
        }


        private string m_VendorName = string.Empty;
        public string VendorName
        {
            set
            {
                m_VendorName = value;
            }
            get
            {
                return m_VendorName;
            }
        }


        private string m_VendorEntitlementNumbers = string.Empty;
        public string VendorEntitlementNumbers
        {
            set
            {
                m_VendorEntitlementNumbers = value;
            }
            get
            {
                return m_VendorEntitlementNumbers;
            }
        }

        private string m_IsCheckReaderRequired = string.Empty;
        public string IsCheckReaderRequired
        {
            set
            {
                m_IsCheckReaderRequired = value;
            }
            get
            {
                return m_IsCheckReaderRequired;
            }
        }

        private string m_IsPetroleumTransRequired = string.Empty;
        public string IsPetroleumTransRequired
        {
            set
            {
                m_IsPetroleumTransRequired = value;
            }
            get
            {
                return m_IsPetroleumTransRequired;
            }
        }

        private string m_IsWrightExpressAccepted = string.Empty;
        public string IsWrightExpressAccepted
        {
            set
            {
                m_IsWrightExpressAccepted = value;
            }
            get
            {
                return m_IsWrightExpressAccepted;
            }
        }

        private string m_WEXEntitlementNumber = string.Empty;
        public string WEXEntitlementNumber
        {
            set
            {
                m_WEXEntitlementNumber = value;
            }
            get
            {
                return m_WEXEntitlementNumber;
            }
        }

        private string m_IsVoyagerAccepted = string.Empty;
        public string IsVoyagerAccepted
        {
            set
            {
                m_IsVoyagerAccepted = value;
            }
            get
            {
                return m_IsVoyagerAccepted;
            }
        }

        private string m_VoyagerEntitlementNumber = string.Empty;
        public string VoyagerEntitlementNumber
        {
            set
            {
                m_VoyagerEntitlementNumber = value;
            }
            get
            {
                return m_VoyagerEntitlementNumber;
            }
        }

        private string m_IsEBTTransRequired = string.Empty;
        public string IsEBTTransRequired
        {
            set
            {
                m_IsEBTTransRequired = value;
            }
            get
            {
                return m_IsEBTTransRequired;
            }
        }

        private string m_IsFoodStampNeeded = string.Empty;
        public string IsFoodStampNeeded
        {
            set
            {
                m_IsFoodStampNeeded = value;
            }
            get
            {
                return m_IsFoodStampNeeded;
            }
        }

        private string m_IsCashBenefitNeeded = string.Empty;
        public string IsCashBenefitNeeded
        {
            set
            {
                m_IsCashBenefitNeeded = value;
            }
            get
            {
                return m_IsCashBenefitNeeded;
            }
        }

        private string m_IsPurchaseWithCashbackNeeded = string.Empty;
        public string IsPurchaseWithCashbackNeeded
        {
            set
            {
                m_IsPurchaseWithCashbackNeeded = value;
            }
            get
            {
                return m_IsPurchaseWithCashbackNeeded;
            }
        }

        private string m_FCSEntitlementNumber = string.Empty;
        public string FCSEntitlementNumber
        {
            set
            {
                m_FCSEntitlementNumber = value;
            }
            get
            {
                return m_FCSEntitlementNumber;
            }
        }

        public int GatewayProviderID
        {
            set;
            get;
        }

        private string m_SoftwareVendor = string.Empty;
        public string SoftwareVendor
        {
            set
            {
                m_SoftwareVendor = value;
            }
            get
            {
                return m_SoftwareVendor;
            }
        }

        private string m_CurrentEquipment = string.Empty;
        public string CurrentEquipment
        {
            set
            {
                m_CurrentEquipment = value;
            }
            get
            {
                return m_CurrentEquipment;
            }
        }

        public int EquipmentBillPartyID
        {
            set;
            get;
        }

        private string m_CompletionDeploymentContact = string.Empty;
        public string CompletionDeploymentContact
        {
            set
            {
                m_CompletionDeploymentContact = value;
            }
            get
            {
                return m_CompletionDeploymentContact;
            }
        }

        private string m_IsMerchantClubSetupRequired = string.Empty;
        public string IsMerchantClubSetupRequired
        {
            set
            {
                m_IsMerchantClubSetupRequired = value;
            }
            get
            {
                return m_IsMerchantClubSetupRequired;
            }
        }

        private string m_SimCard = string.Empty;
        public string SimCard
        {
            set
            {
                m_SimCard = value;
            }
            get
            {
                return m_SimCard;
            }
        }

        private string m_SerialNumber = string.Empty;
        public string SerialNumber
        {
            set
            {
                m_SerialNumber = value;
            }
            get
            {
                return m_SerialNumber;
            }
        }

        public string IsAmexStatementSeperate
        {
            set;
            get;
        }

        private decimal? completedpercent = decimal.Zero;
        public decimal? CompletedPercent
        {
            get { return completedpercent; }
            set { completedpercent = value; }
        }

        private string m_BankAddress = string.Empty;
        public string BankAddress
        {
            set
            {
                m_BankAddress = value;
            }
            get
            {
                return m_BankAddress;
            }
        }

        private string m_BankCityStateZip = string.Empty;
        public string BankCityStateZip
        {
            set
            {
                m_BankCityStateZip = value;
            }
            get
            {
                return m_BankCityStateZip;
            }
        }

        private string m_BankAccountType = string.Empty;
        public string BankAccountType
        {
            set
            {
                m_BankAccountType = value;
            }
            get
            {
                return m_BankAccountType;
            }
        }

        private string m_BankPhone = string.Empty;
        public string BankPhone
        {
            set
            {
                m_BankPhone = value;
            }
            get
            {
                return m_BankPhone;
            }
        }

        private string m_CustomerServicePhone = string.Empty;
        public string CustomerServicePhone
        {
            set
            {
                m_CustomerServicePhone = value;
            }
            get
            {
                return m_CustomerServicePhone;
            }
        }

        //MOTO Questionnaire

        private string m_IsThirdParty = string.Empty;
        public string IsThirdParty
        {
            set
            {
                m_IsThirdParty = value;
            }
            get
            {
                return m_IsThirdParty;
            }
        }

        private string m_IsWebsite = string.Empty;
        public string IsWebsite
        {
            set
            {
                m_IsWebsite = value;
            }
            get
            {
                return m_IsWebsite;
            }
        }

        private string m_IsConsumers = string.Empty;
        public string IsConsumers
        {
            set
            {
                m_IsConsumers = value;
            }
            get
            {
                return m_IsConsumers;
            }
        }

        private string m_IsCRMVendor = string.Empty;
        public string IsCRMVendor
        {
            set
            {
                m_IsCRMVendor = value;
            }
            get
            {
                return m_IsCRMVendor;
            }
        }
        //PXP-7899 Sanidhya Start
        private string m_IsOtherCRMName = string.Empty;
        public string IsOtherCRMName
        {
            set
            {
                m_IsOtherCRMName = value;
            }
            get
            {
                return m_IsOtherCRMName;
            }
        }
        //PXP-7899 Sanidhya End
        //Start PXP-6055 Fady Massoud 07/26/2018
        private string m_IsShoppingCart = string.Empty;
        public string IsShoppingCart
        {
            set { m_IsShoppingCart = value; }
            get { return m_IsShoppingCart; }
        }

        private string m_ShoppingCart_Name;
        public string ShoppingCart_Name
        {
            get { return m_ShoppingCart_Name; }
            set { m_ShoppingCart_Name = value; }
        }
        //End PXP-6055 Fady Massoud 07/26/2018
        private string m_IsCallCenter = string.Empty;
        public string IsCallCenter
        {
            set
            {
                m_IsCallCenter = value;
            }
            get
            {
                return m_IsCallCenter;
            }
        }
        private string m_IsFulfillment = string.Empty;
        public string IsFulfillment
        {
            set
            {
                m_IsFulfillment = value;
            }
            get
            {
                return m_IsFulfillment;
            }
        }


        private string m_IsVendorList = string.Empty;
        public string IsVendorList
        {
            set
            {
                m_IsVendorList = value;
            }
            get
            {
                return m_IsVendorList;
            }
        }

        private string m_IsSeasonal = string.Empty;
        public string IsSeasonal
        {
            set
            {
                m_IsSeasonal = value;
            }
            get
            {
                return m_IsSeasonal;
            }
        }

        private int m_CorporateSignatureID;
        [ParameterIgnore()]
        public int CorporateSignatureID
        {
            set
            {
                m_CorporateSignatureID = value;
            }
            get
            {
                return m_CorporateSignatureID;
            }
        }

        private byte[] m_CorporateSignature;
        [ParameterIgnore()]
        public byte[] CorporateSignature
        {
            set
            {
                m_CorporateSignature = value;
            }
            get
            {
                return m_CorporateSignature;
            }
        }

        private string m_CorporateSignatureName = string.Empty;
        [ParameterIgnore()]
        public string CorporateSignatureName
        {
            set
            {
                m_CorporateSignatureName = value;
            }
            get
            {
                return m_CorporateSignatureName;
            }
        }

        private string m_BusinessMailingAddress2 = string.Empty;
        public string BusinessMailingAddress2 { get { return m_BusinessMailingAddress2; } set { m_BusinessMailingAddress2 = value; } }


        private bool? isagree;
        public bool? IsAgree
        {
            get { return isagree; }
            set { isagree = value; }
        }


        private bool? isguaranty;
        public bool? IsGuaranty
        {
            get { return isguaranty; }
            set { isguaranty = value; }
        }

        private bool isfcraagree = false;
        public bool IsFCRAAgree
        {
            get { return isfcraagree; }
            set { isfcraagree = value; }
        }

        [ParameterIgnore()]
        public AppsBank BankApplicationType
        {
            get
            {
                switch (this.fileid)
                {
                    case 2:
                        return AppsBank.ACHOnly;
                    case 1:
                    case 6:
                        return AppsBank.Wells;
                    case 3:
                    case 4:
                    case 5:
                        return AppsBank.Woodforest;
                    case 7:
                        return AppsBank.BMO_Harris;
                    case 8:
                        return AppsBank.BBVA;
                    default:
                        return AppsBank.Unknown;
                }
            }
        }

        protected int _AmexServiceTypeID = 0;

        public int AmexServiceTypeID
        {
            get
            {
                return this._AmexServiceTypeID;
            }
            set
            {
                this._AmexServiceTypeID = value;
            }
        }

        private decimal tieredamextransfee = decimal.Zero;
        public decimal TieredAmexTransFee
        {
            get { return tieredamextransfee; }
            set { tieredamextransfee = value; }
        }

        private decimal tieredamexqualrate = decimal.Zero;
        public decimal TieredAmexQualRate
        {
            get { return tieredamexqualrate; }
            set { tieredamexqualrate = value; }
        }

        private decimal tieredamexmidqualrate = decimal.Zero;
        public decimal TieredAmexMidQualRate
        {
            get { return tieredamexmidqualrate; }
            set { tieredamexmidqualrate = value; }
        }

        private decimal tieredamexnonqualrate = decimal.Zero;
        public decimal TieredAmexNonQualRate
        {
            get { return tieredamexnonqualrate; }
            set { tieredamexnonqualrate = value; }
        }

        private decimal erramextransfee = decimal.Zero;
        public decimal ErrAmexTransFee
        {
            get { return erramextransfee; }
            set { erramextransfee = value; }
        }

        private decimal erramexqualrate = decimal.Zero;
        public decimal ErrAmexQualRate
        {
            get { return erramexqualrate; }
            set { erramexqualrate = value; }
        }

        private decimal erramexnonqualrate = decimal.Zero;
        public decimal ErrAmexNonQualRate
        {
            get { return erramexnonqualrate; }
            set { erramexnonqualrate = value; }
        }

        private decimal interchangeamextransfee = decimal.Zero;
        public decimal InterchangeAmexTransFee
        {
            get { return interchangeamextransfee; }
            set { interchangeamextransfee = value; }
        }

        private decimal interchangeamexrate = decimal.Zero;
        public decimal InterchangeAmexRate
        {
            get { return interchangeamexrate; }
            set { interchangeamexrate = value; }
        }

        private string footer;
        [ParameterIgnore()]
        public string Footer
        {
            get { return footer; }
            set { footer = value; }
        }
        //Code added by Amit for PXP-4952
        private decimal cashIssuanceAmount = decimal.Zero;
        public decimal CashIssuanceAmount
        {
            get { return cashIssuanceAmount; }
            set { cashIssuanceAmount = value; }
        }

        //PXP-6023 abarua
        protected string _deployType = string.Empty;
        public string DeployType
        {
            get
            {
                return this._deployType;
            }
            set
            {
                this._deployType = value;
            }
        }

        //PXP-6023 abarua
        public int VarStageType
        {
            set;
            get;
        }

        public int GatewayPaysafeSetupType
        {
            set;
            get;
        }

        private string m_VARStageOtherSpecify = string.Empty;
        public string VARStageOtherSpecify
        {
            set
            {
                m_VARStageOtherSpecify = value;
            }
            get
            {
                return m_VARStageOtherSpecify;
            }
        }

        //End Code added by Amit for PXP-4952

        //Code added by Amit for PXP-5466
        private decimal tieredPricingESATransFee = decimal.Zero;
        public decimal TieredPricingESATransFee
        {
            get { return tieredPricingESATransFee; }
            set { tieredPricingESATransFee = value; }
        }
        private decimal interChangeESATransFee = decimal.Zero;
        public decimal InterChangeESATransFee
        {
            get { return interChangeESATransFee; }
            set { interChangeESATransFee = value; }
        }
        private decimal errESATransFee = decimal.Zero;
        public decimal ERRESATransFee
        {
            get { return errESATransFee; }
            set { errESATransFee = value; }
        }
        //End Code added by Amit for PXP-5466

        //Code added by Amit for PXP-4951
        private decimal tinfoAverageMonthlyVolume = decimal.Zero;
        public decimal TinfoAverageMonthlyVolume
        {
            get { return tinfoAverageMonthlyVolume; }
            set { tinfoAverageMonthlyVolume = value; }
        }
        private decimal tinfoAverageTransactionVolume = decimal.Zero;
        public decimal TinfoAverageTransactionVolume
        {
            get { return tinfoAverageTransactionVolume; }
            set { tinfoAverageTransactionVolume = value; }
        }
        private decimal tinfoHighestTransactionVolume = decimal.Zero;
        public decimal TinfoHighestTransactionVolume
        {
            get { return tinfoHighestTransactionVolume; }
            set { tinfoHighestTransactionVolume = value; }
        }
        //Code modified by amit for PXP -6006 
        private long tinfoEstimatedMonthlyVolume = 0;
        public long TinfoEstimatedMonthlyVolume
        {
            get { return tinfoEstimatedMonthlyVolume; }
            set { tinfoEstimatedMonthlyVolume = value; }
        }
        private long tinfoEstimatedMonthlyCredits = 0;
        public long TinfoEstimatedMonthlyCredits
        {
            get { return tinfoEstimatedMonthlyCredits; }
            set { tinfoEstimatedMonthlyCredits = value; }
        }
        private long tinfoEstimatedMonthlyReturns = 0;
        public long TinfoEstimatedMonthlyReturns
        {
            get { return tinfoEstimatedMonthlyReturns; }
            set { tinfoEstimatedMonthlyReturns = value; }
        }
        //end Code modified by amit for PXP -6006 
        private decimal tinfoWrittenContractPercent = decimal.Zero;
        public decimal TinfoWrittenContractPercent
        {
            get { return tinfoWrittenContractPercent; }
            set { tinfoWrittenContractPercent = value; }
        }
        private decimal tinfoInternetInitiatedPercent = decimal.Zero;
        public decimal TinfoInternetInitiatedPercent
        {
            get { return tinfoInternetInitiatedPercent; }
            set { tinfoInternetInitiatedPercent = value; }
        }
        private string m_TinfoPaymentPageURL = string.Empty;
        public string TinfoPaymentPageURL
        {
            set
            {
                m_TinfoPaymentPageURL = value;
            }
            get
            {
                return m_TinfoPaymentPageURL;
            }
        }

        private decimal tinfoTelephoneInitiatedPercent = decimal.Zero;
        public decimal TinfoTelephoneInitiatedPercent
        {
            get { return tinfoTelephoneInitiatedPercent; }
            set { tinfoTelephoneInitiatedPercent = value; }
        }

        private decimal tinfoConsumerPercent = decimal.Zero;
        public decimal TinfoConsumerPercent
        {
            get { return tinfoConsumerPercent; }
            set { tinfoConsumerPercent = value; }
        }
        private decimal tinfoBusinessPercent = decimal.Zero;
        public decimal TinfoBusinessPercent
        {
            get { return tinfoBusinessPercent; }
            set { tinfoBusinessPercent = value; }
        }
        protected int _processedACHTransaction = 0;
        public int ProcessedACHTransaction
        {
            get
            {
                return this._processedACHTransaction;
            }
            set
            {
                this._processedACHTransaction = value;
            }
        }
        private string m_ACHTransReasonForLeaving = string.Empty;
        public string ACHTransReasonForLeaving
        {
            set
            {
                m_ACHTransReasonForLeaving = value;
            }
            get
            {
                return m_ACHTransReasonForLeaving;
            }
        }

        //Code added by Ani for PXP-6018 start

        public int CustomerPaidInFullPoint { get; set; }
        //Code added by Ani for PXP-6018 end

        // code added for PXP-6016 by koshlendra start
        private string m_GeographicAreas = string.Empty;
        public string GeographicAreas
        {
            set
            {
                m_GeographicAreas = value;
            }
            get
            {
                return m_GeographicAreas;
            }
        }
        // code added for PXP-6016 by koshlendra end

        //Niranjan : PXP-6027 APEX/APPXP - MPA Question #17 needs to be added to AppXP and a drop down with the date references.  
        private decimal auth7 = 0.0M;
        public decimal Auth7
        {
            get { return auth7; }
            set { auth7 = value; }
        }

        private decimal auth8 = 0.0M;
        public decimal Auth8
        {
            get { return auth8; }
            set { auth8 = value; }
        }

        private decimal auth15 = 0.0M;
        public decimal Auth15
        {
            get { return auth15; }
            set { auth15 = value; }
        }

        private decimal auth30 = 0.0M;
        public decimal Auth30
        {
            get { return auth30; }
            set { auth30 = value; }
        }

        //Code added by amit for PXP-6009
        protected int _AmexMarketingMaterials = 0;
        public int AmexMarketingMaterials
        {
            get
            {
                return this._AmexMarketingMaterials;
            }
            set
            {
                this._AmexMarketingMaterials = value;
            }
        }


        //ANI : START : PXP-6123
        private decimal? thirdPartymonthlyfee;
        public decimal? ThirdPartyMonthlyFee
        {
            get { return thirdPartymonthlyfee; }
            set { thirdPartymonthlyfee = value; }
        }

        private decimal? thirdPartytransfee;
        public decimal? ThirdPartyTransFee
        {
            get { return thirdPartytransfee; }
            set { thirdPartytransfee = value; }
        }

        private decimal? thirdPartysetupfee;
        public decimal? ThirdPartySetupFee
        {
            get { return thirdPartysetupfee; }
            set { thirdPartysetupfee = value; }
        }

        //ANI :END: PXP-6123

        //Code added by amit for PXP-6025
        protected int _IsPayAtPump = 0;
        public int IsPayAtPump
        {
            get
            {
                return this._IsPayAtPump;
            }
            set
            {
                this._IsPayAtPump = value;
            }
        }
        //Niranjan :- PXP-7991
        private string businesscontactlastname;
        public string BusinessContactLastName
        {
            get { return businesscontactlastname; }
            set { businesscontactlastname = value; }
        }
        //START:PXP-9129 Is Offer Trail Period by Ali Khan
        private bool isOfferTrailPeriod;
        public bool IsOfferTrailPeriod
        {
            get { return isOfferTrailPeriod; }
            set { isOfferTrailPeriod = value; }
        }
        //END:PXP-9129 Is Offer Trail Period by Ali Khan

        //START:PXP-11870 Add New Question Period by Asheesh.
        private bool waiveOtherItemFee = false;
        public bool WaiveOtherItemFee
        {
            get { return waiveOtherItemFee; }
            set { waiveOtherItemFee = value; }
        }
        private bool chargebackExcessiveFeeWaived = false;
        public bool ChargebackExcessiveFeeWaived
        {
            get { return chargebackExcessiveFeeWaived; }
            set { chargebackExcessiveFeeWaived = value; }
        }
        private bool suppressProcessingStatements = false;
        public bool SuppressProcessingStatements
        {
            get { return suppressProcessingStatements; }
            set { suppressProcessingStatements = value; }
        }
        private string billingMethodUID = string.Empty;
        public string BillingMethodUID
        {
            get { return billingMethodUID; }
            set { billingMethodUID = value; }
        }
        //END:PXP-11870 Add New Question by Ali Khan
        //Start code for PXP-15467
        private string _directMarketingSpace = string.Empty;
        public string DirectMarketingSpace
        {
            get { return _directMarketingSpace; }
            set { _directMarketingSpace = value; }
        }

        private decimal _rollingReservePercentage = decimal.Zero;
        public decimal RollingReservePercentage
        {
            get { return _rollingReservePercentage; }
            set { _rollingReservePercentage = value; }
        }
        //End code for PXP-15467

        //DM-2947
        private bool _isRDRChecked;
        public bool IsRDRChecked
        {
            get { return _isRDRChecked; }
            set { _isRDRChecked = value; }
        }
        //Dm-2947
        // Property for DM-5095
        private string _additionalRecipients = string.Empty;
        public string AdditionalRecipients {
            get { return _additionalRecipients;  }
            set { _additionalRecipients = value; }
        }

        private decimal? flatRateDiscountPercent = decimal.Zero;
        public decimal? FlatRateDiscountPercent
        {
            get { return flatRateDiscountPercent; }
            set { flatRateDiscountPercent = value; }
        }

        private decimal? flatRateAuthFee = decimal.Zero;
        public decimal? FlatRateAuthFee
        {
            get { return flatRateAuthFee; }
            set { flatRateAuthFee = value; }
        }

        private decimal? flatRateSettlementFee = decimal.Zero;
        public decimal? FlatRateSettlementFee
        {
            get { return flatRateSettlementFee; }
            set { flatRateSettlementFee = value; }
        }

        // Flat Rate Amex properties
        private decimal? flatRateAmexDiscountPercent = decimal.Zero;
        public decimal? FlatRateAmexDiscountPercent
        {
            get { return flatRateAmexDiscountPercent; }
            set { flatRateAmexDiscountPercent = value; }
        }

        private decimal? flatRateAmexAuthFee = decimal.Zero;
        public decimal? FlatRateAmexAuthFee
        {
            get { return flatRateAmexAuthFee; }
            set { flatRateAmexAuthFee = value; }
        }

        private decimal? flatRateAmexSettlementFee = decimal.Zero;
        public decimal? FlatRateAmexSettlementFee
        {
            get { return flatRateAmexSettlementFee; }
            set { flatRateAmexSettlementFee = value; }
        }

        // Dual Pricing checkbox
        private bool dualPricing = false;
        public bool DualPricing
        {
            get { return dualPricing; }
            set { dualPricing = value; }
        }

        private decimal? flatRateAmexESAFee = decimal.Zero;
        public decimal? FlatRateAmexESAFee
        {
            get { return flatRateAmexESAFee; }
            set { flatRateAmexESAFee = value; }
        }
    }

}
