using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Status
    {
        string m_StatusID;
        string m_StatusTypeID;
        string m_Name;
        string m_Description;
        string m_StatusTypeName;

        public string StatusID
        {
            get { return m_StatusID; }
            set { m_StatusID = value; }
        }

        public string StatusTypeID
        {
            get { return m_StatusTypeID; }
            set { m_StatusTypeID = value; }
        }

        public string StatusTypeName
        {
            get { return m_StatusTypeName; }
            set { m_StatusTypeName = value; }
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
    }
}
