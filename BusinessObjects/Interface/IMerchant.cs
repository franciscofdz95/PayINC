using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public interface IMerchant
    {
        int MerchantID { get; set; }
        string MerchantUID { get; set; }
    }
}
