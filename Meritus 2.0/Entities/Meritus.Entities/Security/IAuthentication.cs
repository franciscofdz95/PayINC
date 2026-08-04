using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Security
{
    public enum AuthType
    {
        Unknown = 0,
        Login = 1,
        ApplicationPin = 2,
    }

    public enum ClientType
    {
        Unknown = 0,
        ApplicationXP = 1,
    }

    public interface IAuthentication
    {
        string Login
        {
            get;
        }

        string Password
        {
            get;
        }

        string Pin
        {
            get;
        }

        AuthType AuthenticationType
        {
            get;
        }

        ClientType Client
        {
            get;
        }

        /// <summary>
        /// reads dictionary of authentication parameters and sets auth class properties
        /// </summary>
        /// <param name="authParams"></param>
        void ReadAuthParams(IEnumerable<KeyValuePair<string, string[]>> auth);
    }
}
