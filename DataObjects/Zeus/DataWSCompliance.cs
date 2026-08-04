using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using PaymentXP.BusinessObjects;
using CommonUtility;

namespace PaymentXP.DataObjects
{
    public class DataWSCompliance
    {


        public static int InsertWSCompliance(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertWSCompliance";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            int NewWSComplianceID = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return NewWSComplianceID;
        }

        public static WSCompliance SelectWSCompliance(int WSComplianceID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("WSComplianceID", WSComplianceID);
            return SelectWSCompliance(prms);
        }

        public static WSCompliance SelectWSCompliance(int WSComplianceID, TimeZones usrTimeZone)
        {
            Hashtable prms = new Hashtable();
            prms.Add("WSComplianceID", WSComplianceID);
            return SelectWSCompliance(prms, usrTimeZone);
        }

        public static WSCompliance SelectWSCompliance(Hashtable prms)
        {
            return SelectWSCompliance(prms, TimeZones.NoTimeZone);
        }

        public static WSCompliance SelectWSCompliance(Hashtable prms, TimeZones usrTimeZone)
        {
            WSCompliance item = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectWSCompliance";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count == 3 && ds.Tables[0].Rows.Count == 1)
            {
                // fill WSCompliance
                item = FillWSCompliance(ds.Tables[0].Rows[0], usrTimeZone);

                // fill WSComplianceItem Parents
                item.diComplianceItem = FillWSComplianceItems(ds.Tables[1]);

                // fill WSComplianceItem Children
                FillWSComplianceItemsChildren(item.diComplianceItem, ds.Tables[2]);
            }

            return item;
        }

        private static WSCompliance FillWSCompliance(DataRow dr)
        {
            return FillWSCompliance(dr, TimeZones.NoTimeZone);
        }

        private static WSCompliance FillWSCompliance(DataRow dr, TimeZones usrTimeZone)
        {
            WSCompliance obj = new WSCompliance();

            obj.ID = Convert.ToInt32(dr["ID"]);
            obj.UID = dr["UID"].ToString().Trim();
            obj.MerchantID = Convert.ToInt32(dr["MerchantID"]);
            obj.TicketID = Convert.ToInt32(dr["TicketID"]);
            obj.TicketUID = CommonUtility.Util.if_s(dr["TicketUID"], null);
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"], DateTime.MinValue);
            obj.UserCreated = dr["UserCreated"].ToString().Trim();
            obj.DateUpdated = CommonUtility.Util.if_d(dr["DateUpdated"], DateTime.MinValue);
            obj.RequestType = (eWSComplianceRequestType)Convert.ToInt32(dr["RequestType"]);
            obj.StatusUID = dr["StatusUID"].ToString().Trim();
            obj.StatusName = dr["StatusName"].ToString().Trim();

            DateTime dt;
            DateTime.TryParse(dr["DateCompletedBy"].ToString(), out dt);

            if (usrTimeZone == TimeZones.NoTimeZone)
            {
                obj.DateCompletedBy = dt;
            }
            else
            {
                obj.DateCompletedBy = dt.ConvertPSTToUserTime(usrTimeZone);
            }

            obj.PointsPossible = CommonUtility.Util.if_dec(dr["PointsPossible"], 0);
            obj.PointsEarned = CommonUtility.Util.if_dec(dr["PointsEarned"], 0);
            obj.RiskIndex = CommonUtility.Util.if_i(dr["RiskIndex"], 0);

            return obj;
        }

        public static void FillWSComplianceItemsChildren(Dictionary<int, WSComplianceItem> diParent, DataTable dt)
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow drItem in dt.Rows)
                {
                    WSComplianceItem item = FillWSComplianceItem(drItem);
                    diParent[item.ParentID].diComplianceItem.Add(item.WSComplianceAssocID, item);
                }
            }
        }

        public static Dictionary<int, WSComplianceItem> FillWSComplianceItems(DataTable dt)
        {
            Dictionary<int, WSComplianceItem> di = null;

            if (dt != null && dt.Rows.Count > 0)
            {
                di = new Dictionary<int, WSComplianceItem>();

                foreach (DataRow drItem in dt.Rows)
                {
                    WSComplianceItem item = FillWSComplianceItem(drItem);

                    if (item != null)
                    {
                        di.Add(item.WSComplianceAssocID, item);
                    }
                }
            }

            return di;
        }

        public static WSComplianceItem SelectWSComplianceAssoc(int WSComplianceAssocID)
        {
            WSComplianceItem item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@WSComplianceAssocID", WSComplianceAssocID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectWSComplianceAssoc";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count == 1)
            {
                // fill WSComplianceItem
                item = FillWSComplianceItem(dt.Rows[0]);
            }

            return item;
        }

        public static WSComplianceItem FillWSComplianceItem(DataRow drItem)
        {
            WSComplianceItem item = null;

            if (drItem != null)
            {
                item = new WSComplianceItem();

                item.WSComplianceAssocID = CommonUtility.Util.if_i(drItem["WSComplianceAssocID"], 0);
                item.WSComplianceID = CommonUtility.Util.if_i(drItem["WSComplianceID"], 0);
                item.WSComplianceItemID = CommonUtility.Util.if_i(drItem["WSComplianceItemID"], 0);
                item.ComplianceDescription = CommonUtility.Util.if_s(drItem["ComplianceDescription"]);
                item.WSComplianceItemAnswerUID = CommonUtility.Util.if_s(drItem["WSComplianceItemAnswerUID"]).ToUpper();
                item.WSComplianceItemAnswer = CommonUtility.Util.if_s(drItem["WSComplianceItemAnswer"]);
                item.Comment = CommonUtility.Util.if_s(drItem["Comment"]);
                item.DateCreated = CommonUtility.Util.if_d(drItem["DateCreated"], DateTime.MinValue);
                item.DateUpdated = CommonUtility.Util.if_d(drItem["DateUpdated"], DateTime.MinValue);
                item.UserUpdated = CommonUtility.Util.if_s(drItem["UserUpdated"]);
                item.ParentID = CommonUtility.Util.if_i(drItem["ParentID"], 0);
                item.WSComplianceQuestionTypeID = CommonUtility.Util.if_i(drItem["WSComplianceQuestionTypeID"], 0);
                item.SortOrder = CommonUtility.Util.if_i(drItem["SortOrder"], 0);
                item.WSComplianceWeightID = (eWSComplianceWeight)CommonUtility.Util.if_i(drItem["WSComplianceWeightID"], 0);
                item.HasNA = CommonUtility.Util.if_b(drItem["HasNA"], false);

                item.MaxPoints = CommonUtility.Util.if_i(drItem["MaxPoints"], 0);
                item.Importance = CommonUtility.Util.if_s(drItem["Importance"]);
                item.InternalComment = CommonUtility.Util.if_s(drItem["InternalComment"]);
                item.ParentQuestionID = CommonUtility.Util.if_i(drItem["ParentQuestionID"], 0);
                item.ParentAnswerUID = CommonUtility.Util.if_s(drItem["ParentAnswerUID"]).ToUpper();
            }

            return item;
        }



        public static bool UpdateWSComplianceAssoc(WSComplianceItem item)
        {
            bool ret = false;

            if (item != null && item.WSComplianceAssocID > 0)
            {
                Hashtable prms = new Hashtable();

                prms.Add("@WSComplianceAssocID", item.WSComplianceAssocID);

                if (CommonUtility.Util.IsValidGuid(item.WSComplianceItemAnswerUID))
                {
                    // in normal circumstances we store the UID in the correct place.
                    prms.Add("@WSComplianceAnswerUID", item.WSComplianceItemAnswerUID);
                }
                else
                {
                    prms.Add("@WSComplianceAnswerUID", DBNull.Value);
                }


                if ((eWSComplianceQuestionType)item.WSComplianceQuestionTypeID == eWSComplianceQuestionType.CustomDropdown)
                {
                    // it is a custom field. in which case, we store the value in the beginning of the comment. we delimit it with a pipe.
                    item.Comment = item.WSComplianceItemAnswerUID + "|" + item.Comment;
                }

                prms.Add("@UserUpdated", item.UserUpdated);
                prms.Add("@Comment", item.Comment);
                prms.Add("@InternalComment", item.InternalComment);

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateWSComplianceAssoc";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild()), 0);

                ret = (rowcount > 0) ? true : false;
            }

            return ret;
        }

        public static bool UpdateWSCompliance(WSCompliance item)
        {
            bool ret = false;

            if (item != null && item.ID > 0)
            {
                Hashtable prms = new Hashtable();

                prms.Add("@ID", item.ID);
                prms.Add("@StatusUID", item.StatusUID);
                prms.Add("@CompletedBy", item.CompletedBy);
                prms.Add("@UserUpdated", item.UserUpdated);

                prms.Add("@PointsPossible", item.PointsPossible);
                prms.Add("@PointsEarned", item.PointsEarned);
                prms.Add("@RiskIndex", item.RiskIndex);

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateWSCompliance";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);
                int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild()), 0);

                ret = (rowcount > 0) ? true : false;
            }

            return ret;
        }


        public static DataTable SearchWSCompliancePaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchWSCompliance_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds.Tables[0];
        }

        public static int SearchWSCompliancePagingCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchWSCompliance_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);
        }
    }
}
