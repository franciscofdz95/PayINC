using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Documents;
using Meritus.Logging;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// Implements IAppDocument and extends it so that merchants can upload documents
    /// associated to an application
    /// </summary>
    public class AppDocument : IAppDocument
    {
        /// <summary>
        /// maximum app file size 25MB
        /// </summary>
        public const int MAX_APP_FILE_SIZE = 26214400;

        protected ILogging _Log = new Log();

        protected int _DocumentID = 0;
        protected Guid _DocumentUID = Guid.NewGuid();
        protected int _ApplicationID = 0;
        protected AppDocumentType _DocumentType = AppDocumentType.Unknown;
        protected string _VirtualPath = "";
        protected string _FilePath = "";
        protected FileType _FileType = FileType.Unknown;
        protected AppFileState _FileState = AppFileState.NotSaved;
        protected string _DocumentName = "";
        protected int _ContentSize = 0;
        protected bool _Deleted = false;
        private string _MIMEType = "";
        protected string _FileDescription = "";

        public AppDocument()
        {

        }

        public AppDocument(ILogging log)
        {
            this._Log = log;
        }

        #region Properties

        public int DocumentID
        {
            get
            {
                return this._DocumentID;
            }
            set
            {
                this._DocumentID = value;
            }
        }

        public Guid DocumentUID
        {
            get
            {
                return this._DocumentUID;
            }
            set
            {
                this._DocumentUID = value;
            }
        }

        public int ApplicationID
        {
            get
            {
                return this._ApplicationID;
            }
            set
            {
                this._ApplicationID = value;
            }
        }

        public AppDocumentType DocumentType
        {
            get
            {
                return this._DocumentType;
            }
            set
            {
                this._DocumentType = value;
            }
        }

        public string VirtualPath
        {
            get
            {
                return this._VirtualPath;
            }
            set
            {
                this._VirtualPath = value;
            }
        }

        public string FilePath
        {
            get
            {
                return this._FilePath;
            }
            set
            {
                this._FilePath = value;
            }
        }

        public FileType FileType
        {
            get
            {
                return this._FileType;
            }
            set
            {
                this._FileType = value;
            }
        }

        public AppFileState FileState
        {
            get
            {
                return this._FileState;
            }
            set
            {
                this._FileState = value;
            }
        }

        public string DocumentName
        {
            get
            {
                return this._DocumentName;
            }
            set
            {
                this._DocumentName = value;
            }
        }

        public int ContentSize
        {
            get
            {
                return this._ContentSize;
            }
            set
            {
                this._ContentSize = value;
            }
        }

        public bool Deleted
        {
            get
            {
                return this._Deleted;
            }
            set
            {
                this._Deleted = value;
            }
        }

        public string MIMEType
        {
            get
            {
                return this._MIMEType;
            }
            set
            {
                this._MIMEType = value;
            }
        }

        public string FileExtension
        {
            get
            {
                if (!string.IsNullOrEmpty(this._DocumentName) && this._DocumentName.Contains('.'))
                {
                    return this._DocumentName.Substring(this._DocumentName.IndexOf('.'));
                }

                return "";
            }
        }

        public string FileDescription
        {
            get
            {
                return this._FileDescription;
            }
            set
            {
                this._FileDescription = value;
            }
        }

        #endregion

        public virtual void Validate()
        {
            if (this._FileType == FileType.Unknown)
            {
                throw new AppDocumentException("Unknown file type not supported", 12000);
            }

            if (string.IsNullOrEmpty(this._DocumentName))
            {
                throw new AppDocumentException("Document Name required", 12001);
            }

            if (this._ApplicationID == 0)
            {
                throw new AppDocumentException("App Document must be assigned to an Application", 12002);
            }

            if (this._ContentSize > MAX_APP_FILE_SIZE)
            {
                throw new AppDocumentException("App Document cannot exceed 25 MB", 12003);
            }
        }

        public static FileType GetFileType(string contentType)
        {
            switch (contentType)
            {
                case "application/pdf":
                    return FileType.PDF;

                case "image/bmp":
                    return FileType.BMP;

                case "application/vnd.ms-excel":
                    return FileType.Excel;

                case "image/jpeg":
                    return FileType.JPEG;

                case "image/png":
                    return FileType.PNG;

                case "text/plain":
                    return FileType.TXT;

                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                case "application/msword":
                    return FileType.Word;

                default:
                    return FileType.Unknown;
            }
        }


    }
}
