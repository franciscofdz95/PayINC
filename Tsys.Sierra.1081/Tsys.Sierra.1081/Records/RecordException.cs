using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records
{
    public class RecordException : Exception
    {
        private int _ErrorCode = 0;

        public RecordException(string message)
            : base(message)
        {

        }

        public RecordException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public RecordException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public RecordException(string message, Exception innerEx, int errCode)
            : base(message, innerEx)
        {
            this._ErrorCode = errCode;
        }

        public int ErrorCode
        {
            get
            {
                return this._ErrorCode;
            }
        }
    }
}
