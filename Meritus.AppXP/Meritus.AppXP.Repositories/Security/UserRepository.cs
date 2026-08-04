using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    public class UserRepository : IUserRepository
    {
        public IUser Login(string userName, string password)
        {
            throw new NotImplementedException();
        }

        public IUser GetUserByUserName(string userName)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IUser> GetUsersByGroup(Guid groupUid)
        {
            throw new NotImplementedException();
        }

        public void SaveUser(IUser user)
        {
            throw new NotImplementedException();
        }
    }
}
