using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CBRulesetAVS : CBRulesetBase
    {

        private string _AVSResponseCode = "";

        public string AVSResponseCode
        {
            get { return _AVSResponseCode; }
            set { _AVSResponseCode = value; }
        }

        private string _AVSMessage = "";

        public string AVSMessage
        {
            get { return _AVSMessage; }
            set { _AVSMessage = value; }
        }


        public CBRulesetAVS()
        {

        }


    }
}
