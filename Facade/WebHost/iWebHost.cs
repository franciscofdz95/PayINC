using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

using PaymentXP.BusinessObjects;

namespace PaymentXP.Facade
{
    public interface iWebHost
    {
        string RequestID
        {
            get;
        }

        string ExecuteTransaction(Transaction request);
        object ParseRequest(HttpRequest request);        
    }
}
