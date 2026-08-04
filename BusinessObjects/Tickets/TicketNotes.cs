using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TicketNotes
    {
        //class attributes
        string m_TicketNotesUID = string.Empty;
        string m_TicketNotesID = string.Empty;
        string m_TicketID = string.Empty;
        string m_Description = string.Empty;
        string m_UserCreated = string.Empty;
        DateTime m_DateCreated;
        bool m_IsInternal = false;
        bool m_IsFeedBackRequired = false;
        bool m_ViewAgent = false;
        bool m_ViewBank = false;
        bool m_ViewMerchant = false;
        bool m_ViewSender = false;
        bool m_IsSolution = false;
        bool m_EmailFT = false;
        string m_MerchantNoteSubject = string.Empty;
        string m_MerchantAppUID = string.Empty;
        bool m_IsMLENote = false;
        string m_MLEName = string.Empty;
        string m_MLEAcqBankUID = string.Empty;
        //class Properties

        public string MerchantNoteSubject
        {
            get { return m_MerchantNoteSubject; }
            set { m_MerchantNoteSubject = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public bool ViewBank
        {
            get { return m_ViewBank; }
            set { m_ViewBank = value; }
        }

        public bool ViewSender
        {
            get { return m_ViewSender; }
            set { m_ViewSender = value; }
        }

        public bool ViewAgent
        {
            get { return m_ViewAgent; }
            set { m_ViewAgent = value; }
        }

        public bool ViewMerchant
        {
            get { return m_ViewMerchant; }
            set { m_ViewMerchant = value; }
        }

        public bool IsFeedBackRequired
        {
            get { return m_IsFeedBackRequired; }
            set { m_IsFeedBackRequired = value; }
        }

        public bool IsInternal
        {
            get { return m_IsInternal; }
            set { m_IsInternal = value; }
        }

        public bool IsSolution
        {
            get { return m_IsSolution; }
            set { m_IsSolution = value; }
        }

        public bool EmailFT
        {
            get { return m_EmailFT; }
            set { m_EmailFT = value; }
        }

        public string TicketNotesUID
        {
            get { return m_TicketNotesUID; }
            set { m_TicketNotesUID = value; }
        }

        public string TicketNotesID
        {
            get { return m_TicketNotesID; }
            set { m_TicketNotesID = value; }
        }

        public string TicketID
        {
            get { return m_TicketID; }
            set { m_TicketID = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public string MLEName
        {
            get { return m_MLEName; }
            set { m_MLEName = value; }
        }

        public bool IsMLENote
        {
            get { return m_IsMLENote; }
            set { m_IsMLENote = value; }
        }

        public string MLEAcqBankUID
        {
            get { return m_MLEAcqBankUID; }
            set { m_MLEAcqBankUID = value; }
        }

    }
}
