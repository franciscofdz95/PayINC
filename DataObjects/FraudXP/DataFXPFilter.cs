using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public static class DataFXPFilter
    {
        internal static Dictionary<FilterType, string> _FXPKeys = new Dictionary<FilterType, string>();
        
        static DataFXPFilter()
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectFraudXPFilters";
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    while (rdr.Read())
                    {
                        _FXPKeys.Add((FilterType)rdr["ID"], rdr["KeyName"].ToString());
                    }

                    rdr.Close();
                }
            }
        }
    }
}
