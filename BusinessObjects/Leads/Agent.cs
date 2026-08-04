using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class Agent : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Agent Clone()
        {
            return (Agent)this.MemberwiseClone();
        }

        public Agent AgentClone = null;

        public void CloneAgent()
        {
            this.AgentClone = (Agent)this.MemberwiseClone();
        }


        public int SalesForceID { get; set; }

        string m_AgentFullName = string.Empty;
        string m_ParentAgentFullName = string.Empty;
        string m_AgentUID = string.Empty;
        string m_PrimaryContactUID = string.Empty;
        string m_ParentUID = string.Empty;
        string m_StatusUID = string.Empty;
        string m_FormsCategoryUID = string.Empty;
        string m_MasterAgentUID = string.Empty;
        string m_AgentTypeUID = string.Empty;
        string m_AgentDBA = string.Empty;
        string m_LastName = string.Empty;
        string m_FirstName = string.Empty;
        string m_LegalName = string.Empty;
        string m_Password = string.Empty;
        string m_AddressLine1 = string.Empty;
        string m_AddressLine2 = string.Empty;
        string m_City = string.Empty;
        string m_State = string.Empty;
        string m_Country = string.Empty;
        string m_ZipCode;
        string m_Phone = string.Empty;
        string m_CellPhone = string.Empty;
        string m_Email = string.Empty;
        string m_Fax = string.Empty;
        string m_TaxID = string.Empty;
        string m_SSNNumber = string.Empty;
        string m_BankAccountNumber = string.Empty;
        string m_BankABA = string.Empty;
        string m_BankIBAN = string.Empty;
        string m_BankSwiftID = string.Empty;
        string m_BankTransitNumber = string.Empty;
        string m_BankCode = string.Empty;
        string m_BankBranchCode = string.Empty;
        string m_BankName = string.Empty;
        string m_BankWireRecepientName = string.Empty;
        string m_ContactTitle = string.Empty;
        string m_ContactFirstName = string.Empty;
        string m_ContactLastName = string.Empty;
        string m_ContactPhone = string.Empty;
        string m_ContactCell = string.Empty;
        string m_ContactEmail = string.Empty;
        string m_BillingFullName = string.Empty;
        string m_BillingAddressLine1 = string.Empty;
        string m_BillingAddressLine2 = string.Empty;
        string m_BillingCity = string.Empty;
        string m_BillingState = string.Empty;
        string m_BillingCountry = string.Empty;
        string m_BillingProvince = string.Empty;
        string m_Province = string.Empty;
        string m_BillingZipCode;
        string m_Misc = string.Empty;
        string m_CorporateTaxID = string.Empty;
        string m_MerchantMemo = string.Empty;
        string m_AgentMemo = string.Empty;
        string m_PaymentMethod = string.Empty;
        string m_ShippingFullName = string.Empty;
        //string m_ContactTitle2 = string.Empty;
        //string m_ContactFirstName2 = string.Empty;
        //string m_ContactLastName2 = string.Empty;
        //string m_ContactPhone2 = string.Empty;
        //string m_ContactCell2 = string.Empty;
        //string m_ContactEmail2 = string.Empty;
        string m_NotificationEmails = string.Empty;
        string m_KeywordSearch = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        string m_SpouseName;
        string m_Child1;
        string m_Child2;
        string m_Child3;
        string m_Pets;
        string m_AlmaMater;
        string m_FavoriteSportsTeam;
        string m_FavoriteDrink;
        string m_AgentCategory;
        string m_AgentCategoryUID;
        string m_Experience;
        string m_NumberofAgents;
        string m_NumberofDeals;
        string m_OtherProcessors;
        string m_VerticalMarkets;
        string m_BankAddressLine1;
        string m_BankAddressLine2;
        string m_BankCity;
        string m_BankState;
        string m_BankZipCode;
        string m_BankCountry;
        string m_BankProvince;
        string m_AgentEdgeID = string.Empty;
        string m_RequestedByUser = string.Empty;
        string m_OnboardingNote = string.Empty;
        string m_AssociationNumber;


        bool m_MeritusPays = false;
        bool m_EmailCorrespondent = false;
        bool m_SuppressPaperStatement = false;
        bool m_DisplayRetrievalChargeBacksOnline = false;
        bool m_BillingAddressAsAbove = false;
        bool m_ReportSuppressDetails = true;
        bool m_EnableOnlineApp = false;
        bool m_ETFWaived = false;
        bool m_HasChildren = false;
        bool m_EnableOnlineAppReview = false;
        bool m_IsOtherUser = false;

        int m_AgentOrder;
        int m_AgentID;
        int m_ResidualReportVersion;
        int m_PricingProgramID;
        int m_TerritoryManager;
        int m_ScheduleAFeeTypeID;

        IList<Agent> m_Agents = null;
        IList<GenericListItem> m_ResidualReportItems = null;
        IList<AgentPayout> m_AgentPayouts = null;
        IDictionary<int, AgentAlerts> m_AgentAlerts = null;

        //Fee
        DateTime m_DOB;
        DateTime m_EffectiveDate;
        DateTime m_DateCreated;
        DateTime m_DateUpdated;
        DateTime m_Anniversary;
        DateTime m_Child1DOB;
        DateTime m_Child2DOB;
        DateTime m_Child3DOB;

        decimal m_Vmc_qual_disc_cost = 0;
        decimal m_Vmc_qual_item_cost = 0;
        decimal m_Vmc_qual_disc_retail = 0;
        decimal m_Vmc_qual_item_retail = 0;
        decimal m_Vmc_midqual_disc_cost = 0;
        decimal m_Vmc_midqual_item_cost = 0;
        decimal m_Vmc_midqual_disc_retail = 0;
        decimal m_Vmc_midqual_item_retail = 0;
        decimal m_Vmc_nonqual_disc_cost = 0;
        decimal m_Vmc_nonqual_item_cost = 0;
        decimal m_Vmc_nonqual_disc_retail = 0;
        decimal m_Vmc_nonqual_item_retail = 0;

        //default agent brand to Meritus because we may have other Meritus portals that may create
        //Agents and if they do, we want them to automatically assign the brand to Meritus. 
        //Optimal merchants will be created in Zeus and the user will have a drop down to select the
        //required agent brand value. The Type is called MerchantBrand as the Branding was created for
        //merchants earlier.
        private MerchantBrand _Brand = MerchantBrand.Meritus;
        private string m_OktaUserID = string.Empty;
        private bool m_IsMFAEnabled = false;
        private string m_MFAGroupID = string.Empty;
        private string m_UserEmail = string.Empty;
        /// <summary>
        /// THE attribute that determines whether a merchant is a Meritus or Optimal merchant. Use this
        /// attribute to run any agent brand specific logic but do not update this property. this
        /// property must only be set when inserting a agent to PrimusPayments or set when
        /// reading a agent from the DAO.The Type is called MerchantBrand as the Branding was created for
        /// merchants earlier.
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

        List<Contact> m_ContactList;
        bool m_EnableFixedCharges = false;

        public List<Contact> ContactList
        {
            get { return m_ContactList; }
            set { m_ContactList = value; }
        }

        string m_BusinessStructureUID;

        public string BusinessStructureUID
        {
            get { return m_BusinessStructureUID; }
            set { m_BusinessStructureUID = value; }
        }

        public bool EnableOnlineApp
        {
            get { return m_EnableOnlineApp; }
            set { m_EnableOnlineApp = value; }
        }

        public bool EnableFixedCharges
        {
            get { return m_EnableFixedCharges; }
            set { m_EnableFixedCharges = value; }
        }
        // PXP-11869 anuj 
        bool m_EnableAdditionalSpecialRequests = false;
        public bool EnableAdditionalSpecialRequests
        {
            get { return m_EnableAdditionalSpecialRequests; }
            set { m_EnableAdditionalSpecialRequests = value; }
        }

        public bool HasChildren
        {
            get { return m_HasChildren; }
            set { m_HasChildren = value; }
        }

        public bool ETFWaived
        {
            get { return m_ETFWaived; }
            set { m_ETFWaived = value; }
        }

        public bool EnableOnlineAppReview
        {
            get { return m_EnableOnlineAppReview; }
            set { m_EnableOnlineAppReview = value; }
        }

        public string BankCurrency { get; set; }



        public Agent()
        { }

        public Agent(string AgentUID, string LastName, string FirstName)
        {
            m_AgentUID = AgentUID;
            m_LastName = LastName;
            m_FirstName = FirstName;
        }

        /// <summary>
        /// Returns Agent.UID (GUID)
        /// </summary>
        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }

        public string AgentEdgeID
        {
            get { return m_AgentEdgeID; }
            set { m_AgentEdgeID = value; }
        }

        public string AgentFullName
        {
            get { return m_AgentFullName; }
            set { m_AgentFullName = value; }
        }

        public string ParentAgentFullName
        {
            get { return m_ParentAgentFullName; }
            set { m_ParentAgentFullName = value; }
        }

        /// <summary>
        /// Returns Agent.ID (Int)
        /// </summary>
        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        public string ParentUID
        {
            get { return m_ParentUID; }
            set { m_ParentUID = value; }
        }

        public string PrimaryContactUID
        {
            get { return m_PrimaryContactUID; }
            set { m_PrimaryContactUID = value; }
        }

        public string StatusUID
        {
            get { return m_StatusUID; }
            set { m_StatusUID = value; }
        }

        public string FormsCategoryUID
        {
            get { return m_FormsCategoryUID; }
            set { m_FormsCategoryUID = value; }
        }

        public int AgentOrder
        {
            get { return m_AgentOrder; }
            set { m_AgentOrder = value; }
        }

        public string MasterAgentUID
        {
            get { return m_MasterAgentUID; }
            set { m_MasterAgentUID = value; }
        }

        public string AgentTypeUID
        {
            get { return m_AgentTypeUID; }
            set { m_AgentTypeUID = value; }
        }

        public string AgentDBA
        {
            get { return m_AgentDBA; }
            set { m_AgentDBA = value; }
        }

        public string LastName
        {
            get { return m_LastName; }
            set { m_LastName = value; }
        }

        public string FirstName
        {
            get { return m_FirstName; }
            set { m_FirstName = value; }
        }

        public string LegalName
        {
            get { return m_LegalName; }
            set { m_LegalName = value; }
        }

        public DateTime DOB
        {
            get { return m_DOB; }
            set { m_DOB = value; }
        }

        public string Password
        {
            get { return m_Password; }
            set { m_Password = value; }
        }

        public string AddressLine1
        {
            get { return m_AddressLine1; }
            set { m_AddressLine1 = value; }
        }

        public string AddressLine2
        {
            get { return m_AddressLine2; }
            set { m_AddressLine2 = value; }
        }

        public string City
        {
            get { return m_City; }
            set { m_City = value; }
        }

        public string State
        {
            get { return m_State; }
            set { m_State = value; }
        }

        public string Country
        {
            get { return m_Country; }
            set { m_Country = value; }
        }

        public string ZipCode
        {
            get { return m_ZipCode; }
            set { m_ZipCode = value; }
        }

        public string Phone
        {
            get { return m_Phone; }
            set { m_Phone = value; }
        }

        public string CellPhone
        {
            get { return m_CellPhone; }
            set { m_CellPhone = value; }
        }

        public string Email
        {
            get { return m_Email; }
            set { m_Email = value; }
        }

        public string Fax
        {
            get { return m_Fax; }
            set { m_Fax = value; }
        }

        public string TaxID
        {
            get { return m_TaxID; }
            set { m_TaxID = value; }
        }

        public string SSNNumber
        {
            get { return m_SSNNumber; }
            set { m_SSNNumber = value; }
        }

        public string BankAccountNumber
        {
            get { return m_BankAccountNumber; }
            set { m_BankAccountNumber = value; }
        }

        public string BankABA
        {
            get { return m_BankABA; }
            set { m_BankABA = value; }
        }

        public string BankIBAN
        {
            get { return m_BankIBAN; }
            set { m_BankIBAN = value; }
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

        public string BankSwiftID
        {
            get { return m_BankSwiftID; }
            set { m_BankSwiftID = value; }
        }

        public string BankName
        {
            get { return m_BankName; }
            set { m_BankName = value; }
        }

        public string BankWireRecepientName
        {
            get { return m_BankWireRecepientName; }
            set { m_BankWireRecepientName = value;}
        }

        public string ContactTitle
        {
            get { return m_ContactTitle; }
            set { m_ContactTitle = value; }
        }

        public string ContactFirstName
        {
            get { return m_ContactFirstName; }
            set { m_ContactFirstName = value; }
        }

        public string ContactLastName
        {
            get { return m_ContactLastName; }
            set { m_ContactLastName = value; }
        }

        public string ContactPhone
        {
            get { return m_ContactPhone; }
            set { m_ContactPhone = value; }
        }

        public string ContactCell
        {
            get { return m_ContactCell; }
            set { m_ContactCell = value; }
        }

        public string ContactEmail
        {
            get { return m_ContactEmail; }
            set { m_ContactEmail = value; }
        }

        public string BillingFullName
        {
            get { return m_BillingFullName; }
            set { m_BillingFullName = value; }
        }

        public string ShippingFullName
        {
            get { return m_ShippingFullName; }
            set { m_ShippingFullName = value; }
        }

        public string BillingAddressLine1
        {
            get { return m_BillingAddressLine1; }
            set { m_BillingAddressLine1 = value; }
        }

        public string BillingAddressLine2
        {
            get { return m_BillingAddressLine2; }
            set { m_BillingAddressLine2 = value; }
        }

        public string BillingCity
        {
            get { return m_BillingCity; }
            set { m_BillingCity = value; }
        }

        public string BillingState
        {
            get { return m_BillingState; }
            set { m_BillingState = value; }
        }

        public string BillingCountry
        {
            get { return m_BillingCountry; }
            set { m_BillingCountry = value; }
        }

        public string BillingProvince
        {
            get { return m_BillingState; }
            set { m_BillingProvince = value; }
        }


        public string Province
        {
            get { return m_State; }
            set { m_Province = value; }
        }

        public string BillingZipCode
        {
            get { return m_BillingZipCode; }
            set { m_BillingZipCode = value; }
        }

        public bool EmailCorrespondent
        {
            get { return m_EmailCorrespondent; }
            set { m_EmailCorrespondent = value; }
        }

        public bool SuppressPaperStatement
        {
            get { return m_SuppressPaperStatement; }
            set { m_SuppressPaperStatement = value; }
        }

        public bool DisplayRetrievalChargeBacksOnline
        {
            get { return m_DisplayRetrievalChargeBacksOnline; }
            set { m_DisplayRetrievalChargeBacksOnline = value; }
        }

        public bool BillingAddressAsAbove
        {
            get { return m_BillingAddressAsAbove; }
            set { m_BillingAddressAsAbove = value; }
        }

        public string Misc
        {
            get { return m_Misc; }
            set { m_Misc = value; }
        }

        public int ResidualReportVersion
        {
            get { return m_ResidualReportVersion; }
            set { m_ResidualReportVersion = value; }
        }

        public string CorporateTaxID
        {
            get { return m_CorporateTaxID; }
            set { m_CorporateTaxID = value; }
        }

        public string MerchantMemo
        {
            get { return m_MerchantMemo; }
            set { m_MerchantMemo = value; }
        }

        public string AgentMemo
        {
            get { return m_AgentMemo; }
            set { m_AgentMemo = value; }
        }

        public bool MeritusPays
        {
            get { return m_MeritusPays; }
            set { m_MeritusPays = value; }
        }

        public string PaymentMethod
        {
            get { return m_PaymentMethod; }
            set { m_PaymentMethod = value; }
        }

        public IList<Agent> Agents
        {
            get { return m_Agents; }
            set { m_Agents = value; }
        }

        public IList<GenericListItem> ResidualReportItems
        {
            get { return m_ResidualReportItems; }
            set { m_ResidualReportItems = value; }
        }

        public IList<AgentPayout> AgentPayouts
        {
            get { return m_AgentPayouts; }
            set { m_AgentPayouts = value; }
        }

        public IDictionary<int, AgentAlerts> AgentAlerts
        {
            get { return m_AgentAlerts; }
            set { m_AgentAlerts = value; }
        }

        public string BankAddressLine1
        {
            get { return m_BankAddressLine1; }
            set { m_BankAddressLine1 = value; }
        }

        public string BankAddressLine2
        {
            get { return m_BankAddressLine2; }
            set { m_BankAddressLine2 = value; }
        }

        public string BankCity
        {
            get { return m_BankCity; }
            set { m_BankCity = value;}
        }

        public string BankState
        {
            get { return m_BankState; }
            set { m_BankState = value;}
        }

        public string BankZipCode
        {
            get { return m_BankZipCode; }
            set { m_BankZipCode = value; }
        }

        public string BankCountry
        {
            get { return m_BankCountry; }
            set { m_BankCountry = value;}
        }

        public string BankProvince
        {
            get { return m_BankState; }
            set { m_BankProvince = value; }
        }
        //fees
        public DateTime EffectiveDate { get { return m_EffectiveDate; } set { m_EffectiveDate = value; } }

        public decimal Vmc_qual_disc_cost { get { return m_Vmc_qual_disc_cost; } set { m_Vmc_qual_disc_cost = value; } }

        public decimal Vmc_qual_item_cost { get { return m_Vmc_qual_item_cost; } set { m_Vmc_qual_item_cost = value; } }

        public decimal Vmc_qual_disc_retail { get { return m_Vmc_qual_disc_retail; } set { m_Vmc_qual_disc_retail = value; } }

        public decimal Vmc_qual_item_retail { get { return m_Vmc_qual_item_retail; } set { m_Vmc_qual_item_retail = value; } }

        public decimal Vmc_midqual_disc_cost { get { return m_Vmc_midqual_disc_cost; } set { m_Vmc_midqual_disc_cost = value; } }

        public decimal Vmc_midqual_item_cost { get { return m_Vmc_midqual_item_cost; } set { m_Vmc_midqual_item_cost = value; } }

        public decimal Vmc_midqual_disc_retail { get { return m_Vmc_midqual_disc_retail; } set { m_Vmc_midqual_disc_retail = value; } }

        public decimal Vmc_midqual_item_retail { get { return m_Vmc_midqual_item_retail; } set { m_Vmc_midqual_item_retail = value; } }

        public decimal Vmc_nonqual_disc_cost { get { return m_Vmc_nonqual_disc_cost; } set { m_Vmc_nonqual_disc_cost = value; } }

        public decimal Vmc_nonqual_item_cost { get { return m_Vmc_nonqual_item_cost; } set { m_Vmc_nonqual_item_cost = value; } }

        public decimal Vmc_nonqual_disc_retail { get { return m_Vmc_nonqual_disc_retail; } set { m_Vmc_nonqual_disc_retail = value; } }

        public decimal Vmc_nonqual_item_retail { get { return m_Vmc_nonqual_item_retail; } set { m_Vmc_nonqual_item_retail = value; } }

        public override string ToString()
        {
            return Convert.ToString(m_FirstName + " " + m_LastName).Trim();
        }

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

        public string KeywordSearch
        {
            get { return m_KeywordSearch; }
            set { m_KeywordSearch = value; }
        }

        public bool ReportSuppressDetails
        {
            get { return this.m_ReportSuppressDetails; }
            set { this.m_ReportSuppressDetails = value; }
        }

        public string SpouseName
        {
            get { return m_SpouseName; }
            set { m_SpouseName = value; }
        }

        public DateTime Anniversary
        {
            get { return m_Anniversary; }
            set { m_Anniversary = value; }
        }

        public string Child1
        {
            get { return m_Child1; }
            set { m_Child1 = value; }
        }

        public string Child2
        {
            get { return m_Child2; }
            set { m_Child2 = value; }
        }

        public string Child3
        {
            get { return m_Child3; }
            set { m_Child3 = value; }
        }

        public DateTime Child1DOB
        {
            get { return m_Child1DOB; }
            set { m_Child1DOB = value; }
        }

        public DateTime Child2DOB
        {
            get { return m_Child2DOB; }
            set { m_Child2DOB = value; }
        }

        public DateTime Child3DOB
        {
            get { return m_Child3DOB; }
            set { m_Child3DOB = value; }
        }

        public string Pets
        {
            get { return m_Pets; }
            set { m_Pets = value; }
        }

        public string AlmaMater
        {
            get { return m_AlmaMater; }
            set { m_AlmaMater = value; }
        }

        public string FavoriteSportsTeam
        {
            get { return m_FavoriteSportsTeam; }
            set { m_FavoriteSportsTeam = value; }
        }

        public string FavoriteDrink
        {
            get { return m_FavoriteDrink; }
            set { m_FavoriteDrink = value; }
        }

        public string AgentCategory
        {
            get { return m_AgentCategory; }
            set { m_AgentCategory = value; }
        }

        public string AgentCategoryUID
        {
            get { return m_AgentCategoryUID; }
            set { m_AgentCategoryUID = value; }
        }

        public string Experience
        {
            get { return m_Experience; }
            set { m_Experience = value; }
        }

        public string NumberofAgents
        {
            get { return m_NumberofAgents; }
            set { m_NumberofAgents = value; }
        }

        public string NumberofDeals
        {
            get { return m_NumberofDeals; }
            set { m_NumberofDeals = value; }
        }

        public string OtherProcessors
        {
            get { return m_OtherProcessors; }
            set { m_OtherProcessors = value; }
        }

        public string VerticalMarkets
        {
            get { return m_VerticalMarkets; }
            set { m_VerticalMarkets = value; }
        }

        //public string ContactTitle2
        //{
        //    get { return m_ContactTitle2; }
        //    set { m_ContactTitle2 = value; }
        //}

        //public string ContactFirstName2
        //{
        //    get { return m_ContactFirstName2; }
        //    set { m_ContactFirstName2 = value; }
        //}

        //public string ContactLastName2
        //{
        //    get { return m_ContactLastName2; }
        //    set { m_ContactLastName2 = value; }
        //}

        //public string ContactPhone2
        //{
        //    get { return m_ContactPhone2; }
        //    set { m_ContactPhone2 = value; }
        //}

        //public string ContactCell2
        //{
        //    get { return m_ContactCell2; }
        //    set { m_ContactCell2 = value; }
        //}

        //public string ContactEmail2
        //{
        //    get { return m_ContactEmail2; }
        //    set { m_ContactEmail2 = value; }
        //}

        public string NotificationEmails
        {
            get { return m_NotificationEmails; }
            set { m_NotificationEmails = value; }
        }

        public string TeamName { get; set; }

        public string Channel { get; set; }

        public int AgentGroupID { get; set; }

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

        public decimal ResidualPayoutThreshold { get; set; }

        public long AgentFMAID { get; set; }

        //public string AgentFMAName { get; set; }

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

        public int TerritoryManager
        {
            get { return m_TerritoryManager; }
            set { m_TerritoryManager = value; }
        }
        //PXP-15731:Code Changes:Start
        public bool IsOtherUser
        {
            get { return m_IsOtherUser; }
            set { m_IsOtherUser = value; }
        }
        public string RequestedByUser
        {
            get { return m_RequestedByUser; }
            set { m_RequestedByUser = value; }
        }
        public int PricingProgramID
        {
            get { return m_PricingProgramID; }
            set { m_PricingProgramID = value; }
        }
        public string OnboardingNote
        {
            get { return m_OnboardingNote; }
            set { m_OnboardingNote = value; }
        }
        //PXP-15731:Code Changes:End
        //PXP-16695:Code Chnages:Start
        public int ScheduleAFeeTypeID
        {
            get { return m_ScheduleAFeeTypeID ; }
            set { m_ScheduleAFeeTypeID = value; }
        }
        //PXP-16695:Code Chnages:End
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

        //DM-5250 ini
        private bool m_IsDMAllocation = false;
        public bool IsDMAllocation
        {
            get { return m_IsDMAllocation; }
            set { m_IsDMAllocation = value; }
        }
        //DM-5250 end

        private bool isInternalAllocation = false;
        public bool IsInternalAllocation
        {
            get { return isInternalAllocation; }
            set { isInternalAllocation = value; }
        }

        public string AssociationNumber
        {
            get {
                if (!string.IsNullOrEmpty(m_AssociationNumber) && m_AssociationNumber.Length < 6)
                {
                    int associationNumber;
                    if (int.TryParse(m_AssociationNumber, out associationNumber))
                    {
                        associationNumber  = Convert.ToInt32(m_AssociationNumber);
                        m_AssociationNumber = associationNumber.ToString("D6");
                    }                     
                }
                return m_AssociationNumber; 
            }
            set { m_AssociationNumber = value;  }
        }
        public string GetChangedValues()
        {
            if (this.AgentClone == null)
                return null;


            StringBuilder sb = new StringBuilder();
            sb.Append(this.LogIfDifferent<int>("SalesForceID", this.AgentClone.SalesForceID, this.SalesForceID));
            sb.Append(this.LogIfDifferent<MerchantBrand>("Brand", this.AgentClone.Brand, this.Brand));
            sb.Append(this.LogIfDifferent<string>("BusinessStructureUID", this.AgentClone.BusinessStructureUID, this.BusinessStructureUID));
            sb.Append(this.LogIfDifferent<bool>("EnableOnlineApp", this.AgentClone.EnableOnlineApp, this.EnableOnlineApp));
            sb.Append(this.LogIfDifferent<bool>("EnableFixedCharges", this.AgentClone.EnableFixedCharges, this.EnableFixedCharges));
            sb.Append(this.LogIfDifferent<bool>("HasChildren", this.AgentClone.HasChildren, this.HasChildren));
            sb.Append(this.LogIfDifferent<bool>("ETFWaived", this.AgentClone.ETFWaived, this.ETFWaived));
            sb.Append(this.LogIfDifferent<bool>("EnableOnlineAppReview", this.AgentClone.EnableOnlineAppReview, this.EnableOnlineAppReview));
            sb.Append(this.LogIfDifferent<string>("BankCurrency", this.AgentClone.BankCurrency, this.BankCurrency));
            sb.Append(this.LogIfDifferent<string>("AgentFullName", this.AgentClone.AgentFullName, this.AgentFullName));
            sb.Append(this.LogIfDifferent<string>("ParentAgentFullName", this.AgentClone.ParentAgentFullName, this.ParentAgentFullName));
            sb.Append(this.LogIfDifferent<string>("ParentUID", this.AgentClone.ParentUID, this.ParentUID));
            sb.Append(this.LogIfDifferent<string>("PrimaryContactUID", this.AgentClone.PrimaryContactUID, this.PrimaryContactUID));
            sb.Append(this.LogIfDifferent<string>("StatusUID", this.AgentClone.StatusUID, this.StatusUID));
            sb.Append(this.LogIfDifferent<string>("FormsCategoryUID", this.AgentClone.FormsCategoryUID, this.FormsCategoryUID));
            sb.Append(this.LogIfDifferent<int>("AgentOrder", this.AgentClone.AgentOrder, this.AgentOrder));
            sb.Append(this.LogIfDifferent<string>("MasterAgentUID", this.AgentClone.MasterAgentUID, this.MasterAgentUID));
            sb.Append(this.LogIfDifferent<string>("AgentTypeUID", this.AgentClone.AgentTypeUID, this.AgentTypeUID));
            sb.Append(this.LogIfDifferent<string>("AgentDBA", this.AgentClone.AgentDBA, this.AgentDBA));
            sb.Append(this.LogIfDifferent<string>("LastName", this.AgentClone.LastName, this.LastName));
            sb.Append(this.LogIfDifferent<string>("FirstName", this.AgentClone.FirstName, this.FirstName));
            sb.Append(this.LogIfDifferent<string>("LegalName", this.AgentClone.LegalName, this.LegalName));
            sb.Append(this.LogIfDifferent<DateTime>("DOB", this.AgentClone.DOB, this.DOB));
            sb.Append(this.LogIfDifferent<string>("AgentEdgeID", this.AgentClone.AgentEdgeID, this.AgentEdgeID));
            sb.Append(this.LogIfDifferent<string>("AddressLine1", this.AgentClone.AddressLine1, this.AddressLine1));
            sb.Append(this.LogIfDifferent<string>("AddressLine2", this.AgentClone.AddressLine2, this.AddressLine2));
            sb.Append(this.LogIfDifferent<string>("City", this.AgentClone.City, this.City));
            sb.Append(this.LogIfDifferent<string>("State", this.AgentClone.State, this.State));
            sb.Append(this.LogIfDifferent<string>("Country", this.AgentClone.Country, this.Country));
            sb.Append(this.LogIfDifferent<string>("ZipCode", this.AgentClone.ZipCode, this.ZipCode));
            sb.Append(this.LogIfDifferent<string>("Phone", this.AgentClone.Phone, this.Phone));
            sb.Append(this.LogIfDifferent<string>("CellPhone", this.AgentClone.CellPhone, this.CellPhone));
            sb.Append(this.LogIfDifferent<string>("Email", this.AgentClone.Email, this.Email));
            sb.Append(this.LogIfDifferent<string>("Fax", this.AgentClone.Fax, this.Fax));
            sb.Append(this.LogIfDifferent<string>("TaxID", this.AgentClone.TaxID, this.TaxID));
            sb.Append(this.LogIfDifferent<string>("SSNNumber", this.AgentClone.SSNNumber, this.SSNNumber));
            sb.Append(this.LogIfDifferent<string>("BankAccountNumber", this.AgentClone.BankAccountNumber, this.BankAccountNumber));
            sb.Append(this.LogIfDifferent<string>("BankABA", this.AgentClone.BankABA, this.BankABA));
            sb.Append(this.LogIfDifferent<string>("BankIBAN", this.AgentClone.BankIBAN, this.BankIBAN));
            sb.Append(this.LogIfDifferent<string>("BankCode", this.AgentClone.BankCode, this.BankCode));
            sb.Append(this.LogIfDifferent<string>("BankBranchCode", this.AgentClone.BankBranchCode, this.BankBranchCode));
            //sb.Append(this.LogIfDifferent<string>("BankTransitNumber", this.AgentClone.BankTransitNumber, this.BankTransitNumber));
            sb.Append(this.LogIfDifferent<string>("BankSwiftID", this.AgentClone.BankSwiftID, this.BankSwiftID));
            sb.Append(this.LogIfDifferent<string>("BankName", this.AgentClone.BankName, this.BankName));
            sb.Append(this.LogIfDifferent<string>("BankWireRecepientName", this.AgentClone.BankWireRecepientName, this.BankWireRecepientName));
            sb.Append(this.LogIfDifferent<string>("ContactTitle", this.AgentClone.ContactTitle, this.ContactTitle));
            sb.Append(this.LogIfDifferent<string>("ContactFirstName", this.AgentClone.ContactFirstName, this.ContactFirstName));
            sb.Append(this.LogIfDifferent<string>("ContactLastName", this.AgentClone.ContactLastName, this.ContactLastName));
            sb.Append(this.LogIfDifferent<string>("ContactPhone", this.AgentClone.ContactPhone, this.ContactPhone));
            sb.Append(this.LogIfDifferent<string>("ContactCell", this.AgentClone.ContactCell, this.ContactCell));
            sb.Append(this.LogIfDifferent<string>("ContactEmail", this.AgentClone.ContactEmail, this.ContactEmail));
            sb.Append(this.LogIfDifferent<string>("BillingFullName", this.AgentClone.BillingFullName, this.BillingFullName));
            sb.Append(this.LogIfDifferent<string>("ShippingFullName", this.AgentClone.ShippingFullName, this.ShippingFullName));
            sb.Append(this.LogIfDifferent<string>("BillingAddressLine1", this.AgentClone.BillingAddressLine1, this.BillingAddressLine1));
            sb.Append(this.LogIfDifferent<string>("BillingAddressLine2", this.AgentClone.BillingAddressLine2, this.BillingAddressLine2));
            sb.Append(this.LogIfDifferent<string>("BillingCity", this.AgentClone.BillingCity, this.BillingCity));
            sb.Append(this.LogIfDifferent<string>("BillingState", this.AgentClone.BillingState, this.BillingState));
            sb.Append(this.LogIfDifferent<string>("BillingCountry", this.AgentClone.BillingCountry, this.BillingCountry));
            sb.Append(this.LogIfDifferent<string>("BillingProvince", this.AgentClone.BillingProvince, this.BillingProvince));
            sb.Append(this.LogIfDifferent<string>("Province", this.AgentClone.Province, this.Province));
            sb.Append(this.LogIfDifferent<string>("BillingZipCode", this.AgentClone.BillingZipCode, this.BillingZipCode));
            sb.Append(this.LogIfDifferent<bool>("EmailCorrespondent", this.AgentClone.EmailCorrespondent, this.EmailCorrespondent));
            sb.Append(this.LogIfDifferent<bool>("SuppressPaperStatement", this.AgentClone.SuppressPaperStatement, this.SuppressPaperStatement));
            sb.Append(this.LogIfDifferent<bool>("DisplayRetrievalChargeBacksOnline", this.AgentClone.DisplayRetrievalChargeBacksOnline, this.DisplayRetrievalChargeBacksOnline));
            sb.Append(this.LogIfDifferent<bool>("BillingAddressAsAbove", this.AgentClone.BillingAddressAsAbove, this.BillingAddressAsAbove));
            sb.Append(this.LogIfDifferent<string>("Misc", this.AgentClone.Misc, this.Misc));
            sb.Append(this.LogIfDifferent<int>("ResidualReportVersion", this.AgentClone.ResidualReportVersion, this.ResidualReportVersion));
            sb.Append(this.LogIfDifferent<string>("CorporateTaxID", this.AgentClone.CorporateTaxID, this.CorporateTaxID));
            sb.Append(this.LogIfDifferent<string>("MerchantMemo", this.AgentClone.MerchantMemo, this.MerchantMemo));
            sb.Append(this.LogIfDifferent<string>("AgentMemo", this.AgentClone.AgentMemo, this.AgentMemo));
            sb.Append(this.LogIfDifferent<bool>("MeritusPays", this.AgentClone.MeritusPays, this.MeritusPays));
            sb.Append(this.LogIfDifferent<string>("PaymentMethod", this.AgentClone.PaymentMethod, this.PaymentMethod));
            sb.Append(this.LogIfDifferent<string>("BankAddressLine1", this.AgentClone.BankAddressLine1, this.BankAddressLine1));
            sb.Append(this.LogIfDifferent<string>("BankAddressLine2", this.AgentClone.BankAddressLine2, this.BankAddressLine2));
            sb.Append(this.LogIfDifferent<string>("BankCity", this.AgentClone.BankCity, this.BankCity));
            sb.Append(this.LogIfDifferent<string>("BankState", this.AgentClone.BankState, this.BankState));
            sb.Append(this.LogIfDifferent<string>("BankZipCode", this.AgentClone.BankZipCode, this.BankZipCode));
            sb.Append(this.LogIfDifferent<string>("BankCountry", this.AgentClone.BankCountry, this.BankCountry));
            sb.Append(this.LogIfDifferent<string>("BankProvince", this.AgentClone.BankProvince, this.BankProvince));
            sb.Append(this.LogIfDifferent<DateTime>("EffectiveDate", this.AgentClone.EffectiveDate, this.EffectiveDate));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_qual_disc_cost", this.AgentClone.Vmc_qual_disc_cost, this.Vmc_qual_disc_cost));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_qual_item_cost", this.AgentClone.Vmc_qual_item_cost, this.Vmc_qual_item_cost));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_qual_disc_retail", this.AgentClone.Vmc_qual_disc_retail, this.Vmc_qual_disc_retail));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_qual_item_retail", this.AgentClone.Vmc_qual_item_retail, this.Vmc_qual_item_retail));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_midqual_disc_cost", this.AgentClone.Vmc_midqual_disc_cost, this.Vmc_midqual_disc_cost));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_midqual_item_cost", this.AgentClone.Vmc_midqual_item_cost, this.Vmc_midqual_item_cost));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_midqual_disc_retail", this.AgentClone.Vmc_midqual_disc_retail, this.Vmc_midqual_disc_retail));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_midqual_item_retail", this.AgentClone.Vmc_midqual_item_retail, this.Vmc_midqual_item_retail));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_nonqual_disc_cost", this.AgentClone.Vmc_nonqual_disc_cost, this.Vmc_nonqual_disc_cost));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_nonqual_item_cost", this.AgentClone.Vmc_nonqual_item_cost, this.Vmc_nonqual_item_cost));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_nonqual_disc_retail", this.AgentClone.Vmc_nonqual_disc_retail, this.Vmc_nonqual_disc_retail));
            sb.Append(this.LogIfDifferent<decimal>("Vmc_nonqual_item_retail", this.AgentClone.Vmc_nonqual_item_retail, this.Vmc_nonqual_item_retail));
            sb.Append(this.LogIfDifferent<string>("UserUpdated", this.AgentClone.UserUpdated, this.UserUpdated));
            sb.Append(this.LogIfDifferent<DateTime>("DateUpdated", this.AgentClone.DateUpdated, this.DateUpdated));
            sb.Append(this.LogIfDifferent<string>("KeywordSearch", this.AgentClone.KeywordSearch, this.KeywordSearch));
            sb.Append(this.LogIfDifferent<bool>("ReportSuppressDetails", this.AgentClone.ReportSuppressDetails, this.ReportSuppressDetails));
            sb.Append(this.LogIfDifferent<string>("SpouseName", this.AgentClone.SpouseName, this.SpouseName));
            sb.Append(this.LogIfDifferent<DateTime>("Anniversary", this.AgentClone.Anniversary, this.Anniversary));
            sb.Append(this.LogIfDifferent<string>("Child1", this.AgentClone.Child1, this.Child1));
            sb.Append(this.LogIfDifferent<string>("Child2", this.AgentClone.Child2, this.Child2));
            sb.Append(this.LogIfDifferent<string>("Child3", this.AgentClone.Child3, this.Child3));
            sb.Append(this.LogIfDifferent<DateTime>("Child1DOB", this.AgentClone.Child1DOB, this.Child1DOB));
            sb.Append(this.LogIfDifferent<DateTime>("Child2DOB", this.AgentClone.Child2DOB, this.Child2DOB));
            sb.Append(this.LogIfDifferent<DateTime>("Child3DOB", this.AgentClone.Child3DOB, this.Child3DOB));
            sb.Append(this.LogIfDifferent<string>("Pets", this.AgentClone.Pets, this.Pets));
            sb.Append(this.LogIfDifferent<string>("AlmaMater", this.AgentClone.AlmaMater, this.AlmaMater));
            sb.Append(this.LogIfDifferent<string>("FavoriteSportsTeam", this.AgentClone.FavoriteSportsTeam, this.FavoriteSportsTeam));
            sb.Append(this.LogIfDifferent<string>("FavoriteDrink", this.AgentClone.FavoriteDrink, this.FavoriteDrink));
            sb.Append(this.LogIfDifferent<string>("AgentCategory", this.AgentClone.AgentCategory, this.AgentCategory));
            sb.Append(this.LogIfDifferent<string>("AgentCategoryUID", this.AgentClone.AgentCategoryUID, this.AgentCategoryUID));
            sb.Append(this.LogIfDifferent<string>("Experience", this.AgentClone.Experience, this.Experience));
            sb.Append(this.LogIfDifferent<string>("NumberofAgents", this.AgentClone.NumberofAgents, this.NumberofAgents));
            sb.Append(this.LogIfDifferent<string>("NumberofDeals", this.AgentClone.NumberofDeals, this.NumberofDeals));
            sb.Append(this.LogIfDifferent<string>("OtherProcessors", this.AgentClone.OtherProcessors, this.OtherProcessors));
            sb.Append(this.LogIfDifferent<string>("VerticalMarkets", this.AgentClone.VerticalMarkets, this.VerticalMarkets));
            sb.Append(this.LogIfDifferent<string>("NotificationEmails", this.AgentClone.NotificationEmails, this.NotificationEmails));
            sb.Append(this.LogIfDifferent<string>("TeamName ", this.AgentClone.TeamName, this.TeamName));
            sb.Append(this.LogIfDifferent<string>("Channel ", this.AgentClone.Channel, this.Channel));
            sb.Append(this.LogIfDifferent<int>("AgentGroupID ", this.AgentClone.AgentGroupID, this.AgentGroupID));
            sb.Append(this.LogIfDifferent<decimal>("ResidualPayoutThreshold", this.AgentClone.ResidualPayoutThreshold, this.ResidualPayoutThreshold));
            sb.Append(this.LogIfDifferent<long>("AgentFMAID", this.AgentClone.AgentFMAID, this.AgentFMAID));
            sb.Append(this.LogIfDifferent<CommonUtility.Util.Offices>("Office", this.AgentClone.Office, this.Office));
            sb.Append(this.LogIfDifferent<int>("LanguageID", this.AgentClone.LanguageID, this.LanguageID));
            sb.Append(this.LogIfDifferent<int>("LegalEntityID", this.AgentClone.LegalEntityID, this.LegalEntityID));

            sb.Append(this.LogIfDifferent<int>("TerritoryManager", this.AgentClone.TerritoryManager, this.TerritoryManager));
            // PaymentXP-11869 anuj
            sb.Append(this.LogIfDifferent<bool>("EnableAdditionalSpecialRequests", this.AgentClone.EnableAdditionalSpecialRequests, this.EnableAdditionalSpecialRequests));
            //PXP-15731:Code Changes:Start
            sb.Append(this.LogIfDifferent<bool>("IsOtherUser", this.AgentClone.IsOtherUser, this.IsOtherUser));
            sb.Append(this.LogIfDifferent<string>("RequestedBy", this.AgentClone.RequestedByUser, this.RequestedByUser));
            sb.Append(this.LogIfDifferent<int>("PricingProgramID", this.AgentClone.PricingProgramID, this.PricingProgramID));
            sb.Append(this.LogIfDifferent<string>("OnboardingNote", this.AgentClone.OnboardingNote, this.OnboardingNote));
            sb.Append(this.LogIfDifferent<int>("ScheduleAFeeTypeID", this.AgentClone.ScheduleAFeeTypeID, this.ScheduleAFeeTypeID));
            //PXP-15731:Code Changes:End
            //DM-5250 ini
            sb.Append(this.LogIfDifferent<bool>("IsDMAllocation", this.AgentClone.IsDMAllocation, this.IsDMAllocation));
            sb.Append(this.LogIfDifferent<bool>("IsInternalAllocation", this.AgentClone.IsInternalAllocation, this.IsInternalAllocation));
            //DM-5250 end
            return sb.ToString();
        }

        protected string LogIfDifferent<T>(string PropertyName, T CloneValue, T OriginalValue)
        {

            string mytype = typeof(T).ToString();

            switch (mytype)
            {
                case "System.Decimal":
                    return this.LogIfDifferent(PropertyName, string.Format("{0:F6}", CloneValue), string.Format("{0:F6}", OriginalValue));

                default:
                    return this.LogIfDifferent(PropertyName, CloneValue.ToString(), OriginalValue.ToString());
            }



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

    }
}
