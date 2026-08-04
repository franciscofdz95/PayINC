using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    /// <summary>
    /// Data Layer for Receipt Configuration
    /// </summary>
    public class DataBillRetry
    {
        public static List<MerchantApp> GetMerchantAppsBillRetryActionConfiguration()
        {
            List<MerchantApp> merchantAppList = new List<MerchantApp>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetBillRetryActionList";
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    bool foundExistingMerchant;

                    while (reader.Read())
                    {
                        foundExistingMerchant = false;
                        foreach (MerchantApp existingMerchant in merchantAppList)
                        {
                            if (existingMerchant.ID == DataLayer.Field2Int(reader["MerchantID"]).ToString())
                            {
                                foundExistingMerchant = true;

                                if (existingMerchant.BillRetryActionList == null) { existingMerchant.BillRetryActionList = new List<BillRetryAction>(); } //add BillRetryAction list if it doesn't exist

                                existingMerchant.BillRetryActionList.Add(new BillRetryAction()
                                {
                                    BillRetryActionID = DataLayer.Field2Int(reader["BillRetryActionID"]),
                                    Key = (BillRetryActionTypes)Enum.Parse(typeof(BillRetryActionTypes), DataLayer.Field2Str(reader["Key"]))
                                });
                                break;
                            }
                        }

                        if (!foundExistingMerchant)
                        {
                            MerchantApp merchantApp = new MerchantApp() { ID = DataLayer.Field2Int(reader["MerchantID"]).ToString() };
                            merchantApp.BillRetryActionList = new List<BillRetryAction>();
                            merchantApp.BillRetryActionList.Add(new BillRetryAction()
                            {
                                BillRetryActionID = DataLayer.Field2Int(reader["BillRetryActionID"]),
                                Key = (BillRetryActionTypes)Enum.Parse(typeof(BillRetryActionTypes), DataLayer.Field2Str(reader["Key"]))
                            });
                            merchantAppList.Add(merchantApp);
                        }
                    }
                }
            }

            return (merchantAppList.Count > 0) ? merchantAppList : null;
        }

        public static void UpdateBillRetryConfiguration(
                                        int merchantAppID,
                                        string BillRetryList,
                                        string BillRetryActionList,
                                        string MerchantCCDeclineCodes,
                                        string MerchantACHDeclineCodes)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateBillRetryConfiguration";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantAppID", merchantAppID));
                cmd.Parameters.Add(new SqlParameter("@BillRetryList", BillRetryList));
                cmd.Parameters.Add(new SqlParameter("@BillRetryActionList", BillRetryActionList));
                cmd.Parameters.Add(new SqlParameter("@MerchantCCDeclineCodes", MerchantCCDeclineCodes));
                cmd.Parameters.Add(new SqlParameter("@MerchantACHDeclineCodes", MerchantACHDeclineCodes));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static BillRetryConfiguration GetBillRetryConfigurationList(int merchantAppID)
        {
            BillRetryConfiguration config = null;
            BillRetry retry = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectBillRetryConfiguration";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppID", merchantAppID));

            using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                config = new BillRetryConfiguration();

                while (reader.Read())
                {
                    retry = new BillRetry();
                    retry.SequenceID = DataLayer.Field2Int(reader["SequenceID"]);
                    retry.DayInterval = DataLayer.Field2Int(reader["DayInterval"]);
                    retry.BillRetryID = DataLayer.Field2Int(reader["BillRetryID"]);
                    retry.DateCreated = DataLayer.Field2Date(reader["DateCreated"]);
                    config.BillRetryList.Add(retry.SequenceID, retry);
                }

                if (reader.NextResult())
                {
                    BillRetryAction action = new BillRetryAction();

                    while (reader.Read())
                    {
                        action.Key = (BillRetryActionTypes)Enum.Parse(typeof(BillRetryActionTypes), DataLayer.Field2Str(reader["Key"]));
                        action.Description = DataLayer.Field2Str(reader["Description"]);
                        action.BillRetryActionID = DataLayer.Field2Int(reader["BillRetryActionID"]);
                        config.BillRetryActionList.Add(action.Key.ToString(), action);
                    }

                    if (action != null)
                        config.BillRetryActionID = action.BillRetryActionID;
                }
            }

            return config;
        }

        public static DataTable GetDeclineRecyclerReport(int merchantID, DateTime startDate, DateTime endDate)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_ReportDeclineRecyclerRecurringLog";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@StartDate", startDate));
                cmd.Parameters.Add(new SqlParameter("@EndDate", endDate));

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

                return dt;
            }
        }

        public static List<DeclineCode> GetAvailableDeclineCodes()
        {
            List<DeclineCode> declineCodes = new List<DeclineCode>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetDeclineRecyclerDeclineCodes";
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (reader.Read())
                    {
                        declineCodes.Add(new DeclineCode()
                        {
                            Code = (string)reader["DeclineCode"],
                            DeclineDescription = (string)reader["DeclineDesc"],
                            PaymentType = (PaymentTypes)Enum.Parse(typeof(PaymentTypes), (string)reader["PaymentType"])
                        });
                    }
                }
            }

            return (declineCodes.Count > 0) ? declineCodes : null;
        }

        public static List<DeclineCode> GetMerchantDeclineCodes(int merchantAppID)
        {
            List<DeclineCode> declineCodes = new List<DeclineCode>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetMerchantDeclineCodes";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantAppID));

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (reader.Read())
                    {
                        declineCodes.Add(new DeclineCode()
                        {
                            Code = (string)reader["DeclineCode"],
                            DeclineDescription = (string)reader["DeclineDesc"],
                            PaymentType = (PaymentTypes)Enum.Parse(typeof(PaymentTypes), (string)reader["PaymentType"])
                        });
                    }
                }
            }

            return (declineCodes.Count > 0) ? declineCodes : null;
        }

        #region Bill Retry Reports

        public static DataTable GetDailyStatsReport(DateTime rundate)
        {
            if (rundate == null) { throw new ArgumentNullException("rundate"); }
            if (rundate == DateTime.MinValue) { throw new ArgumentOutOfRangeException("rundate"); }

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_ReportRecurringLogDailyStats";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Date", rundate));

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

                return dt;
            }
        }

        public static DataTable GetDailyStatsReportACH(DateTime rundate)
        {
            if (rundate == null) { throw new ArgumentNullException("rundate"); }
            if (rundate == DateTime.MinValue) { throw new ArgumentOutOfRangeException("rundate"); }

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "ach_ReportRecurringLogDailyStats";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Date", rundate));

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringACHBuild());

                return dt;
            }
        }

        /// <summary>
        /// Just gets a list of MerchantID's that have configured bill retry settings
        /// </summary>
        /// <returns></returns>
        public static Hashtable GetSubscribedMerchantList()
        {
            Hashtable ht = new Hashtable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetBillRetryMerchantIDList";
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        ht.Add(int.Parse(row["MerchantID"].ToString()), int.Parse(row["MerchantID"].ToString()));
                    }
                }

                return (ht.Count > 0) ? ht : null;
            }
        }

        #endregion
    }
}
