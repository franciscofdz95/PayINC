using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataRisk
    {
        private static DataRisk m_Instance;

        public static DataRisk GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataRisk();

            return m_Instance;
        }

        public SqlDataReader GetBatch(int BatchID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@BatchID", BatchID));

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public IList<GenericListItem> GetReleasedBy(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_ReleasedBy";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["ReleasedBy"].ToString();
                item.ItemValue = dr["ReleasedBy"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetFraudReasons(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchFraudReasons";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Reason"].ToString();
                item.ItemValue = dr["ReasonID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetHeldBy(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_HeldBy";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["HeldBy"].ToString();
                item.ItemValue = dr["StatusID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetBatchStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_Status";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["ID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetBatchExceptions(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_BatchExceptions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["RiskID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public DataSet GetMerchantRiskParameters(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Risk_MerchantRiskParameters";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetMerchantIPBlocks(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchIPBlocks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetMerchantDeviceBlocks(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDeviceBlocks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public SqlDataReader GetMerchantCountryBlock(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MerchantCountryBlock";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public int InsertIPBlock(IPBlock block)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertIPBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", block.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@A1", block.A1));
            cmd.Parameters.Add(new SqlParameter("@A2", block.A2));
            cmd.Parameters.Add(new SqlParameter("@A3", block.A3));
            cmd.Parameters.Add(new SqlParameter("@A4", block.A4));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", block.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@DateUpdated", block.DateUpdated));
            cmd.Parameters.Add(new SqlParameter("@ReasonID", Convert.ToInt32(block.ReasonID)));
            cmd.Parameters.Add(new SqlParameter("@ReasonDesc", block.ReasonDesc));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public int InsertDeviceBlock(DeviceBlock block)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertDeviceBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", block.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@DeviceID", block.DeviceID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", block.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@DateUpdated", block.DateUpdated));
            cmd.Parameters.Add(new SqlParameter("@ReasonID", block.ReasonID));
            cmd.Parameters.Add(new SqlParameter("@ReasonDesc", block.ReasonDesc));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            return intRows;
        }

        public DataSet GetCrawlersPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCrawlersPaging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public int GetCrawlersPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCrawlersPagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

            return Convert.ToInt32(rows);
        }

        public DataSet GetWebsiteURLs(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchWebsiteURLs";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public IDictionary<string, WebsiteURL> GetWebsiteURLCol(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchWebsiteURLs";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IDictionary<string, WebsiteURL> list = new Dictionary<string, WebsiteURL>();
            WebsiteURL item = null;

            while (dr.Read())
            {

                item = new WebsiteURL();
                item.URL = dr["URL"].ToString().ToUpper();
                item.URLID = dr["URLID"].ToString(); ;
                item.Enabled = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item.URL, item);
            }

            dr.Close();

            return list;
        }

        public DataSet GetMerchantCardNumberBlocks(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCardNumberBlocks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public int InsertWebsiteURL(WebsiteURL url)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertWebsiteURL";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", url.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@URL", url.URL));
            cmd.Parameters.Add(new SqlParameter("@Enabled", url.Enabled));
            cmd.Parameters.Add(new SqlParameter("@URLTypeID", url.URLTypeID));
            cmd.Parameters.Add(new SqlParameter("@CrawlURL", url.CrawlURL));
            cmd.Parameters.Add(new SqlParameter("@CheckTC", url.CheckTC));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", url.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int InsertTerms(TermsCondition terms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTerms";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", terms.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Name", terms.Name));
            cmd.Parameters.Add(new SqlParameter("@Terms", terms.Description));
            cmd.Parameters.Add(new SqlParameter("@ShortDesc", terms.ShortDescription));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", terms.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int InsertCardNumberBlock(CreditCardBlock block)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCardNumberBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", block.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CardNumber", block.CardNumber));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", block.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@ReasonID", block.ReasonID));
            cmd.Parameters.Add(new SqlParameter("@ReasonDesc", block.ReasonDesc));
            cmd.Parameters.Add(new SqlParameter("@IsWhiteList", block.IsWhiteList));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int DeleteIPBlock(IPBlock block)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteIPBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@IPBlockID", block.IPBlockID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", block.MerchantID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int DeleteDeviceBlock(DeviceBlock block)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteDeviceBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@DeviceBlockID", block.DeviceBlockID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", block.MerchantID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int DeleteWebsiteURL(WebsiteURL url)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteWebsiteURL";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@URLID", url.URLID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", url.MerchantID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public IList<TermsCondition> GetTermsConditions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTermConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<TermsCondition> list = new List<TermsCondition>();
            TermsCondition item = null;

            while (dr.Read())
            {

                item = new TermsCondition();
                item.Name = dr["Name"].ToString();
                item.Description = dr["Description"].ToString(); ;
                item.TCID = dr["TCID"].ToString();
                item.ShortDescription = dr["ShortDesc"].ToString();


                item.TCSchedule.IsEnabled = DataLayer.Field2Bool(dr["IsEnabled"]);
                item.TCSchedule.IsEndDate = DataLayer.Field2Bool(dr["IsEndDate"]);

                if (dr["OccurID"] != DBNull.Value)
                    item.TCSchedule.OccurenceOption = (OccurenceOptions)dr["OccurID"];

                if (dr["MonthlyOption"] != DBNull.Value)
                    item.TCSchedule.MontlyOption = (MontlyOptions)dr["MonthlyOption"];

                if (dr["DayNum"] != DBNull.Value)
                    item.TCSchedule.DayOfMonthOption = (DayOfMonthOptions)dr["DayNum"];

                if (dr["MonthNum"] != DBNull.Value)
                    item.TCSchedule.MonthOfYearOption = (MonthOfYearOptions)dr["MonthNum"];

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public DataSet GetTermsConditionsDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTermConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public string SelectLastCrawl(string URLID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectLastCrawl";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@URLID", URLID));

            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        }

        public int UpdateWebsiteURLCheckTCStatus(WebsiteURL url)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateWebsiteURLCheckTCStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@URLID", url.URLID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", url.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CheckTC", url.CheckTC));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", url.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int UpdateWebsiteURLCrawlURLStatus(WebsiteURL url)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateWebsiteURLCrawlURLStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@URLID", url.URLID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", url.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CrawlURL", url.CrawlURL));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", url.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int UpdateWebsiteURL(WebsiteURL url)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateWebsiteURL";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@URLID", url.URLID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", url.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Enabled", url.Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", url.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int UpdateApprovedContent(string CrawlerID, string URLID, string MerchantID, bool Enabled, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateApprovedContent";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@CrawlerID", CrawlerID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@URLID", URLID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public bool UpdateTermsSchedule(CreditCardTransaction trans)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Insert_Recurring";
                cmd.CommandType = CommandType.StoredProcedure;

                prms.Add(new SqlParameter("@TCID", trans.TransID));
                prms.Add(new SqlParameter("@MerchantID", trans.MerchantID));
                prms.Add(new SqlParameter("@OccurID", trans.Schedule.OccurenceOption));
                if (trans.Schedule.MontlyOption == MontlyOptions.None)
                    prms.Add(new SqlParameter("@MonthlyOption", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthlyOption", trans.Schedule.MontlyOption));

                if (trans.Schedule.DayOfMonthOption == DayOfMonthOptions.None)
                    prms.Add(new SqlParameter("@DayNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@DayNum", trans.Schedule.DayOfMonthOption));

                if (trans.Schedule.MonthOfYearOption == MonthOfYearOptions.None)
                    prms.Add(new SqlParameter("@MonthNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@MonthNum", trans.Schedule.MonthOfYearOption));

                if (trans.Schedule.WeekdayOption == WeekdayOptions.None)
                    prms.Add(new SqlParameter("@WeekDay", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekDay", trans.Schedule.WeekdayOption));

                if (trans.Schedule.WeekOption == WeekOptions.None)
                    prms.Add(new SqlParameter("@WeekNum", DBNull.Value));
                else
                    prms.Add(new SqlParameter("@WeekNum", trans.Schedule.WeekOption));

                prms.Add(new SqlParameter("@StartDate", trans.Schedule.StartDate));

                prms.Add(new SqlParameter("@IsEndDate", trans.Schedule.IsEndDate));
                //prms.Add(new SqlParameter("@ScheduleDate", trans.Schedule.StartDate));
                prms.Add(new SqlParameter("@ScheduleDate", trans.Schedule.ScheduleDate));
                prms.Add(new SqlParameter("@IsEnabled", trans.Schedule.IsEnabled));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                {
                    trans.TransactionResponse.RecurID = cmd.Parameters["@Recur_ID"].Value.ToString();
                    perform = true;
                }
                else
                {
                    trans.TransactionResponse.RecurID = "-1";
                    perform = false;
                }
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

        public int UpdateTermsConditionsSchedule(string TCID, string MerchantID, Schedule schedule)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTermsConditionsSchedule";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TCID", TCID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));

            cmd.Parameters.Add(new SqlParameter("@OccurID", schedule.OccurenceOption));
            cmd.Parameters.Add(new SqlParameter("@IsEndDate", schedule.IsEndDate));
            cmd.Parameters.Add(new SqlParameter("@IsEnabled", schedule.IsEnabled));

            if (schedule.MontlyOption == MontlyOptions.None)
                cmd.Parameters.Add(new SqlParameter("@MonthlyOption", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@MonthlyOption", schedule.MontlyOption));

            if (schedule.DayOfMonthOption == DayOfMonthOptions.None)
                cmd.Parameters.Add(new SqlParameter("@DayNum", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@DayNum", schedule.DayOfMonthOption));

            if (schedule.MonthOfYearOption == MonthOfYearOptions.None)
                cmd.Parameters.Add(new SqlParameter("@MonthNum", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@MonthNum", schedule.MonthOfYearOption));



            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public int UpdateTermsConditionsEnable(string TCID, string MerchantID, bool Enabled, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTermsConditionsEnable";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TCID", TCID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public int UpdateTermsConditionsStatus(string TCID, string MerchantID, int StatusID, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTermsConditionsStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TCID", TCID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@StatusID", StatusID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public int InsertCrawler(string MerchantID, string URLID, string URL, string UserCreated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCrawler";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@URLID", URLID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@URL", URL));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserCreated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public int DeleteCardNumberBlock(CreditCardTransaction block)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteCardNumberBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@CardNumberBlockID", block.TransID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", block.MerchantID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public bool IsCountryIPBlocked(string MerchantID, string Country, int action)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckCountryBlockIP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Code2", Country));
            cmd.Parameters.Add(new SqlParameter("@StatusID", action));

            return CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB()).ToString(), 0) > 0;
        }

        public SqlDataReader GetAvailableCountries(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCountryCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public int UpdateMerchantRiskParameter(MerchantRiskParameter param)
        {
            //DM-6026
            if (string.IsNullOrEmpty(param.UID) || Constant.MaxVolumeIds.Contains(param.RiskID))
            {
                return 0;
            }
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Risk_Update_Parameter";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", param.UID));
            cmd.Parameters.Add(new SqlParameter("@Threshold", param.Threshold));
            cmd.Parameters.Add(new SqlParameter("@Enable", param.Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", param.UserUpdated));
            //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants Start  
            cmd.Parameters.Add(new SqlParameter("@MCC", param.MCC));
            //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants End  
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int UpdateMerchantBINCountries(int MerchantID, string CountryCode, bool Enabled, string UserName, int StatusID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Risk_Update_BINCountries";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CountryCode ", CountryCode));
            cmd.Parameters.Add(new SqlParameter("@EnabledBIN", Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserName));
            cmd.Parameters.Add(new SqlParameter("@StatusID", StatusID));


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            return intRows;
        }

        public int UpdateMerchantIPCountries(int MerchantID, string CountryCode, bool Enabled, string UserName, int StatusID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Risk_Update_IPCountries";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CountryCode ", CountryCode));
            cmd.Parameters.Add(new SqlParameter("@EnabledIP", Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserName));
            cmd.Parameters.Add(new SqlParameter("@StatusID", StatusID));
            


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int UpdateMerchantAppTransDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Update_MerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }
   
        public int UpdateMerchantAppTransFraudXPDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Update_MerchantApp_FraudXP";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;

        }

        public bool VoidBatch(int MerchantID, int BatchID, string UserName, int StatusID)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Batch_Void";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@BatchID", BatchID));
                cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
                cmd.Parameters.Add(new SqlParameter("OrigStatusID", StatusID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool ReleaseBatch(int MerchantID, int BatchID, string UserName, int StatusID)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Batch_Release";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@BatchID", BatchID));
                cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
                cmd.Parameters.Add(new SqlParameter("@OrigStatusID", StatusID));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (rows > 0)
                    perform = true;
                else
                    perform = false;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool HoldBatch(int MerchantID, int BatchID, string UserName, int StatusID)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Batch_Update_Hold";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
                cmd.Parameters.Add(new SqlParameter("@BatchID", BatchID));
                cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
                cmd.Parameters.Add(new SqlParameter("@OrigStatusID", StatusID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                perform = true;
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public DataSet GetBatchHeader(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_Header";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_BatchSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchPreview(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_BatchPreview";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchReleased(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_ReleasedSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetHoldSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_HoldSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetVoidedSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_VoidedSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_Details";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
            return ds;
        }

        public DataSet GetTransIDDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTransactionDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchPreviewDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_BatchPreviewDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchReleasedDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_ReleasedDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetCrawlers(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCrawlers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetBatchSuspenseRate(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportBatchSuspenseRates";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetSuspenseReasons(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportSuspenseReasons";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetAVSSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportAVSSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetCVVSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportCVVSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetDeclineRatios(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportDeclineRatios";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetDeclineReasons(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportDeclineReasons";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetDeclineRiskRatios(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportDeclineRiskRatios";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataTable GetRiskExceptions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRiskExceptions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
            return ds.Tables[0];
        }

        public DataSet GetManagerDailyReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportManagerDaily";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public int InsertCashAdvance(CashAdvance cashAdv)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCashAdvance";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", cashAdv.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", cashAdv.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@StatusID", cashAdv.StatusID));
            cmd.Parameters.Add(new SqlParameter("@LenderID", cashAdv.LenderID));
            cmd.Parameters.Add(new SqlParameter("@HoldbackPct", cashAdv.HoldbackPct));
            cmd.Parameters.Add(new SqlParameter("@AmountBorrowed", cashAdv.AmountBorrowed));
            cmd.Parameters.Add(new SqlParameter("@PaybackAmount", cashAdv.PaybackAmount));
            cmd.Parameters.Add(new SqlParameter("@CollectionMethodID", cashAdv.CollectionMethodID));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", cashAdv.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@DateFunded", DataLayer.Date2Field(cashAdv.DateFunded)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateCashAdvance(CashAdvance cashAdv)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateCashAdvance";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@CashAdvanceID", cashAdv.CashAdvanceID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", cashAdv.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", cashAdv.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@StatusID", cashAdv.StatusID));
            cmd.Parameters.Add(new SqlParameter("@LenderID", cashAdv.LenderID));
            cmd.Parameters.Add(new SqlParameter("@HoldbackPct", cashAdv.HoldbackPct));
            cmd.Parameters.Add(new SqlParameter("@AmountBorrowed", cashAdv.AmountBorrowed));
            cmd.Parameters.Add(new SqlParameter("@PaybackAmount", cashAdv.PaybackAmount));
            cmd.Parameters.Add(new SqlParameter("@CollectionMethodID", cashAdv.CollectionMethodID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", cashAdv.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@DateFunded", DataLayer.Date2Field(cashAdv.DateFunded)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public DataSet GetCashAdvance(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCashAdvance";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetCashAdvanceLender(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCashAdvanceLender";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetCashAdvanceCollection(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCashAdvanceCollection";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetCashAdvanceStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCashAdvanceStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetCountryBlockBin(int MerchantID, int StatusID)
        {
            return GetCountryBlockBin(MerchantID, null, StatusID);
        }

        public SqlDataReader GetCountryBlockBin(int MerchantID, string CountryCode, int StatusID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCountryBlockBin";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@StatusID", StatusID));

            if (!string.IsNullOrEmpty(CountryCode))
            {
                cmd.Parameters.Add(new SqlParameter("@CountryCode", CountryCode));
            }

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public SqlDataReader GetCountryBlockIP(int MerchantID ,int StatusID)
        {
            return GetCountryBlockIP(MerchantID, null, StatusID);
        }

        public SqlDataReader GetCountryBlockIP(int MerchantID, string CountryCode, int StatusID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCountryBlockIP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@StatusID", StatusID));

            if (!string.IsNullOrEmpty(CountryCode))
            {
                cmd.Parameters.Add(new SqlParameter("@CountryCode", CountryCode));
            }

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }


        /// <summary>
        /// populates availabe card currencies for a merchant app. As of now (2013/05/24) 
        /// this method is called exclusively for Borgun.
        /// </summary>
        /// <param name="app">Merchant app to populate card currencies: THIS SHOULD BE A BORGUN MERCHANT</param>
        public void LoadAvailableCurrencies(MerchantApp app)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAvailableMerchantCardCurrency";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantID", app.ID);
            cmd.Parameters.AddWithValue("@PlatformUID", app.AuthPlatformUID);

            app.AvailableCardCurrencies.Clear();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                {
                    MerchantCardCurrency mcc = new MerchantCardCurrency();

                    mcc.CurrencyNum = rdr["CurrencyNum"].ToString();
                    mcc.CurrencyCode = rdr["CurrencyCode"].ToString();
                    mcc.PlatformCurrencyCardID = int.Parse(rdr["PlatformCardCurrencyID"].ToString());
                    mcc.CardType = (CardType)int.Parse(rdr["CardTypeID"].ToString());

                    app.AvailableCardCurrencies.Add(mcc);
                }

                rdr.Close();
            }
            
        }

        /// <summary>
        /// method sets the card types the merchant can process based on MerchantCardCurrency
        /// object. As of now (2013/05/24) this method is called exclusively for Borgun. All
        /// platforms will read card types from bit field columns in the MerchantApp table
        /// </summary>
        /// <param name="app">Merchant app to set: THIS SHOULD BE A BORGUN MERCHANT</param>
        public void SetAvailableCardTypes(MerchantApp app)
        {
            app.Visa = false;
            app.MasterCard = false;
            app.AmericanExpress = false;
            app.AmexOP = false;
            app.DiscoverNovus = false;
            app.Jcb = false;

            foreach (MerchantCardCurrency mcc in app.AvailableCardCurrencies)
            {
                switch (mcc.CardType)
                {
                    case CardType.CT_307_AMEX_03_15:
                        app.AmericanExpress = true;
                        break;

                    case CardType.CT_302_Discover_06_16:
                        app.DiscoverNovus = true;
                        break;

                    case CardType.CT_306_VISA_04_16:
                        app.Visa = true;
                        break;

                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_315_MasterCard_07_16:
                        app.MasterCard = true;
                        break;

                    case CardType.CT_309_JCB_03_16:
                        app.Jcb = true;
                        break;

                    default:
                        break;
                }
            }
                

        }

        public int UpdateMerchantCardCurrency(int merchantID, string plCardCurrencyIds)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Update_MerchantCardCurrency";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantID", merchantID);
            cmd.Parameters.AddWithValue("@PlatformCardCurrencyIDList", plCardCurrencyIds);

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }

        public int DeleteMerchantBinBlock(int merchantID, int binlistID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteMerchantBinBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@BinBlockID", binlistID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }

        public SqlDataReader GetBinListByBinNumber(long binNumber)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectBinRange";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@BinNumber", binNumber));

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public int AddMerchantBinBlock(int merchantId, int binlistID, string reason, string userUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantBinBlock";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@BinListID", binlistID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));
            cmd.Parameters.Add(new SqlParameter("@Reason", reason));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", userUpdated));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }

        public int UpdateCompassPlatformParameters(int merchantId, string divisionNumber)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdatePlatformCompass";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@DivisionNumber", divisionNumber));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }


        public DataSet GetBatchSummaryPaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRisk_BatchSummary_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public DataSet GetBatchDetailsPaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Batch_Details_paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
            return ds;
        }

        public List<GenericListItem> GetChargebackPrograms(string cbCardTypeId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBAssocProgram";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ChargebackCardID", cbCardTypeId);

            List<GenericListItem> cbCardTypes = new List<GenericListItem>();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    cbCardTypes.Add(new GenericListItem()
                    {
                        ItemText = rdr["ProgramName"].ToString(),
                        ItemValue = rdr["ChargebackCardProgramID"].ToString()
                    });
                }

                rdr.Close();
            }

            return cbCardTypes;
        }

        public void AddMerchantCBAssocProgram(CBAssociationProgram association)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantCBAssocProgram";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ZID", association.ZID);
            cmd.Parameters.AddWithValue("@ChargebackCardID", association.ChargebackCardID);
            cmd.Parameters.AddWithValue("@ChargebackCardProgramID", association.ChargebackCardProgramID);
            cmd.Parameters.AddWithValue("@ProgramMonth", association.ProgramMonth);
            cmd.Parameters.AddWithValue("@ProgramStartDate", association.StartProgramDate);
            cmd.Parameters.AddWithValue("@DateReceived", association.DateReceived.Date);
            cmd.Parameters.AddWithValue("@UserCreated", association.UserCreated);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public List<CBAssociationProgram> GetMerchantCBAssocProgramHistory(int zid)
        {
            List<CBAssociationProgram> history = new List<CBAssociationProgram>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantCBAssocProgram";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ZID", zid);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    history.Add(new CBAssociationProgram()
                    {
                        ChargebackProgramID = CommonUtility.Util.if_i(rdr["ChargebackProgramID"], 0),
                        ZID = zid,
                        AssociationProgramName = rdr["ProgramName"].ToString(),
                        CalendarMonth = CommonUtility.Util.if_i(rdr["CalendarMonth"], 0),
                        CalendarYear = CommonUtility.Util.if_i(rdr["CalendarYear"], 0),
                        CardAssociationName = rdr["CardName"].ToString(),
                        ChargebackCardID = CommonUtility.Util.if_i(rdr["ChargebackCardID"], 0),
                        ChargebackCardProgramID = CommonUtility.Util.if_i(rdr["ChargebackCardProgramID"], 0),
                        ProgramMonth = rdr["ProgramMonth"].ToString(),
                        UserCreated = rdr["UserCreated"].ToString(),
                        DateReceived = CommonUtility.Util.if_date(rdr["DateReceived"].ToString(), DateTime.MinValue),
                        DateCreated = CommonUtility.Util.if_date(rdr["DateCreated"].ToString(), DateTime.MinValue)
                    });
                }

                rdr.Close();
            }

            return history;
        }

        public void DeleteMerchantCBAssocProgram(int cbProgramId, string deletedBy)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantCBAssocProgram";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ChargebackProgramID", cbProgramId);
            cmd.Parameters.AddWithValue("@DeletedBy", deletedBy);
            cmd.Parameters.AddWithValue("@Deleted", true);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        //Added by Koshlendra for PXP-3529: Zeus: Set default Risk parameters when assing PaymentXP access to merchant Start  
        public DataSet GetMerchantRiskParameterMCC(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Risk_GetMerchantRiskParameterMCC";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
           
        }
        //Added by Koshlendra for PXP-3529: Zeus: Set default Risk parameters when assing PaymentXP access to merchant End  

        //DM-6032 Raul Vazquez 
        public bool IsAllowedTransVolume(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_IsAllowedTransVolume";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                SqlParameter prmReturnValue = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prmReturnValue.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(prmReturnValue);

                DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

                int returnValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);
                if (returnValue <= 0)
                {
                    return false;
                }
            }
            catch (Exception)
            {
            }
            return true;
        }

        //DM-6026 Raul Vazquez
        public int UpdateMonthlyTransactionVolume(MerchantRiskParameter param, string merchantAppUid)
        {
            if (!Constant.MaxVolumeIds.Contains(param.RiskID))
            {
                return 0;
            }
            else if (string.IsNullOrEmpty(param.UID) && !param.Enabled && param.Threshold <= 0)
            {
                return 0;
            }
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Update_MonthlyTransactionVolume";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", merchantAppUid));
            cmd.Parameters.Add(new SqlParameter("@RiskUID", string.IsNullOrEmpty(param.UID) ? null : param.UID));
            cmd.Parameters.Add(new SqlParameter("@RiskID", param.RiskID));
            cmd.Parameters.Add(new SqlParameter("@Threshold", param.Threshold));
            cmd.Parameters.Add(new SqlParameter("@Enable", param.Enabled));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", param.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }
    }
}
