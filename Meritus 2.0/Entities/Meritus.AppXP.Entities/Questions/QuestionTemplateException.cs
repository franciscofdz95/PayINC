using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Questions
{
    /// <summary>
    /// inherits from QuestionException is a specialized exception for Question templates we'll 
    /// throw this exception with a corresponding error code to define the reason of failure
    /// </summary>
    public class QuestionTemplateException : QuestionException
    {
        public QuestionTemplateException()
        {
        }

        public QuestionTemplateException(string message)
            : base(message)
        {
        }


        public QuestionTemplateException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public QuestionTemplateException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
