using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DataObjects
{
    public class DataTicketCategories
    {
        private static DataTicketCategories m_Instance;

        public static DataTicketCategories GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataTicketCategories();

            return m_Instance;
        }

        protected DataTicketCategories()
        { }

        public IList<TicketCategories> GetTicketCategories(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTicketCategories2";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<TicketCategories> list = new List<TicketCategories>();
            TicketCategories item = null;

            while (dr.Read())
            {
                item = new TicketCategories();

                item.CategoryDescription = dr["CategoryDescription"].ToString();
                item.CatID = dr["CatID"].ToString();
                item.DepartmentID = dr["DepartmentID"].ToString();
                item.DepartmentName = dr["DepartmentName"].ToString();
                item.Name = dr["Name"].ToString();

                list.Add(item);
            }
            dr.Close();
            return list;
        }
    }
}
