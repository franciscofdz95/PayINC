using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Subscription : Base
    {
        public Product Product { get; set; }
        public bool IsActive { get; set; }
        public User UserCreated { get; set; }
        public ePortals PortalCreated { get; set; }
    }
}
