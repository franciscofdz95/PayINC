using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// defines a general fee exception. throw this exception any time there's an error related
    /// to the fee business logic, DAO or service. defines new error codes as we encounter
    /// new unaccounted for errors so that we can build unit tests for these errors
    /// </summary>
    public class FeeException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public FeeException()
        {
        }

        public FeeException(string message)
            : base(message)
        {
        }


        public FeeException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public FeeException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
