using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class ProductRule
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string Name { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
        public int MerchantID { get; set; }
        public int RetrievalID { get; set; }
        public int AgentID { get; set; }
        public int FeeId { get; set; }
        public string UserCreated { get; set; }
        public string UserModified { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public List<ProductRuleDetail> RuleDetails { get; set; }
        public int PortalId { get; set; }
        public ProductRule()
        {
        }
        public ProductRule(ePortals portal)
        {
            PortalId = (int)portal;
        }
    }
}
