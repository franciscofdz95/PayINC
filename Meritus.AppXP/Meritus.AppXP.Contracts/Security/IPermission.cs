using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// defines types of objects that will have permissions
    /// </summary>
    public enum ObjectType
    {
        Unknown = 0,
    }

    /// <summary>
    /// permission defines the rights/actions that can be performed for an object
    /// </summary>
    public interface IPermission
    {

        Guid PermissionUID
        {
            get;
        }

        ObjectType Object
        {
            get;
        }

        bool Read
        {
            get;
        }

        bool Write
        {
            get;
        }

        bool Delete
        {
            get;
        }
    }
}
