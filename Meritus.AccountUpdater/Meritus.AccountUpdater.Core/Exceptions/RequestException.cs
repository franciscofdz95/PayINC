using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater
{
    public enum ReqErrorCode
    {
        /// <summary>
        /// default error code for RequestException
        /// </summary>
        GeneralError = 0,

        /// <summary>
        /// No Batch ID found
        /// </summary>
        NoBatchID,

        /// <summary>
        /// request file is missing.
        /// </summary>
        MissingFile,

        /// <summary>
        /// for whatever reason, transmission of file failed to complete.
        /// </summary>
        UploadFailed,

        /// <summary>
        /// could not create upload directory. or access error
        /// </summary>
        UploadDirectoryError,

        /// <summary>
        /// could not write request file
        /// </summary>
        FileWriteFail,

        /// <summary>
        /// failed to encrypt request file
        /// </summary>
        EncryptionFailed

    }

    public class RequestException : Exception
    {
        #region constructors

        public RequestException()
        {
        }

        public RequestException(string message)
            : base(message)
        {
        }

        public RequestException(string message, ReqErrorCode errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
         
        public RequestException(string message, Exception inner)
            : base(message, inner)
        {
        }

        #endregion

        private ReqErrorCode _ErrorCode = ReqErrorCode.GeneralError;

        public ReqErrorCode ErrorCode
        {
            get { return this._ErrorCode; }
        }
    }
}
