using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Data;


namespace PaymentXP.DataObjects
{
    public class DataGatewayPage
    {
        public DataGatewayPage()
        {

        }

        public static List<GatewayPageItem> GetGatewayPageItem(int SourceID, eGatewayPage eGP, eGatewayPageFieldCategory eGPFC)
        {
            List<GatewayPageItem> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectGatewayPageItem";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@SourceID", SourceID));
            cmd.Parameters.Add(new SqlParameter("@GatewayPageID", (int)eGP));

            if (eGPFC != eGatewayPageFieldCategory.NotSet)
            {
                cmd.Parameters.Add(new SqlParameter("@GatewayPageFieldCategoryID", (int)eGPFC));
            }

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<GatewayPageItem>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillGatewayPageItem(dr));
                }
            }

            return li;
        }

        public static List<GatewayPageItem> GetGatewayPageItem(int SourceID, eGatewayPage eGP)
        {
            return GetGatewayPageItem(SourceID, eGP, eGatewayPageFieldCategory.NotSet);
        }

        private static GatewayPageItem FillGatewayPageItem(DataRow dr)
        {
            GatewayPageItem item = null;

            if (dr != null)
            {
                item = new GatewayPageItem();

                item.GatewayPageSettingID = CommonUtility.Util.if_i(dr["GatewayPageSettingID"], 0);
                item.GatewayPageFieldMappingID = CommonUtility.Util.if_i(dr["GatewayPageFieldMappingID"], 0);
                item.GatewayPageID = CommonUtility.Util.if_i(dr["GatewayPageID"], 0);
                item.GatewayPageFieldID = CommonUtility.Util.if_i(dr["GatewayPageFieldID"], 0);
                item.GatewayPageFieldCategoryID = CommonUtility.Util.if_i(dr["GatewayPageFieldCategoryID"], 0);
                item.Category = CommonUtility.Util.if_s(dr["Category"]);
                item.FieldName = CommonUtility.Util.if_s(dr["FieldName"]);
                item.PropertyName = CommonUtility.Util.if_s(dr["PropertyName"]);
                item.OverrideFieldName = CommonUtility.Util.if_s(dr["OverrideFieldName"]);
                item.IsVisible = CommonUtility.Util.if_b(dr["IsVisible"], false);
                item.IsRequire = CommonUtility.Util.if_b(dr["IsRequire"], false);
                item.SourceID = CommonUtility.Util.if_i(dr["SourceID"], 0);
                item.DefaultValue = CommonUtility.Util.if_s(dr["DefaultValue"]);
                item.DataTypeID = CommonUtility.Util.if_i(dr["DataTypeID"], 0);
                item.DataType = CommonUtility.Util.if_s(dr["DataType"]);
                item.MaxAllowedLength = CommonUtility.Util.if_i(dr["MaxLengthAllowed"], 0);
            }

            return item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="SourceID"></param>
        /// <param name="strCarrotPipeDelim"> all rows delimited by pipe, all columns delimited by carrot  </param>
        public static void ManageGatewayPageSetting(int SourceID, string strCarrotPipeDelim)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ManageGatewayPageSetting";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@SourceID", SourceID));
            cmd.Parameters.Add(new SqlParameter("@GatewayPageSetting", strCarrotPipeDelim));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }


        //  we might want to delete all of these:

        //public static int DeleteGatewayPageItem(GatewayPageItem item)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_DeleteGatewayPageSetting";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageSettingID", item.GatewayPageSettingID));
        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageID", item.GatewayPageID));
        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageFieldID", item.GatewayPageFieldID));
        //    cmd.Parameters.Add(new SqlParameter("@SourceID", item.SourceID));

        //    int rowcount = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

        //    return rowcount;
        //}

        //public static int InsertGatewayPageSetting(GatewayPageItem item, string UserCreated)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertGatewayPageSetting";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageID", item.GatewayPageID));
        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageFieldID", item.GatewayPageFieldID));
        //    cmd.Parameters.Add(new SqlParameter("@SourceID", item.SourceID));
        //    cmd.Parameters.Add(new SqlParameter("@IsRequire", item.IsRequire));
        //    cmd.Parameters.Add(new SqlParameter("@UserCreated", UserCreated));

        //    int rowcount = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

        //    return rowcount;
        //}

        //public static int UpdateGatewayPageSetting(GatewayPageItem item, string UserModified)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_UpdateGatewayPageSetting";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageSettingID", item.GatewayPageSettingID));
        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageID", item.GatewayPageID));
        //    cmd.Parameters.Add(new SqlParameter("@GatewayPageFieldID", item.GatewayPageFieldID));
        //    cmd.Parameters.Add(new SqlParameter("@SourceID", item.SourceID));
        //    cmd.Parameters.Add(new SqlParameter("@IsRequire", item.IsRequire));
        //    cmd.Parameters.Add(new SqlParameter("@UserModified", UserModified));

        //    int rowcount = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

        //    return rowcount;
        //}


        public static void InsertLevelDataDefaults(string SourceID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertLevelDataDefaults";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@SourceID", SourceID));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
        }

        public static void InsertFeeTemplateDefaults(int SourceID)
        {
            if (SourceID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertFeeSetttingsDefaults";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@SourceID", SourceID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
        }

    }
}
