using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents.DocuSign
{
    public class DocuSignCredential
    {
        private string _Email = "";
        private string _Password = "";
        private string _IntegratorKey = "";
        private string _LoginURL = "";

        public DocuSignCredential(string email, string password, string integratorKey, string loginUrl)
        {
            this._Email = email;
            this._Password = password;
            this._IntegratorKey = integratorKey;
            this._LoginURL = loginUrl;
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

        public string Password
        {
            get
            {
                return this._Password;
            }
            set
            {
                this._Password = value;
            }
        }

        public string IntegratorKey
        {
            get
            {
                return this._IntegratorKey;
            }
            set
            {
                this._IntegratorKey = value;
            }
        }

        public string LoginURL
        {
            get
            {
                return this._LoginURL;
            }
            set
            {
                this._LoginURL = value;
            }
        }
    }
}
