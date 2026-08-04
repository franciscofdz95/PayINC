using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataTerminals
    {
        public DataTerminals() { }

        

        public static DataSet GetTerminals(Hashtable prms)
        {
            ArrayList list = new ArrayList();
            DataSet ds = new DataSet();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTerminals";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        #region " Search / Get Functions "

        public static DataTable GetTerminalStatus(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalStatus", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetTerminalTypes(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalTypes", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetPlatforms(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchPlatforms", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetTerminalProviders(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalProviders", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetTerminalDownloadContacts(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalDownloadContacts", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetTerminalOwnershipTypes(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalOwnershipTypes", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetTerminalShippings(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalShippings", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetQualityAssuranceCategory(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalShippings", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetQualityAssurance(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchQualityAssurance", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetApplicationTypes(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchApplicationTypes", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetSpecialPrompts(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchSpecialPrompts", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetTerminalAccessories(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchTerminalAccessories", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetDownloadCheck(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchDownloadCheck", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetMerchantTraining(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchMerchantTraining", prms), DataLayer.ConnectStringBuild());
        }

        public static DataTable GetWelcomeKit(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchWelcomeKit", prms), DataLayer.ConnectStringBuild());
        }



        #endregion

        #region " Update Functions "

        public static int UpdateTerminalStatus(string MerchantUID, string TerminalUID, string TerminalStatusUID, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTerminalStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@TerminalUID", TerminalUID));
            cmd.Parameters.Add(new SqlParameter("@TerminalStatusUID", TerminalStatusUID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public static int UpdateQualityAssurance(string MerchantUID, string QualityAssuranceUID, bool Verified, DateTime DateUpdated, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateQualityAssurance";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@QualityAssuranceUID", QualityAssuranceUID));
            cmd.Parameters.Add(new SqlParameter("@Verified", Verified));
            cmd.Parameters.Add(new SqlParameter("@DateUpdated", DateUpdated));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        #endregion

        #region " Insert Functions "

        public static int InsertTerminal(Terminals terminal)
        {
            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTerminals";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", terminal.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@TerminalNumber", terminal.TerminalNumber));
            cmd.Parameters.Add(new SqlParameter("@TypeUID", terminal.TypeUID));
            cmd.Parameters.Add(new SqlParameter("@ApplicationUID", terminal.ApplicationUID));
            cmd.Parameters.Add(new SqlParameter("@TerminalStatusUID", terminal.TerminalStatusUID));
            cmd.Parameters.Add(new SqlParameter("AuthPlatformUID", terminal.AuthPlatformUID));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", terminal.UserCreated));

            try
            {
                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            }
            catch (Exception ex)
            {
                rowsAffected = -1;
            }

            return rowsAffected;
        }

        #endregion
    }  
}
