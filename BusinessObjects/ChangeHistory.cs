using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
   

    public class ChangeHistoryFields
    {
        public enum ChangeHistoryFieldSource
        {
            Merchant = 1,
            Agent = 2,
            Ticket = 3,
            //code added for PXP-8410 Complaince field History
            Compliance=4
        }

        public int ChangeHistoryFieldID { get; set; }
        public string ChangeHistoryField { get; set; }
        public string UserCreated { get; set; }
        public DateTime DateCreated { get; set; }
        public string Source { get; set; }
        public string Description { get; set; }
    }

    public class ChangeHistory
    {
        public int ZID { get; set; }
        public string OldValueActual { get; set; }
        public string NewValueActual { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public int ChangeHistoryFieldID { get; set; }
        public string ChangeHistoryField { get; set; }
        public string UserCreated { get; set; }

        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
