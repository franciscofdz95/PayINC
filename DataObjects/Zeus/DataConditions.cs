using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataConditions
    {
        private static DataConditions m_Instance;

        public static DataConditions GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataConditions();

            return m_Instance;
        }

        public DataConditions()
        { }

        public static int InsertConditions(UWConditions condition, string userName)
        {
            int RetID = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUWConditionDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ConditionID", condition.ConditionID);
            cmd.Parameters.AddWithValue("@MerchantAppUID", condition.MerchantAppsUID);
            cmd.Parameters.AddWithValue("@NeedInfo", condition.NeedInfo);
            cmd.Parameters.AddWithValue("@ReceivedInfo", condition.ReceivedInfo);
            cmd.Parameters.AddWithValue("@EmailText", condition.EmailText);
            cmd.Parameters.AddWithValue("@Comments", condition.Comments);

            if (!string.IsNullOrWhiteSpace(userName))
                cmd.Parameters.AddWithValue("@UserCreated", userName);

            RetID = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return RetID;

        }

        public static int InsertConditions(UWConditions condition)
        {
            return InsertConditions(condition, null);
        }

        public static void UpdtateConditions(UWConditions condition, string userName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUWConditionDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            if (condition.ConditionDetailID != "")
                cmd.Parameters.AddWithValue("@ConditionDetailID", condition.ConditionDetailID);

            cmd.Parameters.AddWithValue("@ConditionID", condition.ConditionID);
            cmd.Parameters.AddWithValue("@MerchantAppUID", condition.MerchantAppsUID);
            cmd.Parameters.AddWithValue("@NeedInfo", condition.NeedInfo);
            cmd.Parameters.AddWithValue("@ReceivedInfo", condition.ReceivedInfo);
            cmd.Parameters.AddWithValue("@EmailText", condition.EmailText);
            cmd.Parameters.AddWithValue("@Comments", condition.Comments);

            if (!string.IsNullOrWhiteSpace(userName))
                cmd.Parameters.AddWithValue("@UserCreated", userName);

            DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        //public static int InsertUWConditionDocument(int merchant_id, int condition_detail_id)
        //{
        //    int return_id = 0;

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertUWConditionDocument";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add(new SqlParameter("@MerchantID", merchant_id));
        //    cmd.Parameters.Add(new SqlParameter("@ConditionDetailID", condition_detail_id));

        //    return_id = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

        //    return return_id;

        //}

        public static List<UWConditionDocument> SelectUWConditionDocument(int MerchantID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            return SelectUWConditionDocument(prms);
        }

        public static List<UWConditionDocument> SelectUWConditionDocument(Hashtable prms)
        {
            List<UWConditionDocument> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUWConditionDocument";
            cmd.CommandType = CommandType.StoredProcedure;

            if (prms.ContainsKey("@MerchantID"))
            {
                cmd.Parameters.Add(new SqlParameter("@MerchantID", prms["@MerchantID"]));
            }

            if (prms.ContainsKey("@ConditionDetailID"))
            {
                cmd.Parameters.Add(new SqlParameter("@ConditionDetailID", prms["@ConditionDetailID"]));
            }

            if (prms.ContainsKey("@ApprovalStatusID"))
            {
                cmd.Parameters.Add(new SqlParameter("@ApprovalStatusID", prms["@ApprovalStatusID"]));
            }

            if (prms.ContainsKey("@IsPending"))
            {
                cmd.Parameters.Add(new SqlParameter("@IsPending", prms["@IsPending"]));
            }

            if (prms.ContainsKey("@DocID"))
            {
                cmd.Parameters.Add(new SqlParameter("@DocID", prms["@DocID"]));
            }


            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<UWConditionDocument>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillUWConditionDocument(dr));
                }
            }

            return li;
        }

        public static UWConditionDocument FillUWConditionDocument(DataRow dr)
        {
            UWConditionDocument obj = null;

            if (dr != null)
            {
                obj = new UWConditionDocument();

                obj.MerchantID = Convert.ToInt32(dr["MerchantID"]);
                obj.ConditionID = Convert.ToInt32(dr["ConditionID"]);
                obj.ConditionDetailID = Convert.ToInt32(dr["ConditionDetailID"]);
                obj.DocTypeID = CommonUtility.Util.if_i(dr["DocTypeID"], 0);
                obj.DocID = CommonUtility.Util.if_i(dr["DocID"], 0);
                obj.ConditionName = CommonUtility.Util.if_s(dr["ConditionName"]);
                obj.DocTypeName = CommonUtility.Util.if_s(dr["DocTypeName"]);
                obj.DocName = CommonUtility.Util.if_s(dr["DocName"]);
                obj.OrigName = CommonUtility.Util.if_s(dr["OrigName"]);
                obj.DateUploaded = CommonUtility.Util.if_d(dr["DateUploaded"]);
                obj.MerchantUID = CommonUtility.Util.if_s(dr["MerchantUID"]);
                obj.ApprovalStatusID = CommonUtility.Util.if_i(dr["ApprovalStatusID"], 0);
                obj.MessageZeus = CommonUtility.Util.if_s(dr["MessageZeus"]);
                obj.MessageAgent = CommonUtility.Util.if_s(dr["MessageAgent"]);
                obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"]);
                obj.AgentFirstname = CommonUtility.Util.if_s(dr["AgentFirstname"]);
                obj.AgentLastname = CommonUtility.Util.if_s(dr["AgentLastname"]);
                obj.AgentDBA = CommonUtility.Util.if_s(dr["AgentDBA"]);
                obj.AssignToUID = CommonUtility.Util.if_s(dr["AssignToUID"]);
                obj.AssignToUsername = CommonUtility.Util.if_s(dr["AssignToUsername"]);
                obj.ApprovalEmailSent = CommonUtility.Util.if_d(dr["ApprovalEmailSent"], DateTime.MinValue);
                obj.AgentEmail = CommonUtility.Util.if_s(dr["AgentEmail"]);
            }

            return obj;
        }

        public static IList<UWConditions> GetUWConditionsList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUWConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", merchantAppUID));
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<UWConditions> list = new List<UWConditions>();
            UWConditions item = null;

            while (dr.Read())
            {
                item = new UWConditions();
                item.ConditionID = dr["ConditionID"].ToString();
                item.ConditionName = dr["ConditionName"].ToString();
                item.EmailText = dr["EmailText"].ToString();
                item.Comments = dr["Comments"].ToString();
                item.NeedInfo = Convert.ToBoolean(dr["NeedInfo"]);
                item.CUDate = DataLayer.Field2Date(dr["CUDate"]);
                item.ARDate = DataLayer.Field2Date(dr["ARDate"]);
                item.ReceivedInfo = DataLayer.Field2Bool(dr["ReceivedInfo"]);
                item.ConditionDetailID = DataLayer.Field2Str(dr["ConditionDetailID"]);
                item.AgentNote = dr["AgentNote"].ToString();

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public static DataTable GetUWConditionsOnly()
        {
            return GetUWConditionsOnly(0);
        }

        public static DataTable GetUWConditionsOnly(int ConditionID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUWConditionsOnly";
            cmd.CommandType = CommandType.StoredProcedure;

            if (ConditionID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@ConditionID", ConditionID));
            }

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public static List<UWConditionDocument> GetUWConditionDocument_Paging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWConditionDocument_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            List<UWConditionDocument> list = new List<UWConditionDocument>();

            if (dt != null && dt.Rows.Count > 0)
            {
                UWConditionDocument item = null;

                foreach (DataRow dr in dt.Rows)
                {
                    item = FillUWConditionDocument(dr);
                    list.Add(item);
                }
            }

            return list;
        }

        public static int GetUWConditionDocument_PagingCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWConditionDocument_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            int count = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());

            return count;
        }

        //public static int UpdateUWConditionDocument(UWConditionDocument obj)
        //{
        //    int ret = 0;
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_UpdateUWConditionDocument";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add(new SqlParameter("@UID", obj.UID));
        //    cmd.Parameters.Add(new SqlParameter("@IsDenied", obj.IsDenied));
        //    cmd.Parameters.Add(new SqlParameter("@DenyMessage", obj.DenyMessage));
        //    cmd.Parameters.Add(new SqlParameter("@Message", obj.Message));

        //    ret = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

        //    return ret;
        //}
    }
}
