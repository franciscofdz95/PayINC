using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using CommonUtility;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class User
    {
        User UserClone;

        string m_UID = string.Empty;
        string m_UserID = string.Empty;
        string m_ParentUserFullName = string.Empty;
        string m_AccessLevelUID = string.Empty;
        string m_HookTableKeyUID = string.Empty;
        string m_HookTableUID = string.Empty;
        string m_HookTableKeyID = string.Empty;
        string m_DBA = string.Empty;
        string m_HookTableName = string.Empty;
        string m_AgentDBA = string.Empty;
        string m_AgentUID = string.Empty;
        int m_AgentID;
        string m_UserName = string.Empty;
        string m_Password = string.Empty;
        string m_PasswordMask = string.Empty;
        string m_FirstName = string.Empty;
        string m_LastName = string.Empty;
        string m_FirstLastName = string.Empty;
        string m_LastFirstName = string.Empty;
        string m_Email = string.Empty;
        string m_GroupUID = string.Empty;
        string m_PasswordQuestion = string.Empty;
        string m_PasswordAnswer = string.Empty;
        string m_DefaultRoleUID = string.Empty;
        string m_DefaultRoleName = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserModified = string.Empty;
        string m_ParentUID = string.Empty;
        string m_CustomerUID = string.Empty;
        string m_DatePattern = "MM/dd/yyyy";
        string m_TimePattern = "hh:mm:ss tt";
        TimeZones m_TimeZone = TimeZones.PacificStandardTime;

        byte[] m_PasswordHash;

        bool m_IsBank = false;
        bool m_IsInternal = false;
        bool m_IsMerchant = false;
        bool m_IsAgent = false;
        bool m_IsSuperUser = false;
        bool m_IsCorporateAccount = false;
        bool m_Disabled = false;
        bool m_HasDBAccess = false;
        bool m_EmailReceipt = false;
        bool m_InternalAccountAccess;

        int m_PwdChangeDays = 0;
        int m_LoginAttempts = 0;
        //code changes for PXP-12673 by koshlendra start
        bool m_EnableAltGatewayKey = false;
        string m_AltGatewayKey = string.Empty;
        //code changes for PXP-12673 by koshlendra end
        //List<UserRole> m_UserRoles = new List<UserRole>();
        IDictionary<string, UserRole> m_UserRoles = new Dictionary<string, UserRole>();
        IList<UserPortal> m_UserPortals = new List<UserPortal>();
        //Hashtable m_UserForms = new Hashtable();
        IDictionary<string, UserForm> m_UserForms = new Dictionary<string, UserForm>();
        //IList<UserForm> m_UserForms = null;
        //IList<ControlObject> m_ControlObjects = null;
        IList<User> m_Users = new List<User>();

        DateTime m_DateCreated;
        DateTime m_DateModified;
        DateTime m_LastPwdChangeDate;
        DateTime m_ChangePwdDate;
        IList<Office> m_OfficeAccess = new List<Office>();

        //MFA
        string m_OktaUserID = string.Empty;
        bool m_IsMFAEnabled = false;
        bool m_IsMFAActive = false;
        string m_OktaPassword = string.Empty;
        string m_MFAGroupID = string.Empty;

        public string DatePattern
        {
            get { return m_DatePattern; }
            set { m_DatePattern = value; }
        }

        public string TimePattern
        {
            get { return m_TimePattern; }
            set { m_TimePattern = value; }
        }

        public TimeZones TimeZone
        {
            get { return m_TimeZone; }
            set { m_TimeZone = value; }
        }

        public DateTime LastPwdChangeDate
        {
            get { return m_LastPwdChangeDate; }
            set { m_LastPwdChangeDate = value; }
        }

        public DateTime ChangePwdDate
        {
            get { return m_ChangePwdDate; }
            set { m_ChangePwdDate = value; }
        }

        public bool InternalAccountAccess
        {
            get { return m_InternalAccountAccess; }
            set { m_InternalAccountAccess = value; }
        }

        public IList<User> Users
        {
            get { return m_Users; }
            set { m_Users = value; }
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public string UserID
        {
            get { return m_UserID; }
            set { m_UserID = value; }
        }

        public string AccessLevelUID
        {
            get { return m_AccessLevelUID; }
            set { m_AccessLevelUID = value; }
        }

        public string ParentUserFullName
        {
            get { return m_ParentUserFullName; }
            set { m_ParentUserFullName = value; }
        }

        public string HookTableKeyUID
        {
            get { return m_HookTableKeyUID; }
            set { m_HookTableKeyUID = value; }
        }

        public string HookTableName
        {
            get { return m_HookTableName; }
            set { m_HookTableName = value; }
        }

        public string HookTableUID
        {
            get { return m_HookTableUID; }
            set { m_HookTableUID = value; }
        }

        public string HookTableKeyID
        {
            get { return m_HookTableKeyID; }
            set { m_HookTableKeyID = value; }
        }

        public string DBA
        {
            get { return m_DBA; }
            set { m_DBA = value; }
        }

        public string AgentDBA
        {
            get { return m_AgentDBA; }
            set { m_AgentDBA = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }

        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        public string UserName
        {
            get { return m_UserName; }
            set { m_UserName = value; }
        }

        public string Password
        {
            get { return m_Password; }
            set { m_Password = value; }
        }

        public string PasswordMask
        {
            get { return m_PasswordMask; }
            set { m_PasswordMask = value; }
        }

        public string GroupUID
        {
            get { return m_GroupUID; }
            set { m_GroupUID = value; }
        }

        public string FirstName
        {
            get { return m_FirstName; }
            set { m_FirstName = value; }
        }

        public string LastName
        {
            get { return m_LastName; }
            set { m_LastName = value; }
        }

        public string FirstLastName
        {
            get { return m_FirstLastName; }
            set { m_FirstLastName = value; }
        }

        public string LastFirstName
        {
            get { return m_LastFirstName; }
            set { m_LastFirstName = value; }
        }

        public string Email
        {
            get { return m_Email; }
            set { m_Email = value; }
        }

        public bool Disabled
        {
            get { return m_Disabled; }
            set { m_Disabled = value; }
        }

        public bool HasDBAccess
        {
            get { return m_HasDBAccess; }
            set { m_HasDBAccess = value; }
        }

        public string PasswordQuestion
        {
            get { return m_PasswordQuestion; }
            set { m_PasswordQuestion = value; }
        }

        public string PasswordAnswer
        {
            get { return m_PasswordAnswer; }
            set { m_PasswordAnswer = value; }
        }

        public string DefaultRoleUID
        {
            get { return m_DefaultRoleUID; }
            set { m_DefaultRoleUID = value; }
        }

        public string DefaultRoleName
        {
            get { return m_DefaultRoleName; }
            set { m_DefaultRoleName = value; }
        }

        //public List<UserRole> UserRoles
        //{
        //    get { return m_UserRoles; }
        //    set
        //    {
        //        m_UserRoles = value;
        //    }
        //}

        public IDictionary<string, UserRole> UserRoles
        {
            get { return m_UserRoles; }
            set { m_UserRoles = value; }
        }

        public IList<UserPortal> UserPortals
        {
            get { return m_UserPortals; }
            set
            {
                m_UserPortals = value;
            }
        }

        public IList<Office> OfficeAccess
        {
            get { return m_OfficeAccess; }
            set
            {
                m_OfficeAccess = value;
            }
        }

        public IDictionary<string, UserForm> UserForms
        {
            get { return m_UserForms; }
            set { m_UserForms = value; }
        }

        public bool IsBank
        {
            get { return m_IsBank; }
            set { m_IsBank = value; }
        }

        public bool IsInternal
        {
            get { return m_IsInternal; }
            set { m_IsInternal = value; }
        }

        public bool IsMerchant
        {
            get { return m_IsMerchant; }
            set { m_IsMerchant = value; }
        }

        public bool IsAgent
        {
            get { return m_IsAgent; }
            set { m_IsAgent = value; }
        }

        public bool IsSuperUser
        {
            get { return m_IsSuperUser; }
            set { m_IsSuperUser = value; }
        }

        public bool IsCorporateAccount
        {
            get { return m_IsCorporateAccount; }
            set { m_IsCorporateAccount = value; }
        }

        public int PwdChangeDays
        {
            get { return m_PwdChangeDays; }
            set { m_PwdChangeDays = value; }
        }

        public string ParentUID
        {
            get { return m_ParentUID; }
            set { m_ParentUID = value; }

        }

        public int LoginAttempts
        {
            get { return m_LoginAttempts; }
            set { m_LoginAttempts = value; }

        }

        public string CustomerUID
        {
            get { return m_CustomerUID; }
            set { m_CustomerUID = value; }
        }

        public byte[] PasswordHash
        {
            get { return m_PasswordHash; }
            set { m_PasswordHash = value; }
        }



        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public string UserModified
        {
            get { return m_UserModified; }
            set { m_UserModified = value; }
        }

        public DateTime DateModified
        {
            get { return m_DateModified; }
            set { m_DateModified = value; }
        }

        public bool EmailReceipt
        {
            get { return m_EmailReceipt; }
            set { m_EmailReceipt = value; }
        }
        //code changes for PXP-12673 by koshlendra start
        public bool EnableAltGatewayKey
        {
            get { return m_EnableAltGatewayKey; }
            set { m_EnableAltGatewayKey = value; }
        }
        public string AltGatewayKey
        {
            get { return m_AltGatewayKey; }
            set { m_AltGatewayKey = value; }
        }
        //code changes for PXP-12673 by koshlendra end

        private LogonToken m_LogonToken;
        public LogonToken LogonToken
        {
            get { return m_LogonToken; }
            set { m_LogonToken = value; }
        }

        private CommonUtility.Util.Offices _Office = CommonUtility.Util.Offices.Irvine;
        public CommonUtility.Util.Offices Office
        {
            get
            {
                return this._Office;
            }
            set
            {
                this._Office = value;
            }
        }

        public void CloneUser()
        {
            this.UserClone = (User)this.MemberwiseClone();
        }

        public string GetChangedValues()
        {
            if (this.UserClone == null)
                return null;


            StringBuilder sb = new StringBuilder();

            sb.Append(this.LogIfDifferent("FirstName", this.UserClone.FirstName, this.FirstName));
            sb.Append(this.LogIfDifferent("LastName", this.UserClone.LastName, this.LastName));
            sb.Append(this.LogIfDifferent("Email", this.UserClone.Email, this.Email));
            sb.Append(this.LogIfDifferent("EmailReceipt", this.UserClone.EmailReceipt, this.EmailReceipt));
            sb.Append(this.LogIfDifferent("HasDBAccess", this.UserClone.HasDBAccess, this.HasDBAccess));
            sb.Append(this.LogIfDifferent("UserName", this.UserClone.UserName, this.UserName));


            if (this.UserClone.PasswordMask != this.Password)
            {
                sb.Append(this.LogIfDifferent("Password", "", "Password Has Changed"));
            }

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

        public string ToFullNameString()
        {
            if (this.FirstName.Length > 0 && this.LastName.Length > 0)
            {
                return String.Format("{0} {1}", this.FirstName, this.LastName);
            }
            else if (this.FirstName.Length > 0)
            {
                return this.FirstName;
            }
            else if (this.LastName.Length > 0)
            {
                return this.LastName;
            }
            else
            {
                return string.Empty;
            }
        }

        #region Business Logic

        public static bool IsLocal(User user)
        {
            return user.AccessLevelUID.ToUpper().Equals(Constants.ACCESS_LEVEL_LOCAL.ToUpper());
        }

        public static bool HasFirstTeamEditPermission(User user)
        {
            return !IsLocal(user);
        }

        public bool HasAccessToPortal(string portalUID)
        {
            if (this.UserPortals == null) { throw new System.Exception("Portal List is Null"); }
            foreach (UserPortal x in this.UserPortals)
            {
                if (x.PortalID == portalUID)
                {
                    if (x.Enabled)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        #endregion

        public string OfficeName { get; set; }


        #region MFA
        public string OktaUserID
        {
            get { return m_OktaUserID; }
            set { m_OktaUserID = value; }
        }
        public bool IsMFAEnabled
        {
            get { return m_IsMFAEnabled; }
            set { m_IsMFAEnabled = value; }
        }
        public bool IsMFAActive
        {
            get { return m_IsMFAActive; }
            set { m_IsMFAActive = value; }
        }
        public string OktaPassword
        {
            get { return m_OktaPassword; }
            set { m_OktaPassword = value; }
        }
        public string MFAGroupID
        {
            get { return m_MFAGroupID; }
            set { m_MFAGroupID = value; }
        }

        #endregion MFA
    }
}
