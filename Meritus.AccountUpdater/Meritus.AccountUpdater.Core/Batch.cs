using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AccountUpdater.Logging;
using Meritus.AccountUpdater.Records;
using Meritus.AccountUpdater.BridgePay;

namespace Meritus.AccountUpdater
{
    public class Batch : IBatch
    {
        private List<CardAccount> _CardAccounts = new List<CardAccount>();
        public int BatchID { get; set; }
        public int FileTraceNumber { get; set; }
        public BatchStatus Status { get; set; }
        public bool IsRequestBatch { get; set; }
        public IEnumerable<CardAccount> CardAccounts
        {
            get
            {
                return this._CardAccounts;
            }
        }
        public string HeaderName { get; set; }
        public string HeaderMerchantNumber { get; set; }
        public string TraceNumber { get; set; }
        public char SystemIndicator { get; set; }
        public bool TestMode { get; set; }
        public string AcquirerBin { get; set; }
        public string ICA { get; set; }
        public string PID { get; set; }
        public char MailboxID { get; set; }
        public string ProcessorName { get; set; }
        protected const string _FileType = "CAU";
        private ILog _Log = new Log();

        public Batch()
        {
            // init defaults
            this.BatchID = 0;
            this.FileTraceNumber = 0;
            this.Status = BatchStatus.NotInitialized;
            this.IsRequestBatch = true;

            //variables for header and footer record
            this.HeaderName = "";
            this.HeaderMerchantNumber = "";
            this.TraceNumber = "";
            this.SystemIndicator = 'N';
            this.TestMode = false;

            //variables for visa, mc and discover card info
            this.AcquirerBin = "";
            this.ICA = "";
            this.PID = "";
            this.MailboxID = 'W';
            this.ProcessorName = "";
        }

        public Batch(ILog myLog) : this()
        {
            this._Log = myLog;
        }

        public void AddAccountUpdate(CardAccount account)
        {
            this._CardAccounts.Add(account);
        }

        /// <summary>
        /// build the request string to be sent to FDR
        /// </summary>
        /// <returns></returns>
        public string ToRequestString()
        {
            StringBuilder sb = new StringBuilder();

            int recordCount = 0;

            //first build the header record
            Header hdr = new Header()
            {
                FileTraceNumber = this.FileTraceNumber.ToString(),
                MerchantName = this.HeaderName,
                MerchantNumber = this.HeaderMerchantNumber,
                TestMode = this.TestMode
            };

            sb.AppendLine(hdr.GetRecordString());
            recordCount++;

            //provide card information
            if (this.CardAccounts.Count(p => p.Card == CardType.Visa) > 0)
            {
                VisaInfo visa = new VisaInfo(this.AcquirerBin, this.ProcessorName);
                sb.AppendLine(visa.GetRecordString());
                recordCount++;
            }

            if (this.CardAccounts.Count(p => p.Card == CardType.MasterCard) > 0)
            {
                MasterCardInfo mc = new MasterCardInfo(this.ICA, this.ProcessorName);
                sb.AppendLine(mc.GetRecordString());
                recordCount++;
            }

            if (this.CardAccounts.Count(p => p.Card == CardType.Discover) > 0)
            {
                DiscoverInfo ds = new DiscoverInfo(this.PID, this.MailboxID, this.ProcessorName);
                sb.AppendLine(ds.GetRecordString());
                recordCount++;
            }

            //get all distinct merchant numbers. the linq query goes as follows:
            //1. group by merchant number
            //2. select the first CardAccount object from each group and return the merchant number
            //3. convert the results to list of string
            List<string> merchantNumbers = this.CardAccounts.GroupBy(p => p.MerchantNumber).Select(g => g.First().MerchantNumber).ToList<string>();

            foreach (string merchantNumber in merchantNumbers)
            {
                //get all card updates
                List<CardAccount> accounts = this.CardAccounts.Where(p => p.MerchantNumber == merchantNumber).ToList<CardAccount>();

                //create the summary record for the merchant
                Summary summary = new Summary(accounts, accounts[0].MerchantName, accounts[0].MerchantNumber, accounts[0].DiscoverSE);

                //write out all the merchant's account update request
                sb.AppendLine(summary.GetRecordString());

                recordCount += accounts.Count + 1;
            }

            //write footer record
            Footer ftr = new Footer()
            {
                MerchantName = this.HeaderName,
                MerchantNumber = this.HeaderMerchantNumber,
                RecordCount = recordCount + 1
            };

            sb.Append(ftr.GetRecordString());

            return sb.ToString();
        }

        public string ToBridgePayRequestString()
        {
            StringBuilder sb = new StringBuilder();
            int recordCount = 0;
            BridgePayInput bridgePayInput;

            foreach (CardAccount card in this.CardAccounts)
            {
                bridgePayInput = new BridgePayInput(card.CardNumber, card.CardExp, card.BatchRecordID.ToString(), card.BatchID.ToString());

                sb.AppendLine(bridgePayInput.GetRecordString());

                recordCount += 1;
            }

            return sb.ToString();
        }
    }
}
