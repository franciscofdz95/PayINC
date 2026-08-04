using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Classes
{
    public class TASMerchant : ITASMerchant
    {
        public TASMerchant()
        {

        }

        public MerchantType MerchantType
        {
            get;
            set;
        }

        public string MerchantID
        {
            get;
            set;
        }

        public string MerchantKey
        {
            get;
            set;
        }

        public string AcquirerBin
        {
            get;
            set;
        }

        public string MerchantNumber
        {
            get;
            set;
        }

        public string StoreNumber
        {
            get;
            set;
        }

        public string TerminalNumber
        {
            get;
            set;
        }

        public string MCC
        {
            get;
            set;
        }

        public string MerchantName
        {
            get;
            set;
        }

        public string MerchantCity
        {
            get;
            set;
        }

        public string MerchantStateCode
        {
            get;
            set;
        }

        public string PostalCode
        {
            get;
            set;
        }


    }
}
