using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081
{
    public enum MerchantType
    {
        Retail = 1,

        Ecommerce = 2,

        MOTO = 3,
    }

    public interface ITASMerchant
    {
        MerchantType MerchantType
        {
            get;
        }

        string MerchantID
        {
            get;
        }

        string MerchantKey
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
    }
}
