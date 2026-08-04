using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    /// <summary>
    /// this interface defines all CRUD methods related to an application. make sure all application repository
    /// implementations inherit from this interface.
    /// </summary>
    public interface IApplicationRepository
    {
        /// <summary>
        /// save application to the database. this can be an insert or update statement the class that
        /// implements this method needs to figure it out 
        /// </summary>
        /// <param name="app">the application to be saved</param>
        void SaveApp(Application app);

        /// <summary>
        /// retrieves the application from the database and populates all application properties. 
        /// the class that implements this method should be smart enough to figure out the type
        /// of application and instantiate the correct class based on the type of app
        /// </summary>
        /// <param name="appID">application ID</param>
        /// <returns>returns app </returns>
        Application GetApplication(int appID);


        /// <summary>
        /// returns a ienumerable of all apps associated with a sales partner and a app template combination. the class
        /// calling this method should be able to use LINQ to filter results in memory 
        /// and return a List object or any other list type
        /// </summary>
        /// <param name="salesPartnerID,appTemplateID">all apps for sales partner ID and app template ID combination </param>
        /// <returns>IEnumerable</returns>
        IEnumerable<Application> GetApplications(int salesPartnerID,int appTemplateID);


        /// <summary>
        /// save the App signature to the database. 
        /// </summary>
        /// <param name="AppID,SignatureID,Signature,signatureName">appID,Signature,SignatureID,signatureName</param>
        //void UpdateAppSignature(int AppID, int? SignatureID, byte[] signature, string signatureName);

        /// <summary>
        /// save application as merchant in Zeus.
        /// </summary>
        /// <param name="app">the application to be saved as Zeus merchant</param>
        void SaveApptoZeus(Application app);
    }
}
