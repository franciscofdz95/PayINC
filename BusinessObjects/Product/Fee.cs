using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// Corresponds to ResidualReportItems
    /// </summary>
    public class Fee
    {
        /// <summary>
        /// Merge of ResidualReportItems/AgentResidualReportItems
        /// </summary>
        public int FeeId { get; set; }                          //ResidualReportItems.ReportItemID
        public string Name { get; set; }                        //ResidualReportItems.Fee
        public decimal AgentBuyRate { get; set; }               //AgentResidualReportItems.Cost
        public decimal MerchantCost { get; set; }               //AgentResidualReportItems.MerchantCost
        public decimal SuggestedMerchantCost { get; set; }
        public bool IsVisible { get; set; } = true;
    }
}
