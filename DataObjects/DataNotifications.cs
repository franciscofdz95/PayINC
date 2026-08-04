using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data;

namespace PaymentXP.DataObjects
{
    public class DataNotifications
    {
        public static bool UpdateNotifications(Notifications item)
        {
            int rowcount = 0;

            if (item.ID > 0 && item.UID != "")
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateNotifications";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@ID", item.ID);
                prms.Add("@UID", item.UID);
                prms.Add("@StatusID", item.StatusID);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }

            return (rowcount > 0) ? true : false;
        }

        public static bool InsertNotifications(Notifications item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertNotifications";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@AppName", item.AppName);
            prms.Add("@IPAddress", item.IPAddress);
            prms.Add("@PostValues", item.PostValues);
            prms.Add("@GetValues", item.GetValues);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@ID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (intRows > 0)
            {
                item.UID = cmd.Parameters["@UID"].Value.ToString();
                item.ID = Convert.ToInt32(cmd.Parameters["@ID"].Value.ToString());
            }

            return (intRows > 0) ? true : false;
        }

        public static Notifications GetNotification(int ID)
        {
            return GetNotification(ID, "");
        }

        public static Notifications GetNotification(string UID)
        {
            return GetNotification(0, UID);
        }

        public static Notifications GetNotification(int ID, string UID)
        {
            Notifications obj = null;
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectNotifications";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            if (ID > 0)
            {
                prms.Add("@ID", ID);
            }

            if (!string.IsNullOrEmpty(UID))
            {
                prms.Add("@UID", UID);
            }

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            if (dt != null && dt.Rows != null && dt.Rows.Count == 1)
            {
                DataRow dr = dt.Rows[0];
                obj = new Notifications();

                obj.ID = Convert.ToInt32(dr["ID"]);
                obj.UID = dr["UID"].ToString().Trim();
                obj.AppName = dr["AppName"].ToString().Trim();
                obj.IPAddress = dr["IPAddress"].ToString().Trim();
                obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
                obj.PostValues = dr["PostValues"].ToString().Trim();
                obj.GetValues = dr["GetValues"].ToString().Trim();
                obj.StatusID = Convert.ToInt32(dr["StatusID"]);
                obj.DateUpdated = CommonUtility.Util.if_d(dr["DateUpdated"]);

                obj.DiPost = CommonUtility.Util.UrlToDict(obj.PostValues);
                obj.DiGet = CommonUtility.Util.UrlToDict(obj.GetValues);
            }

            return obj;

        }
    }
}
