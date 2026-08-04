using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    public class GroupException : Exception
    {
        private int _ErrorCode = 0;

        public GroupException(string message)
            : base(message)
        {

        }

        public GroupException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public GroupException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public GroupException(string message, Exception innerEx, int errCode)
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
