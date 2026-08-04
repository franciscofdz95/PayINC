using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    /// <summary>
    /// interface for permission CRUD methods. permission repository classes must inherit from this interface
    /// and implement all of its methods 
    /// </summary>
    public interface IPermissionRepository
    {
        ///// <summary>
        ///// gets a collection of permissions assigned to a group
        ///// </summary>
        ///// <param name="groupUID">group uid permissions is assigned to</param>
        ///// <returns>permission collection</returns>
        //IEnumerable<IPermission> GetGroupPermissions(Guid groupUID);

        /// <summary>
        /// gets a collection of permissions assigned to a user
        /// </summary>
        /// <param name="userUID">user uid permissions is assigned to</param>
        /// <returns>permission collection</returns>
        IEnumerable<Permissions> GetUserPermissions(Guid userUID, Guid portalUID);

        /// <summary>
        /// gets permissions by permission uid
        /// </summary>
        /// <param name="permissionUID">permission uid</param>
        /// <returns>permission</returns>
        IPermission GetPermission(Guid permissionUID);

        /// <summary>
        /// saves permission to database. the class that implements this method should figure
        /// out whether or not this is an insert or update
        /// </summary>
        /// <param name="permission">permission object</param>
        void SavePermission(IPermission permission);
    }
}
