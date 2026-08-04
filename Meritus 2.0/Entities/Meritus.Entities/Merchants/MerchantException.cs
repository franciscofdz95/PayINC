using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Merchants
{

    /// <summary>
    /// defines a general merchant exception. throw this exception any time there's a merchant
    /// related error. defines new error codes as we encounter new unaccounted for errors so 
    /// that we can build unit tests for these errors. we can branch out and define new specialized
    /// exceptions for merchant if there is a need to
    /// </summary>
    public class MerchantException : Exception
    {

        public enum MerchantErrorCode
        {
            /// <summary>
            /// default error code for MerchantException
            /// </summary>
            InvalidActivation = 30000,
        }

        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

        public MerchantException()
        {
        }

        public MerchantException(string message)
            : base(message)
        {
        }


        public MerchantException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public MerchantException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
