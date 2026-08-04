using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// inherits from DocumentException, is a specialized exception for DocuSign errors
    /// we'll throw this exception with a corresponding error code to define the reason 
    /// of failure for any errors we encounter related to DocuSign
    /// </summary>
    public class DocuSignException : DocumentException
    {
        public DocuSignException()
        {
        }

        public DocuSignException(string message)
            : base(message)
        {
        }


        public DocuSignException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public DocuSignException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
