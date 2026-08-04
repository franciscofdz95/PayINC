using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    public class GroupRepository : IGroupRepository
    {
        public void SaveGroup(IGroup group)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IGroup> GetAllGroups()
        {
            throw new NotImplementedException();
        }

        public IGroup GetGroup(Guid groupUID)
        {
            throw new NotImplementedException();
        }
    }
}
