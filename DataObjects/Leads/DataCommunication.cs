using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataCommunication
    {
        private static DataCommunication m_Instance;

        public static DataCommunication GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataCommunication();

            return m_Instance;
        }

        protected DataCommunication()
        { }

        public DataSet GetCommunications(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCommunications";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public DataSet GetCommunicationsKeyword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCommunicationsKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringImageDBBuild());
        }

        public DataSet GetCommunications(Lead lead)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@LeadsUID", DataLayer.UID2Field(lead.LeadUID));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCommunications";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public IList<Communication> GetPendingCommunications()
        {
            Hashtable prms = new Hashtable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Email_Pending";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<Communication> list = new List<Communication>();
            Communication comm = null;

            while (dr.Read())
            {
                comm = new Communication();
                comm.CommunicationID = dr["CommunicationID"].ToString();
                comm.MerchantAppUID = dr["MerchantAppUID"].ToString();
                comm.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                comm.LeadID = dr["LeadID"].ToString();
                //to do - mark
                //comm.DBAName = dr["DBAName"].ToString();
                //comm.AgentFullName = dr["AgentFullName"].ToString();
                comm.To = dr["To"].ToString();
                comm.From = dr["From"].ToString();
                comm.Cc = dr["Cc"].ToString();
                comm.Bcc = dr["Bcc"].ToString();
                comm.Subject = dr["Subject"].ToString();
                comm.Body = dr["Body"].ToString();
                comm.HTMLBody = dr["HTMLBody"].ToString();
                comm.IsEmail = DataLayer.Field2Bool(dr["IsEmail"]);
                comm.TimeSent = DataLayer.Field2Date(dr["TimeSent"]);
                comm.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                comm.UserCreated = dr["UserCreated"].ToString();
                comm.UserUpdated = dr["UserUpdated"].ToString();
                comm.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                list.Add(comm);
            }

            dr.Close();
            return list;
        }

        public Communication GetCommunication(string CommunicationID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", DataLayer.UID2Field(CommunicationID));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCommunications";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<Communication> list = new List<Communication>();
            Communication comm = null;

            if (dr.Read())
            {
                comm = new Communication();
                comm.CommunicationID = dr["CommunicationID"].ToString();
                comm.MerchantAppUID = dr["MerchantAppUID"].ToString();
                comm.LeadID = dr["LeadID"].ToString();
                comm.DBAName = dr["DBAName"].ToString();
                comm.AgentFullName = dr["AgentFullName"].ToString();
                comm.To = dr["To"].ToString();
                comm.Cc = dr["Cc"].ToString();
                comm.Bcc = dr["Bcc"].ToString();
                comm.Subject = dr["Subject"].ToString();
                comm.Body = dr["Body"].ToString();
                comm.HTMLBody = dr["HTMLBody"].ToString();
                comm.IsEmail = DataLayer.Field2Bool(dr["IsEmail"]);
                comm.TimeSent = DataLayer.Field2Date(dr["TimeSent"]);
                comm.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                comm.UserCreated = dr["UserCreated"].ToString();
                comm.UserUpdated = dr["UserUpdated"].ToString();
                comm.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                comm.EmailBlasterID = DataLayer.Field2Str(dr["EmailBlasterID"]);
                comm.HasAttachments = DataLayer.Field2Bool(dr["HasAttachments"]);
            }
            dr.Close();

            //if (comm != null)
            // comm.Attachments = this.GetOutboxAttachments(comm.CommunicationID);

            return comm;
        }

        public IList<Attachments> GetOutboxAttachments(string CommunicationID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectOutboxAttachments";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@OutboxUID", DataLayer.UID2Field(CommunicationID)));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            IList<Attachments> list = new List<Attachments>();
            Attachments item = null;

            while (dr.Read())
            {
                item = new Attachments();
                item.FileName = dr["FileName"].ToString();
                item.AttachmentID = dr["UID"].ToString();
                item.Image = (byte[])dr["image"];
                item.Name = dr["Name"].ToString();
                item.Checked = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public int UpdateOutboxAttachment(string OutboxUID, string AttachmentUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateOutboxAttachment";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@OutboxUID", DataLayer.UID2Field(OutboxUID)));
            cmd.Parameters.Add(new SqlParameter("@AttachmentUID", DataLayer.UID2Field(AttachmentUID)));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int InsertOutboxAttachment(string OutboxUID, string AttachmentUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertOutboxAttachment";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@OutboxUID", DataLayer.UID2Field(OutboxUID)));
            cmd.Parameters.Add(new SqlParameter("@AttachmentUID", DataLayer.UID2Field(AttachmentUID)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public void InsertCommunication(Communication comm)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCommunication";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(comm.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", DataLayer.UID2Field(comm.LeadID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", comm.Subject));
            cmd.Parameters.Add(new SqlParameter("@To", comm.To));
            cmd.Parameters.Add(new SqlParameter("@From", comm.From));
            cmd.Parameters.Add(new SqlParameter("@Cc", comm.Cc));
            cmd.Parameters.Add(new SqlParameter("@Bcc", comm.Bcc));
            cmd.Parameters.Add(new SqlParameter("@Body", comm.Body));
            cmd.Parameters.Add(new SqlParameter("@HTMLBody", comm.HTMLBody));
            cmd.Parameters.Add(new SqlParameter("@IsEmail", comm.IsEmail));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", comm.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(comm.AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@EmailBlasterUID", DataLayer.UID2Field(comm.EmailBlasterID)));
            cmd.Parameters.Add(new SqlParameter("@HasAttachments", DataLayer.Bool2Field(comm.HasAttachments)));
            cmd.Parameters.Add(new SqlParameter("@Timesent", DataLayer.Date2Field(comm.TimeSent)));

                
             int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
              

            if (intRows > 0)
                comm.CommunicationID = cmd.Parameters["@UID"].Value.ToString();
            else
                comm.CommunicationID = "-1";
        }

        public int UpdateCommunication(Communication comm)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateCommunication";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(comm.CommunicationID)));
            //cmd.Parameters.Add(new SqlParameter("@LeadsUID", DataLayer.UID2Field(comm.LeadID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", comm.Subject));
            cmd.Parameters.Add(new SqlParameter("@To", comm.To));
            cmd.Parameters.Add(new SqlParameter("@From", comm.From));
            cmd.Parameters.Add(new SqlParameter("@Cc", comm.Cc));
            cmd.Parameters.Add(new SqlParameter("@Bcc", comm.Bcc));
            cmd.Parameters.Add(new SqlParameter("@Body", comm.Body));
            cmd.Parameters.Add(new SqlParameter("@HTMLBody", comm.HTMLBody));
            cmd.Parameters.Add(new SqlParameter("@IsEmail", comm.IsEmail));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", comm.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@EmailBlasterUID", DataLayer.UID2Field(comm.EmailBlasterID)));
            cmd.Parameters.Add(new SqlParameter("@HasAttachments", DataLayer.Bool2Field(comm.HasAttachments)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int UpdateCommunicationTimeSent(string CommunicationUID, DateTime date)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Email_Update_Sent";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@CommunicationUID", DataLayer.UID2Field(CommunicationUID)));
            cmd.Parameters.Add(new SqlParameter("@Date", date));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return intRows;
        }

        public int DeleteCommunication(string CommunicationID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteCommunication";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(CommunicationID)));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringImageDBBuild());
        }

        public SqlDataReader GetOutboxCustomAttachmentsDR(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectOutboxCustomAttachments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringImageDBBuild());
        }

        public IList<GenericListItem> GetOutboxCustomAttachments(string CommunicationID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectOutboxCustomAttachments";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@OutboxUID", DataLayer.UID2Field(CommunicationID)));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringImageDBBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["FileName"].ToString() + ";" + dr["CustomAttachmentUID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public void InsertCustomAttachements(string UID, string OutboxUID, string FileName, byte[] AttachmentFile)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertOutboxCustomAttachments";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@OutboxUID", DataLayer.UID2Field(OutboxUID)));
            cmd.Parameters.Add(new SqlParameter("@FileName", FileName));
            cmd.Parameters.Add(new SqlParameter("@AttachmentFile", AttachmentFile));


            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringImageDBBuild());

            if (intRows > 0)
                UID = cmd.Parameters["@UID"].Value.ToString();
            else
                UID = "-1";
        }

        public DataTable GetActiveEmails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchActiveEmails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }


        //Email Blaster Functions

        public void InsertEmailBlaster(EmailBlaster objEM)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertEmailBlaster";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@Subject", objEM.Subject));
            cmd.Parameters.Add(new SqlParameter("@HTMLContent", objEM.HTMLContent));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objEM.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@EmailBlaster", objEM.EmailBlast));
            cmd.Parameters.Add(new SqlParameter("@HasAttachments", DataLayer.Bool2Field(objEM.HasAttachments)));
            cmd.Parameters.Add(new SqlParameter("@PortalUIDList", objEM.PortalUIDList));
            cmd.Parameters.Add(new SqlParameter("@AgentTypeUIDList", objEM.AgentTypeUIDList));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(objEM.AgentUIDList)));
            cmd.Parameters.Add(new SqlParameter("@MerchantTypeUID", DataLayer.UID2Field(objEM.MerchantTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@IncludeSubAgents", objEM.IncludeSubAgents));
            cmd.Parameters.Add(new SqlParameter("@IDList", objEM.IDList));
            cmd.Parameters.Add(new SqlParameter("@IsMailMerge", DataLayer.Bool2Field(objEM.IsMailMerge)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                objEM.EmailBlasterID = cmd.Parameters["@UID"].Value.ToString();
            else
                objEM.EmailBlasterID = "-1";
        }

        public int UpdateEmailBlaster(EmailBlaster objEM)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateEmailBlaster";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(objEM.EmailBlasterID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", objEM.Subject));
            cmd.Parameters.Add(new SqlParameter("@HTMLContent", objEM.HTMLContent));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objEM.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@EmailBlaster", objEM.EmailBlast));
            cmd.Parameters.Add(new SqlParameter("@HasAttachments", DataLayer.Bool2Field(objEM.HasAttachments)));
            cmd.Parameters.Add(new SqlParameter("@PortalUIDList", objEM.PortalUIDList));
            cmd.Parameters.Add(new SqlParameter("@AgentTypeUIDList", objEM.AgentTypeUIDList));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(objEM.AgentUIDList)));
            cmd.Parameters.Add(new SqlParameter("@MerchantTypeUID", DataLayer.UID2Field(objEM.MerchantTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@IncludeSubAgents", objEM.IncludeSubAgents));
            cmd.Parameters.Add(new SqlParameter("@IDList", objEM.IDList));
            cmd.Parameters.Add(new SqlParameter("@IsMailMerge", DataLayer.Bool2Field(objEM.IsMailMerge)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public EmailBlaster GetEmailBlaster(string EmailBlasterID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", DataLayer.UID2Field(EmailBlasterID));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchEmailBlaster";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<EmailBlaster> list = new List<EmailBlaster>();
            EmailBlaster objEM = null;

            if (dr.Read())
            {
                objEM = new EmailBlaster();
                objEM.EmailBlasterID = dr["EmailBlasterID"].ToString();
                objEM.ID = dr["ID"].ToString();
                objEM.Subject = dr["Subject"].ToString();
                objEM.HTMLContent = dr["HTMLContent"].ToString();
                objEM.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                objEM.UserCreated = dr["UserCreated"].ToString();
                objEM.UserUpdated = dr["UserUpdated"].ToString();
                objEM.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                objEM.EmailBlast = dr["EmailBlaster"].ToString().Trim();
                objEM.HasAttachments = DataLayer.Field2Bool(dr["HasAttachments"]);
                objEM.IncludeSubAgents = DataLayer.Field2Bool(dr["IncludeSubAgents"]);
                objEM.IDList = dr["IDList"].ToString().Trim();
                objEM.IsMailMerge = DataLayer.Field2Bool(dr["IsMailMerge"]);
                objEM.AgentDBA = dr["AgentDBA"].ToString();
                objEM.AgentID =DataLayer.Field2Int(dr["AgentID"]);

                if (dr["MerchantTypeUID"] != null)
                    objEM.MerchantTypeUID = dr["MerchantTypeUID"].ToString();
                if (dr["AgentUID"] != null)
                    objEM.AgentUIDList = dr["AgentUID"].ToString();
                if (dr["AgentTypeUIDList"] != null)
                    objEM.AgentTypeUIDList = dr["AgentTypeUIDList"].ToString();
                if (dr["PortalUIDList"] != null)
                    objEM.PortalUIDList = dr["PortalUIDList"].ToString();
            }
            dr.Close();

            if (objEM != null)
                objEM.Attachments = this.GetAttachments("", objEM.EmailBlasterID);

            return objEM;
        }

        public int InsertAttachments(Attachments attachment)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAttachments";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@EmailBlasterID", DataLayer.UID2Field(attachment.EmailBlasterID)));
            cmd.Parameters.Add(new SqlParameter("@Image", attachment.Image));
            cmd.Parameters.Add(new SqlParameter("@FileName", attachment.FileName));
            cmd.Parameters.Add(new SqlParameter("@Name", attachment.Name));
            cmd.Parameters.Add(new SqlParameter("@Checked", attachment.Checked));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                attachment.AttachmentID = cmd.Parameters["@UID"].Value.ToString();
            else
                attachment.AttachmentID = "-1";

            return intRows;
        }

        public int DeleteAttachments(string AttachmentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAttachments";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", AttachmentID));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
        }

        public IList<Attachments> GetAttachments(string AttachmentID, string EmailBlasterID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchEBAttachments";
            cmd.CommandType = CommandType.StoredProcedure;

            if (EmailBlasterID != string.Empty)
                cmd.Parameters.Add(new SqlParameter("@EmailBlasterID", EmailBlasterID));
            if (AttachmentID != string.Empty)
                cmd.Parameters.Add(new SqlParameter("@AttachmentID", AttachmentID));
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<Attachments> list = new List<Attachments>();
            Attachments item = null;

            while (dr.Read())
            {
                item = new Attachments();
                item.Checked = DataLayer.Field2Bool(dr["Checked"]);
                item.EmailBlasterID = dr["EmailBlasterID"].ToString();
                item.FileName = dr["FileName"].ToString();
                item.AttachmentID = dr["UID"].ToString();
                item.Image = (byte[])dr["Image"];
                item.Name = dr["Name"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

    }
}
