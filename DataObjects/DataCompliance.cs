using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using CommonUtility;
using PaymentXP.BusinessObjects.Tickets;
using System.Linq;

namespace PaymentXP.DataObjects
{

    public class DataCompliance
    {
        private static DataCompliance m_Instance;

        public static DataCompliance GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataCompliance();

            return m_Instance;
        }

        public DataCompliance()
        { }

        public int UpdateCRM(Compliance ticket)
        {
            return UpdateCRM(ticket, TimeZones.NoTimeZone);
        }

        public int UpdateCRM(Compliance compliance, TimeZones usrTimeZone)
        {
            DateTime dt;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateCRM";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@CRMID", compliance.CRMID);
            prms.Add("@Name ", compliance.CRMName);
            prms.Add("@Type ", compliance.CRMType);
            prms.Add("@StatusUID", compliance.StatusUID);
            //Added by asheesh for PXP-8412
            if (compliance.CertifiedDate.Year == 0001)
            {
                prms.Add("@CertifiedDate", DBNull.Value);
            }
            else
            {
            prms.Add("@CertifiedDate", compliance.CertifiedDate);
            }
            prms.Add("@AcceptTransactions", compliance.AcceptTransactions);
            prms.Add("@UpdateDate", DateTime.Now);
            prms.Add("@UpdatedBy", compliance.UpdatedBy);
            prms.Add("@Description", compliance.Description);
            if (compliance.PCIValidationDate.Year == 0001)
                prms.Add("@PCIValidationDate", DBNull.Value);
            else
                prms.Add("@PCIValidationDate", compliance.PCIValidationDate);

            if (compliance.LastScannedDate.Year == 0001)
                prms.Add("@LastScannedDate", DBNull.Value);
            else
                prms.Add("@LastScannedDate", compliance.LastScannedDate);
            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }


        public void InsertCRM(Compliance compliance, TimeZones usrTimeZone)
        {
            DateTime dt;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_insertcrm";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@Name ", compliance.CRMName);
            prms.Add("@Type ", compliance.CRMType);
            prms.Add("@StatusUID", compliance.StatusUID);
            //Added by asheesh for PXP-8412
            if (compliance.CertifiedDate.Year == 0001)
            {
                prms.Add("@CertifiedDate", DBNull.Value);
            }
            else
            {
            prms.Add("@CertifiedDate", compliance.CertifiedDate);
            }
            prms.Add("@AcceptTransactions", compliance.AcceptTransactions);
            prms.Add("@CreatedDate", compliance.CreatedDate);
            prms.Add("@CreatedBy", compliance.CreatedBy);
            prms.Add("@Description", compliance.Description);

            if (compliance.PCIValidationDate.Year == 0001)
                prms.Add("@PCIValidationDate", DBNull.Value);                
            else
                prms.Add("@PCIValidationDate", compliance.PCIValidationDate);

            if (compliance.LastScannedDate.Year == 0001)
                prms.Add("@LastScannedDate", DBNull.Value);
            else                
                prms.Add("@LastScannedDate", compliance.LastScannedDate);

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@CRMUID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@CRMID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                compliance.CRMUID = cmd.Parameters["@CRMUID"].Value.ToString();
                compliance.CRMID = Convert.ToInt32(cmd.Parameters["@CRMID"].Value);
                //ticket.TicketID = ticket.TicketID.Substring(ticket.TicketID.Length - 6, 6);
            }
            else
            {
                compliance.CRMUID = "-1";
                compliance.CRMID = -1;
            }
        }

        public void InsertCRM(Compliance ticket)
        {
            InsertCRM(ticket, TimeZones.NoTimeZone);
        }

        public Compliance GetCRM(Hashtable prms)
        {
            return GetCRM(prms, TimeZones.NoTimeZone);
        }

        public Compliance GetCRM(Hashtable prms, TimeZones usrTimeZone)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_searchcrm";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            Compliance item = null;
            if (dr.HasRows)
            {
                dr.Read();
                item = new Compliance();
                item.CRMID = Convert.ToInt32(dr["CRMID"]);
                item.CRMUID = dr["CRMUID"].ToString();
                item.CRMName = dr["Name"].ToString();
                item.CRMType = dr["Type"].ToString();
                item.StatusUID = dr["StatusUID"].ToString();
                item.Description = dr["Description"].ToString();
                if (!dr["CertifiedDate"].ToString().Equals(string.Empty))
                    item.CertifiedDate = Convert.ToDateTime(dr["CertifiedDate"]);
                item.AcceptTransactions = Convert.ToBoolean(dr["AcceptTransactions"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(dr["PCIValidationDate"])))
                item.PCIValidationDate = Convert.ToDateTime(dr["PCIValidationDate"]);
                if (!string.IsNullOrEmpty(Convert.ToString(dr["LastScannedDate"])))
                item.LastScannedDate = Convert.ToDateTime(dr["LastScannedDate"]);
            }

            dr.Close();

            return item;
        }
        //:START: Added Method to check already TPP name exists in database PXP-8417 By Ali Khan
        public bool IsExistsTTPName(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_IsExistsTPPName";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()) == "1";
        }
        //:END: Added Method to check already TPP name exists in database for PXP-8417 By Ali Khan
        
        public DataTable GetCRMList()
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_searchcrm";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }
                  
    }
}
