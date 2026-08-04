using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public interface iWebHost
    {
        string ExecuteTransaction(Transaction request);
        Transaction ParseRequest(string request);
    }
}
