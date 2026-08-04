using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DataObjects
{
    public class DataScoreCard
    {
        public DataScoreCard()
        {

        }

        public static List<MerchantScoreCardItem> GetMerchantScoreCardItem(int ScoreCardID, eScoreCardCategory eSCG)
        {
            List<MerchantScoreCardItem> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantScoreCard";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ScoreCardID", ScoreCardID));

            if (eSCG != eScoreCardCategory.NotSet)
            {
                cmd.Parameters.Add(new SqlParameter("@CategoryID", (int)eSCG));
            }

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<MerchantScoreCardItem>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillMerchantScoreCardItem(dr));
                }
            }

            return li;
        }

        public static List<MerchantScoreCardItem> GetMerchantScoreCardItem(int ScoreCardID)
        {
            return GetMerchantScoreCardItem(ScoreCardID, eScoreCardCategory.NotSet);
        }

        private static MerchantScoreCardItem FillMerchantScoreCardItem(DataRow dr)
        {
            MerchantScoreCardItem item = null;

            if (dr != null)
            {
                item = new MerchantScoreCardItem();
             
                item.ScoreCardItemID = CommonUtility.Util.if_i(dr["ScoreCardItemID"], 0);
                item.ScoreCardID = CommonUtility.Util.if_i(dr["ScoreCardID"], 0);
                item.ScoreCardCategoryID = CommonUtility.Util.if_i(dr["ScoreCardCategoryID"], 0);
                item.MerchantScoreCardItemID = CommonUtility.Util.if_i(dr["MerchantScoreCardItemID"], 0);
                item.CategoryName = CommonUtility.Util.if_s(dr["CategoryName"]);
                item.ScoreCardItemName = CommonUtility.Util.if_s(dr["ScoreCardItemName"]);
                item.ScoreCardItemDesc = CommonUtility.Util.if_s(dr["ScoreCardItemDesc"]);
                item.TimePeriod = CommonUtility.Util.if_s(dr["TimePeriod"]);
                item.IsEditable = CommonUtility.Util.if_b(dr["IsEditable"], false);
                item.IsRequired = CommonUtility.Util.if_b(dr["IsRequired"], false);
                item.Value = CommonUtility.Util.if_s(dr["Value"]);
                item.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"], DateTime.MinValue);
                item.position = CommonUtility.Util.if_i(dr["position"], 0);
                item.AllowNegative = CommonUtility.Util.if_b(dr["AllowNegative"], false);
            }

            return item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="SourceID"></param>
        /// <param name="strCarrotPipeDelim"> all rows delimited by pipe, all columns delimited by carrot  </param>
        public static void UpdateScoreCardItems(int ScoreCardID, string strCarrotPipeDelim,string user)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateScoreCardItemValues";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ScoreCardID", ScoreCardID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", user));
            cmd.Parameters.Add(new SqlParameter("@ScoreCardItemValues", strCarrotPipeDelim));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="SourceID"></param>
        /// <param name="strCarrotPipeDelim"> all rows delimited by pipe, all columns delimited by carrot  </param>
        public static int InsertScoreCardItems(int MerchantID,string ScoreCardName, string TimePeriod,string strCarrotPipeDelim,string user)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertScoreCardItemValues";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));            
            cmd.Parameters.Add(new SqlParameter("@ScoreCardName", ScoreCardName));            
            cmd.Parameters.Add(new SqlParameter("@TimePeriod", TimePeriod));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", user));
            cmd.Parameters.Add(new SqlParameter("@ScoreCardItemValues", strCarrotPipeDelim));

            int ScorecardID = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()),0);

            return ScorecardID;
        }


        public static void DeleteScoreCard(int _ScoreCardID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteScoreCard";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ScoreCardID", _ScoreCardID));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
    }
}
