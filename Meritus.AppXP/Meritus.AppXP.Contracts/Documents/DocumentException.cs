using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// defines a general document exception. throw this exception any time there's an error related
    /// to the document business logic, DAO or service. defines new error codes as we encounter
    /// new unaccounted for errors so that we can build unit tests for these errors
    /// </summary>
    public class DocumentException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public DocumentException()
        {
        }

        public DocumentException(string message)
            : base(message)
        {
        }


        public DocumentException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public DocumentException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

    }
}
