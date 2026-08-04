using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth.Merchant
{
    public enum MerchantType
    {
        Retail = 1,

        Ecommerce = 2,

        MOTO = 3,
    }

    public interface IUMFMerchant
    {
       
        MerchantType MerchantType
        {
            get;
        }

        string AcquirerBin
        {
            get;
        }

        string MerchantNumber
        {
            get;
        }

        string StoreNumber
        {
            get;
        }

        string TerminalNumber
        {
            get;
        }

        string MCC
        {
            get;
        }

        string MerchantName
        {
            get;
        }

        string MerchantCity
        {
            get;
        }

        string MerchantStateCode
        {
            get;
        }

        string PostalCode
        {
            get;
        }

        string PhoneNumber
        {
            get;
        }

        string URL
        {
            get;
        }

        string MerchantAddress
        {
            get;
        }
    }
}
