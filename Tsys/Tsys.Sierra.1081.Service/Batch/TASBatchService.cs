using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using Tsys.Sierra1081.Client;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Records;
using Tsys.Sierra1081.Records.ODG;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Batch
{
    public class TASBatchService : ITASBatchService, IDisposable
    {
        private ILogging _ServiceLog = new TASLogging();
       
        //repos
        private ITASBatchRepository _BatchRepo;

        private ITASTransactionRepository _TransRepo;

        private string _SMSTo;
        private string _SMSFrom;

        //transaction lists
        //one holds successful transactions and other one unsuccessful
        private List<long> _SuccessTransactionIds;
        private List<long> _FailedTransactionIds;

        private string _InValidResponse;

        private string _TsysHost;
        private int _Port;

        public TASBatchService(string connStr)
        {
            this.InitRepos(connStr);
            this.Load1052Parameters();
        }

        public TASBatchService(string connStr, ILogging log)
        {
            this._ServiceLog = log;

            this.InitRepos(connStr);
            this.Load1052Parameters();
        }

        public TASBatchService(ITASBatchRepository batchRepo, ITASTransactionRepository transRepo)
        {
            this._BatchRepo = batchRepo;
            this._TransRepo = transRepo;

            this.Load1052Parameters();
        }

        public TASBatchService(ITASBatchRepository batchRepo, ITASTransactionRepository transRepo, ILogging log)
        {
            this._ServiceLog = log;

            this._BatchRepo = batchRepo;
            this._TransRepo = transRepo;

            this.Load1052Parameters();
        }

        private void InitRepos(string connStr)
        {
            this._BatchRepo = new TASBatchRepository(connStr, this._ServiceLog);
            this._TransRepo = new TASTransactionRepository(connStr, this._ServiceLog);
        }

        private void Load1052Parameters()
        {
            //load values from app config if there are any
            if (ConfigurationManager.AppSettings["TASHostName"] != null)
            {
                this._TsysHost = ConfigurationManager.AppSettings["TASHostName"].ToString();
            }

            int port;

            if (ConfigurationManager.AppSettings["TASHostPort"] != null
                && int.TryParse(ConfigurationManager.AppSettings["TASHostPort"], out port))
            {
                this._Port = port;
            }

            this._ServiceLog.InfoFormat("TAS Host: {0}", this._TsysHost);
            this._ServiceLog.InfoFormat("TAS Port: {0}", this._Port);

            LoadConfig();
        }

        private void LoadConfig()
        {
            //load values from app config if there are any
            if (ConfigurationManager.AppSettings["SMSTo"] != null)
            {
                this._SMSTo = ConfigurationManager.AppSettings["SMSTo"].ToString();
            }

            //load values from app config if there are any
            if (ConfigurationManager.AppSettings["SMSFrom"] != null)
            {
                this._SMSFrom = ConfigurationManager.AppSettings["SMSFrom"].ToString();
            }

        }

        public void RunSettlement()
        {
            try
            {
                this._FailedTransactionIds = new List<long>();
                this._SuccessTransactionIds = new List<long>();

                this._ServiceLog.InfoFormat("Start retrieving Tsys batches with merchant information......");

                //retrieve all batches
                IEnumerable<ITASBatch> batches = this._BatchRepo.RetrieveAllBatches();

                this._ServiceLog.InfoFormat("Retrieved all the Tsys batches.");
                this._ServiceLog.InfoFormat("Total number of batches to settle : {0}", batches.Count());
                this._ServiceLog.InfoFormat("Loop through each batch and get transactions for the batch.");

                //loop through each batch for processing
                foreach (TASBatch batch in batches)
                {
                    //Clear the failed transactions after each batch so that we do not get the message when each batch is sent.
                    _FailedTransactionIds.Clear();

                    try
                    {
                        //retrieve all transactions associated with batch
                        IEnumerable<ITASTransaction> batchTrans = this._TransRepo.RetrieveBatchTransactions(batch.BatchID);

                        this._ServiceLog.InfoFormat("Retrieve all transactions for the Tsys batch, {0}.", batch.BatchID);
                        this._ServiceLog.InfoFormat("Total no. of transactions found for the Tsys batch [{0}] are {1}.", batch.BatchID, batchTrans.Count());

                        foreach (TASTransaction tran in batchTrans)
                        {
                            tran.Merchant = batch.Merchant;

                            TASTransaction Refundtran = null;
                            TASTransaction batchtran = null;

                            //when the transaction is credit transaction , we need to get the original transaction and use that data to settle the credit transaction.
                            if (tran.TransType == TransactionType.Refund)
                            {
                                tran.TransCode = TransactionCode.CreditReturn;
                                
                                Refundtran = this._TransRepo.GetTransaction(tran.OriginalTransID,true);
                              
                                //once we get the original transaction use that information for the credit transaction, replacing the credit amount and transaction code.
                                if (Refundtran != null)
                                {
                                    Refundtran.SettlementAmt = tran.SettlementAmt;
                                    Refundtran.Merchant = batch.Merchant;
                                    Refundtran.TransCode = GetTransCode(tran);

                                    string[] merchantData = Refundtran.MerchantData.Split('|');
                                    merchantData[0] = "9";

                                    Refundtran.MerchantData = string.Join("|", merchantData);
                                    Refundtran.SettleTransID = tran.TransID;
                                }
                                else
                                {
                                    this._ServiceLog.ErrorFormat("Could not retrieve the original transaction [OriginalID={0}] information for credit trans [ID={1}].", tran.OriginalTransID, tran.TransID);
                                }
                            }
                            else if (tran.TransTypeID == TransTypeID.CCReturnBlind || tran.TransTypeID == TransTypeID.CCCaptureOnly)
                            {
                                //blind credit  && capture transctions
                                tran.MerchantData = null;
                                tran.AVSResultCode = '0';
                                tran.TransactionIdentifier = "0";

                                string merchantData = "E|" + DateTime.Now.ToString("MMddyyHHmmss");
                                tran.MerchantData = merchantData;

                                if (string.IsNullOrWhiteSpace(tran.AuthCode))
                                {
                                    //this hardcoded value is ok and Tsys certification mentioned that it was safe to add
                                    //any dummy value for an auth code.
                                    tran.AuthCode = "V4444";
                                }
                            }


                            tran.TransCode = GetTransCode(tran);

                            //add batch transaction
                            batchtran = Refundtran == null ? tran : Refundtran;

                            string[] mData = batchtran.MerchantData.Split('|');

                            if (mData.Length > 1)
                            {
                                batchtran.LocalTransDate = new DateTime(int.Parse(mData[1].Substring(4, 2)), int.Parse(mData[1].Substring(0, 2)), int.Parse(mData[1].Substring(2, 2))).ToShortDateString();
                                batchtran.LocalTransTime = new DateTime(int.Parse(mData[1].Substring(4, 2)), int.Parse(mData[1].Substring(0, 2)), int.Parse(mData[1].Substring(2, 2)), int.Parse(mData[1].Substring(6, 2)), int.Parse(mData[1].Substring(8, 2)), int.Parse(mData[1].Substring(10, 2))).ToShortTimeString();
                            }

                            batch.AddTransaction(batchtran);

                            if (batchtran.IsLevel2 || batchtran.IsLevel3)
                                batch.IsLevel3 = true;
                        }

                        //if no transactions are found for the batch please ignore the batch and go for the next
                        if (batchTrans.Count() == 0)
                        {
                            this._ServiceLog.InfoFormat("No transactions were found for the Tsys batch [{0}].", batch.BatchID);

                            //add sms notification here...there should never be a batch with no transactions.
                            //developer will need to research this
                            CommonUtility.Email.SendEmail("Tsys Settlement Error", string.Format("No transactions to settle for the batch [ID: {0}]", batch.BatchID), this._SMSFrom, this._SMSTo);

                            continue;
                        }

                        int nextBatchId = this._BatchRepo.GetNextBatchNumber(RecordConstants.AUTHPLATFORM_UID);
                        batch.BatchNumber = nextBatchId;

                        this._ServiceLog.InfoFormat("Batch Number [{0}] generated to send for Tsys.", batch.BatchNumber);

                        this._ServiceLog.InfoFormat("Send the batch, {0} through 1052 connection.", batch.BatchID);
                        //at this point we're ready to initiate 1052 connection and send each trans to Tsys for settlement
                        BatchResponse response = this.SendBatch(batch);

                        //post processing logic here
                        this._ServiceLog.InfoFormat("Response received for the batch, {0}.", batch.BatchID);

                        //if the response is accepted (succesful) then update the transactions with batch settlement information
                        if (response.BatchStatus == BatchStatus._00ACCEPTED)
                        {
                            this._ServiceLog.InfoFormat("Batch, {0} is successful.", batch.BatchID);

                            // if successful tranctions are = 0 then send out SMS saying the batch is not settled as all the transactions failed in the batch.                            
                            if (this._SuccessTransactionIds.Count == 0)
                            {
                                this._ServiceLog.ErrorFormat("All transactions are failed for batch [ID: {0}].", batch.BatchID);

                                CommonUtility.Email.SendEmail("Tsys Settlement Error", string.Format("All transactions failed for the batch [ID: {0}]", batch.BatchID), this._SMSFrom, this._SMSTo);
                            }

                            //close the batch after it is settled only if the batch is accepted.
                            this._ServiceLog.InfoFormat("Closing the batch, {0}.", batch.BatchID);
                            CloseBatch(batch);

                        }
                        else
                        {
                            this._ServiceLog.ErrorFormat("Batch, {0} is DECLINED", batch.BatchID);

                            if (this._FailedTransactionIds.Count > 0)
                            {
                                //log failed transactions that did not batch
                                string transIds = string.Join(",", this._FailedTransactionIds);

                                this._ServiceLog.ErrorFormat("Batch [ID={0}] has transactions that failed to settled", batch.BatchID);
                                this._ServiceLog.ErrorFormat("Failed transaction IDs: {0}", transIds);

                                //sending SMS 
                                CommonUtility.Email.SendEmail("Tsys Settlement Error", string.Format("Settlement failed for batch [ID: {0}], Issue in TransID: {1}", batch.BatchID, transIds), this._SMSFrom, this._SMSTo);
                            }

                            // email here
                            EmailService.SendEmail(EmailService.EMAIL_SUBJECT + " - " + response.BatchStatus.ToString(), "there was an error in the following batch: " + batch.BatchID.ToString(), null, null);

                        }

                    }
                    catch (InvalidResponseException exc)
                    {
                        if (this._InValidResponse != null && this._InValidResponse.Length > 1)
                        {
                            this._ServiceLog.ErrorFormat("InvalidResponseException: Batch response is received before the trailer record is received.");
                            this._ServiceLog.ErrorFormat("InvalidResponseException: Batch response received: {0}", this._InValidResponse);
                        }

                        this._ServiceLog.ErrorFormat("InvalidResponseException: A {0} has occurred during batch transmission [BatchID={1}]: {2}", exc.GetType().Name, batch.BatchID, exc.Message);
                        this._ServiceLog.ErrorFormat("InvalidResponseException: Stack Trace: {0}", exc.StackTrace);

                        CommonUtility.Email.SendEmail("Tsys Settlement Failed", string.Format("Invalid Tsys Response data for batch [ID={0}]. Message: [{1}], ErrorCode: [{2}]", batch.BatchID, exc.Message, exc.ErrorCode), this._SMSFrom, this._SMSTo);
                    }
                    catch (TsysClientException ex)
                    {
                        //this batch failed
                        this._ServiceLog.ErrorFormat("A TsysClientException has occurred while processing batch [ID={0}]: {1}", batch.BatchID, ex.Message);
                        this._ServiceLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                        CommonUtility.Email.SendEmail("Tsys Settlement Failed", string.Format("An Exception has occurred while sending request to Tsys for batch [ID={0}] settlement. Message: [{1}], ErrorCode: [{2}]", batch.BatchID, ex.Message, ex.ErrorCode), this._SMSFrom, this._SMSTo);
                    }
                    catch (TASException ex)
                    {
                        //no need of sms here as we are logging the exceptions for helping us debug the issue 
                        this._ServiceLog.ErrorFormat("A Tsys repository exception has occurred while processing batch [ID={0}]: {1}", batch.BatchID, ex.Message);
                        this._ServiceLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                        this._ServiceLog.ErrorFormat("TASException for Batch [ID={0}]: ErrorCode = [{1}], ErrorMessage = [{2}", batch.BatchID, ex.ErrorCode, ex.Message);

                        CommonUtility.Email.SendEmail(string.Format("Tsys Settlement Failed for Batch [ID={0}]", batch.BatchID), string.Format("Message: {0}, ErrorCode: {0}", ex.Message, ex.ErrorCode), this._SMSFrom, this._SMSTo);
                    }
                    catch (Exception ex)
                    {
                        this._ServiceLog.ErrorFormat("A {0} has occurred while processing batch [ID={1}]: {2}", ex.GetType().Name, batch.BatchID, ex.Message);
                        this._ServiceLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                        CommonUtility.Email.SendEmail("Tsys Settlement Failed", string.Format("An Exception has occurred while batch [ID: {0}] settlement: {1}", batch.BatchID, ex.Message), this._SMSFrom, this._SMSTo);
                    }
                }

                if (batches.Count() == 0)
                {
                    this._ServiceLog.InfoFormat("No Batches to Settle.");
                }
            }
            catch (Exception ex)
            {
                //define custom exceptions above this line
                //handle general exception here 
                _ServiceLog.ErrorFormat("An Exception has occurred during Batch Settlement: {0}", ex.Message);
                _ServiceLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                EmailService.Email("Tsys Settlement Exception during batch processing", ex, null, null);
            }
        }

        private TransactionCode GetTransCode(TASTransaction tran)
        {
            if (tran.TransTypeID == TransTypeID.CCReturn || tran.TransTypeID == TransTypeID.CCReturnBlind)
            {
                return TransactionCode.CreditReturn;
            }
            else if (tran.Merchant.Classification == Merchants.MerchantClassification.MOTO || tran.Merchant.Classification == Merchants.MerchantClassification.ECOMMERCE)
            {
                return TransactionCode.PurchaseCNP;
            }
            else
            {
                return TransactionCode.Purchase;
            }

        }

        private void CloseBatch(TASBatch batch)
        {
            //After the batch response is received with out any exceptions ,we need to close the batch
            //update the batch status to closed.
            this._BatchRepo.CloseBatch(batch.BatchID, batch.Merchant.ZID);
            this._ServiceLog.InfoFormat("Transactions of the batch [ID={0}] are settled and batch is closed", batch.BatchID);
        }

        private BatchResponse SendBatch(ITASBatch batch)
        {
            byte[] resp;
            string reqStr;
            BatchResponse batchResp = new BatchResponse();

            TrailerRecord trailer = new TrailerRecord(batch.IsLevel3);
            trailer.TR_05BatchTransmissionDate = DateTime.Now;
            trailer.TR_06BatchNumber = batch.BatchNumber;

            //init connection
            using (TsysClient proxy = new Tsys1081Client(this._TsysHost, this._Port, true, this._ServiceLog))
            {
                proxy.Connect();

                //generate and send header
                HeaderRecord head = new HeaderRecord(batch);
              
                reqStr = head.BuildRecord(false);

                this._ServiceLog.InfoFormat("Sending header record: {0}", reqStr);
                resp = proxy.SendRequest(reqStr);

                this._ServiceLog.InfoFormat("Response received for header record: {0}", Encoding.UTF8.GetString(resp));

                ValidateResponse(resp, 1, Tsys1081Client.ACK);

                //send parameter
                ParameterRecord param = new ParameterRecord(batch);
                reqStr = param.BuildRecord(false);

                this._ServiceLog.InfoFormat("Sending parameter record: {0}", reqStr);
                resp = proxy.SendRequest(reqStr);

                this._ServiceLog.InfoFormat("Response received for parameter record: {0}", Encoding.UTF8.GetString(resp));

                ValidateResponse(resp, 1, Tsys1081Client.BEL);

                bool expectACK = true;

                //send detail records                
                foreach (ITASTransaction tran in batch.Transactions)
                {
                    try
                    {
                        DetailRecord detail = this.GetDetailCardRecord(tran);
                        reqStr = detail.BuildRecord(false);

                        //to mask credit card number in this format *************nnnn I'm adding the string format of detail record to logs
                        this._ServiceLog.InfoFormat("Sending detail record, TransID: {0}, Request: {1}", tran.SettleTransID.ToString(), detail.ToString());
                        resp = proxy.SendRequest(reqStr);

                        this._ServiceLog.InfoFormat("Response received for detail record: {0}", Encoding.UTF8.GetString(resp));

                        ValidateResponse(resp, 1, expectACK ? Tsys1081Client.ACK : Tsys1081Client.BEL);

                        expectACK = !expectACK;

                        if (tran.IsLevel3)
                        {
                            //need to send lint item record
                            foreach (Level3LineItem l3Item in tran.Level3LineItems)
                            {
                                reqStr = l3Item.BuildRecord(false);

                                this._ServiceLog.InfoFormat("Sending L3 line item record: {0}", reqStr);

                                resp = proxy.SendRequest(reqStr);

                                this._ServiceLog.InfoFormat("Response received for line item record: {0}", Encoding.UTF8.GetString(resp));

                                ValidateResponse(resp, 1, expectACK ? Tsys1081Client.ACK : Tsys1081Client.BEL);

                                expectACK = !expectACK;
                            }
                        }

                        trailer.AddTransaction(tran);

                        _SuccessTransactionIds.Add(tran.SettleTransID);

                    }
                    catch (InvalidResponseException exc)
                    {
                        _FailedTransactionIds.Add(tran.SettleTransID);

                        if (resp.Length > 1)
                        {
                            this._ServiceLog.ErrorFormat("InvalidResponseException: Batch response is received before the trailer record is received.");
                            this._ServiceLog.ErrorFormat("InvalidResponseException: Batch response received: {0}", Encoding.UTF8.GetString(resp));
                        }

                        this._ServiceLog.ErrorFormat("InvalidResponseException: A {0} has occurred while processing transaction [ID={1}], [BatchID={2}]: {3}", exc.GetType().Name, tran.SettleTransID, batch.BatchID, exc.Message);
                        this._ServiceLog.ErrorFormat("InvalidResponseException: Stack Trace: {0}", exc.StackTrace);

                        //Disconnect and break if there is a failure.
                        proxy.Disconnect();
                        break;

                    }
                    catch (TimeoutException tex)
                    {
                        _FailedTransactionIds.Add(tran.SettleTransID);

                        this._ServiceLog.ErrorFormat("Time Out Exception : A {0} has occurred while processing transaction [ID={1}], [BatchID={2}]: {3}", tex.GetType().Name, tran.SettleTransID, batch.BatchID, tex.Message);
                        this._ServiceLog.ErrorFormat("Time Out Exception : Stack Trace: {0}", tex.StackTrace);

                        //Disconnect and break if there is a failure.
                        proxy.Disconnect();
                        break;
                    }
                    //catch custom exception to log and send SMS
                    catch (Exception ex)
                    {
                        _FailedTransactionIds.Add(tran.SettleTransID);

                        this._ServiceLog.ErrorFormat("A {0} has occurred while processing transaction [ID={1}], [BatchID={2}]: {3}", ex.GetType().Name, tran.SettleTransID, batch.BatchID, ex.Message);
                        this._ServiceLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                        //Disconnect and break if there is a failure.
                        proxy.Disconnect();
                        break;
                    }

                }

                if (_FailedTransactionIds.Count == 0)
                {
                    //send trailer
                    reqStr = trailer.BuildRecord(true);

                    this._ServiceLog.InfoFormat("Sending trailer record: {0}", reqStr);

                    resp = proxy.SendRequest(reqStr);

                    //parse batch response
                    string rawResp = Encoding.UTF8.GetString(resp);

                    batchResp.ParseResponse(rawResp);

                    //perform actions based on the batch response stats

                    this._ServiceLog.InfoFormat("Response received for trailer record: {0}", rawResp);

                    //send ack

                    this._ServiceLog.InfoFormat("Send ACK as request to indicate the server that Response is received.");
                    resp = proxy.SendRequest(new byte[] { Tsys1081Client.ACK });


                    this._ServiceLog.InfoFormat("EOT response is expected. End of Transmission.");
                    ValidateResponse(resp, 1, Tsys1081Client.EOT);

                    //end transmission
                    this._ServiceLog.InfoFormat("Disconnect from server for the batch, {0}", batch.BatchID.ToString());

                    proxy.Disconnect();
                }

                else
                {
                    //Fail the batch even if one transaction fails. I am doing this so that it is easy to rerun the batch when a failure happens.
                    batchResp = new BatchResponse();
                    batchResp.BatchStatus = BatchStatus._10UNKNOWN;
                }

            }

            return batchResp;
        }

        private void ValidateResponse(byte[] response, int expectedRespLen, byte expectedResp)
        {
            if (response.Length != expectedRespLen)
            {
                this._InValidResponse = Encoding.UTF8.GetString(response);

                //invalid response received
                throw new InvalidResponseException(string.Format("Invalid response length received: Expecting length of {0} but got a length of {1}", expectedRespLen, response.Length), 186001);
            }

            if (response[0] != expectedResp)
            {
                //throw exception, we didnt get the expected response we wanted
                throw new InvalidResponseException(string.Format("Invalid response received: Expecting {0} but got a length of {1}", expectedResp, response[0]), 186000);
            }
        }

        private DetailRecord GetDetailCardRecord(ITASTransaction tran)
        {
            DetailRecord record;

            switch (tran.CardType)
            {
                case CardType.CT_306_VISA_04_16:
                    record = new DetailVisaRecord(tran);
                    break;

                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                case CardType.CT_315_MasterCard_07_16:
                    record = new DetailMasterCardRecord(tran);
                    break;

                case CardType.CT_307_AMEX_03_15:
                    record = new DetailAmericanExpressRecord(tran);
                    break;

                case CardType.CT_302_Discover_06_16:
                    record = new DetailDiscoverRecord(tran);
                    break;

                default:
                    record = new DetailRecord(tran);
                    break;

            }

            return record;
        }

        public void Dispose()
        {
            try
            {
                this._BatchRepo.Dispose();
                this._TransRepo.Dispose();
            }
            catch
            {
                //suppress exception, i mean we're just cleaning up here
            }
        }
    }
}
