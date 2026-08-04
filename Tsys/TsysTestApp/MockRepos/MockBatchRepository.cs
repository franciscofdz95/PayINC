using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Batch;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Merchants;

namespace TsysTestApp.MockRepos
{
    class MockBatchRepository: ITASBatchRepository
    {

        private ILogging _Log = new TASLogging();


        public MockBatchRepository()
        {

        }

        public MockBatchRepository(ILogging log)
        {
            this._Log = log;
        }

        public IEnumerable<ITASBatch> RetrieveBatches()
        {
            List<ITASBatch> batches = new List<ITASBatch>();

            //generate random batch id
            Random random = new Random();
            int batchId = random.Next(100, 999);

            //mock up that batch up!
            ITASBatch batch = new TASBatch(this._Log)
            {
                BatchID = batchId,
                Merchant = new TASMerchant()
                {
                    AcquirerBin = "999995",
                    AgentBank = "000000",
                    AgentChain = "111111",
                    MerchantNumber = "888000001521",
                    StoreNumber = "5999",
                    TerminalNumber = "1515",
                    CountryCode = "840",
                    BusinessState = "CA",
                    BusinessCity = "2222222222",
                    MerchantName = "PAYSAFE",
                    SicCode = "5999",
                    Classification = MerchantClassification.ECOMMERCE,
                    MerchantLocationNumber = "00001",
                    TID = "71133433",
                    BusinessPostalCode = "92606"
                }
            };

            batches.Add(batch);

            this._Log.InfoFormat("Batches retrieved: {0}", batches.Count);

            return batches;
        }

        public void Dispose()
        {

        }

        public IEnumerable<ITASBatch> RetrieveAllBatches()
        {
            throw new NotImplementedException();
        }

        public void CloseBatch(int batchId, int merchantId)
        {
            throw new NotImplementedException();
        }

        public int GetNextBatchNumber(string authplatformUID)
        {
            throw new NotImplementedException();
        }
    }
}
