using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataCBCase
    {
        public static CBCase InsertCBCase(string MerchantID, string ChargebackUID, string RetrievalUID)
        {
            CBCase item = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCBCase";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);

            if (!string.IsNullOrEmpty(ChargebackUID))
            {
                prms.Add("@ChargebackUID", ChargebackUID);
            }

            if (!string.IsNullOrEmpty(RetrievalUID))
            {
                prms.Add("@RetrievalUID", RetrievalUID);
            }

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@ID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

            if (intRows > 0)
            {
                item = DataCBCase.GetCBCase(new Guid(cmd.Parameters["@UID"].Value.ToString()), MerchantID);
            }

            return item;
        }

        //public static DataTable SelectChargeback(Guid ChargebackUID, string MerchantID)
        //{

        //    DataTable dt = null;
        //    Hashtable prms = new Hashtable();
        //    prms.Add("@ChargebackUID", ChargebackUID.ToString());
        //    prms.Add("@MerchantID", MerchantID);

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SelectChargeback";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count == 1)
        //    {
        //        dt = ds.Tables[0];
        //    }

        //    return dt;
        //}

        /// <summary>
        /// used particularly when you're not sure if a chargeback has a case or not.
        /// </summary>
        /// <param name="ChargebackUID"></param>
        /// <param name="MerchantID"></param>
        /// <returns></returns>
        public static CBCase GetChargeback(Guid ChargebackUID, string MerchantID)
        {
            CBCase item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ChargebackUID", ChargebackUID.ToString());
            prms.Add("@MID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackDetails_Paging1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count == 1)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                item = FillCBCase(dr);

                FillWithMerchant(item);


            }

            return item;
        }

        public static CBCase GetRetrieval(Guid RetrievalUID, string MerchantID)
        {
            CBCase item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@RetrievalUID", RetrievalUID.ToString());
            prms.Add("@MID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackDetails_Paging1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count == 1)
            {
                DataRow dr = dt.Rows[0];
                item = FillCBCase(dr);

                FillWithMerchant(item);


            }

            return item;
        }

        /// <summary>
        /// given a CBCase, fills the appropriate merchant related information.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool FillWithMerchant(CBCase item)
        {
            bool ret = false;

            if (item != null && !string.IsNullOrEmpty(item.MerchantID))
            {
                Hashtable prms2 = new Hashtable();
                prms2.Add("@SettlePlatformMid", item.MerchantID);
                item.objMA = DataMerchantApp.GetInstance().FillMerchantApp(prms2);

                if (item.objMA != null)
                {
                    ret = true;
                }
            }

            return ret;
        }

        public static CBCase GetCBCase(int CBCaseID, string MerchantID)
        {
            CBCase item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@CBCaseID", CBCaseID);
            prms.Add("@MID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackDetails_Paging1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count == 1)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                item = FillCBCase(dr);

                // fill merchant info
                FillWithMerchant(item);

                // fill response info (if applicable)
                item.objResponse = DataCBResponse.SelectCBResponse(item.CBCaseID, item.MerchantID);


            }

            return item;
        }



        public static CBCase GetCBCase(Guid CBCaseUID, string MerchantID)
        {
            CBCase item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@CBCaseUID", CBCaseUID.ToString());
            prms.Add("@MID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackDetails_Paging1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count == 1)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                item = FillCBCase(dr);

                FillWithMerchant(item);

                // fill response info (if applicable)
                item.objResponse = DataCBResponse.SelectCBResponse(item.CBCaseID, item.MerchantID);
            }

            return item;
        }

        private static CBCase FillCBCase(DataRow dr)
        {
            CBCase item = new CBCase();

            item.UID = CommonUtility.Util.if_s(dr["UID"]);
            item.MerchantID = CommonUtility.Util.if_s(dr["MerchantID"]);
            item.ReportDate = CommonUtility.Util.if_date(dr["ReportDate"].ToString(), DateTime.MinValue);
            item.CardNumber = CommonUtility.Util.if_s(dr["CardNumber"]);
            item.CardTypeID = (CBCase.eCardType)CommonUtility.Util.if_i(dr["CardTypeID"], 0);
            item.CardNumberEnc = CommonUtility.Util.if_s(dr["CardNumberEnc"]);
            item.CBReasonCode = CommonUtility.Util.if_s(dr["cbreasoncode"]);
            item.CBReasonDesc = CommonUtility.Util.if_s(dr["cbreasondesc"]);
            item.CBReferenceNumber = CommonUtility.Util.if_s(dr["CBReferenceNumber"]);
            item.CBXReferenceNumber = CommonUtility.Util.if_s(dr["CBXReferenceNumber"]);
            item.CaseNumber = CommonUtility.Util.if_s(dr["casenumber"]);
            item.ReferenceNumber = CommonUtility.Util.if_s(dr["ReferenceNumber"]);
            item.TransDate = CommonUtility.Util.if_date(dr["TransDate"].ToString(), DateTime.MinValue);
            item.CBTransType = CommonUtility.Util.if_i(dr["CBTransType"], 0);
            item.CBType = (CBCase.eCBTypes)CommonUtility.Util.if_i(dr["cbtype"], 0);
            item.CBAmount = CommonUtility.Util.if_dec(dr["CBAmount"], 0m);
            item.TransAmount = CommonUtility.Util.if_dec(dr["TransAmount"], 0m);
            item.MerchantCategoryCode = CommonUtility.Util.if_s(dr["MerchantCategoryCode"]);
            item.AuthSource = CommonUtility.Util.if_s(dr["AuthSource"]);
            item.AuthCode = CommonUtility.Util.if_s(dr["AuthCode"]);
            item.FeeAmount = CommonUtility.Util.if_dec(dr["FeeAmount"], 0);
            item.DataSourceID = CommonUtility.Util.if_i(dr["DataSourceID"], 0);
            item.SourceReportName = CommonUtility.Util.if_s(dr["SourceReportName"]);
            item.DateCreated = CommonUtility.Util.if_date(dr["DateCreated"].ToString(), DateTime.MinValue);
            item.ChargebackID = CommonUtility.Util.if_i(dr["ChargebackID"], 0);
            item.CardType = CommonUtility.Util.if_s(dr["CardType"]);
            item.CBReasonCodeName = CommonUtility.Util.if_s(dr["CBReasonCodeName"]);
            item.CBTransTypeCode = CommonUtility.Util.if_s(dr["CBTransTypeCode"]);
            item.CBTransTypeName = CommonUtility.Util.if_s(dr["CBTransTypeName"]);
            item.CBTypeDescription = CommonUtility.Util.if_s(dr["CBTypeDescription"]);
            item.CBCaseID = CommonUtility.Util.if_i(dr["CBCaseID"], 0);
            item.CBCaseUID = CommonUtility.Util.if_s(dr["CBCaseUID"]);
            item.CBCaseStatusID = (CBCase.eCBCaseStatus)CommonUtility.Util.if_i(dr["CBCaseStatusID"], 0);
            item.BatchDataUID = CommonUtility.Util.if_s(dr["BatchDataUID"]);
            item.AVSResult = CommonUtility.Util.if_s(dr["AVSResult"]);
            item.CVVResult = CommonUtility.Util.if_s(dr["CVVResult"]);
            item.DaysToRespond = CommonUtility.Util.if_i(dr["DaysToRespond"], 0);
            item.RespondByDate = CommonUtility.Util.if_date(dr["RespondByDate"].ToString(), DateTime.MinValue);
            item.CBReasonCodeDesc = CommonUtility.Util.if_s(dr["CBReasonCodeDesc"]);
            item.CanFight = (dr["CanFight"].ToString().ToUpper() == "Y") ? true : false;
            item.OrigCaseNumber = CommonUtility.Util.if_s(dr["OrigCaseNumber"]);
            item.RecordType = CommonUtility.Util.if_s(dr["RecordType"]);
            item.CaseDate = CommonUtility.Util.if_date(dr["CaseDate"].ToString(), DateTime.MinValue);
            item.CBCaseStatusName = CommonUtility.Util.if_s(dr["CBCaseStatusName"]);
            item.RowNum = CommonUtility.Util.if_i(dr["rownum"], 0);
            item.TotalRecordCount = CommonUtility.Util.if_i(dr["TotalRecordCount"], 0);
            item.ChargebackUID = CommonUtility.Util.if_s(dr["ChargebackUID"].ToString());
            item.RetrievalUID = CommonUtility.Util.if_s(dr["RetrievalUID"].ToString());

            item.TransID = CommonUtility.Util.if_l(dr["TransID"], 0);
            item.BatchAuthCode = CommonUtility.Util.if_s(dr["BatchAuthCode"].ToString());
            item.BatchAvs = CommonUtility.Util.if_s(dr["BatchAvs"].ToString());
            item.BatchReportDate = CommonUtility.Util.if_date(dr["BatchReportDate"].ToString(), DateTime.MinValue);
            item.BatchTransAmount = CommonUtility.Util.if_dec(dr["BatchTransAmount"].ToString(), 0);
            item.BatchTransDateTime = CommonUtility.Util.if_date(dr["BatchTransDateTime"].ToString(), DateTime.MinValue);

            if (dr.Table.Columns.Contains("CBCaseStatusNameNice"))
            {
                item.CBCaseStatusNameNice = CommonUtility.Util.if_s(dr["CBCaseStatusNameNice"]);
            }

            item.CaseMerchantID = CommonUtility.Util.if_s(dr["CaseMerchantID"]);

            item.objMA = null;

            return item;
        }



        public static Dictionary<int, CBCaseStatus> GetCBCaseStatusAll(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBCaseStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            Dictionary<int, CBCaseStatus> di = null;

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];

                di = new Dictionary<int, CBCaseStatus>();
                foreach (DataRow dr in dt.Rows)
                {
                    CBCaseStatus objCS = DataCBCase.FillCBCaseStatus(dr);
                    di.Add(objCS.ID, objCS);
                }
            }

            return di;
        }

        private static CBCaseStatus FillCBCaseStatus(DataRow dr)
        {
            CBCaseStatus obj = null;

            if (dr != null)
            {
                obj = new CBCaseStatus();

                obj.ID = Convert.ToInt32(dr["ID"]);
                obj.UID = dr["UID"].ToString().Trim();
                obj.CBCaseStatusName = dr["CBCaseStatusName"].ToString().Trim();
                obj.CBQueueStatusName = dr["CBQueueStatusName"].ToString().Trim();
                obj.CreatedDate = DateTime.Parse(dr["CreatedDate"].ToString());
                obj.CBCaseStatusNameNice = dr["CBCaseStatusNameNice"].ToString().Trim();
            }


            return obj;
        }

        public static DataTable GetCBCaseStatus(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBCaseStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        public static int UpdateCBCase(CBCase item)
        {

            int rowcount = 0;

            if (!string.IsNullOrEmpty(item.MerchantID) && !(string.IsNullOrEmpty(item.CBCaseUID)))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCBCase";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@CBCaseID", item.CBCaseID);
                prms.Add("@MerchantID", item.MerchantID);
                prms.Add("@CBCaseStatusID", item.CBCaseStatusID);
                if (!string.IsNullOrEmpty(item.BatchDataUID))
                {
                    prms.Add("@BatchDataUID", item.BatchDataUID);
                }
                prms.Add("@AVSResult", item.AVSResult);
                prms.Add("@CVVResult", item.CVVResult);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }

            return rowcount;
        }

        public static DataTable SearchCBSummary(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        public static DataTable SelectCBHistory(string MerchantID, string ChargebackUID)
        {

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);
            prms.Add("@ChargebackUID", ChargebackUID);

            return DataCBCase.SelectCBHistory(prms);
        }

        public static DataTable SelectCBHistory(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBHistory1";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        //public static DataTable SelectCBBatchData(string MerchantID, string ChargebackUID)
        //{
        //    DataTable dt = null;
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SelectCBBatchData";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();

        //    prms.Add("@MerchantID", MerchantID);
        //    prms.Add("@ChargebackUID", ChargebackUID);

        //    DataLayer.AppendParamters(cmd, prms);

        //    DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //    if (ds != null && ds.Tables[0] != null)
        //    {
        //        dt = ds.Tables[0];
        //    }

        //    return dt;
        //}

        public static CBCaseStatusLog InsertCBCaseStatusLog(int CBCaseID, CBCase.eCBCaseStatus eCBCS)
        {
            return InsertCBCaseStatusLog(CBCaseID, eCBCS, null, null);
        }

        // todo: change the useruid to "username"
        public static CBCaseStatusLog InsertCBCaseStatusLog(int CBCaseID, CBCase.eCBCaseStatus eCBCS, string UserUID, string Notes)
        {
            CBCaseStatusLog item = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCBCaseStatusLog";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@CBCaseID", CBCaseID);
            prms.Add("@CBCaseStatusID", (int)eCBCS);

            if (!string.IsNullOrEmpty(UserUID))
            {
                prms.Add("@UserUID", UserUID);
            }

            if (!string.IsNullOrEmpty(Notes))
            {
                prms.Add("@Notes", Notes);
            }

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@ID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = Convert.ToInt32(DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringRawDataDBBuild()));

            if (intRows > 0)
            {
                item = new CBCaseStatusLog();

                item.UID = cmd.Parameters["@UID"].Value.ToString();
                item.ID = Convert.ToInt32(cmd.Parameters["@ID"].Value.ToString());
                item.CBCaseID = CBCaseID;
                item.CBCaseStatusID = eCBCS;
                item.CreatedDate = DateTime.Now;
                item.Notes = Notes;
                item.UserUID = UserUID;
            }

            return item;
        }

        public static List<CBCaseStatusLog> SelectCBCaseStatusLog(int CBCaseID)
        {
            List<CBCaseStatusLog> li = null;

            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBCaseStatusLog";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@CBCaseID", CBCaseID);

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    li = new List<CBCaseStatusLog>();

                    foreach (DataRow dr in dt.Rows)
                    {
                        CBCaseStatusLog obj = new CBCaseStatusLog();

                        obj.ID = Convert.ToInt32(dr["ID"]);
                        obj.UID = dr["UID"].ToString().Trim();
                        obj.CBCaseStatusID = (CBCase.eCBCaseStatus)Convert.ToInt32(dr["CBCaseStatusID"]);
                        obj.CBCaseID = Convert.ToInt32(dr["CBCaseID"]);
                        obj.UserUID = dr["UserUID"].ToString().Trim();
                        obj.Notes = dr["Notes"].ToString().Trim();
                        obj.CreatedDate = DateTime.Parse(dr["CreatedDate"].ToString());

                        obj.CBCaseStatusName = dr["CBCaseStatusName"].ToString().Trim();
                        obj.CBCaseStatusNameNice = dr["CBCaseStatusNameNice"].ToString().Trim();

                        li.Add(obj);
                    }
                }
            }

            return li;
        }


        public static DataTable GetReportChargebackBreakdown(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackBreakdown";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        public static DataTable GetReportChargebackCurrent(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackCurrent";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables[0] != null)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        public static DataSet GetReportChargebackPosted(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackPosted";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public static DataSet GetReportChargebackPostedCardType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackPostedCardType";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }


        public static DataSet GetReportChargebackSummaryUniversal(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackSummaryUniversal1";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public static List<CBCase> GetChargebackDetailPaging(Hashtable prms)
        {
            List<CBCase> li = null;

            DataTable dt = GetChargebackDetailPaging(prms, 0, 0);

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<CBCase>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillCBCase(dr));
                }
            }

            return li;
        }

        public static DataTable GetChargebackDetailPaging(Hashtable prms, int pageSize, int currentPage)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackDetails_Paging1";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static int GetChargebackDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        {
            string rows = string.Empty;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportChargebackDetails_PagingCount1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return Convert.ToInt32(rows);
        }

        public static DataTable GetChargebackDetailTotals(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_ReportChargebackDetails_Totals1";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            return dt;
        }

        public static DataTable GetAlertDetailsPaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CBDefAlertDetailPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = new DataSet();
            ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return (DataTable)((ds != null && ds.Tables.Count > 0) ? ds.Tables[0] : null);
        }
        
        //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 start      
         /// <summary>
        /// GetDaTaSourceIDByMerchantID use for Getting datasourecid for MID
        /// </summary>
        /// <param name="prms">merchantID</param>
        /// <returns>DatasourceID</returns>
        public static int GetDataSourceIDByMerchantID(Hashtable prms)
        {
            int dataSourceId = 0;
            DataTable dtDataSourceId = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectDataSourceIdByMerchantId";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            dtDataSourceId = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dtDataSourceId != null && dtDataSourceId.Rows.Count > 0)
            {

                dataSourceId = Convert.ToInt32(dtDataSourceId.Rows[0]["DataSourceID"]);

            }

            return dataSourceId;
        }
        //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 end
      
    }
}
