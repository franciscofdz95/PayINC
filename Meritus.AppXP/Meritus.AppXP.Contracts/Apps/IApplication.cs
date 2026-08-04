using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Owner;
using Meritus.AppXP.Owner;

namespace Meritus.AppXP.Apps
{

    /// <summary>
    /// this enum helps to determine in what mode the application is opened
    /// it determines if an agent or merchant is working on the application
    /// it also determines if the application is opened for review by partner
    /// </summary>
    enum ApplicationModes
    {
        IsPartner = 0,
        IsMerchant,
        IsReviewApp
    }

    /// <summary>
    /// this enum helps the user to know the current step of the application
    /// an application can be in the business,processing or document steps at any time
    /// this will help the user in validating the fields of that steps only
    /// </summary>
    enum ApplicationSteps
    {
        Business = 0,
        Owners,
        Processing,
        Fees,
        Documents,
        Summary,
        Completed
    }

    /// <summary>
    /// this enum helps the user to know what ownership type of business
    /// </summary>
    enum BusinessOwnerShipTypes
    {
        SoleProprietorShip = 0,
        Partnership,
        PublicCorporation,
        PrivateCorporation,
        TaxExempt,
        LimitedLiabilityCompany
    }

    /// <summary>
    /// all apps must inherit from this interface directly or from base class that implements this interface. 
    /// this interface defines all common properties for an application and methods to validate and submit
    /// and application.
    /// </summary>
    public interface IApplication
    {      

        /// <summary>
        /// an unique id given for each application
        /// </summary>
        int ApplicationID
        {
            get;
            set;
        }
        
        /// <summary>
        /// Name of the Business or Company
        /// </summary>
        string BusinessDBAName
        {
            get ;
            set ;
        }

        /// <summary>
        /// the full name of the primary point of contact for the business
        /// </summary>;
        string BusinessContact
        {
            get ;
            set ;
        }

        /// <summary>
        /// email address for the business
        /// </summary>
        string BusinessEmailAddress
        {
            get ;
            set ;
        }

        /// <summary>
        /// Business/office PhoneNumber
        /// </summary>
        string BusinessPhone
        {
            get;
            set;
        }

        /// <summary>
        /// activation code is specific for only certain agents
        /// </summary>
        string ActivationCode
        {
            get ;
            set ;
        }

        /// <summary>
        /// Business structure of the current business
        /// </summary>
        int BusinessOwnershipType
        {
            get ;
            set ;
        }

        /// <summary>
        /// Legal name of the corporation, LLC, or partnership
        /// </summary>
        string BusinessLegalName
        {
            get ;
            set ;
        }

        /// <summary>
        /// street address of the Business or office
        /// </summary>
        string BusinessAddress
        {
            get ;
            set ;
        }

        /// <summary>
        /// suite/Building number of the business/office 
        /// </summary>
        string BusinessAddress2
        {
            get ;
            set ;
        }

        /// <summary>
        /// city where the Business/office is located
        /// </summary>
        string BusinessCity
        {
            get;
            set;
        }

        /// <summary>
        /// State where the Business/office is located
        /// </summary>
        string BusinessState
        {
            get ;
            set ;
        }

        /// <summary>
        /// Zipcode of the Business/office location
        /// </summary>
        string BusinessZip
        {
            get ;
            set;
        }

        /// <summary>
        /// street address of the mailing address of the business/office
        /// </summary>
        string BusinessMailingAddress
        {
            get ;
            set ;
        }

        /// <summary>
        /// additional address information of the mailing address of the business/office
        /// </summary>
        string BusinessMailingAddress2
        {
            get ;
            set ;
        }

        /// <summary>
        /// city of the mailing address of the business/office
        /// </summary>
        string BusinessMailingCity
        {
            get ;
            set ;
        }

        /// <summary>
        /// state of the mailing address of the business/office
        /// </summary>
        string BusinessMailingState
        {
            get ;
            set ;
        }

        /// <summary>
        /// zipcode of the mailing address of the business/office
        /// </summary>
        string BusinessMailingZip
        {
            get ;
            set ;
        }

        /// <summary>
        /// PhoneNumber of the business owner
        /// </summary>
        string BusinessDBAPhone
        {
            get ;
            set ;
        }

        /// <summary>
        /// customer service phone number of the business
        /// </summary>
        string CustomerServicePhone
        {
            set;
            get;
        }

        /// <summary>
        /// Startdate of the Business
        /// </summary>
        DateTime BusinessStartDate
        {
            get ;
            set ;
        }

        /// <summary>
        /// Federal Tax Identification Number or Employer Identification Number assigned by the IRS
        /// </summary>
        string BusinessTaxID
        {
            get ;
            set ;
        }

        ///// <summary>
        ///// IRS reporting classification that applies to the business
        ///// NOW WE ARE STORING THIS AS A CONCATENATED STRING AND MAY BE WE NEED TO CHANGE THIS
        ///// </summary>
        //string IRSReporting
        //{
        //    get;
        //    set;
        //}

        /// <summary>
        /// products or services will be sold by the business
        /// </summary>
        string MerchantSells
        {
            get;
            set;
        }

        /// <summary>
        /// Suggested Descriptor
        /// </summary>
        string Descriptor
        {
            get ;
            set ;
        }

        /// <summary>
        /// Describes the general surround where the main business office is located
        /// </summary>
        string LocationTypesUID
        {
            get ;
            set ;
        }

        /// <summary>
        /// Describes the general size of the main business office space in square footage.
        /// </summary>
        string SquareFootageUID
        {
            get ;
            set ;
        }

        /// <summary>
        /// Describes the general surrounding where the business is located.
        /// </summary>
        string AreaZonesUID
        {
            get;
            set;
        }

        /// <summary>
        /// name of the bank which issues the account
        /// </summary>
        string BankName
        {
            get ;
            set ;
        }

        /// <summary>
        /// street Address of the issuing bank
        /// </summary>
        string BankAddress
        {
            set;
            get;
        }

        /// <summary>
        /// city,state,Zip of the issue bank location
        /// </summary>
        string BankCityStateZip
        {
            set;
            get;
        }

        /// <summary>
        /// accoutn type of the issuing bank
        /// </summary>
        string BankAccountType
        {
            set;
            get;
        }

        /// <summary>
        /// phone number of the issuing bank
        /// </summary>
        string BankPhone
        {
            set;
            get;
        }

        /// <summary>
        /// name on the bank account
        /// </summary>
        string AccountName
        {
            get ;
            set ;
        }

        /// <summary>
        /// Routing number of the bank account
        /// </summary>
        string RoutingNumber
        {
            get ;
            set;
        }

        /// <summary>
        /// Account number of the bank account
        /// </summary>
        string AccountNumber
        {
            get ;
            set ;
        }

        /// <summary>
        /// total volume that will be processed by the application in one month
        /// </summary>
        decimal TinfoAverageMonthlyVMCVolume
        {
            get;
            set ;
        }

        /// <summary>
        /// the estimated average volume per transactions that will be processed with the application
        /// </summary>
        decimal TinfoAverageVMCTicket
        {
            get;
            set;
        }

        /// <summary>
        /// the estimate of the largest transaction volume you expect to process with the application
        /// </summary>
        decimal TinfoHighestTicketAmount
        {
            get;
            set;
        }

        /// <summary>
        /// % of transactions processed store front
        /// </summary>
        decimal TinfoStoreFrontSwipedPercent
        {
            get ;
            set ;
        }

        /// <summary>
        /// % of transactions processed on the internet
        /// </summary>
        decimal TinfoInterntPercent
        {
            get;
            set;
        }

        /// <summary>
        /// % of transactions processed through Mail Order
        /// </summary>
        decimal TinfoMailOrderPercent
        {
            get;
            set;
        }

        /// <summary>
        /// % of transactions processed through telephone order
        /// </summary>
        decimal TinfoTelephoneOrderPercent
        {
            get;
            set;
        }

        /// <summary>
        /// % charged on the swiped transactions processed
        /// </summary>
        decimal TinfoElectronicDataCaptureSwipedPercent
        {
            get;
            set;
        }

        /// <summary>
        /// % charged on the credit card manual entry transactions processed
        /// </summary>
        decimal TinfoManualEntryNoCardNoImprintPercent
        {
            get;
            set;
        }

        /// <summary>
        /// Retrun policy is the business's process of handling dissatisfied customers.
        /// </summary>
        string ReturnPoliciesUID
        {
            get;
            set;
        }

        /// <summary>
        /// interested in American Express credit cards or not
        /// </summary>
        string AmericanExpress
        {
            get;
            set;
        }

        /// <summary>
        /// check if the user wants a seperate statement for AMEX
        /// </summary>
        string IsAmexStatementSeperate
        {
            get;
            set;
        }

        /// <summary>
        /// MID for the AMEX credit card
        /// </summary>
        string AmericanExpressMID
        {
            get;
            set;
        }

        /// <summary>
        /// determines if the business accepts visa/MC/Discover credit card transactions
        /// </summary>
        string Network
        {
           get;
            set;
        }

        /// <summary>
        /// check to see if the business as a website
        /// </summary>
        string IsWebsite
        {
           get;
            set;
        }

        /// <summary>
        /// website for the business
        /// </summary>
        string BusinessWebsite
        {
           get;
            set;
        }

        /// <summary>
        /// used to check if the merchant has agreed for meritus terms and conditions
        /// </summary>
        bool IsAgree
        {
            get;
            set;
        }

        /// <summary>
        /// used to check if the guarantor has agreed for meritus terms and conditions 
        /// </summary>
        bool IsGuaranty
        {
          get;
            set;
        }

        /// <summary>
        /// name of the guarantor for the business
        /// </summary>
        string Guarantor
        {
            get;
            set;
        }


        /// <summary>
        /// ipaddress of the application created user
        /// </summary>
        string IPAddress
        {
           get;
            set;
        }


        /// <summary>
        /// used to store the signature ID of the corporate owner of the business
        /// </summary>
        int CorporateSignatureID
        {
           get;
            set;
        }

        /// <summary>
        /// used to store the signature of the corporate owner of the business
        /// </summary>
        byte[] CorporateSignature
        {
           get;
            set;
        }

        /// <summary>
        /// used to store the name of the corporate owner of the business
        /// </summary>
        string CorporateSignatureName
        {
            get;
            set;
        }

        /// <summary>
        /// Date when the application is created
        /// </summary>
        DateTime DateCreated
        {
            get;
            set;
        }

        /// <summary>
        /// Date when the application was last updated
        /// </summary>
        DateTime DateUpdated
        {
            get;
            set;
        }


        /// <summary>
        /// MerchantID generated for the Application
        /// </summary>
        int ZID
        {
            get;
            set;
        }

        /// <summary>
        /// when the application completion date
        /// </summary>
        DateTime CompletedDate
        {
            get;
            set;
        }

        /// <summary>
        /// LeadId from which the applciaiton is created
        /// </summary>
        int LeadID
        {
            get;
            set;
        }

        /// <summary>
        /// used to check if the application is in review mode
        /// </summary>
        bool ReviewApp
        {
            get;
            set;
        }

        /// <summary>
        /// used to check what % of the applciaiton fields are filled
        /// </summary>
        decimal CompletedPercent
        {
            get;
            set;
        }

        ///// <summary>
        ///// check with Mark if this is really useful
        ///// </summary>
        //string ReferenceNumber
        //{
        //    get ;
        //    set ;
        //}

        IFee Fee
        {
            get;
        }

        IEquipment Equipment
        {
            get;
        }

        IEnumerable<IOwner> Owner
        {
            get;
        }

        void Validate();

    }
}
