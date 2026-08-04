using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Api
{
    [Serializable]
    public class ApiField
    {

        public int ApiFieldID { get; set; }

        public int ApiFieldSetID { get; set; }

        public int ParentID { get; set; }

        public bool HasChildren { get; set; }

        public string InternalName { get; set; }

        public string ExternalName { get; set; }

        public string Description { get; set; }

        public DateTime DateCreated { get; set; }

        public int SortOrder { get; set; }

        public string ApiFieldSetName { get; set; }

        public override string ToString()
        {
            return string.Format("ExternalName={0}, InternalName={1}, ApiFieldID={2}, ParentID={3}", ExternalName, InternalName, ApiFieldID, ParentID);
        }
    }
}
