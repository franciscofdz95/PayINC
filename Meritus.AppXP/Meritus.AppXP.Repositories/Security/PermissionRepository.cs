using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    public class PermissionRepository : IPermissionRepository
    {
        public IEnumerable<IPermission> GetGroupPermissions(Guid groupUID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IPermission> GetUserPermissions(Guid userUID)
        {
            throw new NotImplementedException();
        }

        public IPermission GetPermission(Guid permissionUID)
        {
            throw new NotImplementedException();
        }

        public void SavePermission(IPermission permission)
        {
            throw new NotImplementedException();
        }
    }
}
