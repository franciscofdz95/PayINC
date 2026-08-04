using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    /// <summary>
    /// inherits from AppException is a specialized exception for application templates we'll 
    /// throw this exception with a corresponding error code to define the reason of failure
    /// </summary>
    public class AppTemplateException : AppException
    {
        public AppTemplateException()
        {
        }

        public AppTemplateException(string message)
            : base(message)
        {
        }


        public AppTemplateException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AppTemplateException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
