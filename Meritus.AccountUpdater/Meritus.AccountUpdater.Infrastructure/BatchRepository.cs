using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AccountUpdater;
using Meritus.AccountUpdater.Logging;
using Meritus.AccountUpdater.Records;
using DBConn;

namespace Meritus.AccountUpdater
{
    public class BatchRepository : IBatchRespository
    {

        private ILog _Log = new Log();

        public BatchRepository()
        {

        }

        public BatchRepository(ILog log)
            : this()
        {
            this._Log = log;
        }

        /// <summary>
        /// creates an AU batch. This method will run account update records for entries
        /// from the customer vault, recurring rules and declined transactions for AU
        /// subscribed merchants
        /// </summary>
        public void CreateBatch()
        {
            this._Log.Info("Creating AU batch......");

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_BatchProcess";
            cmd.CommandType = CommandType.StoredProcedure;

            //create a batch can take more than the default timeout so we need
            //to set it to indefinite so that the batch process can complete
            cmd.CommandTimeout = 0;

            Connection.ExecuteSQL(cmd, Connection.ConnectStringTransDB());

            this._Log.Info("AU batch created.");
        }

        /// <summary>
        /// gets first available open batch. (note: there may be more. like suppose we tried to send, but FDR was down, so the next day, we send 2 )
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Batch> GetRequestBatches()
        {
            //load the current batch from the database
            IEnumerable<Batch> b = this.LoadOpenBatches();

            return b;
        }

        public Batch GetResponseBatch(string response)
        {
            Batch resp = new Batch();

            string[] myfile = response.Split(Environment.NewLine.ToCharArray());

            List<CardAccount> liCA = new List<CardAccount>();

            for (int i = 0; i < myfile.Length; i++)
            {
                //string line = myfile[i].Trim();
                string line = myfile[i];    // DO NOT TRIM

                if (!string.IsNullOrWhiteSpace(line) && line.Length > 2)
                {
                    long templong = 0;

                    string RetTranCode = line.Substring(0, 2);

                    switch (RetTranCode)
                    {
                        case "00": // file header record
                            // ignore

                            int trace_number = Convert.ToInt32(line.Substring(62 - 1, 3));

                            DateTime date_created;
                            DateTime.TryParse(string.Format("{0}/{1}/{2}", line.Substring(46 - 1, 2), line.Substring(48 - 1, 2), DateTime.Now.Year.ToString()), out date_created);

                            BatchRepository br = new BatchRepository();

                            // the date in the FILE must match the Date in AUBatch.DateCreated.
                            resp.BatchID = br.GetBatchByTraceNumber(trace_number, date_created);

                            break;

                        case "01": // card type information record
                            // ignore
                            break;

                        case "C1": // detail record

                            string retAssociationThatResponded = line.Substring(24 - 1, 1);

                            CardAccount ca = new CardAccount();
                            ca.BatchRecordID = long.TryParse(line.Substring(46 - 1, 13), out templong) ? templong : 0;

                            ca.CardNumber = line.Substring(4 - 1, 16);
                            ca.CardExp = line.Substring(20 - 1, 4);

                            ca.UpdatedCardNumber = line.Substring(25 - 1, 16);
                            ca.UpdatedCardExp = line.Substring(41 - 1, 4);

                            ca.ResponseCode = line.Substring(60 - 1, 6);
                            ca.ClosedAccount = (line.Substring(66 - 1, 1) == "C") ? true : false;// C == Account closed (Visa only)

                            ca.BatchID = resp.BatchID;

                            resp.AddAccountUpdate(ca);

                            break;

                        case "60": // optional visa/mc/discover record

                            break;

                        case "70": // summary record

                            break;

                        case "80": // file trailer record

                            break;

                        case "NG":  // handle batch reject
                            string merchantName = line.Substring(3, 25).Trim();
                            string merchantNumber = line.Substring(28, 12).Trim();
                            string rejectReason = line.Substring(44, 22).Trim();

                            throw new AUException(string.Format("Batch rejected for '{0}' [Merchant Number={1}]: {2}", merchantName, merchantNumber, rejectReason), AUExceptionErrorCode.BatchRejected);

                        default:
                            throw new AUFormatException(string.Format("Invalid Tran Code [{0}]", RetTranCode), AUFormatErrorCode.GeneralError);
                    }

                }

            }

            return resp;
        }

        public Batch GetBridgePayResponseBatch(string response)
        {
            Batch resp = new Batch();

            string[] myfile = response.Split(Environment.NewLine.ToCharArray());

            List<CardAccount> liCA = new List<CardAccount>();

            for (int i = 0; i < myfile.Length; i++)
            {
                string line = myfile[i].Trim();
                if (!String.IsNullOrEmpty(line)) // DO NOT TRIM
                {
                    List<String> values = line.Split('|').ToList();

                    

                    CardAccount ca = new CardAccount();

                    ca.BatchRecordID = Convert.ToInt32(values[1]);
                    ca.CardNumber = values[2].ToString();
                    ca.CardExp = values[4].ToString();
                    ca.ResponseCode = values[5].ToString();
                    ca.UpdatedCardNumber = values[6].ToString();
                    ca.UpdatedCardExp = values[7].ToString();
                    ca.NewLastFour = values[8].ToString();
                    ca.NewCardFirstDigit = values[9].ToString();
                    ca.BatchID = Convert.ToInt32(values[10]);
                    resp.BatchID = ca.BatchID;
                    resp.AddAccountUpdate(ca);
                }
            }

            return resp;
        }

        public int GetBatchByTraceNumber(int trace_number, DateTime date_created)
        {
            int batch_id = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_GetBatchByTraceNumber";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TraceNumber", trace_number);
            cmd.Parameters.AddWithValue("@DateCreated", date_created);

            DataTable dt = DBConn.Connection.GetDataTable(cmd, DBConn.Connection.ConnectStringTransDB());

            if (dt != null && dt.Rows.Count == 1)
            {
                batch_id = Convert.ToInt32(dt.Rows[0]["AUBatchID"]);
            }

            return batch_id;
        }

        /// <summary>
        /// processes
        /// </summary>
        /// <param name="respBatch"></param>
        /// <returns></returns>
        public List<UpdateError> ProcessBatchAU(Batch respBatch)
        {
            //keeps track of rows that failed and threw exceptions. this doesn't guarantee we won't have issues
            //much of the logic to process the card account update is stored in the sp_AU_UpdatePaymentTokenResponse
            //so we need to be critical of sp_AU_UpdatePaymentTokenResponse and monitor it for bugs and logical
            //errors during beta testing
            List<UpdateError> errors = new List<UpdateError>();

            if (respBatch != null && respBatch.CardAccounts != null)
            {
                foreach (CardAccount ca in respBatch.CardAccounts)
                {
                    if (!string.IsNullOrEmpty(ca.UpdatedCardNumber.Trim()))
                    {
                        eResponseStatus respStatus = eResponseStatus.NotInitialized;

                        try
                        {
                            Hashtable prms = new Hashtable();
                            prms.Add("@AUBatchID", ca.BatchID);
                            prms.Add("@AUBatchRecordID", ca.BatchRecordID);
                            prms.Add("@UpdatedCardNumber", ca.UpdatedCardNumber);
                            prms.Add("@UpdatedCardExp", ca.UpdatedCardExp);

                            switch (ca.ResponseCode.ToUpper())
                            {
                                case "UPDATE":
                                    respStatus = eResponseStatus.UPDATE;
                                    break;
                                case "EXPIRY":
                                    respStatus = eResponseStatus.EXPIRY;
                                    break;
                                case "CONTAC":
                                    respStatus = eResponseStatus.CONTAC;
                                    break;
                                case "**04NS":
                                    respStatus = eResponseStatus.AA04NS;
                                    break;
                                case "**05NS":
                                    respStatus = eResponseStatus.AA05NS;
                                    break;
                                case "**06NS":
                                    respStatus = eResponseStatus.AA06NS;
                                    break;
                                case "**11NS":
                                    respStatus = eResponseStatus.AA11NS;
                                    break;
                                case "**12NS":
                                    respStatus = eResponseStatus.AA12NS;
                                    break;
                                case "**19NS":
                                    respStatus = eResponseStatus.AA19NS;
                                    break;
                                case "**30NS":
                                    respStatus = eResponseStatus.AA30NS;
                                    break;
                            }

                            prms.Add("@AUResponseStatusID", respStatus.GetHashCode());
                            prms.Add("@OriginalCardNumber", ca.CardNumber);
                            prms.Add("@OriginalCardExp", ca.CardExp);

                            this.UpdateAUCardToken(prms);
                        }
                        catch (Exception ex)
                        {
                            errors.Add(new UpdateError(new ResponseException(ex.Message, RespErrorCode.UpdateError))
                            {
                                BatchID = ca.BatchID,
                                BatchRecordID = ca.BatchRecordID,
                                ResponseStatus = respStatus,
                                CardNumber = ca.CardNumberMask,
                                CardExp = ca.CardExp,
                                UpdatedCardNumber = ca.UpdatedCardNumberMask,
                                UpdatedCardExp = ca.UpdatedCardExp
                            });
                        }
                    }
                }
            }

            return errors;
        }

        /// <summary>
        /// processes
        /// </summary>
        /// <param name="respBatch"></param>
        /// <returns></returns>
        public List<UpdateError> ProcessBridgePayBatchAU(Batch respBatch)
        {
            //keeps track of rows that failed and threw exceptions. this doesn't guarantee we won't have issues
            //much of the logic to process the card account update is stored in the sp_AU_UpdatePaymentTokenResponse
            //so we need to be critical of sp_AU_UpdatePaymentTokenResponse and monitor it for bugs and logical
            //errors during beta testing
            List<UpdateError> errors = new List<UpdateError>();

            if (respBatch != null && respBatch.CardAccounts != null)
            {
                foreach (CardAccount ca in respBatch.CardAccounts)
                {
                    //if (!string.IsNullOrEmpty(ca.UpdatedCardNumber.Trim()))
                    //{
                        eBridgePayResponseStatus respStatus = eBridgePayResponseStatus.NotInitialized;

                        try
                        {
                            Hashtable prms = new Hashtable();
                            prms.Add("@AUBatchID", ca.BatchID);
                            prms.Add("@AUBatchRecordID", ca.BatchRecordID);
                            prms.Add("@UpdatedCardNumber", ca.UpdatedCardNumber);
                            prms.Add("@UpdatedCardExp", ca.UpdatedCardExp);
                            prms.Add("@OriginalCardNumber", ca.CardNumber);
                            prms.Add("@OriginalCardExp", ca.CardExp);

                            switch (ca.ResponseCode.ToUpper())
                            {
                                case "NEW":
                                    respStatus = eBridgePayResponseStatus.NEW;
                                    prms.Add("@AUResponseStatusID", respStatus.GetHashCode());
                                    this.UpdateAUCardToken(prms);
                                    break;
                                case "CLOSED":
                                    respStatus = eBridgePayResponseStatus.CLOSED;
                                    break;
                                case "EXPUPDATE":
                                    respStatus = eBridgePayResponseStatus.EXPUPDATE;
                                    prms.Add("@AUResponseStatusID", respStatus.GetHashCode());
                                    this.UpdateAUCardToken(prms);
                                    break;
                                case "NOCHANGE":
                                    respStatus = eBridgePayResponseStatus.NOCHANGE;
                                    break;
                                case "NOMATCH":
                                    respStatus = eBridgePayResponseStatus.NOMATCH;
                                    break;
                                case "NOTPART":
                                    respStatus = eBridgePayResponseStatus.NOTPART;
                                    break;
                                case "UNK-MATCH":
                                    respStatus = eBridgePayResponseStatus.UNKMATCH;
                                    break;
                                case "UNK-PART":
                                    respStatus = eBridgePayResponseStatus.UNKPART;
                                    break;
                                case "UNK-NOMATCH":
                                    respStatus = eBridgePayResponseStatus.UNKNOMATCH;
                                    break;
                                case "ERR-101":
                                    respStatus = eBridgePayResponseStatus.ERR101;
                                    break;
                                case "ERR-103":
                                    respStatus = eBridgePayResponseStatus.ERR103;
                                    break;
                                case "ERR-104":
                                    respStatus = eBridgePayResponseStatus.ERR104;
                                    break;
                                case "ERR-122":
                                    respStatus = eBridgePayResponseStatus.ERR122;
                                    break;
                                case "CONTACT":
                                    respStatus = eBridgePayResponseStatus.CONTACT;
                                    break;
                                case "NOTSENT":
                                    respStatus = eBridgePayResponseStatus.NOTSENT;
                                    break;
                            }

                            if (!prms.ContainsKey("@AUResponseStatusID"))
                            {
                                prms.Add("@AUResponseStatusID", respStatus.GetHashCode());
                            }
                            this.UpdateAUBatchRecord(prms);
                            
                        }
                        catch (Exception ex)
                        {
                            errors.Add(new UpdateError(new ResponseException(ex.Message, RespErrorCode.UpdateError))
                            {
                                BatchID = ca.BatchID,
                                BatchRecordID = ca.BatchRecordID,
                                BridgePayResponseStatus = respStatus,
                                CardNumber = ca.CardNumberMask,
                                CardExp = ca.CardExp,
                                UpdatedCardNumber = ca.UpdatedCardNumberMask,
                                UpdatedCardExp = ca.UpdatedCardExp
                            });
                        }
                   // }
                }
            }

            return errors;
        }

        public int InsertAUTransaction(long trans_id)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_InsertAURebill";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TransID", trans_id);

            int rowcount = DBConn.Connection.ExecuteSQL(cmd, DBConn.Connection.ConnectStringTransDB());

            return rowcount;
        }

        public void UpdateAUCardToken(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_UpdatePaymentTokenResponse";
            cmd.CommandType = CommandType.StoredProcedure;

            DBConn.Connection.AppendParamters(cmd, prms);

            DBConn.Connection.ExecuteSQL(cmd, DBConn.Connection.ConnectStringTransDB());
        }

        public void UpdateAUBatchRecord(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_UpdateAUBatchRecord";
            cmd.CommandType = CommandType.StoredProcedure;

            DBConn.Connection.AppendParamters(cmd, prms);

            DBConn.Connection.ExecuteSQL(cmd, DBConn.Connection.ConnectStringTransDB());
        }

        private IEnumerable<Batch> LoadOpenBatches()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_SelectOpenBatch";
            cmd.CommandType = CommandType.StoredProcedure;

            Dictionary<int, Batch> batches = new Dictionary<int, Batch>();

            DataTable dt = DBConn.Connection.GetDataTable(cmd, DBConn.Connection.ConnectStringTransDB());

            if (dt != null && dt.Rows.Count > 0)
            {
                CardAccountRepository car = new CardAccountRepository();

                foreach (DataRow dr in dt.Rows)
                {
                    int batchID = Convert.ToInt32(dr["AUBatchID"]);

                    if (!batches.ContainsKey(batchID))
                    {
                        Batch req = new Batch();

                        req.BatchID = batchID;
                        req.FileTraceNumber = Convert.ToInt32(dr["FileTraceNumber"]);

                        batches.Add(batchID, req);

                        this._Log.InfoFormat("AU Batch [ID={0}] added.", batchID);
                    }

                    batches[batchID].AddAccountUpdate(car.FillCardAccount(dr));
                }
            }

            return batches.Values;
        }

        public int UpdateBatch(int BatchID, BatchStatus NewBS)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_UpdateBatch";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AUBatchID", BatchID);
            cmd.Parameters.AddWithValue("@AUBatchStatusID", (int)NewBS);

            int rowcount = DBConn.Connection.ExecuteSQL(cmd, DBConn.Connection.ConnectStringTransDB());

            return rowcount;
        }

        public int UpdateBatchRecord(long AUBatchRecordID, int AUBatchID, long UpdatedMerchantCardTokenID, eResponseStatus AUResponseStatusID, int PlatformResponseID, string UpdatedCardExpMMYY)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_UpdateBatchRecord";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AUBatchRecordID", AUBatchRecordID);
            cmd.Parameters.AddWithValue("@AUBatchID", AUBatchID);
            cmd.Parameters.AddWithValue("@UpdatedMerchantCardTokenID", UpdatedMerchantCardTokenID);
            cmd.Parameters.AddWithValue("@AUResponseStatusID", (int)AUResponseStatusID);
            cmd.Parameters.AddWithValue("@ResponseDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@PlatformResponseID", PlatformResponseID);
            cmd.Parameters.AddWithValue("@UpdatedCardExpMMYY", UpdatedCardExpMMYY);

            int rowcount = DBConn.Connection.ExecuteSQL(cmd, DBConn.Connection.ConnectStringTransDB());

            return rowcount;
        }
    }
}
