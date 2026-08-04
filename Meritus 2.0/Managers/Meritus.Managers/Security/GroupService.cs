using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.Security
{
    public class GroupService
    {
        protected IGroupRepository _Repository = null;
        protected ILogging _Log = new Log();

        public GroupService(IGroupRepository repository)
        {
            this._Repository = repository;
        }

        public GroupService(IGroupRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void SaveGroup(IGroup group)
        {
            try
            {
               //save group
                this._Repository.SaveGroup(group);
            }
            catch (SecurityException ex)
            {
                throw ex;
            }
        }

        public IEnumerable<IGroup> GetAllGroups()
        {
            return this._Repository.GetAllGroups();
        }

        public IGroup GetGroup(Guid groupUID)
        {
            return this._Repository.GetGroup(groupUID);
        }

    }
}
