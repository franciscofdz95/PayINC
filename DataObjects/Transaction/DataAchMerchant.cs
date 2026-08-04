using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataAchMerchant
    {
        private static DataAchMerchant m_Instance;

        public static DataAchMerchant GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataAchMerchant();

            return m_Instance;
        }

        private DataSet GetMerchantAchProfile(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Merchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            //return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild(ConfigurationManager.AppSettings.Get("ConnectACHCenturion2")));
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public static DataSet GetMerchantAchStatement(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Statement";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public AchMerchant GetAchMerchant(int MerchantID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@merchant_id", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Merchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            AchMerchant ach = null;

            if (dr.Read())
            {
                ach = new AchMerchant();

                ach.AchID = Int32.Parse(dr["AchID"].ToString());
                ach.MerchantID = Int32.Parse(dr["MerchantID"].ToString());
                ach.Active = DataLayer.Field2Bool(System.Convert.ToBoolean(dr["Active"]));
                ach.AchCoName = DataLayer.Field2Str(dr["AchCoName"]);
                //BatchUpload
                ach.AchDescrp = DataLayer.Field2Str(dr["AchDescrp"].ToString());
                ach.AchDiscrtn = DataLayer.Field2Str(dr["AchDiscrtn"].ToString());
                ach.TransRoute = DataLayer.Field2Str(dr["TransRoute"].ToString());
                ach.AccountNo = DataLayer.Field2Str(dr["AccountNo"].ToString());
                ach.dfiAcctName = DataLayer.Field2Str(dr["dfiAcctName"].ToString());
                ach.Reservepct = DataLayer.Field2Dec(dr["Reservepct"]);
                ach.ReservePeriod = DataLayer.Field2Int(dr["ReservePeriod"]);
                ach.HoldPeriod = DataLayer.Field2Int(dr["HoldPeriod"]);
                ach.AdditionalFiles = DataLayer.Field2Dec(dr["AdditionalFiles"]);
                ach.FileLoadFee = DataLayer.Field2Dec(dr["FileLoadFee"]);
                ach.ItemFee = DataLayer.Field2Dec(dr["ItemFee"]);
                ach.StatementFee = DataLayer.Field2Dec(dr["StatementFee"]);
                ach.InquiryFee = DataLayer.Field2Dec(dr["InquiryFee"]);
                ach.MonthlyMin = DataLayer.Field2Dec(dr["MonthlyMin"]);
                ach.OverDraftFee = DataLayer.Field2Dec(dr["OverDraftFee"]);
                ach.ReturnFee = DataLayer.Field2Dec(dr["ReturnFee"]);
                ach.ItemLimitAmount = DataLayer.Field2Dec(dr["ItemLimitAmount"]);
                ach.AchDescrp = DataLayer.Field2Str(dr["AchDescrp"]);
                ach.ProcessFee = DataLayer.Field2Dec(dr["ProcessFee"]);
                ach.WithdrawTR = DataLayer.Field2Str(dr["WithdrawTR"]);
                ach.WithdrawAcctNo = DataLayer.Field2Str(dr["WithdrawAcctNo"]);

                ach.WithdrawFees_AchID = DataLayer.Field2Int(dr["WithdrawFees_AchID"]);
                ach.WithdrawFunds_AchID = DataLayer.Field2Int(dr["WithdrawFunds_AchID"]);

                ach.AllowBlindCredits = DataLayer.Field2Bool(dr["AllowBlindCredits"]);
                ach.MonthlyBase = DataLayer.Field2Bool(dr["MonthlyBase"]);

                if (dr["StopEFTFrom"] != null && dr["StopEFTFrom"].ToString().Trim().Equals("Y"))
                    ach.StopEFTFrom = true;
                else
                    ach.StopEFTFrom = false;

                ach.ProduceRtnFile = DataLayer.Field2Bool(dr["ProduceRtnFile"]);
                ach.ProduceRspFile = DataLayer.Field2Bool(dr["ProduceRspFile"]);

                ach.Secc = DataLayer.Field2Str(dr["Secc"]);

                if (dr["BankID"] != System.DBNull.Value)
                    ach.BankID = Int32.Parse(dr["BankID"].ToString());
                else
                    ach.BankID = -1;

                ach.MerchantTypeCode = DataLayer.Field2Str(dr["MerchantTypeCode"]);
                ach.Test = DataLayer.Field2Str(dr["Test"]);

                if (dr["GroupID"] != System.DBNull.Value)
                    ach.GroupID = Int32.Parse(dr["GroupID"].ToString());
                else
                    ach.GroupID = -1;
            }

            dr.Close();

            return ach;
        }

        public int UpdateAchMerchant(AchMerchant merchant)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Update_Merchant";
            cmd.CommandType = CommandType.StoredProcedure;
                                   
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchant.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@AchID", merchant.AchID));
            cmd.Parameters.Add(new SqlParameter("@Active", merchant.Active));
            cmd.Parameters.Add(new SqlParameter("@AchCoName", merchant.AchCoName));
            cmd.Parameters.Add(new SqlParameter("@AchDescrp", merchant.AchDescrp));
            cmd.Parameters.Add(new SqlParameter("@AchDiscrtn", merchant.AchDiscrtn));
            cmd.Parameters.Add(new SqlParameter("@Secc", merchant.Secc == "-1" ? System.Convert.DBNull : merchant.Secc));
            cmd.Parameters.Add(new SqlParameter("@BankID", merchant.BankID == -1 ? System.Convert.DBNull : merchant.BankID));
            cmd.Parameters.Add(new SqlParameter("@TransRoute", merchant.TransRoute));
            cmd.Parameters.Add(new SqlParameter("@AccountNo", merchant.AccountNo));
            cmd.Parameters.Add(new SqlParameter("@dfiAcctName", merchant.dfiAcctName));
            cmd.Parameters.Add(new SqlParameter("@WithdrawTR", merchant.WithdrawTR));
            cmd.Parameters.Add(new SqlParameter("@WithdrawAcctNo", merchant.WithdrawAcctNo));
            cmd.Parameters.Add(new SqlParameter("@Reservepct", merchant.Reservepct));
            cmd.Parameters.Add(new SqlParameter("@ReservePeriod", merchant.ReservePeriod));
            cmd.Parameters.Add(new SqlParameter("@HoldPeriod", merchant.HoldPeriod));
            cmd.Parameters.Add(new SqlParameter("@MerchantTypeCode", merchant.MerchantTypeCode == "-1" ? System.Convert.DBNull : merchant.MerchantTypeCode));
            cmd.Parameters.Add(new SqlParameter("@FileLoadFee", merchant.FileLoadFee));
            cmd.Parameters.Add(new SqlParameter("@AdditionalFiles", merchant.AdditionalFiles));
            cmd.Parameters.Add(new SqlParameter("@StatementFee", merchant.StatementFee));
            cmd.Parameters.Add(new SqlParameter("@ItemFee", merchant.ItemFee));
            cmd.Parameters.Add(new SqlParameter("@MonthlyMin", merchant.MonthlyMin));
            cmd.Parameters.Add(new SqlParameter("@InquiryFee", merchant.InquiryFee));
            cmd.Parameters.Add(new SqlParameter("@ReturnFee", merchant.ReturnFee));
            cmd.Parameters.Add(new SqlParameter("@OverDraftFee", merchant.OverDraftFee));
            cmd.Parameters.Add(new SqlParameter("@ProcessFee", merchant.ProcessFee));
            cmd.Parameters.Add(new SqlParameter("@ItemLimitAmount", merchant.ItemLimitAmount));
            cmd.Parameters.Add(new SqlParameter("@WithdrawFees_AchID", merchant.WithdrawFees_AchID));
            cmd.Parameters.Add(new SqlParameter("@WithdrawFunds_AchID", merchant.WithdrawFunds_AchID));
            cmd.Parameters.Add(new SqlParameter("@ProduceRspFile", merchant.ProduceRspFile));
            cmd.Parameters.Add(new SqlParameter("@ProduceRtnFile", merchant.ProduceRtnFile));
            cmd.Parameters.Add(new SqlParameter("@StopEFTFrom", merchant.StopEFTFrom == true ? "Y" : "N"));
            cmd.Parameters.Add(new SqlParameter("@MonthlyBase", merchant.MonthlyBase));
            cmd.Parameters.Add(new SqlParameter("@AllowBlindCredits", merchant.AllowBlindCredits));
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", merchant.UpdatedBy));
            cmd.Parameters.Add(new SqlParameter("@GroupID", merchant.GroupID == -1 ? System.Convert.DBNull : merchant.GroupID));
            cmd.Parameters.Add(new SqlParameter("@Test", merchant.Test == "-1" ? System.Convert.DBNull : merchant.Test));

            int intRows;

            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }

            return intRows;
        }

        public int InsertAchMerchant(AchMerchant merchant)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Insert_Merchant";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter achID = new SqlParameter("@AchID", merchant.AchID);
            achID.Direction = ParameterDirection.Output;

            cmd.Parameters.Add(achID);

            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchant.MerchantID));            
            cmd.Parameters.Add(new SqlParameter("@Active", merchant.Active));
            cmd.Parameters.Add(new SqlParameter("@AchCoName", merchant.AchCoName.Trim().Length == 0 ? System.Convert.DBNull : merchant.AchCoName));
            cmd.Parameters.Add(new SqlParameter("@AchDescrp", merchant.AchDescrp.Trim().Length == 0 ? System.Convert.DBNull : merchant.AchDescrp));
            cmd.Parameters.Add(new SqlParameter("@AchDiscrtn", merchant.AchDiscrtn.Trim().Length == 0 ? System.Convert.DBNull : merchant.AchDiscrtn));
            cmd.Parameters.Add(new SqlParameter("@Secc", merchant.Secc == "-1" ? System.Convert.DBNull : merchant.Secc));
            cmd.Parameters.Add(new SqlParameter("@BankID", merchant.BankID == -1 ? System.Convert.DBNull : merchant.BankID));
            cmd.Parameters.Add(new SqlParameter("@TransRoute", merchant.TransRoute.Trim().Length == 0 ? System.Convert.DBNull : merchant.TransRoute));
            cmd.Parameters.Add(new SqlParameter("@AccountNo", merchant.AccountNo.Trim().Length == 0 ? System.Convert.DBNull : merchant.AccountNo));
            cmd.Parameters.Add(new SqlParameter("@dfiAcctName", merchant.dfiAcctName.Trim().Length == 0 ? System.Convert.DBNull : merchant.dfiAcctName));
            cmd.Parameters.Add(new SqlParameter("@WithdrawTR", merchant.WithdrawTR.Trim().Length == 0 ? System.Convert.DBNull : merchant.WithdrawTR));
            cmd.Parameters.Add(new SqlParameter("@WithdrawAcctNo", merchant.WithdrawAcctNo.Trim().Length == 0 ? System.Convert.DBNull : merchant.WithdrawAcctNo));
            cmd.Parameters.Add(new SqlParameter("@Reservepct", merchant.Reservepct == 0 ? System.Convert.DBNull : merchant.Reservepct));
            cmd.Parameters.Add(new SqlParameter("@ReservePeriod", merchant.ReservePeriod == 0 ? System.Convert.DBNull : merchant.ReservePeriod));
            cmd.Parameters.Add(new SqlParameter("@HoldPeriod", merchant.HoldPeriod == 0 ? System.Convert.DBNull : merchant.HoldPeriod));
            cmd.Parameters.Add(new SqlParameter("@MerchantTypeCode", merchant.MerchantTypeCode == "-1" ? System.Convert.DBNull : merchant.MerchantTypeCode));
            cmd.Parameters.Add(new SqlParameter("@FileLoadFee", merchant.FileLoadFee == 0 ? System.Convert.DBNull : merchant.FileLoadFee));
            cmd.Parameters.Add(new SqlParameter("@AdditionalFiles", merchant.AdditionalFiles == 0 ? System.Convert.DBNull : merchant.AdditionalFiles));
            cmd.Parameters.Add(new SqlParameter("@StatementFee", merchant.StatementFee == 0 ? System.Convert.DBNull : merchant.StatementFee));
            cmd.Parameters.Add(new SqlParameter("@ItemFee", merchant.ItemFee == 0 ? System.Convert.DBNull : merchant.ItemFee));
            cmd.Parameters.Add(new SqlParameter("@MonthlyMin", merchant.MonthlyMin == 0 ? System.Convert.DBNull : merchant.MonthlyMin));
            cmd.Parameters.Add(new SqlParameter("@InquiryFee", merchant.InquiryFee == 0 ? System.Convert.DBNull : merchant.InquiryFee));
            cmd.Parameters.Add(new SqlParameter("@ReturnFee", merchant.ReturnFee == 0 ? System.Convert.DBNull : merchant.ReturnFee));
            cmd.Parameters.Add(new SqlParameter("@OverDraftFee", merchant.OverDraftFee == 0 ? System.Convert.DBNull : merchant.OverDraftFee));
            cmd.Parameters.Add(new SqlParameter("@ProcessFee", merchant.ProcessFee == 0 ? System.Convert.DBNull : merchant.ProcessFee));
            cmd.Parameters.Add(new SqlParameter("@ItemLimitAmount", merchant.ItemLimitAmount == 0 ? System.Convert.DBNull : merchant.ItemLimitAmount));
            cmd.Parameters.Add(new SqlParameter("@WithdrawFees_AchID", merchant.WithdrawFees_AchID == 0 ? System.Convert.DBNull : merchant.WithdrawFees_AchID));
            cmd.Parameters.Add(new SqlParameter("@WithdrawFunds_AchID", merchant.WithdrawFunds_AchID == 0 ? System.Convert.DBNull : merchant.WithdrawFunds_AchID));
            cmd.Parameters.Add(new SqlParameter("@ProduceRspFile", merchant.ProduceRspFile));
            cmd.Parameters.Add(new SqlParameter("@ProduceRtnFile", merchant.ProduceRtnFile));
            cmd.Parameters.Add(new SqlParameter("@StopEFTFrom", merchant.StopEFTFrom == true ? "Y" : "N"));
            cmd.Parameters.Add(new SqlParameter("@MonthlyBase", merchant.MonthlyBase));
            cmd.Parameters.Add(new SqlParameter("@AllowBlindCredits", merchant.AllowBlindCredits));
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", merchant.UpdatedBy));
            cmd.Parameters.Add(new SqlParameter("@GroupID", merchant.GroupID == -1 ? System.Convert.DBNull : merchant.GroupID));
            cmd.Parameters.Add(new SqlParameter("@Test", merchant.Test == "-1" ? System.Convert.DBNull : merchant.Test));

            int intRows = 0;

            try
            {
                //int y = 5 / intRows;
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if(intRows > 0)
                {
                    // succesfull insert therefore update MerchantApps table with new AchId for this merchant
                    DataMerchantApp data = DataAccess.DataMerchantAppDao;
                    data.UpdateMerchantAppAchID(merchant.MerchantID, DataLayer.Field2Int(achID.Value), "emmanuel");
                }
            }
            catch (Exception exc)
            {
                throw exc;
            }

            return intRows;

        }

        public bool ValidateTransRouteNumber(string transNo)
        {
            //bool valid = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Bank";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TransRoute", transNo));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            return dr.Read();
        }

        public SqlDataReader GetMonthlyHolidays(DateTime date)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Monthly_Holidays";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@BeginDate", date));

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

        }

        public IList<GenericListItem> GetStatementPeriod(int AchID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Statement_Period";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("AchID", AchID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Period"].ToString();
                item.ItemValue = dr["Period"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;

        }

        public IList<GenericListItem> GetRefcodes()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Refcode";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Description"].ToString();
                item.ItemValue = dr["Refcode"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;

        }

        public DataSet GetStatement(int AchID, DateTime Period)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Statement";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("AchID", AchID));
            cmd.Parameters.Add(new SqlParameter("Period", Period));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        }

        public DataSet GetStatementCustomer(int AchID, string customerID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Statement_Customer";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("AchID", AchID));
            cmd.Parameters.Add(new SqlParameter("CustomerID", customerID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        }

        public DataSet GetCustomerBalance(int AchID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Customer_Balance";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("AchID", AchID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        }
        

    }
}
