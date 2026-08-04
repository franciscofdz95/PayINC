using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantPremierProfile : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public MerchantPremierProfile Clone()
        {
            return (MerchantPremierProfile)this.MemberwiseClone();
        }

        public MerchantPremierProfile MerchantPremierProfileClone = null;

        public void CloneMerchantPremierProfile()
        {
            this.MerchantPremierProfileClone = (MerchantPremierProfile)this.MemberwiseClone();
        }

        public int MerchantID { get; set; }

        public int MerchantPremierProfileID { get; set; }

        public DateTime ResCreditReportDate { get; set; }

        public int ResIntelliScore { get; set; }

        public string ResIntelliRiskLevel { get; set; }

        public int ResFinancialStabilityScore { get; set; }

        public string ResFinancialStabilityRiskLevel { get; set; }

        public int ResDBT { get; set; }

        public int ResYearsOnFile { get; set; }

        public DateTime ResIncorporationDate { get; set; }

        public string ResCurrentStatus { get; set; }

        public bool ResOFACMatch { get; set; }

        public string ResOFACDescription { get; set; }

        public string ResIncorporationState { get; set; }

        public string UserCreated { get; set; }

    }
}
