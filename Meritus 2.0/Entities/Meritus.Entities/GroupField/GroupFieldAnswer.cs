using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.GroupFields
{
    public class GroupFieldAnswer : IGroupFieldAnswer
    {
        public GroupFieldAnswer()
        {
        }

        public int GroupFieldID { get; set; }

        public string AnswerID { get; set; }

        public string AnswerValue { get; set; }

        // for nice debugging.
        public override string ToString()
        {
            return string.Format("{0}: {1}", AnswerID, AnswerValue);
        }

    }
}
