using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class WebHostACH : WebHost
    {
        public override string ExecuteTransaction(Transaction request)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override Transaction ParseRequest(string request)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
