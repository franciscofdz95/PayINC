using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataAchTransaction
    {
        private static DataAchTransaction m_Instance;


        public static DataAchTransaction GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataAchTransaction();

            return m_Instance;
        }

        public DataSet GetCCBatchfileTotals(string MerchantID, int UploadID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectBatchfileTotal";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@UploadID", UploadID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetBatchfileTotals(string MerchantID, int UploadID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Batchfile_Total";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@UploadID", UploadID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public bool UpdateDummySettle(string MerchantID, long TransID)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DummySettleTransaction";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                perform = false;
            }

            return perform;
        }

        public DataSet GetBatchFileLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Batch_File_Log";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            return ds;
        }

        public DataSet GetOpenBatch(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_SelectOpenBatch";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            return ds;
        }

        public DataSet GetTransactionSummaryDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_SelectTransactionSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            return ds;
        }

        public DataSet GetTransactionSummary2DS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_SelectTransactionSummary2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            return ds;
        }

        public AchPresetTransaction GetAchPreset(string MerchantID, long WalletID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Wallet";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@WalletID", WalletID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());
            AchPresetTransaction trans = null;

            if (dr.Read())
            {
                trans = new AchPresetTransaction();
                trans.TransID = DataLayer.Field2Long(dr["WalletID"]);
                trans.PostedDate = DataLayer.Field2Date(dr["DateAdded"]);
                trans.MerchantID = dr["MerchantID"].ToString().Trim();
                trans.CompanyName = dr["CompanyName"].ToString().Trim();
                trans.MerchantName = dr["Merchant Name"].ToString().Trim();
                trans.AchID = DataLayer.Field2Int(dr["AchID"]);
                trans.Description = dr["Description"].ToString().Trim();
                trans.TransTypeID = (TransTypeID)Convert.ToInt32(dr["TransType"]);
                trans.Secc = dr["Secc"].ToString().Trim();
                trans.RoutingNumber = dr["TransRoute"].ToString().Trim();
                trans.AccountNumber = dr["AccountNo"].ToString().Trim();
                trans.MaskedAccountNumber = dr["MaskedAccountNo"].ToString().Trim();
                trans.AccountName = dr["NameOnAccount"].ToString().Trim();
                trans.ReferenceNumber = dr["RefID"].ToString().Trim();
                trans.Amount = DataLayer.Field2Dec(dr["Amount"]);
                trans.IsEnabled = DataLayer.Field2Bool(dr["IsEnabled"]);
                trans.CustomerID = dr["CustomerID"].ToString().Trim();
                trans.CustomerName = dr["CustomerName"].ToString().Trim();

            }
            dr.Close();
            return trans;
        }

        public ACHTransactionWS GetAchTransactionWS(string MerchantID, long TransID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Transactions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@TransID", TransID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());
            ACHTransactionWS trans = null;

            if (dr.Read())
            {
                trans = new ACHTransactionWS();
                trans.TransID = DataLayer.Field2Long(dr["TransID"]);
                trans.PostedDate = DataLayer.Field2Date(dr["Trans Date"]);
                trans.MerchantID = dr["Merchant ID"].ToString().Trim();
                trans.CompanyName = dr["Company Name"].ToString().Trim();
                trans.MerchantName = dr["Merchant Name"].ToString().Trim();
                trans.AchID = DataLayer.Field2Int(dr["Ach ID"]);
                trans.StatusID = DataLayer.Field2Int(dr["Status ID"]);
                trans.Description = dr["Description"].ToString().Trim();
                trans.TransTypeID = dr["Trans Type"].ToString();
                trans.Secc = dr["Secc"].ToString().Trim();
                trans.RoutingNumber = dr["TransRoute"].ToString().Trim();
                //trans.AccountNumber = dr["Account Number"].ToString().Trim();
                trans.MaskedAccountNumber = dr["Masked Account Number"].ToString().Trim();
                trans.AccountName = dr["Account Name"].ToString().Trim();
                trans.ReferenceNumber = dr["Ref ID"].ToString().Trim();
                trans.Amount = DataLayer.Field2Dec(dr["Amount"]);
                trans.Email = dr["Email"].ToString().Trim();
                trans.ClientID = dr["Client ID"].ToString().Trim();
                trans.NextProcessDate = dr["Next Process Date"].ToString().Trim();
                trans.CustomerID = dr["CustomerID"].ToString().Trim();
                trans.CustomerName = dr["CustomerName"].ToString().Trim();
                trans.Action = dr["Action"].ToString().Trim();
                trans.UserCreated = dr["AddedBy"].ToString();
                trans.DateCreated = DataLayer.Field2Date(dr["DateAdded"]);
                trans.UserUpdated = dr["UpdatedBy"].ToString();
                trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                trans.ReturnID = DataLayer.Field2Int(dr["Return ID"]);

            }
            dr.Close();
            return trans;
        }

        public AchTransaction GetAchTransaction(string MerchantID, string MerchantKey, long TransID)
        {

            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@MerchantKey", MerchantKey);
            prms.Add("@TransID", TransID);


            return FillACHTransaction(prms);
        }

        public AchTransaction GetAchTransaction(string MerchantID, long TransID)
        {

            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@TransID", TransID);


            return FillACHTransaction(prms);
        }


        public AchTransaction FillACHTransaction(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Transactions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());
            AchTransaction trans = null;

            if (dr.Read())
            {
                trans = new AchTransaction();
                trans.TransID = DataLayer.Field2Long(dr["TransID"]);
                trans.PostedDate = DataLayer.Field2Date(dr["Trans Date"]);
                trans.MerchantID = dr["Merchant ID"].ToString().Trim();
                trans.CompanyName = dr["Company Name"].ToString().Trim();
                trans.MerchantName = dr["Merchant Name"].ToString().Trim();
                trans.AchID = DataLayer.Field2Int(dr["Ach ID"]);
                trans.StatusID = DataLayer.Field2Int(dr["Status ID"]);
                trans.Description = dr["Description"].ToString().Trim();
                trans.TransTypeID = (TransTypeID)Convert.ToInt32(dr["Trans Type"]);
                trans.Secc = dr["Secc"].ToString().Trim();
                trans.RoutingNumber = dr["TransRoute"].ToString().Trim();
                trans.AccountNumber = dr["Account Number"].ToString().Trim();
                trans.MaskedAccountNumber = dr["Masked Account Number"].ToString().Trim();
                trans.AccountName = dr["Account Name"].ToString().Trim();
                trans.ReferenceNumber = dr["Ref ID"].ToString().Trim();
                trans.Amount = DataLayer.Field2Dec(dr["Amount"]);
                trans.Email = dr["Email"].ToString().Trim();
                trans.ClientID = dr["Client ID"].ToString().Trim();
                trans.NextProcessDate = dr["Next Process Date"].ToString().Trim();
                trans.CustomerID = dr["CustomerID"].ToString().Trim();
                trans.CustomerName = dr["CustomerName"].ToString().Trim();
                trans.Action = dr["Action"].ToString().Trim();
                trans.UserCreated = dr["AddedBy"].ToString();
                trans.DateCreated = DataLayer.Field2Date(dr["DateAdded"]);
                trans.UserUpdated = dr["UpdatedBy"].ToString();
                trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                trans.TotalCreditAmount = DataLayer.Field2Dec(dr["TotalCreditAmount"]);

                trans.BillingFirstName = dr["BillingFirstName"].ToString();
                trans.BillingLastName = dr["BillingLastName"].ToString();
                trans.BillingAddress = dr["BillingAddress"].ToString();
                trans.BillingCity = dr["BillingCity"].ToString();
                trans.BillingState = dr["BillingState"].ToString();
                trans.BillingZip = dr["BillingZip"].ToString();
                trans.BillingCountry = dr["BillingCountry"].ToString();
                trans.BillingPhone = dr["BillingPhone"].ToString();
                trans.BillingFax = dr["BillingFax"].ToString();
                trans.BillingEmail = dr["BillingEmail"].ToString();

                trans.ShippingFirstName = dr["ShippingFirstName"].ToString();
                trans.ShippingLastName = dr["ShippingLastName"].ToString();
                trans.ShippingAddress = dr["ShippingAddress1"].ToString();
                trans.ShippingCity = dr["ShippingCity"].ToString();
                trans.ShippingState = dr["ShippingState"].ToString();
                trans.ShippingZip = dr["ShippingZip"].ToString();
                trans.ShippingCountry = dr["ShippingCountry"].ToString();

                trans.CustomInfo1 = dr["CustomInfo1"].ToString();
                trans.CustomInfo2 = dr["CustomInfo2"].ToString();
                trans.CustomInfo3 = dr["CustomInfo3"].ToString();
                trans.CustomInfo4 = dr["CustomInfo4"].ToString();
                trans.CustomInfo5 = dr["CustomInfo5"].ToString();
                trans.CustomInfo6 = dr["CustomInfo6"].ToString();
                trans.CustomInfo7 = dr["CustomInfo7"].ToString();
                trans.CustomInfo8 = dr["CustomInfo8"].ToString();
                trans.CustomInfo9 = dr["CustomInfo9"].ToString();
                trans.CustomInfo10 = dr["CustomInfo10"].ToString();
                trans.CustomInfo11 = dr["CustomInfo11"].ToString();
                trans.CustomInfo12 = dr["CustomInfo12"].ToString();
                trans.CustomInfo13 = dr["CustomInfo13"].ToString();
                trans.CustomInfo14 = dr["CustomInfo14"].ToString();
                trans.CustomInfo15 = dr["CustomInfo15"].ToString();
                trans.CustomInfo16 = dr["CustomInfo16"].ToString();
                trans.CustomInfo17 = dr["CustomInfo17"].ToString();
                trans.CustomInfo18 = dr["CustomInfo18"].ToString();
                trans.CustomInfo19 = dr["CustomInfo19"].ToString();
                trans.CustomInfo20 = dr["CustomInfo20"].ToString();

                trans.FreightAmount = dr["FreightAmount"].ToString();
                trans.TaxAmount = dr["TaxAmount"].ToString();
                trans.TaxIndicator = dr["TaxIndicator"].ToString();
                trans.PurchaseCode = dr["PurchaseCode"].ToString();
                trans.ProductDesc = dr["ProductDesc"].ToString();
                trans.Origin = dr["Origin"].ToString();
                trans.VoidDate = dr["CancelDate"].ToString();
                trans.DateProcessed = dr["Date Processed"].ToString().Trim();
                trans.ResponseMsg = dr["ResponseMsg"].ToString().Trim();
            }
            dr.Close();

            return trans;
        }

        public DataSet GetAchReturns(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Return";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public AchReturn GetAchReturn(string MerchantID, long ReturnID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Return";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@ReturnID", ReturnID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());
            AchReturn trans = null;

            if (dr.Read())
            {
                trans = new AchReturn();
                trans.TransID = DataLayer.Field2Long(dr["TransID"]);
                trans.PostedDate = DataLayer.Field2Date(dr["Trans Date"]);
                trans.MerchantID = dr["Merchant ID"].ToString().Trim();
                trans.MerchantName = dr["Merchant Name"].ToString().Trim();
                trans.AchID = DataLayer.Field2Int(dr["Ach ID"]);
                trans.Description = dr["Description"].ToString().Trim();
                trans.TransTypeID = (TransTypeID)Convert.ToInt32(dr["Orig Trans Type"]);
                trans.Secc = dr["Secc"].ToString().Trim();
                trans.RoutingNumber = dr["Trans Route"].ToString().Trim();
                trans.AccountNumber = dr["Account No"].ToString().Trim();
                trans.MaskedAccountNumber = dr["Masked Account No"].ToString().Trim();
                trans.AccountName = dr["Account Name"].ToString().Trim();
                trans.ReferenceNumber = dr["Ref ID"].ToString().Trim();
                trans.Amount = DataLayer.Field2Dec(dr["Amount"]);
                trans.Email = dr["Email"].ToString().Trim();
                trans.NextProcessDate = dr["Next Process Date"].ToString().Trim();
                trans.CustomerID = dr["CustomerID"].ToString().Trim();
                trans.CustomerName = dr["CustomerName"].ToString().Trim();
                trans.AddenInfo = dr["Adden Info"].ToString().Trim();
                trans.Processdate = dr["DateProcessed"].ToString().Trim();
                trans.ReturnDate = DataLayer.Field2Date(dr["Posted Date"]);
                trans.Processdate = dr["DateProcessed"].ToString().Trim();
                trans.ReasonCode = dr["Reason Code"].ToString().Trim();
                trans.ReasonDesc = dr["Reason Desc"].ToString().Trim();

                trans.CorrectedAccountNumber = dr["CorrectedAccountNo"].ToString().Trim();
                trans.MaskedCorrectedAccountNumber = dr["MaskedCorrectedAccountNo"].ToString().Trim();
                trans.CorrectedRoutingNumber = dr["CorrectedTransRoute"].ToString().Trim();
                trans.CorrectedTransType = dr["CorrectedTransType"].ToString().Trim();
                //trans.UserCreated = dr["AddedBy"].ToString();
                //trans.DateCreated = DataLayer.Field2Date(dr["DateAdded"]);
                //trans.UserUpdated = dr["UpdatedBy"].ToString();
                //trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
            }
            dr.Close();
            return trans;
        }

        public DataTable GetAchDeclinedRecurringTransactions()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Recurring_GetAchDeclinedRecurTransactions";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = null;

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringACHBuild());

            return dt;
        }

        public DataSet GetAchBatches(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Batch";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetAchTransactions(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Transactions";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetAchJournals(int AchID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Journal";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AchID", AchID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetAchPresets(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Wallet";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetAchPresetHistory(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Wallet_History";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetPendingAchPresets(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Pending_Wallet";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public AchTransaction GetRecurringAchTransaction(string MerchantID, long RecurID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@Recur_ID", RecurID);
            IList<AchTransaction> list = this.GetRecurringAchTransactions(MerchantID, prms);

            if (list != null && list.Count > 0)
            {
                return list[0];
            }
            else
            {
                return null;
            }
            
        }

        public IList<AchTransaction> GetRecurringAchTransactions(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Recurring";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            IList<AchTransaction> list = new List<AchTransaction>();
            AchTransaction trans = null;

            while (dr.Read())
            {

                trans = new AchTransaction();
                trans.Schedule = new Schedule();
                trans.TransID = DataLayer.Field2Long(dr["Recur_ID"]);
                trans.MerchantID = dr["MerchantID"].ToString();
                trans.MerchantName = dr["Merchant Name"].ToString();
                trans.AchID = DataLayer.Field2Int(dr["AchID"]);
                trans.TransTypeID = (TransTypeID)Convert.ToInt32(dr["TransType"]);
                trans.AccountName = dr["NameOnAccount"].ToString();
                trans.Amount = DataLayer.Field2Dec(dr["Amount"]);
                trans.AccountNumber = dr["AccountNo"].ToString();
                trans.MaskedAccountNumber = dr["MaskedAccountNo"].ToString();
                trans.Description = dr["Ach_Description"].ToString();
                trans.RoutingNumber = dr["TransRoute"].ToString();
                trans.ReferenceNumber = dr["RefID"].ToString();
                trans.Email = dr["Email"].ToString();
                trans.CustomerID = dr["CustomerID"].ToString();
                trans.CustomerName = dr["CustomerName"].ToString();

                trans.Schedule.ScheduleDescription = dr["Description"].ToString();
                trans.Schedule.StartDate = dr["StartDate"].ToString();
                trans.Schedule.EndDate = dr["EndDate"].ToString();
                trans.Schedule.IsEndDate = DataLayer.Field2Bool(dr["IsEndDate"]);
                trans.Schedule.IsEnabled = DataLayer.Field2Bool(dr["IsEnabled"]);
                trans.Schedule.ScheduleDate = dr["Schedule_Date"].ToString();

                if (dr["Occur_ID"] != DBNull.Value)
                    trans.Schedule.OccurenceOption = (OccurenceOptions)dr["Occur_ID"];

                if (dr["MonthlyOption"] != DBNull.Value)
                    trans.Schedule.MontlyOption = (MontlyOptions)dr["MonthlyOption"];

                if (dr["WeekNum"] != DBNull.Value)
                    trans.Schedule.WeekOption = (WeekOptions)dr["WeekNum"];

                if (dr["WeekDay"] != DBNull.Value)
                    trans.Schedule.WeekdayOption = (WeekdayOptions)dr["WeekDay"];

                if (dr["DayNum"] != DBNull.Value)
                    trans.Schedule.DayOfMonthOption = (DayOfMonthOptions)dr["DayNum"];

                if (dr["MonthNum"] != DBNull.Value)
                    trans.Schedule.MonthOfYearOption = (MonthOfYearOptions)dr["MonthNum"];

                if (dr["NumOfInstallments"] != DBNull.Value)
                    trans.Schedule.NumOfInstallments = CommonUtility.Util.if_i(dr["NumOfInstallments"], 0);

                if (dr["DailyOption"] != DBNull.Value)
                    trans.Schedule.DailyOption = (DailyOptions)dr["DailyOption"];

                trans.PostedDate = DataLayer.Field2Date(dr["DateAdded"]);
                trans.UserCreated = dr["AddedBy"].ToString();
                trans.DateCreated = DataLayer.Field2Date(dr["DateAdded"]);
                trans.UserUpdated = dr["UpdatedBy"].ToString();
                trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);

                trans.BillingFirstName = dr["BillingFirstName"].ToString();
                trans.BillingLastName = dr["BillingLastName"].ToString();
                trans.BillingAddress = dr["BillingAddress"].ToString();
                trans.BillingCity = dr["BillingCity"].ToString();
                trans.BillingState = dr["BillingState"].ToString();
                trans.BillingZip = dr["BillingZip"].ToString();
                trans.BillingCountry = dr["BillingCountry"].ToString();
                trans.BillingPhone = dr["BillingPhone"].ToString();
                trans.BillingFax = dr["BillingFax"].ToString();
                trans.BillingEmail = dr["BillingEmail"].ToString();

                trans.ShippingFirstName = dr["ShippingFirstName"].ToString();
                trans.ShippingLastName = dr["ShippingLastName"].ToString();
                trans.ShippingAddress = dr["ShippingAddress1"].ToString();
                trans.ShippingCity = dr["ShippingCity"].ToString();
                trans.ShippingState = dr["ShippingState"].ToString();
                trans.ShippingZip = dr["ShippingZip"].ToString();
                trans.ShippingCountry = dr["ShippingCountry"].ToString();

                trans.CustomInfo1 = dr["CustomInfo1"].ToString();
                trans.CustomInfo2 = dr["CustomInfo2"].ToString();
                trans.CustomInfo3 = dr["CustomInfo3"].ToString();

                //trans.CustomInfo4 = dr["CustomInfo4"].ToString();
                //trans.CustomInfo5 = dr["CustomInfo5"].ToString();
                //trans.CustomInfo6 = dr["CustomInfo6"].ToString();
                //trans.CustomInfo7 = dr["CustomInfo7"].ToString();
                //trans.CustomInfo8 = dr["CustomInfo8"].ToString();
                //trans.CustomInfo9 = dr["CustomInfo9"].ToString();
                //trans.CustomInfo10 = dr["CustomInfo10"].ToString();
                //trans.CustomInfo11 = dr["CustomInfo11"].ToString();
                //trans.CustomInfo12 = dr["CustomInfo12"].ToString();
                //trans.CustomInfo13 = dr["CustomInfo13"].ToString();
                //trans.CustomInfo14 = dr["CustomInfo14"].ToString();
                //trans.CustomInfo15 = dr["CustomInfo15"].ToString();
                //trans.CustomInfo16 = dr["CustomInfo16"].ToString();
                //trans.CustomInfo17 = dr["CustomInfo17"].ToString();
                //trans.CustomInfo18 = dr["CustomInfo18"].ToString();
                //trans.CustomInfo19 = dr["CustomInfo19"].ToString();
                //trans.CustomInfo20 = dr["CustomInfo20"].ToString();


                trans.FreightAmount = dr["FreightAmount"].ToString();
                trans.TaxAmount = dr["TaxAmount"].ToString();
                trans.TaxIndicator = dr["TaxIndicator"].ToString();
                trans.PurchaseCode = dr["PurchaseCode"].ToString();
                trans.ProductDesc = dr["ProductDesc"].ToString();
                

                //trans.Maker = dr["Maker"].ToString();
                //trans.Type = dr["Type"].ToString();
                //trans.SerialNumber = dr["SerialNumber"].ToString();
                //trans.Quantity = DataLayer.Field2Int(dr["Quantity"]);
                //trans.Position = DataLayer.Field2Int(dr["Position"]);
                //trans.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                //trans.UserCreated = dr["UserCreated"].ToString();
                //trans.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                //trans.UserUpdated = dr["UserUpdated"].ToString();


                trans.Schedule.BillMonday = CommonUtility.Util.if_b(dr["BillMonday"], false);
                trans.Schedule.BillTuesday = CommonUtility.Util.if_b(dr["BillTuesday"], false);
                trans.Schedule.BillWednesday = CommonUtility.Util.if_b(dr["BillWednesday"], false);
                trans.Schedule.BillThursday = CommonUtility.Util.if_b(dr["BillThursday"], false);
                trans.Schedule.BillFriday = CommonUtility.Util.if_b(dr["BillFriday"], false);
                trans.Schedule.BillSaturday = CommonUtility.Util.if_b(dr["BillSaturday"], false);
                trans.Schedule.BillSunday = CommonUtility.Util.if_b(dr["BillSunday"], false);

                list.Add(trans);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetReturnReasons(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Reason_Code_Unique";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = dr["ReasonDesc"].ToString();
                item.ItemValue = dr["ReasonDesc"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_TransStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = dr["Description"].ToString();
                item.ItemValue = dr["StatusID"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetCCStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_TransStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = dr["StatusName"].ToString();
                item.ItemValue = dr["StatusID"].ToString();

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public DataSet GetRecurringAchTransactionsDS(string MerchantID, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Recurring";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());


        }

        public bool UpdateRecurringTransaction(AchTransaction trans)
        {

            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Recurring_Transaction_VT";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@AccountNumberMask", SqlDbType.VarChar, 17);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prms.Add(new SqlParameter("@Recur_ID", trans.TransID));
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                prms.Add(new SqlParameter("@Occur_ID", Convert.ToInt32(trans.Schedule.OccurenceOption)));

                if (trans.Schedule.MontlyOption == MontlyOptions.None)
                    prms.Add(new SqlParameter("@MonthlyOption", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthlyOption", Convert.ToInt32(trans.Schedule.MontlyOption)));

                if (trans.Schedule.DayOfMonthOption == DayOfMonthOptions.None)
                    prms.Add(new SqlParameter("@DayNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@DayNum", Convert.ToInt32(trans.Schedule.DayOfMonthOption)));

                if (trans.Schedule.MonthOfYearOption == MonthOfYearOptions.None)
                    prms.Add(new SqlParameter("@MonthNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthNum", Convert.ToInt32(trans.Schedule.MonthOfYearOption)));

                if (trans.Schedule.WeekdayOption == WeekdayOptions.None)
                    prms.Add(new SqlParameter("@WeekDay", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekDay", Convert.ToInt32(trans.Schedule.WeekdayOption)));

                if (trans.Schedule.WeekOption == WeekOptions.None)
                    prms.Add(new SqlParameter("@WeekNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekNum", Convert.ToInt32(trans.Schedule.WeekOption)));

                prms.Add(new SqlParameter("@StartDate", trans.Schedule.StartDate));

                if (trans.Schedule.EndDate != null && trans.Schedule.EndDate != string.Empty)
                    prms.Add(new SqlParameter("@Enddate", trans.Schedule.EndDate));

                prms.Add(new SqlParameter("@IsEndDate", trans.Schedule.IsEndDate));
                prms.Add(new SqlParameter("@Schedule_Date", trans.Schedule.ScheduleDate));
                prms.Add(new SqlParameter("@IsEnabled", trans.Schedule.IsEnabled));
                prms.Add(new SqlParameter("@Description", trans.Schedule.ScheduleDescription));
                prms.Add(new SqlParameter("@Ach_Description", trans.Description));
                prms.Add(new SqlParameter("@TransRoute", trans.RoutingNumber));
                prms.Add(new SqlParameter("@AccountNo", trans.AccountNumber));
                prms.Add(new SqlParameter("@TransType", Convert.ToInt32(trans.TransTypeID)));
                prms.Add(new SqlParameter("@NameonAccount", trans.AccountName));
                prms.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@Email", trans.Email));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@CustomerName", trans.CustomerName));
                prms.Add(new SqlParameter("@UpdatedBy", trans.UserUpdated));

                prms.Add(new SqlParameter("@BillingAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@BillingZip", trans.BillingZip));
                prms.Add(new SqlParameter("@BillingFirstName", trans.BillingFirstName));
                prms.Add(new SqlParameter("@BillingLastName", trans.BillingLastName));
                prms.Add(new SqlParameter("@BillingCity", trans.BillingCity));
                prms.Add(new SqlParameter("@BillingState", trans.BillingState));
                prms.Add(new SqlParameter("@BillingCountry", trans.BillingCountry));
                prms.Add(new SqlParameter("@BillingPhone", trans.BillingPhone));
                prms.Add(new SqlParameter("@BillingFax", trans.BillingFax));
                prms.Add(new SqlParameter("@BillingEmail", trans.BillingEmail));

                prms.Add(new SqlParameter("@ShippingFirstName", trans.ShippingFirstName));
                prms.Add(new SqlParameter("@ShippingLastName", trans.ShippingLastName));
                prms.Add(new SqlParameter("@ShippingAddress1", trans.ShippingAddress));
                prms.Add(new SqlParameter("@ShippingAddress2", trans.ShippingAddress2));
                prms.Add(new SqlParameter("@ShippingCity", trans.ShippingCity));
                prms.Add(new SqlParameter("@ShippingState", trans.ShippingState));
                prms.Add(new SqlParameter("@ShippingZip", trans.ShippingZip));
                prms.Add(new SqlParameter("@ShippingCountry", trans.ShippingCountry));

                prms.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
                prms.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
                prms.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));
                //prms.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
                //prms.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
                //prms.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
                //prms.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
                //prms.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
                //prms.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
                //prms.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
                //prms.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
                //prms.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
                //prms.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
                //prms.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
                //prms.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
                //prms.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
                //prms.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
                //prms.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
                //prms.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
                //prms.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));

                prms.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));
                prms.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                prms.Add(new SqlParameter("@TaxIndicator", trans.TaxIndicator));
                prms.Add(new SqlParameter("@PurchaseCode", trans.PurchaseCode));
                prms.Add(new SqlParameter("@ProductDesc", trans.ProductDesc));

                prms.Add(new SqlParameter("@NumOfInstallments", trans.Schedule.NumOfInstallments));

                if (trans.Schedule.DailyOption == DailyOptions.None)
                    prms.Add(new SqlParameter("@DailyOption", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@DailyOption", trans.Schedule.DailyOption.GetHashCode()));

                prms.Add(new SqlParameter("@BillMonday", trans.Schedule.BillMonday));
                prms.Add(new SqlParameter("@BillTuesday", trans.Schedule.BillTuesday));
                prms.Add(new SqlParameter("@BillWednesday", trans.Schedule.BillWednesday));
                prms.Add(new SqlParameter("@BillThursday", trans.Schedule.BillThursday));
                prms.Add(new SqlParameter("@BillFriday", trans.Schedule.BillFriday));
                prms.Add(new SqlParameter("@BillSaturday", trans.Schedule.BillSaturday));
                prms.Add(new SqlParameter("@BillSunday", trans.Schedule.BillSunday));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.MaskedAccountNumber = cmd.Parameters["@AccountNumberMask"].Value.ToString();

                    trans.TransactionResponse.Success = 1;
                    trans.TransactionResponse.RecurID = trans.TransID.ToString();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                return false;
            }

        }

        public bool AddRecurringTransaction(AchTransaction trans)
        {

            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Recurring_Transaction_VT";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@Recur_ID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                prms.Add(new SqlParameter("@Occur_ID", Convert.ToInt32(trans.Schedule.OccurenceOption)));

                if (trans.Schedule.MontlyOption == MontlyOptions.None)
                    prms.Add(new SqlParameter("@MonthlyOption", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthlyOption", Convert.ToInt32(trans.Schedule.MontlyOption)));

                if (trans.Schedule.DayOfMonthOption == DayOfMonthOptions.None)
                    prms.Add(new SqlParameter("@DayNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@DayNum", Convert.ToInt32(trans.Schedule.DayOfMonthOption)));

                if (trans.Schedule.MonthOfYearOption == MonthOfYearOptions.None)
                    prms.Add(new SqlParameter("@MonthNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthNum", Convert.ToInt32(trans.Schedule.MonthOfYearOption)));

                if (trans.Schedule.WeekdayOption == WeekdayOptions.None)
                    prms.Add(new SqlParameter("@WeekDay", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekDay", Convert.ToInt32(trans.Schedule.WeekdayOption)));

                if (trans.Schedule.WeekOption == WeekOptions.None)
                    prms.Add(new SqlParameter("@WeekNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekNum", Convert.ToInt32(trans.Schedule.WeekOption)));

                prms.Add(new SqlParameter("@StartDate", trans.Schedule.StartDate));

                if (trans.Schedule.EndDate != null && trans.Schedule.EndDate != string.Empty)
                    prms.Add(new SqlParameter("@Enddate", trans.Schedule.EndDate));

                prms.Add(new SqlParameter("@IsEndDate", trans.Schedule.IsEndDate));
                prms.Add(new SqlParameter("@Schedule_Date", trans.Schedule.ScheduleDate));
                prms.Add(new SqlParameter("@IsEnabled", trans.Schedule.IsEnabled));
                prms.Add(new SqlParameter("@Description", trans.Schedule.ScheduleDescription));
                prms.Add(new SqlParameter("@Ach_Description", trans.Description));
                prms.Add(new SqlParameter("@TransRoute", trans.RoutingNumber));
                prms.Add(new SqlParameter("@AccountNo", trans.AccountNumber));
                prms.Add(new SqlParameter("@TransType", Convert.ToInt32(trans.TransTypeID)));
                prms.Add(new SqlParameter("@NameonAccount", trans.AccountName));
                prms.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@Email", trans.Email));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@CustomerName", trans.CustomerName));
                prms.Add(new SqlParameter("@UserID", trans.UserCreated));

                prms.Add(new SqlParameter("@BillingAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@BillingZip", trans.BillingZip));
                prms.Add(new SqlParameter("@BillingFirstName", trans.BillingFirstName));
                prms.Add(new SqlParameter("@BillingLastName", trans.BillingLastName));
                prms.Add(new SqlParameter("@BillingCity", trans.BillingCity));
                prms.Add(new SqlParameter("@BillingState", trans.BillingState));
                prms.Add(new SqlParameter("@BillingCountry", trans.BillingCountry));
                prms.Add(new SqlParameter("@BillingPhone", trans.BillingPhone));
                prms.Add(new SqlParameter("@BillingFax", trans.BillingFax));
                prms.Add(new SqlParameter("@BillingEmail", trans.BillingEmail));

                prms.Add(new SqlParameter("@ShippingFirstName", trans.ShippingFirstName));
                prms.Add(new SqlParameter("@ShippingLastName", trans.ShippingLastName));
                prms.Add(new SqlParameter("@ShippingAddress1", trans.ShippingAddress));
                prms.Add(new SqlParameter("@ShippingAddress2", trans.ShippingAddress2));
                prms.Add(new SqlParameter("@ShippingCity", trans.ShippingCity));
                prms.Add(new SqlParameter("@ShippingState", trans.ShippingState));
                prms.Add(new SqlParameter("@ShippingZip", trans.ShippingZip));
                prms.Add(new SqlParameter("@ShippingCountry", trans.ShippingCountry));

                prms.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
                prms.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
                prms.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));

                prms.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));
                prms.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                prms.Add(new SqlParameter("@TaxIndicator", trans.TaxIndicator));
                prms.Add(new SqlParameter("@PurchaseCode", trans.PurchaseCode));
                prms.Add(new SqlParameter("@ProductDesc", trans.ProductDesc));

                prms.Add(new SqlParameter("@NumOfInstallments", trans.Schedule.NumOfInstallments));

                prms.Add(new SqlParameter("@DailyOption", trans.Schedule.DailyOption.GetHashCode()));
                prms.Add(new SqlParameter("@BillMonday", trans.Schedule.BillMonday));
                prms.Add(new SqlParameter("@BillTuesday", trans.Schedule.BillTuesday));
                prms.Add(new SqlParameter("@BillWednesday", trans.Schedule.BillWednesday));
                prms.Add(new SqlParameter("@BillThursday", trans.Schedule.BillThursday));
                prms.Add(new SqlParameter("@BillFriday", trans.Schedule.BillFriday));
                prms.Add(new SqlParameter("@BillSaturday", trans.Schedule.BillSaturday));
                prms.Add(new SqlParameter("@BillSunday", trans.Schedule.BillSunday));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransactionResponse.RecurID = Convert.ToString(cmd.Parameters["@Recur_ID"].Value);
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@Recur_ID"].Value);
                    return true;
                }
                else
                {
                    trans.TransactionResponse.RecurID = "-1";
                    return false;
                }
            }
            catch (Exception exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                return false;
            }

        }

        public bool CreditTransactionWS(AchTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Transaction_Credit_WS";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@NewTransID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@TransID", trans.TransID));
                prms.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(trans.MerchantID)));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@NewTransID"].Value);
                    trans.TransactionResponse.TransID = trans.TransID.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                //throw exc;
            }

            return perform;
        }

        public bool AddTransactionDetails(AchTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_InsertTransactionDetails";
                cmd.CommandType = CommandType.StoredProcedure;

                prms.Add(new SqlParameter("@MerchantID", trans.Merchant.ID));
                prms.Add(new SqlParameter("@MerchantAppUID", trans.Merchant.MerchantAppUID));
                prms.Add(new SqlParameter("@TransID", trans.TransID));


                /* IMPORTANT NOTE!!! -- transactiondetail will ONLY be inserted if there is data in custom fields, iovation, or maxmind */

                //custom fields
                StringBuilder sb = new StringBuilder();
                sb.Append(trans.CustomInfo4.Trim());
                sb.Append(trans.CustomInfo5.Trim());
                sb.Append(trans.CustomInfo6.Trim());
                sb.Append(trans.CustomInfo7.Trim());
                sb.Append(trans.CustomInfo8.Trim());
                sb.Append(trans.CustomInfo9.Trim());
                sb.Append(trans.CustomInfo10.Trim());
                sb.Append(trans.CustomInfo11.Trim());
                sb.Append(trans.CustomInfo12.Trim());
                sb.Append(trans.CustomInfo13.Trim());
                sb.Append(trans.CustomInfo14.Trim());
                sb.Append(trans.CustomInfo15.Trim());
                sb.Append(trans.CustomInfo16.Trim());
                sb.Append(trans.CustomInfo17.Trim());
                sb.Append(trans.CustomInfo18.Trim());
                sb.Append(trans.CustomInfo19.Trim());
                sb.Append(trans.CustomInfo20.Trim());
                sb.Append(trans.ResponseMsg.Trim());

                //custom fields
                if (sb.Length > 0)
                {
                    prms.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
                    prms.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
                    prms.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
                    prms.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
                    prms.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
                    prms.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
                    prms.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
                    prms.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
                    prms.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
                    prms.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
                    prms.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
                    prms.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
                    prms.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
                    prms.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
                    prms.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
                    prms.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
                    prms.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));
                    prms.Add(new SqlParameter("@ResponseMsg", trans.ResponseMsg));
                }


                /* IMPORTANT NOTE!!! -- transactiondetail will ONLY be inserted if there is data in custom fields, iovation, or maxmind */
                if (prms.Count > 3)
                {
                    DataLayer.AppendParamters(cmd, prms);
                    int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                    if (rows > 0)
                    {
                        perform = true;
                    }
                }
                else
                    perform = true;



            }
            catch (SqlException exc)
            {
                //trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddTransaction(AchTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Transaction_WS";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@TransID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);
                prms.Add(new SqlParameter("@TransType", Convert.ToInt32(trans.TransTypeID)));
                prms.Add(new SqlParameter("@TransRoute", trans.RoutingNumber));
                prms.Add(new SqlParameter("@AccountNo", trans.AccountNumber));
                prms.Add(new SqlParameter("@NameOnAccount", trans.AccountName));
                prms.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@StatusID", trans.StatusID));
                prms.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(trans.MerchantID)));
                prms.Add(new SqlParameter("@NextProcDate", trans.NextProcessDate));
                prms.Add(new SqlParameter("@TransDate", DateTime.Now));
                prms.Add(new SqlParameter("@Source", "C"));
                prms.Add(new SqlParameter("@Secc", trans.Secc));
                prms.Add(new SqlParameter("@Description", trans.Description));
                prms.Add(new SqlParameter("@OriginID", trans.OriginID)); //Webservice
                prms.Add(new SqlParameter("@CheckNumber", trans.CheckNumber));
                prms.Add(new SqlParameter("@Email", trans.Email));
                prms.Add(new SqlParameter("@ClientID", trans.ClientID));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@CustomerName", trans.CustomerName));
                prms.Add(new SqlParameter("@UserID", trans.UserCreated));

                prms.Add(new SqlParameter("@BillingAddress", trans.BillingAddress));
                prms.Add(new SqlParameter("@BillingZip", trans.BillingZip));
                prms.Add(new SqlParameter("@BillingFirstName", trans.BillingFirstName));
                prms.Add(new SqlParameter("@BillingLastName", trans.BillingLastName));
                prms.Add(new SqlParameter("@BillingCity", trans.BillingCity));
                prms.Add(new SqlParameter("@BillingState", trans.BillingState));
                prms.Add(new SqlParameter("@BillingCountry", trans.BillingCountry));
                prms.Add(new SqlParameter("@BillingPhone", trans.BillingPhone));
                prms.Add(new SqlParameter("@BillingFax", trans.BillingFax));
                prms.Add(new SqlParameter("@BillingEmail", trans.BillingEmail));

                prms.Add(new SqlParameter("@ShippingFirstName", trans.ShippingFirstName));
                prms.Add(new SqlParameter("@ShippingLastName", trans.ShippingLastName));
                prms.Add(new SqlParameter("@ShippingAddress1", trans.ShippingAddress));
                prms.Add(new SqlParameter("@ShippingAddress2", trans.ShippingAddress2));
                prms.Add(new SqlParameter("@ShippingCity", trans.ShippingCity));
                prms.Add(new SqlParameter("@ShippingState", trans.ShippingState));
                prms.Add(new SqlParameter("@ShippingZip", trans.ShippingZip));
                prms.Add(new SqlParameter("@ShippingCountry", trans.ShippingCountry));

                prms.Add(new SqlParameter("@CustomerIP", trans.CustomerIP));
                prms.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
                prms.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
                prms.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));
                //prms.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
                //prms.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
                //prms.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
                //prms.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
                //prms.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
                //prms.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
                //prms.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
                //prms.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
                //prms.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
                //prms.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
                //prms.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
                //prms.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
                //prms.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
                //prms.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
                //prms.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
                //prms.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
                //prms.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));

                prms.Add(new SqlParameter("@URLReferrer", trans.URLReferrer));
                prms.Add(new SqlParameter("@FreightAmount", trans.FreightAmount));
                prms.Add(new SqlParameter("@TaxAmount", trans.TaxAmount));
                prms.Add(new SqlParameter("@TaxIndicator", trans.TaxIndicator));
                prms.Add(new SqlParameter("@PurchaseCode", trans.PurchaseCode));
                prms.Add(new SqlParameter("@ProductDesc", trans.ProductDesc));
                prms.Add(new SqlParameter("@InvoiceID", trans.InvoiceID));
                prms.Add(new SqlParameter("@MerchantIP", trans.MerchantIP));
                prms.Add(new SqlParameter("@SSLProtocol", trans.SSLProtocol));
                prms.Add(new SqlParameter("@SSLCipher", trans.SSLCipher));
                prms.Add(new SqlParameter("@AkamaiSessionID", trans.AkamaiSessionID));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@TransID"].Value);
                    trans.TransactionResponse.TransID = trans.TransID.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool RoutingNumberExists(string RoutingNumber)
        {
            bool perform = false;

            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Search_Bank";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransRoute", RoutingNumber));
                cmd.Parameters.Add(new SqlParameter("@OkToAch", "Y"));
                //DataLayer.AppendParamters(cmd, prms);

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());
                if (dr.Read())
                {
                    perform = true;
                }
                else
                {
                }
                dr.Close();


            }
            catch (Exception e)
            {
                perform = false;
                throw e;
            }

            return perform;
        }

        public bool VoidTransaction(long TransID)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Transaction_Status_Cancel";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        /// <summary>
        /// Use this for ACH Program
        /// </summary>
        /// <param name="recurID"></param>
        /// <param name="IsEnabled"></param>
        /// <returns></returns>
        public bool UpdateRecurringStatus(int recurID, bool IsEnabled)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Recurring_Status";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Recur_ID", recurID));
                cmd.Parameters.Add(new SqlParameter("@IsEnabled", IsEnabled));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool UpdateRecurringStatus(long TransID, bool IsEnabled)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Recurring_Status";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Recur_ID", TransID));
                cmd.Parameters.Add(new SqlParameter("@IsEnabled", IsEnabled));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool AddPreset(AchPresetTransaction trans)
        {
            bool perform = false;

            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Wallet";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@WalletID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);
                prms.Add(new SqlParameter("@AchID", trans.AchID));
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                prms.Add(new SqlParameter("@IsEnabled", trans.IsEnabled));
                prms.Add(new SqlParameter("@Description", trans.Description));
                prms.Add(new SqlParameter("@DescDate", DateTime.Now.ToString("yyMMdd")));
                prms.Add(new SqlParameter("@TransType", trans.TransTypeID));
                prms.Add(new SqlParameter("@Secc", trans.Secc));
                prms.Add(new SqlParameter("@TransRoute", trans.RoutingNumber));
                prms.Add(new SqlParameter("@AccountNo", trans.AccountNumber));
                prms.Add(new SqlParameter("@NameOnAccount", trans.AccountName));
                prms.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@AddedBy", trans.UserCreated));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@CustomerName", trans.CustomerName));
                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@WalletID"].Value);
                    trans.TransactionResponse.TransID = trans.TransID.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool AddTransactionCredit(AchTransaction trans)
        {
            bool perform = false;

            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Transaction_Credit_VT";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@NewTransID", -1);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prms.Add("@TransID", trans.TransID);
                prms.Add("@RefID", trans.ReferenceNumber);
                prms.Add("@Description", trans.Description);
                prms.Add("@DescDate", DateTime.Now.ToString("yyMMdd"));
                prms.Add("@TransRoute", trans.RoutingNumber);
                prms.Add("@AccountNo", trans.AccountNumber);
                prms.Add("@NameOnAccount", trans.AccountName);
                prms.Add("@Amount", trans.Amount);
                prms.Add("@OriginID", trans.OriginID);
                prms.Add("@CustomInfo1", trans.CustomInfo1);
                prms.Add("@CustomInfo2", trans.CustomInfo2);
                prms.Add("@CustomInfo3", trans.CustomInfo3);
                //prms.Add("@CustomInfo4", trans.CustomInfo4);
                //prms.Add("@CustomInfo5", trans.CustomInfo5);
                //prms.Add("@CustomInfo6", trans.CustomInfo6);
                //prms.Add("@CustomInfo7", trans.CustomInfo7);
                //prms.Add("@CustomInfo8", trans.CustomInfo8);
                //prms.Add("@CustomInfo9", trans.CustomInfo9);
                //prms.Add("@CustomInfo10", trans.CustomInfo10);
                //prms.Add("@CustomInfo11", trans.CustomInfo11);
                //prms.Add("@CustomInfo12", trans.CustomInfo12);
                //prms.Add("@CustomInfo13", trans.CustomInfo13);
                //prms.Add("@CustomInfo14", trans.CustomInfo14);
                //prms.Add("@CustomInfo15", trans.CustomInfo15);
                //prms.Add("@CustomInfo16", trans.CustomInfo16);
                //prms.Add("@CustomInfo17", trans.CustomInfo17);
                //prms.Add("@CustomInfo18", trans.CustomInfo18);
                //prms.Add("@CustomInfo19", trans.CustomInfo19);
                //prms.Add("@CustomInfo20", trans.CustomInfo20);


                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@NewTransID"].Value);
                    trans.TransactionResponse.TransID = trans.TransID.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddTransactionResubmit(AchTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Transaction_Resubmit_VT";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@NewTransID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);

                prms.Add(new SqlParameter("@TransID", trans.TransID));
                prms.Add(new SqlParameter("@RefID", trans.AchID));
                prms.Add(new SqlParameter("@Description", trans.Description));
                prms.Add(new SqlParameter("@DescDate", DateTime.Now.ToString("yyMMdd")));
                prms.Add(new SqlParameter("@TransRoute", trans.RoutingNumber));
                prms.Add(new SqlParameter("@AccountNo", trans.AccountNumber));
                prms.Add(new SqlParameter("@NameOnAccount", trans.AccountName));
                prms.Add(new SqlParameter("@OriginID", trans.OriginID));
                prms.Add(new SqlParameter("@TransType", Convert.ToInt32(trans.TransTypeID)));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@NewTransID"].Value);
                    trans.TransactionResponse.TransID = trans.TransID.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool AddTransactionResubmit(ref long NewTransID, long OrigTransID)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Insert_Transaction_Resubmit";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@NewTransID", -1);
                prm.Direction = ParameterDirection.Output;
                prms.Add(prm);
                prms.Add(new SqlParameter("@TransID", OrigTransID));
                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    NewTransID = Convert.ToInt64(cmd.Parameters["@NewTransID"].Value);
                    perform = true;
                }
                else
                {
                    NewTransID = -1;
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                NewTransID = -1;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdatePreset(AchPresetTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Wallet";
                cmd.CommandType = CommandType.StoredProcedure;

                prms.Add(new SqlParameter("@WalletID", trans.TransID));
                prms.Add(new SqlParameter("@AchID", trans.AchID));
                prms.Add(new SqlParameter("@IsEnabled", trans.IsEnabled));
                prms.Add(new SqlParameter("@Description", trans.Description));
                prms.Add(new SqlParameter("@DescDate", DateTime.Now.ToString("yyMMdd")));
                prms.Add(new SqlParameter("@TransType", trans.TransTypeID));
                prms.Add(new SqlParameter("@Secc", trans.Secc));
                prms.Add(new SqlParameter("@TransRoute", trans.RoutingNumber));
                prms.Add(new SqlParameter("@AccountNo", trans.AccountNumber));
                prms.Add(new SqlParameter("@NameOnAccount", trans.AccountName));
                prms.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@UpdatedBy", trans.UserUpdated));
                prms.Add(new SqlParameter("@CustomerID", trans.CustomerID));
                prms.Add(new SqlParameter("@CustomerName", trans.CustomerName));
                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@WalletID"].Value);
                    trans.TransactionResponse.TransID = trans.TransID.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public int ProcessWallet(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Insert_Transaction_Wallet";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
        }

        public bool ProcessWalletWS(AchPresetTransaction trans)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Insert_Transaction_Wallet_WS";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@TransID", -1);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);


            cmd.Parameters.Add(new SqlParameter("@WalletID", trans.TransID));
            cmd.Parameters.Add(new SqlParameter("@AchID", trans.AchID));
            cmd.Parameters.Add(new SqlParameter("@AddedBy", trans.UserCreated));



            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

            if (rows > 0)
            {
                trans.TransID = Convert.ToInt64(cmd.Parameters["@TransID"].Value);
                trans.TransactionResponse.TransID = trans.TransID.ToString();
                return true;
            }
            else
            {
                trans.TransactionResponse.TransID = "-1";
                return false;
            }

        }

        public bool AddCustomerACH(AchTransaction trans)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Insert_Customer_ACH_WS";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@TransID", -1);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);


            cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(trans.MerchantID)));
            cmd.Parameters.Add(new SqlParameter("@CustomerID", trans.CustomerID));
            cmd.Parameters.Add(new SqlParameter("@OriginID", trans.OriginID));
            cmd.Parameters.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
            cmd.Parameters.Add(new SqlParameter("@Description", trans.Description));
            cmd.Parameters.Add(new SqlParameter("@TransType", Convert.ToInt32(trans.TransTypeID)));
            cmd.Parameters.Add(new SqlParameter("@Secc", trans.Secc));
            cmd.Parameters.Add(new SqlParameter("@NextProcessDate", trans.NextProcessDate));
            cmd.Parameters.Add(new SqlParameter("@Amount", trans.Amount));
            cmd.Parameters.Add(new SqlParameter("@AddedBy", trans.UserCreated));

            cmd.Parameters.Add(new SqlParameter("@CustomInfo1", trans.CustomInfo1));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo2", trans.CustomInfo2));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo3", trans.CustomInfo3));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo4", trans.CustomInfo4));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo5", trans.CustomInfo5));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo6", trans.CustomInfo6));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo7", trans.CustomInfo7));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo8", trans.CustomInfo8));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo9", trans.CustomInfo9));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo10", trans.CustomInfo10));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo11", trans.CustomInfo11));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo12", trans.CustomInfo12));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo13", trans.CustomInfo13));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo14", trans.CustomInfo14));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo15", trans.CustomInfo15));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo16", trans.CustomInfo16));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo17", trans.CustomInfo17));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo18", trans.CustomInfo18));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo19", trans.CustomInfo19));
            //cmd.Parameters.Add(new SqlParameter("@CustomInfo20", trans.CustomInfo20));
            
            cmd.Parameters.Add(new SqlParameter("@MerchantIP", trans.MerchantIP));

            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

            if (rows > 0)
            {
                trans.TransactionResponse.Success = 1;
                trans.TransID = Convert.ToInt64(cmd.Parameters["@TransID"].Value);
                trans.TransactionResponse.TransID = trans.TransID.ToString();
                return true;
            }
            else
            {
                trans.TransactionResponse.TransID = "-1";
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = "Failed to add an ACH transaction for this customer.";
                return false;
            }

        }

        public bool AddCustomerFee(AchTransaction trans)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Insert_Customer_Fee_WS";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@TransID", -1);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);


            cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(trans.MerchantID)));
            cmd.Parameters.Add(new SqlParameter("@CustomerID", trans.CustomerID));
            cmd.Parameters.Add(new SqlParameter("@OriginID", trans.OriginID));
            cmd.Parameters.Add(new SqlParameter("@RefID", trans.ReferenceNumber));
            cmd.Parameters.Add(new SqlParameter("@Description", trans.Description));
            cmd.Parameters.Add(new SqlParameter("@TransType", Convert.ToInt32(trans.TransTypeID)));
            cmd.Parameters.Add(new SqlParameter("@Secc", trans.Secc));
            cmd.Parameters.Add(new SqlParameter("@NextProcessDate", trans.NextProcessDate));
            cmd.Parameters.Add(new SqlParameter("@Amount", trans.Amount));
            cmd.Parameters.Add(new SqlParameter("@AddedBy", trans.UserCreated));

            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

            if (rows > 0)
            {
                trans.TransactionResponse.Success = 1;
                trans.TransID = Convert.ToInt64(cmd.Parameters["@TransID"].Value);
                trans.TransactionResponse.TransID = trans.TransID.ToString();
                return true;
            }
            else
            {
                trans.TransactionResponse.TransID = "-1";
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = "Failed to add an ACH transaction for this customer.";
                return false;
            }

        }

        public bool UpdatePresetAmount(AchPresetTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Wallet_Amount";
                cmd.CommandType = CommandType.StoredProcedure;

                prms.Add(new SqlParameter("@WalletID", trans.TransID));
                prms.Add(new SqlParameter("@AchID", trans.AchID));
                prms.Add(new SqlParameter("@Amount", trans.Amount));
                prms.Add(new SqlParameter("@UpdatedBy", trans.UserUpdated));

                if (trans.NextProcessDate == string.Empty)
                    prms.Add(new SqlParameter("@NextProcessDate", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@NextProcessDate", trans.NextProcessDate));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {
                    trans.TransactionResponse.Success = 1;
                    trans.TransID = Convert.ToInt64(cmd.Parameters["@WalletID"].Value);
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.TransID = "-1";
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Success = 3;
                trans.TransactionResponse.Message = exc.Message;
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateTransactionCustomerID(int MerchantID, long TransID, string CustomerID)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_UpdateTransactionCustomerID";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@CustomerID", CustomerID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public Ach_BankRoutineNo GetAchBankDetails(string RoutingNumber)
        {
            Ach_BankRoutineNo achBank = null;

            try
            {                
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Search_Bank";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@TransRoute", RoutingNumber));
                cmd.Parameters.Add(new SqlParameter("@OkToAch", "Y"));

                using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild()))
                {
                    if(dr.Read())
                    {
                        achBank = new Ach_BankRoutineNo();
                        achBank.BankTRID = DataLayer.Field2IntSafe(dr["BankID"]);
                        achBank.BankAddress = dr["Address"].ToString();
                        achBank.BankCity = dr["City"].ToString();
                        achBank.BankName = dr["Bank Name"].ToString();
                        achBank.BankState = dr["State"].ToString();
                        achBank.BankZip = dr["Zip Code"].ToString();
                        achBank.NewRoutineNo = dr["New Trans Route"].ToString();
                        achBank.OkToAch = dr["Ok To Ach"].ToString();
                        achBank.RoutineNumber = dr["Trans Route"].ToString();
                        achBank.Source = dr["Source"].ToString();                         
                    }

                    dr.Close();
                }               
            }
            catch (Exception e)
            {
                    throw e;
            }

            return achBank;
        }

        public bool UpdateTransactionRelease(AchTransaction trans)
        {
            bool perform = false;

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Update_Transaction_Release";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@TransID", trans.TransID));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                    perform = true;
            }
            catch (SqlException exc)
            {
                trans.TransactionResponse.Message = exc.Message;
                throw exc;
            }

            return perform;
        }

        public bool OverrideTransactionStatus(string ZID, long transID, int userID)
        {
            bool perform = false;

            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ach_Override_Transaction_Status";
                cmd.CommandType = CommandType.StoredProcedure;

                prms.Add(new SqlParameter("@TransID",transID));
                prms.Add(new SqlParameter("@StatusID", "0"));
                prms.Add(new SqlParameter("@ZID", DataLayer.Int2Field(ZID)));
                prms.Add(new SqlParameter("@TransDate", DateTime.Now));
                prms.Add(new SqlParameter("@UserID",DataLayer.Int2Field(userID)));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (rows > 0)
                {                   
                    perform = true;
                }
                else
                {                 
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public void SuspendTransaction(long transID, int statusID, int zID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Update_Transaction_Suspend";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TransID", transID);
            cmd.Parameters.AddWithValue("@StatusID", statusID);
            cmd.Parameters.AddWithValue("@ZID", zID);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
        }
       
        // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 start
        /// <summary>
        /// PXP-3237-PXP:function to insert batchfile data
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public long InsertBatchFileUploadDetail(ArrayList prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Insert_BatchFileUploadDetail";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (intRows > 0)
                    return Convert.ToInt64(cmd.Parameters["@BatchFileUploadDetailID"].Value);

                else
                    return 0;
            }
            catch (Exception ex)
            {
                
                return 0;
            }
        }

        
        /// <summary>
        /// PXP-3237Check duplicate batch file while uploading
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="totalAmount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public DataSet GetBatchFileDetail(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Get_BatchFileDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            return ds;
        }

       
        // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, tiotal transaction By Koshlendra on 06-11-2017 End


        //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
        public void InsertTransactionRequestResponseData(string RequestID, string MerchantID, string RequestString)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertACHTransactionLog";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@RequestID", RequestID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@RequestString", RequestString));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }
        //Abarua PXP-8266 Save ACH request and Response to DB from Webhost
        public void UpdateTransactionRequestResponseData(string RequestID, string TransID, string ResponseString)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateACHTransactionLog";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@RequestID", RequestID));
                cmd.Parameters.Add(new SqlParameter("@TransID", TransID));
                cmd.Parameters.Add(new SqlParameter("@ResponseString", ResponseString));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

            }
            catch (SqlException exc)
            {
                throw exc;
            }
        }
       


    }
}
