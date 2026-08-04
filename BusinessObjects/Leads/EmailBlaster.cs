using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class EmailBlaster
    {
        string m_EmailBlasterID = string.Empty;
        string m_ID = string.Empty;
        string m_Subject = string.Empty;
        string m_HTMLContent = string.Empty;
        string m_EmailBlast = string.Empty;
        string m_AgentTypeUIDList = string.Empty;
        string m_PortalUIDList = string.Empty;
        string m_AgentUIDList = string.Empty;
        string m_MerchantTypeUID = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        string m_IDList = string.Empty;
        int m_AgentID;
        string m_AgentDBA = string.Empty;

        DateTime m_DateCreated;
        DateTime m_DateUpdated;

        IList<Attachments> m_Attachments = null;

        bool m_HasAttachments = false;
        bool m_IncludeSubAgents = false;
        bool m_IsMailMerge = false;

        public string EmailBlasterID
        {
            get { return m_EmailBlasterID; }
            set { m_EmailBlasterID = value; }
        }

        public string ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public string HTMLContent
        {
            get { return m_HTMLContent; }
            set { m_HTMLContent = value; }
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

        public IList<Attachments> Attachments
        {
            get { return m_Attachments; }
            set { m_Attachments = value; }
        }

        public bool HasAttachments
        {
            get { return m_HasAttachments; }
            set { m_HasAttachments = value; }
        }

        public string EmailBlast
        {
            get { return m_EmailBlast; }
            set { m_EmailBlast = value; }
        }

        public string AgentTypeUIDList
        {
            get { return m_AgentTypeUIDList; }
            set { m_AgentTypeUIDList = value; }
        }

        public string AgentUIDList
        {
            get { return m_AgentUIDList; }
            set { m_AgentUIDList = value; }
        }

        public string PortalUIDList
        {
            get { return m_PortalUIDList; }
            set { m_PortalUIDList = value; }
        }

        public string MerchantTypeUID
        {
            get { return m_MerchantTypeUID; }
            set { m_MerchantTypeUID = value; }
        }

        public bool IncludeSubAgents
        {
            get { return m_IncludeSubAgents; }
            set { m_IncludeSubAgents = value; }
        }

        public string IDList
        {
            get { return m_IDList; }
            set { m_IDList = value; }
        }

        public bool IsMailMerge
        {
            get { return m_IsMailMerge; }
            set { m_IsMailMerge = value; }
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
    }
}
