using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Security;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// this class implements IDocument and is specific to a DocuSign document.
    /// we'll use this class to store DocuSign specific properties and interface
    /// with DocuSign
    /// </summary>
    public class DocuSignDocument : IDocument
    {
        private int _DocumentID = 0;
        private Guid _DocumentUID = Guid.Empty;
        private int _ApplicationID = 0;
        private FileType _FileType = FileType.Unknown;
        private string _DocumentPath = "";
        private string _DocumentName = "";
        private DocumentType _DocumentType = DocumentType.General;

        private Guid _PowerTemplateUID = Guid.Empty;
        private string _SignerEmail = "";
        private string _ViewURL = "";
        private List<IDocuSignField> _Fields = new List<IDocuSignField>();
        private List<IDocuSignDocHistory> _History = new List<IDocuSignDocHistory>();
        private List<IDocuSignRole> _Roles = new List<IDocuSignRole>();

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

        /// <summary>
        /// DocumentUID should be assigned by DocuSign, we'll need to set it in DocumentUID when
        /// the document UID is retrieved from DocuSign
        /// </summary>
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

        public string DocumentPath
        {
            get
            {
                return this._DocumentPath;
            }
            set
            {
                this._DocumentPath = value;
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

        public DocumentType DocumentType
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

        public IEnumerable<IDocuSignField> Fields
        {
            get
            {
                return this._Fields;
            }
        }

        public IEnumerable<IDocuSignDocHistory> History
        {
            get
            {
                return this._History;
            }
        }
    }
}
