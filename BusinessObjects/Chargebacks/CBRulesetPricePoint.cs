using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CBRulesetPricePoint : CBRulesetBase
    {

        public enum ePriceOperator : int
        {
            NotSet = 0,
            LessThan = 1,
            LessThanOrEqualTo = 2,
            EqualTo = 3,
            GreaterThanOrEqualTo = 4,
            GreaterThan = 5
        }

        private ePriceOperator _PriceOperator = ePriceOperator.NotSet;

        public ePriceOperator PriceOperator
        {
            get { return _PriceOperator; }
            set { _PriceOperator = value; }
        }

        private decimal _PricePoint = 0m;

        public decimal PricePoint
        {
            get { return _PricePoint; }
            set { _PricePoint = value; }
        }
               
        private string _PricePointMessage = "";

        public string PricePointMessage
        {
            get { return _PricePointMessage; }
            set { _PricePointMessage = value; }
        }
        
        private int _SortOrder = 0;

        public int SortOrder
        {
            get { return _SortOrder; }
            set { _SortOrder = value; }
        }
        public CBRulesetPricePoint()
        {

        }

    }
}
