using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    /// <summary>
    /// defines a general security exception. throw this exception any time there's a security
    /// related error. defines new error codes as we encounter new unaccounted for errors so 
    /// that we can build unit tests for these errors. we can branch out and define new specialized
    /// exceptions for security if there is a need to
    /// </summary>
    public class SecurityException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public SecurityException()
        {
        }

        public SecurityException(string message)
            : base(message)
        {
        }


        public SecurityException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public SecurityException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
