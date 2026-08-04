using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Security
{
    public enum AppSecurityError
    {
        AppDoesNotExist = 25000,
        MaxAttemptsExceeded = 25001,
        InvalidPin = 25002,
        PinVerificationFailed = 25003,
        InvalidPartnerLogin = 25004,
        PartnerVerificationFailed = 25005,
    }

    public class AppSecurityException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }

        public AppSecurityException()
        {
        }

        public AppSecurityException(string message)
            : base(message)
        {
        }


        public AppSecurityException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AppSecurityException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
