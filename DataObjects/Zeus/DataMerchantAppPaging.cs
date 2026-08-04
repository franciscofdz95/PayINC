using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataMerchantAppPaging
    {
        private static int m_RowCount;


        public DataMerchantAppPaging()
        { }


        public static int GetMerchantAppsRowCount()
        {
            return m_RowCount;
        }

        public static DataSet GetMerchantAppsPaging(Hashtable prms, ref int Rowcount)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@RowCount", Rowcount);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            
            Rowcount = Convert.ToInt32(cmd.Parameters["@RowCount"].Value);
            m_RowCount = Rowcount;

            return ds;
        }

        public static DataSet GetMerchantAppsPaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }
    }
}
