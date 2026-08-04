using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class WebHostFactory
    {
        public static iWebHost Get(string transType)
        {
            iWebHost wh = null;

            switch (transType.Trim().ToUpper())
            {
                case "CREDITCARD":
                    wh = new WebHostCreditCard();
                    break;
                default:
                    break;
            }

            return wh;
        }
    }
}
