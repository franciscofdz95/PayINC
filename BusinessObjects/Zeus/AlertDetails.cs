using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class AlertDetails
    {
        string m_UID = string.Empty;
        string m_Name = string.Empty;
        string m_Description = string.Empty;
        string m_EmailTo = string.Empty;

        int m_Position;
        int m_CategoryID;

        bool m_Checked = false;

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

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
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

        public string EmailTo
        {
            get { return m_EmailTo; }
            set { m_EmailTo = value; }
        }

        public bool Checked
        {
            get { return m_Checked; }
            set { m_Checked = value; }
        }
    }
}
