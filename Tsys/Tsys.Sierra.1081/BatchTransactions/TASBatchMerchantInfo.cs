using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Classes;

namespace Tsys.Sierra1081.BatchTransactions
{
    public class TASBatchMerchantInfo:ITASBatchMerchantInfo
    {
        public TASBatchMerchantInfo()
        {

        }

        public int BatchID
        {
            get;
            set;
        }

        public TASMerchant Merchant
        {
            get;
            set;
        }

        public bool isLevel3
        {
            get;
            set;
        }

        public List<TASTransaction> Transactions
        {
            get;
            set;
        }

        public int NextBatchNumber
        {
            get;
            set;
        }

    }
}
