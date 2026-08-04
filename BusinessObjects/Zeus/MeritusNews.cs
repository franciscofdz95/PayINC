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
/// Summary description for MeritusNews
/// </summary>
namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class MeritusNews
    {
        private string m_UID = string.Empty;
        private int m_NewsID = 0;
        private string m_Subject = string.Empty;
        private string m_URL = string.Empty;
        private string m_HTMLContent = string.Empty;
        private DateTime m_DisabledDate;
        private string m_PortalUID = string.Empty;
        private DateTime m_NewsDate;
        private string m_PortalName;

        private bool m_ExcludePrivateLabels;

       
        public MeritusNews()
        {
            // init values
            this.m_NewsDate = DateTime.MinValue;
            this.m_DisabledDate = DateTime.MaxValue;
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }
        public int NewsID
        {
            get { return m_NewsID; }
            set { m_NewsID = value; }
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
        public DateTime NewsDate
        {
            get { return m_NewsDate; }
            set { m_NewsDate = value; }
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
