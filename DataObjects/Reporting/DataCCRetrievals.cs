using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public class DataCCRetrievals
    {
        public static DataTable GetRetrievalSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportRetrievalSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetRetrievalDetail(Hashtable prms)
        {   
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportRetrievalDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetRetrievalDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportRetrievalDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // commented out by tol

        //public static int GetRetrievalDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        //{
        //    string rows = string.Empty;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportRetrievalDetails_PagingCount";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return Convert.ToInt32(rows);
        //}

        public static DataTable GetRetrievalMTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportRetrievalMTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetRetrievalYTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportRetrievalYTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        // commented out by tol

        //public static DataTable GetRetrievalDetailTotals(Hashtable prms)
        //{
        //    DataTable dt = null;

        //    SqlCommand cmd = new SqlCommand();

        //    cmd.CommandText = "sp_ReportRetrievalDetails_Totals";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    DataLayer.AppendParamters(cmd, prms);

        //    dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    return dt;
        //}
    }
}
