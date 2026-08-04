using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.Security
{
    public class UserService
    {
        protected IUserRepository _Repository = null;
        protected ILogging _Log = new Log();

        public UserService(IUserRepository repository)
        {
            this._Repository = repository;
        }

        public UserService(IUserRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public User Login(string userName, string password, string PortalUID, string IPAddress)
        {
            return this._Repository.Login(userName, password,PortalUID,IPAddress);
        }

        //public User GetUserByUserName(string userName)
        //{
        //    return this._Repository.GetUserByUserName(userName);
        //}
        
        //public IEnumerable<User> GetUsersByGroup(Guid groupUid)
        //{
        //    return this._Repository.GetUsersByGroup(groupUid);
        //}

        public void SaveUser(User user)
        {
            this._Repository.SaveUser(user);
        }

        public IEnumerable<Portal> GetUserPortals(Guid UserUID)
        {
            return this._Repository.GetUserPortals(UserUID);
        }

        public IEnumerable<User> GetChildUsers(Guid UserUID)
        {
            return this._Repository.GetChildUsers(UserUID);
        }

        IEnumerable<Group> GetUserGroups(Guid UserUID)
        {
            return this._Repository.GetUserGroups(UserUID);
        }

    }
}
