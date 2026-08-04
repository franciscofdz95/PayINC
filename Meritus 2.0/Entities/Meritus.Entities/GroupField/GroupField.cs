using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.GroupFields
{

    public enum eGroups
    {
        QuestionSettings = 1,
        Equipment = 2
    }

    public class GroupField : IGroupField, ICloneable
    {
        public GroupField()
        {

        }


        protected List<IGroupFieldAnswer> _Answers = new List<IGroupFieldAnswer>();

        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public int PortalID { get; set; }
        public int GroupFieldCategoryID { get; set; }
        public string Category { get; set; }
        public int GroupFieldID { get; set; }
        public string FieldPropertyName { get; set; }
        public string FieldName { get; set; }
        public int DataTypeID { get; set; }
        public string DataType { get; set; }
        public int MaxLengthAllowed { get; set; }
        public int SortOrder { get; set; }
        public int GroupFieldMappingID { get; set; }
        public int ParentGroupFieldID { get; set; }
        public string ParentGroupFieldAnswerID { get; set; }
        public string Value { get; set; }

        
        // for nice debugging.
        public override string ToString()
        {
            return string.Format("{0}: {1}", FieldPropertyName, FieldName);
        }

        // necessary. we need to clonse, otherwise all the values will be the same because they're passed by reference.
        public object Clone()
        {
            return (GroupField)this.MemberwiseClone();
        }


        public IEnumerable<IGroupFieldAnswer> Answers
        {
            get
            {
                return this._Answers;
            }
            set
            {
                if (this._Answers == null)
                {
                    this._Answers = new List<IGroupFieldAnswer>();
                }

                this._Answers.AddRange(value);
            }
        }

    }
}
