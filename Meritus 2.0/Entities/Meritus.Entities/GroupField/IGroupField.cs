using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.GroupFields
{
    public interface IGroupField
    {
        int GroupID { get; set; }
        string GroupName { get; set; }
        int PortalID { get; set; }
        int GroupFieldCategoryID { get; set; }
        string Category { get; set; }
        int GroupFieldID { get; set; }
        string FieldPropertyName { get; set; }
        string FieldName { get; set; }
        int DataTypeID { get; set; }
        string DataType { get; set; }
        int MaxLengthAllowed { get; set; }
        int SortOrder { get; set; }
        int GroupFieldMappingID { get; set; }
        int ParentGroupFieldID { get; set; }
        string ParentGroupFieldAnswerID { get; set; }

        // the value (aka Answer) of this question.
        string Value { get; set; }

        object Clone();

        /// <summary>
        /// if the Group Field contains a predefined list, (like a dropdown or a checkbox) then all answers are stored here.
        /// </summary>
        IEnumerable<IGroupFieldAnswer> Answers { get; set; }

    }
}
