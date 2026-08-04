using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{

    [AttributeUsage(AttributeTargets.All)]
    public class ExportableAttribute : Attribute
    {
        public int SortOrder { get; set; }

        public string HeaderName { get; set; }

        public ExportableAttribute(int sortOrder, string headerName)
            : this()
        {
            this.SortOrder = SortOrder;
            this.HeaderName = HeaderName;

            
        }

        public ExportableAttribute(int sortOrder)
            : this()
        {
            this.SortOrder = SortOrder;
            this.HeaderName = HeaderName;
        }

        public ExportableAttribute(string headerName)
            : this()
        {
            this.SortOrder = SortOrder;
            this.HeaderName = HeaderName;
        }

        public ExportableAttribute()
        {
            this.SortOrder = int.MaxValue;
            this.HeaderName = null;
        }
    }
}
