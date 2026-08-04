using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// interface for DocuSign document CRUD methods. DocuSign repository classes must inherit from this interface
    /// and implement all of its methods
    /// </summary>
    public interface IDocuSignRepository : IAppDocumentRepository
    {
        DocuSignDocument GetDocuSignDocument(int appID);

        void SaveDocument(DocuSignDocument document);

        void SaveDocumentFields(DocuSignDocument document);

        void SaveDocumentHistory(DocuSignDocument document);

        List<IDocuSignField> GetDocumentFields(int appID);
    }
}
