using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataTransactionDate
    {

        public IList<GenericListItem> GetDWTransDate(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetDWTransDate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
           
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild("ConnectSQLDW"));

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem itemList;

            while (dr.Read())
            {
                itemList = new GenericListItem();
                itemList.ItemValue = dr["transdate"].ToString();
                itemList.ItemText = dr["transdate"].ToString();

                list.Add(itemList);
            }

            dr.Close();

            return list;
        }
        
        public IList<GenericListItem> GetDWCreditTransDate(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetDWCreditTransDate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild("ConnectSQLDW"));

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem itemList;

            while (dr.Read())
            {
                itemList = new GenericListItem();
                itemList.ItemValue = dr["transdate"].ToString();
                itemList.ItemText = dr["transdate"].ToString();

                list.Add(itemList);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetDWDebitSettlementDate(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetDWDebitSettlementDate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild("ConnectSQLDW"));
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem itemList;
            while (dr.Read())
            {
                itemList = new GenericListItem();
                itemList.ItemValue = dr["transdate"].ToString();
                itemList.ItemText = dr["transdate"].ToString();

                list.Add(itemList);
            }
            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetDWAdjustmentDate(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetDWAdjustmentDate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild("ConnectSQLDW"));
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem itemList;
            while (dr.Read())
            {
                itemList = new GenericListItem();
                itemList.ItemValue = dr["transdate"].ToString();
                itemList.ItemText = dr["transdate"].ToString();

                list.Add(itemList);
            }
            dr.Close();
            return list;
        }

        public bool CheckCorpMerchant(string mid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetSubMerchantCount";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MID", mid));
            string intCount = "0";
            intCount = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild("ConnectSQLDW"));
            if (int.Parse(intCount) > 0)
                return true;
            else
                return false;

        }
    }

    
}
