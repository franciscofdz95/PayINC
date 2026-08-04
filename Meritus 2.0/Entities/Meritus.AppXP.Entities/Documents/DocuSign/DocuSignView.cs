using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;

namespace Meritus.AppXP.Documents.DocuSign
{
    public class DocuSignView : IDocuSignView
    {
        private int _DocuSignViewID = 0;
        private Guid _DocumentUID = Guid.Empty;
        private string _UserName = "";
        private string _Email = "";
        private bool _Signed = false;
        private string _ViewUrl = "";
        private string _RoleName = "";
        private string _ClientUserID = "";
        private string _PIN = "";

        public DocuSignView()
        {

        }

        public int DocuSignViewID
        {
            get
            {
                return this._DocuSignViewID;
            }
            set
            {
                this._DocuSignViewID = value;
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

        public string RoleName
        {
            get
            {
                return this._RoleName;
            }
            set
            {
                this._RoleName = value;
            }
        }

        public string ClientUserID
        {
            get
            {
                return this._ClientUserID;
            }
            set
            {
                this._ClientUserID = value;
            }
        }

        public string UserName
        {
            get
            {
                return this._UserName;
            }
            set
            {
                this._UserName = value;
            }
        }

        public string Email
        {
            get
            {
                return this._Email;
            }
            set
            {
                this._Email = value;
            }
        }

        public bool Signed
        {
            get
            {
                return this._Signed;
            }
            set
            {
                this._Signed = value;
            }
        }

        public string ViewUrl
        {
            get
            {
                return this._ViewUrl;
            }
            set
            {
                this._ViewUrl = value;
            }
        }

        public string PIN
        {
            get
            {
                return this._PIN;
            }
            set
            {
                this._PIN = value;
            }
        }

        public void Validate()
        {
            if(string.IsNullOrWhiteSpace(this._RoleName))
                throw new DocuSignException("A role name must be assigned to the recipient view.");

            if (string.IsNullOrWhiteSpace(this._UserName))
                throw new DocuSignException("A user name must be assigned to the recipient view.");

            if (string.IsNullOrWhiteSpace(this._ClientUserID))
                throw new DocuSignException("A client user ID must be assigned to the recipient view.");

            if (!Validation.IsValidEmail(this._Email))
                throw new DocuSignException("A valid email address must be assigned to the recipient view.");
        }
    }
}
