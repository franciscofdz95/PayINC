using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class PrivateLabel
    {
        public const string PRIVATELABEL_SECUREDACH = "FB6636ED-3131-43C0-B1F5-8EE03BF67011";
        public const string PRIVATELABEL_EMC2BILING = "350158A1-EF06-4853-844F-AF02BFD70F7C";
        public const string PRIVATELABEL_DEPOSITCHECKS = "CB6FC9EF-9F16-4F52-BAB5-2B1B22EFBA94";
        public const string PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS = "2B3DAB92-D0D0-4461-9C21-012224FFC89F";
        public const string PRIVATELABEL_GUARDIAN = "B7A118A0-0C04-4520-A30E-BA510E8CC779";
        public const string PRIVATELABEL_BLUEDOG = "DBBFEA97-4437-42C2-9903-151D68BD7CC5";
        public const string PRIVATELABEL_CAPO = "79B0930A-6B2B-4AB6-8441-72973BFB0F5F";
        public const string PRIVATELABEL_MCALLISTER = "151524D0-3B8A-417B-8CFD-16623A167E7B";
        public const string PRIVATELABEL_OPTIMALPAYMENTS = "F4775271-090C-4228-8A3D-0DFAFF61BCB5";
        public const string PRIVATELABEL_GMA = "6A5C0903-5394-4CD3-9CE5-002E65E5D84A";
        public const string PRIVATELABEL_MID = "037F60AC-68ED-45B7-989E-073D237B6B16";

        string m_UID = string.Empty;
        string m_PLEnabled = string.Empty;
        string m_PLCompanyName = string.Empty;
        string m_PLLogo = string.Empty;
        string m_PLEmail = string.Empty;
        string m_PLWebsite = string.Empty;
        string m_PLPhone = string.Empty;
        string m_VTURL = string.Empty;
        string m_TermofUse = string.Empty;
        string m_PrivatePolicy = string.Empty;
        string m_MerchantPortalUrl = string.Empty;
        string m_AgentUID = string.Empty;
        string m_AgentPortalUrl = string.Empty;
        string m_PLVTProductName = string.Empty;
        string m_PLFooter = string.Empty;
        string m_PLCompanyAddress = string.Empty;
        List<PL_LinkControl> m_PL_LinkControl = null;

        public string UID { get { return m_UID; } set { m_UID = value; } }
        public string PLEnabled { get { return m_PLEnabled; } set { m_PLEnabled = value; } }
        public string PLCompanyName { get { return m_PLCompanyName; } set { m_PLCompanyName = value; } }
        public string PLLogo { get { return m_PLLogo; } set { m_PLLogo = value; } }
        public string PLEmail { get { return m_PLEmail; } set { m_PLEmail = value; } }
        public string PLWebsite { get { return m_PLWebsite; } set { m_PLWebsite = value; } }
        public string PLPhone { get { return m_PLPhone; } set { m_PLPhone = value; } }
        public string VTURL { get { return m_VTURL; } set { m_VTURL = value; } }
        public string TermofUse { get { return m_TermofUse; } set { m_TermofUse = value; } }
        public string PrivatePolicy { get { return m_PrivatePolicy; } set { m_PrivatePolicy = value; } }
        public string MerchantPortalUrl { get { return m_MerchantPortalUrl; } set { m_MerchantPortalUrl = value; } }
        public string AgentUID { get { return m_AgentUID; } set { m_AgentUID = value; } }
        public string AgentPortalUrl { get { return m_AgentPortalUrl; } set { m_AgentPortalUrl = value; } }
        public string PLVTProductName { get { return m_PLVTProductName; } set { m_PLVTProductName = value; } }
        public string PLFooter { get { return m_PLFooter; } set { m_PLFooter = value; } }
        public string PLFooterLogo { get; set; }
        public string PLHeaderLogo { get; set; }
        public string ApplicationXPUrl { get; set; }
        public string PLCompanyAddress { get { return m_PLCompanyAddress; } set { m_PLCompanyAddress = value; } }
        public List<PL_LinkControl> PL_LinkControl { get { return m_PL_LinkControl; } set { m_PL_LinkControl = value; } }
    }
    public class PL_LinkControl
    {
        string m_PLPortalUID = string.Empty;
        string m_PLLinkName = string.Empty;
        string m_PLStatus = string.Empty;
        public string PLPortalUID { get { return m_PLPortalUID; } set { m_PLPortalUID = value; } }
        public string PLLinkName { get { return m_PLLinkName; } set { m_PLLinkName = value; } }
        public string PLStatus { get { return m_PLStatus; } set { m_PLStatus = value; } }
    }
}
