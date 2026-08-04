using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    public class DocumentRepository : IDocumentRepository
    {
        public void SaveDocument(IDocument document)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IDocument> GetAppDocuments(int appID)
        {
            throw new NotImplementedException();
        }

        public IDocument GetDocument(int documentID)
        {
            throw new NotImplementedException();
        }
    }
}
