using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Meritus.AccountUpdater.Records;

namespace Meritus.AccountUpdater
{
    public class UpdateError
    {
        public UpdateError(ResponseException ex)
        {
            this.ResponseExc = ex;
        }

        public int BatchID
        {
            get;
            set;
        }

        public long BatchRecordID
        {
            get;
            set;
        }

        public ResponseException ResponseExc
        {
            get;
            private set;
        }

        public eResponseStatus ResponseStatus
        {
            get;
            set;
        }

        public eBridgePayResponseStatus BridgePayResponseStatus
        {
            get;
            set;
        }

        public string CardNumber
        {
            get;
            set;
        }

        public string CardExp
        {
            get;
            set;
        }

        public string UpdatedCardNumber
        {
            get;
            set;
        }

        public string UpdatedCardExp
        {
            get;
            set;
        }


    }
}
