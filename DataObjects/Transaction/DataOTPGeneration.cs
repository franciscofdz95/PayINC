using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public static class DataOTPGeneration
    {

        /// <summary>
        /// Save new OTPKey to the database
        /// </summary>
        /// <param name="otpKey"></param>
        /// <returns></returns>
        public static int AddOTPKey(OTPKey otpKey)
		{
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_InsertOTPKey";
			Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.Add("@OTPKeyID", SqlDbType.BigInt);
            Cmd.Parameters.AddWithValue("@CreatedBy", otpKey.CreatedBy);
            Cmd.Parameters.AddWithValue("@EmailAddress", otpKey.EmailAddress);
            Cmd.Parameters.AddWithValue("@MerchantKey", otpKey.MerchantKey);
            Cmd.Parameters.AddWithValue("@MerchantID", otpKey.MerchantID);
            Cmd.Parameters.AddWithValue("@SecretKey", otpKey.SecretKey);
            Cmd.Parameters.AddWithValue("@SecondaryEmailAddress", otpKey.SecondaryEmailAddress);

            Cmd.Parameters["@OTPKeyID"].Direction = ParameterDirection.Output;

			DataLayer.ExecuteSQL(Cmd,DataLayer.ConnectStringBuild());

            otpKey.OTPKeyID = DataLayer.Field2Int(Cmd.Parameters["@OTPKeyID"].Value);

            return otpKey.OTPKeyID;
		}


        /// <summary>
        /// Update the exisitng OTPKey to the database
        /// </summary>
        /// <param name="otpKey"></param>
        /// <returns></returns>
        public static bool UpdateOTPKey(OTPKey otpKey)
		{
			SqlCommand Cmd = new SqlCommand();

			Cmd.CommandText = "sp_UpdateOTPKey";
			Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.AddWithValue("@OTPKeyID", otpKey.OTPKeyID);
            Cmd.Parameters.AddWithValue("@MerchantID", otpKey.MerchantID);
            Cmd.Parameters.AddWithValue("@IsValid", otpKey.IsValid);
            Cmd.Parameters.AddWithValue("@UpdatedBy", otpKey.UpdatedBy);
            Cmd.Parameters.AddWithValue("@KeyAttempts", otpKey.KeyAttempts);

			return DataLayer.ExecuteSQL(Cmd,DataLayer.ConnectStringBuild()) > 0;
		}


        /// <summary>
        /// Gets the OTPkey from database using the MerchantKey
        /// </summary>
        /// <param name="EncryptKey"></param>
        /// <returns></returns>
        public static OTPKey GetOTPKey(int OTPKeyID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@OTPKeyID", OTPKeyID);

            return FillOTPKey(prms);
        }


        private static OTPKey FillOTPKey(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchOTPKey";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            OTPKey objOTPKey = null;

            if (dr.Read())
            {
                objOTPKey = new OTPKey();
                objOTPKey.OTPKeyID = DataLayer.Field2Int(dr["OTPKeyID"]);
                objOTPKey.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                objOTPKey.MerchantKey = DataLayer.Field2Str(dr["MerchantKey"]);
                objOTPKey.SecretKey = DataLayer.Field2Str(dr["SecretKey"]);
                objOTPKey.EmailAddress = DataLayer.Field2Str(dr["EmailAddress"]);
                objOTPKey.IsValid = DataLayer.Field2Bool(dr["IsValid"]);
                objOTPKey.CreatedBy = DataLayer.Field2Str(dr["CreatedBy"]);
                objOTPKey.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                objOTPKey.UpdatedBy = DataLayer.Field2Str(dr["UpdatedBy"]);
                objOTPKey.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                objOTPKey.KeyAttempts = DataLayer.Field2Int(dr["KeyAttempts"]);
                objOTPKey.SecondaryEmailAddress = DataLayer.Field2Str(dr["SecondaryEmailAddress"]);
            }

            dr.Close();

            return objOTPKey;
        }


        /// <summary>
        /// saves the OTPKey log information with OTPKeyID and TransID
        /// </summary>
        /// <param name="objLogs"></param>
        /// <returns></returns>
        public static int AddOTPKeyLog(OTPKeyLogs objLogs)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_InsertOTPKeyLogs";
            Cmd.CommandType = CommandType.StoredProcedure;

            Cmd.Parameters.Add("@LogID", SqlDbType.BigInt);
            Cmd.Parameters.AddWithValue("@CreatedBy", objLogs.CreatedBy);
            Cmd.Parameters.AddWithValue("@OTPKeyID", objLogs.OTPKeyID);
            Cmd.Parameters.AddWithValue("@TransID", objLogs.TransID);

            Cmd.Parameters["@LogID"].Direction = ParameterDirection.Output;

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());

            objLogs.LogID = DataLayer.Field2Int(Cmd.Parameters["@LogID"].Value);

            return objLogs.LogID;
        }
    
    }
}
