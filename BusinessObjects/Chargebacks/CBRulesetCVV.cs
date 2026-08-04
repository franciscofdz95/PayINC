using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CBRulesetCVV : CBRulesetBase
    {



        private string _CVV2Code = "";

        public string CVV2Code
        {
            get { return _CVV2Code; }
            set { _CVV2Code = value; }
        }

        private string _CVV2Message = "";

        public string CVV2Message
        {
            get { return _CVV2Message; }
            set { _CVV2Message = value; }
        }

        public CBRulesetCVV()
        {

        }
        

    }
}
