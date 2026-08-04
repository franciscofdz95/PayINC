using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class UserForm
    {

        string m_PermissionsUID = string.Empty;
        string m_FormUID = string.Empty;
        string m_ID = string.Empty;
        string m_Description = string.Empty;
        bool m_HasAccess = false;
        IList<ControlObject> m_ControlObjects = null;

        public string PermissionsUID
        {
            get { return m_PermissionsUID; }
            set { m_PermissionsUID = value; }
        }

        public string FormUID
        {
            get { return m_FormUID; }
            set { m_FormUID = value; }
        }

        public string ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public bool HasAccess
        {
            get { return m_HasAccess; }
            set { m_HasAccess = value; }
        }

        public IList<ControlObject> ControlObjects
        {
            get { return m_ControlObjects; }
            set { m_ControlObjects = value; }
        }

    }

}
