using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// interface for document CRUD methods. document repository classes must inherit from this interface
    /// and implement all of its methods
    /// </summary>
    public interface IDocumentRepository
    {
        /// <summary>
        /// save document to the database
        /// </summary>
        /// <param name="document">document to be saved</param>
        void SaveDocument(IDocument document);

        /// <summary>
        /// retrieves a collection of documents associated to an application
        /// </summary>
        /// <param name="appID">application ID documents are associated with</param>
        /// <returns>collection of documents</returns>
        IEnumerable<IDocument> GetAppDocuments(int appID);

        /// <summary>
        /// retrieves document from database
        /// </summary>
        /// <param name="documentID">ID for document to retrieve</param>
        /// <returns>document object</returns>
        IDocument GetDocument(int documentID);

    }
}
