using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class UserPortal
    {

        string m_PortalID = string.Empty;
        string m_Name = string.Empty;
        string m_Description = string.Empty;
        bool m_Enabled = false;

        public string PortalID
        {
            get { return m_PortalID; }
            set { m_PortalID = value; }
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

        public bool Enabled
        {
            get { return m_Enabled; }
            set { m_Enabled = value; }
        }

      


    }
}
