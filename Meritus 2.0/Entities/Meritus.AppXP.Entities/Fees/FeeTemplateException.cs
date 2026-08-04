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
        //Error code decriptions
        //11500 = SQL Exception thrown when performing CRUD on fee template
        //11501 = failed to retrieve fee template
        //11502 = Failed to retrieve collection of fee templates
        //11503 = Failed to save fee template
        //11504 = cannot override fee template ID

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
