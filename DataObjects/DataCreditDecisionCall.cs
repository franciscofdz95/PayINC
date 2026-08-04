using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Zeus;
using System.Collections;
using CommonUtility.Logging;

namespace PaymentXP.DataObjects
{
    public class DataCreditDecisionCall
    {
        private static DataCreditDecisionCall m_Instance;

        public static DataCreditDecisionCall GetInstance()
        {
            if(m_Instance == null)
                m_Instance = new DataCreditDecisionCall();

            return m_Instance;
        }

        public CreditDecisionCall GetCreditDecisionCall(string merchantAppTypeUID)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;
            CreditDecisionCall item = new CreditDecisionCall();
            try
            {
                cmd.CommandText = "sp_GetCreditDecisionCall";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MerchantAppTypeUID", merchantAppTypeUID);

                cmd.Connection = new SqlConnection(DataLayer.ConnectStringBuild());
                cmd.Connection.Open();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dr.Read())
                {
                    item.MerchantAppTypeUID = dr["MerchantAppTypeUID"].ToString();
                    item.AcquiredID = dr["AcquiredId"].ToString();
                    item.Name = dr["Name"].ToString();
                    item.IsEnabled = Convert.ToBoolean(dr["IsEnabled"]);
                }
                dr.Close();
            }

            catch (SqlException e)
            {
                throw e;
            }

            finally
            { 
                if(cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return item;

        }
    }
}
