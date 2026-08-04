using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Records
{
    public class DetailDiscoverRecord : DetailRecord
    {
         public DetailDiscoverRecord(TransactionCode trtype, bool isL3)
            : base(trtype, isL3)
        {

        }

         public DetailDiscoverRecord(ITASTransaction trans)
            : base(trans)
        {

        }
    }
}
