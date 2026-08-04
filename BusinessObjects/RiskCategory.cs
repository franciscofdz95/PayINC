using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class RiskCategory
    {
        string m_RiskCategoryID = string.Empty;
        string m_Name = string.Empty;
        string m_Description = string.Empty;
        bool m_PCI = false;

        public string RiskCategoryID
        {
            get { return m_RiskCategoryID; }
            set { m_RiskCategoryID = value; }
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

        public bool PCI
        {
            get { return m_PCI; }
            set { m_PCI = value; }
        }
    }
}
