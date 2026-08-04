using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tsys.Sierra1080.Response
{
    class TASResponseException : Exception
    {
         private int _ErrorCode = 0;

         //Response received is Empty - 11000
         //Group 1 Response received is Empty - 11001
         //Malformed Group 1 response received - 11002
         //Invalid Group 1 Response length - 11003
        //Failed to Parse the Response -  11004

        public TASResponseException(string message)
            : base(message)
        {

        }

        public TASResponseException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public TASResponseException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public TASResponseException(string message, Exception innerEx, int errCode)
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
