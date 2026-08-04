using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public abstract class CBRulesetBase
    {


        private int _RecordID;

        public virtual int RecordID
        {
            get { return _RecordID; }
            set { _RecordID = value; }
        }

        private string _RecordUID;

        public virtual string RecordUID
        {
            get { return _RecordUID; }
            set { _RecordUID = value; }
        }

        private int _CBRulesetID;

        public virtual int CBRulesetID
        {
            get { return _CBRulesetID; }
            set { _CBRulesetID = value; }
        }

        private string _MerchantID;

        public virtual string MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private DateTime _CreatedDate;

        public virtual DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }

        protected CBRulesetBase()
        {

        }
    }
}
