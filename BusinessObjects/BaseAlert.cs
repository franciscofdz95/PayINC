using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace PaymentXP.BusinessObjects
{
    public enum LanguageType : int
    {
        [Description("English")]
        English = 1,
        [Description("French")]
        French = 2,
    }

    public class BaseAlert
    {
        int m_AlertID = 0;
        string m_Name = string.Empty;
        string m_Description = string.Empty;

        int m_Position;
        int m_CategoryID;

        bool m_Checked = false;

        private List<Contact> m_contactList = null;
        public List<Contact> ContactList
        {
            get
            {
                return m_contactList;
            }
            set
            {
                m_contactList = value;
            }
        }

        public int CategoryID
        {
            get { return m_CategoryID; }
            set { m_CategoryID = value; }
        }

        public int Position
        {
            get { return m_Position; }
            set { m_Position = value; }
        }

        public int AlertID
        {
            get { return m_AlertID; }
            set { m_AlertID = value; }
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

        public bool Checked
        {
            get { return m_Checked; }
            set { m_Checked = value; }
        }
    }
}
