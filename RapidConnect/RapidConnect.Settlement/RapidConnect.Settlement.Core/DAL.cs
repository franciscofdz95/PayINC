using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using CommonUtility;
using CommonUtility.Logging;

namespace Paysafe.Rapidconnect.Settlement.Core
{
    public abstract class DAL : IDAL
    {
        #region Members
        public static Crypto crypto = new Crypto();
        public static string FilePath = @"C:\Dev\RapidDev2\Source\Library\RapidConnect\RapidConnect.Settlement\Rapidconnect.Settlement.Core\App.config";
        public const int m_CommandTimeout = 1000;


        public static string PlatformTypeUID = GetConfigValue(FilePath, "PlatformType");
        public static string MerchantAccount = GetConfigValue(FilePath,"SettlePlatformMID");

        public enum DatabaseName { PrimusDB = 1, TransDB = 2 };
        public static DatabaseName DBName { get; set; }
        private static string Database { get { return DBName == DatabaseName.PrimusDB ? "PrimusDB" : "TransDB"; } }

        public static string ConnectionString
        {
            get
            {
                return "Data Source=" + GetConfigValue(FilePath, "Server")
                                          + ";Initial Catalog=" + GetConfigValue(FilePath, Database)
                                          + ";UID=" + crypto.Decrypt(GetConfigValue(FilePath, "UserID"))
                                          + ";PWD=" + crypto.Decrypt(GetConfigValue(FilePath, "Password"));
            }
        }


        [ThreadStatic]
        private static SqlConnection _dbConnection;
        public static SqlConnection DBConnection { get { return (_dbConnection == null) ? _dbConnection = new SqlConnection(ConnectionString) : _dbConnection; } }


        public static SqlCommand DBCommand { get; set; }

        public static SqlDataReader DataReader { get; set; }
        #endregion

        #region Methods

        /// <summary>
        /// Read Config file for connection string
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetConfigValue(string filePath, string key)
        {
            string result = "";
            try
            {
                XmlDocument configXml = new XmlDocument();
                string configFile = filePath;

                XmlTextReader configXmlReader = new XmlTextReader(configFile);
                configXml.Load(configXmlReader);
                configXmlReader.Close();

                XmlNodeList configNodes = configXml.GetElementsByTagName("appSettings");
                IDictionary settings = null;
                foreach (XmlNode configNode in configNodes)
                {
                    if (configNode.LocalName == "appSettings")
                    {
                        DictionarySectionHandler handler = new DictionarySectionHandler();
                        settings = (IDictionary)handler.Create(null, null, configNode);
                    }
                }

                if (settings.Contains(key))
                    result = (string)settings[key];
            }
            catch (Exception ex)
            {
                Log.Exception("GetConfigValue() filePath: " + filePath + " key: " + key, ex);
            }
            return result;
        }

        /// <summary>
        /// Open DB Connection by injecting connectionstring
        /// </summary>
        /// <param name="connectionString"></param>
        public virtual void Connect(string connectionString)
        {
            //try
            //{
            //    ConnectionString = connectionString;
            //    _dbConnection = new SqlConnection(_connectionString);
            //}
            //catch (Exception ex)
            //{
            //    Log.Exception("Connect() DBName:" + DBName.ToString() + " ConnectionString: " + connectionString, ex);
            //    _dbConnection.Close();
            //}
        }

        /// <summary>
        /// Execute Reader Stored Procedure
        /// </summary>
        /// <param name="SPName"></param>
        /// <returns></returns>
        public static SqlDataReader ExecuteReader(string SPName)
        {
            try
            {
                DBConnection.Open();
                if (!String.IsNullOrEmpty(SPName))
                {
                    DBCommand = new SqlCommand(SPName, DBConnection);
                    DataReader = DBCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                DBConnection.Close();
            }
            catch (Exception ex)
            {
                Log.Exception("ExecuteReader() SPName: " + SPName, ex);
                DBConnection.Close();
            }
            return DataReader;
        }

        /// <summary>
        /// Execute Reader Stored Procedure with input parameters 
        /// </summary>
        /// <param name="SPName"></param>
        /// <param name="myParams"></param>
        /// <returns></returns>
        public static SqlDataReader ExecuteReader(string SPName, SqlParameter[] myParams)
        {
            try
            {
                DBConnection.Open();
                DBCommand = new SqlCommand(SPName, DBConnection);
                DBCommand.CommandType = CommandType.StoredProcedure;
                DBCommand.CommandTimeout = m_CommandTimeout;
                if (myParams != null)
                {
                    foreach (SqlParameter myParam in myParams)
                        DBCommand.Parameters.Add(myParam);
                }
                DataReader = DBCommand.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                Log.Exception("ExecuteReader() SPName: " + SPName + " with SqlParameter ", ex);
                DBConnection.Close();
            }
            return DataReader;
        }

        /// <summary>
        /// Execute Scalar Stored Procedure one value return
        /// </summary>
        /// <param name="SPName"></param>
        /// <param name="myParams"></param>
        /// <returns></returns>
        public static string ExecuteScalar(string SPName, SqlParameter[] myParams)
        {
            string val = "";
            try
            {
                DBConnection.Open();

                DBCommand = new SqlCommand(SPName);
                DBCommand.CommandType = CommandType.StoredProcedure;
                DBCommand.CommandTimeout = m_CommandTimeout;
                if (myParams != null)
                {
                    foreach (SqlParameter myParam in myParams)
                        DBCommand.Parameters.Add(myParam);
                }

                val = DBCommand.ExecuteScalar().ToString();
                DBConnection.Close();
            }
            catch (Exception ex)
            {
                Log.Exception("ExecuteScalar() SPName: " + SPName + " with SqlParameter ", ex);
                DBConnection.Close();
            }

            return val;
        }

        /// <summary>
        /// Execute Non-Query Stored Procedure no return value
        /// </summary>
        /// <param name="SPName"></param>
        /// <param name="myParams"></param>
        public static void ExecuteNonQuery(string SPName, SqlParameter[] myParams)
        {
            try
            {
                DBConnection.Open();

                DBCommand = new SqlCommand(SPName);
                DBCommand.CommandType = CommandType.StoredProcedure;
                DBCommand.CommandTimeout = m_CommandTimeout;
                if (myParams != null)
                {
                    foreach (SqlParameter myParam in myParams)
                        DBCommand.Parameters.Add(myParam);
                }
                DBCommand.ExecuteNonQuery();
                DBConnection.Close();
            }
            catch (Exception ex)
            {
                Log.Exception("ExecuteNonQuery() SPName: " + SPName + " with SqlParameter ", ex);
                DBConnection.Close();
            }
            finally
            {
                if (DBConnection.State == ConnectionState.Open)
                    DBConnection.Close();
            }
        }

        #region Parameters
        public static SqlParameter[] GetParamters(Hashtable prms)
        {
            List<SqlParameter> parameterList = new List<SqlParameter>();
            if (prms != null)
            {
                foreach (string prm in prms.Keys)
                {
                    parameterList.Add(new SqlParameter(prm, prms[prm]));
                }
            }
            return parameterList.ToArray();
        }

        #endregion

        #endregion

    }
}
