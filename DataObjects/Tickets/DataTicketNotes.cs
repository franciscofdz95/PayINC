using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Collections;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataTicketNotes
    {
        private static DataTicketNotes m_Instance;

        public static DataTicketNotes GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataTicketNotes();

            return m_Instance;
        }

        protected DataTicketNotes()
        { }

        /// <summary>
        /// Gets all ticket notes for given ID param. default sort direction of ticketnote.datecreated desc
        /// </summary>
        /// <param name="UID"></param>
        /// <param name="TicketID"></param>
        /// <param name="TicketNoteID"></param>
        /// <returns></returns>
        public DataSet GetTicketNotes(string UID, string TicketID, string TicketNoteID) 
        {
            return this.GetTicketNotes(UID, TicketID, TicketNoteID, false);
        }

        /// <summary>
        /// Gets all ticket notes for given ID params.
        /// </summary>
        /// <param name="UID"></param>
        /// <param name="TicketID"></param>
        /// <param name="TicketNoteID"></param>
        /// <param name="IsAscending"></param>
        /// <returns></returns>
        public DataSet GetTicketNotes(string UID, string TicketID, string TicketNoteID, bool IsAscending)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@UID", DataLayer.UID2Field(UID));            
            prms.Add("@TicketID",TicketID);
            prms.Add("@TicketNoteID", TicketNoteID);
            prms.Add("@SortDirection", IsAscending);

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        /// <summary>
        /// Gets all ticket notes for given ID params
        /// </summary>
        /// <param name="prms"></param>
        /// <returns>IList TickentNotes list</returns>
        public IList<TicketNotes> GetTicketNotes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms2 = (Hashtable)prms.Clone();

            if (!prms2.ContainsKey("@SortDirection"))
            {
                // default to sort direction of descending
                prms2.Add("@SortDirection", 0);
            }

            DataLayer.AppendParamters(cmd, prms2);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<TicketNotes> list = new List<TicketNotes>();
            TicketNotes item = null;

            while (dr.Read())
            {
                item = new TicketNotes();
                item.TicketNotesUID = dr["TicketNotesUID"].ToString();
                item.TicketID = dr["TicketID"].ToString();
                item.TicketNotesID = dr["TicketNoteID"].ToString();
                item.Description = dr["Description"].ToString();
                item.DateCreated = Convert.ToDateTime(dr["DateCreated"]);
                item.UserCreated = dr["UserCreated"].ToString();
                item.MerchantNoteSubject = dr["Subject"].ToString();

                if (dr["IsInternal"] == DBNull.Value)
                {
                    // we default it to internal, because prior to this, all notes were internal.
                    item.IsInternal = false;
                }
                else if (dr["IsInternal"].ToString().ToLower() == "false")
                {
                    item.IsInternal = false;
                }
                else
                {
                    item.IsInternal = true;
                }


                if (dr["IsFeedBackRequired"] == DBNull.Value)
                {
                    // default to 0 if null
                    item.IsFeedBackRequired = false;
                }
                else if (dr["IsFeedBackRequired"].ToString().ToLower() == "false")
                {
                    item.IsFeedBackRequired = false;
                }
                else
                {
                    item.IsFeedBackRequired = true;
                }

                if (dr["ViewAgent"] == DBNull.Value)
                {
                    // default to 0 if null
                    item.ViewAgent = false;
                }
                else if (dr["ViewAgent"].ToString().ToLower() == "false")
                {
                    item.ViewAgent = false;
                }
                else
                {
                    item.ViewAgent = true;
                }

                if (dr["ViewMerchant"] == DBNull.Value)
                {
                    // default to 0 if null
                    item.ViewMerchant = false;
                }
                else if (dr["ViewMerchant"].ToString().ToLower() == "false")
                {
                    item.ViewMerchant = false;
                }
                else
                {
                    item.ViewMerchant = true;
                }

                if (dr["ViewBank"] == DBNull.Value)
                {
                    // default to 0 if null
                    item.ViewBank = false;
                }
                else if (dr["ViewBank"].ToString().ToLower() == "false")
                {
                    item.ViewBank = false;
                }
                else
                {
                    item.ViewBank = true;
                }


                if (dr["ViewSender"] == DBNull.Value)
                {
                    // default to 0 if null
                    item.ViewSender = false;
                }
                else if (dr["ViewSender"].ToString().ToLower() == "false")
                {
                    item.ViewSender = false;
                }
                else
                {
                    item.ViewSender = true;
                }



                list.Add(item);
            }
            dr.Close();
            return list;
        }


        public int UpdateTicketNotes(TicketNotes ticketNotes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@UID", DataLayer.UID2Field(ticketNotes.TicketNotesUID));
            prms.Add("@TicketNoteID", ticketNotes.TicketNotesID);
            prms.Add("@Description", ticketNotes.Description);
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public int UpdateTicketNotes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            if (!prms.ContainsKey("@UID") && !prms.ContainsKey("@TicketNoteID"))
            {
                // should never happen!
                return 0;
            }

            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public DataSet BulkInsertTicketNotes(DataTable dtNotes,string Solution)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_BulkInsertTicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@Notes";
            param.SqlDbType = SqlDbType.Structured;
            param.Value = dtNotes;
            param.Direction = ParameterDirection.Input;

            cmd.Parameters.Add(param);
            cmd.Parameters.Add("@Solution",Solution);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        //This inserts one note for Ticket and Multiple notes for Merchant
        public void InsertMLETicketNotes(TicketNotes ticketNote,string MLEName,string MerchantNoteSubject,bool IsTicketNote)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMLETicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.AddWithValue
            cmd.Parameters.AddWithValue("@TicketNoteID", ticketNote.TicketNotesID);
            cmd.Parameters.AddWithValue("@TicketID", ticketNote.TicketID);
            cmd.Parameters.AddWithValue("@Description", ticketNote.Description);
            cmd.Parameters.AddWithValue("@DateCreated", ticketNote.DateCreated);
            cmd.Parameters.AddWithValue("@UserCreated", ticketNote.UserCreated);
            cmd.Parameters.AddWithValue("@IsInternal", ticketNote.IsInternal);
            cmd.Parameters.AddWithValue("@IsFeedBackRequired", ticketNote.IsFeedBackRequired);
            cmd.Parameters.AddWithValue("@ViewAgent", ticketNote.ViewAgent);
            cmd.Parameters.AddWithValue("@ViewBank", ticketNote.ViewBank);
            cmd.Parameters.AddWithValue("@ViewMerchant", ticketNote.ViewMerchant);
            cmd.Parameters.AddWithValue("@ViewSender", ticketNote.ViewSender);
            cmd.Parameters.AddWithValue("@MerchantNoteSubject", MerchantNoteSubject);
            cmd.Parameters.AddWithValue("@MLEName", ticketNote.MLEName);
            cmd.Parameters.AddWithValue("@MLEAcqBankUID", DataLayer.UID2Field(ticketNote.MLEAcqBankUID));
            cmd.Parameters.AddWithValue("@IsTicketNote", IsTicketNote);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
  
        }


        public void InsertTicketNotes(TicketNotes ticketNotes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTicketNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@TicketNoteID", ticketNotes.TicketNotesID);
            prms.Add("@TicketID", ticketNotes.TicketID);
            prms.Add("@Description", ticketNotes.Description);
            prms.Add("@DateCreated", ticketNotes.DateCreated);
            prms.Add("@UserCreated", ticketNotes.UserCreated);
            prms.Add("@IsInternal", ticketNotes.IsInternal);
            prms.Add("@IsFeedBackRequired", ticketNotes.IsFeedBackRequired);
            prms.Add("@ViewAgent", ticketNotes.ViewAgent);
            prms.Add("@ViewBank", ticketNotes.ViewBank);
            prms.Add("@ViewMerchant", ticketNotes.ViewMerchant);
            prms.Add("@ViewSender", ticketNotes.ViewSender);
   

            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                ticketNotes.TicketNotesUID = cmd.Parameters["@UID"].Value.ToString();
                ticketNotes.TicketNotesID = cmd.Parameters["@TicketNoteID"].ToString();
            }
            else
            {
                ticketNotes.TicketNotesUID = "-1";
                ticketNotes.TicketNotesID = "-1";
            }
        }

    }
}
