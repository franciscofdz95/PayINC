using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public class DataRawDataTransactions
    {
        public static DataTable GetTransactions(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SearchTransactions";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }
    }
}
