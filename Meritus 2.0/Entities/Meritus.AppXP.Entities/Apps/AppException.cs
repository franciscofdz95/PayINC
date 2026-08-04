using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Apps
{
    /// <summary>
    /// defines general application errors/exceptions. we'll use this class to throw exceptions
    /// when our code encounters any error. we'll use error codes to define what type of errors
    /// have occurred in the app xp process and add more error codes as we encounter any new
    /// errors we've initially failed to account for
    /// </summary>
    public class AppException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

        #region constructors

        public AppException()
        {
        }

        public AppException(string message)
            : base(message)
        {
        }


        public AppException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AppException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        #endregion

        
    }
}
