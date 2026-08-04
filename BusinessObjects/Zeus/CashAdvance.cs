using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CashAdvance
    {
        public string CashAdvanceID = string.Empty;
        public string MerchantID = string.Empty;
        public string MerchantAppUID = string.Empty;
        public string LenderID = string.Empty;
        public string LenderName = string.Empty;
        public string CollectionMethodID = string.Empty;
        public string CollectionMethod = string.Empty;
        public string StatusID = string.Empty;
        public string StatusName = string.Empty;
        public string UserCreated = string.Empty;
        public string UserUpdated = string.Empty;

        public decimal HoldbackPct = 0.0M;
        public decimal AmountBorrowed = 0.0M;
        public decimal PaybackAmount = 0.0M;

        public DateTime DateUpdated;
        public DateTime DateFunded;
        public DateTime DateCreated;

    }
}
