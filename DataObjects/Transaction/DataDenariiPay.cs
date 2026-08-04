using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataDenariiPay
    {
        private static string AUTHPLATFORM_UID = "41B9A722-9CBB-48DB-A6FC-B0573BE77330";

        public static string AuthPlatformUID
        {
            get { return DataDenariiPay.AUTHPLATFORM_UID; }
        }

        public static int PrepareFileRecord()
        {
            // AuthPlatformUID: 41B9A722-9CBB-48DB-A6FC-B0573BE77330
            int rowsAffected = 0;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_PrepareFileRecord";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", AUTHPLATFORM_UID));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (SqlException exc)
            {
                //throw exc;
                rowsAffected = -1;
            }

            return rowsAffected;
        }

        // 2012-05-10: no longer in use; replaced with GetMerchantBatchListForSettle()
        public static DataTable GetMerchantListForSettle()
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_MerchantListForSettle";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@AuthPlatformUID", AUTHPLATFORM_UID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        // 2012-05-10: no longer in use; replaced with GetBatchTransactionListByMerchant()
        public static DataTable GetTransactionListByMerchant(int merchantID)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_GetTransactionListByMerchant";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", merchantID);
                prms.Add("@AuthPlatformUID", AUTHPLATFORM_UID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        public static DataTable GetMerchantBatchListForSettle()
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_MerchantBatchListForSettle";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();                
                prms.Add("@AuthPlatformUID", AUTHPLATFORM_UID);

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

        public static DataTable GetBatchTransactionListByMerchant(int merchantID, int batchID)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Gateway_GetBatchTransactionListByMerchant";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@AuthPlatformUID", AUTHPLATFORM_UID);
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

        public static bool UpdateTransactionResponse(CreditCardTransaction ccTrans)
        {
            bool perform = false;

            try
            {
                if (ccTrans != null)
                {
                    DataCreditCardTransaction dcct = new DataCreditCardTransaction();

                    //perform = dcct.UpdateTransaction(ccTrans);
                    //perform = true;

                    //if (perform)
                    //{
                        if (ccTrans.TransactionResponse.StatusID == Constant.RESULT_SUCCESS)
                        {
                            switch (ccTrans.TransTypeID)
                            {
                                case TransTypeID.CCSettle:

                                    perform = DataDenariiPay.UpdateOriginalTransaction(ccTrans);

                                    break;

                                case TransTypeID.CCReturn:

                                    perform = DataDenariiPay.UpdateOriginalTransaction(ccTrans);

                                    break;

                                default:

                                    perform = false;

                                    break;
                            }
                        }
                        else
                        {
                            perform = DataDenariiPay.UpdateOriginalTransaction(ccTrans);
                            perform = false;
                        }
                    //}
                }
            }
            catch (Exception ex)
            {
                perform = false;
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
                //ccTrans.TransactionResponse.Message = exc.Message;

                rowsAffected = -1;
                //throw exc;
            }

            return rowsAffected;
        }

        private static bool UpdateOriginalTransaction(CreditCardTransaction ccTrans)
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

                cmd.Parameters.Add(new SqlParameter("@MerchantID", ccTrans.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@FileTransmissionNum", -1));
                cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", ccTrans.Merchant.AuthPlatformUID));
                cmd.Parameters.Add(new SqlParameter("@OrigTransID", ccTrans.OriginalTransID));

                //cmd.Parameters.Add(new SqlParameter("@OrigTransID", ccTrans.OriginalTransID));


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
    }
}
