using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class ProductRuleDetail
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public int ProductRuleId { get; set; }
        public int OrderId { get; set; }
        public int AttributeId { get; set; }
        public int OperatorId { get; set; }
        public int UIControlId { get; set; }
        public int ControlValueId { get; set; }
        public string UIControlValue { get; set; }
        public string UserCreated { get; set; }
        public string UserModified { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }

        public int PortalId { get; set; }
        public ProductRuleDetail()
        {
        }
        public ProductRuleDetail(ePortals portal)
        {
            PortalId = (int)portal;
        }
    }
}
