using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.Transactions
{
    public class AchTransactionsService
    {
        protected IAchTransactionRepository _Repository = null;
        protected ILogging _Log = new Log();

        public AchTransactionsService(IAchTransactionRepository repository)
        {
            this._Repository = repository;
        }

        public AchTransactionsService(IAchTransactionRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public bool ValidateTransRouteNumber(string TransRouteNumber)
        {
            try
            {
               //valdiate the transRouteNo
                return this._Repository.ValidateRouting(TransRouteNumber);
            }
            catch (TransactionException ex)
            {
                throw ex;
            }
        }
    }
}
