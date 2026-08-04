using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater
{
    public enum AUFormatErrorCode
    {
        /// <summary>
        /// default error code for AUFormatException
        /// </summary>
        GeneralError = 0,

        MerchantNumber = 1,

        MerchantName = 2,

        FileTraceNumber = 3,

        DiscoverSE = 4,

        AcquirerBIN = 5,

        ProcessorName = 6,

        ICA = 7,

        PID = 8,

        MailBoxID = 9,

        CardTypeNotSupported = 10,

        CardNumberLength = 11,
    }

    public class AUFormatException : Exception
    {
        #region constructors

        public AUFormatException()
        {
        }

        public AUFormatException(string message)
            : base(message)
        {
        }


        public AUFormatException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AUFormatException(string message, AUFormatErrorCode errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        #endregion

        private AUFormatErrorCode _ErrorCode = AUFormatErrorCode.GeneralError;

        public AUFormatErrorCode ErrorCode
        {
            get { return this._ErrorCode; }
        }
    }
}
