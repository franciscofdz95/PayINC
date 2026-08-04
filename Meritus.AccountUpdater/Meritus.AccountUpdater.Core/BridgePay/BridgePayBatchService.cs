using Meritus.AccountUpdater.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.BridgePay
{
    public class BridgePayBatchService
    {
        private readonly IBatchRespository _Respository;

        private ILog _Log = new Log();

        public BridgePayBatchService(IBatchRespository repository)
        {
            this._Respository = repository;
        }

        public BridgePayBatchService(IBatchRespository repository, ILog log)
        {
            this._Respository = repository;
            this._Log = log;
        }

        public void CreateBatch()
        {
            this._Respository.CreateBatch();
        }

        /// <summary>
        /// Gets all "Open" items related to the batch
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Batch> GetRequestBatches()
        {
            return this._Respository.GetRequestBatches();
        }

        /// <summary>
        /// parses through the response file, and returns back a batch object with the new data.
        /// </summary>
        /// <param name="response">the contents of the entire file after begin read.</param>
        /// <returns></returns>
        public Batch GetResponseBatch(string response)
        {
            return this._Respository.GetResponseBatch(response);
        }

        /// <summary>
        /// for each CardAccount object returned in the batch, we handle the response accordingly.
        /// </summary>
        /// <param name="batchResponse"></param>
        public List<UpdateError> ProcessBatchAU(Batch batchResponse)
        {
            return this._Respository.ProcessBatchAU(batchResponse);
        }

        public int UpdateBatch(int BatchID, BatchStatus NewBS)
        {
            return this._Respository.UpdateBatch(BatchID, NewBS);
        }

        public int UpdateBatchRecord(long AUBatchRecordID, int AUBatchID, long UpdatedMerchantCardTokenID, Meritus.AccountUpdater.Records.eResponseStatus AUResponseStatusID, int PlatformResponseID, string UpdatedCardExpMMYY)
        {
            return this._Respository.UpdateBatchRecord(AUBatchRecordID, AUBatchID, UpdatedMerchantCardTokenID, AUResponseStatusID, PlatformResponseID, UpdatedCardExpMMYY);
        }

    }
}
