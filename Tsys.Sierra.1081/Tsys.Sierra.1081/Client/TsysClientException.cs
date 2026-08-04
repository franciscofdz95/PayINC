using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Client
{
    public class TsysClientException : Exception
    {
        // ERROR CODES
        // 185000 - No response read after establishing a connection
        // 185001 - Failed to read response after establishing a connection
        // 185002 - Failed to authenticate SSL stream 
        // 185003 - Invalid response read after connection established
        // 185004 - Failed to establish connection
        // 185005 - Unknown response read from server
        // 185006 - Failed to read response
        // 185007 - Failed to send request

        private int _ErrorCode = 0;

        public TsysClientException(string message)
            : base(message)
        {

        }

        public TsysClientException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public TsysClientException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public TsysClientException(string message, Exception innerEx, int errCode)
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
