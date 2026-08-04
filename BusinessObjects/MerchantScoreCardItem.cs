using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantScoreCardItem : MerchantScoreCard
    {
        public MerchantScoreCardItem() { }

        public int MerchantScoreCardItemID { get; set; }

        public int ScoreCardItemID { get; set; }

        public int ScoreCardCategoryID { get; set; }

        public string CategoryName { get; set; }

        public string ScoreCardItemName { get; set; }

        public bool IsEditable { get; set; }

        public bool IsRequired { get; set; }

        public string Value { get; set; }

        public int position { get; set; }

        public bool AllowNegative { get; set; }

        public string ScoreCardItemDesc { get; set; }

    }
}