using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater
{
    public enum AUExceptionErrorCode
    {
        /// <summary>
        /// default error code for AUFormatException
        /// </summary>
        GeneralError = 0,

        /// <summary>
        /// Could not update AUBatch table
        /// </summary>
        BatchUpdateFail,

        /// <summary>
        /// Could not get batch!
        /// </summary>
        GetBatchFail,

        /// <summary>
        /// batch rejected by First Data
        /// </summary>
        BatchRejected,
    }

    public class AUException: Exception
    {
        #region constructors

        public AUException()
        {
        }

        public AUException(string message)
            : base(message)
        {
        }


        public AUException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AUException(string message, AUExceptionErrorCode errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        #endregion

        private AUExceptionErrorCode _ErrorCode = AUExceptionErrorCode.GeneralError;

        public AUExceptionErrorCode ErrorCode
        {
            get { return this._ErrorCode; }
        }
    }
}
