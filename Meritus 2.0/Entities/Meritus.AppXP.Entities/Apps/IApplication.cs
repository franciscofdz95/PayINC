using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Fees;
using Meritus.AppXP.Equipment;
using Meritus.AppXP.Owners;
using Meritus.AppXP.Questions;

namespace Meritus.AppXP.Apps
{

    /// <summary>
    /// this enum helps to determine in what mode the application is opened
    /// it determines if an agent or merchant is working on the application
    /// it also determines if the application is opened for review by partner
    /// </summary>
    public enum ApplicationMode
    {
        Unknown = 0,
        IsPartner = 1,
        IsMerchant = 2,
        IsMerchantReview = 3,
        IsPartnerReview = 4,
    }

    /// <summary>
    /// this enum helps the user to know the current step of the application
    /// an application can be in the business,processing or document steps at any time
    /// this will help the user in validating the fields of that steps only
    /// </summary>
    public enum ApplicationStep
    {
        Unknown = 0,
        Landing = 1,
        Business = 2,
        Owners = 3,
        Processing = 4,
        Fees = 5,
        Documents = 6,
        Summary = 7,
        Signing = 8
    }

    /// <summary>
    /// this enum helps the user to know what ownership type of business. the lookup table
    /// can be found in primuspayments.dbo.BusinessStructures. We'll need to add a new 
    /// ID column to correspond to the enum values
    /// </summary>
    public enum BusinessOwnerShipType
    {
        Unknown = 0,
        SoleProprietorShip = 1,
        Partnership = 2,
        PublicCorporation = 3,
        PrivateCorporation = 4,
        TaxExempt = 5,
        LimitedLiabilityCompany = 6
    }

    /// <summary>
    /// identifies the type of bank file application associated to the merchant
    /// application. the enum values map to the BankFile table in primupayments
    /// </summary>
    public enum BankApplication
    {
        Unknown = 0,
        WellsMeritus = 1,
        ACHOnly = 2,
        WoodForest = 3,
        WoodForestExpress = 4,
        WoodForestPropertyManagement = 5,
        WellsCapo = 6,

        /// <summary>
        /// Woodforest for DS only. this application is the same as WoodForest
        /// but was created specifically for  DS. We'll need to add a new row
        /// to the BankFile table and a new column called visible so we can
        /// hide this bank app from the public
        /// </summary>
        WoodForestDirectSales = 7,
    }

    /// <summary>
    /// identifies the type of Bank Account associated to the merchant application.
    /// </summary>
    public enum BankAccountTypes
    {
        None = 0,
        Checking = 1,
        Saving = 2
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
        /// specifies the type of bank application the app is assigned to
        /// </summary>
        BankApplication BankApplication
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
        BusinessOwnerShipType OwnershipType
        {
            get;
            set;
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

        ///// <summary>
        ///// products or services will be sold by the business
        ///// </summary>
        //string MerchantSells
        //{
        //    get;
        //    set;
        //}

        /// <summary>
        /// Suggested Descriptor
        /// </summary>
        string Descriptor
        {
            get ;
            set ;
        }

        ///// <summary>
        ///// Describes the general surround where the main business office is located
        ///// </summary>
        //string LocationTypesUID
        //{
        //    get ;
        //    set ;
        //}

        ///// <summary>
        ///// Describes the general size of the main business office space in square footage.
        ///// </summary>
        //string SquareFootageUID
        //{
        //    get ;
        //    set ;
        //}

        ///// <summary>
        ///// Describes the general surrounding where the business is located.
        ///// </summary>
        //string AreaZonesUID
        //{
        //    get;
        //    set;
        //}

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
        int BankAccountType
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
        /// LeadId from which the application is created
        /// </summary>
        int LeadID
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

        AppFee Fee
        {
            get;
        }

        IEnumerable<IAppOwner> Owners
        {
            get;
        }

        /// <summary>
        /// equipment questionnaire for applicants to answer
        /// </summary>
        AppEquipment Equipment
        {
            get;
        }

        /// <summary>
        /// questions for applicants to answer
        /// </summary>
        AppQuestion Question
        {
            get;
        }

        Guid DocuSignTemplateUID
        {
            get;
            set;
        }

        /// <summary>
        /// determines which viewing mode the application is in
        /// </summary>
        ApplicationMode Mode
        {
            get;
            set;
        }


        /// <summary>
        /// determines the last completed step the application was in
        /// </summary>
        ApplicationStep Step
        {
            get;
            set;
        }

        /// <summary>
        /// PIN to access the application in App XP short form and DocuSign
        /// </summary>
        string Pin
        {
            set;
        }

        /// <summary>
        /// number of failed attempts for PIN, should reset to 0 if
        /// user enters a valid PIN number
        /// </summary>
        int PinAttempts
        {
            get;
            set;
        }

        /// <summary>
        /// to check if the app was created in testmode or not
        /// </summary>
        bool TestMode
        {
            get;
            set;
        }

        void Validate();

    }
}
