using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    public enum eTicketType : int
    {
        Ticket = 0,
        Alert = 1,
        Task = 2
    }

    public class Ticket : ICloneable
    {

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Ticket Clone()
        {
            return (Ticket)this.MemberwiseClone();
        }

        public Ticket TicketClone = null;

        public void CloneTicket()
        {
            this.TicketClone = (Ticket)this.MemberwiseClone();
        }

        // NOTE: dont use this. this will convert to ascii, you dont want that.
        //public enum eTicketSource 
        //{
        //    Merchant = 'm',
        //    Internal = 'i',
        //    Bank = 'b',
        //    Agent = 'a'
        //}

        public const string TICKET_PENDING = "DFF04FF8-3C47-45E1-B0BB-30C22C7CAF17";
        public const string TICKET_CLOSE = "F6433994-587E-46B1-9FE6-4FD85E6A7520";
        public const string TICKET_ASSIGNED = "0AEE2CAB-CEC4-476B-9598-918DBABD43CF";
        public const string TICKET_OPEN = "CDCD0A20-6603-4B07-94DC-F65D01290F6B";


        // class attributes

        string m_TicketUID = string.Empty;
        string m_TicketID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_BusinessDBAName = string.Empty;
        string m_AgentFullName = string.Empty;
        string m_AgentDBA = string.Empty;
        string m_CategoryID = string.Empty;
        string m_AgentUID = string.Empty;       
        string m_DepartmentID = string.Empty;
        string m_StatusID = string.Empty;
        string m_Status = string.Empty;
        string m_UserID = string.Empty;
        string m_BusinessContact = string.Empty;
        string m_Problem = string.Empty;
        string m_Solution = string.Empty;
        string m_BusinessPhone = string.Empty;
        string m_BusinessFax = string.Empty;
        string m_BusinessEmailAddress = string.Empty;
        string m_UserCreated = string.Empty;        
        string m_UserCreatedUserUID = string.Empty;
        bool m_IsManagerApproved = false;
        string m_PrivateLabelUID = string.Empty;
        string m_UserModified = string.Empty;
        //string m_Email = string.Empty;
        //string m_ManagerEmail = string.Empty;
        //string m_DepartmentManager = string.Empty;
        string m_TimeZone = string.Empty;
        string m_Priority = string.Empty;

        string m_TicketSource = string.Empty;
        string m_IsLastNoteInternal = string.Empty;
        string m_StatusUIDList = string.Empty;

        bool m_IsFeedBackRequired = false;
        bool m_IsAgentEmailReq = false;
        bool m_IsAgentActionReq = false;

        string m_AgentSubmittedBy = string.Empty;
        string m_Category = string.Empty;
        string m_Department = string.Empty;
        string m_AgentEmail = string.Empty;
        string m_ManangerEmail = string.Empty;
        string m_ReplyToEmail = string.Empty;

        DateTime m_CallbackDate;
        DateTime m_ResolutionDate;
        DateTime m_DateCreated;
        DateTime m_DateModified;
        DateTime m_DueDate;

        DateTime m_ResolutionDateUTC;
        DateTime m_DateCreatedUTC;
        DateTime m_DateModifiedUTC;
        DateTime m_DueDateUTC;

        string m_ScavengerEmailFrom;
        string m_ScavengerEmailTo;

        IList<TicketNotes> m_TicketNotes = null;
        IList<GenericListItem> m_StatusHistory = null;
        List<TicketStatusHistory> m_StatusHistory2 = null;

        string m_MerchantID = string.Empty;
        string m_Bank = string.Empty;
        string m_ZID = string.Empty;
        string m_AgentID = string.Empty;
        string m_Tags = string.Empty;

        int m_TimeSpent;
        int m_Origin = 0;
        int m_InquiryCode;
        int m_RepeatCallIndicator = 0;

        string m_ParentID = string.Empty;
        bool m_AttentionReq = false;

        string m_OriginDept = string.Empty;
        string m_EmailOutToEmail = string.Empty;
        string m_EmailOutCCEmail = string.Empty;
        string m_EmailOutFromEmail = string.Empty;

        bool m_IsMLETicket = false;
        string m_MLEName = string.Empty;
        string m_MLEAcqBankUID = string.Empty;
        //Niranjan : PXP-6929
        string m_UserName = string.Empty;


        public string AgentTypeUID
        {
            get;
            set;
        }

        //class properties

        //public string Email
        //{
        //    get { return m_Email; }
        //    set { m_Email = value; }
        //}

        //public string ManagerEmail
        //{
        //    get { return m_ManagerEmail; }
        //    set { m_ManagerEmail = value; }
        //}

        private string m_ChangeReason = string.Empty;
        public string ChangeReason
        {
            get { return m_ChangeReason; }
            set { m_ChangeReason = value; }
        }

        public string OriginDept
        {
            get { return m_OriginDept; }
            set { m_OriginDept = value; }
        }

        public int InquiryCode
        {
            get { return m_InquiryCode; }
            set { m_InquiryCode = value; }
        }

        public int RepeatCallIndicator
        {
            get { return m_RepeatCallIndicator; }
            set { m_RepeatCallIndicator = value; }

        }

        public bool AttentionReq
        {
            get { return m_AttentionReq; }
            set { m_AttentionReq = value; }
        }

        public string ParentID
        {
            get { return m_ParentID; }
            set { m_ParentID = value; }
        }

        public string PrivateLabelUID
        {
            get { return m_PrivateLabelUID; }
            set { m_PrivateLabelUID = value; }
        }

        public string UserCreatedUserUID
        {
            get { return m_UserCreatedUserUID; }
            set { m_UserCreatedUserUID = value; }
        }

        public string AgentSubmittedBy
        {
            get { return m_AgentSubmittedBy; }
            set { m_AgentSubmittedBy = value; }
        }

        public bool IsFeedBackRequired
        {
            get { return m_IsFeedBackRequired; }
            set { m_IsFeedBackRequired = value; }
        }

        public string ManagerEmail
        {
            get { return m_ManangerEmail; }
            set { m_ManangerEmail = value; }
        }

        public string AgentEmail
        {
            get { return m_AgentEmail; }
            set { m_AgentEmail = value; }
        }

        public string Category
        {
            get { return m_Category; }
            set { m_Category = value; }
        }

        public string Department
        {
            get { return m_Department; }
            set { m_Department = value; }
        }

        public string Priority
        {
            get { return m_Priority; }
            set { m_Priority = value; }
        }

        public string TimeZone
        {
            get { return m_TimeZone; }
            set { m_TimeZone = value; }
        }

        public string BusinessDBAName
        {
            get { return m_BusinessDBAName; }
            set { m_BusinessDBAName = value; }
        }

        public string AgentFullName
        {
            get { return m_AgentFullName; }
            set { m_AgentFullName = value; }
        }

        public string AgentDBA
        {
            get { return m_AgentDBA; }
            set { m_AgentDBA = value; }
        }

        public string TicketID
        {
            get { return m_TicketID; }
            set { m_TicketID = value; }
        }

        public string TicketUID
        {
            get { return m_TicketUID; }
            set { m_TicketUID = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public string CategoryID
        {
            get { return m_CategoryID; }
            set { m_CategoryID = value; }
        }
        //PXP-13364
        public bool IsManagerApproval
        {
            get { return m_IsManagerApproved; }
            set { m_IsManagerApproved = value; }
        }

        public string AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }        

        public string DepartmentID
        {
            get { return m_DepartmentID; }
            set { m_DepartmentID = value; }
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

        /// <summary>
        /// the internal agent that the ticket is assigned to. it's a GUID. not an integer.
        /// </summary>
        public string UserID
        {
            get { return m_UserID; }
            set { m_UserID = value; }
        }

        public string BusinessContact
        {
            get { return m_BusinessContact; }
            set { m_BusinessContact = value; }
        }

        [DonotLogParameter()]
        public string Problem
        {
            get { return m_Problem; }
            set { m_Problem = value; }
        }

        [DonotLogParameter()]
        public string Solution
        {
            get { return m_Solution; }
            set { m_Solution = value; }
        }

        public string BusinessPhone
        {
            get { return m_BusinessPhone; }
            set { m_BusinessPhone = value; }
        }

        public string BusinessFax
        {
            get { return m_BusinessFax; }
            set { m_BusinessFax = value; }
        }

        public string BusinessEmailAddress
        {
            get { return m_BusinessEmailAddress; }
            set { m_BusinessEmailAddress = value; }
        }


        public string EmailOutToEmail
        {
            get { return m_EmailOutToEmail; }
            set { m_EmailOutToEmail = value; }
        }

        public string EmailOutCCEmail
        {
            get { return m_EmailOutCCEmail; }
            set { m_EmailOutCCEmail = value; }
        }

        public string EmailOutFromEmail
        {
            get { return m_EmailOutFromEmail; }
            set { m_EmailOutFromEmail = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }               

        public string UserModified
        {
            get { return m_UserModified; }
            set { m_UserModified = value; }
        }

        public DateTime ResolutionDate
        {
            get { return m_ResolutionDate; }
            set { m_ResolutionDate = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateModified
        {
            get { return m_DateModified; }
            set { m_DateModified = value; }
        }

        public DateTime CallbackDate
        {
            get { return m_CallbackDate; }
            set { m_CallbackDate = value; }
        }

        public DateTime DueDate
        {
            get { return m_DueDate; }
            set { m_DueDate = value; }
        }

        public DateTime ResolutionDateUTC
        {
            get { return m_ResolutionDateUTC; }
            set { m_ResolutionDateUTC = value; }
        }

        public DateTime DateCreatedUTC
        {
            get { return m_DateCreatedUTC; }
            set { m_DateCreatedUTC = value; }
        }

        public DateTime DateModifiedUTC
        {
            get { return m_DateModifiedUTC; }
            set { m_DateModifiedUTC = value; }
        }


        public DateTime DueDateUTC
        {
            get { return m_DueDateUTC; }
            set { m_DueDateUTC = value; }
        }

        public string Tags
        {
            get { return m_Tags; }
            set { m_Tags = value; }
        }

        public int TimeSpent
        {
            get { return m_TimeSpent; }
            set { m_TimeSpent = value; }
        }

        public IList<TicketNotes> TicketNotes
        {
            get { return m_TicketNotes; }
            set { m_TicketNotes = value; }
        }

        public IList<GenericListItem> StatusHistory
        {
            get { return m_StatusHistory; }
            set { m_StatusHistory = value; }
        }

        public List<TicketStatusHistory> StatusHistory2
        {
            get { return m_StatusHistory2; }
            set { m_StatusHistory2 = value; }
        }


        public string TicketSource
        {
            get { return m_TicketSource; }
            set { m_TicketSource = value; }
        }

        public string IsLastNoteInternal
        {
            get { return m_IsLastNoteInternal; }
            set { m_IsLastNoteInternal = value; }
        }

        public string StatusUIDList
        {
            get { return m_StatusUIDList; }
            set { m_StatusUIDList = value; }
        }

        public string ReplyToEmail
        {
            get { return m_ReplyToEmail; }
            set { m_ReplyToEmail = value; }
        }

        public string Bank
        {
            get { return m_Bank; }
            set { m_Bank = value; }
        }

        /// <summary>
        /// NOTE: this is actually the SettlePlatformMID.
        /// </summary>
        public string MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }

        public string ZID
        {
            get { return m_ZID; }
            set { m_ZID = value; }
        }

        public int Origin
        {
            get { return m_Origin; }
            set { m_Origin = value; }
        }

        public bool IsAgentActionReq
        {
            get { return m_IsAgentActionReq; }
            set { m_IsAgentActionReq = value; }
        }

        public bool IsAgentEmailReq
        {
            get { return m_IsAgentEmailReq; }
            set { m_IsAgentEmailReq = value; }
        }

        bool m_IsFTEmailReq;
        public bool IsFTEmailReq
        {
            get { return m_IsFTEmailReq; }
            set { m_IsFTEmailReq = value; }
        }

        bool m_IsFTMerchant = false;
        public bool IsFTMerchant
        {
            get { return m_IsFTMerchant; }
            set { m_IsFTMerchant = value; }
        }

        string m_FTEmail = string.Empty;
        public string FTEmail
        {
            get { return m_FTEmail; }
            set { m_FTEmail = value; }
        }

        eTicketType m_TicketType = eTicketType.Ticket;

        public eTicketType TicketType
        {
            get { return m_TicketType; }
            set { m_TicketType = value; }
        }

        private bool m_IsDueDateHistory;
        public bool IsDueDateHistory
        {
            get { return m_IsDueDateHistory; }
            set { m_IsDueDateHistory = value; }
        }

        private string m_ChangeReasonID = string.Empty;
        public string ChangeReasonID
        {
            get { return m_ChangeReasonID; }
            set { m_ChangeReasonID = value; }
        }

        public long MerchantFMAID { get; set; }


        public string ScavengerEmailFrom
        {
            get { return m_ScavengerEmailFrom; }
            set { m_ScavengerEmailFrom = value; }
        }

        public string ScavengerEmailTo
        {
            get { return m_ScavengerEmailTo; }
            set { m_ScavengerEmailTo = value; }
        }

        public int OfficeID { get; set; }

        public string MLEName
        {
            get { return m_MLEName; }
            set { m_MLEName = value; }
        }

        public bool IsMLETicket
        {
            get { return m_IsMLETicket; }
            set { m_IsMLETicket = value; }
        }

        public string MLEAcqBankUID
        {
            get { return m_MLEAcqBankUID; }
            set { m_MLEAcqBankUID = value; }
        }
        //Niranjan : PXP-6929
        public string CreatedBy
        {
            get { return m_UserName; }
            set { m_UserName = value; }
        }
    }
}
