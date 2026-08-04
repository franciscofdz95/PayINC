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
    public class DataAgent
    {
        private static DataAgent m_Instance;

        public static DataAgent GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataAgent();

            return m_Instance;
        }

        public DataAgent()
        { }

        public DataTable GetMerchantByAgent(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantList";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRMReportsByPortfolioSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RMReportsByPortfolio_summary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRMReportsByPortfolioCancellations(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RMReportsByPortfolio_Cancellations";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRMReportsByPortfolioDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RMReportsByPortfolio_details";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRMReportsByPortfolioTickets(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RMReportsByPortfolio_Tickets";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetRMReportsByPortfolioApprovals(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RMReportsByPortfolio_Approvals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRMReportsByPortfolioTopSPs(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_RMReportsByPortfolio_TopSPs";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetAgentDealCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportAgentDealCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAgentTop5MerchantVol(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportAgentTop5MerchantVol";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetAgentBanks(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentBanks";//"sp_SelectAgentBanks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        public int UpdateAgentBank(int? recordID, bool enable, string MerchantAppTypeUID, string AgentUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentBankInformation";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@RecordID", DataLayer.Int2Field(recordID)));
            cmd.Parameters.Add(new SqlParameter("@Enable", enable));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppTypeUID", DataLayer.UID2Field(MerchantAppTypeUID)));
            //cmd.Parameters.Add(new SqlParameter("@UserUpdated", param.UserUpdated));

            int intRows = DataLayer.Field2IntSafe(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return intRows;
        }

        public DataSet GetAgentBankFiles(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentBankFiles";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        public void InsertAgentAllocation(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAgentAllocation";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public void UpdateAgentAllocation(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentAllocation";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public int InsertAgentBankFile(int? recordID, int FileID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAgentBankFile";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@RecordID", DataLayer.Int2Field(recordID)));
            cmd.Parameters.Add(new SqlParameter("@FileID", DataLayer.Int2Field(FileID)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public void DeleteAgentAllocation(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteAgentAllocation";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateAgentBankFile(int? AgentBankFileID, bool Enabled)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentBankFile";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AgentBankFileID", DataLayer.Int2Field(AgentBankFileID)));
            cmd.Parameters.Add(new SqlParameter("@Enabled", DataLayer.Bool2Field(Enabled)));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetAgentNoteCodes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentNoteCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public DataSet GetAgentsMerchantCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_MerchantCountSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetAgentsDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetAgentsKeywordDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentsKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetAgentNotesDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        //public IList<GenericListItem> GetOnlineAppAgents(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SearchOnlineAppAgents";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        //    IList<GenericListItem> list = new List<GenericListItem>();
        //    GenericListItem item = null;

        //    while (dr.Read())
        //    {
        //        item = new GenericListItem();


        //        item.ItemText = dr["Name"].ToString();
        //        item.ItemValue = dr["AgentKey"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}

        //public IList<GenericListItem> GetOnlineApp_Agent(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SearchOnlineAppAgents";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        //    IList<GenericListItem> list = new List<GenericListItem>();
        //    GenericListItem item = null;

        //    while (dr.Read())
        //    {
        //        item = new GenericListItem();


        //        item.ItemText = dr["AgentDBA"].ToString() + " (" + dr["AgentID"].ToString() + ")";
        //        item.ItemValue = dr["AgentUID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}

        public IList<GenericListItem> GetAgents_Light(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents_Light";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                string AgentID = Convert.ToString("00000" + dr["ID"].ToString());

                item.ItemText = AgentID.Substring(AgentID.Length - 5, 5) + ": " + dr["DBA"].ToString();
                item.ItemValue = dr["AgentID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public DataTable GetAgents_LightDT(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents_Light";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetAgents_LightNew(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents_Light";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                string AgentID = dr["PaddedID"].ToString();

                item.ItemText = dr["DBA"].ToString() + " (" + AgentID + ")";
                item.ItemValue = dr["AgentID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        /// <summary>
        /// Similar to GetAgents_Light() except that it uses the shorter "ID" value instead of the longer "UID" value.
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public IList<GenericListItem> GetAgents_Light2(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents_Light";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                string AgentID = Convert.ToString("00000" + dr["ID"].ToString());

                item.ItemText = AgentID.Substring(AgentID.Length - 5, 5) + ": " + dr["DBA"].ToString();
                item.ItemValue = dr["ID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public Dictionary<string, string> GetCountries()
        {
            Dictionary<string, string> Countries = new Dictionary<string, string>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetCountries";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            //  string item = null;
            while (dr.Read())
            {
                // item = dr["CountryName"].ToString();
                Countries.Add(dr["CountryCode"].ToString(), dr["CountryName"].ToString());

            }
            dr.Close();
            return Countries;
        }

        public Dictionary<string, string> GetCountryCallingCodes()
        {
            Dictionary<string, string> Countries = new Dictionary<string, string>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetCountryCallingCodes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            //  string item = null;
            while (dr.Read())
            {
                // item = dr["CountryName"].ToString();
                Countries.Add(dr["CountryCode"].ToString() + " " + dr["CountryName"].ToString() + " " + dr["CallingCode"].ToString(), dr["CallingCode"].ToString());

            }
            dr.Close();
            return Countries;
        }


        public IList<Agent> GetAgents(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<Agent> list = this.CreateAgentList(dr);
            return list;
        }

        public IList<Agent> GetParentAgents(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentParents";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<Agent> list = new List<Agent>();
            Agent agent;
            while (dr.Read())
            {
                agent = new Agent();
                agent.AgentUID = dr["AgentID"].ToString();
                agent.AgentID = DataLayer.Field2Int(dr["ID"]);
                agent.ParentUID = dr["ParentUID"].ToString();
                agent.AgentDBA = dr["DBA"].ToString();
                list.Add(agent);
            }
            dr.Close();
            return list;
        }

        public static DataTable GetSubAgents(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSubAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataTable GetRunIDs(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetRunIDs";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetSubAgents2(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSubAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["AgentIDDBA"].ToString();
                item.ItemValue = dr["AgentUIDID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<Agent> GetChildAgents(Agent parent)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentTree";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ParentUID", parent.AgentUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<Agent> list = new List<Agent>();
            Agent agent;

            while (dr.Read())
            {
                agent = new Agent();
                agent.AgentUID = dr["AgentID"].ToString();
                agent.AgentDBA = dr["DBA"].ToString();

                list.Add(agent);
            }

            dr.Close();
            parent.Agents = list;
            return list;
        }

        public DataSet GetAgentFeeReportItems(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentFeeReportItems";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetAgentContracts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAgentContracts";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        private IList<Agent> CreateAgentList(SqlDataReader dr)
        {
            IList<Agent> list = new List<Agent>();
            Agent agent;

            while (dr.Read())
            {
                agent = new Agent();
                agent.AgentFullName = dr["AgentFullName"].ToString();
                agent.ParentAgentFullName = dr["ParentAgentFullName"].ToString();
                agent.AgentUID = dr["AgentID"].ToString();
                agent.AgentID = DataLayer.Field2Int(dr["ID"]);
                agent.PrimaryContactUID = dr["PrimaryContactUID"].ToString();
                agent.ParentUID = dr["ParentUID"].ToString();
                agent.StatusUID = dr["StatusUID"].ToString();
                agent.FormsCategoryUID = dr["FormsCategoryUID"].ToString();
                agent.AgentOrder = DataLayer.Field2Int(dr["AgentOrder"]);
                agent.MasterAgentUID = dr["MasterAgentUID"].ToString();
                agent.AgentTypeUID = dr["AgentTypeUID"].ToString();
                agent.AgentDBA = dr["DBA"].ToString();
                agent.LastName = dr["LastName"].ToString();
                agent.FirstName = dr["FirstName"].ToString();
                agent.LegalName = dr["LegalName"].ToString();
                agent.DOB = DataLayer.Field2Date(dr["DOB"]);
                agent.Password = dr["Password"].ToString();
                agent.ShippingFullName = dr["ShippingFullName"].ToString();
                agent.AddressLine1 = dr["AddressLine1"].ToString();
                agent.AddressLine2 = dr["AddressLine2"].ToString();
                agent.City = dr["City"].ToString();
                agent.State = dr["State"].ToString();
                agent.Country = dr["Country"].ToString();
                agent.ZipCode = dr["ZipCode"].ToString();
                agent.Phone = dr["Phone"].ToString();
                agent.CellPhone = dr["CellPhone"].ToString();
                agent.Email = dr["Email"].ToString();
                agent.Fax = dr["Fax"].ToString();
                agent.TaxID = dr["TaxID"].ToString();
                agent.SSNNumber = dr["SSNNumber"].ToString();
                agent.BankAccountNumber = dr["BankAccountNumber"].ToString();
                agent.BankABA = dr["BankABA"].ToString();
                agent.BankIBAN = dr["BankIBAN"].ToString();
                agent.BankSwiftID = dr["BankSwiftID"].ToString();
                agent.BankTransitNumber = dr["BankTransitNumber"].ToString();
                agent.BankName = dr["BankName"].ToString();
                agent.BankWireRecepientName = dr["BankWireRecepientName"].ToString();
                //agent.ContactTitle = dr["ContactTitle"].ToString();
                //agent.ContactFirstName = dr["ContactFirstName"].ToString();
                //agent.ContactLastName = dr["ContactLastName"].ToString();
                //agent.ContactPhone = dr["ContactPhone"].ToString();
                //agent.ContactCell = dr["ContactCell"].ToString();
                //agent.ContactEmail = dr["ContactEmail"].ToString();
                agent.BillingFullName = dr["BillingFullName"].ToString();
                agent.BillingAddressLine1 = dr["BillingAddressLine1"].ToString();
                agent.BillingAddressLine2 = dr["BillingAddressLine2"].ToString();
                agent.BillingCity = dr["BillingCity"].ToString();
                agent.BillingState = dr["BillingState"].ToString();
                agent.BillingCountry = dr["BillingCountry"].ToString();
                agent.BillingZipCode = dr["BillingZipCode"].ToString();
                agent.BankAddressLine1 = dr["BankAddressLine1"].ToString();
                agent.BankAddressLine2 = dr["BankAddressLine2"].ToString();
                agent.BankCity = dr["BankCity"].ToString();
                agent.BankState = dr["BankState"].ToString();
                agent.BankCountry = dr["BankCountry"].ToString();
                agent.BankZipCode = dr["BankZipCode"].ToString();
                agent.Misc = dr["Misc"].ToString();
                agent.ResidualReportVersion = DataLayer.Field2Int(dr["ResidualReportVersion"]);
                agent.CorporateTaxID = dr["CorporateTaxID"].ToString();
                agent.MerchantMemo = dr["MerchantMemo"].ToString();
                agent.AgentMemo = dr["AgentMemo"].ToString();

                agent.EmailCorrespondent = DataLayer.Field2Bool(dr["EmailCorrespondent"]);
                agent.SuppressPaperStatement = DataLayer.Field2Bool(dr["SuppressPaperStatement"]);
                agent.ReportSuppressDetails = DataLayer.Field2Bool(dr["ReportSuppressDetails"]);
                agent.DisplayRetrievalChargeBacksOnline = DataLayer.Field2Bool(dr["DisplayRetrievalChargeBacksOnline"]);
                agent.BillingAddressAsAbove = DataLayer.Field2Bool(dr["BillingAddressAsAbove"]);
                //Fees
                agent.EffectiveDate = DataLayer.Field2Date(dr["EffectiveDate"]);
                agent.Vmc_qual_disc_cost = DataLayer.Field2Dec(dr["Vmc_qual_disc_cost"]);
                agent.Vmc_qual_item_cost = DataLayer.Field2Dec(dr["Vmc_qual_item_cost"]);
                agent.Vmc_qual_disc_retail = DataLayer.Field2Dec(dr["Vmc_qual_disc_retail"]);
                agent.Vmc_qual_item_retail = DataLayer.Field2Dec(dr["Vmc_qual_item_retail"]);
                agent.Vmc_midqual_disc_cost = DataLayer.Field2Dec(dr["Vmc_midqual_disc_cost"]);
                agent.Vmc_midqual_item_cost = DataLayer.Field2Dec(dr["Vmc_midqual_item_cost"]);
                agent.Vmc_midqual_disc_retail = DataLayer.Field2Dec(dr["Vmc_midqual_disc_retail"]);
                agent.Vmc_midqual_item_retail = DataLayer.Field2Dec(dr["Vmc_midqual_item_retail"]);
                agent.Vmc_nonqual_disc_cost = DataLayer.Field2Dec(dr["Vmc_nonqual_disc_cost"]);
                agent.Vmc_nonqual_item_cost = DataLayer.Field2Dec(dr["Vmc_nonqual_item_cost"]);
                agent.Vmc_nonqual_disc_retail = DataLayer.Field2Dec(dr["Vmc_nonqual_disc_retail"]);
                agent.Vmc_nonqual_item_retail = DataLayer.Field2Dec(dr["Vmc_nonqual_item_retail"]);

                agent.MeritusPays = DataLayer.Field2Bool(dr["MeritusPays"]);
                agent.PaymentMethod = dr["PaymentMethod"].ToString();

                agent.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                agent.UserCreated = dr["UserCreated"].ToString();
                agent.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                agent.UserUpdated = dr["UserUpdated"].ToString();

                agent.SpouseName = dr["SpouseName"].ToString();
                agent.Anniversary = DataLayer.Field2Date(dr["Anniversary"]);
                agent.Child1 = dr["Child1"].ToString();
                agent.Child2 = dr["Child2"].ToString();
                agent.Child3 = dr["Child3"].ToString();
                agent.Child1DOB = DataLayer.Field2Date(dr["Child1DOB"]);
                agent.Child2DOB = DataLayer.Field2Date(dr["Child2DOB"]);
                agent.Child3DOB = DataLayer.Field2Date(dr["Child3DOB"]);
                agent.Pets = dr["Pets"].ToString();
                agent.AlmaMater = dr["AlmaMater"].ToString();
                agent.FavoriteSportsTeam = dr["FavoriteSportsTeam"].ToString();
                agent.FavoriteDrink = dr["FavoriteDrink"].ToString();
                agent.AgentCategory = dr["AgentCategory"].ToString();
                agent.AgentCategoryUID = dr["AgentCategoryUID"].ToString();
                agent.Experience = dr["Experience"].ToString();
                agent.NumberofAgents = dr["NumberofAgents"].ToString();
                agent.NumberofDeals = dr["NumberofDeals"].ToString();
                agent.OtherProcessors = dr["OtherProcessors"].ToString();
                agent.VerticalMarkets = dr["VerticalMarkets"].ToString();


                //agent.ContactTitle2 = dr["ContactTitle2"].ToString();
                //agent.ContactFirstName2 = dr["ContactFirstName2"].ToString();
                //agent.ContactLastName2 = dr["ContactLastName2"].ToString();
                //agent.ContactPhone2 = dr["ContactPhone2"].ToString();
                //agent.ContactCell2 = dr["ContactCell2"].ToString();
                //agent.ContactEmail2 = dr["ContactEmail2"].ToString();
                agent.NotificationEmails = dr["NotificationEmails"].ToString();
                agent.EnableOnlineApp = (dr["EnableOnlineApp"].ToString().ToLower().Trim() == "true") ? true : false;
                agent.ETFWaived = DataLayer.Field2Bool(dr["ETFWaived"]);
                agent.BusinessStructureUID = dr["BusinessStructureUID"].ToString();

                agent.Password = dr["Password"].ToString();
                agent.EnableFixedCharges = (dr["EnableFixedCharges"].ToString().ToLower().Trim() == "true") ? true : false;
                agent.EnableOnlineAppReview = (dr["EnableOnlineAppReview"].ToString().ToLower().Trim() == "true") ? true : false;
                agent.TeamName = dr["PartnerTeam"].ToString();
                agent.Channel = dr["PartnerChannel"].ToString();
                agent.AgentGroupID = DataLayer.Field2Int(dr["AgentGroupID"]);
                agent.SalesForceID = CommonUtility.Util.if_i(dr["SalesForceID"], 0);
                agent.ResidualPayoutThreshold = CommonUtility.Util.if_dec(dr["ResidualPayoutThreshold"], 0);
                agent.Brand = (MerchantBrand)CommonUtility.Util.if_i(dr["AgentBrandID"], 0);
                //PXP-11869 anuj
                agent.EnableAdditionalSpecialRequests = (dr["EnableAdditionalSpecialRequests"].ToString().ToLower().Trim() == "true") ? true : false;

                int officeid;
                if (int.TryParse(dr["OfficeID"].ToString(), out officeid))
                    agent.Office = (CommonUtility.Util.Offices)officeid;

                agent.AgentFMAID = CommonUtility.Util.if_l(dr["AgentFMAID"], 0);
                agent.LanguageID = CommonUtility.Util.if_i(dr["LanguageID"], 1);
                agent.LegalEntityID = CommonUtility.Util.if_i(dr["LegalEntityID"], 0);

                agent.BankCurrency = CommonUtility.Util.if_s(dr["BankCurrency"]);

                agent.TerritoryManager = DataLayer.Field2Int(dr["TerritoryManager"]);
                agent.AgentEdgeID = CommonUtility.Util.if_s(dr["AgentEdgeID"]);
                //PXP-15731:Code Changes:Start
                agent.IsOtherUser = DataLayer.Field2Bool(dr["IsOtherUser"]);
                agent.RequestedByUser = dr["RequestedBy"].ToString();
                agent.PricingProgramID = CommonUtility.Util.if_i(dr["PricingProgramID"], -1);
                agent.OnboardingNote = dr["OnboardingNote"].ToString();
                agent.ScheduleAFeeTypeID = CommonUtility.Util.if_i(dr["ScheduleAFeeTypeID"], -1);
                //PXP-15731:Code Changes:End
                agent.OktaUserID = CommonUtility.Util.if_s(dr["OktaUserID"], string.Empty);
                agent.IsMFAEnabled = CommonUtility.Util.if_b(dr["IsMFAEnabled"], false);
                agent.UserEmail = CommonUtility.Util.if_s(dr["UserEmail"], string.Empty);
                agent.MFAGroupID = CommonUtility.Util.if_s(dr["MFAGroupID"], string.Empty);
                //DM-5250
                agent.IsDMAllocation = dr.GetValue<bool>("IsDMAllocation");
                agent.IsInternalAllocation = dr.GetValue<bool>("IsInternalAllocation");
                agent.AssociationNumber = dr.GetValue<string>("AssociationNumber");
                list.Add(agent);

            }

            dr.Close();
            return list;
        }

        public int UpdateAgentResidualReportItems(AgentFee fee)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentResidualReportItems";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AgentUID", fee.AgentUID));
            cmd.Parameters.Add(new SqlParameter("@ResidualReportItemUID", fee.UID));
            cmd.Parameters.Add(new SqlParameter("@Checked", fee.Enabled));
            cmd.Parameters.Add(new SqlParameter("@Cost", fee.Cost));
            cmd.Parameters.Add(new SqlParameter("@MerchantCost", fee.MerchantCost));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", fee.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int UpdateAgentFeeReportItems(string UID, bool Enabled, decimal Cost, decimal Retail, decimal New, decimal Refurbished)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentFeeReportItems";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", UID));
            cmd.Parameters.Add(new SqlParameter("@Cost", Cost));
            cmd.Parameters.Add(new SqlParameter("@Retail", Retail));
            cmd.Parameters.Add(new SqlParameter("@New", New));
            cmd.Parameters.Add(new SqlParameter("@Refurbished", Refurbished));
            cmd.Parameters.Add(new SqlParameter("@Enabled", Enabled));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public IList<GenericListItem> GetAgentTypes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public Agent GetAgentLight(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents_Light";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            Agent agent = null;
            if (dr.Read())
            {
                agent = new Agent();
                agent.AgentID = Convert.ToInt32(dr["ID"]);
                agent.AgentDBA = dr["DBA"].ToString();
                agent.AgentUID = dr["AgentID"].ToString();

            }

            dr.Close();

            return agent;
        }

        public Agent GetAgent(string AgentID)
        {
            if (AgentID == string.Empty)
                return null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", AgentID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<Agent> list = this.CreateAgentList(dr);

            if (list != null && list.Count > 0)
            {
                Agent agent = list[0];

                Hashtable prms = new Hashtable();
                prms.Add("@AgentID", agent.AgentID);
                agent.ContactList = DataContact.SearchContact(prms, eControlContactType.Agent);

                agent.AgentPayouts = this.GetAgentPayouts(agent.AgentUID);
                agent.AgentAlerts = this.LoadAgentAlerts(agent.AgentID, ePortals.AGENT);

                return agent;
            }

            return null;

        }

        public IList<Agent> GetAgentTree(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentTreeNew";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            IList<Agent> list = new List<Agent>();
            Agent agent;

            while (dr.Read())
            {
                agent = new Agent();
                agent.AgentUID = dr["AgentUID"].ToString();
                agent.AgentDBA = dr["dba"].ToString();
                agent.ParentUID = dr["ParentUID"].ToString();
                agent.AgentID = DataLayer.Field2Int(dr["AgentID"]);
                agent.HasChildren = DataLayer.Field2Bool(dr["HasChildren"]);
                list.Add(agent);
            }

            dr.Close();

            return list;
        }

        public IList<Agent> GetAgentTreeChildren(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentTreeNewChildren";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            IList<Agent> list = new List<Agent>();
            Agent agent;

            while (dr.Read())
            {
                agent = new Agent();
                agent.AgentUID = dr["AgentUID"].ToString();
                agent.AgentDBA = dr["dba"].ToString();
                agent.ParentUID = dr["ParentUID"].ToString();
                agent.AgentID = DataLayer.Field2Int(dr["AgentID"]);
                agent.HasChildren = DataLayer.Field2Bool(dr["HasChildren"]);
                list.Add(agent);
            }

            dr.Close();

            return list;
        }

        public Agent GetAgent_List(string AgentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", AgentID));
            cmd.Parameters.Add(new SqlParameter("@isSearch", true));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<Agent> list = this.CreateAgentList(dr);
            Agent agent = list[0];

            Hashtable prms = new Hashtable();
            prms.Add("@AgentID", agent.AgentID);
            agent.ContactList = DataContact.SearchContact(prms, eControlContactType.Agent);

            agent.AgentPayouts = this.GetAgentPayouts(agent.AgentUID);
            agent.AgentAlerts = this.LoadAgentAlerts(agent.AgentID, ePortals.AGENT);
            return agent;
        }

        public IList<AgentPayout> GetAgentPayouts(string AgentID)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentPayouts";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentUID", AgentID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<AgentPayout> list = new List<AgentPayout>();
            AgentPayout payout = null;

            while (dr.Read())
            {
                payout = new AgentPayout();
                payout.UID = dr["UID"].ToString();
                payout.AgentUID = dr["AgentUID"].ToString();
                payout.PayoutAgentUID = dr["PayoutAgentUID"].ToString();
                payout.ID = DataLayer.Field2Int(dr["ID"]);
                payout.Level = DataLayer.Field2Int(dr["Level"]);
                payout.Rate = DataLayer.Field2Dec(dr["Rate"]);
                payout.Dba = dr["Dba"].ToString();
                payout.Payout = DataLayer.Field2Bool(dr["Payout"]);
                payout.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                payout.UserCreated = dr["UserCreated"].ToString();
                payout.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                payout.UserUpdated = dr["UserUpdated"].ToString();

                list.Add(payout);
            }

            dr.Close();

            return list;
        }

        public int UpdateAgentPayout(AgentPayout payout)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentPayout";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", payout.UID));
            cmd.Parameters.Add(new SqlParameter("@Rate", payout.Rate));
            cmd.Parameters.Add(new SqlParameter("@Payout", payout.Payout));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", payout.UserUpdated));


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        //DM-1240:Start
        public int UpdateAgentContract(AgentPayout payout)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentContract";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ZID", payout.ZID));
            cmd.Parameters.Add(new SqlParameter("@AgentID", payout.AgentID));
            cmd.Parameters.Add(new SqlParameter("@DBAID", payout.DbaID));
            cmd.Parameters.Add(new SqlParameter("@UID", payout.UID));
            cmd.Parameters.Add(new SqlParameter("@Rate", payout.Rate));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", payout.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }
        //DM-1240:End 

        public DataSet GetResidualReportItemsDS(string AgentID)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentResidualReportItems";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentUID", AgentID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        }

        public IList<GenericListItem> GetResidualReportItems(string AgentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentResidualReportItems";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentUID", AgentID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Description"].ToString();
                item.ItemValue = dr["UID"].ToString();
                item.Selected = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //PXP-16267: Code Changes: Start
        public IList<GenericListItem> GetSchedueATypeListItems()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectScheduleAFeeTypes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["ScheduleAFeeTypeID"].ToString();
                item.ItemText = dr["ScheduleAFeeType"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public DataSet GetScheduleAFeesMasterItemsDS(int ScheduleAType)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectScheduleAFeesMaster";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ScheduleAFeeTypeID", ScheduleAType));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        }
        public int UpdateScheduleAFeesMasterItems(AgentFee fee, int ScheduleAFeesMasterID, string strUserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateScheduleAFeesMaster";
            cmd.CommandType = CommandType.StoredProcedure;
            //ScheduleAFeesMasterID
            cmd.Parameters.Add(new SqlParameter("@ScheduleAFeesMasterID", ScheduleAFeesMasterID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", strUserUpdated));
            cmd.Parameters.Add(new SqlParameter("@Enabled", fee.Enabled));
            cmd.Parameters.Add(new SqlParameter("@Cost", fee.Cost));
            cmd.Parameters.Add(new SqlParameter("@MerchantCost", fee.MerchantCost));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }
        //PXP-16267: Code Changes: End

        public IList<GenericListItem> GetAgentCategories()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentCategory";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["AgentCategoryUID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public void InsertAgentNotes(string AgentUID, string Notes, string UserName, string AgentNoteCodeUID)
        {
            //The agent notes are visible to Agent and not visible to merchant by default.
            InsertAgentNotes(AgentUID, Notes, UserName, AgentNoteCodeUID, true, false, null);
        }

        public void InsertAgentNotes(string AgentUID, string Notes, string UserName, string AgentNoteCodeUID, bool View_Agent, bool View_Merchant, string TicketID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAgentNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@Notes", Notes));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserName));
            cmd.Parameters.Add(new SqlParameter("@AgentNoteCodeUID", DataLayer.UID2Field(AgentNoteCodeUID)));
            cmd.Parameters.Add(new SqlParameter("@View_Agent", View_Agent));
            cmd.Parameters.Add(new SqlParameter("@View_Merchant", View_Merchant));
            if (!string.IsNullOrEmpty(TicketID) && CommonUtility.Util.if_i(TicketID, 0) > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@TicketID", DataLayer.Int2Field(TicketID)));
            }

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertAgent(Agent agent)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAgent";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@ID", agent.AgentID));
            cmd.Parameters.Add(new SqlParameter("@PrimaryContactUID", DataLayer.UID2Field(agent.PrimaryContactUID)));
            cmd.Parameters.Add(new SqlParameter("@ParentUID", DataLayer.UID2Field(agent.ParentUID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(agent.StatusUID)));
            cmd.Parameters.Add(new SqlParameter("@FormsCategoryUID", DataLayer.UID2Field(agent.FormsCategoryUID)));
            cmd.Parameters.Add(new SqlParameter("@AgentOrder", agent.AgentOrder));
            cmd.Parameters.Add(new SqlParameter("@MasterAgentUID", DataLayer.UID2Field(agent.MasterAgentUID)));
            cmd.Parameters.Add(new SqlParameter("@AgentTypeUID", DataLayer.UID2Field(agent.AgentTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@DBA", agent.AgentDBA));
            cmd.Parameters.Add(new SqlParameter("@LastName", agent.LastName));
            cmd.Parameters.Add(new SqlParameter("@FirstName", agent.FirstName));
            cmd.Parameters.Add(new SqlParameter("@LegalName", agent.LegalName));
            cmd.Parameters.Add(new SqlParameter("@DOB", DataLayer.Date2Field(agent.DOB)));
            cmd.Parameters.Add(new SqlParameter("@Password", agent.Password));
            cmd.Parameters.Add(new SqlParameter("@ShippingFullName", agent.ShippingFullName));
            cmd.Parameters.Add(new SqlParameter("@AddressLine1", agent.AddressLine1));
            cmd.Parameters.Add(new SqlParameter("@AddressLine2", agent.AddressLine2));
            cmd.Parameters.Add(new SqlParameter("@City", agent.City));
            cmd.Parameters.Add(new SqlParameter("@State", agent.State));
            cmd.Parameters.Add(new SqlParameter("@Country", agent.Country));
            cmd.Parameters.Add(new SqlParameter("@ZipCode", agent.ZipCode));
            cmd.Parameters.Add(new SqlParameter("@Phone", agent.Phone));
            cmd.Parameters.Add(new SqlParameter("@CellPhone", agent.CellPhone));
            cmd.Parameters.Add(new SqlParameter("@Fax", agent.Fax));
            cmd.Parameters.Add(new SqlParameter("@Email", agent.Email));
            cmd.Parameters.Add(new SqlParameter("@TaxID", agent.TaxID));
            cmd.Parameters.Add(new SqlParameter("@SSNNumber", agent.SSNNumber));
            cmd.Parameters.Add(new SqlParameter("@BankAccountNumber", agent.BankAccountNumber));
            cmd.Parameters.Add(new SqlParameter("@BankABA", agent.BankABA));
            //cmd.Parameters.Add(new SqlParameter("@ContactTitle", agent.ContactTitle));
            //cmd.Parameters.Add(new SqlParameter("@ContactFirstName", agent.ContactFirstName));
            //cmd.Parameters.Add(new SqlParameter("@ContactLastName", agent.ContactLastName));
            //cmd.Parameters.Add(new SqlParameter("@ContactPhone", agent.ContactPhone));
            //cmd.Parameters.Add(new SqlParameter("@ContactCell", agent.ContactCell));
            //cmd.Parameters.Add(new SqlParameter("@ContactEmail", agent.ContactEmail));
            cmd.Parameters.Add(new SqlParameter("@BillingFullName", agent.BillingFullName));
            cmd.Parameters.Add(new SqlParameter("@BillingAddressLine1", agent.BillingAddressLine1));
            cmd.Parameters.Add(new SqlParameter("@BillingAddressLine2", agent.BillingAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BillingCity", agent.BillingCity));
            cmd.Parameters.Add(new SqlParameter("@BillingState", agent.BillingState));
            cmd.Parameters.Add(new SqlParameter("@BillingCountry", agent.BillingCountry));
            cmd.Parameters.Add(new SqlParameter("@BillingZipCode", agent.BillingZipCode));
            cmd.Parameters.Add(new SqlParameter("@EmailCorrespondent", agent.EmailCorrespondent));
            cmd.Parameters.Add(new SqlParameter("@SuppressPaperStatement", agent.SuppressPaperStatement));
            cmd.Parameters.Add(new SqlParameter("@DisplayRetrievalChargeBacksOnline", agent.DisplayRetrievalChargeBacksOnline));
            cmd.Parameters.Add(new SqlParameter("@BillingAddressAsAbove", agent.BillingAddressAsAbove));
            cmd.Parameters.Add(new SqlParameter("@Misc", agent.Misc));
            cmd.Parameters.Add(new SqlParameter("@ResidualReportVersion", agent.ResidualReportVersion));
            cmd.Parameters.Add(new SqlParameter("@CorporateTaxID", agent.CorporateTaxID));
            cmd.Parameters.Add(new SqlParameter("@MerchantMemo", agent.MerchantMemo));
            cmd.Parameters.Add(new SqlParameter("@AgentMemo", agent.AgentMemo));
            cmd.Parameters.Add(new SqlParameter("@ReportSuppressDetails", agent.ReportSuppressDetails));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", agent.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@MeritusPays", agent.MeritusPays));
            cmd.Parameters.Add(new SqlParameter("@PaymentMethod", agent.PaymentMethod));

            cmd.Parameters.Add(new SqlParameter("@SpouseName", agent.SpouseName));
            cmd.Parameters.Add(new SqlParameter("@Anniversary", DataLayer.Date2Field(agent.Anniversary)));
            cmd.Parameters.Add(new SqlParameter("@Child1", agent.Child1));
            cmd.Parameters.Add(new SqlParameter("@Child2", agent.Child2));
            cmd.Parameters.Add(new SqlParameter("@Child3", agent.Child3));
            cmd.Parameters.Add(new SqlParameter("@Child1DOB", DataLayer.Date2Field(agent.Child1DOB)));
            cmd.Parameters.Add(new SqlParameter("@Child2DOB", DataLayer.Date2Field(agent.Child2DOB)));
            cmd.Parameters.Add(new SqlParameter("@Child3DOB", DataLayer.Date2Field(agent.Child3DOB)));
            cmd.Parameters.Add(new SqlParameter("@Pets", agent.Pets));
            cmd.Parameters.Add(new SqlParameter("@AlmaMater", agent.AlmaMater));
            cmd.Parameters.Add(new SqlParameter("@FavoriteSportsTeam", agent.FavoriteSportsTeam));
            cmd.Parameters.Add(new SqlParameter("@FavoriteDrink", agent.FavoriteDrink));
            cmd.Parameters.Add(new SqlParameter("@AgentCategoryUID", DataLayer.UID2Field(agent.AgentCategoryUID)));
            cmd.Parameters.Add(new SqlParameter("@Experience", agent.Experience));
            cmd.Parameters.Add(new SqlParameter("@NumberofAgents", agent.NumberofAgents));
            cmd.Parameters.Add(new SqlParameter("@NumberofDeals", agent.NumberofDeals));
            cmd.Parameters.Add(new SqlParameter("@OtherProcessors", agent.OtherProcessors));
            cmd.Parameters.Add(new SqlParameter("@VerticalMarkets", agent.VerticalMarkets));
            //cmd.Parameters.Add(new SqlParameter("@ContactTitle2", agent.ContactTitle2));
            //cmd.Parameters.Add(new SqlParameter("@ContactFirstName2", agent.ContactFirstName2));
            //cmd.Parameters.Add(new SqlParameter("@ContactLastName2", agent.ContactLastName2));
            //cmd.Parameters.Add(new SqlParameter("@ContactPhone2", agent.ContactPhone2));
            //cmd.Parameters.Add(new SqlParameter("@ContactCell2", agent.ContactCell2));
            //cmd.Parameters.Add(new SqlParameter("@ContactEmail2", agent.ContactEmail2));
            cmd.Parameters.Add(new SqlParameter("@NotificationEmails", agent.NotificationEmails));
            cmd.Parameters.Add(new SqlParameter("@ETFWaived", DataLayer.Bool2Field(agent.ETFWaived)));
            cmd.Parameters.Add(new SqlParameter("@BusinessStructureUID", DataLayer.UID2Field(agent.BusinessStructureUID)));
            cmd.Parameters.Add(new SqlParameter("@EnableFixedCharges", agent.EnableFixedCharges));
            cmd.Parameters.Add(new SqlParameter("@EnableOnlineApp", agent.EnableOnlineApp));
            cmd.Parameters.Add(new SqlParameter("@EnableOnlineAppReview", agent.EnableOnlineAppReview));
            cmd.Parameters.Add(new SqlParameter("@AgentGroupID", DataLayer.Int2Field(agent.AgentGroupID)));
            cmd.Parameters.Add(new SqlParameter("@ResidualPayoutThreshold", DataLayer.Decimal2Field(agent.ResidualPayoutThreshold)));
            cmd.Parameters.Add(new SqlParameter("@OfficeID", (int)agent.Office));
            cmd.Parameters.Add(new SqlParameter("@AgentFMAID", agent.AgentFMAID));
            cmd.Parameters.Add(new SqlParameter("@AgentBrandID", agent.Brand.GetHashCode()));
            cmd.Parameters.AddWithValue("@LegalEntityID", agent.LegalEntityID);
            //PXP-16695:Code Changes:Start
            cmd.Parameters.Add(new SqlParameter("@ScheduleAFeeTypeID", agent.ScheduleAFeeTypeID));
            //PXP-16695:Code Changes:End
            //PXP-11869 anuj
            cmd.Parameters.Add(new SqlParameter("@EnableAdditionalSpecialRequests", agent.EnableAdditionalSpecialRequests));
            //DM-5250
            cmd.Parameters.Add(new SqlParameter("@IsDMAllocation", agent.IsDMAllocation));
            cmd.Parameters.Add(new SqlParameter("@IsInternalAllocation", agent.IsInternalAllocation));

            if (string.IsNullOrEmpty(agent.AgentEdgeID))
            {
                cmd.Parameters.Add(new SqlParameter("@AgentEdgeID", DBNull.Value));
            }
            else
            {
                cmd.Parameters.Add(new SqlParameter("@AgentEdgeID", agent.AgentEdgeID));
            }

            if (agent.TerritoryManager > -1)
            {
                cmd.Parameters.Add(new SqlParameter("@TerritoryManager", (int)agent.TerritoryManager));
            }

            cmd.Parameters.Add(new SqlParameter("@AssociationNumber", agent.AssociationNumber));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
                agent.AgentUID = cmd.Parameters["@UID"].Value.ToString();
            else
                agent.AgentUID = "-1";
        }

        public int UpdateAgent(Agent agent)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgent";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(agent.AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@ID", agent.AgentID));
            cmd.Parameters.Add(new SqlParameter("@PrimaryContactUID", DataLayer.UID2Field(agent.PrimaryContactUID)));
            cmd.Parameters.Add(new SqlParameter("@ParentUID", DataLayer.UID2Field(agent.ParentUID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(agent.StatusUID)));
            cmd.Parameters.Add(new SqlParameter("@FormsCategoryUID", DataLayer.UID2Field(agent.FormsCategoryUID)));
            cmd.Parameters.Add(new SqlParameter("@AgentOrder", agent.AgentOrder));
            cmd.Parameters.Add(new SqlParameter("@MasterAgentUID", DataLayer.UID2Field(agent.MasterAgentUID)));
            cmd.Parameters.Add(new SqlParameter("@AgentTypeUID", DataLayer.UID2Field(agent.AgentTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@DBA", agent.AgentDBA));
            cmd.Parameters.Add(new SqlParameter("@LastName", agent.LastName));
            cmd.Parameters.Add(new SqlParameter("@FirstName", agent.FirstName));
            cmd.Parameters.Add(new SqlParameter("@LegalName", agent.LegalName));
            cmd.Parameters.Add(new SqlParameter("@DOB", DataLayer.Date2Field(agent.DOB)));
            cmd.Parameters.Add(new SqlParameter("@Password", agent.Password));
            cmd.Parameters.Add(new SqlParameter("@ShippingFullName", agent.ShippingFullName));
            cmd.Parameters.Add(new SqlParameter("@AddressLine1", agent.AddressLine1));
            cmd.Parameters.Add(new SqlParameter("@AddressLine2", agent.AddressLine2));
            cmd.Parameters.Add(new SqlParameter("@City", agent.City));
            cmd.Parameters.Add(new SqlParameter("@Country", agent.Country));
            cmd.Parameters.Add(new SqlParameter("@State", agent.State));
            cmd.Parameters.Add(new SqlParameter("@ZipCode", agent.ZipCode));
            cmd.Parameters.Add(new SqlParameter("@Phone", agent.Phone));
            cmd.Parameters.Add(new SqlParameter("@CellPhone", agent.CellPhone));
            cmd.Parameters.Add(new SqlParameter("@Fax", agent.Fax));
            cmd.Parameters.Add(new SqlParameter("@Email", agent.Email));
            cmd.Parameters.Add(new SqlParameter("@TaxID", agent.TaxID));
            cmd.Parameters.Add(new SqlParameter("@SSNNumber", agent.SSNNumber));
            cmd.Parameters.Add(new SqlParameter("@BankAccountNumber", agent.BankAccountNumber));
            cmd.Parameters.Add(new SqlParameter("@BankABA", agent.BankABA));
            cmd.Parameters.Add(new SqlParameter("@BankIBAN", agent.BankIBAN));
            cmd.Parameters.Add(new SqlParameter("@BankSwiftID", agent.BankSwiftID));
            cmd.Parameters.Add(new SqlParameter("@BankTransitNumber", agent.BankTransitNumber));
            cmd.Parameters.Add(new SqlParameter("@BankName", agent.BankName));
            cmd.Parameters.Add(new SqlParameter("@BankWireRecepientName", agent.BankWireRecepientName));
            //cmd.Parameters.Add(new SqlParameter("@ContactTitle", agent.ContactTitle));
            //cmd.Parameters.Add(new SqlParameter("@ContactFirstName", agent.ContactFirstName));
            //cmd.Parameters.Add(new SqlParameter("@ContactLastName", agent.ContactLastName));
            //cmd.Parameters.Add(new SqlParameter("@ContactPhone", agent.ContactPhone));
            //cmd.Parameters.Add(new SqlParameter("@ContactCell", agent.ContactCell));
            //cmd.Parameters.Add(new SqlParameter("@ContactEmail", agent.ContactEmail));
            cmd.Parameters.Add(new SqlParameter("@BillingFullName", agent.BillingFullName));
            cmd.Parameters.Add(new SqlParameter("@BillingAddressLine1", agent.BillingAddressLine1));
            cmd.Parameters.Add(new SqlParameter("@BillingAddressLine2", agent.BillingAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BillingCity", agent.BillingCity));
            cmd.Parameters.Add(new SqlParameter("@BillingState", agent.BillingState));
            cmd.Parameters.Add(new SqlParameter("@BillingCountry", agent.BillingCountry));
            cmd.Parameters.Add(new SqlParameter("@BillingZipCode", agent.BillingZipCode));
            cmd.Parameters.Add(new SqlParameter("@EmailCorrespondent", agent.EmailCorrespondent));
            cmd.Parameters.Add(new SqlParameter("@SuppressPaperStatement", agent.SuppressPaperStatement));
            cmd.Parameters.Add(new SqlParameter("@DisplayRetrievalChargeBacksOnline", agent.DisplayRetrievalChargeBacksOnline));
            cmd.Parameters.Add(new SqlParameter("@BillingAddressAsAbove", agent.BillingAddressAsAbove));
            cmd.Parameters.Add(new SqlParameter("@Misc", agent.Misc));
            cmd.Parameters.Add(new SqlParameter("@ResidualReportVersion", agent.ResidualReportVersion));
            cmd.Parameters.Add(new SqlParameter("@CorporateTaxID", agent.CorporateTaxID));
            cmd.Parameters.Add(new SqlParameter("@MerchantMemo", agent.MerchantMemo));
            cmd.Parameters.Add(new SqlParameter("@AgentMemo", agent.AgentMemo));
            cmd.Parameters.Add(new SqlParameter("@ReportSuppressDetails", agent.ReportSuppressDetails));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", agent.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@MeritusPays", agent.MeritusPays));
            cmd.Parameters.Add(new SqlParameter("@PaymentMethod", agent.PaymentMethod));

            cmd.Parameters.Add(new SqlParameter("@SpouseName", agent.SpouseName));
            cmd.Parameters.Add(new SqlParameter("@Anniversary", DataLayer.Date2Field(agent.Anniversary)));
            cmd.Parameters.Add(new SqlParameter("@Child1", agent.Child1));
            cmd.Parameters.Add(new SqlParameter("@Child2", agent.Child2));
            cmd.Parameters.Add(new SqlParameter("@Child3", agent.Child3));
            cmd.Parameters.Add(new SqlParameter("@Child1DOB", DataLayer.Date2Field(agent.Child1DOB)));
            cmd.Parameters.Add(new SqlParameter("@Child2DOB", DataLayer.Date2Field(agent.Child2DOB)));
            cmd.Parameters.Add(new SqlParameter("@Child3DOB", DataLayer.Date2Field(agent.Child3DOB)));
            cmd.Parameters.Add(new SqlParameter("@Pets", agent.Pets));
            cmd.Parameters.Add(new SqlParameter("@AlmaMater", agent.AlmaMater));
            cmd.Parameters.Add(new SqlParameter("@FavoriteSportsTeam", agent.FavoriteSportsTeam));
            cmd.Parameters.Add(new SqlParameter("@FavoriteDrink", agent.FavoriteDrink));
            cmd.Parameters.Add(new SqlParameter("@AgentCategoryUID", DataLayer.UID2Field(agent.AgentCategoryUID)));
            cmd.Parameters.Add(new SqlParameter("@Experience", agent.Experience));
            cmd.Parameters.Add(new SqlParameter("@NumberofAgents", agent.NumberofAgents));
            cmd.Parameters.Add(new SqlParameter("@NumberofDeals", agent.NumberofDeals));
            cmd.Parameters.Add(new SqlParameter("@OtherProcessors", agent.OtherProcessors));
            cmd.Parameters.Add(new SqlParameter("@VerticalMarkets", agent.VerticalMarkets));
            //cmd.Parameters.Add(new SqlParameter("@ContactTitle2", agent.ContactTitle2));
            //cmd.Parameters.Add(new SqlParameter("@ContactFirstName2", agent.ContactFirstName2));
            //cmd.Parameters.Add(new SqlParameter("@ContactLastName2", agent.ContactLastName2));
            //cmd.Parameters.Add(new SqlParameter("@ContactPhone2", agent.ContactPhone2));
            //cmd.Parameters.Add(new SqlParameter("@ContactCell2", agent.ContactCell2));
            //cmd.Parameters.Add(new SqlParameter("@ContactEmail2", agent.ContactEmail2));
            cmd.Parameters.Add(new SqlParameter("@NotificationEmails", agent.NotificationEmails));
            cmd.Parameters.Add(new SqlParameter("@EnableOnlineApp", agent.EnableOnlineApp));
            cmd.Parameters.Add(new SqlParameter("@ETFWaived", DataLayer.Bool2Field(agent.ETFWaived)));
            cmd.Parameters.Add(new SqlParameter("@BusinessStructureUID", DataLayer.UID2Field(agent.BusinessStructureUID)));
            cmd.Parameters.Add(new SqlParameter("@EnableFixedCharges", agent.EnableFixedCharges));
            cmd.Parameters.Add(new SqlParameter("@EnableOnlineAppReview", agent.EnableOnlineAppReview));
            cmd.Parameters.Add(new SqlParameter("@AgentGroupID", DataLayer.Int2Field(agent.AgentGroupID)));
            cmd.Parameters.Add(new SqlParameter("@ResidualPayoutThreshold", DataLayer.Decimal2Field(agent.ResidualPayoutThreshold)));
            cmd.Parameters.Add(new SqlParameter("@BankAddressLine1", agent.BankAddressLine1));
            cmd.Parameters.Add(new SqlParameter("@BankAddressLine2", agent.BankAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BankCity", agent.BankCity));
            cmd.Parameters.Add(new SqlParameter("@BankState", agent.BankState));
            cmd.Parameters.Add(new SqlParameter("@BankCountry", agent.BankCountry));
            cmd.Parameters.Add(new SqlParameter("@BankZipCode", agent.BankZipCode));
            cmd.Parameters.Add(new SqlParameter("@OfficeID", (int)agent.Office));
            cmd.Parameters.Add(new SqlParameter("@AgentFMAID", agent.AgentFMAID));
            cmd.Parameters.Add(new SqlParameter("@BankCurrency", agent.BankCurrency));
            //PXP-11869 anuj
            cmd.Parameters.Add(new SqlParameter("@EnableAdditionalSpecialRequests", agent.EnableAdditionalSpecialRequests));
            //DM-5250
            cmd.Parameters.Add(new SqlParameter("@IsDMAllocation", agent.IsDMAllocation));
            cmd.Parameters.Add(new SqlParameter("@IsInternalAllocation", agent.IsInternalAllocation));

            if (string.IsNullOrEmpty(agent.AgentEdgeID))
            {
                cmd.Parameters.Add(new SqlParameter("@AgentEdgeID", DBNull.Value));
            }
            else
            {
                cmd.Parameters.Add(new SqlParameter("@AgentEdgeID", agent.AgentEdgeID));
            }


            if (agent.TerritoryManager > -1)
            {
                cmd.Parameters.Add(new SqlParameter("@TerritoryManager", (int)agent.TerritoryManager));
            }

            if (agent.LegalEntityID > 0)
                cmd.Parameters.Add(new SqlParameter("@LegalEntityID", agent.LegalEntityID));

            //PXP-15731:Code Changes:Start
            cmd.Parameters.Add(new SqlParameter("@IsOtherUser", agent.IsOtherUser));
            cmd.Parameters.Add(new SqlParameter("@RequestedBy", agent.RequestedByUser));
            cmd.Parameters.Add(new SqlParameter("@PricingProgramID", agent.PricingProgramID));
            cmd.Parameters.Add(new SqlParameter("@OnboardingNote", agent.OnboardingNote));
            //PXP-15731:Code Changes:End
            cmd.Parameters.Add(new SqlParameter("@ScheduleAFeeTypeID", agent.ScheduleAFeeTypeID)); //PXP-16695
            cmd.Parameters.Add(new SqlParameter("@AssociationNumber", agent.AssociationNumber));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int DeleteAgent(string AgentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteAgent";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", AgentID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public static DataTable GetAgentTopMerchants(string AgentID, int MerchantCount)
        {
            string sql = "select top " + MerchantCount + " * from MerchantApps where AgentUID = '" + AgentID + "'";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetPricingProgram()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPricingProgram";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAllAgentsQueue(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CallReports_CallSummaryForAllQueues";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetExecutiveSummaryReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CallReports_SearchExecutiveSummaryReport";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAllQueues(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CallReports_SearchAllQueues";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAllDepts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CallReports_SearchAllDepts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetSummaryByQueues(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CallReports_SearchCallSummaryByQueue";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetReportSalesOfficeSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportSalesOfficeSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public string GetReportSalesOfficeSummaryCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportSalesOfficeSummary_Count";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string res = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
            return CommonUtility.Util.if_s(res, "0");
        }

        public int UpdateMerchantETFAssessed(string AgentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantETFAssessed";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(AgentID)));
            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetAgentStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAgentsStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public const int ERRORNUM_EXISTING_PROFILENAME = -2;

        public List<MerchantAppType> SelectAgentBanksList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentBanks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            List<MerchantAppType> list = new List<MerchantAppType>();
            MerchantAppType obj = null;

            while (dr.Read())
            {
                obj = new MerchantAppType();
                obj.UID = dr["UID"].ToString().Trim();
                obj.Name = dr["Name"].ToString().Trim();
                obj.Description = dr["Description"].ToString().Trim();
                obj.BankID = Convert.ToInt32(dr["BankID"]);
                obj.AppFileName = dr["AppFileName"].ToString().Trim();
                obj.EnableOnlineApp = Convert.ToBoolean(dr["EnableOnlineApp"]);
                obj.ReserveFileName = dr["ReserveFileName"].ToString().Trim();
                obj.ProgramGuide = dr["ProgramGuide"].ToString().Trim();
                list.Add(obj);
            }

            dr.Close();
            return list;
        }

        #region Agent and Merchant Alerts

        /// <summary>
        /// for backward compatability. really shouldn't be used.
        /// </summary>
        /// <param name="AgentID"></param>
        /// <returns></returns>
        public IDictionary<int, AgentAlerts> LoadAgentAlerts(int AgentID)
        {
            return this.LoadAgentAlerts(AgentID, ePortals.AGENT);
        }

        public IDictionary<int, AgentAlerts> LoadAgentAlerts(int AgentID, ePortals eP)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@AgentID", AgentID);
            prms.Add("@PortalID", (int)eP);

            DataSet ds = this.GetAgentAlerts(prms);
            DataRow dr = null;
            IDictionary<int, AgentAlerts> agentAlert = new Dictionary<int, AgentAlerts>();
            AgentAlerts agtAlert = null;

            int alertId;

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                agtAlert = new AgentAlerts();

                dr = ds.Tables[1].Rows[i];

                if (int.TryParse(dr["AlertID"].ToString(), out alertId))
                {
                    agtAlert.AlertID = alertId;
                    agtAlert.Name = dr["Name"].ToString();
                    agtAlert.Description = dr["Description"].ToString();
                    agtAlert.Position = Convert.ToInt32(dr["Position"]);
                    agtAlert.CategoryID = Convert.ToInt32(dr["CategoryID"]);
                    agtAlert.Checked = CommonUtility.Util.if_b(dr["Checked"], false);
                    agtAlert.EmailTo = dr["EmailTo"].ToString();
                    agentAlert.Add(alertId, agtAlert);
                }
            }

            return agentAlert;
        }

        public DataSet GetAgentAlerts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentAlerts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public int UpdateAgentContactAlert(int alertId, int agentId, int contactEmailId, bool enabled)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentContactAlert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AlertID", alertId));
            cmd.Parameters.Add(new SqlParameter("@AgentID", agentId));
            cmd.Parameters.Add(new SqlParameter("@ContactEmailID", contactEmailId));
            cmd.Parameters.Add(new SqlParameter("@Enabled", enabled));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public int DeleteAgentContactAlert(int alertId, int agentId, int contactEmailId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteAgentContactAlert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AlertID", alertId));
            cmd.Parameters.Add(new SqlParameter("@AgentID", agentId));
            cmd.Parameters.Add(new SqlParameter("@ContactEmailID", contactEmailId));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public IDictionary<int, MerchantAlerts> LoadMerchantAlerts(string MerchantID, ePortals eP)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@PortalID", (int)eP);

            DataSet ds = this.GetMerchantAlerts(prms);
            DataRow dr = null;
            IDictionary<int, MerchantAlerts> merchantAlert = new Dictionary<int, MerchantAlerts>();
            MerchantAlerts merAlert = null;

            int alertId;

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                dr = ds.Tables[1].Rows[i];

                if (int.TryParse(dr["AlertID"].ToString(), out alertId))
                {
                    merAlert = new MerchantAlerts();
                    merAlert.AlertID = alertId;
                    merAlert.Name = dr["Name"].ToString();
                    merAlert.Description = dr["Description"].ToString();
                    merAlert.Position = Convert.ToInt32(dr["Position"]);
                    merAlert.CategoryID = Convert.ToInt32(dr["CategoryID"]);
                    merAlert.Checked = CommonUtility.Util.if_b(dr["Checked"], false);
                    merAlert.EmailTo = dr["EmailTo"].ToString();

                    merchantAlert.Add(alertId, merAlert);
                }
            }

            return merchantAlert;
        }

        public DataSet GetMerchantAlerts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAlerts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public List<GenericListItem> GetPartnerChannels(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentGroup";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            List<GenericListItem> list = new List<GenericListItem>();
            GenericListItem obj = new GenericListItem();


            using (SqlDataReader Reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (Reader.Read())
                {
                    obj = new GenericListItem();
                    obj.ItemText = Reader["Name"].ToString().Trim();
                    obj.ItemValue = Reader["AgentGroupID"].ToString().Trim();

                    list.Add(obj);
                }

                Reader.Close();
            }

            return list;
        }

        #endregion



        public int UpdateAgentContactAlerts(int alertId, int agentId, string updateIds, bool enabled)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentContactAlerts";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AlertID", alertId));
            cmd.Parameters.Add(new SqlParameter("@AgentID", agentId));
            cmd.Parameters.Add(new SqlParameter("@ContactEmailIDs", updateIds));
            cmd.Parameters.Add(new SqlParameter("@Enabled", enabled));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }


        public bool FMAIDExists(int partnerid, long fmaId)
        {
            bool exist = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckExistingFMAAgent";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PartnerID", partnerid);
            cmd.Parameters.AddWithValue("@FMAID", fmaId);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    exist = DataLayer.Field2Bool(rdr["FMAExists"]);
                }

                rdr.Close();
            }

            return exist;
        }

        public List<MerchantAppType> SelectAgentBanks(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentBanks_Resources";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            List<MerchantAppType> list = new List<MerchantAppType>();
            MerchantAppType obj = null;

            while (dr.Read())
            {
                obj = new MerchantAppType();
                obj.UID = dr["UID"].ToString().Trim();
                obj.Name = dr["Name"].ToString().Trim();
                obj.Description = dr["Description"].ToString().Trim();
                obj.BankID = Convert.ToInt32(dr["BankID"]);
                obj.AppFileName = dr["AppFileName"].ToString().Trim();
                obj.EnableOnlineApp = Convert.ToBoolean(dr["EnableOnlineApp"]);
                obj.ReserveFileName = dr["ReserveFileName"].ToString().Trim();
                obj.ProgramGuide = dr["ProgramGuide"].ToString().Trim();
                list.Add(obj);
            }

            dr.Close();
            return list;
        }

        public UWFulfillment GetAgentFulfillmentDefault(int agentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetAgentFulfillmentDefault";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentID", agentID));

            UWFulfillment uwFulfillment = null;
            using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (reader.Read())
                {
                    uwFulfillment = new UWFulfillment();
                    //uwFulfillment.MerchantFulfillmentID = DataLayer.Field2Int(reader["AgentFulfillmentDefaultID"]);
                    //uwFulfillment.ZID = DataLayer.Field2Int(reader["AgentID"]);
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


        public IList<GenericListItem> GetAgentSourceCodes_List()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetAgentSourceCodes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["SourceID"].ToString();
                item.ItemText = dr["SourceCode"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public AgentAllocation GetSelectedAgentAllocation(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_SearchAgentAlloction";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            AgentAllocation item = null;
            if (dr.HasRows)
            {
                dr.Read();
                item = new AgentAllocation();
                item.AgentID = Convert.ToInt32(dr["AgentID"]);
                item.AgentDBADisplayName = dr["AgentDBADisplayName"].ToString();
                item.RepType = dr["RepType"].ToString();
                item.Allocation = Convert.ToInt32(dr["Allocation"]);
                if (!dr["DateCreated"].ToString().Equals(string.Empty))
                    item.DateCreated = Convert.ToDateTime(dr["DateCreated"]);
                item.UserCreated = dr["UserCreated"].ToString();
                if (!dr["DateUpdated"].ToString().Equals(string.Empty))
                    item.DateUpdated = Convert.ToDateTime(dr["DateUpdated"]);
                item.UserUpdated = dr["UserUpdated"].ToString();
                if ((!dr["AllocationBBVA"].ToString().Equals(string.Empty)))
                    item.AllocationBBVA = Convert.ToInt32(dr["AllocationBBVA"]);
                if ((!dr["AllocWFCont"].ToString().Equals(string.Empty)))
                    item.AllocWFCont = Convert.ToInt32(dr["AllocWFCont"]);
                if ((!dr["AllocWFSS"].ToString().Equals(string.Empty)))
                    item.AllocWFSS = Convert.ToInt32(dr["AllocWFSS"]);
                if ((!dr["AllocBBVACont"].ToString().Equals(string.Empty)))
                    item.AllocBBVACont = Convert.ToInt32(dr["AllocBBVACont"]);
                if ((!dr["AllocBBVASS"].ToString().Equals(string.Empty)))
                    item.AllocBBVASS = Convert.ToInt32(dr["AllocBBVASS"]);
                item.SourceName = dr["SourceName"].ToString();
                if ((!dr["ReservePercentage"].ToString().Equals(string.Empty)))
                    item.ReservePercentage = Convert.ToDecimal(dr["ReservePercentage"]);
                //DM-320
                if ((!dr["IsEnabled"].ToString().Equals(string.Empty)))
                    item.IsEnabled = Convert.ToInt32((dr["IsEnabled"].ToString()));
                if ((!dr["CFGAllocations"].ToString().Equals(string.Empty)))
                    item.CFGAllocations = Convert.ToInt32(dr["CFGAllocations"]);
                //raul: DM-6094
                if ((!dr["StatusId"].ToString().Equals(string.Empty)))
                    item.StatusId = Convert.ToInt32((dr["StatusId"].ToString()));
            }

            dr.Close();

            return item;



        }
        public string CheckAgentAllocationExists(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckAgentAllocationExists";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
        }
    }
}
