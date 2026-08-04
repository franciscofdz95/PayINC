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
/// Summary description for MeritusQuote
/// </summary>
namespace PaymentXP.BusinessObjects
{
    public class MeritusQuote
    {
        private string m_UID;
        private int m_QuoteID;
        private string m_Subject;
        private string m_URL;
        private string m_HTMLContent;
        private DateTime m_DisabledDate;
        private string m_PortalUID;
        private DateTime m_QuoteDate;
        public MeritusQuote()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }
        public int QuoteID
        {
            get { return m_QuoteID; }
            set { m_QuoteID = value; }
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
        public DateTime QuoteDate
        {
            get { return m_QuoteDate; }
            set { m_QuoteDate = value; }
        }
    }
}
