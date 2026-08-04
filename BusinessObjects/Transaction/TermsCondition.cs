using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TermsCondition
    {
        public string MerchantID = string.Empty;
        public string TCID = string.Empty;
        public string Name = string.Empty;
        public string Description = string.Empty;
        public string ShortDescription = string.Empty;
        public bool Enabled = false;
        public string UserUpdated = string.Empty;
        public DateTime DateUpdated;

        public Schedule TCSchedule = new Schedule();

    }
}
