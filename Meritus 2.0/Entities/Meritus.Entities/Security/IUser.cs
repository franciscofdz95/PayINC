using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public enum UserType
    {
        Unknown = 0,

        Internal = 1,

        Merchant = 2,

        SalesPartner = 3,
    }

    /// <summary>
    /// defines a user for application xp. this should be a sales partner or internal users
    /// </summary>
    public interface IUser
    {
        Guid UserUID
        {
            get;
        }

        string UserID
        {
            get;
        }

        string ParentUserFullName
        {
            get;
        }

        Guid AccessLevelUID
        {
            get;
        }

        Guid HookTableKeyUID
        {
            get;
        }

        Guid HookTableUID
        {
            get;
        }

        string HookTableKeyID
        {
            get;
        }

        string DBA
        {
            get;
        }

        string HookTableName
        {
            get;
        }

        string AgentDBA
        {
            get;
        }

        Guid AgentUID
        {
            get;
        }

        int AgentID
        {
            get;
        }

        string UserName
        {
            get;
        }

        string FirstName
        {
            get;
        }

        string LastName
        {
            get;
        }

        string Email
        {
            get;
        }

        Guid GroupUID
        {
            get;
        }

        string PasswordQuestion
        {
            get;
        }

        string PasswordAnswer
        {
            get;
        }

        Guid DefaultRoleUID
        {
            get;
        }

        string DefaultRoleName
        {
            get;
        }

        string UserCreated
        {
            get;
        }

        string UserModified
        {
            get;
        }

        Guid ParentUID
        {
            get;
        }

        Guid CustomerUID
        {
            get;
        }

        bool IsBank
        {
            get;
        }
        bool IsInternal
        {
            get;
        }

        bool IsMerchant
        {
            get;
        }

        bool IsAgent
        {
            get;
        }

        bool IsSuperUser
        {
            get;
        }

        bool IsCorporateAccount
        {
            get;
        }

        bool Disabled
        {
            get;
        }

        bool HasDBAccess
        {
            get;
        }

        bool EmailReceipt
        {
            get;
        }

        bool InternalAccountAccess
        {
            get;
        }

        int PwdChangeDays
        {
            get;
        }

        int LoginAttempts
        {
            get;
        }

        bool IsActive
        {
            get;
        }

        DateTime DateCreated
        {
            get;
            set;
        }

        DateTime DateModified
        {
            get;
            set;
        }

        DateTime LastPwdChangeDate
        {
            get;
            set;
        }
        
        DateTime ChangePwdDate
        {
            get;
            set;
        }

        UserType LoginType
        {
            get;
            set;
        }

        IEnumerable<IGroup> UserGroups
        {
            get;
        }

        IEnumerable<IPortal> UserPortals
        {
            get;
        }

        IEnumerable<User> ChildUsers
        {
            get;
        }


    }
}
