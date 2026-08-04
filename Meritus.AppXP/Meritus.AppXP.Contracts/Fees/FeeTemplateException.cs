using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// inherits from FeeTemplateException is a specialized exception for fee templates we'll 
    /// throw this exception with a corresponding error code to define the reason of failure
    /// </summary>
    public class FeeTemplateException : FeeException
    {
        public FeeTemplateException()
        {
        }

        public FeeTemplateException(string message)
            : base(message)
        {
        }


        public FeeTemplateException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public FeeTemplateException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
