using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.Facade
{
    public class WebHostFactory
    {

        /// <summary>
        /// Returns the correct iWebHost object based on the transaction type (string) that was passed in.
        /// </summary>
        /// <param name="transType"></param>
        /// <returns></returns>
        public static iWebHost Get(string transType, string reqId)
        {
            string TransType = transType.ToUpper();

            switch (TransType)
            {

                case "PAYPALGET":
                case "PAYPALDO":
                case "PAYPALCAPTURE":
                case "PAYPALVOID":
                case "PAYPALCREDIT":
                case "PAYPALSALE":
                case "PAYPALAUTH":
                case "PAYPALORDER":
                case "PAYPALREBILL":
                    return new WebHostPayPal();
            }

            if (TransType.Contains("CREDITCARD") || TransType.Equals("GETMERCHANTPROFILE"))
                return new WebHostCreditCard(reqId);

            if (TransType.StartsWith("ACH") || TransType.StartsWith("GETACH"))
                return new WebHostACH(reqId);

            if (TransType.Contains("CUSTOMER"))
            {
                switch (TransType)
                {
                    case "ADDCUSTOMERPAYPALCHARGE":
                        return new WebHostPayPal();

                    case "ADDCUSTOMERCCCHARGE":
                        return new WebHostCreditCard(reqId);

                    case "ADDCUSTOMERACHDEBIT":
                    case "ADDCUSTOMERACHCREDIT":
                        return new WebHostACH(reqId);

                    case "ADDCUSTOMER":
                    case "UPDATECUSTOMER":
                    case "GETCUSTOMER":
                        return new WebHostMerchant(reqId);
                }
            }

            if (TransType.IndexOf("AUTHNET") != -1)
            {
                return new WebHostAuthNet();
            }


            switch (TransType)
            {
                case "MPSGETAUTHTOKEN":
                case "MPSGETCCTOKEN":
                //case "MPSGETACHTOKEN":
                    return new WebHostMerchant(reqId);
            }
            
            

            return null;
        }
    }
}
