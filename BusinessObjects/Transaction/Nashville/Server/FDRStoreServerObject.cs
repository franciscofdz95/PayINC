using PaymentXP.BusinessObjects.Nashville;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class FDRStoreServerObject
    {
        private static string filePath_DB = Util.GetConfigFilePath("DBConfig");
        private SqlConnection _connection;

        /// <summary>
        /// To get the connection credentials
        /// </summary>
        /// <returns></returns>
        private string GetConnection()
        {
            CommonUtility.Crypto crypto = new CommonUtility.Crypto();

            string connectionString = string.Empty;
            connectionString = "Data Source=" + Util.GetConfigValue(filePath_DB, "TransDB_Server") + ";";
            connectionString += "Initial Catalog=" + Util.GetConfigValue(filePath_DB, "TransDB_Database") + ";";
            connectionString += "User ID=" + crypto.Decrypt(Util.GetConfigValue(filePath_DB, "TransDB_UserID")) + ";";
            connectionString += "password=" + crypto.Decrypt(Util.GetConfigValue(filePath_DB, "TransDB_Password")) + ";";

            return connectionString;
        }

        
       /// <summary>
       /// Opening Async DB Connection
       /// </summary>
       /// <returns></returns>
        public IDbConnection AsyncSqlConnection()
        {
            _connection = new SqlConnection(GetConnection());

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;            
        }

        /// <summary>
        /// The function is used to save the FDR data Asyn to the database.
        /// </summary>
        /// <returns></returns>
        public async Task<int?> LogFDRStore(FDRStore ObjFDRRequest, FDRStore ObjFDRResponse)
        {
            int? result = null;

            try
            {
                LogMessageAsync("FDRStore: Connecting..");


                using (_connection = (SqlConnection)AsyncSqlConnection())
                {
                    LogMessageAsync("FDRStore: Connected.." + _connection.State.ToString());

                    using (var cmd = ObjectToCmd(ObjFDRRequest, ObjFDRResponse))
                    {
                        cmd.Connection = _connection;
                        cmd.CommandText = "sp_InsertFDRDataStore";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        result = await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                    }
                }

                LogMessageAsync("FDRStore: Inserted..");

                _connection.Close();
                _connection.Dispose();


                LogMessageAsync("FDRStore: Connection closed..");
            }
            catch (Exception ex)
            {
                LogMessageAsync("Error in InsertFDRStore: "+ ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Binds the object properties to Sql command parameters
        /// </summary>
        /// <param name="ConversionObject"></param>
        /// <returns></returns>
        private SqlCommand ObjectToCmd(object ConversionObject)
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

        /// <summary>
        /// Binds the object properties to Sql command parameters
        /// </summary>
        /// <param name="ConversionObject"></param>
        /// <returns></returns>
        private SqlCommand ObjectToCmd(object ConversionObjectReq, object ConversionObjectRes)
        {
            SqlCommand Cmd = new SqlCommand();
            PropertyInfo[] Properties = ConversionObjectReq.GetType().GetProperties();

            foreach (PropertyInfo Property in Properties)
            {
                if (Property.GetCustomAttributes(typeof(ParameterIgnore), true).Length == 0)
                    Cmd.Parameters.AddWithValue(string.Concat("@Req_", Property.Name), Property.GetValue(ConversionObjectReq, null));
            }

            Properties = ConversionObjectReq.GetType().GetProperties();

            foreach (PropertyInfo Property in Properties)
            {
                if (Property.GetCustomAttributes(typeof(ParameterIgnore), true).Length == 0)
                    Cmd.Parameters.AddWithValue(string.Concat("@", Property.Name), Property.GetValue(ConversionObjectRes, null));
            }

            return Cmd;
        }

        /// <summary>
        /// method to log messages Async
        /// </summary>
        /// <param name="message"></param>
        public void LogMessageAsync(string message)
        {
            Task.Factory.StartNew(() => NashvilleLogger.LogEvent(message));
        }

    }
}
