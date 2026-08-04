using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataLead
    {
        private static DataLead m_Instance;

        public static DataLead GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataLead();

            return m_Instance;
        }

        protected DataLead()
        { }

        public DataSet GetLeads(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeads";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetLeadsKeyword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadsKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<Status> GetLeadStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<Status> list = new List<Status>();
            Status status;

            while (dr.Read())
            {
                status = new Status();
                status.StatusID = dr["UID"].ToString();
                status.Name = dr["Name"].ToString();
                status.StatusTypeName = dr["StatusTypeName"].ToString();
                list.Add(status);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetTimeZones(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTimeZones";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["TimeZone"].ToString();
                item.ItemValue = dr["TimeZone"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetStates(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchStates";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["State"].ToString();
                item.ItemValue = dr["State"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<CallResult> GetLeadCallResults(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCallResults";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<CallResult> list = new List<CallResult>();
            CallResult result;

            while (dr.Read())
            {
                result = new CallResult();
                result.CallResultID = dr["UID"].ToString();
                result.Name = dr["Name"].ToString();

                list.Add(result);
            }

            dr.Close();
            return list;
        }

        public IList<FollowupStatus> GetLeadFollowupStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchFollowupStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<FollowupStatus> list = new List<FollowupStatus>();
            FollowupStatus status;

            while (dr.Read())
            {
                status = new FollowupStatus();
                status.FollowupStatusID = dr["UID"].ToString();
                status.Name = dr["Name"].ToString();

                list.Add(status);
            }

            dr.Close();
            return list;
        }

        public List<LeadSource> GetLeadSources(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadsSources";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            List<LeadSource> list = new List<LeadSource>();
            LeadSource source;

            while (dr.Read())
            {
                source = new LeadSource();
                source.LeadSourceID = dr["UID"].ToString();
                source.Name = dr["Name"].ToString();
                list.Add(source);
            }

            dr.Close();
            return list;
        }

        public Lead GetLead(int LeadID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@ID", LeadID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeads";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            Lead lead = null;

            if (dr.Read())
            {
                lead = new Lead();
                lead.LeadID = DataLayer.Field2Int(dr["ID"]);
                lead.LeadUID = dr["LeadID"].ToString();
                lead.AgentUID = dr["AgentUID"].ToString();
                lead.CallResultID = dr["CallResultUID"].ToString();
                lead.FollowupStatusID = dr["FollowupStatusUID"].ToString();
                lead.AgentFullName = dr["AgentFullName"].ToString();
                lead.UserCreated = dr["AgentFullName"].ToString();
                lead.DBAName = dr["DBAName"].ToString();
                lead.ContactName = dr["ContactName"].ToString();
                lead.ContactTitle = dr["Title"].ToString();
                lead.PhoneNumber = dr["PhoneNumber"].ToString();
                lead.FaxNumber = dr["FaxNumber"].ToString();
                lead.Email = dr["Email"].ToString();
                lead.Status = dr["Status"].ToString();
                lead.StatusID = dr["StatusUID"].ToString();
                lead.Source = dr["Source"].ToString();
                lead.SourceID = dr["SourceUID"].ToString();
                lead.BusinessType = dr["BusinessType"].ToString();
                lead.Address1 = dr["Address1"].ToString();
                lead.Address2 = dr["Address2"].ToString();
                lead.City = dr["City"].ToString();
                lead.State = dr["State"].ToString();
                lead.ZipCode = dr["ZipCode"].ToString();
                lead.Country = dr["Country"].ToString();
                lead.TimeZone = dr["TimeZone"].ToString();

                lead.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                lead.UserCreated = dr["UserCreated"].ToString();
                lead.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                lead.UserUpdated = dr["UserUpdated"].ToString();

                lead.Product = dr["Product"].ToString();
                lead.ContactLastName = dr["ContactLastName"].ToString();
                lead.CurrentProcessor = dr["CurrentProcessor"].ToString();
                lead.ChargebackRatio = DataLayer.Field2Dec(dr["ChargebackRatio"]);
                lead.ProcessingVolume = DataLayer.Field2Dec(dr["ProcessingVolume"]);
                lead.BaseRate = DataLayer.Field2Dec(dr["BaseRate"]);
                lead.ExpectedNetRevenue = DataLayer.Field2Dec(dr["ExpectedNetRevenue"]);
                lead.MonthlyProfit = DataLayer.Field2Dec(dr["MonthlyProfit"]);
                lead.InitialContact = dr["InitialContact"].ToString();
                lead.LastContact = dr["LastContact"].ToString();
                lead.NextSteps = dr["NextSteps"].ToString();
                lead.DealStage = dr["DealStage"].ToString();
                lead.OtherVendors = dr["OtherVendors"].ToString();
                lead.InitialDate = DataLayer.Field2Date(dr["InitialDate"]);
                lead.ClosedDate = DataLayer.Field2Date(dr["ClosedDate"]);
                lead.Referral = dr["Referral"].ToString();
                lead.Url = dr["Url"].ToString();
                lead.CellNumber = dr["CellNumber"].ToString();
                if (dr["SourceDescription"] != null)
                    lead.SourceDescription = dr["SourceDescription"].ToString();
                if (dr["LeadTypeUID"] != null)
                    lead.LeadTypeUID = dr["LeadTypeUID"].ToString();

                lead.FollowUpDate = DataLayer.Field2Date(dr["FollowUpDate"]);
                lead.DateAssigned = DataLayer.Field2Date(dr["DateAssigned"]);

                lead.AgentDBA = dr["AgentDBA"].ToString();
                lead.AgentID = DataLayer.Field2Int(dr["AgentID"]);

                lead.ReferenceNumber = dr["ReferenceNumber"].ToString();
                lead.CountofZIDs = DataLayer.Field2IntSafe(dr["CountofZIDs"]);
                lead.AssignedUserID = DataLayer.Field2Int(dr["AssignedUserID"]);
                lead.CountofDocs = DataLayer.Field2IntSafe(dr["CountofDocs"]);
                lead.OriginID = DataLayer.Field2IntSafe(dr["LeadOriginID"]);

                lead.Currency = CommonUtility.Util.if_s(dr["Currency"]);
                lead.SubmittedBy = CommonUtility.Util.if_s(dr["SubmittedBy"]);
                lead.ClosureCode = DataLayer.Field2IntSafe(dr["ClosureCode"]);
            }

            dr.Close();

            if (lead != null && !lead.AgentUID.ToString().Equals(string.Empty))
                lead.LeadAgent = DataAccess.DataAgentDao.GetAgent_List(lead.AgentUID);

            return lead;
        }

        public Lead GetLead(string LeadID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", LeadID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeads";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            Lead lead = null;

            if (dr.Read())
            {
                lead = new Lead();
                lead.LeadID = DataLayer.Field2Int(dr["ID"]);
                lead.LeadUID = dr["LeadID"].ToString();
                lead.AgentUID = dr["AgentUID"].ToString();
                lead.CallResultID = dr["CallResultUID"].ToString();
                lead.FollowupStatusID = dr["FollowupStatusUID"].ToString();
                lead.AgentFullName = dr["AgentFullName"].ToString();
                lead.UserCreated = dr["AgentFullName"].ToString();
                lead.DBAName = dr["DBAName"].ToString();
                lead.ContactName = dr["ContactName"].ToString();
                lead.ContactTitle = dr["Title"].ToString();
                lead.PhoneNumber = dr["OfficePhone"].ToString();
                lead.FaxNumber = dr["Fax"].ToString();
                lead.Email = dr["Email"].ToString();
                lead.Status = dr["Status"].ToString();
                lead.StatusID = dr["StatusUID"].ToString();
                lead.Source = dr["Source"].ToString();
                lead.SourceID = dr["SourceUID"].ToString();
                lead.BusinessType = dr["BusinessType"].ToString();
                lead.Address1 = dr["Address1"].ToString();
                lead.Address2 = dr["Address2"].ToString();
                lead.City = dr["City"].ToString();
                lead.State = dr["State"].ToString();
                lead.ZipCode = dr["ZipCode"].ToString();
                lead.Country = dr["Country"].ToString();
                lead.TimeZone = dr["TimeZone"].ToString();

                lead.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                lead.UserCreated = dr["UserCreated"].ToString();
                lead.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                lead.UserUpdated = dr["UserUpdated"].ToString();

                lead.Product = dr["Product"].ToString();
                lead.ContactLastName = dr["ContactLastName"].ToString();
                lead.CurrentProcessor = dr["CurrentProcessor"].ToString();
                lead.ChargebackRatio = DataLayer.Field2Dec(dr["ChargebackRatio"]);
                lead.ProcessingVolume = DataLayer.Field2Dec(dr["ProcessingVolume"]);
                lead.BaseRate = DataLayer.Field2Dec(dr["BaseRate"]);
                lead.ExpectedNetRevenue = DataLayer.Field2Dec(dr["ExpectedNetRevenue"]);
                lead.MonthlyProfit = DataLayer.Field2Dec(dr["MonthlyProfit"]);
                lead.InitialContact = dr["InitialContact"].ToString();
                lead.LastContact = dr["LastContact"].ToString();
                lead.NextSteps = dr["NextSteps"].ToString();
                lead.DealStage = dr["DealStage"].ToString();
                lead.OtherVendors = dr["OtherVendors"].ToString();
                lead.InitialDate = DataLayer.Field2Date(dr["InitialDate"]);
                lead.ClosedDate = DataLayer.Field2Date(dr["ClosedDate"]);
                lead.Referral = dr["Referral"].ToString();
                lead.Url = dr["Url"].ToString();
                lead.CellNumber = dr["CellNumber"].ToString();
                if (dr["SourceDescription"] != null)
                    lead.SourceDescription = dr["SourceDescription"].ToString();
                if (dr["LeadTypeUID"] != null)
                    lead.LeadTypeUID = dr["LeadTypeUID"].ToString();

                lead.FollowUpDate = DataLayer.Field2Date(dr["FollowUpDate"]);
                lead.DateAssigned = DataLayer.Field2Date(dr["DateAssigned"]);

                lead.AgentDBA = dr["AgentDBA"].ToString();
                lead.AgentID = DataLayer.Field2Int(dr["AgentID"]);

                lead.OtherProvidersProfit = DataLayer.Field2DecSafe(dr["OtherProvidersProfit"]);
                lead.CountofZIDs = DataLayer.Field2IntSafe(dr["CountofZIDs"]);
                lead.AssignedUserID = DataLayer.Field2Int(dr["AssignedUserID"]);
                lead.CountofDocs = DataLayer.Field2IntSafe(dr["CountofDocs"]);
                lead.OriginID = DataLayer.Field2IntSafe(dr["LeadOriginID"]);


                lead.Currency = CommonUtility.Util.if_s(dr["Currency"]);
                lead.SubmittedBy = CommonUtility.Util.if_s(dr["SubmittedBy"]);
                lead.ReferenceNumber = CommonUtility.Util.if_s(dr["ReferenceNumber"]);
                lead.ClosureCode = DataLayer.Field2IntSafe(dr["ClosureCode"]);
            }

            dr.Close();

            if (!lead.AgentUID.ToString().Equals(string.Empty))
                lead.LeadAgent = DataAccess.DataAgentDao.GetAgent_List(lead.AgentUID);

            return lead;
        }

        public void InsertLead(Lead lead)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertLead";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@ID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(lead.AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", lead.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@DateCreated", DateTime.Now));
            cmd.Parameters.Add(new SqlParameter("@DBAName", lead.DBAName));
            //cmd.Parameters.Add(new SqlParameter("@ContactName", lead.ContactName));
            //cmd.Parameters.Add(new SqlParameter("@Title", lead.ContactTitle));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumber", lead.PhoneNumber));
            cmd.Parameters.Add(new SqlParameter("@FaxNumber", lead.FaxNumber));
            //cmd.Parameters.Add(new SqlParameter("@Email", lead.Email));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(lead.StatusID)));
            cmd.Parameters.Add(new SqlParameter("@LeadsSourcesUID", DataLayer.UID2Field(lead.SourceID)));
            cmd.Parameters.Add(new SqlParameter("@BusinessType", lead.BusinessType));
            cmd.Parameters.Add(new SqlParameter("@Address1", lead.Address1));
            cmd.Parameters.Add(new SqlParameter("@Address2", lead.Address2));
            cmd.Parameters.Add(new SqlParameter("@City", lead.City));
            cmd.Parameters.Add(new SqlParameter("@State", lead.State));
            cmd.Parameters.Add(new SqlParameter("@ZipCode", lead.ZipCode));
            cmd.Parameters.Add(new SqlParameter("@Country", lead.Country));
            cmd.Parameters.Add(new SqlParameter("@Product", lead.Product));
            //cmd.Parameters.Add(new SqlParameter("@ContactLastName", lead.ContactLastName));
            cmd.Parameters.Add(new SqlParameter("@CurrentProcessor", lead.CurrentProcessor));
            cmd.Parameters.Add(new SqlParameter("@ChargebackRatio", lead.ChargebackRatio));
            cmd.Parameters.Add(new SqlParameter("@ProcessingVolume", DataLayer.Decimal2Field(lead.ProcessingVolume)));
            cmd.Parameters.Add(new SqlParameter("@BaseRate", lead.BaseRate));
            cmd.Parameters.Add(new SqlParameter("@ExpectedNetRevenue", DataLayer.Decimal2Field(lead.ExpectedNetRevenue)));
            cmd.Parameters.Add(new SqlParameter("@MonthlyProfit", DataLayer.Decimal2Field(lead.MonthlyProfit)));
            cmd.Parameters.Add(new SqlParameter("@InitialContact", lead.InitialContact));
            cmd.Parameters.Add(new SqlParameter("@LastContact", lead.LastContact));
            cmd.Parameters.Add(new SqlParameter("@NextSteps", lead.NextSteps));
            cmd.Parameters.Add(new SqlParameter("@DealStage", lead.DealStage));
            cmd.Parameters.Add(new SqlParameter("@OtherVendors", lead.OtherVendors));
            cmd.Parameters.Add(new SqlParameter("@Referral", lead.Referral));
            cmd.Parameters.Add(new SqlParameter("@Url", lead.Url));
            //cmd.Parameters.Add(new SqlParameter("@CellNumber", lead.CellNumber));
            cmd.Parameters.Add(new SqlParameter("@SourceDescription", lead.SourceDescription));
            cmd.Parameters.Add(new SqlParameter("@LeadTypeUID", DataLayer.UID2Field(lead.LeadTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@CallResultUID", DataLayer.UID2Field(lead.CallResultID)));
            cmd.Parameters.Add(new SqlParameter("@FollowupStatusUID", DataLayer.UID2Field(lead.FollowupStatusID)));
            //cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(lead.MerchantAppUID)));


            cmd.Parameters.Add(new SqlParameter("@Currency", lead.Currency));
            cmd.Parameters.Add(new SqlParameter("@SubmittedBy", lead.SubmittedBy));

            cmd.Parameters.Add(new SqlParameter("@ReferenceNumber", lead.ReferenceNumber));

            if (!lead.InitialDate.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@InitialDate", lead.InitialDate));
            else
                cmd.Parameters.Add(new SqlParameter("@InitialDate", DBNull.Value));

            if (!lead.ClosedDate.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@ClosedDate", lead.ClosedDate));
            else
                cmd.Parameters.Add(new SqlParameter("@ClosedDate", DBNull.Value));

            if (!lead.FollowUpDate.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@FollowUpDate", lead.FollowUpDate));
            else
                cmd.Parameters.Add(new SqlParameter("@FollowUpDate", DBNull.Value));

            if (!lead.DateAssigned.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@DateAssigned", lead.DateAssigned));
            else
                cmd.Parameters.Add(new SqlParameter("@DateAssigned", DBNull.Value));

            cmd.Parameters.AddWithValue("@OtherProvidersProfit", lead.OtherProvidersProfit);

            if (lead.AssignedUserID > 0)
            {
                cmd.Parameters.AddWithValue("@AssignUserID", lead.AssignedUserID);
            }

            if (lead.OriginID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@LeadOriginID", lead.OriginID));
            }

            if (lead.ClosureCode > 0)
            {
                cmd.Parameters.AddWithValue("@ClosureCode", lead.ClosureCode);
            }

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            lead.LeadUID = cmd.Parameters["@UID"].Value.ToString();
            lead.LeadID = DataLayer.Field2Int(cmd.Parameters["@ID"].Value);

        }

        public int UpdateLead(Lead lead)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLead";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", lead.LeadUID));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(lead.AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", lead.UserUpdated.ToString()));
            cmd.Parameters.Add(new SqlParameter("@DateUpdated", DateTime.Now));
            cmd.Parameters.Add(new SqlParameter("@DBAName", lead.DBAName.ToString()));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(lead.StatusID)));
            cmd.Parameters.Add(new SqlParameter("@LeadsSourcesUID", DataLayer.UID2Field(lead.SourceID)));
            cmd.Parameters.Add(new SqlParameter("@BusinessType", lead.BusinessType));
            cmd.Parameters.Add(new SqlParameter("@Address1", lead.Address1));
            cmd.Parameters.Add(new SqlParameter("@Address2", lead.Address2));
            cmd.Parameters.Add(new SqlParameter("@City", lead.City));
            cmd.Parameters.Add(new SqlParameter("@State", lead.State));
            cmd.Parameters.Add(new SqlParameter("@ZipCode", lead.ZipCode));
            cmd.Parameters.Add(new SqlParameter("@Country", lead.Country));
            cmd.Parameters.Add(new SqlParameter("@Product", lead.Product));
            cmd.Parameters.Add(new SqlParameter("@CurrentProcessor", lead.CurrentProcessor));
            cmd.Parameters.Add(new SqlParameter("@ChargebackRatio", lead.ChargebackRatio));
            cmd.Parameters.Add(new SqlParameter("@ProcessingVolume", lead.ProcessingVolume));
            cmd.Parameters.Add(new SqlParameter("@BaseRate", lead.BaseRate));
            cmd.Parameters.Add(new SqlParameter("@ExpectedNetRevenue", lead.ExpectedNetRevenue));
            cmd.Parameters.Add(new SqlParameter("@MonthlyProfit", lead.MonthlyProfit));
            cmd.Parameters.Add(new SqlParameter("@InitialContact", lead.InitialContact));
            cmd.Parameters.Add(new SqlParameter("@LastContact", lead.LastContact));
            cmd.Parameters.Add(new SqlParameter("@NextSteps", lead.NextSteps));
            cmd.Parameters.Add(new SqlParameter("@DealStage", lead.DealStage));
            cmd.Parameters.Add(new SqlParameter("@OtherVendors", lead.OtherVendors));
            cmd.Parameters.Add(new SqlParameter("@Referral", lead.Referral));
            cmd.Parameters.Add(new SqlParameter("@Url", lead.Url));
            cmd.Parameters.Add(new SqlParameter("@SourceDescription", lead.SourceDescription));
            cmd.Parameters.Add(new SqlParameter("@LeadTypeUID", DataLayer.UID2Field(lead.LeadTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@CallResultUID", DataLayer.UID2Field(lead.CallResultID)));
            cmd.Parameters.Add(new SqlParameter("@FollowupStatusUID", DataLayer.UID2Field(lead.FollowupStatusID)));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumber", lead.PhoneNumber));
            cmd.Parameters.Add(new SqlParameter("@FaxNumber", lead.FaxNumber));
            cmd.Parameters.Add(new SqlParameter("@ClosureCode", lead.ClosureCode));

            if (!lead.InitialDate.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@InitialDate", lead.InitialDate));
            else
                cmd.Parameters.Add(new SqlParameter("@InitialDate", DBNull.Value));

            if (!lead.ClosedDate.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@ClosedDate", lead.ClosedDate));
            else
                cmd.Parameters.Add(new SqlParameter("@ClosedDate", DBNull.Value));

            if (!lead.FollowUpDate.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@FollowUpDate", lead.FollowUpDate));
            else
                cmd.Parameters.Add(new SqlParameter("@FollowUpDate", DBNull.Value));

            if (!lead.DateAssigned.Year.Equals(0001))
                cmd.Parameters.Add(new SqlParameter("@DateAssigned", lead.DateAssigned));
            else
                cmd.Parameters.Add(new SqlParameter("@DateAssigned", DBNull.Value));

            cmd.Parameters.AddWithValue("@OtherProvidersProfit", lead.OtherProvidersProfit);
            cmd.Parameters.AddWithValue("@AssignedUserID", lead.AssignedUserID);

            if (lead.OriginID > 0)
                cmd.Parameters.Add(new SqlParameter("@LeadOriginID", lead.OriginID));
            cmd.Parameters.Add(new SqlParameter("@Currency", lead.Currency));
            cmd.Parameters.Add(new SqlParameter("@SubmittedBy", lead.SubmittedBy));
            cmd.Parameters.Add(new SqlParameter("@ReferenceNumber", lead.ReferenceNumber));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public int DeleteLead(string LeadID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteLead";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", LeadID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetLeadsStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadsStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetInsideSalesReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SalesSummaryReport";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetInsideSalesWeeklyReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SalesWeeklySummaryReport";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetInsideSalesWeeklyAppReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SalesWeeklyAppSummaryReport";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
        }

        public DataSet GetActiveClientReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SalesActiveClientReport";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetLeadCallLogSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadCallSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetLeadCallLogSummaryDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadCallSummaryDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetLeadSourceRepSummary()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadSourceRepSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }
        
        public List<LeadSourceRep> GetLeadSourceReps(int sourceId)
        {
            List<LeadSourceRep> reps = new List<LeadSourceRep>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadSourceRep";
            cmd.CommandType = CommandType.StoredProcedure;

            if (sourceId > 0)
                cmd.Parameters.AddWithValue("@LeadSourceID", sourceId);

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    reps.Add(new LeadSourceRep()
                    {
                        Assigned = CommonUtility.Util.if_b(dr["Assigned"], false),
                        FirstName = dr["FirstName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        UserID = CommonUtility.Util.if_i(dr["UserID"], 0),
                        UserName = dr["UserName"].ToString(),
                        ParentUID = dr["ParentUID"].ToString()
                    });
                }

                dr.Close();
            }

            return reps;
        }

        public void UpdateLeadSourceReps(int sourceId, string userIds)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLeadSourceRep";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@LeadSourceID", sourceId);
            cmd.Parameters.AddWithValue("@AssignedRepIDs", userIds);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable UpdateAssignLeads(int assigneduserid, string leadids, string username)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAssignLeads";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AssignedUserID", assigneduserid);
            cmd.Parameters.AddWithValue("@LeadIDs", leadids);
            cmd.Parameters.AddWithValue("@UserName", username);

            DataTable Dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return Dt;
        }

        public void UpdateLeadsStatus(string statusuid, string leadids, string username)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLeadsStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StatusUID", statusuid);
            cmd.Parameters.AddWithValue("@LeadIDs", leadids);
            cmd.Parameters.AddWithValue("@UserName", username);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        
        public void UpdateUserLeadFilter(int UserID, string listOfUserID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserLeadFilter";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@UserFilterID", listOfUserID);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable SearchUserLeadFilter(int userid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserLeadFilter";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userid);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public List<GenericListItem> GetLeadOrigin()
        {
            List<GenericListItem> list = new List<GenericListItem>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadOrigin";
            cmd.CommandType = CommandType.StoredProcedure;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                GenericListItem item = null;

                while (dr.Read())
                {
                    item = new GenericListItem();
                    item.ItemText = dr["OriginName"].ToString();
                    item.ItemValue = dr["LeadOriginID"].ToString();
                    list.Add(item);
                }

                dr.Close();
            }

            return list;
        }
        
        public bool CheckLeadFileExists(string filename, int rowcount)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_LeadUploadFileExists";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FileName",filename);
            cmd.Parameters.AddWithValue("@FileRowCount", rowcount);
	
            int intRows = int.Parse(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            if (intRows > 0)
            {
                return false;
            }

            return true;
        }

        public DataTable BulkInsertLeads(DataTable dtLeads,string filename,int rowcount,string uploadsource)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_BulkInsertLeads";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@Leads";
            param.SqlDbType = SqlDbType.Structured;
            param.Value = dtLeads;
            param.Direction = ParameterDirection.Input;

            cmd.Parameters.Add(param);
            cmd.Parameters.AddWithValue("filename", filename);
            cmd.Parameters.AddWithValue("rowcount", rowcount);
            cmd.Parameters.AddWithValue("LeadsSourcesUID", uploadsource);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;

        }


        public IList<GenericListItem> GetLeadClosureCodes()
        {
            List<GenericListItem> list = new List<GenericListItem>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadClosureCodes";
            cmd.CommandType = CommandType.StoredProcedure;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                GenericListItem item = null;

                while (dr.Read())
                {
                    item = new GenericListItem();
                    item.ItemText = dr["Name"].ToString();
                    item.ItemValue = dr["LeadClosureCodeID"].ToString();
                    list.Add(item);
                }

                dr.Close();
            }

            return list;
        }
    }
}
