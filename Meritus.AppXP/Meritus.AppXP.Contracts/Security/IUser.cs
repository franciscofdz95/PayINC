using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// defines a user for application xp. this should be a sales partner or internal users
    /// </summary>
    public interface IUser
    {
        Guid UserUID
        {
            get;
        }

        string UserName
        {
            get;
        }

        IEnumerable<IGroup> UserGroups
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

        bool IsActive
        {
            get;
        }
    }
}
