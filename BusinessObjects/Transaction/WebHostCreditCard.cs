using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class WebHostCreditCard : WebHost
    {
        #region iWebHost Members

        public override Transaction ParseRequest(string request)
        {
            CreditCardTransaction ccRequest = new CreditCardTransaction();

            

            return ccRequest;
        }

        public override string ExecuteTransaction(Transaction request)
        {
            //CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

            //ResponseCC resonse = facade.AddTransaction(request);

            return null;
        }

        #endregion
    }
}
