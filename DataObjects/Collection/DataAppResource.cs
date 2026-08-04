using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace PaymentXP.DataObjects.Collection
{
    public static class DataAppResource
    {
        /// <summary>
        /// retrieves a value for a given key from the ApplicationResource table
        /// </summary>
        /// <param name="resourceKey">given key name</param>
        /// <returns></returns>
        public static string GetAppResourceValue(string resourceKey) 
        {
            string value = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchApplicationResource";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ApplicationKey", resourceKey);

            using(SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while(rdr.Read())
                {
                    value = rdr["KeyValue"].ToString();
                }

                rdr.Close();
            }

            return value;
        }

        /// <summary>
        /// loads all keys/values from the ApplicationResource table
        /// </summary>
        /// <param name="dictionary"></param>
        public static void LoadResourceDictionary(CacheDictionary<string, string> dictionary)
        {
            LoadResourceDictionary(0, dictionary);
        }

        /// <summary>
        /// retrieves all keys/values from the ApplicationResource table for a given application ID
        /// </summary>
        /// <param name="appId">application ID to retrieve key/value for</param>
        /// <param name="dictionary">the CacheDictionary to load key/value into</param>
        public static void LoadResourceDictionary(int appId, CacheDictionary<string, string> dictionary)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchApplicationResource";
            cmd.CommandType = CommandType.StoredProcedure;

            if(appId > 0)
            {
                cmd.Parameters.AddWithValue("@ApplicationID", appId);
            }

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    if(!dictionary.ContainsKey(rdr["KeyName"].ToString()))
                    {
                        dictionary.Add(rdr["KeyName"].ToString(), rdr["KeyValue"].ToString());
                    }
                }

                rdr.Close();
            }
        }
    }
}
