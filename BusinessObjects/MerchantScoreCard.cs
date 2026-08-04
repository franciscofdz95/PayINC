using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantScoreCard
    {
        public MerchantScoreCard() { }

        public int ScoreCardID { get; set; }

        public int MerchantID { get; set; }

        public string ScoreCardName { get; set; }

        public string TimePeriod { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public string UserCreated { get; set; }

        public string UserUpdated { get; set; }

        public bool IsDeleted { get; set; }
    }
}
