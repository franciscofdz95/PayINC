using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public class OptionalDataGroupException : Exception
    {
        //5 = ODG5 errors
        private int _ErrorCode = 0;

        public OptionalDataGroupException(string message)
            : base(message)
        {

        }

        public OptionalDataGroupException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public OptionalDataGroupException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public OptionalDataGroupException(string message, Exception innerEx, int errCode)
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
