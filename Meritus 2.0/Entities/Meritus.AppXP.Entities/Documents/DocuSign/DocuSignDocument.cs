using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Documents;
using Meritus.AppXP.Security;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// this class implements IAppDocument and is specific to a DocuSign document.
    /// we'll use this class to store DocuSign specific properties and interface
    /// with DocuSign
    /// </summary>
    public class DocuSignDocument : AppDocument
    {
        private Guid _DocuSignTemplateUID = Guid.Empty;
        private List<IDocuSignField> _Fields = new List<IDocuSignField>();
        private IDocuSignEnvelopeHistory _History;
        private List<IDocuSignView> _RecipientViews = new List<IDocuSignView>();

        public DocuSignDocument(Guid templateUID)
        {
            this._DocuSignTemplateUID = templateUID;
            this._DocumentType = AppDocumentType.Application;
            this._FileState = AppFileState.OnFileService;
            this._FileType = FileType.PDF;
        }

        /// <summary>
        /// get/set DocuSign template UID assigned to this DocuSign app doc
        /// </summary>
        public Guid DocuSignTemplateUID
        {
            get
            {
                return this._DocuSignTemplateUID;
            }
        }

        /// <summary>
        /// stores a list of DocuSign fields with their value entered by the merchant/sales partner
        /// </summary>
        public IEnumerable<IDocuSignField> Fields
        {
            get
            {
                return this._Fields;
            }
        }

        /// <summary>
        /// stores a list of recipient views
        /// </summary>
        public IEnumerable<IDocuSignView> RecipientViews
        {
            get
            {
                return this._RecipientViews;
            }
        }

        /// <summary>
        /// stores a history or all DocuSign document changes
        /// </summary>
        public IDocuSignEnvelopeHistory History
        {
            get
            {
                return this._History;
            }
            set
            {
                this._History = value;
            }
        }

        /// <summary>
        /// adds docusign fields to be prepopulaed on the docusign document
        /// </summary>
        /// <param name="field"></param>
        public void AddDocuSignFields(IDocuSignField field)
        {
            this._Fields.Add(field);
        }

        /// <summary>
        /// adds the recipient view
        /// </summary>
        /// <param name="view"></param>
        public void AddRecipientView(IDocuSignView view)
        {
            //validate the view before add it
            view.Validate();

            this._RecipientViews.Add(view);
        }

        /// <summary>
        /// figures out the recipients that need to sign the document in order
        /// to complete the document
        /// </summary>
        /// <param name="app"></param>
        public void AssignRecipients(Application app)
        {
            //for now we'll just add owner 1, we'll add other recipients when requirements become clearer
            DocuSignView view = new DocuSignView();

            view.Email = app.BusinessEmailAddress;
            view.UserName = app.BusinessContact;
            view.RoleName = "RoleOne";
            view.ClientUserID = "1";
            view.PIN = app.GetPin();

            this._RecipientViews.Add(view);
        }

        public override void Validate()
        {
            base.Validate();

            if (this._FileType != FileType.PDF)
            {
                throw new DocuSignException("DocuSign document must be a PDF file.", 13012);
            }

            if (this._RecipientViews.Count == 0)
            {
                throw new DocuSignException("Docusign Document must have at least one recipient.", 13013);
            }
        }


        
    }
}
