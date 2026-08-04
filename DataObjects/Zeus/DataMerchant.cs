using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects.Zeus;
using PaymentXP.DataObjects.Collection;

namespace PaymentXP.DataObjects.Zeus
{
    public class DataMerchant : Merchant
    {
        public DataMerchant(int merchantId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID", merchantId);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
 

            if (dr.Read())
            {
               
                this.DSCFeeAcctUID = dr["DSCFeeAcctUID"].ToString();
                this.AssignToUID = dr["AssignToUID"].ToString();
                this.MerchantAppUID = dr["MerchantAppUID"].ToString();
                this.MerchantKey = dr["MerchantKey"].ToString();
                this.AchID = DataLayer.Field2Int(dr["AchID"]);
                this.MerchantAppTypeUID = dr["MerchantAppTypeUID"].ToString();
                this.AgentUID = dr["AgentUID"].ToString();
                this.StatusUID = dr["StatusUID"].ToString();
                this.StatusName = dr["StatusName"].ToString();
                this.ReportStatusGroup = dr["ReportStatusGroup"].ToString();
                this.AgentID = DataLayer.Field2Int(dr["AgentID"]);
                this.AgentDBA = dr["AgentFullName"].ToString();
                this.AgentFirstLastName = dr["AgentFirstLastName"].ToString();
                this.AgentPhone = dr["AgentPhone"].ToString();
                this.PrivateLabelUID = dr["PrivateLabelUID"].ToString();
                this.GatewayModeUID = dr["GatewayModeUID"].ToString();

                //Business Info
                this.BusinessDBAName = dr["BusinessDBAName"].ToString();
                this.BusinessLegalName = dr["BusinessLegalName"].ToString();
                this.BusinessAddress = dr["BusinessAddress"].ToString();
                this.BusinessCity = dr["BusinessCity"].ToString();
                this.BusinessCounty = dr["BusinessCounty"].ToString();
                this.BusinessState = dr["BusinessState"].ToString();
                this.BusinessZip = dr["BusinessZip"].ToString();
                this.BusinessMailingAddress = dr["BusinessMailingAddress"].ToString();
                this.BusinessMailingCity = dr["BusinessMailingCity"].ToString();
                this.BusinessMailingCounty = dr["BusinessMailingCounty"].ToString();
                this.BusinessMailingState = dr["BusinessMailingState"].ToString();
                this.BusinessMailingZip = dr["BusinessMailingZip"].ToString();
                this.BusinessDBAPhone = dr["BusinessDBAPhone"].ToString();
                this.BusinessFax = dr["BusinessFax"].ToString();

                /* these 4 are pulled from the view */
                this.BusinessPhone = dr["BusinessPhone"].ToString();
                this.BusinessContact = dr["BusinessContact"].ToString();
                this.BusinessContactTitle = dr["BusinessContactTitle"].ToString();
                this.BusinessEmailAddress = dr["BusinessEmailAddress"].ToString();

                this.BusinessWebsite = dr["BusinessWebsite"].ToString();
                this.BusinessTaxID = dr["BusinessTaxID"].ToString();
                this.BusinessLicense = dr["BusinessLicense"].ToString();

                this.Descriptor = dr["Descriptor"].ToString();
                this.LeadsUID = dr["LeadsUID"].ToString();
              
                this.UseAdvancedReporting = DataLayer.Field2Bool(dr["UseAdvancedReporting"]);

                this.DivisionNumber = dr["DivisionNumber"].ToString();
            }

            dr.Close();
        }

        private static CacheDictionary<int, Merchant> _Merchants = new CacheDictionary<int, Merchant>(120, merchantId => new DataMerchant(merchantId));

        public static CacheDictionary<int, Merchant> Merchants
        {
            get
            {
                return _Merchants;
            }
        }
    }
}
