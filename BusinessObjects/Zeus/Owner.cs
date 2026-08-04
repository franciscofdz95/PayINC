using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Owner : ICloneable
    {
        public enum CreditType
        {
            Experian = 1,
            TransUnion = 2,
        }

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Owner Clone()
        {
            return (Owner)this.MemberwiseClone();
        }

        public Owner OwnerClone = null;

        public void CloneOwner()
        {
            this.OwnerClone = (Owner)this.MemberwiseClone();
        }

        string m_OwnerID = string.Empty;
        string m_MerchantAppsUID = string.Empty;
        int m_OwnershipType = 0;
        bool m_ChangeOfOwnership;
        string m_FullName = string.Empty;
        string m_LastName = string.Empty;
        string m_FirstName = string.Empty;
        string m_MiddleName = string.Empty;
        string m_Prefix = string.Empty;
        string m_Suffix = string.Empty;
        string m_SSN = string.Empty;
        //Field added for PXP-13771 by koshlendra
        string m_SSNHashed = string.Empty;
        DateTime m_DOB;
        string m_Title = string.Empty;
        decimal m_PercentOwnership;
        string m_DriversLicense = string.Empty;
        string m_DriversLicenseState = string.Empty;
        DateTime m_DriversLicenseExp;
        bool m_OwnProperty = false;
        bool m_RentProperty = false;
        int m_HowLongYrs = 0;
        int m_HowLongMths = 0;
        string m_Address1 = string.Empty;
        string m_Address2 = string.Empty;
        string m_City = string.Empty;
        string m_County = string.Empty;
        string m_Country = string.Empty;
        string m_State = string.Empty;
        string m_Province = string.Empty;
        string m_Zip = string.Empty;
        string m_HomePhone = string.Empty;

        //Added for phone Country Code and Extention 
        string m_HomePhoneCountryCode = string.Empty;
        string m_HomePhoneExt = string.Empty;

        string m_BusPhone = string.Empty;
        string m_BusPhoneExt = string.Empty;
        string m_CellPhone = string.Empty;
        string m_Fax = string.Empty;
        string m_Email = string.Empty;
        int m_Position;
        string m_NameAddressSSNSummary = string.Empty;
        string m_NameAddressPhoneSummary = string.Empty;
        string m_MATCH = string.Empty;
        string m_CreditScore = string.Empty;
        string m_TradeStatus = string.Empty;
        int m_NoofTrades;
        DateTime m_OldestTrade;

        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;
        DateTime m_CreditDate;
        string m_Inquiry = string.Empty;
        string m_PassportNumber = string.Empty;
        string m_IDCardNumber = string.Empty;
        string m_IDNationality = string.Empty;
        //PXP-2891
        bool m_BeneficialOwner = false;
        bool m_AuthorizedSignature = false;
        //added by koshlendra for PXP-4979 start
        bool m_CBRWaived = false;
        //added by koshlendra for PXP-4979 end

        //added by alamadrid for DM-4646 start
        bool m_PersonalGuarantor = false;
        //added by alamadrid for DM-4646 end

        public string Inquiry
        {
            get { return m_Inquiry; }
            set { m_Inquiry = value; }
        }

        public string OwnerID
        {
            get { return m_OwnerID; }
            set { m_OwnerID = value; }
        }
        public string MerchantAppsUID
        {
            get { return m_MerchantAppsUID; }
            set { m_MerchantAppsUID = value; }
        }
        public int OwnershipType
        {
            get { return m_OwnershipType; }
            set { m_OwnershipType = value; }
        }
        public bool ChangeOfOwnership
        {
            get { return m_ChangeOfOwnership; }
            set { m_ChangeOfOwnership = value; }
        }
        public string FullName
        {
            get { return m_FullName; }
            set { m_FullName = value.Trim(); ; }
        }
        public string LastName
        {
            get { return m_LastName; }
            set { m_LastName = value.Trim(); }
        }
        public string FirstName
        {
            get { return m_FirstName; }
            set { m_FirstName = value.Trim(); }
        }
        public string MiddleName
        {
            get { return m_MiddleName; }
            set { m_MiddleName = value.Trim(); }
        }
        public string Prefix
        {
            get { return m_Prefix; }
            set { m_Prefix = value; }
        }
        public string Suffix
        {
            get { return m_Suffix; }
            set { m_Suffix = value; }
        }

        //Field added for PXP-13771 by Koshlendra 
        public string SSNHashed
        {
            get { return m_SSNHashed; }
            set { m_SSNHashed = value; }
        }
        public string SSN
        {
            get { return m_SSN; }
            set { m_SSN = value.Trim(); }
        }
        public DateTime DOB
        {
            get { return m_DOB; }
            set { m_DOB = value; }
        }
        public string Title
        {
            get { return m_Title; }
            set { m_Title = value; }
        }
        public decimal PercentOwnership
        {
            get { return m_PercentOwnership; }
            set { m_PercentOwnership = value; }
        }
        public string DriversLicense
        {
            get { return m_DriversLicense; }
            set { m_DriversLicense = value.Trim(); }
        }
        public string DriversLicenseState
        {
            get { return m_DriversLicenseState; }
            set { m_DriversLicenseState = value; }
        }
        public DateTime DriversLicenseExp
        {
            get { return m_DriversLicenseExp; }
            set { m_DriversLicenseExp = value; }
        }
        public bool OwnProperty
        {
            get { return m_OwnProperty; }
            set { m_OwnProperty = value; }
        }
        public bool RentProperty
        {
            get { return m_RentProperty; }
            set { m_RentProperty = value; }
        }
        public int HowLongYrs
        {
            get { return m_HowLongYrs; }
            set { m_HowLongYrs = value; }
        }
        public int HowLongMths
        {
            get { return m_HowLongMths; }
            set { m_HowLongMths = value; }
        }
        public string Address1
        {
            get { return m_Address1; }
            set { m_Address1 = value.Trim(); }
        }
        public string Address2
        {
            get { return m_Address2; }
            set { m_Address2 = value.Trim(); }
        }
        public string City
        {
            get { return m_City; }
            set { m_City = value.Trim(); }
        }
        public string County
        {
            get { return m_County; }
            set { m_County = value; }
        }
        public string Country
        {
            get { return m_Country; }
            set { m_Country = value; }
        }

        public string IDNationality
        {
            get { return m_IDNationality; }
            set { m_IDNationality = value; }
        }
        public string State
        {
            get { return m_State; }
            set { m_State = value.Trim(); }
        }

        public string Province
        {
            get { return m_State; }
            set { m_Province = value; }
        }

        public string Zip
        {
            get { return m_Zip; }
            set { m_Zip = value.Trim(); }
        }
        public string HomePhone
        {
            get { return m_HomePhone; }
            set { m_HomePhone = value.Trim(); }
        }
        //Added for phone Country Code and Extention 
        public string HomePhoneCountryCode
        {
            get { return m_HomePhoneCountryCode; }
            set { m_HomePhoneCountryCode = value; }
        }
        //Added for phone Country Code and Extention 
        public string HomePhoneExt
        {
            get { return m_HomePhoneExt; }
            set { m_HomePhoneExt = value; }
        }

        public string BusPhone
        {
            get { return m_BusPhone; }
            set { m_BusPhone = value; }
        }
        public string BusPhoneExt
        {
            get { return m_BusPhoneExt; }
            set { m_BusPhoneExt = value; }
        }
        public string CellPhone
        {
            get { return m_CellPhone; }
            set { m_CellPhone = value; }
        }
        public string Fax
        {
            get { return m_Fax; }
            set { m_Fax = value; }
        }
        public string Email
        {
            get { return m_Email; }
            set { m_Email = value.Trim(); }
        }
        public int Position
        {
            get { return m_Position; }
            set { m_Position = value; }
        }

        public string NameAddressSSNSummary { get { return m_NameAddressSSNSummary; } set { m_NameAddressSSNSummary = value; } }
        public string NameAddressPhoneSummary { get { return m_NameAddressPhoneSummary; } set { m_NameAddressPhoneSummary = value; } }
        public string MATCH { get { return m_MATCH; } set { m_MATCH = value; } }
        public string CreditScore { get { return m_CreditScore; } set { m_CreditScore = value; } }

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

        public DateTime CreditDate
        {
            get { return m_CreditDate; }
            set { m_CreditDate = value; }
        }

        public string TradeStatus
        {
            get { return m_TradeStatus; }
            set { m_TradeStatus = value; }
        }

        public int NoofTrades
        {
            get { return m_NoofTrades; }
            set { m_NoofTrades = value; }
        }

        public DateTime OldestTrade
        {
            get { return m_OldestTrade; }
            set { m_OldestTrade = value; }
        }

        public DateTime TCreditDate
        {
            get;
            set;
        }

        public string TCreditScore
        {
            get;
            set;
        }

        public string TTradeStatus
        {
            get;
            set;
        }

        public int TNoofTrades
        {
            get;
            set;
        }

        public DateTime TOldestTrade
        {
            get;
            set;
        }

        public string PassportNumber
        {
            get { return m_PassportNumber; }
            set { m_PassportNumber = value.Trim(); }
        }

        public string IDCardNumber
        {
            get { return m_IDCardNumber; }
            set { m_IDCardNumber = value.Trim(); }
        }

        //PXP-2891
        public bool BeneficialOwner
        {
            get { return m_BeneficialOwner; }
            set { m_BeneficialOwner = value; }
        }
        public bool AuthorizedSignature
        {
            get { return m_AuthorizedSignature; }
            set { m_AuthorizedSignature = value; }
        }

        //added by koshlendra for PXP-4979 start
        public bool CBRWaived
        {
            get { return m_CBRWaived; }
            set { m_CBRWaived = value; }
        }
        //added by koshlendra for PXP-4979 end

        //added by alamadrid for DM-4646 start
        public bool PersonalGuarantor
        {
            get { return m_PersonalGuarantor; }
            set { m_PersonalGuarantor = value; }
        }
        //added by alamadrid for DM-4646 end

        public string TaxID { get; set; }
        public int OwnerCatagoryID { get; set; }
        public bool IsBusinessOwnedByCorporate { get; set; }
    }
}
