using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public class User : IUser
    {
        protected Guid _UserUID = Guid.Empty;
        protected string _UserID = string.Empty;
        protected string _ParentUserFullName = string.Empty;
        protected Guid _AccessLevelUID = Guid.Empty;
        protected Guid _HookTableKeyUID = Guid.Empty;
        protected Guid _HookTableUID = Guid.Empty;
        protected string _HookTableKeyID = string.Empty;
        protected string _DBA = string.Empty;
        protected string _HookTableName = string.Empty;
        protected string _AgentDBA = string.Empty;
        protected Guid _AgentUID;
        protected int _AgentID = 0;
        protected string _UserName = string.Empty;
        protected string _FirstName = string.Empty;
        protected string _LastName = string.Empty;
        protected string _Email = string.Empty;
        protected Guid _GroupUID = Guid.Empty;
        protected string _PasswordQuestion = string.Empty;
        protected string _PasswordAnswer = string.Empty;
        protected Guid _DefaultRoleUID = Guid.Empty;
        protected string _DefaultRoleName = string.Empty;
        protected string _UserCreated = string.Empty;
        protected string _UserModified = string.Empty;
        protected Guid _ParentUID = Guid.Empty;
        protected Guid _CustomerUID = Guid.Empty;
        protected bool _IsBank = false;
        protected bool _IsInternal = false;
        protected bool _IsMerchant = false;
        protected bool _IsAgent = false;
        protected bool _IsSuperUser = false;
        protected bool _IsCorporateAccount = false;
        protected bool _Disabled = false;
        protected bool _HasDBAccess = false;
        protected bool _EmailReceipt = false;
        protected bool _InternalAccountAccess;
        protected int _PwdChangeDays = 0;
        protected int _LoginAttempts = 0;
        protected bool _IsActive = false;

        protected DateTime _DateCreated = DateTime.MinValue;
        protected DateTime _DateModified = DateTime.MinValue;
        protected DateTime _LastPwdChangeDate = DateTime.MinValue;
        protected DateTime _ChangePwdDate = DateTime.MinValue;

        protected List<IGroup> _UserGroups = new List<IGroup>();

        public User()
        {

        }
       
        #region IUser Members


        public Guid UserUID
        {
            get { return _UserUID; }
            set { _UserUID = value; }
        }

        public string UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }

        public string UserName
        {
            get
            {
                return this._UserName;
            }
            set
            {
                this._UserName = value;
            }
        }

        public string FirstName
        {
            get
            {
                return this._FirstName;
            }
            set
            {
                this._FirstName = value;
            }
        }

        public string LastName
        {
            get
            {
                return this._LastName;
            }
            set
            {
                this._LastName = value;
            }
        }

        public bool IsActive
        {
            get
            {
                return this._IsActive;
            }
            set
            {
                this._IsActive = value;
            }
        }

        public string ParentUserFullName
        {
            get
            {
                return this._ParentUserFullName;
            }
            set
            {
                this._ParentUserFullName = value;
            }
        }

        public Guid AccessLevelUID
        {
            get
            {
                return this._AccessLevelUID;
            }
            set 
            {
                this._AccessLevelUID = value;
            }
        }

        public Guid HookTableKeyUID
        {
            get
            {
                return this._HookTableKeyUID;
            }
            set
            {
                this._HookTableKeyUID = value;
            }
        }

        public Guid HookTableUID
        {
            get
            {
                return this._HookTableUID;
            }
            set
            {
                this._HookTableUID = value;
            }
        }

        public string HookTableKeyID
        {
            get
            {
                return this._HookTableKeyID;
            }
            set
            {
                this._HookTableKeyID = value;
            }
        }

        public string DBA
        {
            get
            {
                return this._DBA;
            }
            set
            {
                this._DBA = value;
            }
        }

        public string HookTableName
        {
            get
            {
                return this._HookTableName;
            }
            set
            {
                this._HookTableName = value;
            }
        }

        public string AgentDBA
        {
            get
            {
                return this._AgentDBA;
            }
            set
            {
                this._AgentDBA = value;
            }
        }

        public Guid AgentUID
        {
            get
            {
                return this._AgentUID;
            }
            set
            {
                this._AgentUID = value;
            }
        }

        public int AgentID
        {
            get 
            {
                return this._AgentID;
            }
            set
            {
                this._AgentID = value;
            }
        }

        public string Email
        {
            get
            {
                return this._Email;
            }
            set
            {
                this._Email = value;
            }
        }

        public Guid GroupUID
        {
            get
            {
                return this._GroupUID;
            }
            set
            {
                this._GroupUID = value;
            }
        }

        public string PasswordQuestion
        {
            get
            {
                return this._PasswordQuestion;
            }
            set
            {
                this._PasswordQuestion = value;
            }
        }

        public string PasswordAnswer
        {
            get
            {
                return this._PasswordAnswer;
            }
            set
            {
                this._PasswordAnswer = value;
            }
        }

        public Guid DefaultRoleUID
        {
            get
            {
                return this._DefaultRoleUID;
            }
            set
            {
                this._DefaultRoleUID = value;
            }
        }

        public string DefaultRoleName
        {
            get
            {
                return this._DefaultRoleName;
            }
            set
            {
                this._DefaultRoleName = value;
            }
        }

        public string UserCreated
        {
            get
            {
                return this._UserCreated;
            }
            set
            {
                this._UserCreated = value;
            }
        }

        public string UserModified
        {
            get
            {
                return this._UserModified;
            }
            set
            {
                this._UserModified = value;
            }
        }

        public Guid ParentUID
        {
            get
            {
                return this._ParentUID;
            }
            set
            {
                this._ParentUID = value;
            }
        }

        public Guid CustomerUID
        {
            get
            {
                return this._CustomerUID;
            }
            set
            {
                this._CustomerUID = value;
            }
        }

        public bool IsBank
        {
            get
            {
                return this._IsBank;
            }
            set
            {
                this._IsBank = value;
            }
        }

        public bool IsInternal
        {
            get
            {
                return this._IsInternal;
            }
            set
            {
                this._IsInternal = value;
            }
        }

        public bool IsMerchant
        {
            get
            {
                return this._IsMerchant;
            }
            set
            {
                this._IsMerchant = value;
            }
        }

        public bool IsAgent
        {
            get
            {
                return this._IsAgent;
            }
            set
            {
                this._IsAgent = value;
            }
        }

        public bool IsSuperUser
        {
            get
            {
                return this._IsSuperUser;
            }
            set
            {
                this._IsSuperUser = value;
            }
        }

        public bool IsCorporateAccount
        {
            get
            {
                return this._IsCorporateAccount;
            }
            set
            {
                this._IsCorporateAccount = value;
            }
        }

        public bool Disabled
        {
            get
            {
                return this._Disabled;
            }
            set
            {
                this._Disabled = value;
            }
        }

        public bool HasDBAccess
        {
            get
            {
                return this._HasDBAccess;
            }
            set
            {
                this._HasDBAccess = value;
            }
        }

        public bool EmailReceipt
        {
            get
            {
                return this._EmailReceipt;
            }
            set
            {
                this._EmailReceipt = value;
            }
        }

        public bool InternalAccountAccess
        {
            get
            {
                return this._InternalAccountAccess;
            }
            set
            {
                this._InternalAccountAccess = value;
            }
        }

        public int PwdChangeDays
        {
            get
            {
                return this._PwdChangeDays;
            }
            set
            {
                this._PwdChangeDays = value;
            }
        }

        public int LoginAttempts
        {
            get
            {
                return this._LoginAttempts;
            }
            set
            {
                this._LoginAttempts = value;
            }
        }

        public DateTime DateCreated
        {
            get
            {
                return this._DateCreated;
            }
            set
            {
                this._DateCreated = value;
            }
        }

        public DateTime DateModified
        {
            get
            {
                return this._DateModified;
            }
            set
            {
                this._DateModified = value;
            }
        }

        public DateTime LastPwdChangeDate
        {
            get
            {
                return this._LastPwdChangeDate;
            }
            set
            {
                this._LastPwdChangeDate = value;
            }
        }

        public DateTime ChangePwdDate
        {
            get
            {
                return this._ChangePwdDate;
            }
            set
            {
                this._ChangePwdDate = value;
            }
        }

        public UserType LoginType
        {
            get;
            set;
        }

        public IEnumerable<IGroup> UserGroups
        {
            get
            {
                return this._UserGroups;
            }
            set { }
        }

        public IEnumerable<IPortal> UserPortals
        {
            get { throw new NotImplementedException(); }
            set { }
        }

        public IEnumerable<User> ChildUsers
        {
            get { throw new NotImplementedException(); }
            set { }
        }

        #endregion
        

        public void AddUserGroup(IGroup group)
        {
            this._UserGroups.Add(group);
        }


    }
}
