using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class LeadServices
    {
        string m_LeadServiceID = string.Empty;
        string m_Name = string.Empty;
        string m_Description = string.Empty;
        string m_Position = string.Empty;
        bool m_Checked = false;


        DateTime m_DateCreated;
        DateTime m_DateUpdated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;

        //Properties

        public string LeadServiceID
        {
            get { return m_LeadServiceID; }
            set { m_LeadServiceID = value; }
        }

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public string Position
        {
            get { return m_Position; }
            set { m_Position = value; }
        }

        public bool Checked
        {
            get { return m_Checked; }
            set { m_Checked = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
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

    }
}
