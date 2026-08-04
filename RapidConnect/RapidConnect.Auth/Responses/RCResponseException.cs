using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Paysafe.RapidConnect.Auth
{
    class RCResponseException : Exception
    {
         private int _ErrorCode = 0;

         //Response received is Empty - 3100
         //Card Group Response received is Empty - 3101
        //Failed to Parse the Response -  3102

        public RCResponseException(string message)
            : base(message)
        {

        }

        public RCResponseException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public RCResponseException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public RCResponseException(string message, Exception innerEx, int errCode)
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
