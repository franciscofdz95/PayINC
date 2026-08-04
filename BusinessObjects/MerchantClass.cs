using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantClass
    {
        /*
          
            1   =   Test
            2   =   Executive
            3   =	Internal
          */

        public int MerchantClassID { get; set; }
        public int MerchantID { get; set; }
        public string ClassName { get; set; }
        public string AuthorizedUsers { get; set; }
    }
}
