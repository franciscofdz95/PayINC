using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MPSUtil;

namespace Meritus.AppXP.Apps
{
    public class Application : IApplication
    {

        #region IApplication Members

        protected int _ApplicationID = 0;
        protected string _BusinessDBAName = string.Empty;
        protected string _BusinessContact = string.Empty;
        protected string _BusinessEmailAddress = string.Empty;
        protected string _BusinessPhone = string.Empty;
        protected string _ActivationCode = string.Empty;
        protected int _BusinessOwnershipType = -1;
        protected string _BusinessLegalName = string.Empty;
        protected string _BusinessAddress = string.Empty;
        protected string _BusinessAddress2 = string.Empty;
        protected string _BusinessCity = string.Empty;
        protected string _BusinessState = string.Empty;
        protected string _BusinessZip = string.Empty;
        protected string _BusinessMailingAddress = string.Empty;
        protected string _BusinessMailingAddress2 = string.Empty;
        protected string _BusinessMailingCity = string.Empty;
        protected string _BusinessMailingState = string.Empty;
        protected string _BusinessMailingZip = string.Empty;
        protected string _BusinessDBAPhone = string.Empty;
        protected string _CustomerServicePhone = string.Empty;
        protected DateTime _BusinessStartDate = DateTime.MinValue;
        protected string _BusinessTaxID = string.Empty;
        protected string _MerchantSells = string.Empty;
        private string _Descriptor = string.Empty;
        private string _LocationTypesUID = string.Empty;
        private string _SquareFootageUID = string.Empty;
        private string _AreaZonesUID = string.Empty;
        protected string _BankName = string.Empty;
        protected string _BankAddress = string.Empty;
        protected string _BankCityStateZip = string.Empty;
        protected string _BankAccountType = string.Empty;
        protected string _BankPhone = string.Empty;
        protected string _AccountName = string.Empty;
        protected string _RoutingNumber = string.Empty;
        protected string _AccountNumber = string.Empty;
        protected decimal _TinfoAverageMonthlyVMCVolume = decimal.Zero;
        protected decimal _TinfoAverageVMCTicket = decimal.Zero;
        protected decimal _TinfoHighestTicketAmount = decimal.Zero;
        protected decimal _TinfoStoreFrontSwipedPercent = decimal.Zero;
        protected decimal _TinfoInterntPercent = decimal.Zero;
        protected decimal _TinfoMailOrderPercent = decimal.Zero;
        protected decimal _TinfoTelephoneOrderPercent = decimal.Zero;
        protected decimal _TinfoElectronicDataCaptureSwipedPercent = decimal.Zero;
        protected decimal _TinfoManualEntryNoCardNoImprintPercent = decimal.Zero;
        protected string _ReturnPoliciesUID = string.Empty;
        protected string _AmericanExpress = string.Empty;
        protected string _IsAmexStatementSeperate = string.Empty;
        protected string _AmericanExpressMID = string.Empty;
        protected string _Network = string.Empty;
        protected string _IsWebsite = string.Empty;
        protected string _BusinessWebsite = string.Empty;
        protected bool _IsAgree = false;
        protected bool _IsGuaranty = false;
        protected string _Guarantor = string.Empty;
        protected string _IPAddress = string.Empty;
        protected int _CorporateSignatureID = 0;
        protected byte[] _CorporateSignature;
        protected string _CorporateSignatureName = string.Empty;
        protected DateTime _DateCreated = DateTime.MinValue;
        protected DateTime _DateUpdated = DateTime.MinValue;
        protected int _ZID = 0;
        protected DateTime _CompletedDate = DateTime.MinValue;
        protected int _LeadID = 0;
        protected bool _ReviewApp = false;
        protected decimal _CompletedPercent = decimal.Zero;
        protected int _SalesPartnerID = 0;
        private int _ApplicationMode = -1;
        //protected string _ReferenceNumber = string.Empty;



        /// <summary>
        /// Each application has a unique id 
        /// </summary>
        public int ApplicationID
        {
            get { return _ApplicationID; }
            set { _ApplicationID = value; }
        }

        /// <summary>
        /// Name of the Business or Company
        /// </summary>
        public string BusinessDBAName
        {
            get { return _BusinessDBAName; }
            set { _BusinessDBAName = value; }
        }

        /// <summary>
        /// the full name of the primary point of contact for the business
        /// </summary>
        public string BusinessContact
        {
            get { return _BusinessContact; }
            set { _BusinessContact = value; }
        }

        /// <summary>
        /// email address for the business
        /// </summary>
        public string BusinessEmailAddress
        {
            get { return _BusinessEmailAddress; }
            set { _BusinessEmailAddress = value; }
        }

        /// <summary>
        /// Business/office PhoneNumber
        /// </summary>
        public string BusinessPhone
        {
            get { return _BusinessPhone; }
            set { _BusinessPhone = value; }
        }

        /// <summary>
        /// activation code is specific for only certain agents
        /// </summary>
        public string ActivationCode
        {
            get { return _ActivationCode; }
            set { _ActivationCode = value; }
        }

        /// <summary>
        /// Business structure of the current business
        /// </summary>
        public int BusinessOwnershipType
        {
            get { return _BusinessOwnershipType; }
            set { _BusinessOwnershipType = value; }
        }

        /// <summary>
        /// Legal name of the corporation, LLC, or partnership
        /// </summary>
        public string BusinessLegalName
        {
            get { return _BusinessLegalName; }
            set { _BusinessLegalName = value; }
        }
        
        /// <summary>
        /// street address of the Business or office
        /// </summary>
        public string BusinessAddress
        {
            get { return _BusinessAddress; }
            set { _BusinessAddress = value; }
        }

        /// <summary>
        /// suite/Building number of the business/office 
        /// </summary>
        public string BusinessAddress2
        {
            get { return _BusinessAddress2; }
            set { _BusinessAddress2 = value; }
        }

        /// <summary>
        /// city where the Business/office is located
        /// </summary>
        public string BusinessCity
        {
            get { return _BusinessCity; }
            set { _BusinessCity = value; }
        }

        /// <summary>
        /// State where the Business/office is located
        /// </summary>
        public string BusinessState
        {
            get { return _BusinessState; }
            set { _BusinessState = value; }
        }

        /// <summary>
        /// Zipcode of the Business/office location
        /// </summary>
        public string BusinessZip
        {
            get { return _BusinessZip; }
            set { _BusinessZip = value; }
        }

        /// <summary>
        /// street address of the mailing address of the business/office
        /// </summary>
        public string BusinessMailingAddress
        {
            get { return _BusinessMailingAddress; }
            set { _BusinessMailingAddress = value; }
        }

        /// <summary>
        /// additional address information of the mailing address of the business/office
        /// </summary>
        public string BusinessMailingAddress2
        {
            get { return _BusinessMailingAddress2; }
            set { _BusinessMailingAddress2 = value; }
        }

        /// <summary>
        /// city of the mailing address of the business/office
        /// </summary>
        public string BusinessMailingCity
        {
            get { return _BusinessMailingCity; }
            set { _BusinessMailingCity = value; }
        }

        /// <summary>
        /// state of the mailing address of the business/office
        /// </summary>
        public string BusinessMailingState
        {
            get { return _BusinessMailingState; }
            set { _BusinessMailingState = value; }
        }

        /// <summary>
        /// zipcode of the mailing address of the business/office
        /// </summary>
        public string BusinessMailingZip
        {
            get { return _BusinessMailingZip; }
            set { _BusinessMailingZip = value; }
        }

        /// <summary>
        /// PhoneNumber of the business owner
        /// </summary>
        public string BusinessDBAPhone
        {
            get { return _BusinessDBAPhone; }
            set { _BusinessDBAPhone = value; }
        }

        /// <summary>
        /// customer service phone number of the business
        /// </summary>
        public string CustomerServicePhone
        {
            set
            {
                _CustomerServicePhone = value;
            }
            get
            {
                return _CustomerServicePhone;
            }
        }

        /// <summary>
        /// Startdate of the Business
        /// </summary>
        public DateTime BusinessStartDate
        {
            get { return _BusinessStartDate; }
            set { _BusinessStartDate = value; }
        }

        /// <summary>
        /// Federal Tax Identification Number or Employer Identification Number assigned by the IRS
        /// </summary>
        public string BusinessTaxID
        {
            get { return _BusinessTaxID; }
            set { _BusinessTaxID = value; }
        }

        ///// <summary>
        ///// IRS reporting classification that applies to the business
        ///// NOW WE ARE STORING THIS AS A CONCATENATED STRING AND MAY BE WE NEED TO CHANGE THIS
        ///// </summary>
        //private string _IRSReporting = string.Empty;
        //public string IRSReporting
        //{
        //    get { return _IRSReporting; }
        //    set { _IRSReporting = value; }
        //}

        /// <summary>
        /// products or services will be sold by the business
        /// </summary>
        public string MerchantSells
        {
            get { return _MerchantSells; }
            set { _MerchantSells = value; }
        }

        /// <summary>
        /// Suggested Descriptor
        /// </summary>
        public string Descriptor
        {
            get { return _Descriptor; }
            set { _Descriptor = value; }
        }

        /// <summary>
        /// Describes the general surround where the main business office is located
        /// </summary>
        public string LocationTypesUID
        {
            get { return _LocationTypesUID; }
            set { _LocationTypesUID = value; }
        }

        /// <summary>
        /// Describes the general size of the main business office space in square footage.
        /// </summary>
        public string SquareFootageUID
        {
            get { return _SquareFootageUID; }
            set { _SquareFootageUID = value; }
        }

        /// <summary>
        /// Describes the general surrounding where the business is located.
        /// </summary>
        public string AreaZonesUID
        {
            get { return _AreaZonesUID; }
            set { _AreaZonesUID = value; }
        }

        /// <summary>
        /// name of the bank which issues the account
        /// </summary>
        public string BankName
        {
            get { return _BankName; }
            set { _BankName = value; }
        }

        /// <summary>
        /// street Address of the issuing bank
        /// </summary>
        public string BankAddress
        {
            set
            {
                _BankAddress = value;
            }
            get
            {
                return _BankAddress;
            }
        }

        /// <summary>
        /// city,state,Zip of the issue bank location
        /// </summary>
        public string BankCityStateZip
        {
            set
            {
                _BankCityStateZip = value;
            }
            get
            {
                return _BankCityStateZip;
            }
        }

        /// <summary>
        /// accoutn type of the issuing bank
        /// </summary>
        public string BankAccountType
        {
            set
            {
                _BankAccountType = value;
            }
            get
            {
                return _BankAccountType;
            }
        }

        /// <summary>
        /// phone number of the issuing bank
        /// </summary>
        public string BankPhone
        {
            set
            {
                _BankPhone = value;
            }
            get
            {
                return _BankPhone;
            }
        }

        /// <summary>
        /// name on the bank account
        /// </summary>
        public string AccountName
        {
            get { return _AccountName; }
            set { _AccountName = value; }
        }

        /// <summary>
        /// Routing number of the bank account
        /// </summary>
        public string RoutingNumber
        {
            get { return _RoutingNumber; }
            set { _RoutingNumber = value; }
        }

        /// <summary>
        /// Account number of the bank account
        /// </summary>
        public string AccountNumber
        {
            get { return _AccountNumber; }
            set { _AccountNumber = value; }
        }

        /// <summary>
        /// total volume that will be processed by the application in one month
        /// </summary>
        public decimal TinfoAverageMonthlyVMCVolume
        {
            get { return _TinfoAverageMonthlyVMCVolume; }
            set { _TinfoAverageMonthlyVMCVolume = value; }
        }

        /// <summary>
        /// the estimated average volume per transactions that will be processed with the application
        /// </summary>
        public decimal TinfoAverageVMCTicket
        {
            get { return _TinfoAverageVMCTicket; }
            set { _TinfoAverageVMCTicket = value; }
        }

        /// <summary>
        /// the estimate of the largest transaction volume you expect to process with the application
        /// </summary>
        public decimal TinfoHighestTicketAmount
        {
            get { return _TinfoHighestTicketAmount; }
            set { _TinfoHighestTicketAmount = value; }
        }

        /// <summary>
        /// % of transactions processed store front
        /// </summary>
        public decimal TinfoStoreFrontSwipedPercent
        {
            get { return _TinfoStoreFrontSwipedPercent; }
            set { _TinfoStoreFrontSwipedPercent = value; }
        }

        /// <summary>
        /// % of transactions processed on the internet
        /// </summary>
        public decimal TinfoInterntPercent
        {
            get { return _TinfoInterntPercent; }
            set { _TinfoInterntPercent = value; }
        }

        /// <summary>
        /// % of transactions processed through Mail Order
        /// </summary>
        public decimal TinfoMailOrderPercent
        {
            get { return _TinfoMailOrderPercent; }
            set { _TinfoMailOrderPercent = value; }
        }

        /// <summary>
        /// % of transactions processed through telephone order
        /// </summary>
        public decimal TinfoTelephoneOrderPercent
        {
            get { return _TinfoTelephoneOrderPercent; }
            set { _TinfoTelephoneOrderPercent = value; }
        }

        /// <summary>
        /// % charged on the swiped transactions processed
        /// </summary>
        public decimal TinfoElectronicDataCaptureSwipedPercent
        {
            get { return _TinfoElectronicDataCaptureSwipedPercent; }
            set { _TinfoElectronicDataCaptureSwipedPercent = value; }
        }

        /// <summary>
        /// % charged on the credit card manual entry transactions processed
        /// </summary>
        public decimal TinfoManualEntryNoCardNoImprintPercent
        {
            get { return _TinfoManualEntryNoCardNoImprintPercent; }
            set { _TinfoManualEntryNoCardNoImprintPercent = value; }
        }
        
        /// <summary>
        /// Retrun policy is the business's process of handling dissatisfied customers.
        /// </summary>
        public string ReturnPoliciesUID
        {
            get { return _ReturnPoliciesUID; }
            set { _ReturnPoliciesUID = value; }
        }

        /// <summary>
        /// interested in American Express credit cards or not
        /// </summary>
        public string AmericanExpress
        {
            get { return _AmericanExpress; }
            set { _AmericanExpress = value; }
        }

        /// <summary>
        /// check if the user wants a seperate statement for AMEX
        /// </summary>
        public string IsAmexStatementSeperate
        {
            set { _IsAmexStatementSeperate = value; }
            get { return _IsAmexStatementSeperate; }
        }

        /// <summary>
        /// MID for the AMEX credit card
        /// </summary>
        public string AmericanExpressMID
        {
            get { return _AmericanExpressMID; }
            set { _AmericanExpressMID = value; }
        }

        /// <summary>
        /// determines if the business accepts visa/MC/Discover credit card transactions
        /// </summary>
        public string Network
        {
            get { return _Network; }
            set { _Network = value; }
        }

        /// <summary>
        /// check to see if the business as a website
        /// </summary>
        public string IsWebsite
        {
            set
            {
                _IsWebsite = value;
            }
            get
            {
                return _IsWebsite;
            }
        }

        /// <summary>
        /// website for the business
        /// </summary>
        public string BusinessWebsite
        {
            get { return _BusinessWebsite; }
            set { _BusinessWebsite = value; }
        }
        
        /// <summary>
        /// used to check if the merchant has agreed for meritus terms and conditions
        /// </summary>
        public bool IsAgree
        {
            get { return _IsAgree; }
            set { _IsAgree = value; }
        }

        /// <summary>
        /// used to check if the guarantor has agreed for meritus terms and conditions 
        /// </summary>
        public bool IsGuaranty
        {
            get { return _IsGuaranty; }
            set { _IsGuaranty = value; }
        }

        /// <summary>
        /// name of the guarantor for the business
        /// </summary>
        public string Guarantor
        {
            get { return _Guarantor; }
            set { _Guarantor = value; }
        }


        /// <summary>
        /// ipaddress of the application created user
        /// </summary>
        public string IPAddress
        {
            get { return _IPAddress; }
            set { _IPAddress = value; }
        }


        /// <summary>
        /// used to store the signature ID of the corporate owner of the business
        /// </summary>
        public int CorporateSignatureID
        {
            set
            {
                _CorporateSignatureID = value;
            }
            get
            {
                return _CorporateSignatureID;
            }
        }

        /// <summary>
        /// used to store the signature of the corporate owner of the business
        /// </summary>
        public byte[] CorporateSignature
        {
            set
            {
                _CorporateSignature = value;
            }
            get
            {
                return _CorporateSignature;
            }
        }

        /// <summary>
        /// used to store the name of the corporate owner of the business
        /// </summary>
        public string CorporateSignatureName
        {
            set
            {
                _CorporateSignatureName = value;
            }
            get
            {
                return _CorporateSignatureName;
            }
        }
        
        /// <summary>
        /// Date when the application is created
        /// </summary>
        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        /// <summary>
        /// Date when the application was last updated
        /// </summary>
        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }
        
    
        /// <summary>
        /// MerchantID generated for the Application
        /// </summary>
        public int ZID
        {
            get { return _ZID; }
            set { _ZID = value; }
        }

        /// <summary>
        /// when the application completion date
        /// </summary>
        public DateTime CompletedDate
        {
            get { return _CompletedDate; }
            set { _CompletedDate = value; }
        }

        /// <summary>
        /// LeadId from which the applciaiton is created
        /// </summary>
        public int LeadID
        {
            get { return _LeadID; }
            set { _LeadID = value; }
        }

        /// <summary>
        /// used to check if the application is in review mode
        /// </summary>
        public bool ReviewApp
        {
            get { return _ReviewApp; }
            set { _ReviewApp = value; }

        }
        
        /// <summary>
        /// used to check what % of the applciaiton fields are filled
        /// </summary>
        public decimal CompletedPercent
        {
            get { return _CompletedPercent; }
            set { _CompletedPercent = value; }
        }

        /// <summary>
        /// this property is used to get the Sales partnerId of the fee template used by the App
        /// </summary>
        public int SalesPartnerID { get { return _SalesPartnerID; } }

        /// <summary>
        /// this property is used to get the mode of teh application
        /// </summary>
        public int ApplicationMode { get { return _ApplicationMode; } }


        ///// <summary>
        ///// check with Mark if this is really useful
        ///// </summary>
        //public string ReferenceNumber
        //{
        //    get { return _ReferenceNumber; }
        //    set { _ReferenceNumber = value; }
        //}

        public Fees.IFee Fee
        {
            get { throw new NotImplementedException(); }
        }

        public Equipment.IEquipment Equipment
        {
            get { throw new NotImplementedException(); }
        }

        public IEnumerable<Owner.IOwner> Owner
        {
            get { throw new NotImplementedException(); }
        }

        public void Validate()
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(this.BusinessDBAName))
                throw new AppValidationException(string.Format("Business DBA Name is Required."), (int)AppValidationErrorCode.RequiredFieldError);            

            if (string.IsNullOrWhiteSpace(this.BusinessContact))
                throw new AppValidationException(string.Format("Business Contact is Required."), (int)AppValidationErrorCode.RequiredFieldError);

            if (string.IsNullOrWhiteSpace(this.BusinessEmailAddress))
                throw new AppValidationException(string.Format("Contact E-Mail Address is required."), (int)AppValidationErrorCode.RequiredFieldError);
            else if(!Validation.IsValidEmail(this.BusinessEmailAddress))
                throw new AppValidationException(string.Format("Contact Email needs to be in the correct format (name@domain.xxx)."), (int)AppValidationErrorCode.BusinessEmailAddress);

            if (string.IsNullOrWhiteSpace(this.BusinessPhone))
                throw new AppValidationException(string.Format("Business Phone # is Required."), (int)AppValidationErrorCode.RequiredFieldError);
            else if (!Validation.IsValidPhoneNumber(this.BusinessPhone))
            {
                throw new AppValidationException(string.Format("Invalid Business Phone # (correct Format: ex. 123-456-7890 x 2222)."), (int)AppValidationErrorCode.BusinessPhoneNumber);
            }

            if (string.IsNullOrWhiteSpace(this.ActivationCode) && this.SalesPartnerID == 1905)
                throw new AppValidationException(string.Format("Activation Code is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (this.BusinessOwnershipType == -1)
            throw new AppValidationException(string.Format("Business Ownership is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessLegalName) && this.BusinessOwnershipType != (int)BusinessOwnerShipTypes.SoleProprietorShip) 
                throw new AppValidationException(string.Format("Business Legal Name is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessAddress)) 
            throw new AppValidationException(string.Format("Business Address is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessCity)) 
            throw new AppValidationException(string.Format("Business City is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessState)) 
            throw new AppValidationException(string.Format("Business State is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessZip))
            throw new AppValidationException(string.Format("Business Zip Code is Required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if(Validation.IsValidZip(this.BusinessZip))
            throw new AppValidationException(string.Format("Business Zip Code needs to be in the correct format"),(int)AppValidationErrorCode.BusinessZip);

        if (string.IsNullOrWhiteSpace(this.BusinessMailingAddress)) 
            throw new AppValidationException(string.Format("Business Mailing Address is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessMailingCity)) 
            throw new AppValidationException(string.Format("Business Mailing City is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessMailingState)) 
            throw new AppValidationException(string.Format("Business Mailing State is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (string.IsNullOrWhiteSpace(this.BusinessMailingZip))
            throw new AppValidationException(string.Format("Business Mailing Zip Code is Required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if (Validation.IsValidZip(this.BusinessMailingZip))
            throw new AppValidationException(string.Format("Business Mailing Zip Code needs to be in the correct format"), (int)AppValidationErrorCode.BusinessZip);

        if (string.IsNullOrWhiteSpace(this.BusinessDBAPhone)) 
            throw new AppValidationException(string.Format("Business Phone # is Required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if (!Validation.IsValidPhoneNumber(this.BusinessDBAPhone))
        {
            throw new AppValidationException(string.Format("Invalid Business Phone # (correct Format: ex. 123-456-7890 x 2222)."), (int)AppValidationErrorCode.BusinessPhoneNumber);
        }

        if (string.IsNullOrWhiteSpace(this.CustomerServicePhone)) 
            throw new AppValidationException(string.Format("Customer Service Phone # is Required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if (!Validation.IsValidPhoneNumber(this.CustomerServicePhone))
        {
            throw new AppValidationException(string.Format("Invalid Customer Service Phone # (correct Format: ex. 123-456-7890 x 2222)."), (int)AppValidationErrorCode.BusinessPhoneNumber);
        }

        if (Validation.if_d(this.BusinessStartDate,DateTime.MinValue) == DateTime.MinValue)
            throw new AppValidationException(string.Format("Business Start Date needs to be in the correct format(mm/dd/yyyy)."), (int)AppValidationErrorCode.BusinessStartDate);

        if (string.IsNullOrWhiteSpace(this.BusinessTaxID))
            throw new AppValidationException(string.Format("Federal Tax ID or Social Security Number is required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if (!Validation.IsValidTaxID(this.BusinessTaxID))
        {
            throw new AppValidationException(string.Format("Federal Tax ID or Social Security Number is incorrect. It needs to be 9 digits."), (int)AppValidationErrorCode.BusinessTaxID);
        }

        //validate IRSReporting
        //if (string.IsNullOrWhiteSpace(this.IRSReporting))
        //    throw new AppValidationException(string.Format("Please select an IRS Reporting type(s)."), (int)AppValidationErrorCode.IRSReporting);

        if (string.IsNullOrWhiteSpace(this.MerchantSells)) 
            throw new AppValidationException(string.Format("Description of Products or Services is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (Validation.if_s(this.LocationTypesUID,"-1") == "-1")
            throw new AppValidationException(string.Format("Business Location is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (Validation.if_s(this.SquareFootageUID, "-1") == "-1")
            throw new AppValidationException(string.Format("Approximate Size is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (Validation.if_s(this.AreaZonesUID, "-1") == "-1")
            throw new AppValidationException(string.Format("Zone is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (Validation.if_s(this.BankAccountType, "-1") == "-1")
            throw new AppValidationException(string.Format("Bank Account Type is Required."), (int)AppValidationErrorCode.RequiredFieldError);

        if (!string.IsNullOrWhiteSpace(this.BankPhone) && !Validation.IsValidPhoneNumber(this.BankPhone))
            throw new AppValidationException(string.Format("Invalid Bank Phone #."), (int)AppValidationErrorCode.BankPhone);

        if (string.IsNullOrWhiteSpace(this.RoutingNumber))
            throw new AppValidationException(string.Format("Routing Number is Required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if(!Validation.IsValidRoutingNumber(this.RoutingNumber))
        {
            throw new AppValidationException(string.Format("Invalid Routing Number."), (int)AppValidationErrorCode.RoutingNumber);
        }

        if (string.IsNullOrWhiteSpace(this.AccountNumber))
            throw new AppValidationException(string.Format("AccountNumber is Required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if (!Validation.IsValidAccountNumber(this.AccountNumber))
        {
            throw new AppValidationException(string.Format("Invalid Account Number."), (int)AppValidationErrorCode.AccountNumber);
        }

        decimal AverageMonthlyVMCVolume = Validation.if_dec(this.TinfoAverageMonthlyVMCVolume, 0M);

        if (AverageMonthlyVMCVolume < 0.01M && AverageMonthlyVMCVolume > 9999999999.99M)
            throw new AppValidationException(string.Format("Invalid Average Monthly Processing Volume."), (int)AppValidationErrorCode.AverageMonthlyVMCVolume);

        decimal AverageVMCTicket = Validation.if_dec(this.TinfoAverageVMCTicket, 0M);

        if (AverageVMCTicket < 0.01M && AverageVMCTicket > 9999999999.99M)
            throw new AppValidationException(string.Format("Invalid Average Processing Volume per Transaction."), (int)AppValidationErrorCode.TinfoAverageVMCTicket);

        decimal HighestTicketAmount = Validation.if_dec(this.TinfoHighestTicketAmount, 0M);

        if (HighestTicketAmount < 0.01M && HighestTicketAmount > 9999999999.99M)
            throw new AppValidationException(string.Format("Invalid Highest Processing Volume Per Transaction."), (int)AppValidationErrorCode.TinfoHighestTicketAmount);

        if (AverageVMCTicket > AverageMonthlyVMCVolume && AverageVMCTicket > HighestTicketAmount)
        {
            throw new AppValidationException(string.Format("Average Ticket amount can not be greater than the Monthly Volume Amount and High Ticket Amount."), (int)AppValidationErrorCode.TinfoAverageVMCTicket);
        }
        else
        {
            if (AverageVMCTicket > AverageMonthlyVMCVolume)
            {
                throw new AppValidationException(string.Format("Average Ticket amount can not be greater than the Monthly Volume Amount."), (int)AppValidationErrorCode.TinfoAverageVMCTicket);
            }
            else if (AverageVMCTicket > HighestTicketAmount)
            {
                throw new AppValidationException(string.Format("Average Ticket amount can not be greater than the High Ticket Amount."), (int)AppValidationErrorCode.TinfoAverageVMCTicket);
            }
        }

    
            decimal AcceptTraansactions = 0M;

            AcceptTraansactions = this.TinfoStoreFrontSwipedPercent + this.TinfoInterntPercent + this.TinfoMailOrderPercent + this.TinfoTelephoneOrderPercent;

            if (AcceptTraansactions != 100)
                throw new AppValidationException(string.Format("How do you Accept transactions must equal 100%."), (int)AppValidationErrorCode.AcceptTraansactions);

            decimal ProcessTransactions = 0M;

            ProcessTransactions = this.TinfoElectronicDataCaptureSwipedPercent + this.TinfoManualEntryNoCardNoImprintPercent;

            if(ProcessTransactions != 100)
                throw new AppValidationException(string.Format("How do you Process transactions must equal 100%."), (int)AppValidationErrorCode.ProcessTransactions);

         if (Validation.if_s(this.ReturnPoliciesUID,"-1") == "-1")
             throw new AppValidationException(string.Format("Refund Policy is required."), (int)AppValidationErrorCode.RequiredFieldError);

         if (Validation.if_s(this.AmericanExpress, "-1") == "-1")
             throw new AppValidationException(string.Format("You have not answered the question: Do you currently process American Express?"), (int)AppValidationErrorCode.AmericanExpress);

         if (Validation.if_s(this.AmericanExpress, "-1") == "Yes" && Validation.if_s(this.IsAmexStatementSeperate, "-1") == "-1")
             throw new AppValidationException(string.Format("You have not answered the question: Do you currently receive a separate Amex Statement?"), (int)AppValidationErrorCode.AmexStatementSeperate);

         if (Validation.if_s(this.AmericanExpress, "-1") == "Yes" && Validation.if_s(this.IsAmexStatementSeperate, "-1") == "1")
         {
             if(string.IsNullOrWhiteSpace(this.AmericanExpressMID))
                 throw new AppValidationException(string.Format("You have not answered the question: What is your current American Express Account Number?"), (int)AppValidationErrorCode.AmericanExpressMID);
             else if(this.AmericanExpressMID.Length != 10)
                 throw new AppValidationException(string.Format("Invalid American Express Account Number?"), (int)AppValidationErrorCode.AmericanExpressMID);
         }

         if (string.IsNullOrWhiteSpace(this.Network))
             throw new AppValidationException(string.Format("You have not answered the question: Do you currently accept Visa or MC or Discover® transactions?"), (int)AppValidationErrorCode.Network);

         if (string.IsNullOrWhiteSpace(this.IsWebsite))
             throw new AppValidationException(string.Format("You have not answered the question: Do you have a website for this business?"), (int)AppValidationErrorCode.Website);

        if (string.IsNullOrWhiteSpace(this.BusinessWebsite))
            throw new AppValidationException(string.Format("Business Website is required."), (int)AppValidationErrorCode.RequiredFieldError);
        else if (!Validation.IsValidWebsite(this.BusinessWebsite))
            throw new AppValidationException(string.Format("Invalid Business Website."), (int)AppValidationErrorCode.BusinessWebsite);
                    
        if (this.IsAgree == false)
            throw new AppValidationException(string.Format("You must agree to the documentations."), (int)AppValidationErrorCode.IsAgree);

        if (this.BusinessOwnershipType == (int)BusinessOwnerShipTypes.SoleProprietorShip || this.BusinessOwnershipType == (int)BusinessOwnerShipTypes.Partnership) // Sole Proprietorship and Partnership
        {
            if (ApplicationMode == (int)ApplicationModes.IsMerchant || ApplicationMode == (int)ApplicationModes.IsReviewApp)
            {
                if (this.IsGuaranty == false)
                    throw new AppValidationException(string.Format("You must agree to the Personal Guarantor(Owner) terms."), (int)AppValidationErrorCode.IsGuaranty);

                if (string.IsNullOrWhiteSpace(this.Guarantor))
                    throw new AppValidationException(string.Format("Personal Guarantor(Owner) Name is required."), (int)AppValidationErrorCode.RequiredFieldError);
            }
        }

        }

        #endregion

    }
}
