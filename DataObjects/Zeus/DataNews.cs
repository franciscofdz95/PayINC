using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Text;

namespace PaymentXP.DataObjects
{
    public class DataNews
    {
        private static DataNews m_Instance;

        public static DataNews GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataNews();

            return m_Instance;
        }

        protected DataNews() { }

        public DataSet GetNews(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchNews";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }
    }
}
