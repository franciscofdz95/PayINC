using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ComplianceMerchantLevel
    {
        string m_ComplianceMerchantLevelID = string.Empty;
        int m_Level;
        int m_MinYearlyTrasactionVolume;
        int m_MaxYearlyTrasactionVolume;
        bool m_PCI = false;
        string m_Description = string.Empty;

        public string ComplianceMerchantLevelID
        {
            get { return m_ComplianceMerchantLevelID; }
            set { m_ComplianceMerchantLevelID = value; }
        }
        public int Level
        {
            get { return m_Level; }
            set { m_Level = value; }
        }
        public int MinYearlyTrasactionVolume
        {
            get { return m_MinYearlyTrasactionVolume; }
            set { m_MinYearlyTrasactionVolume = value; }
        }
        public int MaxYearlyTrasactionVolume
        {
            get { return m_MaxYearlyTrasactionVolume; }
            set { m_MaxYearlyTrasactionVolume = value; }
        }
        public bool PCI
        {
            get { return m_PCI; }
            set { m_PCI = value; }
        }
        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }
    }
}
