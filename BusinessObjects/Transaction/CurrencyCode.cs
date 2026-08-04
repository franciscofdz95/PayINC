using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CurrencyCode
    {
        public int RecordID;
        public int MerchantID;
        public string Code;
        public string CurrencyNumber;
        public bool EnableAuth;
        public bool EnableSettle;
    }
}
