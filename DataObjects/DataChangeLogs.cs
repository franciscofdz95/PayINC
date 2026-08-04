using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace PaymentXP.DataObjects
{
    public class DataChangeLogs
    {

        public static List<ChangeLogs> SearchChangeLogs_Paging(Hashtable prms)
        {
            List<ChangeLogs> li = null;

            // we only search if object name is supplied.
            if (prms != null && prms.ContainsKey("@PortalUID"))//&& prms.ContainsKey("@ObjectName") && !string.IsNullOrEmpty((string)prms["@ObjectName"]))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchChangeLogs_Paging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

                if (dt != null && dt.Rows.Count > 0)
                {
                    li = new List<ChangeLogs>();

                    foreach (DataRow dr in dt.Rows)
                    {
                        li.Add(FillChangeLogs(dr));
                    }
                }
            }

            return li;
        }

        /// <summary>
        /// specific to searching the changelog for First Team Rules
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public static List<ChangeLogs> SearchChangeLogsFT_Paging(Hashtable prms)
        {
            List<ChangeLogs> li = null;

            // we only search if object name is supplied.
            if (prms != null && prms.ContainsKey("@PortalUID"))//&& prms.ContainsKey("@ObjectName") && !string.IsNullOrEmpty((string)prms["@ObjectName"]))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchChangeLogsFT_Paging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

                if (dt != null && dt.Rows.Count > 0)
                {
                    li = new List<ChangeLogs>();

                    foreach (DataRow dr in dt.Rows)
                    {
                        li.Add(FillChangeLogs(dr));
                    }
                }
            }

            return li;
        }

        public static int SearchChangeLogs_PagingCount(Hashtable prms)
        {
            int ret = 0;

            // we only search if object name is supplied.
            if (prms != null && prms.ContainsKey("@PortalUID"))//&& prms.ContainsKey("@ObjectName") && !string.IsNullOrEmpty((string)prms["@ObjectName"]))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchChangeLogs_PagingCount";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                string strret = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
                ret = CommonUtility.Util.if_i(strret, 0);
            }

            return ret;
        }

        public static List<ChangeLogs> SearchChangeLogs(Hashtable prms)
        {
            List<ChangeLogs> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchChangeLogs";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<ChangeLogs>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillChangeLogs(dr));
                }
            }

            return li;
        }

        private static ChangeLogs FillChangeLogs(DataRow dr)
        {
            ChangeLogs obj = null;

            if (dr != null)
            {
                obj = new ChangeLogs();

                obj.LogID = Convert.ToInt32(dr["LogID"]);
                obj.UID = dr["UID"].ToString().Trim();
                obj.ID = dr["ID"].ToString().Trim();
                obj.ObjectName = dr["ObjectName"].ToString().Trim();
                obj.Change = dr["Change"].ToString().Trim();
                obj.UserID = dr["UserID"].ToString().Trim();
                obj.DBA = dr["DBA"].ToString().Trim();
                obj.DateAdded = DateTime.Parse(dr["DateAdded"].ToString());

                if (dr.Table.Columns.Contains("TotalRecordCount"))
                {
                    obj.TotalRecordCount = CommonUtility.Util.if_i(dr["TotalRecordCount"], 0);
                }

                if (dr.Table.Columns.Contains("ZID"))
                {
                    obj.MerchantID = CommonUtility.Util.if_i(dr["ZID"], 0);
                }

                if (dr.Table.Columns.Contains("businessdbaname"))
                {
                    obj.BusinessDBAName = CommonUtility.Util.if_s(dr["businessdbaname"], null);
                }

                if (dr.Table.Columns.Contains("username"))
                {
                    obj.Username = CommonUtility.Util.if_s(dr["username"], null);
                }

                if (dr.Table.Columns.Contains("UserUID"))
                {
                    obj.UserUID = CommonUtility.Util.if_s(dr["UserUID"], null);
                }

            }

            return obj;
        }

        public static DataTable SearchChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public static List<ChangeHistory> SelectChangeHistory(Hashtable prms)
        {
            List<ChangeHistory> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<ChangeHistory>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillChangeHistory(dr));
                }
            }

            return li;
        }

        public static ChangeHistory FillChangeHistory(DataRow dr)
        {
            ChangeHistory obj = null;

            if (dr != null)
            {
                obj = new ChangeHistory
                {
                    ZID = Convert.ToInt32(dr["ZID"]),
                    OldValueActual = dr["OldValueActual"].ToString(),
                    NewValueActual = dr["NewValueActual"].ToString(),
                    OldValue = dr["OldValue"].ToString(),
                    NewValue = dr["NewValue"].ToString(),
                    ChangeHistoryFieldID = Convert.ToInt32(dr["ChangeHistoryFieldID"]),
                    ChangeHistoryField = dr["ChangeHistoryField"].ToString(),
                    UserCreated = dr["UserCreated"].ToString()
                };
            }

            return obj;
        }

        public static DataTable SearchTicketChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTicketChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public static DataTable SearchAgentChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        //PXP-15643:Code Changes:Start
        public static DataTable SearchPaymentSettingChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPaymentSettingChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        //PXP-15643:Code Changes:End        
        //DM-1240:Start
        public static DataTable SearchMerchantSplitsHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAgentContractHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        //DM-1240:End 

        //DM-1373:Code Changes:Start
        public static DataTable SearchAgentResidualReportHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentResidualReportItemsHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        //DM-1373:Code Changes:End    

        public static List<ChangeHistoryFields> GetChangeHistoryFields()
        {
            List<ChangeHistoryFields> list = new List<ChangeHistoryFields>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchChangeHistoryFields";
            cmd.CommandType = CommandType.StoredProcedure;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                ChangeHistoryFields item = null;

                while (dr.Read())
                {
                    item = new ChangeHistoryFields();
                    item.ChangeHistoryField = dr["ChangeHistoryField"].ToString();
                    item.ChangeHistoryFieldID = DataLayer.Field2Int(dr["ChangeHistoryFieldID"]);
                    item.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                    item.UserCreated = dr["UserCreated"].ToString();
                    item.Source = dr["Source"].ToString();
                    item.Description = dr["Description"].ToString();
                    list.Add(item);
                }

                dr.Close();
            }

            return list;
        }
        ///// <summary>
        ///// Addded by koshlendra for PXP-8410
        ///// </summary>
        ///// <returns> data Table CRMChangeHistory</returns>
        public static DataTable SearchCRMChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCRMChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        /// <summary>
        /// PXP-8431
        /// </summary>
        /// <returns></returns>
        public static List<int> GetRelationShipsRecordIds(Hashtable prms)
        {
            List<int> list = new List<int>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRelationshipsRecordIds";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {

                while (dr.Read())
                {
                    list.Add(DataLayer.Field2Int(dr["RelationShipRecordId"]));
                }

                dr.Close();
            }

            return list;
        }

        /// <summary>
        /// PXP-8431
        /// </summary>
        /// <returns></returns>
        public static DataTable SearchRelationshipsChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRelationshipsChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        /// <summary>
        /// PXP-8430
        /// </summary>
        /// <returns></returns>
        public static List<int> GetEquipmentsRecordIds(Hashtable prms)
        {
            List<int> list = new List<int>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectEquipmentRecordIds";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {

                while (dr.Read())
                {
                    list.Add(DataLayer.Field2Int(dr["EquipmentRecordId"]));
                }

                dr.Close();
            }

            return list;
        }

        /// <summary>
        /// PXP-8430        /// </summary>
        /// <returns></returns>
        public static DataTable SearchEquipmentsChangeHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectEquipmentsChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
    }
}
