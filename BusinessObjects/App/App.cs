using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
	public class App
	{
		private Guid? uid;
		public Guid? UID
		{
			get { return uid; }
			set { uid = value; }
		}
		private int? retrievalid;
		public int? RetrievalID
		{
			get { return retrievalid; }
			set { retrievalid = value; }
		}
		private Guid? feeuid;
		public Guid? FeeUID
		{
			get { return feeuid; }
			set { feeuid = value; }
		}
		private Guid? businessstructureuid;
		public Guid? BusinessStructureUID
		{
			get { return businessstructureuid; }
			set { businessstructureuid = value; }
		}
		private Guid? applicationtypeuid;
		public Guid? ApplicationTypeUID
		{
			get { return applicationtypeuid; }
			set { applicationtypeuid = value; }
		}
		private Guid? riskcategoryuid;
		public Guid? RiskCategoryUID
		{
			get { return riskcategoryuid; }
			set { riskcategoryuid = value; }
		}
		private Guid? statusuid;
		public Guid? StatusUID
		{
			get { return statusuid; }
			set { statusuid = value; }
		}
		private Guid? reasonchangesuid;
		public Guid? ReasonChangesUID
		{
			get { return reasonchangesuid; }
			set { reasonchangesuid = value; }
		}
		private Guid? returnpoliciesuid;
		public Guid? ReturnPoliciesUID
		{
			get { return returnpoliciesuid; }
			set { returnpoliciesuid = value; }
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
		private decimal? tinfostorefrontswipedpercent;
		public decimal? TinfoStoreFrontSwipedPercent
		{
			get { return tinfostorefrontswipedpercent; }
			set { tinfostorefrontswipedpercent = value; }
		}
		private decimal? tinfointerntpercent;
		public decimal? TinfoInterntPercent
		{
			get { return tinfointerntpercent; }
			set { tinfointerntpercent = value; }
		}
		private decimal? tinfomailorderpercent;
		public decimal? TinfoMailOrderPercent
		{
			get { return tinfomailorderpercent; }
			set { tinfomailorderpercent = value; }
		}
		private decimal? tinfotelephoneorderpercent;
		public decimal? TinfoTelephoneOrderPercent
		{
			get { return tinfotelephoneorderpercent; }
			set { tinfotelephoneorderpercent = value; }
		}
		private decimal? tinfoelectronicdatacaptureswipedpercent;
		public decimal? TinfoElectronicDataCaptureSwipedPercent
		{
			get { return tinfoelectronicdatacaptureswipedpercent; }
			set { tinfoelectronicdatacaptureswipedpercent = value; }
		}
		private decimal? tinfomanualentrywithimprintpercent;
		public decimal? TinfoManualEntryWithImprintPercent
		{
			get { return tinfomanualentrywithimprintpercent; }
			set { tinfomanualentrywithimprintpercent = value; }
		}
		private decimal? tinfomanualentrynocardnoimprintpercent;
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
		private bool? americanexpress;
		public bool? AmericanExpress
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
		private Guid? merchantkey;
		public Guid? MerchantKey
		{
			get { return merchantkey; }
			set { merchantkey = value; }
		}
		private Guid? privatelabeluid;
		public Guid? PrivateLabelUID
		{
			get { return privatelabeluid; }
			set { privatelabeluid = value; }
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
		private Guid? assigntouid;
		public Guid? AssignToUID
		{
			get { return assigntouid; }
			set { assigntouid = value; }
		}
		private Guid? dscfeeacctuid;
		public Guid? DSCFeeAcctUID
		{
			get { return dscfeeacctuid; }
			set { dscfeeacctuid = value; }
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
		private Guid? merchantclosurecodeuid;
		public Guid? MerchantClosureCodeUID
		{
			get { return merchantclosurecodeuid; }
			set { merchantclosurecodeuid = value; }
		}
		private Guid? releasemethoduid;
		public Guid? ReleaseMethodUID
		{
			get { return releasemethoduid; }
			set { releasemethoduid = value; }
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
		private Guid? gatewaymodeuid;
		public Guid? GatewayModeUID
		{
			get { return gatewaymodeuid; }
			set { gatewaymodeuid = value; }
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
		private Guid? discountmethod;
		public Guid? DiscountMethod
		{
			get { return discountmethod; }
			set { discountmethod = value; }
		}
		private Guid? etctypeuid;
		public Guid? ETCTypeUID
		{
			get { return etctypeuid; }
			set { etctypeuid = value; }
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
		private int? leadsid;
		public int? LeadsID
		{
			get { return leadsid; }
			set { leadsid = value; }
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
		public decimal? discoverDiscRate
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
		private Guid? locationtypesuid;
		public Guid? LocationTypesUID
		{
			get { return locationtypesuid; }
			set { locationtypesuid = value; }
		}
		private Guid? squarefootageuid;
		public Guid? SquareFootageUID
		{
			get { return squarefootageuid; }
			set { squarefootageuid = value; }
		}
		private Guid? areazonesuid;
		public Guid? AreaZonesUID
		{
			get { return areazonesuid; }
			set { areazonesuid = value; }
		}
		private string irsreporting;
		public string IRSReporting
		{
			get { return irsreporting; }
			set { irsreporting = value; }
		}
	}
}
