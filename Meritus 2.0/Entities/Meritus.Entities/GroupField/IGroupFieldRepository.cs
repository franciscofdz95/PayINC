using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.GroupFields
{
    public interface IGroupFieldRepository
    {
        IEnumerable<IGroupField> GetGroupFields(Hashtable prms);

        GroupField FillGroupField(SqlDataReader rdr);

        IEnumerable<IGroupFieldAnswer> GetGroupFieldAnswers(eGroups GroupID);

        GroupFieldAnswer FillGroupFieldAnswer(SqlDataReader rdr);
    }
}
