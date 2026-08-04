using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth.Merchant
{
    public class UMFMerchant: IUMFMerchant
    {

        public UMFMerchant()
        {

        }

        public MerchantType MerchantType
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


        public string PhoneNumber
        {
            get;
            set;
        }


        public string URL
        {
            get;
            set;
        }


        public string MerchantAddress
        {
            get;
            set;
        }
    }
}
