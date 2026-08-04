using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class QATicketErrors : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public QATicketErrors Clone()
        {
            return (QATicketErrors)this.MemberwiseClone();
        }
        public QATicketErrors QATicketErrorsClone = null;
        public void CloneAgentAlloc()
        {
            this.QATicketErrorsClone = (QATicketErrors)this.MemberwiseClone();
        }
        int m_QATicketErrorID = 0;
        public int QATicketErrorID
        {
            get { return m_QATicketErrorID; }
            set { m_QATicketErrorID = value; }
        }

        int m_ZID = 0;
        public int ZID
        {
            get { return m_ZID; }
            set { m_ZID = value; }
        }
        int m_TicketID = 0;
        public int TicketID
        {
            get { return m_TicketID; }
            set { m_TicketID = value; }
        }
        string m_Rep = string.Empty;
        public string Rep
        {
            get { return m_Rep; }
            set { m_Rep = value; }
        }
        string m_Category = string.Empty;
        public string Category
        {
            get { return m_Category; }
            set { m_Category = value; }
        }
        string m_SubCategory = string.Empty;
        public string SubCategory
        {
            get { return m_SubCategory; }
            set { m_SubCategory = value; }
        }
        string m_Description = string.Empty;
        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }
        DateTime m_DateErrorFound;
        public DateTime DateErrorFound
        {
            get { return m_DateErrorFound; }
            set { m_DateErrorFound = value; }
        }
        DateTime m_DateCreated;
        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        bool m_IsEnabled = false;
        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }
        DateTime m_DateUpdated;
        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }
        string m_UserCreated = string.Empty;
        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        string m_UserUpdated = string.Empty;
        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }

    }
}
