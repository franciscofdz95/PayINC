using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class REF_AttributeUIControlValue
    {
        public int ID { get; set; }
        public bool Status { get; set; }
        public int AttributeId { get; set; }
        public int UIControlId { get; set; }
        public string DefaultValue { get; set; }
        public string UserCreated { get; set; }
        public string UserModified { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
    }
}
