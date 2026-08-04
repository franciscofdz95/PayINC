using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using CommonUtility;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataEquipment
    {

        private static DataEquipment m_Instance;

        public static DataEquipment GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataEquipment();

            return m_Instance;
        }
        public DataTable GetPendingEquipments(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchPendingEquipments2", prms), DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetEquipmentTypes(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchEquipmentTypes";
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

        public IList<GenericListItem> GetEquipmentMaker(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchEquipmentMaker";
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

        public DataSet GetMerchantAppItem(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppItem";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;

        }

        public DataSet GetEquipmentItems(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchEquipmentItems";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        public bool InsertEquipment(Equipment equip)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantAppItem";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", equip.MerchantAppsUID));
            cmd.Parameters.Add(new SqlParameter("ItemsUID", equip.ItemUID));
            cmd.Parameters.Add(new SqlParameter("TerminalStatusUID", equip.TerminalStatusUID));
            cmd.Parameters.Add(new SqlParameter("TerminalNumber", equip.TerminalNumber));
            cmd.Parameters.Add(new SqlParameter("SerialNumber", equip.SerialNumber));
            cmd.Parameters.Add(new SqlParameter("DeviceID", equip.DeviceID));
            cmd.Parameters.Add(new SqlParameter("UserCreated", equip.UserCreated));
            cmd.Parameters.Add(new SqlParameter("ApplicationID", equip.ApplicationID));
            cmd.Parameters.Add(new SqlParameter("DownloadNumber", equip.DownloadNumber));
            cmd.Parameters.Add(new SqlParameter("TerminalShippingsUID", DataLayer.UID2Field(equip.ShippingUID)));
            cmd.Parameters.Add(new SqlParameter("ShippingTrackingNumber", equip.ShippingTrackingNumber));
            cmd.Parameters.Add(new SqlParameter("QIRVendorId",equip.QIRVendorId));
            //Niranjan PXP-8045
            cmd.Parameters.Add(new SqlParameter("@DeployTypeID", equip.DeployTypeID));
            //PXP-2319
            if (!string.IsNullOrEmpty(equip.EMVCompliance)) 
                cmd.Parameters.Add(new SqlParameter("EMVCompliance", equip.EMVCompliance));
            //PXP-3014
            if (!string.IsNullOrEmpty(equip.EMVComplianceMerchant))
                cmd.Parameters.Add(new SqlParameter("EMVComplianceMerchant", equip.EMVComplianceMerchant));

            cmd.Parameters.Add(new SqlParameter("TerminalNumberVAR", equip.TerminalNumberVAR));
            cmd.Parameters.Add(new SqlParameter("StoreNumberVAR", equip.StoreNumberVAR));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                equip.UID = cmd.Parameters["@UID"].Value.ToString();
                return true;
            }
            else
            {
                equip.UID = "-1";
                return false;
            }
        }

        public bool UpdateEquipment(Equipment equip)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppItem";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", equip.UID));
            cmd.Parameters.Add(new SqlParameter("ItemsUID", equip.ItemUID));
            cmd.Parameters.Add(new SqlParameter("TerminalStatusUID", equip.TerminalStatusUID));
            cmd.Parameters.Add(new SqlParameter("TerminalNumber", equip.TerminalNumber));
            cmd.Parameters.Add(new SqlParameter("SerialNumber", equip.SerialNumber));
            cmd.Parameters.Add(new SqlParameter("DeviceID", equip.DeviceID));
            cmd.Parameters.Add(new SqlParameter("UserUpdated", equip.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("ApplicationID", equip.ApplicationID));
            cmd.Parameters.Add(new SqlParameter("DownloadNumber", equip.DownloadNumber));
            cmd.Parameters.Add(new SqlParameter("TerminalShippingsUID", DataLayer.UID2Field(equip.ShippingUID)));
            cmd.Parameters.Add(new SqlParameter("ShippingTrackingNumber", equip.ShippingTrackingNumber));
            cmd.Parameters.Add(new SqlParameter("IsEnabled", equip.IsEnabled));
            cmd.Parameters.Add(new SqlParameter("QIRVendorId", equip.QIRVendorId));
            // Added by koshlendra for PXP-8430 start
            cmd.Parameters.Add(new SqlParameter("EquipmentRecordID", equip.RecordID));
            // Added by koshlendra for PXP-8430 end
            //Niranjan PXP-8045
            cmd.Parameters.Add(new SqlParameter("DeployTypeID", equip.DeployTypeID));
            //PXP-2319
            if (!string.IsNullOrEmpty(equip.EMVCompliance))
                cmd.Parameters.Add(new SqlParameter("EMVCompliance", equip.EMVCompliance));
            //PXP-3014
            if (!string.IsNullOrEmpty(equip.EMVComplianceMerchant))
                cmd.Parameters.Add(new SqlParameter("EMVComplianceMerchant", equip.EMVComplianceMerchant));

            cmd.Parameters.Add(new SqlParameter("TerminalNumberVAR", equip.TerminalNumberVAR));
            cmd.Parameters.Add(new SqlParameter("StoreNumberVAR", equip.StoreNumberVAR));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                return true;
            else
                return false;
        }

        public Equipment GetMerchantAppItem(string uid)
        {
            return GetMerchantAppItem(uid, TimeZones.NoTimeZone);
        }


        public Equipment GetMerchantAppItem(string uid, TimeZones usrTimeZone)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppItem";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", uid));

            Equipment equip = null;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (dr.Read())
                {
                    equip = new Equipment();

                    equip.UID = dr["UID"].ToString();
                    equip.MerchantAppsUID = dr["MerchantAppUID"].ToString();
                    equip.EqupipmentTypeUID = dr["EquipmentTypeUID"].ToString();
                    equip.EqupipmentMakerUID = dr["EquipmentMakerUID"].ToString();
                    equip.ItemUID = dr["ItemsUID"].ToString();
                    equip.Type = dr["EquipmentType"].ToString();
                    equip.Maker = dr["EquipmentMaker"].ToString();
                    equip.Model = dr["Model"].ToString();
                    equip.TerminalNumber = dr["TerminalNumber"].ToString();
                    equip.SerialNumber = dr["SerialNumber"].ToString();
                    equip.DeviceID = dr["DeviceID"].ToString();
                    equip.TerminalStatusUID = dr["TerminalStatusUID"].ToString();
                    equip.ApplicationID = dr["ApplicationID"].ToString();
                    equip.DownloadNumber = dr["DownloadNumber"].ToString();
                    equip.ShippingUID = dr["ShippingUID"].ToString();
                    equip.TerminalShippings = dr["TerminalShippings"].ToString();
                    equip.ShippingTrackingNumber = dr["ShippingTrackingNumber"].ToString();
                    //equip.Position;
                   
                    equip.UserCreated = dr["UserCreated"].ToString();
                    equip.UserUpdated = dr["UserUpdated"].ToString();

                    equip.IsEnabled = DataLayer.Field2Bool(dr["IsEnabled"]);
                    //PXP-2319
                    equip.EMVCompliance = dr["EMVCompliance"].ToString() == string.Empty ? string.Empty : Convert.ToInt32(DataLayer.Field2NullableBool(dr["EMVCompliance"])).ToString();
                    //PXP-3014
                    equip.EMVComplianceMerchant = dr["EMVComplianceMerchant"].ToString() == string.Empty ? string.Empty : Convert.ToInt32(DataLayer.Field2NullableBool(dr["EMVComplianceMerchant"])).ToString();

                    DateTime dtCreated;
                    DateTime dtUpdated;
                    DateTime.TryParse(dr["DateCreated"].ToString(), out dtCreated);
                    DateTime.TryParse(dr["DateUpdated"].ToString(), out dtUpdated);

                    if (usrTimeZone == TimeZones.NoTimeZone)
                    {
                        equip.DateUpdated = dtUpdated;
                        equip.DateCreated = dtCreated;
                    }
                    else
                    {
                        equip.DateCreated = dtCreated.ConvertPSTToUserTime(usrTimeZone);
                        equip.DateUpdated = dtUpdated.ConvertPSTToUserTime(usrTimeZone);
                    }

                    equip.DateCreatedUTC = dtCreated.ConvertPSTToUserTime(TimeZones.UTC);
                    equip.DateUpdatedUTC = dtUpdated.ConvertPSTToUserTime(TimeZones.UTC);
                    equip.QIRCompany = Convert.ToString(dr["Company"]);

                    //Niranjan PXP-8045
                    equip.DeployType = Convert.ToString(dr["DeployType"]);
                    equip.DeployTypeID = Convert.ToInt32(dr["DeployTypeID"]);
                    equip.RecordID =Convert.ToInt32( dr["EquipmentRecordID"]);
                    equip.TerminalNumberVAR = dr["TerminalNumberVAR"].ToString();
                    equip.StoreNumberVAR = dr["StoreNumberVAR"].ToString();
                }

                dr.Close();
            }

            return equip;

        }

        public string GetETCType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchETCType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds.Tables[0].Rows[0].ItemArray[3].ToString();
        }
        
        //:START: Added Method to Get TPP Name for PXP-8417 By Ali Khan
        public DataTable GetTPPName(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AutoCompleteTPPName";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        //:END: Added Method to Get TPP Name for PXP-8417 By Ali Khan
    }
}
