using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Communication
    {
        string m_CommunicationID = string.Empty;
        string m_LeadID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_AgentUID = string.Empty;
        int m_MerchantID;
        string m_DBAName = string.Empty;
        string m_AgentFullName = string.Empty;
        string m_To = string.Empty;
        string m_From = string.Empty;
        string m_Cc = string.Empty;
        string m_Bcc = string.Empty;
        string m_Subject = string.Empty;
        string m_Body = string.Empty;
        string m_HTMLBody = string.Empty;
        string m_KeywordSearch = string.Empty;
        DateTime m_TimeSent;
        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;
        bool m_IsEmail = true;
        bool m_HasAttachments = false;
        string m_EmailBlasterID = string.Empty;
        IList<GenericListItem> m_Attachments = null;

        public string CommunicationID
        {
            get { return m_CommunicationID; }
            set { m_CommunicationID = value; }
        }

        public string LeadID
        {
            get { return m_LeadID; }
            set { m_LeadID = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }

        public int MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }

        public string To
        {
            get { return m_To; }
            set { m_To = value; }
        }
        public string From
        {
            get { return m_From; }
            set { m_From = value; }
        }
        public string Cc
        {
            get { return m_Cc; }
            set { m_Cc = value; }
        }

        public string Bcc
        {
            get { return m_Bcc; }
            set { m_Bcc = value; }
        }

        public string Body
        {
            get { return m_Body; }
            set { m_Body = value; }
        }

        public string HTMLBody
        {
            get { return m_HTMLBody; }
            set { m_HTMLBody = value; }
        }

        public string DBAName
        {
            get { return m_DBAName; }
            set { m_DBAName = value; }
        }

        public string AgentFullName
        {
            get { return m_AgentFullName; }
            set { m_AgentFullName = value; }
        }

        public string Subject
        {
            get { return m_Subject; }
            set { m_Subject = value; }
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

        public DateTime TimeSent
        {
            get { return m_TimeSent; }
            set { m_TimeSent = value; }
        }

        public bool IsEmail
        {
            get { return m_IsEmail; }
            set { m_IsEmail = value; }
        }

        public bool HasAttachments
        {
            get { return m_HasAttachments; }
            set { m_HasAttachments = value; }
        }

        public string EmailBlasterID
        {
            get { return m_EmailBlasterID; }
            set { m_EmailBlasterID = value; }
        }

        public IList<GenericListItem> Attachments
        {
            get { return m_Attachments; }
            set { m_Attachments = value; }

        }
    }
}
