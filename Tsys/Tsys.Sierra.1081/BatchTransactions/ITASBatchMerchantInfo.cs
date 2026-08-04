using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Classes;

namespace Tsys.Sierra1081.BatchTransactions
{
    public interface ITASBatchMerchantInfo
    {
        int BatchID
        {
            get;
        }

        TASMerchant Merchant
        {
            get;
        }

        bool isLevel3
        {
            get;
        }
        
        List<TASTransaction> Transactions
        {
            get;
        }

        int NextBatchNumber
        {
            get;
        }

    }
}
