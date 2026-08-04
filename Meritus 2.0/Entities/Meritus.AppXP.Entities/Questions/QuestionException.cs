using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Questions
{
    /// <summary>
    /// defines a general Question exception. throw this exception any time there's an error related
    /// to the Question business logic, DAO or service. defines new error codes as we encounter
    /// new unaccounted for errors so that we can build unit tests for these errors
    /// </summary>
    public class QuestionException : Exception
    {
        protected int _ErrorCode = 0;

        public int ErrorCode
        {
            get { return this._ErrorCode; }
        }


        public QuestionException()
        {
        }

        public QuestionException(string message)
            : base(message)
        {
        }


        public QuestionException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public QuestionException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
