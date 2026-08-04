using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum MerchantDescriptorTypeID
    {
        Default = 1,
        HighRisk = 2,
        General = 3,
    }

    public class MerchantDescriptor
    {
        public int MerchantDescriptorID{set;get;}
        public string MerchantID{set;get;}
        public int MerchantDescriptorTypeID { set; get; }
        public string Descriptor{set;get;}
        public string UserName{set;get;}
        public string Descriptor2 { get; set; }
    }

}
