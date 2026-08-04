using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantNotes
    {
        string m_UID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_MerchantNoteID;
        string m_Subject = string.Empty;
        string m_Notes = string.Empty;
        bool m_Complaint;
        bool m_RepeatIssue;
        bool m_RequiresCallback;
        //bool m_IsPrivate;
        string m_UserCreated = string.Empty;
        DateTime m_DateCreated;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;
        string m_TicketID;
        string m_NoteID;
        bool m_Email_Agent;
        bool m_View_MPSAll;
        bool m_View_Agent;
        bool m_View_Bank;
        bool m_View_Merchant;

        public string UID
        {
            set { m_UID = value; }
            get { return m_UID; }
        }

        public string MerchantAppUID
        {
            set { m_MerchantAppUID = value; }
            get { return m_MerchantAppUID; }
        }

        public string MerchantNoteID
        {
            set { m_MerchantNoteID = value; }
            get { return m_MerchantNoteID; }
        }

        public string Subject
        {
            set { m_Subject = value; }
            get { return m_Subject; }
        }

        public string Notes
        {
            set { m_Notes = value; }
            get { return m_Notes; }
        }

        public bool Complaint
        {
            set { m_Complaint = value; }
            get { return m_Complaint; }
        }

        public bool RepeatIssue
        {
            set { m_RepeatIssue = value; }
            get { return m_RepeatIssue; }
        }

        public bool RequiresCallback
        {
            set { m_RequiresCallback = value; }
            get { return m_RequiresCallback; }
        }

        //public bool IsPrivate
        //{
        //    set { m_IsPrivate = value; }
        //    get { return m_IsPrivate; }
        //}

        public string UserCreated
        {
            set { m_UserCreated = value; }
            get { return m_UserCreated; }
        }

        public DateTime DateCreated
        {
            set { m_DateCreated = value; }
            get { return m_DateCreated; }
        }

        public string UserUpdated
        {
            set { m_UserUpdated = value; }
            get { return m_UserUpdated; }
        }

        public DateTime DateUpdated
        {
            set { m_DateUpdated = value; }
            get { return m_DateUpdated; }
        }

        public string TicketID
        {
            set { m_TicketID = value; }
            get { return m_TicketID; }
        }
        public string NoteID
        {
            set { m_NoteID = value; }
            get { return m_NoteID; }
        }

        public bool Email_Agent
        {
            set { m_Email_Agent = value; }
            get { return m_Email_Agent; }
        }

        public bool View_MPSAll
        {
            set { m_View_MPSAll = value; }
            get { return m_View_MPSAll; }
        }

        public bool View_Agent
        {
            set { m_View_Agent = value; }
            get { return m_View_Agent; }
        }

        public bool View_Bank
        {
            set { m_View_Bank = value; }
            get { return m_View_Bank; }
        }

        public bool View_Merchant
        {
            set { m_View_Merchant = value; }
            get { return m_View_Merchant; }
        }
    }
}
