using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Collections;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects.Zeus;

namespace PaymentXP.DataObjects
{
    public class DataUnderwritng
    {
        private static DataUnderwritng m_Instance;

        public static DataUnderwritng GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataUnderwritng();

            return m_Instance;
        }

        public DataUnderwritng()
        { }


        public DataTable GetPaymentSchedule()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPaymentSchedule";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public DataTable GetPaymentFrequency()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPaymentFrequency";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public DataSet GetUWCheckList(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantChecklist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetUWRiskEvaluation(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWRiskEvaluation";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public UWFulfillment GetUWFulfillment(string MerchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUWFulfillment";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ZID", MerchantID));
            
            UWFulfillment uwFulfillment = new UWFulfillment();
            using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (reader.Read())
                {
                    uwFulfillment.MerchantFulfillmentID = DataLayer.Field2Int(reader["MerchantFulfillmentID"]);
                    uwFulfillment.ZID = DataLayer.Field2Int(reader["ZID"]);
                    uwFulfillment.Period1Volume = DataLayer.Field2Dec(reader["Period1Volume"]);
                    uwFulfillment.Period2Volume = DataLayer.Field2Dec(reader["Period2Volume"]);
                    uwFulfillment.Period3Volume = DataLayer.Field2Dec(reader["Period3Volume"]);
                    uwFulfillment.Period1NDXDays = DataLayer.Field2Int(reader["Period1NDXDays"]);
                    uwFulfillment.Period2NDXDays = DataLayer.Field2Int(reader["Period2NDXDays"]);
                    uwFulfillment.Period3NDXDays = DataLayer.Field2Int(reader["Period3NDXDays"]);
                    uwFulfillment.RefundVolume = DataLayer.Field2Dec(reader["RefundVolume"]);     
                    uwFulfillment.RefundDays = DataLayer.Field2Int(reader["RefundDays"]);
                    uwFulfillment.ChargebackVolume = DataLayer.Field2Int(reader["ChargebackVolume"]);
                    uwFulfillment.ChargebackDays = DataLayer.Field2Int(reader["ChargebackDays"]);
                    uwFulfillment.RiskExposure = DataLayer.Field2Dec(reader["RiskExposure"]); 
                }
            }

            return uwFulfillment;
        }

        public DataSet GetUWFinancials(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWFinancials";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public IList<GenericListItem> GetUWAgentLevels(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWAgentLevel";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {

                item = new GenericListItem();
                item.ItemText = dr["LevelID"].ToString() + " - " + dr["Description"].ToString();
                item.ItemValue = dr["LevelID"].ToString();

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<UWRiskEvaluation> LoadUWRiskEvaluation(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWRiskEvaluation";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<UWRiskEvaluation> list = new List<UWRiskEvaluation>();
            UWRiskEvaluation item = null;

            while (dr.Read())
            {
                item = new UWRiskEvaluation();

                item.UID = dr["UID"].ToString();
                item.Period = dr["Period"].ToString();
                item.SalesCount = DataLayer.Field2Int(dr["SalesCount"]);
                item.SalesAmount = DataLayer.Field2Dec(dr["SalesAmount"]);
                item.CBAmount = DataLayer.Field2Dec(dr["CBAmount"]);
                item.CBCount = DataLayer.Field2Int(dr["CBCount"]);

                item.RefundAmount = DataLayer.Field2Dec(dr["RefundAmount"]);
                item.RefundCount = DataLayer.Field2Int(dr["RefundCount"]);

                item.MerchantAppUID = dr["MerchantAppUID"].ToString();
                item.Reserve = DataLayer.Field2Dec(dr["Reserve"]);
                item.RollingReserve = DataLayer.Field2Dec(dr["RollingReserve"]);

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<UWFinancials> LoadUWFinancials(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUWFinancials";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<UWFinancials> list = new List<UWFinancials>();
            UWFinancials item = null;

            while (dr.Read())
            {
                item = new UWFinancials();

                item.Period = dr["Period"].ToString();
                item.CurrentAsset = DataLayer.Field2Dec(dr["CurrentAsset"]);
                item.CurrentLiability = DataLayer.Field2Dec(dr["CurrentLiability"]);
                item.TotalAsset = DataLayer.Field2Dec(dr["TotalAsset"]);
                item.TotalLiability = DataLayer.Field2Dec(dr["TotalLiability"]);

                item.GrossSales = DataLayer.Field2Dec(dr["GrossSales"]);
                item.NetIncome = DataLayer.Field2Dec(dr["NetIncome"]);

                item.CheckingBalance = DataLayer.Field2Dec(dr["CheckingBalance"]);
                item.SavingsBalance = DataLayer.Field2Dec(dr["SavingsBalance"]);

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public Underwriting LoadMerchantUWNotes(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantUWNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            Underwriting objUW = null;

            if (dr.Read())
            {
                objUW = new Underwriting();
                objUW.UID = dr["UID"].ToString();
                objUW.MerchantAppUID = dr["MerchantAppUID"].ToString();
                objUW.AgentLevel = dr["AgentLevel"].ToString();
                objUW.BuyPassIndicator = dr["BuyPassIndicator"].ToString();
                objUW.DivertUponBoarding = dr["DivertUponBoarding"].ToString();
                objUW.HighRiskDescriptor = dr["HighRiskDescriptor"].ToString();
                objUW.NotesUW = dr["Notes"].ToString();
                objUW.UWIssues = dr["UWIssues"].ToString();
                objUW.HardCap = DataLayer.Field2Bool(dr["HardCap"]);
                //objUW.HierarchyApprovalSignOff = DataLayer.Field2Bool(dr["HierarchyApprovalSignOff"]);
                objUW.NotifyRiskDept = DataLayer.Field2Bool(dr["NotifyRiskDept"]);
                objUW.HoldPeriod = DataLayer.Field2Int(dr["HoldPeriod"]);
                objUW.ReservePeriod = DataLayer.Field2Int(dr["ReservePeriod"]);
                objUW.Reservepct = DataLayer.Field2Dec(dr["Reservepct"]);
                objUW.ApprovalRequestedOn = DataLayer.Field2Date(dr["ApprovalRequestedOn"]);
                objUW.RiskApprovalDate = DataLayer.Field2Date(dr["RiskApprovalDate"]);
                objUW.ExecutiveApprovalDate = DataLayer.Field2Date(dr["ExecutiveApprovalDate"]);
                objUW.BusinessStartDate = DataLayer.Field2Date(dr["BusinessStartDate"]);
                objUW.ApprovalRequestedBy = dr["ApprovalRequestedBy"].ToString();
                objUW.RiskApproval = dr["RiskApproval"].ToString();
                objUW.ExecutiveApproval = dr["ExecutiveApproval"].ToString();
                objUW.AchHighTicket = DataLayer.Field2Dec(dr["AchHighticket"]);
                objUW.AchAverageTicket = DataLayer.Field2Dec(dr["AchAverageTicket"]);
                objUW.AchMonthlyVolume = DataLayer.Field2Dec(dr["AchMonthlyVolume"]);
                objUW.ApprovedUser = dr["ApprovedUser"].ToString();
                objUW.UpfrontPercent = DataLayer.Field2Dec(dr["UpfrontReserve"]);
                objUW.EstimatedDeliveryDays = DataLayer.Field2Int(dr["EstimatedDeliveryDays"]);
                objUW.EstimatedReturnDays = DataLayer.Field2Int(dr["EstimatedReturnDays"]);
                objUW.CUDate = DataLayer.Field2Date(dr["CUDate"]);
                objUW.FlagsOffUponBoarding = dr["FlagsOffUponBoarding"].ToString();
                objUW.ProductTag = dr["ProductTag"].ToString();
                objUW.HighRiskRegistered = DataLayer.Field2Bool(dr["HighRiskRegistered"]);
                objUW.PhysicalSiteVisit = DataLayer.Field2Bool(dr["PhysicalSiteVisit"]);
                objUW.PhysicalVisitOn = DataLayer.Field2Date(dr["PhysicalVisitOn"]);
                objUW.UWCBMS = DataLayer.Field2Bool(dr["UWCBMS"]);
                objUW.PaymentScheduleID = DataLayer.Field2Int(dr["PaymentScheduleID"]);
                objUW.PaymentFrequencyID = DataLayer.Field2Int(dr["PaymentFrequencyID"]);
                objUW.ACHApprovedUser = dr["ACHApprovedUser"].ToString();
                objUW.ACHCUDate = DataLayer.Field2Date(dr["ACHCUDate"]);
                //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] start
                objUW.HRMonitoringFee = DataLayer.Field2Bool(dr["HRMonitoringFee"]);
                //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] end

                //Niranjan : PXP-9312
                if (DataLayer.Field2Date(dr["HighRiskRegistereddate"]) != DateTime.MinValue)
                    objUW.HighRiskRegisteredDate = DataLayer.Field2Date(dr["HighRiskRegistereddate"]).ToString("MM/dd/yyyy");
                else
                    objUW.HighRiskRegisteredDate = string.Empty;

                if (DataLayer.Field2Date(dr["VIRPHighRiskRegisteredDate"]) != DateTime.MinValue)
                    objUW.VIRPHighRiskRegisteredDate = DataLayer.Field2Date(dr["VIRPHighRiskRegisteredDate"]).ToString("MM/dd/yyyy");
                objUW.VIRPHighRiskRegistered = DataLayer.Field2Bool(dr["VIRPHighRiskRegistered"]);

                objUW.AssociationNumber = dr["AssociationNumber"].ToString();
            }

            dr.Close();
            return objUW;
        }
        
        public int UpdateMerchantUWNotes(Underwriting objUW, string merchantID = "0", string userName = null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantUWNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", objUW.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@Notes", objUW.NotesUW));
            cmd.Parameters.Add(new SqlParameter("@HardCap", DataLayer.Field2Bool(objUW.HardCap)));
            cmd.Parameters.Add(new SqlParameter("@HighRiskDescriptor", objUW.HighRiskDescriptor));
            cmd.Parameters.Add(new SqlParameter("@UWIssues", objUW.UWIssues));
            cmd.Parameters.Add(new SqlParameter("@DivertUponBoarding", objUW.DivertUponBoarding));
            cmd.Parameters.Add(new SqlParameter("@BuyPassIndicator", objUW.BuyPassIndicator));
            cmd.Parameters.Add(new SqlParameter("@NotifyRiskDept", objUW.NotifyRiskDept));
            cmd.Parameters.Add(new SqlParameter("@AgentLevel", objUW.AgentLevel));
            cmd.Parameters.Add(new SqlParameter("@RiskApproval", objUW.RiskApproval));
            cmd.Parameters.Add(new SqlParameter("@RiskApprovalDate", DataLayer.Date2Field(objUW.RiskApprovalDate)));
            cmd.Parameters.Add(new SqlParameter("@ExecutiveApproval", objUW.ExecutiveApproval));
            cmd.Parameters.Add(new SqlParameter("@ExecutiveApprovalDate", DataLayer.Date2Field(objUW.ExecutiveApprovalDate)));
            cmd.Parameters.Add(new SqlParameter("@ApprovalRequestedBy", objUW.ApprovalRequestedBy));
            cmd.Parameters.Add(new SqlParameter("@ApprovalRequestedOn", DataLayer.Date2Field(objUW.ApprovalRequestedOn)));
            cmd.Parameters.Add(new SqlParameter("@BusinessStartDate", DataLayer.Date2Field(objUW.BusinessStartDate)));
            cmd.Parameters.Add(new SqlParameter("@EstimatedDeliveryDays", DataLayer.Int2Field(objUW.EstimatedDeliveryDays)));
            cmd.Parameters.Add(new SqlParameter("@EstimatedReturnDays", DataLayer.Int2Field(objUW.EstimatedReturnDays)));
            cmd.Parameters.Add(new SqlParameter("@UpfrontReserve", DataLayer.Decimal2Field(objUW.UpfrontPercent)));
            cmd.Parameters.Add(new SqlParameter("@FlagsOffUponBoarding", objUW.FlagsOffUponBoarding));
            cmd.Parameters.Add(new SqlParameter("@ProductTag", objUW.ProductTag));
            cmd.Parameters.Add(new SqlParameter("@HighRiskRegistered", objUW.HighRiskRegistered));
            cmd.Parameters.Add(new SqlParameter("@PhysicalSiteVisit", objUW.PhysicalSiteVisit));
            cmd.Parameters.Add(new SqlParameter("@PhysicalVisitOn", DataLayer.Date2Field(objUW.PhysicalVisitOn) ));
            cmd.Parameters.Add(new SqlParameter("@UWCBMS", DataLayer.Field2Bool(objUW.UWCBMS)));
            cmd.Parameters.Add(new SqlParameter("@PaymentFrequencyID", DataLayer.Int2Field(objUW.PaymentFrequencyID)));
            cmd.Parameters.Add(new SqlParameter("@PaymentScheduleID", DataLayer.Int2Field(objUW.PaymentScheduleID)));
            //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] start
            cmd.Parameters.Add(new SqlParameter("@HRMonitoringFee", objUW.HRMonitoringFee));
            //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] end
            cmd.Parameters.Add(new SqlParameter("@VIRPHighRiskRegistered", objUW.VIRPHighRiskRegistered));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(merchantID)));
            cmd.Parameters.Add(new SqlParameter("@UserName", userName));

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception)
            {
              return 0;
            }

            return intRows;

        }

        public bool UpdateUWCheckList(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateMerchantCheckList";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                if (rows > 0)
                    return true;
                else
                    return false;
            }
            catch (SqlException)
            {
                return false;
            }
        }

        public int UpdateUWIncomeStatements(UWFinancials objFinance)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUWIncome";
            cmd.CommandType = CommandType.StoredProcedure;

            string[] monyear = objFinance.Period.Replace('\\', '/').Split('/');

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", objFinance.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@GrossSales", DataLayer.Decimal2Field(objFinance.GrossSales)));
            cmd.Parameters.Add(new SqlParameter("@NetIncome", DataLayer.Decimal2Field(objFinance.NetIncome)));
            cmd.Parameters.Add(new SqlParameter("@Month", DataLayer.Int2Field(monyear[0])));
            cmd.Parameters.Add(new SqlParameter("@Year", DataLayer.Int2Field(monyear[1])));

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }
            return intRows;
        }

        public int UpdateUWBankStatements(UWFinancials objFinance)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUWBank";
            cmd.CommandType = CommandType.StoredProcedure;

            string[] monyear = objFinance.Period.Replace('\\', '/').Split('/');

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", objFinance.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@CheckingBalance", DataLayer.Decimal2Field(objFinance.CheckingBalance)));
            cmd.Parameters.Add(new SqlParameter("@SavingsBalance", DataLayer.Decimal2Field(objFinance.SavingsBalance)));
            cmd.Parameters.Add(new SqlParameter("@Month", DataLayer.Int2Field(monyear[0])));
            cmd.Parameters.Add(new SqlParameter("@Year", DataLayer.Int2Field(monyear[1])));

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }
            return intRows;
        }

        public int UpdateUWFinanceStatements(UWFinancials objFinance)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUWFinance";
            cmd.CommandType = CommandType.StoredProcedure;

            string[] monyear = objFinance.Period.Replace('\\', '/').Split('/');

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", objFinance.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@CurrentAsset", DataLayer.Decimal2Field(objFinance.CurrentAsset)));
            cmd.Parameters.Add(new SqlParameter("@CurrentLiability", DataLayer.Decimal2Field(objFinance.CurrentLiability)));
            cmd.Parameters.Add(new SqlParameter("@Month", DataLayer.Int2Field(monyear[0])));
            cmd.Parameters.Add(new SqlParameter("@Year", DataLayer.Int2Field(monyear[1])));
            cmd.Parameters.Add(new SqlParameter("@TotalLiability", DataLayer.Decimal2Field(objFinance.TotalLiability)));
            cmd.Parameters.Add(new SqlParameter("@TotalAsset", DataLayer.Decimal2Field(objFinance.TotalAsset)));

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }
            return intRows;
        }

        public int UpdateUWRiskEvaluation(UWRiskEvaluation objRisk)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUWRiskEvaluation";
            cmd.CommandType = CommandType.StoredProcedure;

            string[] monyear = objRisk.Period.Replace('\\', '/').Split('/');

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", objRisk.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@CBAmount", DataLayer.Decimal2Field(objRisk.CBAmount)));
            cmd.Parameters.Add(new SqlParameter("@CBCount", DataLayer.Int2Field(objRisk.CBCount)));
            cmd.Parameters.Add(new SqlParameter("@Month", DataLayer.Int2Field(monyear[0])));
            cmd.Parameters.Add(new SqlParameter("@Year", DataLayer.Int2Field(monyear[1])));
            cmd.Parameters.Add(new SqlParameter("@RefundAmount", DataLayer.Decimal2Field(objRisk.RefundAmount)));
            cmd.Parameters.Add(new SqlParameter("@RefundCount", DataLayer.Int2Field(objRisk.RefundCount)));
            cmd.Parameters.Add(new SqlParameter("@RollingReserve", DataLayer.Decimal2Field(objRisk.RollingReserve)));
            cmd.Parameters.Add(new SqlParameter("@SalesAmount", DataLayer.Decimal2Field(objRisk.SalesAmount)));
            cmd.Parameters.Add(new SqlParameter("@SalesCount", DataLayer.Int2Field(objRisk.SalesCount)));

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }
            return intRows;
        }

        public string InsertUWRiskEvaluation(UWRiskEvaluation objRisk)
        {
            string RetID = string.Empty;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUWRiskEvaluation";
            cmd.CommandType = CommandType.StoredProcedure;

            string[] monyear = objRisk.Period.Replace('\\', '/').Split('/');

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", objRisk.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@CBAmount", DataLayer.Decimal2Field(objRisk.CBAmount)));
            cmd.Parameters.Add(new SqlParameter("@CBCount", DataLayer.Int2Field(objRisk.CBCount)));
            cmd.Parameters.Add(new SqlParameter("@Month", DataLayer.Int2Field(monyear[0])));
            cmd.Parameters.Add(new SqlParameter("@Year", DataLayer.Int2Field(monyear[1])));
            cmd.Parameters.Add(new SqlParameter("@RefundAmount", DataLayer.Decimal2Field(objRisk.RefundAmount)));
            cmd.Parameters.Add(new SqlParameter("@RefundCount", DataLayer.Int2Field(objRisk.RefundCount)));
            cmd.Parameters.Add(new SqlParameter("@RollingReserve", DataLayer.Decimal2Field(objRisk.RollingReserve)));
            cmd.Parameters.Add(new SqlParameter("@SalesAmount", DataLayer.Decimal2Field(objRisk.SalesAmount)));
            cmd.Parameters.Add(new SqlParameter("@SalesCount", DataLayer.Int2Field(objRisk.SalesCount)));

            RetID = Convert.ToString(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return RetID;

        }

        public DataSet GetCreditHistory(string MerchantAppUID, string OwnershipUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCreditHistory";
            cmd.CommandType = CommandType.StoredProcedure;

            if (MerchantAppUID != string.Empty)
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            if (OwnershipUID != string.Empty)
                cmd.Parameters.Add(new SqlParameter("@OwnershipUID", OwnershipUID));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }
        
        public bool UpdateCreditHistory(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCreditHistory";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                if (rows > 0)
                    return true;
                else
                    return false;
            }
            catch (SqlException)
            {
                return false;
            }
        }

        public bool InsertCreditHistory(Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertCreditHistory";
                cmd.CommandType = CommandType.StoredProcedure;

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                
                return (rows > 0);
            }
            catch (SqlException)
            {
                return false;
            }
        }

        public MerchantPremierProfile LoadMerchantPremierProfile(string MerchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantPremierProfile";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            MerchantPremierProfile objUW = null;

            if (dr.Read())
            {

                objUW = new MerchantPremierProfile();
                objUW.MerchantPremierProfileID = DataLayer.Field2Int(dr["MerchantPremierProfileID"]);
                objUW.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                objUW.ResCreditReportDate = DataLayer.Field2Date(dr["ResCreditReportDate"]);
                objUW.ResIntelliScore =DataLayer.Field2Int( dr["ResIntelliScore"]);
                objUW.ResIntelliRiskLevel = dr["ResIntelliRiskLevel"].ToString();
                objUW.ResFinancialStabilityScore = DataLayer.Field2Int(dr["ResFinancialStabilityScore"]);
                objUW.ResFinancialStabilityRiskLevel = dr["ResFinancialStabilityRiskLevel"].ToString();
                objUW.ResDBT = DataLayer.Field2Int(dr["ResDBT"]);
                objUW.ResYearsOnFile = DataLayer.Field2Int(dr["ResYearsOnFile"]);
                objUW.ResIncorporationDate = DataLayer.Field2Date(dr["ResIncorporationDate"]);
                objUW.ResCurrentStatus = DataLayer.Field2Str(dr["ResCurrentStatus"]);
                objUW.ResOFACMatch = DataLayer.Field2Bool(dr["ResOFACMatch"]);
                objUW.ResOFACDescription = DataLayer.Field2Str(dr["ResOFACDescription"]);
                objUW.ResIncorporationState = DataLayer.Field2Str(dr["ResIncorporationState"]);
            }

            dr.Close();
            return objUW;
        }


        public int UpdateMerchantPremierProfile(MerchantPremierProfile objUW)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantPremierProfile";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", objUW.MerchantID));
            //cmd.Parameters.Add(new SqlParameter("@ResCreditReportDate", DataLayer.Date2Field(objUW.ResCreditReportDate)));
            cmd.Parameters.Add(new SqlParameter("@ResIntelliScore",objUW.ResIntelliScore));
            cmd.Parameters.Add(new SqlParameter("@ResIntelliRiskLevel", objUW.ResIntelliRiskLevel));
            cmd.Parameters.Add(new SqlParameter("@ResFinancialStabilityScore",  objUW.ResFinancialStabilityScore));
            cmd.Parameters.Add(new SqlParameter("@ResFinancialStabilityRiskLevel", objUW.ResFinancialStabilityRiskLevel));
            cmd.Parameters.Add(new SqlParameter("@ResDBT",  objUW.ResDBT));
            cmd.Parameters.Add(new SqlParameter("@ResYearsOnFile", objUW.ResYearsOnFile));
            cmd.Parameters.Add(new SqlParameter("@ResIncorporationDate", DataLayer.Date2Field(objUW.ResIncorporationDate)));
            cmd.Parameters.Add(new SqlParameter("@ResCurrentStatus", objUW.ResCurrentStatus));
            cmd.Parameters.Add(new SqlParameter("@ResOFACDescription", objUW.ResOFACDescription));
            cmd.Parameters.Add(new SqlParameter("@ResOFACMatch", objUW.ResOFACMatch));
            cmd.Parameters.Add(new SqlParameter("@ResIncorporationState", objUW.ResIncorporationState));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objUW.UserCreated));

            int intRows;

            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception)
            {
                return 0;
            }

            return intRows;

        }



        public void SaveUWFulfillment(UWFulfillment objuwfulfillment,string username)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUWFulfillment";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ZID", objuwfulfillment.ZID));
            cmd.Parameters.Add(new SqlParameter("@Period1Volume", objuwfulfillment.Period1Volume));
            cmd.Parameters.Add(new SqlParameter("@Period2Volume", objuwfulfillment.Period2Volume));
            cmd.Parameters.Add(new SqlParameter("@Period3Volume", objuwfulfillment.Period3Volume));
            cmd.Parameters.Add(new SqlParameter("@Period1NDXDays", objuwfulfillment.Period1NDXDays));
            cmd.Parameters.Add(new SqlParameter("@Period2NDXDays", objuwfulfillment.Period2NDXDays));
            cmd.Parameters.Add(new SqlParameter("@Period3NDXDays", objuwfulfillment.Period3NDXDays));
            cmd.Parameters.Add(new SqlParameter("@UserName", username));
            cmd.Parameters.Add(new SqlParameter("@RefundVolume", objuwfulfillment.RefundVolume));   
            cmd.Parameters.Add(new SqlParameter("@RefundDays", objuwfulfillment.RefundDays));
            cmd.Parameters.Add(new SqlParameter("@ChargebackVolume", objuwfulfillment.ChargebackVolume));
            cmd.Parameters.Add(new SqlParameter("@ChargebackDays", objuwfulfillment.ChargebackDays));
            cmd.Parameters.Add(new SqlParameter("@RiskExposure", objuwfulfillment.RiskExposure));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetUWHeirarchyApprovalLimit()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectHeirarchyApprovalLimit";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public DataTable GetUWHeirarchyApprovalUsers(int HeirarchyApprovalLimitID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectHeirarchyApprovalUser";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HeirarchyApprovalLimitID", HeirarchyApprovalLimitID);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }
        public UFAMVData GetAMVData(string MerchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAMVLinkedAccount";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ZID", MerchantID));

            UFAMVData uwAMVData = new UFAMVData();
            using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (reader.Read())
                {
                   
                    uwAMVData.ZID = DataLayer.Field2Int(reader["ZID"]);
                    uwAMVData.NDXDay = DataLayer.Field2Int(reader["NDXDay"]);
                    uwAMVData.HighTicket = DataLayer.Field2Dec(reader["HighTicket"]);
                    uwAMVData.AvgTicket = DataLayer.Field2Dec(reader["AvgTicket"]);
                    uwAMVData.ApprovedVolume = DataLayer.Field2Dec(reader["ApprovedVolume"]);
                    uwAMVData.CPCNP = DataLayer.Field2Str(reader["CPCNP"]);
                    uwAMVData.TID = DataLayer.Field2Str(reader["TID"]);
                    uwAMVData.TotalApprovedVolume = DataLayer.Field2Dec(reader["TotalApprovedVolume"]);
                    uwAMVData.RiskType = DataLayer.Field2Str(reader["RiskType"]);
                    
                }
            }

            return uwAMVData;
        }
    }
}
