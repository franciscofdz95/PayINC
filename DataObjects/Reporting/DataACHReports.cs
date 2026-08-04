using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public class DataACHReports
    {
        public static DataTable GetACHDetail(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportACHDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetACHDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportACHDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // commented out by tol

        //public static int GetACHDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        //{
        //    string rows = string.Empty;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportACHDetails_PagingCount";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return Convert.ToInt32(rows);
        //}

        // commented out by tol

        //public static DataTable GetACHDetailTotals(Hashtable prms)
        //{
        //    DataTable dt = null;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportACHDetails_Totals";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return dt;
        //}

        public static DataTable GetACHMTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportACHMTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetACHYTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportACHYTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetACHDeposits(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportACHDeposits";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetACHDepositTotals(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportACHDeposits_Totals";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
    }
}
