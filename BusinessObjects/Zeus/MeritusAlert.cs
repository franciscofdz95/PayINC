using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for MeritusAlert
/// </summary>
namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class MeritusAlert
    {
        private string m_UID = string.Empty;
        private int m_AlertID = 0;
        private string m_Subject = string.Empty;
        private string m_URL = string.Empty;
        private string m_HTMLContent = string.Empty;
        private DateTime m_DisabledDate;
        private string m_PortalUID = string.Empty;
        private DateTime m_AlertDate;
        private bool m_DisplaySplashScreen;
        private string m_PortalName;
        private bool m_ExcludePrivateLabels;

        public MeritusAlert()
        {
            // init values
            this.m_AlertDate = DateTime.MinValue;
            this.m_DisabledDate = DateTime.MaxValue;
        }

        public bool DisplaySplashScreen
        {
            get { return m_DisplaySplashScreen; }
            set { m_DisplaySplashScreen = value; }
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }
        public int AlertID
        {
            get { return m_AlertID; }
            set { m_AlertID = value; }
        }
        public string Subject
        {
            get { return m_Subject; }
            set { m_Subject = value; }
        }

        public string URL
        {
            get { return m_URL; }
            set { m_URL = value; }
        }
        public string HTMLContent
        {
            get { return m_HTMLContent; }
            set { m_HTMLContent = value; }
        }
        public DateTime DisabledDate
        {
            get { return m_DisabledDate; }
            set { m_DisabledDate = value; }
        }
        public string PortalUID
        {
            get { return m_PortalUID; }
            set { m_PortalUID = value; }
        }
        public DateTime AlertDate
        {
            get { return m_AlertDate; }
            set { m_AlertDate = value; }
        }

        public string PortalName
        {
            get { return m_PortalName; }
            set { m_PortalName = value; }
        }
        public bool ExcludePrivateLabels
        {
            get { return m_ExcludePrivateLabels; }
            set { m_ExcludePrivateLabels = value; }
        }
    }
}
