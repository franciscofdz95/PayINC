using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Meritus.Common
{
    /// <summary>
    /// Note: you can copy this file straight up to your other projects.
    /// </summary>
    public static class DataLayer
    {
        public const int m_CommandTimeout = 2000;

        private static string _PrimusConnection = string.Empty;
        private static string _TransDBConnection = string.Empty;
        private static string _RawDataConnection = string.Empty;
        private static string _FDRConnection = string.Empty;
        private static string _ACHConnection = string.Empty;
        private static string _ImageDBConnection = string.Empty;

        #region ConnectionStrings

        public static string ACHConnection
        {
            get
            {
                if (string.IsNullOrEmpty(DataLayer._ACHConnection))
                {
                    Crypto crypto = new Crypto();

                    string conn = "Data Source=" + ConfigurationManager.AppSettings["AchDB_Server"] + ";";
                    conn += "Initial Catalog=" + ConfigurationManager.AppSettings["AchDB_Database"] + ";";
                    conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["AchDB_UserID"].ToString()) + ";";
                    conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["AchDB_Password"].ToString()) + ";";

                    DataLayer._ACHConnection = conn;
                }

                return DataLayer._ACHConnection;
            }

            set
            {
                DataLayer._ACHConnection = value;
            }
        }

        public static string ImageDBConnection
        {
            get
            {
                if (string.IsNullOrEmpty(DataLayer._ImageDBConnection))
                {
                    Crypto crypto = new Crypto();

                    string conn = "Data Source=" + ConfigurationManager.AppSettings["ImageDB_Server"] + ";";
                    conn += "Initial Catalog=" + ConfigurationManager.AppSettings["ImageDB_Database"] + ";";
                    conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["ImageDB_UserID"].ToString()) + ";";
                    conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["ImageDB_Password"].ToString()) + ";";

                    DataLayer._ImageDBConnection = conn;
                }

                return DataLayer._ImageDBConnection;
            }

            set
            {
                DataLayer._ImageDBConnection = value;
            }
        }

        public static string PrimusConnection
        {
            get
            {
                if(string.IsNullOrEmpty(DataLayer._PrimusConnection))
                {
                    Crypto crypto = new Crypto();

                    string conn = "Data Source=" + ConfigurationManager.AppSettings["MerchantDB_Server"] + ";";
                    conn += "Initial Catalog=" + ConfigurationManager.AppSettings["MerchantDB_Database"] + ";";
                    conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_UserID"].ToString()) + ";";
                    conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_Password"].ToString()) + ";";

                    DataLayer._PrimusConnection = conn;
                }

                return DataLayer._PrimusConnection;
            }
            set
            {
                DataLayer._PrimusConnection = value;
            }
        }

        public static string TransDBConnection
        {
            get
            {
                if (string.IsNullOrEmpty(DataLayer._TransDBConnection))
                {
                    Crypto crypto = new Crypto();

                    string conn = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"] + ";";
                    conn += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"] + ";";
                    conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                    conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                    DataLayer._TransDBConnection = conn;
                }

                return DataLayer._TransDBConnection;
            }
            set
            {
                DataLayer._TransDBConnection = value;
            }
        }

        public static string FDRConnection
        {
            get
            {
                if (string.IsNullOrEmpty(DataLayer._FDRConnection))
                {
                    Crypto crypto = new Crypto();

                    string conn = string.Empty;
                    conn = "Data Source=" + ConfigurationManager.AppSettings["FDRDB_Server"] + ";";
                    conn += "Initial Catalog=" + ConfigurationManager.AppSettings["FDRDB_Database"] + ";";
                    conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["FDRDB_UserID"].ToString()) + ";";
                    conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["FDRDB_Password"].ToString()) + ";";

                }

                return DataLayer._FDRConnection;
            }
            set
            {
                DataLayer._FDRConnection = value;
            }
        }

        public static string RawDataConnection
        {
            get
            {
                if (string.IsNullOrEmpty(DataLayer._RawDataConnection))
                {
                    Crypto crypto = new Crypto();

                    string conn = "Data Source=" + ConfigurationManager.AppSettings["RawDataDB_Server"] + ";";
                    conn += "Initial Catalog=" + ConfigurationManager.AppSettings["RawDataDB_Database"] + ";";
                    conn += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["RawDataDB_UserID"].ToString()) + ";";
                    conn += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["RawDataDB_Password"].ToString()) + ";";

                    DataLayer._RawDataConnection = conn;
                }

                return DataLayer._RawDataConnection;
            }
            set
            {
                DataLayer._RawDataConnection = value;
            }
        }

        #endregion

        #region Database Calls

        public static void AppendParameters(SqlCommand cmd, Hashtable prms)
        {
            if (prms != null)
            {
                foreach (string prm in prms.Keys)
                {
                    cmd.Parameters.Add(new SqlParameter(prm, prms[prm]));
                }
            }
        }

        public static DataSet GetDataSet(SqlCommand cmd, string ConnectionString)
        {
            SqlDataAdapter da;
            DataSet ds;

            try
            {
                //Create New DataAdapter
                da = new SqlDataAdapter();
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection.Open();
                da.SelectCommand = cmd;

                //Fill DataSet from DataAdapter
                ds = new DataSet();
                da.Fill(ds);
            }
            catch (SqlException e)
            {
                throw e;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }

            return ds;
        }

        public static DataTable GetDataTable(SqlCommand cmd, string ConnectionString)
        {
            SqlDataAdapter da;
            DataTable dt = new DataTable();

            try
            {
                //Create New DataAdapter
                da = new SqlDataAdapter();
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection.Open();
                da.SelectCommand = cmd;

                //Fill DataSet from DataAdapter
                dt = new DataTable();
                da.Fill(dt);
            }
            catch (SqlException e)
            {
                throw e;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }

            return dt;
        }

        public static SqlDataReader GetDataReader(SqlCommand cmd, string ConnectionString)
        {
            SqlDataReader dr;

            try
            {
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.Connection.Open();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (SqlException e)
            {
                throw e;
            }
            return dr;

        }

        public static int ExecuteSQL(SqlCommand cmd, string ConnectionString)
        {
            int intRows = 0;

            try
            {
                // Create a Connection object
                using (cmd.Connection = new SqlConnection(ConnectionString))
                {
                    cmd.CommandTimeout = m_CommandTimeout;
                    cmd.Connection.Open();

                    // Execute SQL
                    intRows = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException e)
            {
                if (e.Number == 547)
                    throw new Exception("This record is related to other records in the database.  Please delete the related records first");
                else
                    throw e;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }

            return intRows;
        }

        public static string ExecuteScalar(SqlCommand cmd, string ConnectionString)
        {
            string strReturnValue = string.Empty;
            try
            {
                // Create a Connection object
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection.Open();

                // Execute SQL
                object value = cmd.ExecuteScalar();
                if (value != null)
                    strReturnValue = value.ToString();
                else
                    strReturnValue = string.Empty;
            }
            catch (SqlException e)
            {
                throw e;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }

            return strReturnValue;
        }

        #endregion

        
    }
}
