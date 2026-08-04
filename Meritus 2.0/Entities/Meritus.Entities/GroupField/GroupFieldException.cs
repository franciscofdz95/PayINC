using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.GroupFields
{

    public class GroupFieldException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public GroupFieldException()
        {
        }

        public GroupFieldException(string message)
            : base(message)
        {
        }


        public GroupFieldException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public GroupFieldException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
