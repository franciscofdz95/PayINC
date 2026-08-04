using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public static class DataCCPreresolved
    {
        public static DataTable GetPreresolvedSummary(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportPreresolvedSummary2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetPreresolvedDetail(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportPreresolvedDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetPreresolvedDetailPaging(Hashtable prms, int pageSize, int currentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportPreresolvedDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetPreresolvedMTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportPreresolvedMTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetPreresolvedYTD(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportPreresolvedYTD";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

    }
}