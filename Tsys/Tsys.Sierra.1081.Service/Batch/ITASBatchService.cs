using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tsys.Sierra1081.Batch
{
    public interface ITASBatchService
    {
        /// <summary>
        /// Runs TAS settlement for all batched transactions
        /// </summary>
        void RunSettlement();
    }
}
