using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Appointment
    {
        string m_AppointmentID;
        string m_LeadID;
        string m_AgentFullName = string.Empty;
        string m_DBAName = string.Empty;
        DateTime m_StartDateTime;
        DateTime m_EndDateTime;
        string m_Notes;
        bool m_Active;
        string m_KeywordSearch = string.Empty;
        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;

        public string AppointmentID
        {
            get { return m_AppointmentID; }
            set { m_AppointmentID = value; }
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

        public string DBAName
        {
            get { return m_DBAName; }
            set { m_DBAName = value; }
        }
        public DateTime StartDateTime
        {
            get { return m_StartDateTime; }
            set { m_StartDateTime = value; }
        }

        public DateTime EndDateTime
        {
            get { return m_EndDateTime; }
            set { m_EndDateTime = value; }
        }

        public string Notes
        {
            get { return m_Notes; }
            set { m_Notes = value; }
        }

        public bool Active
        {
            get { return m_Active; }
            set { m_Active = value; }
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
