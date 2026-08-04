using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// stores the DocuSign document view for each app recipient (signer)
    /// </summary>
    public interface IDocuSignView
    {
        /// <summary>
        /// Meritus assigned DocuSignViewID
        /// </summary>
        int DocuSignViewID
        {
            get;
            set;
        }

        /// <summary>
        /// the document uid this docusign view is assigned to
        /// </summary>
        Guid DocumentUID
        {
            get;
            set;
        }

        /// <summary>
        /// the docusign role name associated with this view. role names are a docusign
        /// concept/entity that assigns permissions to the recipient in terms what fields
        /// and signatures need to be entered, viewed or signed
        /// </summary>
        string RoleName
        {
            get;
        }

        /// <summary>
        /// unique to DocuSign document (aka envelope)
        /// </summary>
        string ClientUserID
        {
            get;
        }

        /// <summary>
        /// the user name assigned to the document. this is usually the recipient's full name
        /// </summary>
        string UserName
        {
            get;
        }

        /// <summary>
        /// the recipient's email address
        /// </summary>
        string Email
        {
            get;
        }

        /// <summary>
        /// determines if the recipient has signed their view
        /// </summary>
        bool Signed
        {
            get;
        }

        /// <summary>
        /// the url the recipient will use to view their document in docusign
        /// </summary>
        string ViewUrl
        {
            get;
            set;
        }

        string PIN
        {
            get;
        }

        /// <summary>
        /// validates the recipient view. throws a DocuSignException if validation fails
        /// </summary>
        void Validate();
    }
}
