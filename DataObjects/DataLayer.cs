using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Collections;
using System.Data;
using System.Configuration;
using CommonUtility;
using System.Reflection;
using PaymentXP.BusinessObjects;
using System.Threading.Tasks;
using System.Threading;

namespace PaymentXP.DataObjects
{
    public class DataLayer
    {
        public const string Empty_UID = "00000000-0000-0000-0000-000000000000";
        public const string Empty_Date_Time = "  /  /       :  :";
        public const int m_CommandTimeout = 2000;

        public DataLayer()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        //public static string ConnectStringBuild(string LoginID,string Password)
        //{
        //    string strConn;

        //    if (LoginID == string.Empty)
        //    {
        //        LoginID = "sa";
        //    }

        //    strConn = string.Format("Server=(local);Database=AchCentral;User ID={0};Password={1}", LoginID, Password);
        //    return strConn;
        //}



        public static string ConnectStringACHBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["AchDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["AchDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["AchDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["AchDB_Password"]));

            if (ConfigurationManager.AppSettings["AchDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["AchDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();

        }

        public static string ConnectStringImageDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["ImageDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["ImageDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["ImageDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["ImageDB_Password"]));

            if (ConfigurationManager.AppSettings["ImageDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["ImageDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["MerchantDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["MerchantDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["MerchantDB_Password"]));

            if (ConfigurationManager.AppSettings["MerchantDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["MerchantDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringTransDB()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["TransDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["TransDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"]));

            if (ConfigurationManager.AppSettings["TransDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["TransDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringFDRDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["FDRDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["FDRDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["FDRDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["FDRDB_Password"]));

            if (ConfigurationManager.AppSettings["FDRDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["FDRDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringFinanceDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["FinanceDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["FinanceDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["FinanceDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["FinanceDB_Password"]));

            if (ConfigurationManager.AppSettings["FinanceDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["FinanceDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringRawDataDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["RawDataDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["RawDataDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["RawDataDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["RawDataDB_Password"]));

            if (ConfigurationManager.AppSettings["RawDataDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["RawDataDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringSqlpMasterDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["SqlpMasterDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["SqlpMasterDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["SqlpMasterDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["SqlpMasterDB_Password"]));

            if (ConfigurationManager.AppSettings["SqlpMasterDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["SqlpMasterDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringSqlRptpMasterDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["SqlpRptMasterDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["SqlpRptMasterDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["SqlpRptMasterDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["SqlpRptMasterDB_Password"]));

            if (ConfigurationManager.AppSettings["SqlpRptMasterDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["SqlpRptMasterDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }


        /* begin report server connections */
        public static string ConnectStringReportACHBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["Report_AchDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["Report_AchDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_AchDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_AchDB_Password"]));

            if (ConfigurationManager.AppSettings["Report_AchDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["Report_AchDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }



        public static string ConnectStringReportBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["Report_MerchantDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["Report_MerchantDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_MerchantDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_MerchantDB_Password"]));

            if (ConfigurationManager.AppSettings["Report_MerchantDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["Report_MerchantDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringReportTransDB()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["Report_TransDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["Report_TransDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_TransDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_TransDB_Password"]));

            if (ConfigurationManager.AppSettings["Report_TransDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["Report_TransDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringReportFDRDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["Report_FDRDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["Report_FDRDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_FDRDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_FDRDB_Password"]));

            if (ConfigurationManager.AppSettings["Report_FDRDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["Report_FDRDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        public static string ConnectStringReportRawDataDBBuild()
        {
            Crypto crypto = new Crypto();

            StringBuilder connStr = new StringBuilder();
            connStr.AppendFormat("Data Source={0};", ConfigurationManager.AppSettings["Report_RawDataDB_Server"]);
            connStr.AppendFormat("Initial Catalog={0};", ConfigurationManager.AppSettings["Report_RawDataDB_Database"]);
            connStr.AppendFormat("User ID={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_RawDataDB_UserID"]));
            connStr.AppendFormat("password={0};", crypto.Decrypt(ConfigurationManager.AppSettings["Report_RawDataDB_Password"]));

            if (ConfigurationManager.AppSettings["Report_RawDataDB_MultiSubnetFailover"] != null)
            {
                connStr.AppendFormat("MultiSubnetFailover={0};", ConfigurationManager.AppSettings["Report_RawDataDB_MultiSubnetFailover"]);
            }

            return connStr.ToString();
        }

        /* end report server connections */

        //public static string ConnectStringBuild()
        //{
        //    return ConfigurationManager.AppSettings["PrimusPaymentsConnectionString"].ToString();
        //}

        public static string ConnectStringBuild(string cnn)
        {
            return ConfigurationManager.AppSettings[cnn].ToString();
        }

        public static SqlCommand CreateCommand(string strSP)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = strSP;
            cmd.CommandType = CommandType.StoredProcedure;

            return cmd;
        }

        public static SqlCommand CreateCommand(string spName, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = spName;
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return cmd;
        }

        public static void AppendParamters(SqlCommand cmd, ArrayList prms)
        {
            for (int i = 0; i < prms.Count; i++)
            {
                cmd.Parameters.Add((SqlParameter)prms[i]);
            }
        }

        public static void AppendParamters(SqlCommand cmd, Hashtable prms)
        {
            if (prms != null)
            {
                foreach (string prm in prms.Keys)
                {
                    cmd.Parameters.Add(new SqlParameter(prm, prms[prm]));
                }
            }
        }

        public static string ParamtersToString(SqlCommand cmd, ArrayList prms)
        {
            string strValue = string.Empty;
            SqlParameter prm = null;

            for (int i = 0; i < prms.Count; i++)
            {
                prm = (SqlParameter)prms[i];
                strValue += prm.ParameterName;
            }
            return strValue;
        }

        public static DataSet GetDataSet(string SQL, string ConnectionString)
        {
            SqlDataAdapter da;
            DataSet ds;
            SqlCommand cmd = new SqlCommand();

            try
            {
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.Connection.Open();
                cmd.CommandText = SQL;
                da = new SqlDataAdapter(cmd);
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

        public static DataSet GetDataSetPaging(string SQL, string ConnectionString, int StartRecord, int MaxRecord)
        {
            SqlDataAdapter da;
            DataSet ds;
            SqlCommand cmd = new SqlCommand();

            try
            {
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.Connection.Open();
                cmd.CommandText = SQL;
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds, StartRecord, MaxRecord, "Search");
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

        public static DataSet GetDataSetPaging(SqlCommand cmd, string ConnectionString, int StartRecord, int MaxRecord)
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
                da.Fill(ds, StartRecord, MaxRecord, "Search");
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

        public static DataSet GetDataSet(SqlCommand cmd, string ConnectionString)
        {
            SqlDataAdapter da;
            DataSet ds;
            try
            {
                //Create New DataAdapter
                using (cmd.Connection = new SqlConnection(ConnectionString))
                {
                    cmd.CommandTimeout = m_CommandTimeout;
                    cmd.Connection.Open();

                    da = new SqlDataAdapter();
                    cmd.CommandTimeout = m_CommandTimeout;
                    da.SelectCommand = cmd;

                    //Fill DataSet from DataAdapter
                    ds = new DataSet();
                    da.Fill(ds);
                }
            }
            catch (SqlException e)
            {
                throw e;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Dispose();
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

        public static DataTable GetDataTable(string SQLStatement, string ConnectionString)
        {
            SqlDataAdapter da;
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();

            try
            {

                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.Connection.Open();
                cmd.CommandText = SQLStatement;

                da = new SqlDataAdapter();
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

        public static SqlDataReader GetDataReader(string SQLStatement, string ConnectionString)
        {
            SqlDataReader dr;

            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.Connection.Open();
                cmd.CommandText = SQLStatement;
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (SqlException e)
            {
                throw e;
            }


            return dr;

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

        public static int ExecuteSQL(string SQLStatement, string ConnectionString)
        {
            SqlCommand cmd = new SqlCommand();
            int intRows;

            try
            {
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.CommandText = SQLStatement;
                cmd.CommandType = CommandType.Text;
                cmd.Connection.Open();

                // Execute SQL
                intRows = cmd.ExecuteNonQuery();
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

        public static SqlParameter GetInputParameter(string name, object val, SqlDbType type)
        {
            SqlParameter parm = new SqlParameter(name, type);
            parm.Direction = ParameterDirection.Input;
            parm.Value = val;
            return parm;
        }

        public static SqlParameter GetOutputParameter(string name, SqlDbType type)
        {
            SqlParameter parm = new SqlParameter(name, type);
            parm.Direction = ParameterDirection.Output;
            return parm;
        }

        public static int ExecuteSQL(SqlCommand cmd, string ConnectionString)
        {
            int intRows = 0;

            try
            {
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.Connection.Open();

                // Execute SQL
                intRows = cmd.ExecuteNonQuery();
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
                    cmd.Connection.Dispose();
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

        public static string ExecuteScalar(string SQLStatement, string ConnectionString)
        {
            SqlCommand cmd = new SqlCommand();
            string strReturnValue = string.Empty;
            try
            {
                // Create a Connection object
                cmd.Connection = new SqlConnection(ConnectionString);
                cmd.CommandTimeout = m_CommandTimeout;
                cmd.CommandText = SQLStatement;
                cmd.CommandType = CommandType.Text;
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

        #region Async Methods       
        public static async Task<int> ExecuteNonQueryAsync(string connectionString, string sqlOrProcName, Hashtable prms = null, CommandType commandType = CommandType.Text, CancellationToken ct = default)
        {

            int rowsAffected = 0;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync().ConfigureAwait(false);
                    using (var cmd = new SqlCommand(sqlOrProcName, conn) { CommandType = commandType, CommandTimeout = m_CommandTimeout })
                    {
                        if (prms != null)
                            DataLayer.AppendParamters(cmd, prms);
                        SqlParameter returnParam = new SqlParameter("@ReturnVal", SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        cmd.Parameters.Add(returnParam);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        rowsAffected = (int)returnParam.Value;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException ex)
            {
                throw new Exception($"ExecuteNonQueryAsync failed ( Type={commandType}, TimeOut={m_CommandTimeout}s, Sql={sqlOrProcName}", ex);
            }
            catch (System.Exception ex)
            {
                throw new Exception($"ExecuteNonQueryAsync failed ( Type={commandType}, TimeOut={m_CommandTimeout}s, Sql={sqlOrProcName}", ex);
            }
            return rowsAffected;
        }



        #endregion

        public static string QuoteConvert(string strValue)
        {
            return strValue.Replace("'", "''");
        }

        public static string Str2Field(string strValue)
        {
            if (strValue == string.Empty)
            {
                return "Null";
            }
            else
            {
                return "'" + QuoteConvert(strValue) + "'";
            }
        }

        public static int Field2Int(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return 0;
            else
                return Convert.ToInt32(obj);
        }

        public static decimal Field2Decimal3(object obj)
        {
            try
            {
                if (obj == DBNull.Value || obj == null)
                    return 0;
                else
                    return Math.Round(Convert.ToDecimal(obj), 3);
            }
            catch
            {
                return 0;
            }
        }

        public static int Field2IntSafe(object obj)
        {
            try
            {
                if (obj == DBNull.Value || obj == null)
                    return 0;
                else
                    return Convert.ToInt32(obj);
            }
            catch
            {
                return 0;
            }
        }

        public static bool Field2Bool(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return false;
            else
                return Convert.ToBoolean(obj);
        }

        public static bool? Field2NullableBool(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return null;
            else
                return Convert.ToBoolean(obj);
        }


        public static long Field2Long(object obj)
        {
            if (obj == DBNull.Value)
                return 0;
            else
                return Convert.ToInt64(obj);
        }

        public static string Field2Str(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return string.Empty;
            else
                return obj.ToString();
        }

        public static string Field2Strnmi(object obj)
        {
            if (obj == DBNull.Value || obj == null || obj == "")
                return null;
            else
                return obj.ToString();
        }

        public static string Field2StrQuoted(object obj)
        {
            if (obj == DBNull.Value)
                return (char)34 + string.Empty + (char)34;
            else
                return (char)34 + obj.ToString() + (char)34;
        }

        public static double Field2Dbl(object obj)
        {
            if (obj == DBNull.Value)
                return 0;
            else
                return Convert.ToDouble(obj);
        }
        //PXP-6183 abarua
        public static decimal Field2Dec(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return 0;
            else
            {
                if (obj.ToString().Contains("(") && obj.ToString().Contains(")"))
                    return -Convert.ToDecimal(obj.ToString().Substring(1, obj.ToString().Length - 2)); // -2 because first char '(' and last char ')'

                return Convert.ToDecimal(obj);
            }
        }

        public static decimal Field2DecSafe(object obj)
        {
            try
            {
                if (obj == DBNull.Value || obj == null)
                    return 0;
                else
                {
                    if (obj.ToString().Contains("(") && obj.ToString().Contains(")"))
                        return -Convert.ToDecimal(obj.ToString().Substring(1, obj.ToString().Length - 2)); // -2 because first char '(' and last char ')'

                    return Convert.ToDecimal(obj);
                }
            }
            catch
            {
                return 0.00m;
            }
        }

        public static DateTime Field2Date(object obj)
        {
            if (obj == null || obj == DBNull.Value)
                return DateTime.MinValue;
            else
                return Convert.ToDateTime(obj);
        }

        public static object Int2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty)
                return DBNull.Value;
            else
                return Convert.ToInt32(obj);
        }

        public static object UID2Field(object obj)
        {
            if (obj == null || obj.ToString() == "-1" || obj.ToString() == string.Empty)
                return DBNull.Value;
            else
                return obj.ToString();
        }

        public static object Date2Field(object obj)
        {
            if (obj == null || obj.ToString().Trim() == string.Empty || Convert.ToDateTime(obj) <= DateTime.MinValue || Convert.ToDateTime(obj) >= DateTime.MaxValue || Convert.ToDateTime(obj) <= new DateTime(1753, 1, 1))
                return DBNull.Value;
            else
                return Convert.ToDateTime(obj);
        }

        public static byte Bool2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty)
                return 0;
            else if (Convert.ToBoolean(obj))
                return 1;
            else
                return 0;
        }

        public static decimal Decimal2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty || obj.ToString() == "NaN")
                return 0;
            else
                return Convert.ToDecimal(obj);
        }

        public static string FilePadAmount(decimal decAmount, Int32 intLen)
        {
            string strAmount = string.Empty;
            strAmount = decAmount.ToString("######0.00").Replace(".", "");
            strAmount = strAmount.PadLeft(intLen, '0');
            strAmount = strAmount.Substring(strAmount.Length - intLen, intLen);

            return strAmount;
        }

        public static string FilePadNumber(long lngNumber, Int32 intLen)
        {
            string strNumber = string.Empty;
            strNumber = lngNumber.ToString().PadLeft(intLen, '0');
            strNumber = strNumber.Substring(strNumber.Length - intLen, intLen);

            return strNumber;
        }

        public static string FilePadString(string strValue, Int32 intLen)
        {
            string str = string.Empty;
            str = strValue.PadRight(intLen, ' ');
            str = str.Substring(0, intLen);

            return Convert.ToString(str);
        }

        public static bool IsDate(string strDate)
        {
            DateTime dt;
            bool isDate = true;
            try
            {
                dt = DateTime.Parse(strDate);
            }
            catch
            {
                isDate = false;
            }
            return isDate;
        }

        public static bool IsNumeric(string strAmount)
        {
            decimal amt;
            bool isNumeric = true;
            try
            {
                amt = decimal.Parse(strAmount);
            }
            catch
            {
                isNumeric = false;
            }
            return isNumeric;
        }

        public static string NullSafe(object obj)
        {
            if (obj == null || obj == System.DBNull.Value)
                return "";

            return obj.ToString().Trim();
        }

        public static bool IsNullSafe(object obj)
        {
            if (obj == null || obj == System.DBNull.Value)
                return false;

            return true;
        }

        public static string Right(string strParam, int iLen)
        {
            if (iLen > 0)
                return strParam.Substring(strParam.Length - iLen, iLen);
            else
                return strParam;
        }

        public static string Left(string strParam, int iLen)
        {
            if (iLen > 0)
                return strParam.Substring(0, iLen);
            else
                return strParam;
        }

        public static string RemoveInvalidXMLChar(string strParam)
        {
            string escapedText = System.Security.SecurityElement.Escape(strParam);

            return escapedText;
        }

        public static Object ReaderToObject(SqlDataReader Reader, Type ObjectToReturnType)
        {
            Object NewObjectToReturn = Activator.CreateInstance(ObjectToReturnType);
            PropertyInfo[] Props = ObjectToReturnType.GetProperties();
            for (int i = 0; i < Props.Length; i++)
            {
                if (ColumnExists(Reader, Props[i].Name) && Reader[Props[i].Name] != DBNull.Value)
                {
                    if (Reader[Props[i].Name].GetType() == typeof(Guid))
                        Props[i].SetValue(NewObjectToReturn, Reader[Props[i].Name].ToString(), null);
                    else if (Reader[Props[i].Name].GetType() == typeof(DateTime))
                        Props[i].SetValue(NewObjectToReturn, (DateTime)Reader[Props[i].Name], null);
                    else
                        Props[i].SetValue(NewObjectToReturn, Reader[Props[i].Name], null);
                }
            }
            return NewObjectToReturn;
        }

        public static bool ColumnExists(SqlDataReader Reader, string ColumnName)
        {
            Reader.GetSchemaTable().DefaultView.RowFilter = "ColumnName= '" + ColumnName + "'";
            return (Reader.GetSchemaTable().DefaultView.Count > 0);
        }

        public static SqlCommand ObjectToCmd(object ConversionObject)
        {
            SqlCommand Cmd = new SqlCommand();
            PropertyInfo[] Properties = ConversionObject.GetType().GetProperties();

            foreach (PropertyInfo Property in Properties)
            {
                if (Property.GetCustomAttributes(typeof(ParameterIgnore), true).Length == 0)
                    Cmd.Parameters.AddWithValue(string.Concat("@", Property.Name), Property.GetValue(ConversionObject, null));
            }

            return Cmd;
        }

        public static decimal Field2Decimal4(object obj)
        {
            try
            {
                if (obj == DBNull.Value || obj == null)
                    return 0;
                else
                    return Math.Round(Convert.ToDecimal(obj), 4);
            }
            catch
            {
                return 0;
            }
        }
    }
}
