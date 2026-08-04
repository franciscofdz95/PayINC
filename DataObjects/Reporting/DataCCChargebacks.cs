using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public static class DataCCChargeback
    {
        public static DataTable GetChargebackSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackSummary2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        /*DM-4904 ini*/
        public static DataTable GetMerchantChargebacksSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportMerchantChargebacksSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        /*DM-4904 end*/
        public static DataTable GetVAMPRatioSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportVAMPRatioSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        /*DM-2165*/
        public static DataTable GetPreresolvedDetailSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportPreresolvedDetailSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetChargebackDetail(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetChargebackDetailPaging(Hashtable prms, int pageSize, int currentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // commented out by tol

        //public static int GetChargebackDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        //{
        //    string rows = string.Empty;

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_ReportChargebackDetails_PagingCount";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return Convert.ToInt32(rows);
        //}

        //public static DataTable GetChargebackDetailTotals(Hashtable prms)
        //{
        //    DataTable dt = null;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportChargebackDetails_Totals";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return dt;
        //}

        public static DataTable GetChargebackMTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackMTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetChargebackYTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackYTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

    }
}