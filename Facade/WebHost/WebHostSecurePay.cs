using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.Facade
{
    public class WebHostSecurePay : WebHost
    {
        public WebHostSecurePay()
        {

        }

        public override object ParseRequest(System.Web.HttpRequest request)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string ExecuteTransaction(PaymentXP.BusinessObjects.Transaction request)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
