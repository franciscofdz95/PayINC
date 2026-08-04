using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CBRulesetStandard : CBRulesetBase
    {
     
        private int _CardTypeID;

        public int CardTypeID
        {
            get { return _CardTypeID; }
            set { _CardTypeID = value; }
        }

        private string _CBReasonCodeID;

        public string CBReasonCodeID
        {
            get { return _CBReasonCodeID; }
            set { _CBReasonCodeID = value; }
        }

        private string _StandardMessage;

        public string StandardMessage
        {
            get { return _StandardMessage; }
            set { _StandardMessage = value; }
        }

    }
}
