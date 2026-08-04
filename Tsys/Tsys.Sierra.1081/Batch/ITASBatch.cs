using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Batch
{
    public interface ITASBatch
    {
        /// <summary>
        /// this is the actual Batch id that we store in database. 
        /// this is used to retrieve the merchant and transactions info from DB.
        /// </summary>
        int BatchID
        {
            get;
        }

        /// <summary>
        /// keep track of the batch number that is being sent to Tsys in header and trailer records.
        /// this count goes from 001 - 999. once it reaches 999 then it automatically starts from 001.
        /// </summary>
        int BatchNumber
        { 
            get;  
        }

        bool IsLevel3
        {
            get;
        }

        ITASMerchant Merchant
        {
            get;
        }

        IEnumerable<ITASTransaction> Transactions
        {
            get;
        }

        void AddTransaction(ITASTransaction trans);
    }
}
