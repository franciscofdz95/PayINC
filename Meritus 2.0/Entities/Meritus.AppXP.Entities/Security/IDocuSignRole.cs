using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// DocuSign has roles that gets assigned to a user/applicant which defines permissions.
    /// we'll need to store and implement a class to store, assign and configure roles for
    /// DocuSign users
    /// </summary>
    public interface IDocuSignRole
    {
        string RoleName
        {
            get;
        }

        Guid RoleUID
        {
            get;
        }
    }
}
