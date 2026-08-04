using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using PaymentXP.BusinessObjects.Reserve;
using System.Reflection;
using System.Linq;

namespace PaymentXP.DataObjects
{


    public class DataReserve
    {
        private static DataReserve m_Instance;

        public static DataReserve GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataReserve();

            return m_Instance;
        }

        public DataReserve()
        { }


        #region RESERVE_DIVERSION

        public static RDBDiversion GetDiversion(int DiversionID)
        {
            RDBDiversion obj = null;

            Hashtable prms = new Hashtable();
            prms.Add("@DiversionID", DiversionID);
            List<RDBDiversion> li = GetReserveDiversion(prms);

            if (li != null && li.Count == 1)
            {
                obj = li[0];
            }

            return obj;
        }

        public static List<RDBDiversion> GetReserveDiversion(Hashtable prms)
        {
            List<RDBDiversion> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDiversion";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<RDBDiversion>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    li.Add(FillReserveDiversion(dr));
                }
            };

            return li;
        }

        public static RDBDiversion FillReserveDiversion(DataRow dr)
        {
            RDBDiversion obj = new RDBDiversion();

            obj.DiversionID = CommonUtility.Util.if_i(dr["DiversionID"], 0);
            obj.ReserveRate = CommonUtility.Util.if_dec(dr["ReserveRate"], 0);
            obj.DivertedBy = dr["DivertedBy"].ToString().Trim();
            obj.DateDiverted = DataLayer.Field2Date(dr["DateDiverted"]);
            obj.DateUndiverted = DataLayer.Field2Date(dr["DateUndiverted"]);
            obj.DivertedReason = dr["DivertedReason"].ToString().Trim();
            obj.Resolution = dr["Resolution"].ToString();
            obj.DiversionType = dr["DiversionType"].ToString();
            obj.ZID = CommonUtility.Util.if_i(dr["ZID"], 0);
            obj.Bank = dr["Bank"].ToString().Trim();
            obj.DiversionTypeID = CommonUtility.Util.if_i(dr["DiversionTypeID"], 0);
            obj.DiversionReasonName = dr["DiversionReasonName"].ToString();
            // ResolutionName
            obj.DiversionReasonID = DataLayer.Field2Int(dr["DiversionReasonID"]);
            obj.DiversionResolutionID = DataLayer.Field2Int(dr["DiversionResolutionID"]);

            return obj;
        }

        public static int UpdateReserveDiversion(RDBDiversion objReserveDiversion)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_UpdateDiversion";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", DataLayer.Int2Field(objReserveDiversion.ZID));
            prms.Add("@DiversionID", DataLayer.Int2Field(objReserveDiversion.DiversionID));

            prms.Add("@DateDiverted", DataLayer.Date2Field(objReserveDiversion.DateDiverted));

            if (objReserveDiversion.DateUndiverted != DateTime.MinValue)
            {
                prms.Add("@DateUndiverted", DataLayer.Date2Field(objReserveDiversion.DateUndiverted));
            }

            prms.Add("@DiversionTypeID", DataLayer.Int2Field(objReserveDiversion.DiversionTypeID));
            prms.Add("@ReserveRate", objReserveDiversion.ReserveRate);
            prms.Add("@Resolution", objReserveDiversion.Resolution);
            prms.Add("@DivertedReason", objReserveDiversion.DivertedReason);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public static void InsertReserveDiversion(RDBDiversion objReserveDiversion)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertDiversion";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@DivertedBy", objReserveDiversion.DivertedBy);
            prms.Add("@ZID", DataLayer.Int2Field(objReserveDiversion.ZID));
            prms.Add("@Bank", objReserveDiversion.Bank);
            prms.Add("@ReserveRate", objReserveDiversion.ReserveRate);
            prms.Add("@DateDiverted", DataLayer.Date2Field(objReserveDiversion.DateDiverted));
            prms.Add("@DivertedReason", objReserveDiversion.DivertedReason);
            prms.Add("@DiversionTypeID", DataLayer.Int2Field(objReserveDiversion.DiversionTypeID));

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@DiversionID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                objReserveDiversion.DiversionID = DataLayer.Field2Int(cmd.Parameters["@DiversionID"].Value);
            }
            else
            {
                objReserveDiversion.DiversionID = -1;
            }
        }

        public static int DeleteReserveDiversion(int DiversionID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_DeleteDiversion";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@DiversionID", DiversionID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        #endregion

        #region RESERVE_RELEASE

        public static int DeleteRDBRelease(int ReleaseID, int ZID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_DeleteRelease";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReleaseID", ReleaseID);
            prms.Add("@ZID", ZID);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public static RDBRelease GetRDBRelease(int ReleaseID, int ApproverUserID)
        {
            RDBRelease objRR = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ReleaseID", ReleaseID);
            prms.Add("@ApproverUserID", ApproverUserID);
            List<RDBRelease> li = GetRDBRelease(prms);

            if (li != null && li.Count == 1)
            {
                objRR = li[0];
            }

            return objRR;
        }

        public static RDBRelease GetRDBRelease(int ReleaseID)
        {
            RDBRelease objRR = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ReleaseID", ReleaseID);
            List<RDBRelease> li = GetRDBRelease(prms);

            if (li != null && li.Count == 1)
            {
                objRR = li[0];
            }

            return objRR;
        }

        public static List<RDBRelease> GetRDBRelease(Hashtable prms)
        {
            List<RDBRelease> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectRelease";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<RDBRelease>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    li.Add(FillRDBRelease(dr));
                }
            };

            return li;
        }

        public static RDBRelease FillRDBRelease(DataRow dr)
        {
            RDBRelease obj = new RDBRelease();

            obj.ReleaseID = CommonUtility.Util.if_i(dr["ReleaseID"], 0);
            obj.ReportDate = CommonUtility.Util.if_d(dr["ReportDate"]);
            obj.ZID = CommonUtility.Util.if_i(dr["ZID"], 0);
            obj.Amount = CommonUtility.Util.if_dec(dr["Amount"], 0);
            obj.JournalID = CommonUtility.Util.if_i(dr["JournalID"], 0);
            obj.TransTypeID = (eRDBTransactionType)CommonUtility.Util.if_i(dr["TransTypeID"], 0);
            obj.TransType = dr["TransType"].ToString();
            obj.BankNotes = dr["BankNotes"].ToString().Trim();
            obj.InternalNotes = dr["InternalNotes"].ToString().Trim();
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.TransType = CommonUtility.Util.if_s(dr["TransType"]);
            obj.BankID = (eRDBBank)CommonUtility.Util.if_i(dr["BankID"], 0);
            obj.Bank = CommonUtility.Util.if_s(dr["Bank"]);
            obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"]);
            obj.SettlePlatformMID = CommonUtility.Util.if_s(dr["SettlePlatformMID"]);
            obj.Method = CommonUtility.Util.if_s(dr["Method"]);
            obj.MethodID = (eRDBTransactionMethod)CommonUtility.Util.if_i(dr["MethodID"], 0);
            obj.ApprovalNeededBy = CommonUtility.Util.if_s(dr["ApprovalNeededBy"]);
            obj.CreatedUserID = CommonUtility.Util.if_i(dr["CreatedUserID"], 0);
            obj.ApprovedUserID = CommonUtility.Util.if_i(dr["ApprovedUserID"], 0);
            obj.DateApproved = CommonUtility.Util.if_d(dr["DateApproved"]);
            obj.UserName = CommonUtility.Util.if_s(dr["UserName"]);
            obj.ReserveTypeID = (eRDBReserveType)CommonUtility.Util.if_i(dr["ReserveTypeID"], 0);
            obj.VoidReleaseID = CommonUtility.Util.if_i(dr["VoidReleaseID"], 0);
            obj.ReserveType = CommonUtility.Util.if_s(dr["ReserveType"]);
            obj.CanApprove = CommonUtility.Util.if_b(dr["CanApprove"], false);
            obj.ApprovedBy = CommonUtility.Util.if_s(dr["ApprovedBy"]);
            obj.ReleaseBatchID = CommonUtility.Util.if_i(dr["ReleaseBatchID"], 0);
            obj.ReleaseBatchDateCreated = CommonUtility.Util.if_d(dr["ReleaseBatchDateCreated"]);
            obj.ReleaseBatchCreatedUserID = CommonUtility.Util.if_i(dr["ReleaseBatchCreatedUserID"], 0);
            obj.ReleaseBatchCreatedUsername = CommonUtility.Util.if_s(dr["ReleaseBatchCreatedUsername"]);
            obj.PostedDate = CommonUtility.Util.if_d(dr["PostedDate"]);

            return obj;
        }

        public static int UpdateRDBRelease(RDBRelease item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_UpdateRelease";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReleaseID", item.ReleaseID);
            prms.Add("@ReportDate", item.ReportDate);
            prms.Add("@ZID", item.ZID);
            prms.Add("@Amount", item.Amount);
            prms.Add("@TransTypeID", item.TransTypeID);
            prms.Add("@BankNotes", item.BankNotes);
            prms.Add("@ReserveTypeID", item.ReserveTypeID);
            prms.Add("@BankID", item.BankID);

            prms.Add("@MethodID", item.MethodID);

            if (item.ApprovedUserID > 0)
            {
                prms.Add("@ApprovedUserID", item.ApprovedUserID);

            }

            if (item.DateApproved != DateTime.MinValue)
            {
                prms.Add("@DateApproved", item.DateApproved);

            }

            prms.Add("@InternalNotes", item.InternalNotes);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public static int UpdateRDBReserveAllocation()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_UpdateReserveAllocation";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public static int InsertRDBRelease(RDBRelease item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertRelease";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReportDate", item.ReportDate);
            prms.Add("@ZID", item.ZID);
            prms.Add("@Amount", item.Amount);

            if (item.JournalID > 0)
            {
                prms.Add("@JournalID", item.JournalID);
            }
            prms.Add("@TransTypeID", item.TransTypeID);
            prms.Add("@BankNotes", item.BankNotes);
            prms.Add("@InternalNotes", item.InternalNotes);
            prms.Add("@ReserveTypeID", item.ReserveTypeID);

            if (item.BankID > 0)
            {
                prms.Add("@BankID", item.BankID);
            }

            if (item.MethodID > 0)
            {
                prms.Add("@MethodID", item.MethodID);
            }

            prms.Add("@CreatedUserID", item.CreatedUserID);

            DataLayer.AppendParamters(cmd, prms);

            item.ReleaseID = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return item.ReleaseID;
        }


        public static int InsertReleaseBatch(int CreatedUserID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertReleaseBatch";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@CreatedUserID", CreatedUserID);

            DataLayer.AppendParamters(cmd, prms);

            int release_batch_id = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return release_batch_id;
        }

        public static int InsertReleaseBatchDetail(int ReleaseBatchID, int ReleaseID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertReleaseBatchDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReleaseBatchID", ReleaseBatchID);
            prms.Add("@ReleaseID", ReleaseID);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }



        #endregion


        #region RESERVE_DIVERT

        public static RDBDivert GetRDBDivert(int DivertID)
        {
            RDBDivert obj = null;

            Hashtable prms = new Hashtable();
            prms.Add("@DivertID", DivertID);
            List<RDBDivert> li = GetRDBDivert(prms);

            if (li != null && li.Count == 1)
            {
                obj = li[0];
            }

            return obj;
        }

        public static List<RDBDivert> GetRDBDivert(Hashtable prms)
        {

            List<RDBDivert> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivert";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<RDBDivert>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    li.Add(FillRDBDivert(dr));
                }
            };

            return li;
        }

        public static RDBDivert FillRDBDivert(DataRow dr)
        {
            RDBDivert obj = new RDBDivert();

            obj.DivertID = CommonUtility.Util.if_i(dr["DivertID"], 0);
            obj.ZID = CommonUtility.Util.if_i(dr["ZID"], 0);
            obj.ReportDate = CommonUtility.Util.if_d(dr["ReportDate"]);
            obj.Amount = CommonUtility.Util.if_dec(dr["Amount"], 0);

            //obj.JournalID = CommonUtility.Util.if_i(dr["JournalID"], 0);
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.BankID = (eRDBBank)CommonUtility.Util.if_i(dr["BankID"], 0);

            obj.BankName = CommonUtility.Util.if_s(dr["BankName"]);

            obj.Reserve = CommonUtility.Util.if_dec(dr["Reserve"], 0);
            obj.DivertClear = CommonUtility.Util.if_dec(dr["DivertClear"], 0);
            obj.DivertReject = CommonUtility.Util.if_dec(dr["DivertReject"], 0);
            obj.PostMerchant = CommonUtility.Util.if_dec(dr["PostMerchant"], 0);

            obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"]);
            obj.SettlePlatformMID = CommonUtility.Util.if_s(dr["SettlePlatformMID"]);

            obj.DivertCategoryID = (eRDBDivertCategory)CommonUtility.Util.if_i(dr["DivertCategoryID"], 0);
            obj.DivertCategory = CommonUtility.Util.if_s(dr["DivertCategory"]);

            obj.BatchWithHeldAmount = CommonUtility.Util.if_dec(dr["BatchWithHeldAmount"], 0);

            obj.PostedDate = CommonUtility.Util.if_d(dr["PostedDate"]);

            obj.Positive = CommonUtility.Util.if_dec(dr["Positive"], 0);
            obj.Negative = CommonUtility.Util.if_dec(dr["Negative"], 0);

            return obj;
        }

        public static int UpdateRDBDivert(RDBDivert item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_UpdateDivert";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@DivertID", item.DivertID);
            prms.Add("@ZID", item.ZID);
            prms.Add("@ReportDate", item.ReportDate);
            prms.Add("@Amount", item.Amount);

            if (item.BankID > 0)
            {
                prms.Add("@BankID", item.BankID);
            }

            prms.Add("@Reserve", item.Reserve);
            prms.Add("@DivertClear", item.DivertClear);
            prms.Add("@DivertReject", item.DivertReject);
            prms.Add("@PostMerchant", item.PostMerchant);


            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public static int InsertRDBDivert(RDBDivert item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertDivert";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", item.ZID);
            prms.Add("@ReportDate", item.ReportDate);
            prms.Add("@Amount", item.Amount);

            if (item.JournalID > 0)
            {
                prms.Add("@JournalID", item.JournalID);
            }


            if (item.BankID > 0)
            {
                prms.Add("@BankID", item.BankID);
            }

            prms.Add("@Reserve", item.Reserve);
            prms.Add("@DivertClear", item.DivertClear);
            prms.Add("@DivertReject", item.DivertReject);
            prms.Add("@PostMerchant", item.PostMerchant);


            DataLayer.AppendParamters(cmd, prms);

            int rowcount = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return rowcount;
        }


        public static int InsertDivertBatch(int CreatedUserID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertDivertBatch";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@CreatedUserID", CreatedUserID);

            DataLayer.AppendParamters(cmd, prms);

            int Divert_batch_id = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return Divert_batch_id;
        }

        public static int InsertDivertBatchDetail(int DivertBatchID, int DivertID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertDivertBatchDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@DivertBatchID", DivertBatchID);
            prms.Add("@DivertID", DivertID);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }
        #endregion

        #region RESERVE_REJECT

        public static List<RDBReject> GetRDBReject(Hashtable prms)
        {
            List<RDBReject> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectReject";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<RDBReject>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    li.Add(FillRDBReject(dr));
                }
            };

            return li;
        }

        public static RDBReject FillRDBReject(DataRow dr)
        {
            RDBReject obj = new RDBReject();

            obj.RejectID = CommonUtility.Util.if_i(dr["RejectID"], 0);
            obj.ReportDate = CommonUtility.Util.if_d(dr["ReportDate"]);
            obj.ZID = CommonUtility.Util.if_i(dr["ZID"], 0);
            obj.DDA = dr["DDA"].ToString().Trim();
            obj.ABA = dr["ABA"].ToString().Trim();
            obj.Amount = CommonUtility.Util.if_dec(dr["Amount"], 0);
            obj.Code = dr["Code"].ToString().Trim();
            obj.Memo = dr["Memo"].ToString().Trim();
            obj.JournalID = CommonUtility.Util.if_i(dr["JournalID"], 0);
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.Reserve = CommonUtility.Util.if_dec(dr["Reserve"], 0);
            obj.Divert = CommonUtility.Util.if_dec(dr["Divert"], 0);
            obj.BankID = (eRDBBank)CommonUtility.Util.if_i(dr["BankID"], 0);

            return obj;
        }

        public static int InsertRDBReject(RDBReject item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertReject";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReportDate", item.ReportDate);
            prms.Add("@ZID", item.ZID);
            prms.Add("@DDA", item.DDA);
            prms.Add("@ABA", item.ABA);
            prms.Add("@Amount", item.Amount);
            prms.Add("@Code", item.Code);
            prms.Add("@Memo", item.Memo);

            DataLayer.AppendParamters(cmd, prms);

            item.RejectID = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return item.RejectID;
        }

        #endregion

        #region RESERVE_RESERVE

        public static RDBReserve GetRDBReserve(int ReserveID, int ZID)
        {
            RDBReserve objRR = null;

            Hashtable prms = new Hashtable();
            prms.Add("@ReserveID", ReserveID);
            prms.Add("@ZID", ZID);
            List<RDBReserve> li = GetRDBReserve(prms);

            if (li != null && li.Count == 1)
            {
                objRR = li[0];
            }

            return objRR;
        }

        public static List<RDBReserve> GetRDBReserve(Hashtable prms)
        {
            List<RDBReserve> li = new List<RDBReserve>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectReserve";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    li.Add(FillRDBReserve(dr));
                }
            };

            return li;
        }

        public static RDBReserve FillRDBReserve(DataRow dr)
        {
            RDBReserve obj = new RDBReserve();

            obj.ReserveID = CommonUtility.Util.if_i(dr["ReserveID"], 0);
            obj.ZID = CommonUtility.Util.if_i(dr["ZID"], 0);
            obj.ReportDate = CommonUtility.Util.if_d(dr["ReportDate"]);
            obj.Amount = CommonUtility.Util.if_dec(dr["Amount"], 0);
            obj.JournalIDReserve = CommonUtility.Util.if_i(dr["JournalIDReserve"], 0);
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.Reserve = CommonUtility.Util.if_dec(dr["Reserve"], 0);
            obj.Divert = CommonUtility.Util.if_dec(dr["Divert"], 0);
            obj.ReservePct = CommonUtility.Util.if_dec(dr["ReservePct"], 0);
            obj.BankID = (eRDBBank)CommonUtility.Util.if_i(dr["BankID"], 0);
            obj.BatchAmount = CommonUtility.Util.if_dec(dr["BatchAmount"], 0);
            obj.JournalIDDivert = CommonUtility.Util.if_i(dr["JournalIDDivert"], 0);
            obj.BatchNetAmount = CommonUtility.Util.if_dec(dr["BatchNetAmount"], 0);
            obj.CalcReserve = CommonUtility.Util.if_dec(dr["CalcReserve"], 0);
            obj.CalcReservePct = CommonUtility.Util.if_dec(dr["CalcReservePct"], 0);

            obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"]);
            obj.SettlePlatformMID = CommonUtility.Util.if_s(dr["SettlePlatformMID"]);

            obj.ReserveSourceID = (eRDBReserveSourceID)CommonUtility.Util.if_i(dr["ReserveSourceID"], 0);
            obj.MethodID = (eRDBTransactionMethod)CommonUtility.Util.if_i(dr["MethodID"], 0);
            
            obj.Notes = CommonUtility.Util.if_s(dr["Notes"]);

            obj.PostedDate = CommonUtility.Util.if_d(dr["PostedDate"]);
            obj.DiversionIDs = CommonUtility.Util.if_s(dr["DiversionIDs"]);

            obj.MerchantAppUID = CommonUtility.Util.if_s(dr["MerchantAppUID"]);

            obj.Rnk = CommonUtility.Util.if_i(dr["Rnk"], 0);

            return obj;
        }

        public static int UpdateRDBReserve(RDBReserve item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_UpdateReserve";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReserveID", item.ReserveID);
            prms.Add("@ZID", item.ZID);
            prms.Add("@Divert", item.Divert);
            prms.Add("@Reserve", item.Reserve);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public static DateTime GetReserveLastReportDate()
        {
            DateTime dt = DateTime.MinValue;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectReserveLastReportDate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            dt = CommonUtility.Util.if_date(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), dt);

            return dt;
        }

        public static DateTime GetDivertLastReportDate()
        {
            DateTime dt = DateTime.MinValue;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivertLastReportDate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            dt = CommonUtility.Util.if_date(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), dt);

            return dt;
        }

        public static int InsertRDBReserve(RDBReserve item)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertReserve";
            cmd.CommandType = CommandType.StoredProcedure;
     
            cmd.Parameters.AddWithValue("@ZID", item.ZID);
            cmd.Parameters.AddWithValue("@ReportDate", item.ReportDate);
            cmd.Parameters.AddWithValue("@Amount", item.Amount);

            cmd.Parameters.AddWithValue("@Reserve", item.Reserve);
            cmd.Parameters.AddWithValue("@Divert", item.Divert);

            if (item.BankID > 0)
            {
                cmd.Parameters.AddWithValue("@BankID", item.BankID);
            }

            cmd.Parameters.AddWithValue("@ReserveSourceID", item.ReserveSourceID);
            cmd.Parameters.AddWithValue("@MethodID", item.MethodID);
            cmd.Parameters.AddWithValue("@Notes", item.Notes);

            item.ReserveID = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return item.ReserveID;
        }

        #endregion


        public static DataSet GetRDBBalance(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectBalance";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataSet GetRDBActivity(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectActivity";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataSet GetRDBStatement(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectStatement";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataSet GetRDBStatementMonth(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectStatementMonth";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static List<RDBSummary> GetRDBSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectSummary_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            List<RDBSummary> li = null;

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<RDBSummary>();

                foreach (DataRow dr in dt.Rows)
                {
                    li.Add(FillRDBSummary(dr));
                }
            };

            return li;
        }

        private static RDBSummary FillRDBSummary(DataRow dr)
        {
            RDBSummary obj = new RDBSummary();

            obj.MerchantID = CommonUtility.Util.if_s(dr["merchantid"]);
            obj.ZID = CommonUtility.Util.if_i(dr["zid"], 0);
            obj.DBAName = CommonUtility.Util.if_s(dr["dba"]);
            obj.Divert_Deposit = CommonUtility.Util.if_dec(dr["Divert Deposit"], 0m);
            obj.Divert_Release = CommonUtility.Util.if_dec(dr["Divert Release"], 0m);
            obj.Divert_ToReserve = CommonUtility.Util.if_dec(dr["TransferAmountFromDivert"], 0m);
            obj.Divert_Net = CommonUtility.Util.if_dec(dr["Divert Net"], 0m);
            obj.Reserve_Deposit = CommonUtility.Util.if_dec(dr["Reserve Deposit"], 0m);
            obj.Reserve_Release = CommonUtility.Util.if_dec(dr["Reserve Release"], 0m);
            obj.Reserve_FromDivert = CommonUtility.Util.if_dec(dr["TransferAmount"], 0m);
            obj.Reserve_Net = CommonUtility.Util.if_dec(dr["Reserve Net"], 0m);
            obj.Balance = CommonUtility.Util.if_dec(dr["Balance"], 0m);
            obj.RowNum = CommonUtility.Util.if_i(dr["RowNum"], 0);
            obj.TotalRecordCount = CommonUtility.Util.if_i(dr["TotalRecordCount"], 0);
            obj.HasPending = CommonUtility.Util.if_b(dr["HasPending"], false);

            return obj;
        }

        //public static DataTable GetRDBDivertDetail(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_RDB_SelectDivertDetail";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        //}

        public static int InsertRDBJournal(int ZID, DateTime PostedDate, decimal Amount, eRDBReserveType ReserveTypeID, eRDBReserveSourceID ReserveSourceID, int BankID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertJournal";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", ZID);
            prms.Add("@PostedDate", PostedDate);
            prms.Add("@Amount", Amount);
            prms.Add("@ReserveTypeID", ReserveTypeID);
            prms.Add("@ReserveSourceID", ReserveSourceID);
            prms.Add("@BankID", BankID);

            DataLayer.AppendParamters(cmd, prms);

            return CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);
        }

        #region STATIC_LISTS

        public static IList<GenericListItem> GetRDBBank()
        {
            return GetRDBBank(0);
        }

        public static IList<GenericListItem> GetRDBBank(int ZID)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectBank";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            if (ZID > 0)
            {
                prms.Add("@ZID", ZID);
            }

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["BankName"].ToString();
                item.ItemValue = dr["BankID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBDiversionReason()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDiversionReason";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Reason"].ToString();
                item.ItemValue = dr["DiversionReasonID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBDiversionResolution()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDiversionResolution";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Resolution"].ToString();
                item.ItemValue = dr["DiversionResolutionID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBDiversionType()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDiversionType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["DiversionType"].ToString();
                item.ItemValue = dr["DiversionTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBDivertCategory()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivertCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Category"].ToString();
                item.ItemValue = dr["DivertCategoryID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        //public static IList<GenericListItem> GetRDBDivertGroup()
        //{

        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_RDB_SelectDivertGroup";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, new Hashtable());

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

        //    IList<GenericListItem> list = new List<GenericListItem>();
        //    GenericListItem item = null;

        //    while (dr.Read())
        //    {
        //        item = new GenericListItem();
        //        item.ItemText = dr["DivertGroup"].ToString();
        //        item.ItemValue = dr["DivertGroupID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();

        //    return list;
        //}

        public static IList<GenericListItem> GetRDBEntryType()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectEntryType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["EntryTypeDesc"].ToString();
                item.ItemValue = dr["EntryTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBTransactionType()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectTransactionType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["TransType"].ToString();
                item.ItemValue = dr["TransTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBReserveSource()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectReserveSource";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["SourceDesc"].ToString();
                item.ItemValue = dr["ReserveSourceID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public static IList<GenericListItem> GetRDBReserveType()
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectReserveType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["TypeDesc"].ToString();
                item.ItemValue = dr["ReserveTypeID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }


        public static IList<GenericListItem> GetRDBTransactionMethod()
        {
            return GetRDBTransactionMethod(eRDBTransactionMethodType.Release);
        }

        public static IList<GenericListItem> GetRDBTransactionMethod(eRDBTransactionMethodType mt)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectTransactionMethod";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, new Hashtable());

            Hashtable prms = new Hashtable();
            prms.Add("@MethodTypeID", (int)mt);
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Method"].ToString();
                item.ItemValue = dr["MethodID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        #endregion

        #region TRANSACTIONAL_FUNCTIONS


        public static int InsertRDBJournalDivertSummaryTrans(int zid, DateTime report_date)
        {
            return InsertRDBJournalDivertSummaryTrans(zid, report_date, DateTime.MinValue);
        }

        public static int InsertRDBJournalDivertSummaryTrans(int zid, DateTime report_date, DateTime posted_date) 
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertJournalDivertSummaryTrans";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", zid);
            prms.Add("@ReportDate", report_date);

            if (posted_date != DateTime.MinValue)
            {
                prms.Add("@PostedDate", posted_date);
            }

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }

        public static int InsertRDBJournalReleaseTrans(RDBRelease item, DateTime PostedDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertJournalReleaseTrans";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", item.ZID);
            prms.Add("@ReleaseID", item.ReleaseID);

            if (!PostedDate.Equals(DateTime.MinValue))
                prms.Add("@PostedDate", PostedDate);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }

        public static int InsertRDBJournalReserveTrans(int reserveid, int zid, int UserID, DateTime PostedDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertJournalReserveTrans";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", zid);
            prms.Add("@ReserveID", reserveid);

            prms.Add("@UserID", UserID);

            if (!PostedDate.Equals(DateTime.MinValue))
                prms.Add("@PostedDate", PostedDate);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }

        public static int InsertTransferDivert2Reserve(int ZID, decimal TransferAmount, eRDBBank BankID, int UserID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertTransferDivert2Reserve";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", ZID);
            prms.Add("@TransferAmount", TransferAmount);
            prms.Add("@BankID", (int)BankID);
            prms.Add("@UserID", UserID);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }

        public static int InsertRDBJournalManualTrans(RDBReserve item, int UserID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertJournalManualTrans";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", item.ZID);

            prms.Add("@ReportDate", item.ReportDate);
            prms.Add("@Amount", item.Amount);
            prms.Add("@BankID", item.BankID);
            prms.Add("@Notes", item.Notes);
            prms.Add("@MethodID", item.MethodID);

            prms.Add("@CreatedUserID", UserID);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;
        }

        #endregion

        /// <summary>
        /// get chargeback (cbtype=1) information for merchants
        /// </summary>
        /// <param name="MID"></param>
        /// <param name="ReportDateBegin">start ReportDate, inclusive</param>
        /// <param name="ReportDateEnd">end ReportDate, not-inclusive</param>
        /// <returns></returns>
        public static decimal GetChargebackInfo(string MID, DateTime ReportDateBegin, DateTime ReportDateEnd)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_GetChargebackInfo";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MID);
            prms.Add("@ReportDateBegin", ReportDateBegin);
            prms.Add("@ReportDateEnd", ReportDateEnd);

            DataLayer.AppendParamters(cmd, prms);

            decimal amount = CommonUtility.Util.if_dec(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()), 0);

            return amount;
        }

        public static DateTime GetLastBatchDate(string MID)
        {

            DateTime retDt = DateTime.MinValue;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_GetLastBatchDate";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MID);

            DataLayer.AppendParamters(cmd, prms);

            string ret = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());

            //if( 
            //retDt = CommonUtility.Util.if_d(), DateTime.MinValue);

            return retDt;
        }

        public static DataSet GetBatchDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectBatchDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataSet GetReleaseBatch(DateTime DateCreated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectReleaseBatch";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@DateCreated", DateCreated);

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataSet GetDivertBatch(DateTime DateCreated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivertBatch";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@DateCreated", DateCreated);

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        //public static DataSet GetDivertBatch(DateTime DateCreated)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_RDB_SelectDivertSummary";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();
        //    prms.Add("@QAReportDate", DateCreated);
        //    prms.Add("@ViewPendingRecords", 0);  // only get already posted 
        //    prms.Add("@BankID", 2); // wood forest

        //    DataLayer.AppendParamters(cmd, prms);

        //    return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        //}


        //public static int InsertRDBReleaseVoid(int zid, int releaseid, int userid, DateTime ReportDate)
        public static int InsertRDBReleaseVoid(int zid, int releaseid, int userid)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertReleaseVoid";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", zid);
            prms.Add("@ReleaseID", releaseid);
            prms.Add("@UserID", userid);
            //prms.Add("@ReportDate", ReportDate);

            DataLayer.AppendParamters(cmd, prms);

            int rowcount = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

            return rowcount;


        }

        public static DataSet GetRDBDivertSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivertSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataSet GetBalanceByBank(int zid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectBalanceByBank";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@ZID", zid);

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static decimal GetBalanceByBank(int zid, eRDBBank bank, eRDBReserveType reservetype)
        {
            decimal ret = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectBalanceByBank";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@ZID", zid);
            prms.Add("@BankID", (int)bank);
            prms.Add("@ReserveTypeID", (int)reservetype);

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows.Count == 1)
            {
                ret = CommonUtility.Util.if_dec(ds.Tables[0].Rows[0]["Balance"], 0);
            }

            return ret;
        }

        public static void ImportRDB_Reserve(DateTime dt)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_Import_Reserve";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@ReportDate", dt.ToShortDateString());
            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public static void ImportRDB_Divert(DateTime dt)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_Import_Divert";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@ReportDate", dt.ToShortDateString());
            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public static void UpdateRDBReserveAllocationManual(int reserve_id, int zid, DateTime reportdate, decimal decNewPerc)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_UpdateReserveAllocationManual";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ReserveID", reserve_id);
            prms.Add("@zid", zid);
            prms.Add("@ReportDate", reportdate);
            prms.Add("@NewReservePerc", decNewPerc);

            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataTable GetRDBDivertSummaryCategory(int zid, DateTime reportdate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivertSummaryCategory";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@ZID", zid);
            prms.Add("@ReportDate", reportdate);

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataTable GetRDBDivertBreakdown(string mid, DateTime reportdate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectDivertBreakdown";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@MID", mid);
            prms.Add("@ReportDate", reportdate);

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }


        public static List<RDBUpload> GetRDBUpload(Hashtable prms)
        {
            List<RDBUpload> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_SelectUpload_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<RDBUpload>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    li.Add(FillRDBUpload(dr));
                }
            };

            return li;
        }

        public static RDBUpload FillRDBUpload(DataRow dr)
        {
            RDBUpload obj = new RDBUpload();

            obj.UploadID = CommonUtility.Util.if_i(dr["UploadID"], 0);
            obj.UploadTypeID = (eRDBReserveUploadTypeID)CommonUtility.Util.if_i(dr["UploadTypeID"], 0);
            obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);
            obj.Filename = dr["Filename"].ToString().Trim();
            obj.TotalImported = CommonUtility.Util.if_i(dr["TotalImported"], 0);
            obj.UploadedBy = dr["UploadedBy"].ToString().Trim();
            obj.DateCompleted = CommonUtility.Util.if_d(dr["DateCompleted"]);
            obj.LastUploadedInType = CommonUtility.Util.if_d(dr["LastUploadedInType"]);
            obj.ReportDates = dr["ReportDates"].ToString();

            return obj;
        }


        public static RDBUpload InsertRDBUpload(RDBUpload objU)
        {
            if (objU != null && objU.UploadID <= 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_RDB_InsertUpload";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@UploadTypeID", objU.UploadTypeID);
                prms.Add("@Filename", objU.Filename);
                prms.Add("@UploadedBy", objU.UploadedBy);


                DataLayer.AppendParamters(cmd, prms);

                int id = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);

                if (id > 0)
                {
                    objU.UploadID = id;
                }
                else
                {
                    objU.UploadID = -1;
                }

                return objU;
            }
            else
            {
                return null;
            }

        }

        public static void UpdateRDBUpload(RDBUpload objU)
        {
            if (objU != null && objU.UploadID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_RDB_UpdateUpload";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UploadID", objU.UploadID);
                cmd.Parameters.AddWithValue("@UploadTypeID", objU.UploadTypeID);
                cmd.Parameters.AddWithValue("@TotalImported", objU.TotalImported);
                cmd.Parameters.AddWithValue("@MD050Imported", objU.MD050Imported);
                cmd.Parameters.AddWithValue("@ReportDates", objU.ReportDates);

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertRDBJournalRejectTrans(RDBReject item, DateTime dateTime)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_InsertJournalRejectTrans";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ZID", item.ZID);
            prms.Add("@RejectID", item.RejectID);

            if (item.PostedDate != DateTime.MinValue)
            {
                prms.Add("@PostedDate", item.PostedDate);
            }

            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public static int InsertADR060(Hashtable prms)
        {
            int id = 0;

            if (prms != null)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Insert_ADR060";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                id = CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringFDRDBBuild()), 0);
            }

            return id;
        }


        public static DataSet GetImportSummary(DateTime reportDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_ImportReportSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReportDate", reportDate);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public static List<RDBImportError> ValidateDailyImport(DateTime reportDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_DataCheck";
            cmd.CommandType = CommandType.StoredProcedure;

            if(reportDate != DateTime.MinValue)
                cmd.Parameters.AddWithValue("@ReportDate", reportDate.Date);

            Dictionary<DateTime, RDBImportError> errors = new Dictionary<DateTime, RDBImportError>();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                DateTime errReportDate;
                while (rdr.Read())
                {
                    errReportDate = DateTime.Parse(rdr["ReportDate"].ToString());

                    if (errors.ContainsKey(errReportDate))
                    {
                        errors[errReportDate].ErrorMessages.Add(rdr["Result"].ToString());
                    }
                    else
                    {
                        RDBImportError error = new RDBImportError();
                        error.ReportDate = errReportDate;
                        error.ErrorMessages.Add(rdr["Result"].ToString());

                        errors.Add(errReportDate, error);
                    }
                }

                rdr.Close();
            }

            return errors.Values.ToList<RDBImportError>();
        }

        public static List<RDBImportError> ValidateReportImport(DateTime reportDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_ImportCheck";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReportDate", reportDate.Date);

            List<RDBImportError> errors = new List<RDBImportError>();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    RDBImportError error = new RDBImportError();
                    error.ReportDate = DateTime.Parse(rdr["ReportDate"].ToString());
                    error.ErrorMessages.Add(rdr["Result"].ToString());

                    errors.Add(error);
                }

                rdr.Close();
            }

            return errors;
        }

        public static DataTable BulkReleasesPost(DataTable dataTable, int current_userid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RDB_ProcessReleases";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@Releases";
            param.SqlDbType = SqlDbType.Structured;
            param.Value = dataTable;
            param.Direction = ParameterDirection.Input;

            cmd.Parameters.Add(param);
            cmd.Parameters.AddWithValue("@CreatedUserID", current_userid);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }


    }
}
