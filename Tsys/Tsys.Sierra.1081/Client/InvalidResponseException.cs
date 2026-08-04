using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Client
{
    public class InvalidResponseException : Exception
    {
        // ERROR CODES
        // 186000 - Invalid response received
        // 186001 - Invalid response length received
        // 186002 - Error parsing the response

        private int _ErrorCode = 0;

        public InvalidResponseException(string message)
            : base(message)
        {

        }

        public InvalidResponseException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public InvalidResponseException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public InvalidResponseException(string message, Exception innerEx, int errCode)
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
