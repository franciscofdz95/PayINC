using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;


namespace PaymentXP.DataObjects
{
    public class DataMerchantServices
    {
        public DataMerchantServices()
        {
        }

        public MerchantServices GetMerchantService(string ServiceID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantService";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter parameter = new SqlParameter("@ServiceID", ServiceID);
            cmd.Parameters.Add(parameter);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            MerchantServices service = new MerchantServices();

            while (dr.Read())
            {
                service.MerchantServiceID = dr["ServiceID"].ToString();
                service.Name = dr["Service"].ToString();
                service.Description = dr["Description"].ToString();
                service.Checked = DataLayer.Field2Bool(dr["Checked"]);
            }

            dr.Close();

            return service;
        }

        public IList<MerchantServices> GetMerchantServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantService";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<MerchantServices> list = new List<MerchantServices>();
            MerchantServices services;

            while (dr.Read())
            {
                services = new MerchantServices();
                services.MerchantServiceID = dr["ServiceID"].ToString();
                services.Name = dr["Service"].ToString();
                services.Description = dr["Description"].ToString();
                services.Checked = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(services);
            }

            dr.Close();

            return list;
        }

        public IList<MerchantServices> GetMerchantServicesWithoutProducts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantService";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<MerchantServices> list = new List<MerchantServices>();
            MerchantServices services;

            //The following services have become products - they've also been disabled in the MerchantServices table
            List<string> productServiceIDs = new List<string>() { "99C5F209-CB51-4088-ADC3-A6413C4FB1D8",   //VT Card Swiper
                                                                 "9605E837-A786-4CD1-B936-31B050483A4C",    //Batch Upload
                                                                 "11A19B14-E4E1-4A03-AD02-0BEF74929019",    //Invoice System
                                                                 "1FB29D87-0E1C-4AC3-9D43-4E32173E9115",    //Meritus Mobile
                                                                 "570C7F47-3269-4794-B106-66190DDC01EE",    //UseCBMS
                                                                 "5C9ED5C5-AC2C-4FD0-A732-91637ED84C49" };  //Advanced Reports

            while (dr.Read())
            {
                if (productServiceIDs.Contains(dr["ServiceID"].ToString().ToUpper())) 
                { 
                    continue; //these services are now products - they should no longer be returned with services
                }

                services = new MerchantServices();
                services.MerchantServiceID = dr["ServiceID"].ToString();
                services.Name = dr["Service"].ToString();
                services.Description = dr["Description"].ToString();
                services.Checked = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(services);
            }

            dr.Close();

            return list;
        }

        public int UpdateMerchantServices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantServices";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        /// <summary>
        /// Update one Service to be active or inactive
        /// </summary>
        /// <param name="merchantAppUID"></param>
        /// <param name="merchantAppServiceUID"></param>
        /// <param name="isActive"></param>
        /// <returns></returns>
        public int UpdateMerchantService(Guid merchantAppUID, Guid merchantAppServiceUID, bool isActive)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantService";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", merchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@MerchantServiceUID", merchantAppServiceUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", isActive));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public DataSet GetMerchantServicesDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantServices";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }
                
        public int UpdateMerchantServicesDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantServicesDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }
        
        public IList<MerchantServices> GetMerchantServicesList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantServices";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<MerchantServices> list = new List<MerchantServices>();
            MerchantServices services;

            while (dr.Read())
            {
                services = new MerchantServices();
                services.MerchantServiceID = dr["ServiceID"].ToString();
                services.Name = dr["Service"].ToString();
                services.Description = dr["Description"].ToString();
                services.Checked = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(services);
            }

            dr.Close();

            return list;
        }
        
    }
}
