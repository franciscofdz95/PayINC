using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.GroupFields
{
    public class GroupFieldManager
    {
        private ILogging _Log = new Log();

        private IGroupFieldRepository _Repository;

        public GroupFieldManager(IGroupFieldRepository repository)
        {
            this._Repository = repository;
        }

        public GroupFieldManager(IGroupFieldRepository repository, ILogging log)
        {
            this._Log = log;
            this._Repository = repository;
        }

        public IEnumerable<IGroupField> GetGroupFields(eGroups eG)
        {
            return this._Repository.GetGroupFields(new Hashtable() { 
                { "@GroupID", (int)eG } 
            });
        }

        public IEnumerable<IGroupField> GetGroupFields(eGroups eG, bool IsParent)
        {
            return this._Repository.GetGroupFields(new Hashtable() { 
                { "@GroupID", (int)eG }, 
                { "@IsParent", IsParent } 
            });
        }

        public IEnumerable<IGroupField> GetGroupFields(eGroups eG, int ParentGroupFieldID, string ParentGroupFieldAnswerID)
        {
            return this._Repository.GetGroupFields(new Hashtable() { 
                { "@GroupID", (int)eG }, 
                { "@ParentGroupFieldID", ParentGroupFieldID }, 
                { "@ParentGroupFieldAnswerID", ParentGroupFieldAnswerID } 
            });
        }

    }
}
