using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataLeadServices
    {
        public DataLeadServices()
        {
        }       

        public IList<LeadServices> GetLeadServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectLeadServices";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms); 

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<LeadServices> list = new List<LeadServices>();
            LeadServices services;

            while (dr.Read())
            {
                services = new LeadServices();
                services.LeadServiceID = dr["ServiceID"].ToString();
                services.Name = dr["Service"].ToString();
                services.Description = dr["Description"].ToString();
                services.Checked = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(services);
            }

            dr.Close();

            return list;
        }

        public DataSet GetLeadServicesDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectLeadServicesDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public int InsertLeadServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertLeadServicesDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateLeadServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLeadServicesDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }
    }
}
