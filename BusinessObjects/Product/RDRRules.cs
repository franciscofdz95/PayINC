using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class RDRRules
    {
        public int RuleId { get; set; }
        public string RuleName { get; set; }
        public int OrderId { get; set; }
        public bool ProductRuleStatus { get; set; }

        public int RuleDetailId { get; set; }
        public bool RuleDetailStatus { get; set; }
        
        public int AttributeId { get; set; }
        public string AttributeName { get; set; }

        public int OperatorId { get; set; }
        public string OperatorName { get; set; }

        public int? ValueId { get; set; }
        public string Value { get; set; }
        public bool IsDropDown { get; set; }
    }
}
