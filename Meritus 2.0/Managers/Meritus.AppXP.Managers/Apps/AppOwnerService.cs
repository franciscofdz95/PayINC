using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Owners;
using Meritus.Logging;

namespace Meritus.AppXP.Apps
{
    public class AppOwnerService
    {
        
        protected IAppOwnerRepository _Repository = null;
        protected ILogging _Log = new Log();

        public AppOwnerService(IAppOwnerRepository repository)
        {
            this._Repository = repository;
        }

        public AppOwnerService(IAppOwnerRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public void DeleteOwners(int ApplicationID)
        {
            this._Repository.DeleteOwners(ApplicationID);
        }

        public void SaveOwner(AppOwner appOwner)
        {
            try
            {
                //save owner
                this._Repository.SaveOwner(appOwner);
            }
            catch (ApplicationException ex)
            {
                throw ex;
            }
        }

        public AppOwner GetAppOwner(int OwnerID)
        {
            return this._Repository.GetOwner(OwnerID);
        }

        public IEnumerable<AppOwner> GetAppOwners(int ApplicationID)
        {
            return this._Repository.GetOwners(ApplicationID);
        }
    }
}
