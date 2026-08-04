using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Text;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataSettlement
    {
        public static int PrepareFileRecord(string authplatformUID)
        {
            int rowsAffected = 0;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_PrepareFileRecord";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", authplatformUID));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (SqlException exc)
            {
                //throw exc;
                rowsAffected = -1;
            }

            return rowsAffected;
        }

        public static DataTable GetMerchantListForSettle(string authplatformUID)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_MerchantListForSettle";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@AuthPlatformUID", authplatformUID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        public static DataTable GetMerchantBatchListForSettle(string authplatformUID)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_MerchantBatchListForSettle";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@AuthPlatformUID", authplatformUID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        public static DataTable GetTransactionListByMerchant(int merchantID, string authplatformUID)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_GetTransactionListByMerchant";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", merchantID);
                prms.Add("@AuthPlatformUID", authplatformUID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        public static DataTable GetBatchTransactionListByMerchant(int merchantID, string authplatformUID, int batchID)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_GetBatchTransactionListByMerchant";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@AuthPlatformUID", authplatformUID);
                prms.Add("@MerchantID", merchantID);
                prms.Add("@BatchID", batchID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        public static int GetNextBatchNumber(string authplatformUID)
        {
            int batchId = 0;

            int rowsAffected = 0;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetNextProcessIdReference";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ProcessName", "TSYSSETTLEMENT"));

                SqlParameter nextid = new SqlParameter("@NextId", SqlDbType.Int);
                nextid.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(nextid);

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                object value = cmd.Parameters["@NextId"].Value;

                if (value != null)
                    batchId = Int32.Parse(value.ToString());
            }
            catch (SqlException exc)
            {
                //throw exc;
                rowsAffected = -1;
            }

            return batchId;
        }

        public static bool UpdateOriginalTransaction(CreditCardTransaction ccTrans)
        {
            return DataSettlement.UpdateOriginalTransaction(ccTrans.MerchantID, -1, ccTrans.Merchant.AuthPlatformUID, ccTrans.OriginalTransID);
        }

        public static bool UpdateOriginalTransaction(string merchantID, int fileTransmissionNum, string authPlatformUID, long originalTransID)
        {
            bool perform = false;

            try
            {
                //sp_Gateway_UpdateTransactionFileTransmissionNum
                //@MerchantID int
                //@FileTransmissionNum int
                //@AuthPlatformUID uniqueidentifier
                //@TransID bigint

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_UpdateTransactionFileTransmissionNum";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@FileTransmissionNum", fileTransmissionNum));
                cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", authPlatformUID));
                cmd.Parameters.Add(new SqlParameter("@OrigTransID", originalTransID));                

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //ccTrans.TransactionResponse.Message = exc.Message;

                perform = false;
                //throw exc;
            }

            return perform;
        }

        public static int UpdateBatch(int batchID, int merchantID, string authplatformUID)
        {
            int rowsAffected = 0;

            //sp_Gateway_CloseBatch
            //@MerchantID int
            //,@BatchID int
            //,@AuthPlatformUID uniqueidentifier

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_CloseBatch";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@BatchID", batchID));
                cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", authplatformUID));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (SqlException exc)
            {
                rowsAffected = -1;
            }

            return rowsAffected;
        }

        public static DataRow GetTransaction(int merchantID, long transactionID)
        {
            DataRow dr = null;

            try
            {
                //@MerchantID int,
                //@TransactionID bigint

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_GetTransaction";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", merchantID);
                prms.Add("@TransactionID", transactionID);

                DataLayer.AppendParamters(cmd, prms);

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

                if (dt.Rows.Count > 0)
                    dr = dt.Rows[0];      
            }
            catch (Exception ex)
            {
                dr = null;
            }

            return dr;
        }
    }
}
