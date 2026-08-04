using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataCrawler
    {

        private static DataCrawler m_Instance;

        public static DataCrawler GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataCrawler();

            return m_Instance;
        }

        
        

        public DataSet GetCrawler(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCrawlers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }


        public SqlDataReader GetCrawlerDR(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCrawlers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public SqlDataReader GetApprovedCrawlerImages(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectApprovedCrawlerImages";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }
        


        public SqlDataReader GetCrawlerExceptions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCrawlerExceptions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }

        public int CrawlerReportProcess(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportCrawlerProcess";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter prm = new SqlParameter("@StatusID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            
            DataLayer.AppendParamters(cmd, prms);

            int Rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (Rows > 0)
                return Convert.ToInt32(cmd.Parameters["@StatusID"].Value);
            else
                return -1;
        }

        public int InsertCrawlerException(string CrawlerID,string URL, string Exception, string TypeID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCrawlerException";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@CrawlerID", CrawlerID));
            cmd.Parameters.Add(new SqlParameter("@URL", URL));
            cmd.Parameters.Add(new SqlParameter("@Exception", Exception));
            cmd.Parameters.Add(new SqlParameter("@TypeID", TypeID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }
        
    }
}
