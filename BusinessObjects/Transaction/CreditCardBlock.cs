using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CreditCardBlock
    {
        public string CardNumberBlockID = string.Empty;
        public string MerchantID = string.Empty;
        public string CardNumber = string.Empty;
        public string UserUpdated = string.Empty;
        public DateTime DateUpdated;
        public string ReasonID = string.Empty;
        public string ReasonDesc = string.Empty;
        public bool IsWhiteList = false;
    }
}
