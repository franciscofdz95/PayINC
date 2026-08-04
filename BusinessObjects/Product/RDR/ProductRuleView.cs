using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class ProductRuleView
    {
        public ProductRule[] RulesAdd { get; set; }
        public ProductRule[] RulesEdit { get; set; }
        public int[] RulesDelete { get; set; }
        public int[] DetailsDelete { get; set; }
        public bool IsClearAllBtnClicked { get; set; }
    }
}
