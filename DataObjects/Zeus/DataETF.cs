using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using CommonUtility;

namespace PaymentXP.DataObjects
{
    public class DataETF
    {
        private static DataETF m_Instance;

        public static DataETF GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataETF();

            return m_Instance;
        }

        public DataETF()
        {
        }

        //New Procedures for ETFMerchants

        public DataSet GetETFDetails(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_LoadETFDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetETFMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchETFMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public ETF GetETFMerchant(string ETFUID, string MerchantAppUID)
        {
            return GetETFMerchant(ETFUID, MerchantAppUID, TimeZones.NoTimeZone);
        }


        public ETF GetETFMerchant(string ETFUID, string MerchantAppUID, TimeZones usrTimeZone)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchETFMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ETFUID", DataLayer.UID2Field(ETFUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            ETF objETF = new ETF();

            while (dr.Read())
            {
                objETF.UID = dr["UID"].ToString();
                objETF.ETFID = dr["ETFID"].ToString();
                objETF.MerchantAppUID = dr["MerchantAppUID"].ToString();
                objETF.MerchantID = dr["ID"].ToString();
                objETF.DBAName = dr["DBA"].ToString();
                objETF.MerchantClosureCodeUID = dr["MerchantClosureCodeUID"].ToString();
                objETF.ETFStatusUID = dr["StatusUID"].ToString();
                objETF.ETFStatus = dr["Status"].ToString();
                objETF.SuggestedETF = DataLayer.Field2Dec(dr["SuggestedETF"]);
                objETF.ActualETF = DataLayer.Field2Dec(dr["ActualETF"]);
                objETF.AvgMonthlyFees = DataLayer.Field2Dec(dr["AvgMonthlyFees"]);
                objETF.Balance = DataLayer.Field2Dec(dr["Balance"]);
                objETF.ContractMonths = DataLayer.Field2Int(dr["ContractMonths"]);
                objETF.RemainingMonths = DataLayer.Field2Int(dr["RemainingMonths"]);
                objETF.UserCreated = dr["UserCreated"].ToString();
                objETF.UserUpdated = dr["UserUpdated"].ToString();
                objETF.TransID = DataLayer.Field2Str(dr["TransID"]);

                DateTime dtApproved;
                DateTime dtETFApproved;
                DateTime dtUpdated;
                DateTime dtCreated;

                DateTime.TryParse(dr["ApprovedDate"].ToString(), out dtApproved);
                DateTime.TryParse(dr["ETFApprovedDate"].ToString(), out dtETFApproved);
                DateTime.TryParse(dr["DateUpdated"].ToString(), out dtUpdated);
                DateTime.TryParse(dr["DateCreated"].ToString(), out dtCreated);

                //do not convert ETFApprovedDate because we have code that saves a server
                //DateTime.Now timestamp for some updates and not for some instances
                objETF.ETFApprovedDate = dtETFApproved;

                if (usrTimeZone == TimeZones.NoTimeZone)
                {
                    objETF.ApprovedDate = dtApproved;
                    objETF.DateUpdated = dtUpdated;
                    objETF.DateCreated = dtCreated;
                }
                else
                {
                    objETF.ApprovedDate = dtApproved.ConvertPSTToUserTime(usrTimeZone);
                    objETF.DateUpdated = dtUpdated.ConvertPSTToUserTime(usrTimeZone);
                    objETF.DateCreated = dtCreated.ConvertPSTToUserTime(usrTimeZone);
                }
            }

            dr.Close();
            return objETF;
        }

        public bool UpdateETFMerchant(ETF objETF)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateETFMerchant";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ETFUID", DataLayer.UID2Field(objETF.UID)));
            cmd.Parameters.Add(new SqlParameter("@ETFID", objETF.ETFID));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(objETF.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(objETF.ETFStatusUID)));
            cmd.Parameters.Add(new SqlParameter("@SuggestedETF", DataLayer.Decimal2Field(objETF.SuggestedETF)));
            cmd.Parameters.Add(new SqlParameter("@ActualETF", DataLayer.Decimal2Field(objETF.ActualETF)));
            cmd.Parameters.Add(new SqlParameter("@AvgMonthlyFees", DataLayer.Decimal2Field(objETF.AvgMonthlyFees)));
            cmd.Parameters.Add(new SqlParameter("@ContractMonths", DataLayer.Int2Field(objETF.ContractMonths)));
            cmd.Parameters.Add(new SqlParameter("@RemainingMonths", DataLayer.Int2Field(objETF.RemainingMonths)));
            cmd.Parameters.Add(new SqlParameter("@Balance", DataLayer.Decimal2Field(objETF.Balance)));
            cmd.Parameters.Add(new SqlParameter("@ETFApprovedDate", DataLayer.Date2Field(objETF.ETFApprovedDate)));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objETF.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@TransID", objETF.TransID));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return (intRows > 0);
        }

        public void LoadCancelledAccounts()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_LoadCancelledAccounts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public decimal GetSuggestedEtf(int ID, int ContractMonths)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetSuggestedETF";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ZID", ID));
            cmd.Parameters.Add(new SqlParameter("@ContractMonths", ContractMonths));

            decimal ds = Convert.ToDecimal(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
            return ds;
        }

        //public IList<ETFStatusHistory> GetETFStatus(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_GetETFStatusHistory";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

        //    IList<ETFStatusHistory> list = new List<ETFStatusHistory>();
        //    ETFStatusHistory item = null;

        //    while (dr.Read())
        //    {
        //        item = new ETFStatusHistory();
        //        item.ETFUID = dr["ETFUID"].ToString();
        //        item.ETFID = dr["ETFID"].ToString();
        //        item.StatusUID = dr["StatusUID"].ToString();
        //        item.Status = dr["Status"].ToString();
        //        item.UserCreated = dr["UserCreated"].ToString();
        //        item.StatusChangedDate = Convert.ToDateTime(dr["StatusChangedDate"]);
        //        item.UserUID = dr["UserUID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}

        public DataSet GetETFStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetETFStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public IList<GenericListItem> GetMerchantMIDs(string merchantappuid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCorporateSubs";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ParentUID", merchantappuid));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();

                item.ItemText = dr["SettlePlatformMid"].ToString();
                item.ItemValue = dr["SettlePlatformMid"].ToString();

                list.Add(item);
            }

            dr.Close();
            return list;
        }
    }
}
