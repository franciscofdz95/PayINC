using PaymentXP.BusinessObjects.Notify;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.DataObjects
{
    public static class DataMerchantNotification
    {
        public static MerchantNotifications GetMerchantNotification(int merchantID)
        {
            MerchantNotifications permission = new MerchantNotifications();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantNotification";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));

            DataSet dr = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            if (dr != null && dr.Tables[0] != null && dr.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow item in dr.Tables[0].Rows)
                {
                    permission.ID = DataLayer.Field2Int(item["ID"]);
                    permission.ZID = DataLayer.Field2Int(item["ZID"]);
                    permission.DisableRDRVerifi = DataLayer.Field2Bool(item["DisableRDRVerifi"]); 
                    break;
                }
            }

            return permission;
        }
    }
}
