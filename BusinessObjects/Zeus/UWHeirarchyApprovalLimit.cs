using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class UWHeirarchyApprovalLimit
    {
        public int HeirarchyApprovalLimitID;
        public bool IsMCCRestrictedIndustry;
        public decimal AMVLowerLimit;
        public decimal AMVUpperLimit;
        public string Role;
        public string Descreption;
        public string EmailTo;
        public string CCTo;
        public List<String> AuthorizedUsers;
    }
}
