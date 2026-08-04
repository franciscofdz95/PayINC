using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public class Authentication : IAuthentication
    {
        protected string _Login = "";
        protected string _Password = "";
        protected string _Pin = "";
        protected AuthType _AuthenticationType = AuthType.Unknown;
        protected ClientType _Client = ClientType.Unknown;

        public string Login
        {
            get
            {
                return this._Login;
            }
            set
            {
                this._Login = value;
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

        public string Pin
        {
            get
            {
                return this._Pin;
            }
            set
            {
                this._Pin = value;
            }
        }

        public AuthType AuthenticationType
        {
            get
            {
                return this._AuthenticationType;
            }
            set
            {
                this._AuthenticationType = value;
            }
        }

        public ClientType Client
        {
            get
            {
                return this._Client;
            }
            set
            {
                this._Client = value;
            }
        }

        public virtual void ReadAuthParams(IEnumerable<KeyValuePair<string, string[]>> authParams)
        {
            foreach (KeyValuePair<string, string[]> keyval in authParams)
            {
                if (keyval.Key.Trim().ToLower().Equals("username"))
                    this._Login = keyval.Value[0];

                if (keyval.Key.Trim().ToLower().Equals("password"))
                    this._Password = keyval.Value[0];

                if (keyval.Key.Trim().ToLower().Equals("pin"))
                    this._Pin = keyval.Value[0];

                if (keyval.Key.Trim().ToLower().Equals("auth_type"))
                    this._AuthenticationType = this.GetAuthType(keyval.Value[0]);

                if (keyval.Key.Trim().ToLower().Equals("clientid"))
                    this._Client = this.GetClientType(keyval.Value[0]);
            }
            
        }

        protected void SetBaseAuthParams(IDictionary<string, string> authParams)
        {
           
        }

        protected AuthType GetAuthType(string authTypeStr)
        {
            if (!string.IsNullOrWhiteSpace(authTypeStr))
            {
                switch (authTypeStr.Trim().ToLower())
                {
                    case "applicationpin":
                        return AuthType.ApplicationPin;
                    case "login":
                        return AuthType.Login;
                    default:
                        return AuthType.Unknown;
                }
            }

            return AuthType.Unknown;
        }

        protected ClientType GetClientType(string clientTypeStr)
        {
            if (!string.IsNullOrWhiteSpace(clientTypeStr))
            {
                switch (clientTypeStr.Trim().ToLower())
                {
                    case "1":
                        return ClientType.ApplicationXP;
                    default:
                        return ClientType.Unknown;
                }
            }

            return ClientType.Unknown;
        }

    }
}
