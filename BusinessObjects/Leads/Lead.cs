using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    [Serializable]
    public class Lead
    {
        #region Private Members

        int m_LeadID;
        string m_LeadUID = string.Empty;
        string m_AgentUID = string.Empty;
        int m_AgentID;
        string m_CallResultID = string.Empty;
        string m_FollowupStatusID = string.Empty;
        string m_AgentDBA = string.Empty;
        string m_AgentFullName = string.Empty;
        string m_DBAName = string.Empty;
        string m_ContactName = string.Empty;
        string m_ContactTitle = string.Empty;
        string m_PhoneNumber = string.Empty;
        string m_FaxNumber = string.Empty;
        string m_Email = string.Empty;
        string m_Address1 = string.Empty;
        string m_Address2 = string.Empty;
        string m_City = string.Empty;
        string m_State = string.Empty;
        string m_ZipCode = string.Empty;
        string m_Country = string.Empty;
        string m_StatusID = string.Empty;
        string m_Status = string.Empty;
        string m_SourceID = string.Empty;
        string m_Source = string.Empty;
        string m_BusinessType = string.Empty;
        string m_KeywordSearch = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_TimeZone = string.Empty;
        string m_Product = string.Empty;
        string m_ContactLastName = string.Empty;
        string m_CurrentProcessor = string.Empty;
        string m_InitialContact = string.Empty;
        string m_LastContact = string.Empty;
        string m_NextSteps = string.Empty;
        string m_DealStage = string.Empty;
        string m_OtherVendors = string.Empty;
        string m_CellNumber = string.Empty;
        string m_Url = string.Empty;
        string m_Referral = string.Empty;
        string m_SourceDescription = string.Empty;
        string m_LeadTypeUID = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;

        decimal m_ChargebackRatio = 0;
        decimal m_ProcessingVolume = 0;
        decimal m_BaseRate = 0;
        decimal m_ExpectedNetRevenue = 0;
        decimal m_MonthlyProfit = 0;
        decimal m_OtherProvidersProfit = 0;

        DateTime m_DateCreated;
        DateTime m_FollowUpDate;
        DateTime m_DateUpdated;
        DateTime m_InitialDate;
        DateTime m_ClosedDate;
        DateTime m_DateAssigned;

        Agent m_LeadAgent = null;

        IList<LeadNotes> m_LeadNotes = null;
        IList<Appointment> m_LeadAppointments = null;
        IList<LeadServices> m_LeadServices = null;

        int m_OriginID = 0;
        int m_ClosureCode = 0;
        //int m_ZID = 0;

        #endregion

        public string Referral
        {
            get { return m_Referral; }
            set { m_Referral = value; }
        }

        public string Url
        {
            get { return m_Url; }
            set { m_Url = value; }
        }

        public string CellNumber
        {
            get { return m_CellNumber; }
            set { m_CellNumber = value; }
        }

        public string LeadUID
        {
            get { return m_LeadUID; }
            set { m_LeadUID = value; }
        }

        public int LeadID
        {
            get { return m_LeadID; }
            set { m_LeadID = value; }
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
            set { m_AgentDBA = value; }
        }

        public string AgentFullName
        {
            get { return m_AgentFullName; }
            set { m_AgentFullName = value; }
        }

        public string DBAName
        {
            get { return m_DBAName; }
            set { m_DBAName = value; }
        }

        public string ContactName
        {
            get { return m_ContactName; }
            set { m_ContactName = value; }
        }

        public string ContactTitle
        {
            get { return m_ContactTitle; }
            set { m_ContactTitle = value; }
        }

        public string PhoneNumber
        {
            get { return m_PhoneNumber; }
            set { m_PhoneNumber = value; }
        }

        public string FaxNumber
        {
            get { return m_FaxNumber; }
            set { m_FaxNumber = value; }
        }

        public string Email
        {
            get { return m_Email; }
            set { m_Email = value; }
        }

        public string Address1
        {
            get { return m_Address1; }
            set { m_Address1 = value; }
        }

        public string Address2
        {
            get { return m_Address2; }
            set { m_Address2 = value; }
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

        public string ZipCode
        {
            get { return m_ZipCode; }
            set { m_ZipCode = value; }
        }

        public string Country
        {
            get { return m_Country; }
            set { m_Country = value; }
        }

        public string StatusID
        {
            get { return m_StatusID; }
            set { m_StatusID = value; }
        }

        public string Status
        {
            get { return m_Status; }
            set { m_Status = value; }
        }

        public string SourceID
        {
            get { return m_SourceID; }
            set { m_SourceID = value; }
        }

        public string Source
        {
            get { return m_Source; }
            set { m_Source = value; }
        }

        public string CallResultID
        {
            get { return m_CallResultID; }
            set { m_CallResultID = value; }
        }

        public string FollowupStatusID
        {
            get { return m_FollowupStatusID; }
            set { m_FollowupStatusID = value; }
        }

        public string BusinessType
        {
            get { return m_BusinessType; }
            set { m_BusinessType = value; }
        }

        public string TimeZone
        {
            get { return m_TimeZone; }
            set { m_TimeZone = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateAssigned
        {
            get { return m_DateAssigned; }
            set { m_DateAssigned = value; }
        }

        public DateTime FollowUpDate
        {
            get { return m_FollowUpDate; }
            set { m_FollowUpDate = value; }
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

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public Agent LeadAgent
        {
            get { return m_LeadAgent; }
            set { m_LeadAgent = value; }
        }

        public IList<LeadNotes> LeadNotes
        {
            get { return m_LeadNotes; }
            set { m_LeadNotes = value; }
        }

        public IList<Appointment> LeadAppointments
        {
            get { return m_LeadAppointments; }
            set { m_LeadAppointments = value; }
        }

        public IList<LeadServices> LeadServices
        {
            get { return m_LeadServices; }
            set { m_LeadServices = value; }
        }

        public string Product
        {
            get { return m_Product; }
            set { m_Product = value; }
        }

        public string ContactLastName
        {
            get { return m_ContactLastName; }
            set { m_ContactLastName = value; }
        }

        public string CurrentProcessor
        {
            get { return m_CurrentProcessor; }
            set { m_CurrentProcessor = value; }
        }

        public decimal ChargebackRatio
        {
            get { return m_ChargebackRatio; }
            set { m_ChargebackRatio = value; }
        }

        public decimal BaseRate
        {
            get { return m_BaseRate; }
            set { m_BaseRate = value; }
        }

        public decimal ProcessingVolume
        {
            get { return m_ProcessingVolume; }
            set { m_ProcessingVolume = value; }
        }

        public decimal ExpectedNetRevenue
        {
            get { return m_ExpectedNetRevenue; }
            set { m_ExpectedNetRevenue = value; }
        }

        public decimal MonthlyProfit
        {
            get { return m_MonthlyProfit; }
            set { m_MonthlyProfit = value; }
        }

        public string InitialContact
        {
            get { return m_InitialContact; }
            set { m_InitialContact = value; }
        }

        public string LastContact
        {
            get { return m_LastContact; }
            set { m_LastContact = value; }
        }

        public string NextSteps
        {
            get { return m_NextSteps; }
            set { m_NextSteps = value; }
        }

        public string DealStage
        {
            get { return m_DealStage; }
            set { m_DealStage = value; }
        }

        public string OtherVendors
        {
            get { return m_OtherVendors; }
            set { m_OtherVendors = value; }
        }

        public DateTime InitialDate
        {
            get { return m_InitialDate; }
            set { m_InitialDate = value; }
        }

        public DateTime ClosedDate
        {
            get { return m_ClosedDate; }
            set { m_ClosedDate = value; }
        }

        public string SourceDescription
        {
            get { return m_SourceDescription; }
            set { m_SourceDescription = value; }
        }

        public string LeadTypeUID
        {
            get { return m_LeadTypeUID; }
            set { m_LeadTypeUID = value; }
        }

        private string m_ReferenceNumber;

        public string ReferenceNumber
        {
            get { return m_ReferenceNumber; }
            set { m_ReferenceNumber = value; }
        }

        List<Contact> m_ContactList;

        public List<Contact> ContactList
        {
            get { return m_ContactList; }
            set { m_ContactList = value; }
        }

        public decimal OtherProvidersProfit
        {
            get { return m_OtherProvidersProfit; }
            set { m_OtherProvidersProfit = value; }
        }

        private int m_CountofZIDs;

        public int CountofZIDs
        {
            set { m_CountofZIDs = value; }
            get { return m_CountofZIDs; }
        }

        private int m_AssignedUserID;

        public int AssignedUserID
        {
            set { m_AssignedUserID = value; }
            get { return m_AssignedUserID; }
        }

        private int m_CountofDocs;

        public int CountofDocs
        {
            get { return m_CountofDocs; }
            set { m_CountofDocs = value; }
        }

        public int OriginID
        {
            get { return m_OriginID; }
            set { m_OriginID = value; }
        }

        /// <summary>
        /// ie: USD, GBP, etc...
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// free form text to identify "who" submitted this lead.
        /// </summary>
        public string SubmittedBy { get; set; }

        public int ClosureCode
        {
            get { return m_ClosureCode; }
            set { m_ClosureCode = value; }
        }
    }
}
