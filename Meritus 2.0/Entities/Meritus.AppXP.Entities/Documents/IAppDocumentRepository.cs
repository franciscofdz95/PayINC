using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    public interface IAppDocumentRepository
    {
        /// <summary>
        /// gets app document by document ID
        /// </summary>
        /// <param name="documentID">document ID</param>
        /// <returns>application document</returns>
        AppDocument GetAppDocument(int documentID);

        /// <summary>
        /// gets all app documents associated with the app
        /// </summary>
        /// <param name="appID">application id</param>
        /// <returns>list of app documents</returns>
        List<AppDocument> GetAppDocuments(int appID);

        /// <summary>
        /// deletes the app document
        /// </summary>
        /// <param name="documentID">document id used to delete app document</param>
        void DeleteAppDocument(int documentID);

        /// <summary>
        /// saves the app ID
        /// </summary>
        /// <param name="app">app document object</param>
        void SaveAppDocument(AppDocument app);

    }
}
