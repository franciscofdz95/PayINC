using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class LeadSource
    {
        string m_LeadSourceID;
        string m_Name;
        string m_Description;
        int m_Order;

        public string LeadSourceID
        {
            get { return m_LeadSourceID; }
            set { m_LeadSourceID = value; }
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

        public int Order
        {
            get { return m_Order; }
            set { m_Order = value; }
        }
    }
}
