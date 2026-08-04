
namespace Paysafe.Zeus3DE.Data
{
    public interface IDocumentService<R> where R : class, IDocument, new()
    {
        int AddDocument(R document);
        void UpdateUsername(R document);
    }
}
