using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataPendingTerminals
    {

        #region " Search / Get Functions "

        public static DataTable GetPendingTerminals(Hashtable prms)
        {
            return DataLayer.GetDataTable(DataLayer.CreateCommand("sp_SearchPendingTerminals", prms), DataLayer.ConnectStringBuild());
        }

        #endregion

        #region " Update Functions "

        public static int UpdatePendingTerminal(PendingTerminal pt)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdatePendingTerminals";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", pt.UID));
            cmd.Parameters.Add(new SqlParameter("@TerminalTypeUID", pt.TerminalTypeUID));
            cmd.Parameters.Add(new SqlParameter("@TerminalStatusUID", pt.TerminalStatusUID));
            //cmd.Parameters.Add(new SqlParameter("@SerialNumber", pt.SerialNumber));
            cmd.Parameters.Add(new SqlParameter("@Quantity", pt.Quantity));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", pt.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        #endregion


    }
}
