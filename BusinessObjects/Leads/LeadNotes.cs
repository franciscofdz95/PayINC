using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class LeadNotes
    {
        string m_LeadNotesID = string.Empty;
        string m_LeadID = string.Empty;
        string m_AgentFullName = string.Empty;
        string m_DBAName = string.Empty;
        string m_Notes = string.Empty;
        string m_AgentAgentID = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        
        DateTime m_DateCreated;
        DateTime m_DateUpdated;

        string m_KeywordSearch = string.Empty;

        public string LeadNotesID
        {
            get { return m_LeadNotesID; }
            set { m_LeadNotesID = value; }
        }

        public string LeadID
        {
            get { return m_LeadID; }
            set { m_LeadID = value; }
        }

        public string AgentFullName
        {
            get { return m_AgentFullName; }
            set { m_AgentFullName = value; }
        }

        public string AgentAgentID
        {
            get { return m_AgentAgentID; }
            set { m_AgentAgentID = value; }
        }

        public string DBAName
        {
            get { return m_DBAName; }
            set { m_DBAName = value; }
        }

        public string Notes
        {
            get { return m_Notes; }
            set { m_Notes = value; }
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



    }
}
