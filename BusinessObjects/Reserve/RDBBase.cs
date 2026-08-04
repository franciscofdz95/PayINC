using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    [Serializable]
    public class RDBBase
    {
        public int ZID { get; set; }

        public DateTime ReportDate { get; set; }

        public decimal Amount { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime PostedDate { get; set; }

        public RDBBase()
        {
            this.ZID = 0;
            this.ReportDate = DateTime.MinValue;
            this.Amount = 0.00m;
            this.DateCreated = DateTime.MinValue;
            this.PostedDate = DateTime.MinValue;
        }

    }


}
