using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public abstract class WebHost : iWebHost
    {
        //protected Transaction transaction;

        #region iWebHost Members

        public abstract string ExecuteTransaction(Transaction request);

        public abstract Transaction ParseRequest(string request);

        #endregion
    }
}
