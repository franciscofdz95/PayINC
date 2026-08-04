using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Documents;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// the document types applicable to App XP
    /// </summary>
    public enum AppDocumentType
    {
        Unknown = 0,

        ThreeMonthsProcessingStatement = 1,

        VoidedCheckOrBankLetter = 3,

        CopyOfBusinessLicense = 4,

        ArticlesOfIncOrganization = 5,

        SampleMerketingMaterial = 6,

        BusinessPersonalFinance = 7,

        BankStatement = 8,

        CoSigner = 9,

        Reserve = 10,

        SiteInspection = 11, 

        Other = 14,

        Application = 19,
    }

    /// <summary>
    /// AppFileState stores the file state of the app file
    /// </summary>
    public enum AppFileState
    {
        /// <summary>
        /// indicates the app document has not been saved in the database or 
        /// on a physical hard drive
        /// </summary>
        NotSaved = 0,

        /// <summary>
        /// indicates the app documnet record has been saved in the database
        /// but the file itself has not yet been stored to a physical hard drive
        /// </summary>
        RecordSaved = 1,

        /// <summary>
        /// indicates the app document file has been saved to the database and 
        /// saved on a physical hard drive
        /// </summary>
        FileSaved = 2,

        /// <summary>
        /// indicates the app document was moved to or is on a file management  
        /// service (mDoc, DocuSign, etc.). if an app document is in this state,  
        /// the original storage path of the app file would have been deleted
        /// </summary>
        OnFileService = 3,
    }

    /// <summary>
    /// an application can have multiple documents assigned to it. an application will have at least
    /// a PDF file associated to it which will be the app itself. all implementations of an App XP document 
    /// should inherit from this interface
    /// </summary>
    public interface IAppDocument : IDocument
    {
        /// <summary>
        /// the application the app document is assigned to
        /// </summary>
        int ApplicationID
        {
            get;
            set;
        }

        /// <summary>
        /// the app document type (specific only to App XP)
        /// </summary>
        AppDocumentType DocumentType
        {
            get;
            set;
        }

        /// <summary>
        /// the virtual path for the document
        /// </summary>
        string VirtualPath
        {
            get;
            set;
        }

        /// <summary>
        /// the file path for the document
        /// </summary>
        string FilePath
        {
            get;
            set;
        }

        /// <summary>
        /// the file state of the app document
        /// </summary>
        AppFileState FileState
        {
            get;
            set;
        }

        /// <summary>
        /// validate document before submission
        /// </summary>
        void Validate();


        /// <summary>
        /// additional description of the file
        /// </summary>
        string FileDescription
        {
            get;
            set;
        }
    }
}
