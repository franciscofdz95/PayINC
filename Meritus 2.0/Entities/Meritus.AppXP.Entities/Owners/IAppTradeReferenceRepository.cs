using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Owners
{
    /// <summary>
    /// this interface defines all CRUD methods related to a tradereference. make sure all AppTradeReference repository
    /// implementations inherit from this interface.
    /// </summary>
    public interface IAppTradeReferenceRepository
    {

        /// <summary>
        /// delete all the tradereferences of an application from the database. 
        /// </summary>
        /// <param name="appID">the application id</param>
        void DeleteTradeReferences(int AppID);


        /// <summary>
        /// save tradereference to the database. this is an insert statement
        /// </summary>
        /// <param name="tradereference">the tradereference to be saved</param>
        void SaveTradeReference(AppTradeReference tradereference);

        /// <summary>
        /// retrieves the tradeReference from the database and populates all tradeReference properties. 
        /// </summary>
        /// <param name="tradeReferenceID">tradeReferenceID</param>
        /// <returns>returns tradeReference </returns>
        AppTradeReference GetTradeReference(int tradeReferenceID);


        /// <summary>
        /// returns a ienumerable of all tradeReferences associated with an appID. the class
        /// calling this method should be able to use LINQ to filter results in memory 
        /// and return a List object or any other list type
        /// </summary>
        /// <param name="appID">all tradeReferences for appID</param>
        /// <returns>IEnumerable</returns>
        IEnumerable<AppTradeReference> GetTradeReferences(int appID);

    }

}
