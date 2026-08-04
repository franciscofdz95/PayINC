using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.Security
{
    public class PermissionService
    {
        protected IPermissionRepository _Repository = null;
        protected ILogging _Log = new Log();

        public PermissionService(IPermissionRepository repository)
        {
            this._Repository = repository;
        }

        public PermissionService(IPermissionRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        //public IEnumerable<IPermission> GetGroupPermissions(Guid groupUID)
        //{
        //    return this._Repository.GetGroupPermissions(groupUID);
        //}

        public IEnumerable<Permissions> GetUserPermissions(Guid userUID, Guid portalUID)
        {
            return this._Repository.GetUserPermissions(userUID, portalUID);
        }

        public IPermission GetPermission(Guid permissionUID)
        {
            return this._Repository.GetPermission(permissionUID);
        }

        public void SavePermission(IPermission permission)
        {
            this._Repository.SavePermission(permission);
        }

    }
}
