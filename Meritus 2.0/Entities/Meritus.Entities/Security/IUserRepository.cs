using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    /// <summary>
    /// interface for user CRUD methods. user repository classes must inherit from this interface
    /// and implement all of its methods 
    /// </summary>
    public interface IUserRepository
    {
        
        /// <summary>
        /// login based on user type
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="userType"></param>
        /// <returns></returns>
        User Login(string userName, string password, UserType userType);

        /// <summary>
        /// logs user into app xp admin console and return user object. login fails is a null
        /// object is returned
        /// </summary>
        /// <param name="userName">user name</param>
        /// <param name="password">user password</param>
        /// <returns>user info</returns>
        User Login(string userName, string password, string PortalUID, string IPAddress);

        /// <summary>
        /// returns all groups for a given user
        /// </summary>
        /// <param name="UserUID">UserUID</param>
        /// <returns>list of groups</returns>
        IEnumerable<Group> GetUserGroups(Guid UserUID);

        ///// <summary>
        ///// gets all users associated with a group
        ///// </summary>
        ///// <param name="groupUid">group UID</param>
        ///// <returns>collection of users</returns>
        //IEnumerable<User> GetUsersByGroup(Guid groupUid);

        /// <summary>
        /// saves user profile
        /// </summary>
        /// <param name="user"></param>
        void SaveUser(User user);

        IEnumerable<Portal> GetUserPortals(Guid UserUID);

        IEnumerable<User> GetChildUsers(Guid UserUID);


    }
}
