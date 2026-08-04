using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.CRM;
using System.Collections;
using System.Reflection;
using CommonUtility;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects.App;
using PaymentXP.BusinessObjects.Vendor;

namespace PaymentXP.DataObjects
{
    public class DataApp
    {
        private static readonly DataApp instance = new DataApp();

        public static DataApp Instance
        {
            get { return instance; }
        }

        public Apps GetApp(string UID)
        {
            SqlCommand Cmd = new SqlCommand("sp_SelectApps");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@UID", UID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.Read())
                    return (Apps)DataLayer.ReaderToObject(Reader, typeof(Apps));
            }
            return null;
        }
        // PXP-10181 RThakur Dynamic Footer Message
        public AppsFooterMessage GetPortalFooterMessage(int PortalID)
        {
            SqlCommand Cmd = new SqlCommand("sp_SelectPortalFooterMessage");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@PortalID", PortalID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.Read())
                    return (AppsFooterMessage)DataLayer.ReaderToObject(Reader, typeof(AppsFooterMessage));
            }
            return null;
        }

        public AppsDetails GetAppsDetails(string AppUID)
        {
            SqlCommand Cmd = new SqlCommand("sp_SearchAppsDetails");
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@AppUID", AppUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.Read())
                    return (AppsDetails)DataLayer.ReaderToObject(Reader, typeof(AppsDetails));
            }

            return null;
        }

        public IList<AppsOwnerships> GetAppsOwnerships(string AppUID)
        {
            IList<AppsOwnerships> Ownerships = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsOwnerships");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AppUID", AppUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    Ownerships = new List<AppsOwnerships>();

                    while (Reader.Read())
                        Ownerships.Add((AppsOwnerships)DataLayer.ReaderToObject(Reader, typeof(AppsOwnerships)));
                }
            }

            return Ownerships;
        }

        public IList<AppsConfigs> GetConfigsForAgent(string AgentTypeUID, string AgentUID)
        {
            List<AppsConfigs> Configs = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsConfigs");

            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AgentTypeUID", AgentTypeUID);
            Cmd.Parameters.AddWithValue("@AgentUID", AgentUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    Configs = new List<AppsConfigs>();

                    while (Reader.Read())
                    {
                        AppsConfigs NewConfig = new AppsConfigs();

                        NewConfig.AgentUID = AgentUID;
                        NewConfig.AgentTypeUID = AgentTypeUID;
                        NewConfig.ConfigUID = Reader["ConfigUID"].ToString();
                        NewConfig.Name = (string)Reader["Name"];
                        NewConfig.Description = (string)Reader["Description"];
                        NewConfig.Required = DataLayer.Field2Bool(Reader["Required"]);
                        NewConfig.Visible = DataLayer.Field2Bool(Reader["Visible"]);
                        NewConfig.Enabled = DataLayer.Field2Bool(Reader["Enabled"]);

                        Configs.Add(NewConfig);
                    }
                }
            }

            return Configs;
        }

        public Dictionary<string, string> GetAppsFeesKeyValue(string AgentUID)
        {
            Dictionary<string, string> AppsFeesKeyValueList = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsFees");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AgentUID", AgentUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    AppsFeesKeyValueList = new Dictionary<string, string>();

                    while (Reader.Read())
                        AppsFeesKeyValueList.Add(Reader["UID"].ToString(), (string)Reader["FeeName"]);
                }
            }

            return AppsFeesKeyValueList;
        }

        public Dictionary<string, string> GetAppsFeesKeys(string MasterAgentUID)
        {
            Dictionary<string, string> AppsFeesKeyValueList = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsFees");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@MasterAgentUID", MasterAgentUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    AppsFeesKeyValueList = new Dictionary<string, string>();

                    while (Reader.Read())
                        AppsFeesKeyValueList.Add(Reader["UID"].ToString(), Reader["AgentID"].ToString() + " - " + Reader["FeeName"].ToString());
                }
            }

            return AppsFeesKeyValueList;
        }

        public AppsFees GetAppsFees(string FeeUID)
        {
            IList<AppsFees> AppsFeesList = GetAppsFees(FeeUID, null, null);

            if (AppsFeesList != null && AppsFeesList.Count > 0)
            {
                AppsFeesList[0].Settings = GetAppsSettings(AppsFeesList[0].FeeID.Value);
                return AppsFeesList[0];
            }

            return null;
        }

        public AppsSettings GetAppsSettings(int FeeID)
        {
            AppsSettings appsSettings = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsSettings");

            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@FeeID", FeeID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    appsSettings = new AppsSettings();

                    while (Reader.Read())
                        appsSettings = (AppsSettings)DataLayer.ReaderToObject(Reader, typeof(AppsSettings));
                }
            }

            return appsSettings;
        }

        public IList<AppsFees> GetAppsFees(string FeeUID, string AgentUID, string AppUID)
        {
            IList<AppsFees> AppsFeesList = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsFees");

            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@FeeUID", FeeUID);
            Cmd.Parameters.AddWithValue("@AgentUID", AgentUID);
            Cmd.Parameters.AddWithValue("@AppUID", AppUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    AppsFeesList = new List<AppsFees>();

                    while (Reader.Read())
                        AppsFeesList.Add((AppsFees)DataLayer.ReaderToObject(Reader, typeof(AppsFees)));
                }
            }

            return AppsFeesList;
        }

        //public IList<GenericListItem> GetShippingServices(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SearchShippingServices";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        //    IList<GenericListItem> list = new List<GenericListItem>();
        //    GenericListItem item = null;

        //    while (dr.Read())
        //    {
        //        item = new GenericListItem();
        //        item.ItemText = dr["description"].ToString();
        //        item.ItemValue = dr["UID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}

        //public IList<GenericListItem> GetAdvertiseItems(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SearchAdvertisingMethods";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@Category", "Apps"));
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        //    IList<GenericListItem> list = new List<GenericListItem>();
        //    GenericListItem item = null;

        //    while (dr.Read())
        //    {
        //        item = new GenericListItem();
        //        item.ItemText = dr["Name"].ToString();
        //        item.ItemValue = dr["UID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}

        public IList<GenericListItem> GetAppsShippingServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAppsShippingService";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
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

        public IList<GenericListItem> GetAppsAdvertiseItems(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAppsAdvertising";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add(new SqlParameter("@AppsUID", AppsUID));
            DataLayer.AppendParamters(cmd, prms);
            cmd.Parameters.Add(new SqlParameter("@Category", "Apps"));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                item.Selected = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //code adde by koshlendra for PXP-6013 start
        public IList<GenericListItem> GetAppsPurchaseProductMethods(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAppsPurchaseOrOrderProducts";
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
                item.Selected = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //code adde by koshlendra for PXP-6013 end
        //code adde by koshlendra for PXP-6017 start
        public IList<GenericListItem> GetAppsVendorList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAppsVendorList";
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
                item.Selected = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //code adde by koshlendra for PXP-6017 end
        public IList<GenericListItem> GetAppsSeasonalMonths(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAppsSeasonalMonths";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add(new SqlParameter("@AppsUID", DataLayer.UID2Field(AppsUID)));
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                item.Selected = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<AppsVendors> GetAppsVendors(string AppUID)
        {
            IList<AppsVendors> Vendors = null;
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsVendors");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AppUID", AppUID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    Vendors = new List<AppsVendors>();

                    while (Reader.Read())
                        Vendors.Add((AppsVendors)DataLayer.ReaderToObject(Reader, typeof(AppsVendors)));
                }
            }

            return Vendors;
        }

        public string InsertApp(Apps Application)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Application);

            Cmd.CommandText = "sp_InsertApps";
            Cmd.CommandType = CommandType.StoredProcedure;

            return (string)DataLayer.ExecuteScalar(Cmd, DataLayer.ConnectStringBuild());
        }

        public string InsertFees(AppsFees Fees)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Fees);

            Cmd.CommandText = "sp_InsertAppsFees";
            Cmd.CommandType = CommandType.StoredProcedure;

            return (string)DataLayer.ExecuteScalar(Cmd, DataLayer.ConnectStringBuild());
        }

        public string InsertOwnership(AppsOwnerships Ownership)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Ownership);

            Cmd.CommandText = "sp_InsertAppsOwnerships";
            Cmd.CommandType = CommandType.StoredProcedure;

            return (string)DataLayer.ExecuteScalar(Cmd, DataLayer.ConnectStringBuild());
        }

        public GenericListItem InsertAppToZeus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantApp2Zeus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@MerchantKey", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@MerchantID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            GenericListItem item = new GenericListItem();

            if (intRows > 0)
            {
                item.ItemValue = cmd.Parameters["@MerchantKey"].Value.ToString();
                item.ItemText = cmd.Parameters["@MerchantID"].Value.ToString();
            }
            else
            {
                item.ItemValue = "-1";
                item.ItemText = "0";
            }

            //return int.Parse(item.ItemText);
            return item;
        }

        public string InsertAppsDetails(AppsDetails Application)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Application);

            Cmd.CommandText = "sp_InsertAppsDetails";
            Cmd.CommandType = CommandType.StoredProcedure;

            return (string)DataLayer.ExecuteScalar(Cmd, DataLayer.ConnectStringBuild());
        }

        public string InsertVendors(AppsVendors vendor)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(vendor);

            Cmd.CommandText = "sp_InsertAppsVendors";
            Cmd.CommandType = CommandType.StoredProcedure;

            return (string)DataLayer.ExecuteScalar(Cmd, DataLayer.ConnectStringBuild());
        }

        public bool UpdateApp(Apps Application)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Application);

            Cmd.CommandText = "sp_UpdateApps";
            Cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild()) > 0;

        }

        public bool UpdateArchiveApp(string UID, bool istrue, string userName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateArchiveApps";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(UID)));
            cmd.Parameters.Add(new SqlParameter("@Archived", DataLayer.Bool2Field(istrue)));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", userName));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild()) > 0;
        }

        public int UpdateFees(AppsFees Fees)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Fees);

            Cmd.CommandText = "sp_UpdateAppsFees";
            Cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateOwnership(AppsOwnerships Ownership)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Ownership);

            Cmd.CommandText = "sp_UpdateAppsOwnerships";
            Cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateOwnerSignature(string AppsOwnersUID, int? SignatureID,byte[] signature)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppSignatures";
            Cmd.CommandType = CommandType.StoredProcedure;

            if (signature != null && signature.Length > 0)
            {
                Cmd.Parameters.AddWithValue("@SignatureID", DataLayer.Int2Field(SignatureID));
                Cmd.Parameters.AddWithValue("@Signature", signature);
                Cmd.Parameters.AddWithValue("@AppOwnersUID", DataLayer.UID2Field(AppsOwnersUID));

                DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
            }

        }

        public void UpdateCorporateSignature(string AppsUID, int? SignatureID, byte[] signature, string signaturename)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppSignatures";
            Cmd.CommandType = CommandType.StoredProcedure;

            if (signature != null && signature.Length > 0)
            {
                Cmd.Parameters.AddWithValue("@SignatureID", DataLayer.Int2Field(SignatureID));
                Cmd.Parameters.AddWithValue("@Signature", signature);
                Cmd.Parameters.AddWithValue("@AppUID", DataLayer.UID2Field(AppsUID));
                Cmd.Parameters.AddWithValue("@SignatureName", signaturename);

                DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
            }

        }

        public bool UpdateConfigsForAgent(string AgentUID, IList<AppsConfigs> Configs)
        {
            if (Configs != null && Configs.Count > 0)
            {
                DeleteConfigsForAgent(AgentUID);

                SqlCommand Cmd = new SqlCommand("sp_InsertConfigForAgent");

                Cmd.CommandType = CommandType.StoredProcedure;

                Cmd.Parameters.AddWithValue("@AgentUID", AgentUID);
                Cmd.Parameters.Add("@ConfigUID", SqlDbType.VarChar);
                Cmd.Parameters.Add("@Visible", SqlDbType.Bit);
                Cmd.Parameters.Add("@Enabled", SqlDbType.Bit);
                Cmd.Parameters.Add("@Required", SqlDbType.Bit);

                for (int i = 0; i < Configs.Count; ++i)
                {
                    Cmd.Parameters["@ConfigUID"].Value = Configs[i].ConfigUID;
                    Cmd.Parameters["@Visible"].Value = Configs[i].Visible;
                    Cmd.Parameters["@Enabled"].Value = Configs[i].Enabled;
                    Cmd.Parameters["@Required"].Value = Configs[i].Required;

                    DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
                }

                return true;
            }

            return false;
        }

        public void UpdateAppsShippingServices(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppsShippingServices";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        //code added by koshlendra for PXP-6013 start
        public void UpdateAppsPurchaseOrOrderProduct(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppsPurchaseOrOrderProducts";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }
        //code added by koshlendra for PXP-6013 end
        //code added by koshlendra for PXP-6017 start
        public void UpdateAppsVendorList(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppsVendorList";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }
        //code added by koshlendra for PXP-6017 end

        public void UpdateAppsAdvertising(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppsAdvertising";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateVendors(AppsVendors Vendor)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(Vendor);

            Cmd.CommandText = "sp_UpdateAppsVendors";
            Cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public int UpdateAppsSeasonalMonths(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAppsSeasonalMonths";
            cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.Add(new SqlParameter("@AppsUID", AppsUID));
            //cmd.Parameters.Add(new SqlParameter("@SeasonalMonthsUID", SeasonalMonthsUID));
            //cmd.Parameters.Add(new SqlParameter("@Checked", Checked));
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public void DeleteOwnership(string AppUID,int position)
        {
            SqlCommand Cmd = new SqlCommand("sp_DeleteAppsOwnerships");

            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AppUID", AppUID);
            Cmd.Parameters.AddWithValue("@Position",DataLayer.Int2Field(position));

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        private bool DeleteConfigsForAgent(string AgentUID)
        {
            SqlCommand Cmd = new SqlCommand("sp_DeleteConfigsForAgent");

            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AgentUID", AgentUID);

            return DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild()) > 0;
        }

        public void DeleteVendors(string AppUID)
        {
            SqlCommand Cmd = new SqlCommand("sp_DeleteAppsVendors");

            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AppUID", AppUID);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }
        
        public AppsBankFile GetAppsBankFile(int FileID)
        {
            SqlCommand Cmd = new SqlCommand("sp_SelectAppsBankFile");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@FileID", FileID);

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    while (Reader.Read())
                        return (AppsBankFile)DataLayer.ReaderToObject(Reader, typeof(AppsBankFile));
                }
            }

            return null;
        }

        public void UpdateAppsServices(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateAppsService";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetAppsServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GETREF_SelectAppsServices";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            IList<GenericListItem> list = null;
            GenericListItem item = null;
            
            using (SqlDataReader Reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    list = new List<GenericListItem>();

                    while (Reader.Read())
                    {
                        item = new GenericListItem();
                        item.ItemText = Reader["ServiceName"].ToString();
                        item.ItemValue = Reader["ServiceID"].ToString();
                        item.Selected = DataLayer.Field2Bool(Reader["Enabled"]);
                        list.Add(item);
                    }

                }
            }

            return list;
        }
        
        public void DeleteOwnerSignature(string AppsOwnersUID, int SignatureID)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_DeleteAppSignature";
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@SignatureID", DataLayer.Int2Field(SignatureID));
            Cmd.Parameters.AddWithValue("@AppOwnersUID", DataLayer.UID2Field(AppsOwnersUID));

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public void DeleteAppSignature(string AppsUID, int SignatureID)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_DeleteAppSignature";
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@SignatureID", DataLayer.Int2Field(SignatureID));
            Cmd.Parameters.AddWithValue("@AppUID", DataLayer.UID2Field(AppsUID));

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertAppFulfillmentProduct(AppsProductFulfillment appProduct)
        {
            SqlCommand Cmd = DataLayer.ObjectToCmd(appProduct);

            Cmd.CommandText = "sp_InsertAppFulfillmentProduct";
            Cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }

        public List<AppsProductFulfillment> GetAppFulfillmentProduct(int AppID)
        {
            SqlCommand Cmd = new SqlCommand("sp_SelectAppFulfillmentProduct");
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@AppID", AppID);

            List<AppsProductFulfillment> appPF= null;

            using (SqlDataReader Reader = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    appPF = new List<AppsProductFulfillment>();

                    while (Reader.Read())
                    {
                        appPF.Add((AppsProductFulfillment)DataLayer.ReaderToObject(Reader, typeof(AppsProductFulfillment)));
                    }
                }
            }

            return appPF;
        }

        //ANI: START : 5482-Copy Merchant Data to new App
        public int CopyMerchantDataToNewApp(int retrievalID)
        {
           SqlCommand cmd = new SqlCommand();
           cmd.CommandText = "sp_CopyApp2App";
           cmd.CommandType = CommandType.StoredProcedure;

           SqlParameter prm = new SqlParameter();
           //prm.Direction = ParameterDirection.Input;
           cmd.Parameters.AddWithValue("@RetrievalID", retrievalID);

           prm = new SqlParameter("@NewRetrievalID", SqlDbType.Int);
           prm.Direction = ParameterDirection.Output;
           cmd.Parameters.Add(prm);

           int intRow = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
           int newRetrievalID = 0;
           if (intRow > 0)
           {
               newRetrievalID = Convert.ToInt32( cmd.Parameters["@NewRetrievalID"].Value);
           }
           return newRetrievalID;
        }
        //ANI: END : 5482-Copy Merchant Data to new App

        //Niranjan: PXP-6963
        public void CopyDocument(string doclist, int MerchantID, int OldmerchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "CopyApp2AppDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@OldMerchantID", OldmerchantID));
            cmd.Parameters.Add(new SqlParameter("@doclist", doclist));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        //ANI: START : 5482-Copy Merchant Data to new App
        public IList<GenericListItem> GetDataForNewCopyApp(int retrievalID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetDataForNewCopyApp";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RetrievalID", retrievalID);
            IList<GenericListItem> list = null;
            GenericListItem item = null;

            using (SqlDataReader Reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    list = new List<GenericListItem>();

                    while (Reader.Read())
                    {
                        item = new GenericListItem();
                        item.ItemText = Reader["UID"].ToString();
                        item.ItemValue = Reader["FeeUID"].ToString();
                        item.Selected = DataLayer.Field2Bool("True");
                        list.Add(item);
                    }

                }
            }

            return list;
        }
        //ANI: END : 5482-Copy Merchant Data to new App
        //Niranjan: PXP-7193
        public int GetZID(int oldRetrievalID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantZIDFromAppsUID";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter();
            //prm.Direction = ParameterDirection.Input;
            cmd.Parameters.AddWithValue("@RetrievalID",oldRetrievalID);

            prm = new SqlParameter("@ZID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRow = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            int zid = 0;
            if (cmd.Parameters["@ZID"].Value!=DBNull.Value)
                zid = Convert.ToInt32(cmd.Parameters["@ZID"].Value);
            
            return zid;
        }
        //PXP-8043 Sanidhya Start
        /// <summary>
        /// Get list of Active CRMs
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public IList<CRM> GetCRMList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetCRMList";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<CRM> list = new List<CRM>();
            while (dr.Read())
            {
                CRM crm = new CRM();
                crm.CRMID=Convert.ToInt32(dr["CRMID"]);
                crm.CRMUID=dr["CRMUID"].ToString();
                crm.Name=dr["Name"].ToString();
                crm.Type=dr["Type"].ToString();
                crm.StatusUID=dr["StatusUID"].ToString();
                crm.Description=dr["Description"].ToString();
                //PXP-8638:Sanidhya:Start
                crm.AcceptTransactions = (bool)dr["AcceptTransactions"];
                crm.TPPCertifiedFlag = dr["TPPCertifiedFlag"].ToString();
                //PXP-8896:abarua
                crm.EnableConsentAPI = Convert.ToBoolean(dr["EnableConsentAPI"]);
                //PXP-8638:Sanidhya:End
                //START:PXP-11432 Implement Consumer Consent API Call for M1 CRM By Ali
                crm.IsTranInEndPoint = DataLayer.Field2Bool(dr["IsTranInEndPoint"]);
                crm.EndPointUrl = DataLayer.Field2Str(dr["EndPointUrl"]);                
                crm.IsAuthenticationBearer = DataLayer.Field2Bool(dr["IsAuthenticationBearer"]);
                crm.BearerValue = DataLayer.Field2Str(dr["BearerValue"]);
                //END:PXP-11432 Implement Consumer Consent API Call for M1 CRM By Ali
                crm.IsAuthenticationBasic = DataLayer.Field2Bool(dr["IsAuthenticationBasic"]);
                crm.UserName = DataLayer.Field2Str(dr["UserName"]);
                crm.Password = DataLayer.Field2Str(dr["Password"]);
                crm.IsXApiKey = DataLayer.Field2Bool(dr["IsXApiKey"]);
                crm.XApiKey = DataLayer.Field2Str(dr["XApiKey"]);
                crm.HasHeaders = DataLayer.Field2Bool(dr["HasHeaders"]);
                list.Add(crm);
            }
            dr.Close();
            return list;
        }
        //PXP-8043 Sanidhya End
        public Dictionary<string, string> GetCRMHeaders(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetCRMHeaders";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            Dictionary<string, string> headers = new Dictionary<string, string>();
            while (dr.Read())
                headers.Add(DataLayer.Field2Str(dr["Name"]), DataLayer.Field2Str(dr["Value"]));

            return headers;
        }

        //Ani: DM-5686
        public IList<Vendor> GetVendorList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetVendorList";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<Vendor> list = new List<Vendor>();
            while (dr.Read())
            {
                Vendor vendor = new Vendor();
                vendor.Id = Convert.ToInt32(dr["ID"]);
                vendor.Name = dr["Name"].ToString();
                vendor.IsActive = DataLayer.Field2Bool(dr["IsActive"]);

                list.Add(vendor);
            }
            dr.Close();
            return list;
        }
        //Ani: DM-5686
        public int GetSelectedVendor(Hashtable prms)
        {
            
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetSelectedVendor";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string selectedVdrID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
           return (!string.IsNullOrEmpty(selectedVdrID)) ? Convert.ToInt32(selectedVdrID) : 0;
        }

        //raul: DM-6094 Ref_AgentAllocationStatus
        public IList<GenericListItem> GetAgentAllocationStatusLookup(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetAllocationStatusLookup";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["ID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
    }

}
