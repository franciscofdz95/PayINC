using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AccountUpdater.Records;

namespace Meritus.AccountUpdater
{
    public interface IBatchRespository
    {
        /// <summary>
        /// creates an AU batch. This method will run account update records for entries
        /// from the customer vault, recurring rules and declined transactions for AU
        /// subscribed merchants
        /// </summary>
        void CreateBatch();

        IEnumerable<Batch> GetRequestBatches();
        Batch GetResponseBatch(string response);
        Batch GetBridgePayResponseBatch(string response);
        List<UpdateError> ProcessBatchAU(Batch batchResponse);
        List<UpdateError> ProcessBridgePayBatchAU(Batch batchResponse);
        int UpdateBatch(int BatchID, BatchStatus NewBS);
        int UpdateBatchRecord(long AUBatchRecordID, int AUBatchID, long UpdatedMerchantCardTokenID, eResponseStatus AUResponseStatusID, int PlatformResponseID, string UpdatedCardExpMMYY);
      
    }
}
