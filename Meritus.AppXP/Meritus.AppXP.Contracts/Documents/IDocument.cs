using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// file types associated with document
    /// </summary>
    public enum FileType
    {
        Unknown = 0,

        PDF = 1,

        Word = 2,

        JPEG = 3,

        PNG = 4,

        Excel = 5,

        BMP = 6,

        TXT = 7,
    }

    /// <summary>
    /// the document type 
    /// </summary>
    public enum DocumentType
    {
        General = 0,
    }

    /// <summary>
    /// an application can have multiple documents assigned to it. an application will have at least
    /// a PDF file associated to it which will be the app itself. all implementations of document should
    /// inherit from this interface
    /// </summary>
    public interface IDocument
    {
        int DocumentID
        {
            get;
        }

        Guid DocumentUID
        {
            get;
        }

        int ApplicationID
        {
            get;
        }

        FileType FileType
        {
            get;
        }

        string DocumentPath
        {
            get;
            set;
        }

        string DocumentName
        {
            get;
            set;
        }

        DocumentType DocumentType
        {
            get;
            set;
        }
    }
}
