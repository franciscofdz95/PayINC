using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class UserFilter
    {
        public string UserName
        {
            get;
            set;
        }

        public int UserID
        {
            get;
            set;
        }

        public string FullName
        {
            get;
            set;
        }

        public string AssignedRoles
        {
            get;
            set;
        }

        public bool Filtered
        {
            get;
            set;
        }
    }
}
