using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Documents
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
    /// generic interface for Document management across all Meritus portals
    /// </summary>
    public interface IDocument
    {
        int DocumentID
        {
            get;
            set;
        }

        Guid DocumentUID
        {
            get;
            set;
        }

        FileType FileType
        {
            get;
            set;
        }

        /// <summary>
        /// the document name is the file name
        /// </summary>
        string DocumentName
        {
            get;
            set;
        }

        int ContentSize
        {
            get;
            set;
        }

        bool Deleted
        {
            get;
            set;
        }
    }
}
