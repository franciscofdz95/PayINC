using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Logging
{
    public class ValidationError : IValidationError
    {
        private int _ErrorCode = 0;
        private string _Message = "";

        public ValidationError()
        {

        }

        public ValidationError(int errorCode, string message)
        {
            this._ErrorCode = errorCode;
            this._Message = message;
        }

        public int ErrorCode
        {
            get
            {
                return this._ErrorCode;
            }
            set
            {
                this._ErrorCode = value;
            }
        }

        public string Message
        {
            get
            {
                return this._Message;
            }
            set
            {
                this._Message = value;
            }
        }

        public override string ToString()
        {
            return string.Format("({0}) {1}", this.ErrorCode.ToString(), this.Message);
        }
    }
}
