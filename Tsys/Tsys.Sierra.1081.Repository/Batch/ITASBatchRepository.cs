using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Batch
{
    public interface ITASBatchRepository : IDisposable
    {
        /// <summary>
        /// Sets all open batches to in progress and returns a collection of in progress batches
        /// </summary>
        /// <returns></returns>
        IEnumerable<ITASBatch> RetrieveAllBatches();

        /// <summary>
        /// set the inprogress (statusid = 7) batches to close (statusid = 4).
        /// </summary>
        /// <param name="batchId"></param>
        /// <param name="merchantId"></param>
        void CloseBatch(int batchId,int merchantId);

        /// <summary>
        /// Get the batch Id to use for the batch settlement. this is different from actual batchID
        /// </summary>
        /// <param name="authplatformUID"></param>
        /// <returns></returns>
        int GetNextBatchNumber(string authplatformUID);
       

    }
}
