using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Threading.Tasks;

namespace PaymentXP.DataObjects
{
    public class DataBankFiles
    {

        private static DataBankFiles m_Instance;

        public static DataBankFiles GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataBankFiles();
            return m_Instance;
        }

        public DataSet GetDownGradeSummaryReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportDownGradeSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet Get45DaysInactivityReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report45DaysInactivity";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetDownGradeDetailsReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportDownGradeDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetRejuvenateRetrievals_MCB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRejuvenateRetrievals_MCB";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetRejuvenateRetrievals_IRN(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRejuvenateRetrievals_IRN";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiRetrievals_MCB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerifiRetrievals_MCB";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiChargebacks_MCB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerifiChargebacks_MCB";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiChargebacks_Harris(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChargebacks_Harris";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiRetrievals_IRN(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerifiRetrievals_IRN";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiChargebacks_IRN(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerifiChargebacks_IRN";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiRetrievals_Meritus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerifiRetrievals_Meritus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetRetrievals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRetrievals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetVerifiChargebacks_Meritus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerifiChargebacks_Meritus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetTMSChargebacks_Meritus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTMSChargebacks_Meritus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetNoneProcessingMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportNoneProcessingMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetACHPReturns(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Return_Process_Email_PReturns";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetNewPRINAlert(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_NewPRINAlert";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }


        public DataSet GetACHPReturnsStopEFTFrom(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Return_Process_StopEFTFrom";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetReportCashAdvanceWatcher(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_CashAdvance_Watcher";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetReportNOCWatcher(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_NOC_Watcher";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public DataSet GetReportDCAPendings(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Pending_OnlineApps";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetReportDailyDealCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Daily_Deal_Count";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetDailyReportMerchantStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMerchantStatusHistory_Daily";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetReportNcal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Ncal";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetReportNcalApprovedMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Ncal_Approved_Merchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetReportMD033QA(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMD033_QA";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringFDRDBBuild());
        }

        public DataSet GetTransactionReportByDay(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_TransactionReportByDay";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringReportTransDB());
        }

        public DataSet GetReportMD032QA(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMD032_QA";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringFDRDBBuild());
        }

        public DataSet GetReportDailyAgent(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Daily_Agent_Reporting";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetReportDailyTop20Partners(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Daily_Agent_Top20";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }



        public DataSet GetReportDailyAgentSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_Daily_Deal_Count_By_Agent";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetBatchdata(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectBatchdata";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetChargebacks(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChargebacks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetCashAdvanceReport_Meritus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportCashAdvance";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetDailyActivity(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_DailyActivity";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetDailyActivityMask(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_DailyActivity_Mask";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }


        public DataSet GetDailyActivityPlexus()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_DailyActivity_Plexus";
            cmd.CommandType = CommandType.StoredProcedure;


            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetDailyActivityGlobalAcademic(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_DailyActivity_GlobalAcedemicCentre";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }
        //Added by abarua PXP-6964
        public DataSet GetDailyActivityNABMerchant(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_DailyNABmerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetDailyActivityUnencrypted(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_DailyActivity_Unencrypted";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetPYR(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_PYR";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetJAI(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_PXPSettlementDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetPCIUpload(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_PCI_Upload";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRejuvenateChargebacks_MCB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRejuvenateChargebacks_MCB";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetRejuvenateChargebacks_IRN(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRejuvenateChargebacks_IRN";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        /// <summary>
        /// method to get fullfilment NDX list for report purpose
        /// </summary>
        /// <returns></returns>
        public DataSet GetNDXReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetNDXReport";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public bool InsertMCBCD224ReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Retrievals_Import_MCB";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTransNationalSD098ReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Chargebacks_Import_TransNational";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertIRNSD098ReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Chargebacks_Import_IRN";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertIRNCD224ReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Retrievals_Import_IRN";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMCBSD098ReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Chargebacks_Import_MCB";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertHarrisSD098ReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Chargebacks_Import_Harris";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertHarrisBatchdataReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_BatchData_Import_Harris";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysBatchdataReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_BatchData_Import_TSYS";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysTransactiondataReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Transactions_Import_TSYS";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMerchantRevenueDataOptimal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantRevenueDataOptimal";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMerchantProcessingDataOptimal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantProcessingDataOptimal";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysDepositdataReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AchDeposits_Import_TSYS";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool InsertChargebacksMerlinReportDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Chargebacks_Import_Merlin";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool InsertMCBSD098(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Mcb_SD098";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMonroviaData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_MonroviaData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysAMMFResponse(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTsysAMMFResponse";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertRejectsWF(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertRejects_WF";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool InSertBMOReject(DataTable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertBMOReject";
            cmd.CommandType = CommandType.StoredProcedure;
            //DataLayer.AppendParamters(cmd, prms);
            cmd.Parameters.AddWithValue("@tblRejectBMH", prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool InSertTC40Staging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_TC40";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        /* Method for truncating the TsysAMMFResponse Previous data */
        public bool ClearTsysAMMFResponseStaging()
        {
            try
            {
                string sql = "truncate table Staging_TSYS_AMMF_Response";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        /* Method for truncating the TC40BMO Previous data */
        public bool ClearTC40BMOStaging()
        {
            try
            {
                string sql = "truncate table Staging_TC40BMO";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }


        /* Method for truncating the TC40 Previous data */
        public bool ClearTC40Staging()
        {
            try
            {
                string sql = "truncate table Staging_TC40";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        /* Method for truncating the Staging_SAFEFraudBMO Previous data */
        public bool ClearSAFEFraudBMOStaging()
        {
            try
            {
                string sql = "truncate table Staging_SAFEFraudBMO";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        /* Method for truncating the TC40 Previous data */
        public bool ClearSAFEMasterCardStaging()
        {
            try
            {
                string sql = "truncate table Staging_SAFEMasterCard";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        public bool InsertTC40BMO(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_TC40BMO";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        /* Method for inserting data into Staging_SAFEFraudBMO */
        public bool InsertSAFEFraudBMO(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_SAFEFraudBMO";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool InsertSAFEMasterCard(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_SAFEMasterCard";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }


        public bool InsertRejectsWFSupp(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertRejects_WF_Supp";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertPCI_Status_Sync()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_PCI_Upload_DDS_Status_Synch";
            cmd.CommandType = CommandType.StoredProcedure;

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertPCI_Staging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertPCI_Staging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMerlinCases(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerlinCases";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMerchantProcessingRevenueDataOptimal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertProcessingRevenueOptimalStaging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertMerchantMasterDataOptimal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantMasterOptimal";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// PXP-3168 : this method is created for bulk data insert
        /// </summary>
        /// <param name="tbl"></param>
        /// <returns></returns>
        public bool InsertMerchantMasterBulkDataOptimal(DataTable tbl)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantMasterOptimal_Bulk_Insert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OptimalTable", tbl);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysAuth(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_AUTH";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool ManagePaymentTokenTable(Hashtable prms)
        {

            using (SqlCommand cmd = new SqlCommand())
            {
                try
                {
                    cmd.CommandText = "sp_ManagePaymentTokenTable";
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataLayer.AppendParamters(cmd, prms);

                    int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringSqlpMasterDBBuild());

                    return true;

                }
                catch (Exception exc)
                {
                    return false;
                }
            }
        }
        public bool UpdatePaymentTokenID(Hashtable prms)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                try
                {
                    cmd.CommandText = "sp_UpdatePaymentTokenID ";
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataLayer.AppendParamters(cmd, prms);

                    int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringSqlRptpMasterDBBuild());

                    return true;
                }
                catch (Exception exc)
                {
                    return false;
                }


            }


        }

        public bool InsertTsysSettlement(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_SETTLE";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysACHDeposit(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_ACH";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysVISADownGrades(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_VISADownGrades";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysMCDownGrades(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_MCDownGrades";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysDiscoverDownGrades(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_DiscoverDownGrades";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysPPMProfitabilityTotals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_PPMProfitabilityTotals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysMerchantInfo(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_MerchantInfo";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysDailyDetail(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_DailyDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool ImportTsysDailyDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_BatchData_Import_TSYS_DailyDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysMerchantDetail(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_MerchantDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public int InsertTsysDCFDraft256BatchHeader(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_DCFDraft256_BatchHeader";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string BatchheaderID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringFDRDBBuild());

            return Convert.ToInt32(BatchheaderID);

        }

        public int InsertTsysDCFDraft256MerchantHeader(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_DCFDraft256_MerchantHeader";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string MerchantHeaderID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringFDRDBBuild());

            return Convert.ToInt32(MerchantHeaderID);
        }

        public bool InsertTsysGLI(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_GLI";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysPPMFeeItemTotals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_PPMFeeItemTotals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysPPMPricingProfile(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_PPMPricingProfile";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public int InsertTsysEnhancedRejectsBatchHeader(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_EnhancedRejects_BatchHeader";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string BatchheaderID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringFDRDBBuild());

            return Convert.ToInt32(BatchheaderID);
        }

        public int InsertTsysEnhancedRejectsMerchantHeader(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_EnhancedRejects_MerchantHeader";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string MerchantHeaderID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringFDRDBBuild());

            return Convert.ToInt32(MerchantHeaderID);
        }

        public bool InsertInsertTsysEnhancedRejectsTransaction(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_EnhancedRejects_Transaction";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }



        public bool InsertInsertTsysDCFDraft256Transaction(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_DCFDraft256_Transaction";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertTsysReserveFundingBankLevelSetting(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_ReserveFunding_BankLevelSetting";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysReserveFundingMerchantSetting(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_ReserveFunding_MerchantSetting";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysReserveFundingActivity(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_ReserveFundingActivity";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertTsysACHSuspendedWork(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_ACHSuspendedWork";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }


        public bool InsertHarrisSD098(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Harris_SD098";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertHarrisBatchdata(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Harris_Batchdata";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public void InsertBulkHarrisBatchdata(DataTable tbl)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Harris_Bulk_Batchdata";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TransactionTable", tbl);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());
        }

        public bool InsertTransNationalSD098(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_TransNational_SD098";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertCallLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_CallLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool UpdateAgentIDCallLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Update_AgentID_CallLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertCallQueueLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_CallQueueLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public int InsertCallFile(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_CallFile";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@FileID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return Convert.ToInt32(cmd.Parameters["@FileID"].Value);
            else
                return -1;

        }

        public bool InsertMCBCD224(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Mcb_CD224";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertIRNSD098(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_IRN_SD098";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertIRNCD224(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Irn_CD224";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public int InsertImportLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_ImportLog_BankFiles";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@LogID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return Convert.ToInt32(cmd.Parameters["@LogID"].Value);
            else
                return -1;

        }

        public bool UpdateImportLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Update_ImportLog_BankFiles";
            cmd.CommandType = CommandType.StoredProcedure;


            DataLayer.AppendParamters(cmd, prms);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public DataSet GetACHRejectList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ACHRejectList";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public bool InsertAchCollections(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_Ach_Collections";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public int InsertACHCollections(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Insert_ACH_Collections_FDR";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
            return intRows;
        }


        public DataSet GetPXPSettlementDetail(int zid, string reportDate, int AgentID, bool includeCustomInfo20 = false)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_PXPSettlementDetail";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReportDate", reportDate);
            cmd.Parameters.AddWithValue("@ZID", zid);
            cmd.Parameters.AddWithValue("@AgentID", AgentID);
            cmd.Parameters.AddWithValue("@IncludeCustomInfo20", includeCustomInfo20);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public bool InsertTsysChargeBacks(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "usp_Insert_Staging_TSYS_ChargeBacks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool ImportChargeBacksTsys(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Chargebacks_Import_TSYS";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool RawdataInsert()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTC40";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        // TC40BMO
        public bool RawdataInsertTC40BMO()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTC40BMO";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        /* Method for inserting data into SAFEFraudBMO from Staging_SAFEFraudBMO */
        public bool RawdataInsertSAFEFraudBMO()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertSAFEFraudBMO";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool RawdataInsertSAFEMasterCard()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertSAFEMasterCard";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }


        public ArrayList GetMerchantID(string agentuid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantIDbyAgentUID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentUID", agentuid));

            ArrayList mids = new ArrayList();
            using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (reader.Read())
                {
                    mids.Add(DataLayer.Field2Str(reader["MID"]));

                }
            }
            return mids;



        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public DataTable FuzzyLogicExportMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportDescriptors(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportDescriptors";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportDocuments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportFulfillmentHouse(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportFulfillmentHouse";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportMerchantFeesCard(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportMerchantFeesCard";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportOwners(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportOwners";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportTerminals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportTerminals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable FuzzyLogicExportBusinessRelationship(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportBusinessRelationship";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }
        //PXP-18278:Code Changes:Start
        public DataTable FuzzyLogicExportMerchantStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FuzzyLogicExportMerchantStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }
        //PXP-18278:Code Changes:End
        public DataSet GetMIFDetail()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MIFExport";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }
        //DM-1365
        public DataSet GetAIFDetail()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AIFExport";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }


        public bool InsertNMITransactions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertNMITransaction";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        //PXP-11304 By Anuj

        public bool InsertFluidPayTransactions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            // cmd.CommandText = "sp_InsertFluidPayTransactions";
            cmd.CommandText = "sp_InsertFluidPayTransactions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (intRows > 0)
                return true;
            else
                return false;
        }
        /// Code changes for AR File upload sheets data upload in Database for PXP-8631 by koshalendra start       
        public Tuple<int, int> InsertAR_CollectionPaymentsData(Hashtable prms)
        {
            int OldCollectionPaymentsID = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAR_CollectionPaymentsData";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter prm = new SqlParameter("@OldCollectionPaymentsID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());
            if (cmd.Parameters["@OldCollectionPaymentsID"].Value != DBNull.Value)
                OldCollectionPaymentsID = Convert.ToInt32(cmd.Parameters["@OldCollectionPaymentsID"].Value);
            return new Tuple<int, int>(OldCollectionPaymentsID, intRows);

        }

        public Tuple<int, int> InsertAR_CollectionCreditsData(Hashtable prms)
        {
            int OldCollectionCreditID = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAR_CollectionCreditsData";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter prm = new SqlParameter("@OldCollectionCreditID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());
            if (cmd.Parameters["@OldCollectionCreditID"].Value != DBNull.Value)
                OldCollectionCreditID = Convert.ToInt32(cmd.Parameters["@OldCollectionCreditID"].Value);
            return new Tuple<int, int>(OldCollectionCreditID, intRows);


        }
        public Tuple<int, int> InsertAR_CollectionAgencyWriteOffData(Hashtable prms)
        {
            int OldCollectionAgencyWriteOffID = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAR_CollectionAgencyWriteOffData";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter prm = new SqlParameter("@OldCollectionAgencyWriteOffID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());
            if (cmd.Parameters["@OldCollectionAgencyWriteOffID"].Value != DBNull.Value)
                OldCollectionAgencyWriteOffID = Convert.ToInt32(cmd.Parameters["@OldCollectionAgencyWriteOffID"].Value);
            return new Tuple<int, int>(OldCollectionAgencyWriteOffID, intRows);

        }

        /// Code changes for AR File upload sheets data upload in Database for PXP-8631 by koshalendra end   

        //Niranjan :- PXP-9746
        public bool InSertMerchantAppsHouston(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantAppsHouston";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool ClearMerchantAppsHouston()
        {
            try
            {
                string sql = "truncate table MerchantAppsHouston";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        //Code added for PXP-9571
        public bool InsertARPendingCollections(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertARPendingCollections";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool ClearARPendingCollections()
        {
            try
            {
                string sql = "truncate table AR_PendingCollection";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringRawDataDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        public Dictionary<string, string> GetJobPortalConfigFromDB(string portalName, string componentName)
        {
            Dictionary<string, string> JobConfigKeyValueList = null;
            Hashtable prms = new Hashtable();
            prms.Add("@PortalName", portalName);
            prms.Add("@ComponentName", componentName);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPortalConfig";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            using (SqlDataReader Reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    JobConfigKeyValueList = new Dictionary<string, string>();

                    while (Reader.Read())
                        JobConfigKeyValueList.Add(Convert.ToString(Reader["Key"]), Convert.ToString(Reader["Value"]));
                }
            }

            return JobConfigKeyValueList;
        }
        //End code added for PXP-9571

        // Code changes for Allow Insight access for 6 months for closed accounts on BBVA and Woodforest   
        //Ali Khan :- PXP-11149 and PXP-11065
        public bool UpdateInsightAccess()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DisableAccessOfInactiveMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;

        }
        public DataSet GetChargebacksXcaliber(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChargebacks_Xcaliber";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }
        //Added for PXP-11882
        public DataSet GetBankJob_PXPSettlementReportConfig(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectBankJob_PXPSettlementReportConfig";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }
        //End Added for PXP-11882

        //code added for PXP-13225
        public bool ClearSAFEMasterCardBBVAStaging()
        {
            try
            {
                string sql = "truncate table Staging_SAFEMasterCardBBVA";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }
        public bool InsertSAFEMasterCardBBVA()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertSAFEMasterCardBBVA";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertSAFEMasterCardBBVAStaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_SAFEMasterCardBBVA";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        //end code added for PXP-13225

        //Code added for PXP-11745
        public bool ClearTC40BBVAStaging()
        {
            try
            {
                string sql = "truncate table Staging_TC40BBVA";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }

        public bool ClearStaging_TSYS_SETTLE()
        {
            try
            {
                string sql = "truncate table Staging_TSYS_SETTLE";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringFDRDBBuild());
            }
            catch
            {
                return false;
            }
            return true;

        }

        public bool InsertTC40BBVA()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTC40BBVA";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        public bool InsertTC40BBVAStaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_TC40BBVA";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;

        }
        //End code added for PXP-11745
        //Start Code added for PXP-13213
        public bool UpdatePortalConfig(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdatePortalConfig";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }
        //End Code added for PXP-13213
        //Start Code added for PXP-14847
        public DataSet GetWFRejectsReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectWFRejectsReport";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }
        //End Code added for PXP-14847

        #region "SpInsertFinancedata for PXP-17814
        public bool InsertResidualSummaryWellsData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertResidualSummaryWellsData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;

        }

        public bool InsertWFCBReversalsData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertWFCBReversalsData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertWFPrearbitrationData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertWFPrearbitrationData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertResidualNorthWFStagingDetailsData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertResidualNorthWFStaDetailData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }


        public bool InsertResidualCBWoodForestAmexDCVRData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertResidualCBWoodForestAmexDCVRData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertResidualNorthWellsStagingData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertResidualNorthWellsStagingData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertResidualDetailWellsData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertResidualDetailWellsData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }
        //PXP-18160:Code Changes:Start
        public bool TruncateRiskQueueTable()
        {
            try
            {
                string sql = "TRUNCATE TABLE RiskQueue";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringRawDataDBBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool InsertRiskQueueData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertRiskQueueData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());
            if (intRows > 0)
                return true;
            else
                return false;
        }
        //PXP-18160:Code Changes:End
        #endregion

        #region Risk Reserves Stored Procedures
        public bool DeleteRiskReserves()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DeleteRiskReserves";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertRiskReleases(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertRiskReleases";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                if (intRows > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertRiskReserveManual(Hashtable prms)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertRiskReserveManual";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                if (intRows > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertRiskDivertLog(Hashtable prms)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertRiskDivertLog";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                if (intRows > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertRiskReserveSD077()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertRiskReserveSD077";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertRiskDivertMEX()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertRiskDivertMEX";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        #region Finance Job Stored Procedures for PXP-18707
        //PXP-18707:Code Changes:Start
        public bool TruncateResidualSummaryWFMCPS_StagingTable()
        {
            try
            {
                string sql = "TRUNCATE TABLE ResidualSummaryWFMCPS_Staging";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool TruncateResidualDetailsWFMCPS_StagingTable()
        {
            try
            {
                string sql = "TRUNCATE TABLE ResidualDetailsWFMCPS_Staging";
                DataLayer.ExecuteSQL(sql, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }


        public bool InsertResidualSummaryWFMCPS_StagingData(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertResidualSummaryWFMCPS_Staging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool InsertResidualDetailsWFMCPS_StagingData(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertResidualDetailsWFMCPS_Staging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }


        public bool UpdateResidualSummaryWFMCPS_StagingData()
        {
            try
            {
                Hashtable prms = null;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateResidualSummaryWFMCPS_StagingData";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool UpdateResidualDetailsWFMCPS_StagingData()
        {
            try
            {
                Hashtable prms = null;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateResidualDetailsWFMCPS_StagingData";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            }
            catch
            {
                return false;
            }
            return true;
        }


        public bool InsertResidualSummaryWFMCPSData()
        {
            try
            {
                Hashtable prms = null;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertResidualSummaryWFMCPS";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool InsertResidualDetailsWFMCPSData()
        {
            try
            {
                Hashtable prms = null;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertResidualDetailsWFMCPS";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch
            {
                return false;
            }
            return true;
        }
        //PXP-18707:Code Changes:End
        #endregion

        #region RiskScheduledClosures Stored Procedure
        public bool DeleteRiskScheduledClosures()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DeleteRiskScheduledClosures";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertRiskScheduledClosures(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertRiskScheduledClosures";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                if (intRows > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region LoadBinList Stored Procedure

        public bool TruncateBinList_Staging()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_TruncateBinList_Staging";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool InsertBinList_Staging(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertBinList_Staging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                if (intRows > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool UpdateBinList_Staging_CardTypeID()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateBinList_Staging_CardTypeID";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool sp_InsertBinlistTransDB()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertBinlist";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool TruncateBinListFDR()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_TruncateBinList";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool sp_InsertBinlistFDR()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertBinlist";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool TruncateBinListRawdata()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_TruncateBinList";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool sp_InsertBinlistRawdata()
        {
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertBinlist";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        public string GetMerlinChargebacksCount()
        {
            string count = "0";
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectMerlinChargebacksCount";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                count = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());
                return count;

            }
            catch (Exception ex)
            {
                return "0";
            }
        }
        public bool UpdateERDiscoverRetrieval(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateERDiscoverRetrieval";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertARAging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertARAging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFinanceDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertAROpenInvoice(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAROpenInvoice";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFinanceDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertStagingPPMProfitabilityTotals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertStaging_TSYS_WF_PPMProfitabilityTotals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public int CheckIfDocExists(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand()
            {
                CommandText = "sp_CheckIfDocExists",
                CommandType = CommandType.StoredProcedure
            };
            DataLayer.AppendParamters(cmd, prms);
            int recordsFound = 0;
            var ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var dt = ds.Tables[0];
                int.TryParse(dt.Rows[0]["DocsFound"].ToString(), out recordsFound);
            }

            return recordsFound;
        }
        //DM-681 Added by Gabriel Gonzalez
        public bool InsertMasterCardHRReg(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMasterCardHRReg";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertServiceTaskDownloadedFiles(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertServiceTaskDownloadedFiles";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }
        //DM-3361 Added by Gabriel Gonzalez
        public List<string> GetFilesDownloaded(Hashtable prms)
        {
            List<string> files = new List<string>();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetFilesDownloaded";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            var dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringFDRDBBuild());

            if (dt != null && dt.Rows != null)
                foreach (DataRow row in dt.Rows)
                    files.Add(row[0].ToString());

            return files;
        }
        public bool PCIFileExists(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_VerifyPCIFileExists";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            var dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringFDRDBBuild());

            int filesFound = 0;
            foreach (DataRow row in dt.Rows)
                filesFound = int.Parse(row[0].ToString());

            return filesFound > 0;
        }

        public bool FileExists(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_VerifyJobFileExists";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            var dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringFDRDBBuild());

            int filesFound = 0;
            foreach (DataRow row in dt.Rows)
                filesFound = int.Parse(row[0].ToString());

            return filesFound > 0;
        }

        #region Async Methods       
        public async Task<bool> ManagePaymentTokenTableAsync(Hashtable prms)
        {
            int intRows = await DataLayer.ExecuteNonQueryAsync(DataLayer.ConnectStringSqlpMasterDBBuild(), "sp_ManagePaymentTokenTable", prms, CommandType.StoredProcedure).ConfigureAwait(false);
            return intRows >= 0 ? true : false;
        }
        public async Task<bool> UpdatePaymentTokenIDAsync(Hashtable prms)
        {
            int intRows = await DataLayer.ExecuteNonQueryAsync(DataLayer.ConnectStringSqlRptpMasterDBBuild(), "sp_UpdatePaymentTokenID", prms, CommandType.StoredProcedure).ConfigureAwait(false);
            return intRows >= 0 ? true : false;
        }

        public async Task<bool> RawdataInsertSAFEFraudBMOAsync()
        {
            int intRows = await DataLayer.ExecuteNonQueryAsync(DataLayer.ConnectStringRawDataDBBuild(), "sp_InsertSAFEFraudBMO", null, CommandType.StoredProcedure).ConfigureAwait(false);
            return intRows >= 0 ? true : false;
        }

        public async Task<bool> RawdataInsertSAFEMasterCardAsync()
        {
            int intRows = await DataLayer.ExecuteNonQueryAsync(DataLayer.ConnectStringRawDataDBBuild(), "sp_InsertSAFEMasterCard", null, CommandType.StoredProcedure).ConfigureAwait(false);
            return intRows >= 0 ? true : false;
        }

        public async Task<bool> InsertSAFEMasterCardBBVAAsync()
        {
            int intRows = await DataLayer.ExecuteNonQueryAsync(DataLayer.ConnectStringRawDataDBBuild(), "sp_InsertSAFEMasterCardBBVA", null, CommandType.StoredProcedure).ConfigureAwait(false);
            return intRows >= 0 ? true : false;

        }


        #endregion
    }
}
