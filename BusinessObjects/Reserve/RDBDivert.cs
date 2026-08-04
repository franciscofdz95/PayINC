using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    public class RDBDivert : RDBBase
    {

        public int DivertID { get; set; }
        
        public int JournalID { get; set; }

        public eRDBBank BankID { get; set; }

        public string BankName { get; set; }

        public decimal Reserve { get; set; }

        public decimal DivertClear { get; set; }

        public decimal DivertReject { get; set; }

        public decimal PostMerchant { get; set; }

        public string BusinessDBAName { get; set; }

        public string SettlePlatformMID { get; set; }

        public eRDBDivertCategory DivertCategoryID { get; set; }

        public string DivertCategory { get; set; }

        public decimal BatchWithHeldAmount { get; set; }

        public decimal Positive { get; set; }

        public decimal Negative { get; set; }
    }
}
