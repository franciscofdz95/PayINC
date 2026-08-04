using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Contract : Base
    {
        public int ContractId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Version { get; set; }
        public Uri Url { get; set; }
        public string PhysicalFilePath { get; set; }
        public DateTime ExpiredDate { get; set; }
    }
}
