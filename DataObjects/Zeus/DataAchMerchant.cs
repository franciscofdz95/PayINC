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

            return GetAchMerchant(prms);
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
            cmd.Parameters.Add(new SqlParameter("@AccountType", merchant.AccountType == "-1" ? System.Convert.DBNull : merchant.AccountType));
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
            cmd.Parameters.Add(new SqlParameter("@ProcessFeeDollars", merchant.ProcessFeeDollars)); //PXP-3865 Rohit Thakur DiscountFeeDollars new field
            cmd.Parameters.Add(new SqlParameter("@ItemLimitAmount", merchant.HighTicket));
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
            //cmd.Parameters.Add(new SqlParameter("@AccountType", merchant.AccountType == -1 ? System.Convert.DBNull : merchant.AccountType));
            cmd.Parameters.Add(new SqlParameter("@MerchantStatusUID", merchant.MerchantStatusUID));
            cmd.Parameters.Add(new SqlParameter("@AverageTicket", merchant.AverageTicket));
            cmd.Parameters.Add(new SqlParameter("@MonthlyVolume", merchant.MonthlyVolume));
            cmd.Parameters.Add(new SqlParameter("@DSCFeeTransRoute", merchant.DSCFeeTransRoute));
            cmd.Parameters.Add(new SqlParameter("@DSCFeeAccountNo", merchant.DSCFeeAccountNo));

            cmd.Parameters.Add(new SqlParameter("@CreateHold", merchant.CreateHold));
            cmd.Parameters.Add(new SqlParameter("@OverrideSECC", merchant.OverrideSECC));
            cmd.Parameters.Add(new SqlParameter("@CheckDuplicateTrans", merchant.CheckDuplicateTrans));
            cmd.Parameters.Add(new SqlParameter("@Email", merchant.Email));
            cmd.Parameters.Add(new SqlParameter("@SuppressScrubReturnFee", merchant.SuppressScrubReturnFee));
            cmd.Parameters.Add(new SqlParameter("@NAICS", merchant.NAICS));

            cmd.Parameters.Add(new SqlParameter("@DiscountFeeCompletedPresentment", merchant.DiscountFeeCompletedPresentment));
            cmd.Parameters.Add(new SqlParameter("@DiscountFeeCompletedCredit", merchant.DiscountFeeCompletedCredit));
            cmd.Parameters.Add(new SqlParameter("@DiscountFeeDeclinedPresentment", merchant.DiscountFeeDeclinedPresentment));
            cmd.Parameters.Add(new SqlParameter("@ReseveCompletedPresentment", merchant.ReseveCompletedPresentment));
            cmd.Parameters.Add(new SqlParameter("@CompletedVerify", merchant.CompletedVerify));
            cmd.Parameters.Add(new SqlParameter("@CompletedPresentment", merchant.CompletedPresentment));
            cmd.Parameters.Add(new SqlParameter("@CompletedCredit", merchant.CompletedCredit));
            cmd.Parameters.Add(new SqlParameter("@CompletedMandate", merchant.CompletedMandate));
            cmd.Parameters.Add(new SqlParameter("@DeclinedVerify", merchant.DeclinedVerify));
            cmd.Parameters.Add(new SqlParameter("@DeclinedPresentment", merchant.DeclinedPresentment));
            cmd.Parameters.Add(new SqlParameter("@DeclinedCredit", merchant.DeclinedCredit));
            cmd.Parameters.Add(new SqlParameter("@DeclinedMandate", merchant.DeclinedMandate));
            cmd.Parameters.Add(new SqlParameter("@ReturnedVerify", merchant.ReturnedVerify));
            cmd.Parameters.Add(new SqlParameter("@ReturnedPresentment", merchant.ReturnedPresentment));
            cmd.Parameters.Add(new SqlParameter("@ReturnedCredit", merchant.ReturnedCredit));
            cmd.Parameters.Add(new SqlParameter("@ReturnedMandate", merchant.ReturnedMandate));
            cmd.Parameters.Add(new SqlParameter("@Chargeback", merchant.Chargeback));
            cmd.Parameters.Add(new SqlParameter("@CompletedRepresentment", merchant.CompletedRepresentment));
            cmd.Parameters.Add(new SqlParameter("@BacsFileSubmissionFee", merchant.BacsFileSubmissionFee));
            //code changes done for PXP-4990 by koshlendra start
            cmd.Parameters.Add(new SqlParameter("@EstimatedMonthlyVolume", merchant.EstimatedMonthlyVolume));
            cmd.Parameters.Add(new SqlParameter("@EstimatedMonthlyCredits", merchant.EstimatedMonthlyCredits));
            cmd.Parameters.Add(new SqlParameter("@EstimatedMonthlyReturns", merchant.EstimatedMonthlyReturns));
            cmd.Parameters.Add(new SqlParameter("@TinfoWrittenContractPercent", merchant.TinfoWrittenContractPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoInternetInitiatedPercent", merchant.TinfoInternetInitiatedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoPaymentPageURL", merchant.TinfoPaymentPageURL));
            cmd.Parameters.Add(new SqlParameter("@TinfoTelephoneInitiatedPercent", merchant.TinfoTelephoneInitiatedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoConsumerPercent", merchant.TinfoConsumerPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoBusinessPercent", merchant.TinfoBusinessPercent));
            //code changes done for PXP-4990 by koshlendra end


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
      //Niranjan :  PXP-3641 Zeus for Montreal: Option to Copy Documents and ACH tab when Copying a Profile.
        public int InsertCopyAchMerchant(string oldZid, string newZid)
        {
            int intRows = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Insert_Copy_Merchant";
            cmd.CommandType = CommandType.StoredProcedure;


            SqlParameter AchID = new SqlParameter("@AchID",0);
            AchID.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(AchID);          
            cmd.Parameters.Add(new SqlParameter("@MerchantID",newZid));
            cmd.Parameters.Add(new SqlParameter("@OldMerchantID", oldZid));
            string new_ACH = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringACHBuild());
            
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
            cmd.Parameters.Add(new SqlParameter("@AccountType", merchant.AccountType=="-1" ? System.Convert.DBNull:merchant.AccountType));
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
            cmd.Parameters.Add(new SqlParameter("@ProcessFeeDollars", merchant.ProcessFeeDollars == 0 ? System.Convert.DBNull : merchant.ProcessFeeDollars)); //PXP-3865 
            cmd.Parameters.Add(new SqlParameter("@ItemLimitAmount", merchant.HighTicket == 0 ? System.Convert.DBNull : merchant.HighTicket));
            cmd.Parameters.Add(new SqlParameter("@WithdrawFees_AchID", merchant.WithdrawFees_AchID == 0 ? System.Convert.DBNull : merchant.WithdrawFees_AchID));
            cmd.Parameters.Add(new SqlParameter("@WithdrawFunds_AchID", merchant.WithdrawFunds_AchID == 0 ? System.Convert.DBNull : merchant.WithdrawFunds_AchID));
            cmd.Parameters.Add(new SqlParameter("@ProduceRspFile", merchant.ProduceRspFile));
            cmd.Parameters.Add(new SqlParameter("@ProduceRtnFile", merchant.ProduceRtnFile));
            cmd.Parameters.Add(new SqlParameter("@StopEFTFrom", merchant.StopEFTFrom == true ? "Y" : "N"));
            cmd.Parameters.Add(new SqlParameter("@MonthlyBase", merchant.MonthlyBase));
            cmd.Parameters.Add(new SqlParameter("@AllowBlindCredits", merchant.AllowBlindCredits));
            cmd.Parameters.Add(new SqlParameter("@AddedBy", merchant.AddedBy));
            cmd.Parameters.Add(new SqlParameter("@UpdatedBy", merchant.UpdatedBy));
            cmd.Parameters.Add(new SqlParameter("@GroupID", merchant.GroupID == -1 ? System.Convert.DBNull : merchant.GroupID));
            cmd.Parameters.Add(new SqlParameter("@Test", merchant.Test == "-1" ? System.Convert.DBNull : merchant.Test));
            //cmd.Parameters.Add(new SqlParameter("@MerchantStatusID", merchant.MerchantStatusID));
            cmd.Parameters.Add(new SqlParameter("@MerchantStatusUID", merchant.MerchantStatusUID));

            cmd.Parameters.Add(new SqlParameter("@AverageTicket", merchant.AverageTicket));
            cmd.Parameters.Add(new SqlParameter("@MonthlyVolume", merchant.MonthlyVolume));
            cmd.Parameters.Add(new SqlParameter("@DSCFeeTransRoute", merchant.DSCFeeTransRoute));
            cmd.Parameters.Add(new SqlParameter("@DSCFeeAccountNo", merchant.DSCFeeAccountNo));
            cmd.Parameters.Add(new SqlParameter("@CreateHold", merchant.CreateHold));
            cmd.Parameters.Add(new SqlParameter("@OverrideSECC", merchant.OverrideSECC));
            cmd.Parameters.Add(new SqlParameter("@CheckDuplicateTrans", merchant.CheckDuplicateTrans));
            cmd.Parameters.Add(new SqlParameter("@Email", merchant.Email));
            cmd.Parameters.Add(new SqlParameter("@SuppressScrubReturnFee", merchant.SuppressScrubReturnFee));
            cmd.Parameters.Add(new SqlParameter("@NAICS", merchant.NAICS));

            cmd.Parameters.Add(new SqlParameter("@DiscountFeeCompletedPresentment", merchant.DiscountFeeCompletedPresentment));
            cmd.Parameters.Add(new SqlParameter("@DiscountFeeCompletedCredit", merchant.DiscountFeeCompletedCredit));
            cmd.Parameters.Add(new SqlParameter("@DiscountFeeDeclinedPresentment", merchant.DiscountFeeDeclinedPresentment));
            cmd.Parameters.Add(new SqlParameter("@ReseveCompletedPresentment", merchant.ReseveCompletedPresentment));
            cmd.Parameters.Add(new SqlParameter("@CompletedVerify", merchant.CompletedVerify));
            cmd.Parameters.Add(new SqlParameter("@CompletedPresentment", merchant.CompletedPresentment));
            cmd.Parameters.Add(new SqlParameter("@CompletedCredit", merchant.CompletedCredit));
            cmd.Parameters.Add(new SqlParameter("@CompletedMandate", merchant.CompletedMandate));
            cmd.Parameters.Add(new SqlParameter("@DeclinedVerify", merchant.DeclinedVerify));
            cmd.Parameters.Add(new SqlParameter("@DeclinedPresentment", merchant.DeclinedPresentment));
            cmd.Parameters.Add(new SqlParameter("@DeclinedCredit", merchant.DeclinedCredit));
            cmd.Parameters.Add(new SqlParameter("@DeclinedMandate", merchant.DeclinedMandate));
            cmd.Parameters.Add(new SqlParameter("@ReturnedVerify", merchant.ReturnedVerify));
            cmd.Parameters.Add(new SqlParameter("@ReturnedPresentment", merchant.ReturnedPresentment));
            cmd.Parameters.Add(new SqlParameter("@ReturnedCredit", merchant.ReturnedCredit));
            cmd.Parameters.Add(new SqlParameter("@ReturnedMandate", merchant.ReturnedMandate));
            cmd.Parameters.Add(new SqlParameter("@Chargeback", merchant.Chargeback));
            cmd.Parameters.Add(new SqlParameter("@CompletedRepresentment", merchant.CompletedRepresentment));
            cmd.Parameters.Add(new SqlParameter("@BacsFileSubmissionFee", merchant.BacsFileSubmissionFee));

            //code changes done for PXP-4990 by koshlendra start
            cmd.Parameters.Add(new SqlParameter("@EstimatedMonthlyVolume", merchant.EstimatedMonthlyVolume));
            cmd.Parameters.Add(new SqlParameter("@EstimatedMonthlyCredits", merchant.EstimatedMonthlyCredits));
            cmd.Parameters.Add(new SqlParameter("@EstimatedMonthlyReturns", merchant.EstimatedMonthlyReturns));
            cmd.Parameters.Add(new SqlParameter("@TinfoWrittenContractPercent", merchant.TinfoWrittenContractPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoInternetInitiatedPercent", merchant.TinfoInternetInitiatedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoPaymentPageURL", merchant.TinfoPaymentPageURL));
            cmd.Parameters.Add(new SqlParameter("@TinfoTelephoneInitiatedPercent", merchant.TinfoTelephoneInitiatedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoConsumerPercent", merchant.TinfoConsumerPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoBusinessPercent", merchant.TinfoBusinessPercent));           
            //code changes done for PXP-4990 by koshlendra end

            int intRows = 0;

            try
            {
                //int y = 5 / intRows;
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());

                if (intRows > 0)
                {
                    merchant.AchID = (int)cmd.Parameters["@AchID"].Value;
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

        public List<BusinessObjects.StandardEntryClassCode> GetStandardEntryClassCodeList(int AchID)
        {
            List<StandardEntryClassCode> codeList = new List<StandardEntryClassCode>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Ach_GetSeccCodes";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringRawDataDBBuild());

                /* Set up all Reports as a baseline for datapopulation */
                while (reader.Read())
                {
                    codeList.Add(new StandardEntryClassCode()
                    {
                        SeccID = (int)reader["SeccID"],
                        Code = (string)reader["Secc"]
                    });
                }
            }

            return (codeList.Count > 0) ? codeList : null;
        }

        public List<BusinessObjects.StandardEntryClassCode> GetMerchantStandardEntryCodeList(int AchID)
        {
            List<StandardEntryClassCode> codeList = new List<StandardEntryClassCode>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Ach_Select_Ach_Merchant_Secc";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AchID", AchID));

                SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

                /* Set up all Reports as a baseline for datapopulation */
                while (reader.Read())
                {
                    codeList.Add(new StandardEntryClassCode()
                    {
                        SeccID = (int)reader["SeccID"],
                        Code = (string)reader["Secc"],
                        IsDefault = (bool)reader["IsDefault"]
                    });
                }
            }

            return (codeList.Count > 0) ? codeList : null;
        }

        public void UpdateMerchantStandardEntryCodeList(int AchID, List<BusinessObjects.StandardEntryClassCode> codeList)
        {
            string csv_Codes = string.Empty;

            int defaultCode = 0;

            foreach (StandardEntryClassCode code in codeList)
            {
                csv_Codes += String.Format(",{0}", code.SeccID);

                if (code.IsDefault)
                {
                    defaultCode = code.SeccID;
                }
            }

            //trim first comma
            if (csv_Codes.Length > 1) { csv_Codes = csv_Codes.Substring(1); }

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Ach_Update_Merchant_Secc";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AchID", AchID));
                cmd.Parameters.Add(new SqlParameter("@SeccIDList", csv_Codes));
                cmd.Parameters.Add(new SqlParameter("@DefaultSeccID", defaultCode));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringACHBuild());
            }
        }

        public bool ValidateTransRouteNumber(string transNo)
        {
            bool valid = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Bank";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TransRoute", transNo));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            valid = dr.Read();
            dr.Close();
            return valid;
        }

        public SqlDataReader GetMonthlyHolidays(DateTime date)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Monthly_Holidays";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@BeginDate", date));

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

        }

        //Ani: DM-6867
        public SqlDataReader GetAllHolidays()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_All_Holidays";
            cmd.CommandType = CommandType.StoredProcedure;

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

        public DataSet GetCustomerBalance(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Customer_Balance";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        }
        
        public DataSet GetAchMerchantStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());
        }

        public static DataTable GetDeclineRecyclerReport(int merchantID, DateTime startDate, DateTime endDate)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Ach_ReportDeclineRecyclerRecurringLog";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@StartDate", startDate));
                cmd.Parameters.Add(new SqlParameter("@EndDate", endDate));

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringACHBuild());

                return dt;
            }
        }
        
        public AchMerchant Get_AchMerchant(int ACHID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@ach_id", ACHID);

            return GetAchMerchant(prms);
        }

        public AchMerchant GetAchMerchant(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Select_Merchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringACHBuild());

            AchMerchant ach = null;

            ach = FillAchMerchants(dr);


            return ach;
        }

        private AchMerchant FillAchMerchants(SqlDataReader dr)
        {

            AchMerchant ach = null;

            if (dr.Read())
            {
                ach = new AchMerchant();

                ach.AchID = Int32.Parse(dr["AchID"].ToString());
                ach.MerchantID = Int32.Parse(dr["MerchantID"].ToString());
                //ach.MerchantStatusID = Int32.Parse(dr["MerchantStatusID"].ToString());
                ach.MerchantStatusUID = dr["MerchantStatusUID"].ToString();
                ach.MerchantStatusName = dr["MerchantStatusName"].ToString();
                ach.Active = DataLayer.Field2Bool(System.Convert.ToBoolean(dr["Active"]));
                ach.AchCoName = DataLayer.Field2Str(dr["AchCoName"]);
                //BatchUpload
                ach.AchDescrp = DataLayer.Field2Str(dr["AchDescrp"].ToString());
                ach.AchDiscrtn = DataLayer.Field2Str(dr["AchDiscrtn"].ToString());
                ach.TransRoute = DataLayer.Field2Str(dr["TransRoute"].ToString());
                ach.AccountNo = DataLayer.Field2Str(dr["AccountNo"].ToString());
                ach.AccountNoMask = DataLayer.Field2Str(dr["AccountNoMask"]);
                ach.AccountType = DataLayer.Field2Str(dr["AccountType"].ToString());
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
                ach.HighTicket = DataLayer.Field2Dec(dr["ItemLimitAmount"]);
                ach.AchDescrp = DataLayer.Field2Str(dr["AchDescrp"]);
                ach.ProcessFee = DataLayer.Field2Dec(dr["ProcessFee"]);
                ach.ProcessFeeDollars = DataLayer.Field2Dec(dr["ProcessFeeDollars"]); //PXP-3865 Rohit Thakur 
                ach.MonthlyVolume = DataLayer.Field2Dec(dr["MonthlyVolume"]);
                ach.AverageTicket = DataLayer.Field2Dec(dr["AverageTicket"]);
                ach.WithdrawTR = DataLayer.Field2Str(dr["WithdrawTR"]);
                ach.WithdrawAcctNo = DataLayer.Field2Str(dr["WithdrawAcctNo"]);

                ach.WithdrawFees_AchID = DataLayer.Field2Int(dr["WithdrawFees_AchID"]);
                ach.WithdrawFunds_AchID = DataLayer.Field2Int(dr["WithdrawFunds_AchID"]);

                ach.AllowBlindCredits = DataLayer.Field2Bool(dr["AllowBlindCredits"]);
                ach.MonthlyBase = DataLayer.Field2Bool(dr["MonthlyBase"]);
                ach.DSCFeeTransRoute = DataLayer.Field2Str(dr["DSCFeeTransRoute"]);
                ach.DSCFeeAccountNo = DataLayer.Field2Str(dr["DSCFeeAccountNo"]);
                ach.CreateHold = DataLayer.Field2Bool(dr["CreateHold"]);
                ach.OverrideSECC = DataLayer.Field2Bool(dr["OverrideSECC"]);
                ach.CheckDuplicateTrans = DataLayer.Field2Bool(dr["CheckDuplicateTrans"]);
                ach.Email = DataLayer.Field2Str(dr["Email"]);

                if (dr["StopEFTFrom"] != null && dr["StopEFTFrom"].ToString().Trim().Equals("Y"))
                    ach.StopEFTFrom = true;
                else
                    ach.StopEFTFrom = false;

                ach.ProduceRtnFile = DataLayer.Field2Bool(dr["ProduceRtnFile"]);
                ach.ProduceRspFile = DataLayer.Field2Bool(dr["ProduceRspFile"]);
                ach.SuppressScrubReturnFee = DataLayer.Field2Bool(dr["SuppressScrubReturnFee"]);

                ach.Secc = DataLayer.Field2Str(dr["Secc"]);

                if (dr["BankID"] != System.DBNull.Value)
                    ach.BankID = Int32.Parse(dr["BankID"].ToString());
                else
                    ach.BankID = -1;

                ach.MerchantTypeCode = DataLayer.Field2Str(dr["MerchantTypeCode"]);
                ach.Test = DataLayer.Field2Str(dr["Test"]);
                ach.NAICS = DataLayer.Field2Str(dr["NAICS"]);
                ach.LocationID = DataLayer.Field2Str(dr["LocationID"]);

                if (dr["GroupID"] != System.DBNull.Value)
                    ach.GroupID = Int32.Parse(dr["GroupID"].ToString());
                else
                    ach.GroupID = -1;

                ach.SalesForceID = DataLayer.Field2Int(dr["SalesForceID"]);
                ach.DiscountFeeCompletedPresentment = DataLayer.Field2Dec(dr["DiscountFeeCompletedPresentment"]);
                ach.DiscountFeeCompletedCredit = DataLayer.Field2Dec(dr["DiscountFeeCompletedCredit"]);
                ach.DiscountFeeDeclinedPresentment = DataLayer.Field2Dec(dr["DiscountFeeDeclinedPresentment"]);
                ach.ReseveCompletedPresentment = DataLayer.Field2Dec(dr["ReseveCompletedPresentment"]);
                ach.CompletedVerify = DataLayer.Field2Dec(dr["CompletedVerify"]);
                ach.CompletedPresentment = DataLayer.Field2Dec(dr["CompletedPresentment"]);
                ach.CompletedCredit = DataLayer.Field2Dec(dr["CompletedCredit"]);
                ach.CompletedMandate = DataLayer.Field2Dec(dr["CompletedMandate"]);
                ach.DeclinedVerify = DataLayer.Field2Dec(dr["DeclinedVerify"]);
                ach.DeclinedPresentment = DataLayer.Field2Dec(dr["DeclinedPresentment"]);
                ach.DeclinedCredit = DataLayer.Field2Dec(dr["DeclinedCredit"]);
                ach.DeclinedMandate = DataLayer.Field2Dec(dr["DeclinedMandate"]);
                ach.ReturnedVerify = DataLayer.Field2Dec(dr["ReturnedVerify"]);
                ach.ReturnedPresentment = DataLayer.Field2Dec(dr["ReturnedPresentment"]);
                ach.ReturnedCredit = DataLayer.Field2Dec(dr["ReturnedCredit"]);
                ach.ReturnedMandate = DataLayer.Field2Dec(dr["ReturnedMandate"]);
                ach.Chargeback = DataLayer.Field2Dec(dr["Chargeback"]);
                ach.CompletedRepresentment = DataLayer.Field2Dec(dr["CompletedRepresentment"]);
                ach.BacsFileSubmissionFee = DataLayer.Field2Dec(dr["BacsFileSubmissionFee"]);
                //code changes done for PXP-4990 by koshlendra start
                ach.EstimatedMonthlyVolume = DataLayer.Field2Long(dr["EstimatedMonthlyVolume"]);//Code modified by Amit for PXP-6006
                ach.EstimatedMonthlyCredits = DataLayer.Field2Long(dr["EstimatedMonthlyCredits"]);//Code modified by Amit for PXP-6006
                ach.EstimatedMonthlyReturns = DataLayer.Field2Long(dr["EstimatedMonthlyReturns"]);//Code modified by Amit for PXP-6006
                ach.TinfoWrittenContractPercent = DataLayer.Field2Dec(dr["TinfoWrittenContractPercent"]);
                ach.TinfoInternetInitiatedPercent = DataLayer.Field2Dec(dr["TinfoInternetInitiatedPercent"]);
                ach.TinfoPaymentPageURL = DataLayer.Field2Str(dr["TinfoPaymentPageURL"]);                
                ach.TinfoTelephoneInitiatedPercent = DataLayer.Field2Dec(dr["TinfoTelephoneInitiatedPercent"]);
                ach.TinfoConsumerPercent = DataLayer.Field2Dec(dr["TinfoConsumerPercent"]);
                ach.TinfoBusinessPercent = DataLayer.Field2Dec(dr["TinfoBusinessPercent"]);
                //code changes done for PXP-4990 by koshlendra end


            }

            dr.Close();

            return ach;

        }


    }
}
