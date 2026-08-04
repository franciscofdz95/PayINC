using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class IPBlock
    {
        public string IPBlockID = string.Empty;
        public string MerchantID = string.Empty;
        public string A1 = string.Empty;
        public string A2 = string.Empty;
        public string A3 = string.Empty;
        public string A4 = string.Empty;
        public string IPAddrInt = string.Empty;
        public string UserUpdated = string.Empty;
        public DateTime DateUpdated;
        public string ReasonID = string.Empty;
        public string ReasonDesc = string.Empty;
    }
}
