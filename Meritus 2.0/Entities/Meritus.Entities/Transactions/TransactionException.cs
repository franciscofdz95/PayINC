using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Transactions
{
    /// <summary>
    /// defines a general transaction exception. throw this exception any time there's a transaction
    /// related error. defines new error codes as we encounter new unaccounted for errors so 
    /// that we can build unit tests for these errors. we can branch out and define new specialized
    /// exceptions for transaction if there is a need to
    /// </summary>
    public class TransactionException : Exception
    {

        public enum TransactionErrorCode
        {
            /// <summary>
            /// default error code for TransactionException
            /// </summary>
            InvalidRoutingNumber = 20000,
        }

        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public TransactionException()
        {
        }

        public TransactionException(string message)
            : base(message)
        {
        }


        public TransactionException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public TransactionException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
