using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// interface for user CRUD methods. user repository classes must inherit from this interface
    /// and implement all of its methods 
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// logs user into app xp admin console and return user object. login fails is a null
        /// object is returned
        /// </summary>
        /// <param name="userName">user name</param>
        /// <param name="password">user password</param>
        /// <returns>user info</returns>
        IUser Login(string userName, string password);

        /// <summary>
        /// returns user object info by user login. null is returned is no user name exists
        /// </summary>
        /// <param name="userName">user name</param>
        /// <returns>user info</returns>
        IUser GetUserByUserName(string userName);

        /// <summary>
        /// gets all users associated with a group
        /// </summary>
        /// <param name="groupUid">group UID</param>
        /// <returns>collection of users</returns>
        IEnumerable<IUser> GetUsersByGroup(Guid groupUid);

        /// <summary>
        /// saves user profile
        /// </summary>
        /// <param name="user"></param>
        void SaveUser(IUser user);


    }
}
