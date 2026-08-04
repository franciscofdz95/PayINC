using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// group defines a set of permissions a user will inherit when assigned to a group
    /// </summary>
    public interface IGroup
    {
        Guid GroupUID
        {
            get;
        }

        string GroupName
        {
            get;
        }

        IEnumerable<IPermission> Permissions
        {
            get;
        }


    }
}
