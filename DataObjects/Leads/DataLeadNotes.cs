using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataLeadNotes
    {

        private static DataLeadNotes m_Instance;

        public static DataLeadNotes GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataLeadNotes();

            return m_Instance;
        }

        public DataLeadNotes()
        { }

        public DataSet GetLeadNotes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }      

        public DataSet GetLeadNotesKeyword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadNotesKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet (cmd, DataLayer.ConnectStringBuild());
           
        }

        public DataSet GetLeadNotes(Lead lead)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@LeadsUID", lead.LeadID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());            
        }

      
        public LeadNotes GetLeadNote(string LeadNotesID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", LeadNotesID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            LeadNotes notes = null;

            if (dr.Read())
            {
                notes = new LeadNotes();
                notes = new LeadNotes();
                notes.LeadNotesID = dr["LeadNotesID"].ToString();
                notes.LeadID = dr["LeadsUID"].ToString();
                notes.AgentFullName = dr["AgentFullName"].ToString();
                notes.DBAName = dr["DBAName"].ToString();
                notes.Notes = dr["Notes"].ToString();
                notes.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                notes.UserCreated = dr["UserCreated"].ToString();
                notes.UserUpdated = dr["UserUpdated"].ToString();
                notes.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
            }

            dr.Close();

            return notes;
        }

        public void InsertLeadNotes(LeadNotes notes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertLeadNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", notes.LeadID));
            cmd.Parameters.Add(new SqlParameter("@Notes", notes.Notes));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", notes.UserCreated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                notes.LeadNotesID = cmd.Parameters["@UID"].Value.ToString();
            else
                notes.LeadNotesID = "-1";
        }

        public int UpdateLeadNotes(LeadNotes notes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLeadNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", notes.LeadNotesID));
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", notes.LeadID));
            cmd.Parameters.Add(new SqlParameter("@Notes", notes.Notes));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", notes.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int DeleteLeadNotes(string LeadNotesID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteLeadNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", LeadNotesID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public int GetLeadNotesPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadNotes_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return Convert.ToInt32(rows);
        }

        public DataTable GetLeadNotesPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLeadNotes_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds.Tables[0];
        }
    }
}
