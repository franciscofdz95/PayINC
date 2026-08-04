using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class UserRole
    {

        string m_RoleID = string.Empty;
        string m_Name = string.Empty;
        string m_Description = string.Empty;
        IList<UserForm> m_UserForms = null;
        bool m_Enabled = false;

        public string RoleID
        {
            get { return m_RoleID; }
            set { m_RoleID = value; }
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

        public IList<UserForm> UserForms
        {
            get { return m_UserForms; }
            set { m_UserForms = value; }
        }


    }
}
