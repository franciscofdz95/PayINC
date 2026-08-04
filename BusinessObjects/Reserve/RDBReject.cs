using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    public class RDBReject : RDBBase
    {

        public int RejectID { get; set; }

        public string DDA { get; set; }

        public string ABA { get; set; }
     
        public string Code { get; set; }

        public string Memo { get; set; }

        public int JournalID { get; set; }

        public decimal Reserve { get; set; }

        public decimal Divert { get; set; }

        public eRDBBank BankID { get; set; }

        public string Bank
        {
            get
            {
                return this.BankID.ToString();
            }
        }

  
    }
}
