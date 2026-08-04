using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.GroupFields
{
    public interface IGroupFieldAnswer
    {
        int GroupFieldID { get; set; }
        string AnswerID { get; set; }
        string AnswerValue { get; set; }
    }
}
