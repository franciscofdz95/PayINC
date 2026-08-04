using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class Office
    {
        public int OfficeID { get; set; }
        public string Name { get; set; }
        public bool ViewQueue
        {
            get;
            set;
        }
    }
}
