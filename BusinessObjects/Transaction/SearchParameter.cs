using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class SearchParameter
    {
        string m_SearchBeginDate = string.Empty;
        string m_SearchEndDate = string.Empty;
        string m_TransID = string.Empty;
        string m_RecurID = string.Empty;
        string m_AccountNumber = string.Empty;
        string m_RoutingNumber = string.Empty;
        string m_ReturnReasonCode = string.Empty;
        string m_ReturnType = string.Empty;
        string m_AccountName = string.Empty;
        string m_StatusID = string.Empty;
        string m_ReferenceNumber = string.Empty;
        string m_Amount = string.Empty;
        string m_PaymentMethod = string.Empty;
        bool m_IsEnabled = false;
        bool m_Reviewed = false;

        string m_BusinessDBAName = string.Empty;
        string m_BusinessLegalName = string.Empty;
        string m_BusinessEmailAddress = string.Empty;
        string m_BusinessState = string.Empty;
        string m_StatusUID = string.Empty;
        string m_AgentUID = string.Empty;
        string m_BusinessPhone = string.Empty;
        string m_BusinessDBAPhone = string.Empty;
        string m_BusinessFax = string.Empty;
        string m_BusinessContact = string.Empty;
        string m_SettlePlatformMid = string.Empty;
        string m_MerchantID = string.Empty;
        string m_AchID = string.Empty;
        string m_BusinessZip = string.Empty;
        string m_BusinessAddress = string.Empty;
        string m_BusinessCity = string.Empty;
        string m_OwnerName = string.Empty;
        string m_SSN = string.Empty;
        string m_MerchantAppTypeUID = string.Empty;
        string m_AssignToUID = string.Empty;
        string m_ReportStatusGroup = string.Empty;
        string m_NextProcessDate = string.Empty;
        string m_CustomerID = string.Empty;
        string m_CustomerName = string.Empty;
        string m_Description = string.Empty;
        string m_JournalID = string.Empty;
        string m_RefCode = string.Empty;
        string m_DBAName = string.Empty;

        string m_AgentLastName = string.Empty;
        string m_AgentDBA = string.Empty;
        string m_AgentTaxID = string.Empty;
        string m_AgentFirstName = string.Empty;
        string m_AgentAgentID = string.Empty;
        string m_AgentPhone = string.Empty;
        string m_AgentContactFirstName = string.Empty;
        string m_ClerkID = string.Empty;
        string m_FollowUpStatusUID = string.Empty;
        string m_SourceID = string.Empty;
        string m_TicketID = string.Empty;

       
        string m_AgentFullName = string.Empty;
        string m_CategoryID = string.Empty;
        string m_DepartmentID = string.Empty;
        string m_TimeZone = string.Empty;
        string m_CallbackDate = string.Empty;
        string m_DateCreated = string.Empty;
        string m_UserCreated = string.Empty;
        string m_Priority = string.Empty;
        string m_Notes = string.Empty;
        string m_DateType = string.Empty;
        string m_AgentCategoryUID = string.Empty;
        string m_AgentTypeUID = string.Empty;
        string m_MerchantTag = string.Empty;
        string m_Subject = string.Empty;
        string m_Body = string.Empty;
        string m_To = string.Empty;
        string m_CC = string.Empty;
        string m_LeadsID = string.Empty;
        string m_MinPrice = string.Empty;
        string m_MaxPrice = string.Empty;
        string m_ItemID = string.Empty;
        string m_ItemName = string.Empty;
        string m_InvoiceID = string.Empty;
        string m_InvoiceType = string.Empty;

        private string m_NewsID = string.Empty;
        private string m_NewsDate = string.Empty;
        private string m_Active = string.Empty;
        private string m_HTMLContent = string.Empty;
        private string m_TransTypeList = string.Empty;

        string m_SettlePlatformUID = string.Empty;
        string m_AuthPlatformUID = string.Empty;
        string m_TID = string.Empty;
        string m_FirstTeam = string.Empty;
        string m_CustomInfo1 = string.Empty;
        string m_CustomInfo2 = string.Empty;
        string m_CustomInfo3 = string.Empty;
        string m_CustomInfo4 = string.Empty;
        string m_CustomInfo5 = string.Empty;
        string m_CustomInfo6 = string.Empty;
        string m_CustomInfo7 = string.Empty;
        string m_CustomInfo8 = string.Empty;
        string m_CustomInfo9 = string.Empty;
        string m_CustomInfo10 = string.Empty;
        string m_CustomInfo11 = string.Empty;
        string m_CustomInfo12 = string.Empty;
        string m_CustomInfo13 = string.Empty;
        string m_CustomInfo14 = string.Empty;
        string m_CustomInfo15 = string.Empty;
        string m_CustomInfo16 = string.Empty;
        string m_CustomInfo17 = string.Empty;
        string m_CustomInfo18 = string.Empty;
        string m_CustomInfo19 = string.Empty;
        string m_CustomInfo20 = string.Empty;

        string m_ddlEnabled = string.Empty;

        string m_ObjectName = string.Empty;
        string m_Change = string.Empty;
        string m_ID = string.Empty;
        string m_UID = string.Empty;
        string m_AgentID = string.Empty;
        string m_UserID = string.Empty;

        string m_SearchBy = string.Empty;
        string m_CaseNumber = string.Empty;
        string m_ChargebackType = string.Empty;
        string m_AmountOperator = string.Empty;
        string m_AuthCode = string.Empty;
        string m_Last4CC = string.Empty;
        string m_CardType = string.Empty;
        string m_CaseStatus = string.Empty;
        string m_FromDate = string.Empty;
        string m_EndDate = string.Empty;
        string m_LogID = string.Empty;

        bool m_ShowChargebacks = false;
        bool m_ShowRetrievals = false;
        bool m_ShowVoidTrans = true;

        private long m_AutoReviewID = 0;
        private string m_ddlOutcome = string.Empty;

        string m_MerchantBrandID = string.Empty;
        string m_FMAID = string.Empty;
        string m_SourceDescription = string.Empty;
        int m_LeadOriginID = 0;

        string m_IssuesNotes = string.Empty;

        //PXP-7674 abarua
        string m_CRMID = string.Empty;
        string m_CRMName = string.Empty;
        string m_VendorID = string.Empty;
        string m_CRMType = string.Empty;

        public string CRMID
        {
            get { return m_CRMID; }
            set { m_CRMID = value; }
        }
        public string CRMName
        {
            get { return m_CRMName; }
            set { m_CRMName = value; }
        }
        public string VendorID
        {
            get { return m_VendorID; }
            set { m_VendorID = value; }
        }
        public string CRMType
        {
            get { return m_CRMType; }
            set { m_CRMType = value; }
        }

        public string SourceDescription
        {
            get { return m_SourceDescription; }
            set { m_SourceDescription = value; }
        }

        public int LeadOriginID
        {
            get { return m_LeadOriginID; }
            set { m_LeadOriginID = value; }
        }

        public string IssuesNotes
        {
            get { return m_IssuesNotes; }
            set { m_IssuesNotes = value; }
        }

        public string FMAID
        {
            get { return m_FMAID; }
            set { m_FMAID = value; }
        }

        public string MerchantBrandID
        {
            get { return m_MerchantBrandID; }
            set { m_MerchantBrandID = value; }
        }

        public string ddlOutcome
        {
            get { return m_ddlOutcome; }
            set { m_ddlOutcome = value; }
        }

        public bool ShowVoidTrans 
        {
            get { return m_ShowVoidTrans; }
            set { m_ShowVoidTrans = value; }
        }

        public bool ShowChargebacks
        {
            get { return m_ShowChargebacks; }
            set { m_ShowChargebacks = value; }
        }

        public bool ShowRetrievals
        {
            get { return m_ShowRetrievals; }
            set { m_ShowRetrievals = value; }
        }

        public string FromDate
        {
            get { return m_FromDate; }
            set { m_FromDate = value; }
        }

        public string EndDate
        {
            get { return m_EndDate; }
            set { m_EndDate = value; }
        }

        public string LogID
        {
            get { return m_LogID; }
            set { m_LogID = value; }
        }

        public string SearchBy
        {
            get { return m_SearchBy; }
            set { m_SearchBy = value; }
        }

        public string CaseNumber
        {
            get { return m_CaseNumber; }
            set { m_CaseNumber = value; }
        }

        public string ChargebackType
        {
            get { return m_ChargebackType; }
            set { m_ChargebackType = value; }
        }

        public string AmountOperator
        {
            get { return m_AmountOperator; }
            set { m_AmountOperator = value; }
        }

        public string AuthCode
        {
            get { return m_AuthCode; }
            set { m_AuthCode = value; }
        }

        public string Last4CC
        {
            get { return m_Last4CC; }
            set { m_Last4CC = value; }
        }

        public string CardType
        {
            get { return m_CardType; }
            set { m_CardType = value; }
        }

        public string CaseStatus
        {
            get { return m_CaseStatus; }
            set { m_CaseStatus = value; }
        }

        public string AgentID
        {
            set { m_AgentID = value; }
            get { return m_AgentID; }
        }

        public string TransTypeList
        {
            get { return m_TransTypeList; }
            set { m_TransTypeList = value; }
        }

        public string HTMLContent
        {
            get { return m_HTMLContent; }
            set { m_HTMLContent = value; }
        }

        public string Active
        {
            get { return m_Active; }
            set { m_Active = value; }
        }


        public string NewsID
        {
            get { return m_NewsID; }
            set { m_NewsID = value; }
        }

        public string NewsDate
        {
            get { return m_NewsDate; }
            set { m_NewsDate = value; }
        }

        // For Meritus Alerts
        private string m_AlertID = string.Empty;
        private string m_URL = string.Empty;
        private string m_DisabledDate = string.Empty;
        private string m_PortalUID = string.Empty;
        private string m_AlertDate = string.Empty;
        private bool m_DisplaySplashScreen = false;

        public string AlertID
        {
            get { return m_AlertID; }
            set { m_AlertID = value; }
        }

        public string URL
        {
            get { return m_URL; }
            set { m_URL = value; }
        }

        public string DisabledDate
        {
            get { return m_DisabledDate; }
            set { m_DisabledDate = value; }
        }

        public string PortalUID
        {
            get { return m_PortalUID; }
            set { m_PortalUID = value; }
        }

        public string AlertDate
        {
            get { return m_AlertDate; }
            set { m_AlertDate = value; }
        }

        public bool DisplaySplashScreen
        {
            get { return m_DisplaySplashScreen; }
            set { m_DisplaySplashScreen = value; }
        }

        public string Body
        {
            get { return m_Body; }
            set { m_Body = value; }
        }

        public string To
        {
            get { return m_To; }
            set { m_To = value; }
        }

        public string CC
        {
            get { return m_CC; }
            set { m_CC = value; }
        }

        public string Subject
        {
            get { return m_Subject; }
            set { m_Subject = value; }
        }

        public string DateType
        {
            get { return m_DateType; }
            set { m_DateType = value; }
        }

        public string Notes
        {
            get { return m_Notes; }
            set { m_Notes = value; }
        }

        public string Priority
        {
            get { return m_Priority; }
            set { m_Priority = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public string DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public string CallbackDate
        {
            get { return m_CallbackDate; }
            set { m_CallbackDate = value; }
        }

        public string TimeZone
        {
            get { return m_TimeZone; }
            set { m_TimeZone = value; }
        }

        public string SearchBeginDate
        {
            get { return m_SearchBeginDate; }
            set { m_SearchBeginDate = value; }
        }

        public string SearchEndDate
        {
            get { return m_SearchEndDate; }
            set { m_SearchEndDate = value; }
        }

        public string TransID
        {
            get { return m_TransID; }
            set { m_TransID = value; }
        }

        public string RecurID
        {
            get { return m_RecurID; }
            set { m_RecurID = value; }
        }

        public string AccountNumber
        {
            get { return m_AccountNumber; }
            set { m_AccountNumber = value; }
        }

        public string RoutingNumber
        {
            get { return m_RoutingNumber; }
            set { m_RoutingNumber = value; }
        }

        public string ReturnReasonCode
        {
            get { return m_ReturnReasonCode; }
            set { m_ReturnReasonCode = value; }
        }

        public string ReturnType
        {
            get { return m_ReturnType; }
            set { m_ReturnType = value; }
        }

        public string AccountName
        {
            get { return m_AccountName; }
            set { m_AccountName = value; }
        }

        public string StatusID
        {
            get { return m_StatusID; }
            set { m_StatusID = value; }
        }

        public string ReferenceNumber
        {
            get { return m_ReferenceNumber; }
            set { m_ReferenceNumber = value; }
        }

        public string Amount
        {
            get { return m_Amount; }
            set { m_Amount = value; }
        }

        public string PaymentMethod
        {
            get { return m_PaymentMethod; }
            set { m_PaymentMethod = value; }
        }

        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }

        public bool Reviewed
        {
            get { return m_Reviewed; }
            set { m_Reviewed = value; }
        }

        public string DBAName
        {
            get { return m_DBAName; }
            set { m_DBAName = value; }
        }

        public string BusinessDBAName
        {
            get { return m_BusinessDBAName; }
            set { m_BusinessDBAName = value; }
        }

        public string BusinessLegalName
        {
            get { return m_BusinessLegalName; }
            set { m_BusinessLegalName = value; }
        }

        public string BusinessEmailAddress
        {
            get { return m_BusinessEmailAddress; }
            set { m_BusinessEmailAddress = value; }
        }

        public string BusinessState
        {
            get { return m_BusinessState; }
            set { m_BusinessState = value; }
        }

        public string StatusUID
        {
            get { return m_StatusUID; }
            set { m_StatusUID = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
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

        public string BusinessFax
        {
            get { return m_BusinessFax; }
            set { m_BusinessFax = value; }
        }

        public string BusinessContact
        {
            get { return m_BusinessContact; }
            set { m_BusinessContact = value; }
        }

        public string SettlePlatformMid
        {
            get { return m_SettlePlatformMid; }
            set { m_SettlePlatformMid = value; }
        }

        public string MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }

        public string AchID
        {
            get { return m_AchID; }
            set { m_AchID = value; }
        }

        public string BusinessZip
        {
            get { return m_BusinessZip; }
            set { m_BusinessZip = value; }
        }

        public string BusinessAddress
        {
            get { return m_BusinessAddress; }
            set { m_BusinessAddress = value; }
        }

        public string BusinessCity
        {
            get { return m_BusinessCity; }
            set { m_BusinessCity = value; }
        }

        public string OwnerName
        {
            get { return m_OwnerName; }
            set { m_OwnerName = value; }
        }

        public string SSN
        {
            get { return m_SSN; }
            set { m_SSN = value; }
        }

        public string MerchantAppTypeUID
        {
            get { return m_MerchantAppTypeUID; }
            set { m_MerchantAppTypeUID = value; }
        }

        public string AssignToUID
        {
            get { return m_AssignToUID; }
            set { m_AssignToUID = value; }
        }

        public string ReportStatusGroup
        {
            get { return m_ReportStatusGroup; }
            set { m_ReportStatusGroup = value; }
        }

        public string NextProcessDate
        {
            get { return m_NextProcessDate; }
            set { m_NextProcessDate = value; }
        }

        public string CustomerID
        {
            get { return m_CustomerID; }
            set { m_CustomerID = value; }
        }

        public string CustomerName
        {
            get { return m_CustomerName; }
            set { m_CustomerName = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public string JournalID
        {
            get { return m_JournalID; }
            set { m_JournalID = value; }
        }

        public string RefCode
        {
            get { return m_RefCode; }
            set { m_RefCode = value; }
        }

        public string AgentLastName
        {
            get { return m_AgentLastName; }
            set { m_AgentLastName = value; }
        }

        public string AgentDBA
        {
            get { return m_AgentDBA; }
            set { m_AgentDBA = value; }
        }

        public string AgentTaxID
        {
            get { return m_AgentTaxID; }
            set { m_AgentTaxID = value; }
        }

        public string AgentFirstName
        {
            get { return m_AgentFirstName; }
            set { m_AgentFirstName = value; }
        }

        public string AgentAgentID
        {
            get { return m_AgentAgentID; }
            set { m_AgentAgentID = value; }
        }

        public string AgentPhone
        {
            get { return m_AgentPhone; }
            set { m_AgentPhone = value; }
        }

        public string AgentContactFirstName
        {
            get { return m_AgentContactFirstName; }
            set { m_AgentContactFirstName = value; }
        }

        public string ClerkID
        {
            get { return m_ClerkID; }
            set { m_ClerkID = value; }
        }

        public string FollowUpStatusUID
        {
            get { return m_FollowUpStatusUID; }
            set { m_FollowUpStatusUID = value; }
        }

        public string SourceID
        {
            get { return m_SourceID; }
            set { m_SourceID = value; }
        }

        public string AgentFullName
        {
            get { return m_AgentFullName; }
            set { m_AgentFullName = value; }
        }

        public string TicketID
        {
            get { return m_TicketID; }
            set { m_TicketID = value; }
        }

        public string CategoryID
        {
            get { return m_CategoryID; }
            set { m_CategoryID = value; }
        }

        public string DepartmentID
        {
            get { return m_DepartmentID; }
            set { m_DepartmentID = value; }
        }

        public string AgentCategoryUID
        {
            get { return m_AgentCategoryUID; }
            set { m_AgentCategoryUID = value; }
        }

        public string AgentTypeUID
        {
            get { return m_AgentTypeUID; }
            set { m_AgentTypeUID = value; }
        }

        public string MerchantTag
        {
            get { return m_MerchantTag; }
            set { m_MerchantTag = value; }
        }

        public string LeadID
        {
            get { return m_LeadsID; }
            set { m_LeadsID = value; }
        }

        public string MinPrice
        {
            get { return m_MinPrice; }
            set { m_MinPrice = value; }
        }

        public string MaxPrice
        {
            get { return m_MaxPrice; }
            set { m_MaxPrice = value; }
        }

        public string ItemID
        {
            get { return m_ItemID; }
            set { m_ItemID = value; }
        }

        public string ItemName
        {
            get { return m_ItemName; }
            set { m_ItemName = value; }
        }

        public string InvoiceType
        {
            get { return m_InvoiceType; }
            set { m_InvoiceType = value; }
        }

        public string InvoiceID
        {
            get { return m_InvoiceID; }
            set { m_InvoiceID = value; }
        }

        public string SettlePlatformUID
        {
            get { return m_SettlePlatformUID; }
            set { m_SettlePlatformUID = value; }
        }
        public string AuthPlatformUID
        {
            get { return m_AuthPlatformUID; }
            set { m_AuthPlatformUID = value; }
        }
        public string TID
        {
            get { return m_TID; }
            set { m_TID = value; }
        }
        public string FirstTeam
        {
            get { return m_FirstTeam; }
            set { m_FirstTeam = value; }
        }

        public string CustomInfo1 { get { return m_CustomInfo1; } set { m_CustomInfo1 = value; } }
        public string CustomInfo2 { get { return m_CustomInfo2; } set { m_CustomInfo2 = value; } }
        public string CustomInfo3 { get { return m_CustomInfo3; } set { m_CustomInfo3 = value; } }
        public string CustomInfo4 { get { return m_CustomInfo4; } set { m_CustomInfo4 = value; } }
        public string CustomInfo5 { get { return m_CustomInfo5; } set { m_CustomInfo5 = value; } }
        public string CustomInfo6 { get { return m_CustomInfo6; } set { m_CustomInfo6 = value; } }
        public string CustomInfo7 { get { return m_CustomInfo7; } set { m_CustomInfo7 = value; } }
        public string CustomInfo8 { get { return m_CustomInfo8; } set { m_CustomInfo8 = value; } }
        public string CustomInfo9 { get { return m_CustomInfo9; } set { m_CustomInfo9 = value; } }
        public string CustomInfo10 { get { return m_CustomInfo10; } set { m_CustomInfo10 = value; } }
        public string CustomInfo11 { get { return m_CustomInfo11; } set { m_CustomInfo11 = value; } }
        public string CustomInfo12 { get { return m_CustomInfo12; } set { m_CustomInfo12 = value; } }
        public string CustomInfo13 { get { return m_CustomInfo13; } set { m_CustomInfo13 = value; } }
        public string CustomInfo14 { get { return m_CustomInfo14; } set { m_CustomInfo14 = value; } }
        public string CustomInfo15 { get { return m_CustomInfo15; } set { m_CustomInfo15 = value; } }
        public string CustomInfo16 { get { return m_CustomInfo16; } set { m_CustomInfo16 = value; } }
        public string CustomInfo17 { get { return m_CustomInfo17; } set { m_CustomInfo17 = value; } }
        public string CustomInfo18 { get { return m_CustomInfo18; } set { m_CustomInfo18 = value; } }
        public string CustomInfo19 { get { return m_CustomInfo19; } set { m_CustomInfo19 = value; } }
        public string CustomInfo20 { get { return m_CustomInfo20; } set { m_CustomInfo20 = value; } }

        public string ddlEnabled
        {
            get { return m_ddlEnabled; }
            set { m_ddlEnabled = value; }
        }


        public string ObjectName
        {
            get { return m_ObjectName; }
            set { m_ObjectName = value; }
        }

        public string UserID
        {
            get { return m_UserID; }
            set { m_UserID = value; }
        }

        public string ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public string Change
        {
            get { return m_Change; }
            set { m_Change = value; }
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public long AutoReviewID
        {
            get { return m_AutoReviewID; }
            set { m_AutoReviewID = value; }
        }

        private string m_DateRange;

        public string DateRange
        {
            get { return m_DateRange; }
            set { m_DateRange = value; }
        }

        private string m_Source;

        public string Source
        {
            get { return m_Source; }
            set { m_Source = value; }
        }

        public string StatusUIDList { get; set; }

        //PXP-17275 - Zeus - Add Tab & Page in Zeus for Quality-- AgentAllocation
        public int AgentAlloc_AgentKeyID { get; set; }
        public int AgentAlloc_AgentID { get; set; }
        public string AgentAlloc_AgentDBADisplayName { get; set; }
        public string AgentAlloc_RepType { get; set; }
        public int AgentAlloc_Allocation { get; set; }
        public DateTime AgentAlloc_DateCreated { get; set; }
        public string AgentAlloc_UserCreated { get; set; }
        public DateTime AgentAlloc_DateUpdated { get; set; }
        public string AgentAlloc_UserUpdated { get; set; }
        public int AgentAlloc_SortOrder { get; set; }
        public int AgentAlloc_AllocationBBVA { get; set; }
        public string AgentAlloc_SourceName { get; set; }
        public decimal AgentAlloc_ReservePercentage { get; set; }

    }
}


