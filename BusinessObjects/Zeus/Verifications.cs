using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Verifications
    {
        private string m_uid = string.Empty;
        private string m_sourceUID = string.Empty;
        private string m_parentUID = string.Empty;
        private string m_name;
        private bool m_active;
        private int m_sortOrder;

        public Verifications()
        {

        }

        public string UID
        {
            get { return this.m_uid; }
            set { this.m_uid = value; }
        }

        public string SourceUID
        {
            get { return this.m_sourceUID; }
            set { this.m_sourceUID = value; }
        }

        public string ParentUID
        {
            get { return this.m_parentUID; }
            set { this.m_parentUID = value; }
        }

        public string Name
        {
            get { return this.m_name; }
            set { this.m_name = value; }
        }

        public bool Active
        {
            get { return this.m_active; }
            set { this.m_active = value; }
        }

        public int SortOrder
        {
            get { return this.m_sortOrder; }
            set { this.m_sortOrder = value; }
        }

    }


}
