using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.Security
{
    public class SecurityManager
    {
        private ILogging _Log = new Log();
        private IUserRepository _Repository;

        public SecurityManager(IUserRepository repository)
        {
            this._Repository = repository;
        }

        public SecurityManager(IUserRepository repository, ILogging log)
        {
            this._Log = log;
            this._Repository = repository;
        }

        public IUser Login(string login, string password, string PortalUID, string IPAddress)
        {
            this._Log.InfoFormat("Retrieving login for {0}......", login);
            return this._Repository.Login(login, password, PortalUID, IPAddress);
        }
        
    }
}
