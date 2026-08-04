using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public class DataFraudDetails
    {
        public static DataTable GetFraudDetail(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportFraudDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        public static DataTable GetFraudDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportFraudDetails_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
        public static DataTable GetFraudTypes(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_GetFraudTypes";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
    }
}
