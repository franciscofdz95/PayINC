using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataTerminalDeployment
    {
        #region " Search / Get Functions "

        public static DataSet GetTerminalDeployment(Hashtable prms)
        {
            ArrayList list = new ArrayList();
            DataSet ds = new DataSet();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTerminalDeployment";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        #endregion

        #region " Update Functions "

        public static int UpdateTerminalDeployment(TerminalDeployment td)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTerminalDeployment";
            cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantUID));
            //cmd.Parameters.Add(new SqlParameter("@TerminalUID", TerminalUID));
            //cmd.Parameters.Add(new SqlParameter("@TerminalStatusUID", TerminalStatusUID));
            //cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        #endregion

        #region " Insert Functions "

        public static int InsertTerminalDeployment(TerminalDeployment td)
        {
            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTerminalDeployment";
            cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.Add(new SqlParameter("@MerchantUID", terminal.MerchantUID));
            //cmd.Parameters.Add(new SqlParameter("@TerminalNumber", terminal.TerminalNumber));
            //cmd.Parameters.Add(new SqlParameter("@TypeUID", terminal.TypeUID));
            //cmd.Parameters.Add(new SqlParameter("@ApplicationUID", terminal.ApplicationUID));
            //cmd.Parameters.Add(new SqlParameter("@TerminalStatusUID", terminal.TerminalStatusUID));
            //cmd.Parameters.Add(new SqlParameter("AuthPlatformUID", terminal.AuthPlatformUID));
            //cmd.Parameters.Add(new SqlParameter("@UserCreated", terminal.UserCreated));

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
