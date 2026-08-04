using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Merchants;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Batch
{
    public class TASBatchRepository : TASRepository, ITASBatchRepository
    {
        private static ILogging _TASBatchLog = new TASLogging();

        public TASBatchRepository(string connStr)
            : base(connStr)
        {

        }

        public TASBatchRepository(string connStr, ILogging log)
            : base(connStr, log)
        {
            _TASBatchLog = log;
        }

        /// <summary>
        /// Updates the batches from open to inprogess and then returns all the batches
        /// </summary>
        /// <param name="AUTHPLATFORM_UID"></param>
        /// <returns></returns>
        public IEnumerable<ITASBatch> RetrieveAllBatches()
        {
            List<TASBatch> batches = new List<TASBatch>();

            try
            {
                // Fady Massoud  12-20-2017
                // TEST - ECI indicator testing on stage pointing to live by Chandra.
                //using (SqlCommand cmd = new SqlCommand("zsp_Tsys_SearchBatchesForSettlement", this._DbConnection))
                using (SqlCommand cmd = new SqlCommand("sp_Tsys_SearchBatchesForSettlement", this._DbConnection))
                {
                    _TASBatchLog.Info("Loading all batches......");

                    cmd.CommandTimeout = 0;
                    TASBatch batch = new TASBatch();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.HasRows)
                        {
                            batches = new List<TASBatch>();

                            while (rdr.Read())
                            {
                                batch = new TASBatch(_TASBatchLog);

                                batch.BatchID = int.Parse(rdr["BatchID"].ToString());
                                batch.Merchant = new TASMerchant();

                                batch.Merchant.BusinessDBAName = rdr["BusinessDBAName"].ToString();
                                batch.Merchant.MerchantKey = rdr["MerchantKey"].ToString();
                                batch.Merchant.TerminalNumber = rdr["Tsys_TerminalNumber"].ToString();
                                batch.Merchant.AcquirerBin = rdr["Tsys_AcquirerBin"].ToString();
                                batch.Merchant.AgentBank = rdr["Tsys_AgentBank"].ToString();
                                batch.Merchant.AgentChain = rdr["Tsys_AgentChain"].ToString();
                                batch.Merchant.MerchantNumber = rdr["Tsys_MerchantNumber"].ToString();
                                batch.Merchant.StoreNumber = rdr["Tsys_StoreNumber"].ToString();
                                batch.Merchant.ZID = int.Parse(rdr["MerchantID"].ToString());
                                batch.Merchant.BusinessCity = rdr["BusinessCity"].ToString();
                                batch.Merchant.BusinessState = rdr["BusinessState"].ToString();
                                batch.Merchant.BusinessZip = rdr["BusinessZip"].ToString();
                                batch.Merchant.TID = rdr["TID"].ToString();
                                _TASBatchLog.Info("BusinessDBAPhone - " + Convert.ToString(rdr["BusinessDBAPhone"]));
                                batch.Merchant.BusinessDBAPhone = TsysValidator.GetFormatPhone(Convert.ToString(rdr["BusinessDBAPhone"]));
                                _TASBatchLog.Info("BusinessDBAPhone After formatted - " + batch.Merchant.BusinessDBAPhone);
                                batch.Merchant.Classification = (MerchantClassification)int.Parse(rdr["ClassificationCode"].ToString());
                                batch.Merchant.SicCode = rdr["SicCode"].ToString();
                                batch.Merchant.CountryCode = "840"; //Considering only USA for now                                
                                _TASBatchLog.Info("CustomerServicePhone - " + Convert.ToString(rdr["CustomerServicePhone"]));
                                batch.Merchant.CustomerServicePhone = TsysValidator.GetFormatPhone(Convert.ToString(rdr["CustomerServicePhone"]));
                                _TASBatchLog.Info("CustomerServicePhone After formatted - " + batch.Merchant.CustomerServicePhone);

                                batches.Add(batch);
                            }
                        }
                    }

                    _TASBatchLog.Info("All the batches are loaded!");
                }
            }
            catch (FormatException ex)
            {
                //this means we had an error parsing data from the query result
                _TASBatchLog.ErrorFormat("FormatException has occurred: {0}", ex.Message);
                _TASBatchLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TASException(string.Format("Data formatting error while retrieving all the batches from DB"), 188001);

            }
            catch (SqlException ex)
            {
                //this means we had a sql error when retrieving the result set
                _TASBatchLog.ErrorFormat("SqlException has occurred while loading the batches: {0}", ex.Message);
                _TASBatchLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                //create a new error code and instead of throwing the general exception throw a user defined exception for which we send otu SMS
                //fetching the batches
                throw new TASException(string.Format("Sql error while retrieving all the batches from DB"), 188000);
            }
            
            return batches;
        }

        /// <summary>
        /// Closes the batch by Batch ID
        /// </summary>
        /// <param name="batchId"></param>
        /// <param name="merchantId"></param>
        public void CloseBatch(int batchId, int merchantId)
        {
            int rowsAffected = -1;

            try
            {
                _TASBatchLog.InfoFormat("DB call to close the batch : {0}......", batchId.ToString());

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Tsys_CloseBatch";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = this._DbConnection;

                cmd.Parameters.Add(new SqlParameter("@BatchID", batchId));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));

                rowsAffected = cmd.ExecuteNonQuery();

                _TASBatchLog.InfoFormat("Batch ID, {0} is closed by updating the status to 4......", batchId.ToString());

            }
            catch (SqlException exc)
            {
                //this means we had a sql error when making the DB change
                _TASBatchLog.ErrorFormat("SqlException has occurred while closing the batch: {0}", exc.Message);
                _TASBatchLog.ErrorFormat("Stack Trace: {0}", exc.StackTrace);

                throw new TASException(string.Format("Sql error while closing the batch [Id={0}]", batchId), 188002);
            }

        }

        /// <summary>
        /// Get the batch Id to use for the batch settlement. this is different from actual batchID
        /// </summary>
        /// <param name="authplatformUID"></param>
        /// <returns></returns>
        public int GetNextBatchNumber(string authplatformUID)
        {
            int batchId = -1;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetNextProcessIdReference";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = this._DbConnection;

                cmd.Parameters.AddWithValue("@ProcessName", "TSYSSETTLEMENT");

                SqlParameter nextid = new SqlParameter("@NextId", SqlDbType.Int);
                nextid.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(nextid);

                Convert.ToInt32(cmd.ExecuteScalar());

                object value = cmd.Parameters["@NextId"].Value;

                if (value != null)
                {
                    batchId = Int32.Parse(value.ToString());
                }

            }
            catch (SqlException exc)
            {
                //this means we had a sql error when making the DB change
                _TASBatchLog.ErrorFormat("SqlException has occurred while retrieving the batch number: {0}", exc.Message);
                _TASBatchLog.ErrorFormat("Stack Trace: {0}", exc.StackTrace);

                throw new TASException(string.Format("Sql error while generating the batch number for settlement"), 188003);
                //create a new error code                 
            }

            return batchId;

        }
    }
}
