using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater
{
    public enum RespErrorCode
    {
        /// <summary>
        /// default error code for RespErrorCode
        /// </summary>
        GeneralError = 0,

        /// <summary>
        /// could not archive file. please research!!
        /// </summary>
        ArchiveError = 1,

        /// <summary>
        /// failed to execute card account update from response file
        /// </summary>
        UpdateError = 2,

        /// <summary>
        /// failed to encrypt archived response file
        /// </summary>
        EncryptionError = 3,
    }

    public class ResponseException : Exception
    {
        #region constructors

        public ResponseException()
        {
        }

        public ResponseException(string message)
            : base(message)
        {
        }

        public ResponseException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public ResponseException(string message, RespErrorCode errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }

        #endregion

        private RespErrorCode _ErrorCode = RespErrorCode.GeneralError;

        public RespErrorCode ErrorCode
        {
            get { return this._ErrorCode; }
        }
    }
}
