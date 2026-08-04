using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Owners;
using Meritus.Logging;
using Meritus.AppXP.Documents;
using Meritus.AppXP.Documents.DocuSign;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Questions;


namespace Meritus.AppXP.Apps
{
    public class Application : IApplication
    {

        #region IApplication Members

        protected int _ApplicationID = 0;
        protected int _AppTemplateID = 0;
        protected BankApplication _BankApplication = BankApplication.Unknown;
        protected string _BusinessDBAName = string.Empty;
        protected string _BusinessContact = string.Empty;
        protected string _BusinessEmailAddress = string.Empty;
        protected string _BusinessPhone = string.Empty;
        protected string _ActivationCode = string.Empty;
        protected BusinessOwnerShipType _OwnershipType = BusinessOwnerShipType.Unknown;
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

        private string _Descriptor = string.Empty;

        protected string _BankName = string.Empty;
        protected string _BankAddress = string.Empty;
        protected string _BankCityStateZip = string.Empty;
        protected int _BankAccountType = (int)BankAccountTypes.None;
        protected string _BankPhone = string.Empty;
        protected string _AccountName = string.Empty;
        protected string _RoutingNumber = string.Empty;
        protected string _AccountNumber = string.Empty;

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
        protected int _SalesPartnerID = 0;
        protected ApplicationMode _Mode = ApplicationMode.Unknown;
        protected ApplicationStep _Step = ApplicationStep.Unknown;

        protected Guid _DocuSignTemplateUID = Guid.Empty;
        protected AppFee _Fee = null;
        protected AppEquipment _Equipment = null;
        protected AppQuestion _Question = null;
        protected List<IAppDocument> _AppDocuments = new List<IAppDocument>();
        protected DocuSignDocument _DocuSignDocument = null;
        protected List<IAppOwner> _Owners = new List<IAppOwner>();


        protected string _Pin = "";
        protected int _PinAttempts = 0;
        protected bool _TestMode = false;

        /// <summary>
        /// Each application has a unique id 
        /// </summary>
        public int ApplicationID
        {
            get { return _ApplicationID; }
            set { _ApplicationID = value; }
        }

        public int AppTemplateID
        {
            get { return _AppTemplateID; }
            set { _AppTemplateID = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public BankApplication BankApplication
        {
            get
            {
                return this._BankApplication;
            }
            set
            {
                this._BankApplication = value;
            }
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
        public BusinessOwnerShipType OwnershipType
        {
            get { return this._OwnershipType; }
            set { this._OwnershipType = value; }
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

        /// <summary>
        /// Suggested Descriptor
        /// </summary>
        public string Descriptor
        {
            get { return _Descriptor; }
            set { _Descriptor = value; }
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
        public int BankAccountType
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
        /// this property is used to get the Sales partnerId of the fee template used by the App
        /// </summary>
        public int SalesPartnerID
        {
            get { return _SalesPartnerID; }
            set { this._SalesPartnerID = value; }
        }


        ///// <summary>
        ///// check with Mark if this is really useful
        ///// </summary>
        //public string ReferenceNumber
        //{
        //    get { return _ReferenceNumber; }
        //    set { _ReferenceNumber = value; }
        //}

        /// <summary>
        /// fees associated with the application set by the sales partner
        /// </summary>
        public AppFee Fee
        {
            get
            {
                return this._Fee;
            }
            set
            {
                this._Fee = value;
            }
        }

        /// <summary>
        /// equipment question/answer associated to application answered
        /// by the merchant
        /// </summary>
        public AppEquipment Equipment
        {
            get
            {
                return this._Equipment;
            }
            set
            {
                this._Equipment = value;
            }
        }

        public AppQuestion Question
        {
            get
            {
                return this._Question;
            }
            set
            {
                this._Question = value;
            }
        }

        /// <summary>
        /// contains a collection of all the attached documents uploaded
        /// by the applicant for this application
        /// </summary>
        public IEnumerable<IAppDocument> Documents
        {
            get
            {
                return this._AppDocuments;
            }
        }

        public IEnumerable<IAppOwner> Owners
        {
            get { return this._Owners; }
        }

        /// <summary>
        /// maps the app to a DocuSign template. this is essentially equivalent 
        /// to BankFile ID which tells us which PDF file to populate the app
        /// data to.
        /// </summary>
        public Guid DocuSignTemplateUID
        {
            get
            {
                return this._DocuSignTemplateUID;
            }
            set
            {
                this._DocuSignTemplateUID = value;
            }
        }

        /// <summary>
        /// contains a reference to the DocuSign document if the merchant has submitted
        /// their app from App XP short form
        /// </summary>
        public DocuSignDocument DocuSignDocument
        {
            get
            {
                return this._DocuSignDocument;
            }
            set
            {
                this._DocuSignDocument = value;
            }
        }

        public ApplicationMode Mode
        {
            get
            {
                return this._Mode;
            }
            set
            {
                this._Mode = value;
            }
        }

        public ApplicationStep Step
        {
            get
            {
                return this._Step;
            }
            set
            {
                this._Step = value;
            }
        }

        /// <summary>
        /// sets PIN number
        /// </summary>
        public string Pin
        {
            //NEVER EVER EXPOSE THE PIN THROUGH A GET METHOD OR ELSE
            //WE'LL RETURN IT IN JSON STRING THUS CAUSING A SECURITY
            //VULNERABILITY. IF YOU NEED TO HAVE A GETTER THEN THINK
            //OF THE SECURITY RAMIFICATIONS
            set
            {
                this._Pin = value;
            }
        }

        public int PinAttempts
        {
            get
            {
                return this._PinAttempts;
            }
            set
            {
                this._PinAttempts = value;
            }
        }

        public bool TestMode
        {
            get
            {
                return this._TestMode;
            }
            set
            {
                this._TestMode = value;
            }
        }
        
        public void AddOwner(IAppOwner owner)
        {
            this._Owners.Add(owner);
        }

        public void AddDocument(IAppDocument document)
        {
            this._AppDocuments.Add(document);
        }

        public string GetPin()
        {
            return this._Pin;
        }

        /// <summary>
        /// verifies the pin provided by the user against the
        /// this instance of the pin. returns true and set app 
        /// mode to merchant if provided pin matches this pin
        /// </summary>
        /// <param name="pin">user provided pin</param>
        /// <returns>true if pin matches</returns>
        public bool VerifyPIN(string pin)
        {
            if (this._Pin == pin)
            {
                this._Mode = ApplicationMode.IsMerchant;
                return true;
            }

            return false;
        }

        public virtual void Validate()
        {
            List<IValidationError> errors = null;

            if (this.Mode == ApplicationMode.IsMerchant)
            {
                errors = this.ValidateStep(this.Step);
            }
            else if (this.Mode == ApplicationMode.IsPartner)
            {
                errors = this.ValidateFormatting(this.Step);
            }
            else if ((this.Mode == ApplicationMode.IsPartnerReview || this.Mode == ApplicationMode.IsMerchantReview) && this.Step == ApplicationStep.Summary)
            {
                errors = this.ValidateStep(this.Step);
            }
                        
            if (errors != null && errors.Count > 0)
            {
                throw new AppValidationException("Application has encountered validation errors", errors);
            }

        }

        /// <summary>
        /// validates the application based on the step the user is on
        /// </summary>
        /// <param name="step">the step to validate</param>
        protected virtual List<IValidationError> ValidateStep(ApplicationStep step)
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (step == ApplicationStep.Landing || step == ApplicationStep.Summary)
            {
                if (string.IsNullOrWhiteSpace(this._BusinessDBAName))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessDBA, "Business DBA Name is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessContact))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessContact, "Business Contact is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessEmailAddress))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessEmailAddress, "Contact E-Mail Address is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessPhone))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessPhoneNumber, "Contact Phone # is required."));
            }

            if (step == ApplicationStep.Business || step == ApplicationStep.Summary)
            {
                if (string.IsNullOrWhiteSpace(this._BusinessDBAName))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessDBA, "Business DBA Name is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessContact))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessContact, "Business Contact is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessEmailAddress))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessEmailAddress, "Contact E-Mail Address is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessPhone))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessPhoneNumber, "Contact Phone # is required."));

                if (this._OwnershipType == BusinessOwnerShipType.Unknown || string.IsNullOrWhiteSpace(this._OwnershipType.ToString()))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.OwnershipType, "Business Ownership is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessLegalName) && (this._OwnershipType != BusinessOwnerShipType.SoleProprietorShip && this._OwnershipType != BusinessOwnerShipType.Unknown) && !string.IsNullOrWhiteSpace(this._OwnershipType.ToString()))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessLegalName, "Business Legal Name is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessAddress))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessAddress, "Business Address is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessCity))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessCity, "Business City is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessState))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessState, "Business State is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessZip))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessZip, "Business Zip Code is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessMailingAddress))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.MailingAddress, "Business Mailing Address is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessMailingCity))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.MailingCity, "Business Mailing City is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessMailingState))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.MailingState, "Business Mailing State is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessMailingZip))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.MailingZip, "Business Mailing Zip Code is required."));

                if (string.IsNullOrWhiteSpace(this._BusinessDBAPhone))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessPhoneNumber, "Business Phone # is required."));

                if (string.IsNullOrWhiteSpace(this._CustomerServicePhone))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.CustomerPhone, "Customer Service Phone # is required."));

                if (Validation.if_d(this._BusinessStartDate, DateTime.MinValue) == DateTime.MinValue)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessStartDate, "Business Start Date needs to be in the correct format(mm/dd/yyyy)."));
                
                if (string.IsNullOrWhiteSpace(this._BusinessTaxID))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessTaxID, "Federal Tax ID or Social Security Number is required."));

                if (this._BankAccountType == (int)BankAccountTypes.None || string.IsNullOrWhiteSpace(this._BankAccountType.ToString()))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BankAccountType, "Bank Account Type is required."));

                if (string.IsNullOrWhiteSpace(this._RoutingNumber))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.RoutingNumber, "Routing Number is required."));

                if (string.IsNullOrWhiteSpace(this._AccountNumber))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AccountNumber, "AccountNumber is required."));


                //validate this fields only if the AppVisibility is true

                if (this._Question.ProductsServices.AppVisibility && string.IsNullOrEmpty(this._Question.ProductsServices.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.ProductsServices, "Description of Products or Services is required."));

                if (this._Question.BusinessLocation.AppVisibility && string.IsNullOrEmpty(this._Question.BusinessLocation.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessLocation, "Business Location is required."));

                if (this._Question.BuildingSize.AppVisibility && string.IsNullOrEmpty(this._Question.BuildingSize.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BuildingSize, "Approximate Size is required."));

                if (this._Question.IRSReporting.AppVisibility && string.IsNullOrEmpty(this._Question.IRSReporting.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.IRSReporting, "IRS Reporting type is required."));

                if (this._Question.Zone.AppVisibility && string.IsNullOrEmpty(this._Question.Zone.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.Zone, "Zone is required."));
            }

            if (step == ApplicationStep.Owners || step == ApplicationStep.Summary)
            {
                decimal totalPercentage = 0;

                foreach (AppOwner owner in this._Owners)
                {
                    //only count percentage of ownership and validate owners that will not be deleted
                    if (!owner.Delete)
                    {
                        errors.AddRange(owner.Validate(this._Mode));
                        totalPercentage += owner.PercentOwnership;
                    }
                }

                if (totalPercentage > 0
                   && totalPercentage != 100
                   && (this.OwnershipType == BusinessOwnerShipType.Partnership
                       || this.OwnershipType == BusinessOwnerShipType.SoleProprietorShip
                       || this.OwnershipType == BusinessOwnerShipType.TaxExempt))
                {
                    // note:  we only care about ownership percentage equalling 100% only if partnership, sole prop, or tax exempt.
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerPercent, "Ownership percentage must equal 100%"));
                }
                /*
                if (totalPercentage != 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerPercent, "Ownership percentage must equal 100%"));
                */

                //if the ownership type is partnership than there has two be two owners
                if (this._OwnershipType == BusinessOwnerShipType.Partnership && this._Owners.Count() < 2)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.SecondOwnerRequired, "Second owner required for Partnership."));
            }

            if (step == ApplicationStep.Processing || step == ApplicationStep.Summary)
            {

                //processing volume validation
                decimal avgMonthly;
                decimal avgTransaction;
                decimal highTransaction;

                decimal.TryParse(this._Question.AverageMonthlyVolume.Value, out avgMonthly);

                if (this._Question.AverageMonthlyVolume.AppVisibility && avgMonthly == 0)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AverageMonthlyVMCVolume, "Average Monthly Processing Volume is required."));

                decimal.TryParse(this._Question.AverageTicketPerTransaction.Value, out avgTransaction);

                if (this._Question.AverageTicketPerTransaction.AppVisibility && avgTransaction == 0)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.TinfoAverageVMCTicket, "Average Processing Volume per Transaction is required."));

                decimal.TryParse(this._Question.HighestTicketAmount.Value, out highTransaction);

                if (this._Question.HighestTicketAmount.AppVisibility && highTransaction == 0)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.TinfoHighestTicketAmount, "Highest Processing Volume Per Transaction is required."));


                //processing additional information section
                decimal storeFront;
                decimal internet;
                decimal moto;
                decimal tele;

                decimal.TryParse(this._Question.StoreFront.Value, out storeFront);
                decimal.TryParse(this._Question.Internet.Value, out internet);
                decimal.TryParse(this._Question.MailOrder.Value, out moto);
                decimal.TryParse(this._Question.TeleOrder.Value, out tele);

                decimal Total = (storeFront + internet + moto + tele);

                if (Total <= 0)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AcceptTransactions, "Percentage of accepted transactions must be greater than 0."));


                if (string.IsNullOrWhiteSpace(this._Question.Website.Value))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.Website, "Please specify if you have a website for your business."));
                }
                else
                {
                    if ((internet + moto + tele) > 0)
                    {
                        if (this._Question.Website.Value == "0")
                        {
                            errors.Add(new ValidationError((int)AppValidationErrorCode.WebsiteRequired, "Website for your business is required."));
                        }
                    }

                    if (this._Question.Website.Value == "1")
                    {
                    //this assumes the applicant selected "Yes". if they did then
                    //they need to answer the following nested questions
                    if (string.IsNullOrWhiteSpace(this._Question.BusinessWebsite.Value))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessWebsite, "Please enter your website address."));
                    }
                }
                }

            }

            if ((this._Mode == ApplicationMode.IsPartner || this._Mode == ApplicationMode.IsPartnerReview) && (step == ApplicationStep.Fees || step == ApplicationStep.Summary))
            {
                errors.AddRange(this._Fee.Validate());
            }

            if (step == ApplicationStep.Documents || step == ApplicationStep.Summary)
            {
                //List<IValidationError> liValErrors = new List<IValidationError>();

                //if (_AppDocuments.Count == 0)
                //{
                //    liValErrors.Add(new ValidationError((int)AppValidationErrorCode.DocumentAtLeastOneRequired, "At least 1 document must be uploaded")); ;
                //}

                //if (liValErrors.Count > 0)
                //{
                //    errors.AddRange(liValErrors);
                //}
            }

            if (step == ApplicationStep.Summary)
            {
                if (this._Mode == ApplicationMode.IsMerchant || this._Mode == ApplicationMode.IsMerchantReview || this._Mode == ApplicationMode.IsPartnerReview)
                {
                    if (!this._IsAgree)
                        errors.Add(new ValidationError((int)AppValidationErrorCode.IsAgree, "You must agree to the terms of all documents."));

                    if (this._OwnershipType == BusinessOwnerShipType.SoleProprietorShip || this._OwnershipType == BusinessOwnerShipType.Partnership) // Sole Proprietorship and Partnership
                    {
                        if (!this._IsGuaranty)
                            errors.Add(new ValidationError((int)AppValidationErrorCode.IsGuaranty, "You must agree to the Personal Guarantor(Owner) terms."));

                        if (string.IsNullOrWhiteSpace(this._Guarantor))
                            errors.Add(new ValidationError((int)AppValidationErrorCode.GuarantorName, "Personal Guarantor(Owner) Name is required"));
                    }

                }

            }

            errors.AddRange(ValidateFormatting(step));

            return errors;

        }

        /// <summary>
        /// validates the application for Invalid values based on the step the user is on
        /// </summary>
        /// <param name="step">the step to validate</param>
        /// <returns></returns>
        protected virtual List<IValidationError> ValidateFormatting(ApplicationStep step)
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (step == ApplicationStep.Landing || step == ApplicationStep.Business || step == ApplicationStep.Summary)
            {
                if (!string.IsNullOrWhiteSpace(this._BusinessEmailAddress) && !Validation.IsValidEmail(this._BusinessEmailAddress))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBusinessEmail, "Contact Email needs to be in the correct format (name@domain.xxx)."));

                if (!string.IsNullOrWhiteSpace(this._BusinessPhone) && !this._BusinessPhone.IsNumeric(10))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBusinessPhone, "Invalid Contact Phone # (correct Format: ex. 123-456-7890 x 2222)."));
            }

            if (step == ApplicationStep.Business || step == ApplicationStep.Summary)
            {

                if (Validation.if_d(this._BusinessStartDate, DateTime.MinValue) != DateTime.MinValue && !Validation.IsValidDateTime(this._BusinessStartDate.ToString()))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.BusinessStartDate, "Invalid Business Start Date."));

                if (!string.IsNullOrWhiteSpace(this._BusinessZip) && !Validation.IsValidZip(this._BusinessZip))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBusinessZip, "Business Zip Code needs to be in the correct format."));

                if (!string.IsNullOrWhiteSpace(this._BusinessMailingZip) && !Validation.IsValidZip(this._BusinessMailingZip))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidMailingZip, "Business Mailing Zip Code needs to be in the correct format."));

                if (!string.IsNullOrWhiteSpace(this._BusinessDBAPhone) && !this._BusinessDBAPhone.IsNumeric(10))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBusinessDBAPhone, "Invalid Business Phone # (correct Format: ex. 123-456-7890 x 2222)."));

                if (!string.IsNullOrWhiteSpace(this._CustomerServicePhone) && !this._CustomerServicePhone.IsNumeric(10))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidCustomerPhone, "Invalid Customer Service Phone # (correct Format: ex. 123-456-7890 x 2222)."));

                if (!string.IsNullOrWhiteSpace(this._BusinessTaxID) && !this._BusinessTaxID.IsNumeric(9))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBusinessTaxID, "Federal Tax ID or Social Security Number is incorrect. It needs to be 9 digits."));

                if (!string.IsNullOrWhiteSpace(this._BankPhone) && !this._BankPhone.IsNumeric(10))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBankPhone, "Invalid Bank Phone #."));

                if (!string.IsNullOrWhiteSpace(this._RoutingNumber) && !Validation.IsValidRoutingNumber(this._RoutingNumber))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidRouting, "Invalid Routing Number."));

                if (!string.IsNullOrWhiteSpace(this._AccountNumber) && !Validation.IsValidAccountNumber(this._AccountNumber))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidAccountNumber, "Invalid Account Number."));
            }

            if ((step == ApplicationStep.Owners || step == ApplicationStep.Summary) && this._Mode == ApplicationMode.IsPartner)
            {
                decimal totalPercentage = 0;

                foreach (AppOwner owner in this._Owners)
                {
                    errors.AddRange(owner.Validate(this._Mode));
                    totalPercentage += owner.PercentOwnership;
                }

                if (totalPercentage > 0
                    && totalPercentage != 100
                    && (this.OwnershipType == BusinessOwnerShipType.Partnership
                        || this.OwnershipType == BusinessOwnerShipType.SoleProprietorShip
                        || this.OwnershipType == BusinessOwnerShipType.TaxExempt))
                {
                    // note:  we only care about ownership percentage equalling 100% only if partnership, sole prop, or tax exempt.
                        errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerPercent, "Ownership percentage must equal 100%"));
                }
                
                /*
                if (totalPercentage > 0 && totalPercentage != 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidOwnerPercent, "Ownership percentage must equal 100%"));
                 */


            }

            if (step == ApplicationStep.Processing || step == ApplicationStep.Summary)
            {

                //processing volume validation                
                decimal avgMonthly;
                decimal avgTransaction;
                decimal highTransaction;

                decimal.TryParse(this._Question.AverageMonthlyVolume.Value, out avgMonthly);

                if (this._Question.AverageMonthlyVolume.AppVisibility && avgMonthly != 0 && (avgMonthly < 0.01M || avgMonthly > 9999999999.99M))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AverageMonthlyVMCVolume, "Invalid Average Monthly Processing Volume."));

                decimal.TryParse(this._Question.HighestTicketAmount.Value, out highTransaction);

                if (this._Question.HighestTicketAmount.AppVisibility && highTransaction != 0 && (highTransaction < 0.01M || highTransaction > 9999999999.99M))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.TinfoHighestTicketAmount, "Invalid Highest Processing Volume Per Transaction."));

                if (this._Question.AverageTicketPerTransaction.AppVisibility)
                {
                    decimal.TryParse(this._Question.AverageTicketPerTransaction.Value, out avgTransaction);

                    if (avgTransaction != 0 && (avgTransaction < 0.01M || avgTransaction > 9999999999.99M))
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.TinfoAverageVMCTicket, "Invalid Average Processing Volume per Transaction."));
                    }
                    else if (avgTransaction > 0)
                    {
                        if (this._Question.AverageMonthlyVolume.AppVisibility && this._Question.HighestTicketAmount.AppVisibility)
                        {
                            if (avgTransaction > avgMonthly && avgTransaction > highTransaction)
                            {
                                errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidAvgTicket, "Average Ticket amount cannot be greater than the Monthly Volume Amount and High Ticket Amount."));
                            }
                        }
                        else
                        {
                            if (this._Question.AverageMonthlyVolume.AppVisibility && avgTransaction > avgMonthly)
                            {
                                errors.Add(new ValidationError((int)AppValidationErrorCode.AvgTicketHigherThanMonthly, "Average Ticket amount cannot be greater than the Monthly Volume Amount."));
                            }
                            else if (this._Question.HighestTicketAmount.AppVisibility && avgTransaction > highTransaction)
                            {
                                errors.Add(new ValidationError((int)AppValidationErrorCode.AvgTicketHigherThanHigh, "Average Ticket amount cannot be greater than the High Ticket Amount."));
                            }
                        }
                    }
                }


                //processing additional information section
                decimal storeFront;
                decimal internet;
                decimal moto;
                decimal tele;

                decimal.TryParse(this._Question.StoreFront.Value, out storeFront);
                decimal.TryParse(this._Question.Internet.Value, out internet);
                decimal.TryParse(this._Question.MailOrder.Value, out moto);
                decimal.TryParse(this._Question.TeleOrder.Value, out tele);

                if (storeFront < 0 || storeFront > 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidStoreFront, "Invalid store front percentage: percentage must be a numeric value between 0 and 100"));

                if (internet < 0 || internet > 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidInternet, "Invalid internet percentage: percentage must be a numeric value between 0 and 100"));

                if (moto < 0 || moto > 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidMOTO, "Invalid moto percentage: percentage must be a numeric value between 0 and 100"));

                if (tele < 0 || tele > 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidTele, "Invalid telephone percentage: percentage must be a numeric value between 0 and 100"));

                decimal Total = (storeFront + internet + moto + tele);

                if (Total > 0 && Total != 100)
                    errors.Add(new ValidationError((int)AppValidationErrorCode.AcceptTransactions, "Percentage of accepted transactions must equal 100%"));


                if (this._Question.Website.Value == "1" && !string.IsNullOrWhiteSpace(this._Question.BusinessWebsite.Value))
                {
                    if (!this._Question.BusinessWebsite.Value.IsValidWebsite())
                    {
                        errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidBusinessWebsite, "Please enter a valid website address."));
                    }
                }
                
                if (this._Question.PhoneNumber.AppVisibility && !string.IsNullOrWhiteSpace(this._Question.PhoneNumber.Value) && !this._Question.PhoneNumber.Value.IsNumeric(10))
                {
                    errors.Add(new ValidationError((int)AppValidationErrorCode.InvalidTradeReferencePhone, "Incorrect trade reference business phone # (correct Format: ex. 123-456-7890 x 2222)"));
                }

            }

            if ((this._Mode == ApplicationMode.IsPartner || this._Mode == ApplicationMode.IsPartnerReview) && (step == ApplicationStep.Fees || step == ApplicationStep.Summary))
            {
                errors.AddRange(this._Fee.Validate());
            }

            return errors;
        }

        /// <summary>
        /// validates the tradereference section of the application's processign page
        /// </summary>
        /// <returns></returns>
        protected List<IValidationError> ValidateTradeReference()
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (string.IsNullOrWhiteSpace(this._Question.VendorName.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.TradeReferenceDBA, "Please enter the Business DBA of your trade reference."));
            }

            if (string.IsNullOrWhiteSpace(this._Question.PhoneNumber.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.TradeReferencePhone, "Please provide a business phone number for you trade reference."));
            }

            //validating the invalid phone format in the function ValidateFormatting.

            return errors;
        }

        /// <summary>
        /// validates the Merchant Profile section of the application's processign page
        /// </summary>
        /// <returns></returns>
        protected List<IValidationError> ValidateMerchantProfile()
        {
            List<IValidationError> errors = new List<IValidationError>();

            //processing merchant profile
            if (this._Question.ProductSold.AppVisibility && string.IsNullOrWhiteSpace(this._Question.ProductSold.Value))
                errors.Add(new ValidationError((int)AppValidationErrorCode.ProductsSold, "Please specify who you primarily do business with."));

            if (this._Question.ThirdPartySystem.AppVisibility)
            {
            if (string.IsNullOrWhiteSpace(this._Question.ThirdPartySystem.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.IsThirdParty, "Please specify if you your business uses any third party system or software to store, process or transmit cardholder data."));
            }
            else if (this._Question.ThirdPartySystem.Value == "1")
            {
                //this assumes the applicant selected "Yes". if they did then
                //they need to answer the following nested questions
                if (string.IsNullOrWhiteSpace(this._Question.SystemSoftwareName.Value))
                    errors.Add(new ValidationError((int)AppValidationErrorCode.Software, "Please specify the name of the third party system or software."));
            }
            }

            if (this._Question.DeliveryTime.AppVisibility && string.IsNullOrWhiteSpace(this._Question.DeliveryTime.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.DeliveryTime, "Please specify the delivery time for products or services."));
            }
            
            return errors;
        }

        protected virtual List<IValidationError> ValidateMOTOQuestion()
        {
            List<IValidationError> errors = new List<IValidationError>();

            //this assumes sales method/application is retail, so as a result we do not need to
            //validate the moto questionnaire
            if (Validation.if_dec(this._Question.StoreFront.Value, 0M) <= 0 || Validation.if_dec(this._Question.StoreFront.Value, 0M) >= 70)
            {
                return errors;
            }

            if (this._Question.AdvertiseProductServices.AppVisibility && string.IsNullOrWhiteSpace(this._Question.AdvertiseProductServices.Value))
            {
                errors.Add(new ValidationError((int)AppValidationErrorCode.Advertisements, "Please select how you advertise your products or services."));
            }

            return errors;
        }


        #endregion

        public static Application CreateNewApp(BankApplication bankApp)
        {
            switch (bankApp)
            {
                case BankApplication.ACHOnly:
                    return new ACHApplication();
                case BankApplication.WellsCapo:
                    return new WellsFargoCapoApplication();
                case BankApplication.WellsMeritus:
                    return new WellsFargoApplication();
                case BankApplication.WoodForest:
                    return new WoodForestApplication();
                case BankApplication.WoodForestDirectSales:
                    return new WoodForestDirectSalesApplication();
                case BankApplication.WoodForestExpress:
                    return new WoodForestExpApplication();
                case BankApplication.WoodForestPropertyManagement:
                    return new WoodForestPropMgmtApplication();
                default:
                    throw new AppException(string.Format("Cannot initialize application: Unknown bank application [ID={0}]", bankApp.GetHashCode()));
            }
        }

         
    }
}
