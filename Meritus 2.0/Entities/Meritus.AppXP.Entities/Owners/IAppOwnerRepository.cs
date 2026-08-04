using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Owners
{
    /// <summary>
    /// this interface defines all CRUD methods related to an application. make sure all application repository
    /// implementations inherit from this interface.
    /// </summary>
    public interface IAppOwnerRepository
    {

        /// <summary>
        /// delete all the Owners of an application from the database. 
        /// </summary>
        /// <param name="appID">the application id</param>
        void DeleteOwners(int AppID);

        /// <summary>
        /// save owner to the database. this is an insert statement
        /// </summary>
        /// <param name="owner">the owner to be saved</param>
        void SaveOwner(IAppOwner owner);

        /// <summary>
        /// retrieves the owner from the database and populates all owner properties. 
        /// </summary>
        /// <param name="OwnerID">owner ID</param>
        /// <returns>returns Owner </returns>
        AppOwner GetOwner(int ownerID);


        /// <summary>
        /// returns a ienumerable of all owners associated with an app ID. the class
        /// calling this method should be able to use LINQ to filter results in memory 
        /// and return a List object or any other list type
        /// </summary>
        /// <param name="appID">all owners for app ID </param>
        /// <returns>IEnumerable</returns>
        IEnumerable<AppOwner> GetOwners(int appID);


        void DeleteOwner(int ownerID);

    }

}
