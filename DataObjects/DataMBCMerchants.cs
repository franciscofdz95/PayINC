using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.DataObjects
{
    public class DataMBCMerchants
    {
        private static DataMBCMerchants m_Instance;

        public static DataMBCMerchants GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataMBCMerchants();

            return m_Instance;
        }

        public int InsertMBCMerchant(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMBCMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            string _return = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            if (!string.IsNullOrEmpty(_return))
            {
                return Convert.ToInt32(_return);
            }
            else
            {
                return 0;
            }

        }

        public int InsertMBCMerchantToZeus(int MBCMerchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMBCMerchantZeus";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@MBCMerchantID", MBCMerchantID);
            DataLayer.AppendParamters(cmd, prms);
            string _return = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            if (!string.IsNullOrEmpty(_return))
            {
                return Convert.ToInt32(_return);
            }
            else
            {
                return 0;
            }
        }

        public DataTable GetMBCPendingConditions()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMBCPendConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public DataTable GetMBCDealStatusRecords()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMBCDealStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public void UpdateMBCPendingCondition(int MBCPendingConditionID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMBCPendCondition";
            cmd.Parameters.AddWithValue("@MBCPendConditionID", MBCPendingConditionID);
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateMBCDealStatus(int MBCStatusID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMBCDealStatus";
            cmd.Parameters.AddWithValue("@MBCstatusID", MBCStatusID);
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertMBCAPICallLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMBCAPICallLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertMBCEmailParserLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMBCEmailParserLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        

        public DataTable GetMBCEquipment()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMBCDealEquipment";
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public void UpdateMBCEquipmentRecord(int MBCDealEquipmentID )
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMBCDealEquipment";
            cmd.Parameters.AddWithValue("@MBCDealEquipmentID", MBCDealEquipmentID);
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        public DataTable GetMBCDealNoteRecords()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMBCDealNote";
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public void UpdateMBCDealNote(int MBCDealNoteID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMBCDealNote";
            cmd.Parameters.AddWithValue("@MBCDealNoteID", MBCDealNoteID);
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        
    }

}
