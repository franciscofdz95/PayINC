using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class UserPermissions
    {
        UserPermissions UserPermissionsClone;

        string m_UserRoleObjectUID = string.Empty;
        string m_RoleObjectUID = string.Empty;
        string m_ObjectUID = string.Empty;
        string m_UserUID = string.Empty;
        string m_FormUID = string.Empty;
        string m_ID = string.Empty;
        string m_Description = string.Empty;
        string m_ItemKey = string.Empty;
        string m_Type = string.Empty;
        string m_RoleUID = string.Empty;
        string m_ControlDesc = string.Empty;
        string m_FormRef = string.Empty;
        string m_FormRefUID = string.Empty;
        string m_FormID = string.Empty;
        string m_RoleName = string.Empty;
        string m_ObjectDesc = string.Empty;
        string m_FormDesc = string.Empty;
        string m_PortalName = string.Empty;

        bool m_Visible;
        bool m_Enabled;


        public string UserRoleObjectUID
        {
            get { return m_UserRoleObjectUID; }
            set { m_UserRoleObjectUID = value; }
        }

        public string RoleObjectUID
        {
            get { return m_RoleObjectUID; }
            set { m_RoleObjectUID = value; }
        }

        public string ObjectUID
        {
            get { return m_ObjectUID; }
            set { m_ObjectUID = value; }
        }

        public string UserUID
        {
            get { return m_UserUID; }
            set { m_UserUID = value; }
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

        public string ItemKey
        {
            get { return m_ItemKey; }
            set { m_ItemKey = value; }
        }

        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }

        public string RoleUID
        {
            get { return m_RoleUID; }
            set { m_RoleUID = value; }
        }

        public string ControlDesc
        {
            get { return m_ControlDesc; }
            set { m_ControlDesc = value; }
        }

        public string FormRef
        {
            get { return m_FormRef; }
            set { m_FormRef = value; }
        }

        public string FormRefUID
        {
            get { return m_FormRefUID; }
            set { m_FormRefUID = value; }
        }

        public string FormID
        {
            get { return m_FormID; }
            set { m_FormID = value; }
        }

        public string RoleName
        {
            get { return m_RoleName; }
            set { m_RoleName = value; }
        }

        public string ObjectDesc
        {
            get { return m_ObjectDesc; }
            set { m_ObjectDesc = value; }
        }

        public string FormDesc
        {
            get { return m_FormDesc; }
            set { m_FormDesc = value; }
        }

        public string PortalName
        {
            get { return m_PortalName; }
            set { m_PortalName = value; }
        }

        public bool Visible
        {
            get { return m_Visible; }
            set { m_Visible = value; }
        }

        public bool Enabled
        {
            get { return m_Enabled; }
            set { m_Enabled = value; }
        }

        public void CloneUserPermissions()
        {
            this.UserPermissionsClone = (UserPermissions)this.MemberwiseClone();
        }

        public string GetChangedValues()
        {
            if (this.UserPermissionsClone == null)
                return null;


            StringBuilder sb = new StringBuilder();

            sb.Append(this.LogIfDifferent(this.ControlDesc, this.UserPermissionsClone.Enabled, this.Enabled));

            // ADD MORE HERE!!!
            return sb.ToString();
        }

        protected string LogIfDifferent(string PropertyName, bool CloneValue, bool OriginalValue)
        {
            return this.LogIfDifferent(PropertyName, CloneValue.ToString(), OriginalValue.ToString());
        }

        protected string LogIfDifferent(string PropertyName, string CloneValue, string OriginalValue)
        {
            if (CloneValue.Trim() != OriginalValue.Trim())
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, CloneValue, OriginalValue));
            }
            else
            {
                return string.Empty;
            }
        }

    }
}
