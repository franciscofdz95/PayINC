using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataCCBatchDeposits
    {
        public static DataTable GetReportSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportSummary2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetBatchDepositSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchSummary2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetTransactionSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportTransactionSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetBatchDepositDetail(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetBatchDepositDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // removed by tol

        //public static int GetBatchDepositDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        //{
        //    string rows = string.Empty;

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_ReportBatchDetails_PagingCountV2";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return Convert.ToInt32(rows);
        //}

        // removed by tol

        //public static DataTable GetBatchDepositDetailTotals(Hashtable prms)
        //{
        //    DataTable dt = null;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportBatchDetails_Total";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return dt;
        //}

        public static DataTable GetBatchSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchData";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }


        public static DataTable GetBatchSummaryPaging(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchData_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // commented out by tol

        //public static int GetBatchSummaryPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        //{
        //    string rows = string.Empty;

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_ReportBatchData_PagingCount";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return Convert.ToInt32(rows);
        //}

        // commented out by tol

        //public static DataTable GetBatchSummaryTotals(Hashtable prms)
        //{
        //    DataTable dt = null;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportBatchData_Totals";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return dt;
        //}

        public static DataTable GetBatchDepositMTDSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchMTDSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetBatchSummary_CardTypes(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchSummary_CardTypes";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetBatchDepositMTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchMTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetBatchDepositYTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchYTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetAdjustmentSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportAdjustmentSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetAdjustmentDetail(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportAdjustmentDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetAdjustmentDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportAdjustmentDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;

        }

        // commented out by tol

        //public static int GetAdjustmentDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        //{
        //    string rows = string.Empty;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportAdjustmentDetails_PagingCount";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return Convert.ToInt32(rows);
        //}

        //public static DataTable GetAdjustmentDetailTotals(Hashtable prms)
        //{
        //    DataTable dt = null;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportAdjustmentDetails_Totals";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return dt;
        //}

        public static DataTable GetAdjustmentMTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportAdjustmentMTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetAdjustmentYTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportAdjustmentYTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        /// <summary>
        /// Deprecated! Depreciated! Use DataAccess.DataMeritusAlertsDao.GetMeritusAlerts() instead
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public static IList<MeritusAlert> GetAlerts(Hashtable prms)
        {
            DataMeritusAlerts dataMA = DataAccess.DataMeritusAlertsDao;
            return dataMA.GetMeritusAlerts(prms);
        }

        public static MeritusQuote GetQuotes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusQuote";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            MeritusQuote item = null;

            while (dr.Read())
            {
                item = new MeritusQuote();
                item.UID = dr["UID"].ToString();
                item.QuoteID = Convert.ToInt32(dr["QuoteID"]);
                item.Subject = dr["Subject"].ToString();
                item.URL = dr["URL"].ToString();
                item.HTMLContent = dr["HTMLContent"].ToString();
                item.QuoteDate = DataLayer.Field2Date(dr["QuoteDate"]);
                item.DisabledDate = DataLayer.Field2Date(dr["DisabledDate"]);
            }

            dr.Close();
            return item;
        }

        /// <summary>
        /// Deprecated! Depreciated! Use DataAccess.DataMeritusNewsDao.GetMeritusNews() instead
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public static IList<MeritusNews> GetNews(Hashtable prms)
        {
            DataMeritusNews dataMN = DataAccess.DataMeritusNewsDao;
            return dataMN.GetMeritusNews(prms);
        }

        public static int InsertMeritusAlertsSplashLog(int AlertID, string UserUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMeritusAlertsSplashLog";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@AlertID", AlertID);
            prms.Add("@UserUID", UserUID);

            DataLayer.AppendParamters(cmd, prms);

            return Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
        }

        public static DataTable GetDailyBreakdownSummary(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportDailyBreakdown";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        #region Advanced Reports

        /// <summary>
        /// Advanced Reports 
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>

        public static DataSet GetRetrievalSummaryReport(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_RetrievalSummaryDetailV2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        /// <summary>
        /// GetProcessingHistoryByMID PXP-15358
        /// </summary>
        /// <param name="prms">PageSize, CurrentPage,StartDate,EndDate & MerchantID</param>
        /// <returns></returns>
        public static DataSet GetProcessingHistoryByMID(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_ProcessingHistoryDetailsByMID";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        /// <summary>
        /// GetProcessingHistoryByLegal PXP-15358
        /// </summary>
        /// <param name="prms">PageSize, CurrentPage,StartDate,EndDate & MerchantID</param>
        /// <returns></returns>
        public static DataSet GetProcessingHistoryByLegal(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_ProcessingHistoryDetailsByLegal";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }


        public static DataSet GetChargebackSummaryReport(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_ChargebackSummaryDetailV2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        public static DataSet GetPreResolvedSummaryReport(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_PreResolvedSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetChargebackMonitor(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_ChargebackMonitor";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetChargebackMonitorV2(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_ChargebackMonitorV2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetChargebackRefund(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_CBRefundComaprisonV2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetDeclineSummaryReport(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_DeclineSummaryDetail";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetAccountSummaryReport(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_CorporateAccountSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetMonthlyThresholdSummary(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_MonthlyThresholdsv2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetMonthlyThresholdSummary2(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_MonthlyThresholds";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetBinDetailsSummary(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_BinDetailsSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // todo: eventually remove this sp
        //public static DataSet GetTransactionBreakdown(Hashtable prms)
        //{
        //    DataSet dt = null;
        //    SqlCommand cmd = new SqlCommand();
        //    
        //    cmd.CommandText = "sp_AdvReports_TransactionBreakdown";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);
        //    dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        //    return dt;
        //}

        public static DataTable GetTransactionBreakdownAVS(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();

            if (prms != null)
            {

                cmd.CommandText = "sp_AdvReports_TransactionBreakdownAVSv2";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());
            }

            return dt;
        }

        public static DataTable GetTransactionBreakdownAmount_Paging(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();

            if (prms != null)
            {

                cmd.CommandText = "sp_AdvReports_TransactionBreakdownAmount_Pagingv2";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());
            }

            return dt;
        }

        public static int GetTransactionBreakdownAmount_PagingCount(Hashtable prms)
        {
            int ret = 0;
            SqlCommand cmd = new SqlCommand();

            if (prms != null)
            {
                cmd.CommandText = "sp_AdvReports_TransactionBreakdownAmount_PagingCountv2";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                ret = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }

            return ret;
        }

        public static DataTable GetTransactionBreakdownTotals(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_TransactionBreakdown_TotalsV3";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        #endregion

        public static DataTable GetBatchData(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SearchBatchData";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetCorporateOverviewReport(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_AdvReports_CorporateOverview";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataSet GetPxpDailySummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_pxpBatch";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public static DataSet GetPxpDailySummaryTotal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_pxpBatchTotals";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds;
        }

        public static DataSet GetRDRBillingStatement(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "dbo.sp_AdvReports_RDRBilling_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }


        ///  DM-5536 by Jorge
        public static DataSet GetReserveLedger(Hashtable prms)
        {
            DataSet dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "dbo.sp_ReportReserveLedger";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
//Ani: DM-5984
        /// <summary>
        /// 
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public static DataTable GetBatchDepositDetailsReport(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportBatchDepositDetail";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
    }
}
