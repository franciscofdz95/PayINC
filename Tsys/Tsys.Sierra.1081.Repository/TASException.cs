using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081
{
    public class TASException : Exception
    {
        private int _ErrorCode = 0;

        // ERROR CODES
        
        // 188000 - Error Retrieving the batch from DB
        // 188001 - Formating Errors after retrieving batch from DB
        // 188002 - Error closing the batch
        // 188003 - Error retrieving the next batch number from db. this is the batch number that we send to Tsys (000 - 999)
        
        // 188004 - Error Retrieving the batch transactions from DB       
        // 188005 - Formating Errors after retrieving batch transactions from DB
        // 188006 - Error Retrieving an Original transaction information from DB
        // 188007 - Formating Errors after retrieving the original transaction from DB

        public TASException(string message)
            : base(message)
        {

        }

        public TASException(string message, int errCode)
            : base(message)
        {
            this._ErrorCode = errCode;
        }

        public TASException(string message, Exception innerEx)
            : base(message, innerEx)
        {

        }

        public TASException(string message, Exception innerEx, int errCode)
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
