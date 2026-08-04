using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CBDefLog
    {
        public int ID { get; set; }

        public string Url { get; set; }

        public string Headers { get; set; }

        public string Body { get; set; }

        public DateTime DateCreated { get; set; }

        public CBDefLog() { }
    }
}
