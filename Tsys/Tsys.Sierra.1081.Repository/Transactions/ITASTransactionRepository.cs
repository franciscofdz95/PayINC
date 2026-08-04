using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Transactions
{
    public interface ITASTransactionRepository : IDisposable
    {
        /// <summary>
        /// Retrieves all transactions for a batch
        /// </summary>
        /// <param name="batchId"></param>
        /// <returns></returns>
        IEnumerable<ITASTransaction> RetrieveBatchTransactions(int batchId);

        /// <summary
        /// Retrieve transaction using the TransID
        /// </summary>
        /// <param name="transId"></param>
        /// <returns></returns>
        TASTransaction GetTransaction(long transId,bool IsRefundcall);


    }
}
