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
    public class DataTicket
    {
        private static DataTicket m_Instance;

        public static DataTicket GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataTicket();

            return m_Instance;
        }

        public DataTicket()
        { }

        public Ticket GetTicket(Hashtable prms, bool IsExternal)
        {
            return GetTicket(prms, IsExternal, TimeZones.NoTimeZone);
        }

        public Ticket GetTicket(Hashtable prms, bool IsExternal, TimeZones usrTimeZone)
        {
            DataTicketNotes DTN = DataAccess.DataTicketNotesDao;
            IList<Ticket> list = this.GetTickets(prms, usrTimeZone);
            prms.Clear();

            if (list.Count > 0)
            {
                prms.Add("@TicketID", list[0].TicketID);
                list[0].TicketNotes = DTN.GetTicketNotes(prms);
                foreach (TicketNotes tn in list[0].TicketNotes)
                {
                    tn.Description = System.Web.HttpUtility.HtmlDecode(tn.Description);
                }

                //list[0].StatusHistory = this.GetTicketStatus(prms, IsExternal);

                list[0].StatusHistory2 = this.GetTicketStatus2(list[0], IsExternal, prms);
                return list[0];
            }
            else
            {
                return null;
            }
        }


        public Ticket GetTicket(Hashtable prms)
        {
            return GetTicket(prms, false);
        }

        public Ticket GetTicket(Hashtable prms, TimeZones usrTimeZone)
        {
            return GetTicket(prms, false, usrTimeZone);
        }

        /// <summary>
        /// Returns the last status and userid of a ticket (where status was not closed). Return value: list[0] = StatusUID, list[1] = UserUID
        /// </summary>
        /// <param name="ticket_id"></param>
        /// <returns>list[0] = StatusUID, list[1] = UserUID</returns>

        public List<string> GetTicketStatusHistory_LatestNotClosed(int ticket_id)
        {
            List<string> retLi = new List<string>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTicketStatusHistory_LatestNotClosed";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@TicketID", ticket_id);

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            while (dr.Read())
            {
                retLi.Add(dr["StatusUID"].ToString());
                retLi.Add(dr["UserUID"].ToString());
                break;
            }

            dr.Close();

            return retLi;
        }



        public IList<Ticket> GetTickets(Hashtable prms)
        {
            return GetTickets(prms, TimeZones.NoTimeZone);
        }

        public IList<Ticket> GetTickets(Hashtable prms, TimeZones usrTimeZone)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTickets";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<Ticket> list = new List<Ticket>();
            Ticket item = null;
            DateTime dt;
            while (dr.Read())
            {
                item = new Ticket();
                item.TicketUID = dr["TicketUID"].ToString();
                item.TicketID = dr["TicketID"].ToString();
                item.AgentUID = dr["AgentUID"].ToString();
                item.CategoryID = dr["CategoryID"].ToString();
                item.BusinessPhone = dr["ContactCellPhone"].ToString();
                item.BusinessEmailAddress = dr["ContactEmail"].ToString();
                item.BusinessFax = dr["ContactFax"].ToString();
                item.BusinessContact = dr["ContactName"].ToString();
                if (DateTime.TryParse(dr["DateCreated"].ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        item.DateCreated = dt.ConvertPSTToUserTime(usrTimeZone);
                    }
                    else
                    {
                        item.DateCreated = dt;
                    }
                    item.DateCreatedUTC = dt.ConvertPSTToUserTime(TimeZones.UTC);
                }
                if (DateTime.TryParse(dr["DateModified"].ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        item.DateModified = dt.ConvertPSTToUserTime(usrTimeZone);
                    }
                    else
                    {
                        item.DateModified = dt;
                    }
                    item.DateModifiedUTC = dt.ConvertPSTToUserTime(TimeZones.UTC);
                }
                item.DepartmentID = dr["DepartmentID"].ToString();
                item.MerchantAppUID = dr["MerchantUID"].ToString();
                item.Problem = dr["Problem"].ToString();               

                if (DateTime.TryParse(dr["ResolutionDate"].ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        item.ResolutionDate = dt.ConvertPSTToUserTime(usrTimeZone);
                    }
                    else
                    {
                        item.ResolutionDate = dt;
                    }
                    item.DateModifiedUTC = dt.ConvertPSTToUserTime(TimeZones.UTC);
                }
                item.Solution = dr["Solution"].ToString();
                item.StatusID = dr["StatusUID"].ToString();
                item.Status = dr["Status"].ToString();
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserID = dr["UserUID"].ToString();
                item.UserModified = dr["UserModified"].ToString();
                item.BusinessDBAName = dr["DBAName"].ToString();
                item.AgentFullName = dr["AgentFullName"].ToString();
                item.TimeZone = dr["CallbackTimeZone"].ToString();
                if (!dr["CallbackDate"].ToString().Equals(string.Empty))
                    item.CallbackDate = Convert.ToDateTime(dr["CallbackDate"].ToString());

                item.Priority = dr["Priority"].ToString();
                //item.Email = dr["Email"].ToString();
                //item.DepartmentManager = dr["DepartmentManager"].ToString();
                //item.ManagerEmail = dr["ManagerEmail"].ToString();

                item.Department = dr["Department"].ToString();
                item.Category = dr["Category"].ToString();

                item.IsLastNoteInternal = dr["IsLastNoteInternal"].ToString();
                item.TicketSource = dr["TicketSource"].ToString();
                item.AgentEmail = dr["AgentEmail"].ToString();
                item.ManagerEmail = dr["ManagerEmail"].ToString();
                item.AgentDBA = dr["AgentDBA"].ToString();
                item.ZID = dr["ZID"].ToString();
                item.Origin = Convert.ToInt32(dr["Origin"]);
                item.ParentID = DataLayer.Field2Str(dr["ParentID"]);

                if (dr["IsFeedBackRequired"] == DBNull.Value)
                {
                    item.IsFeedBackRequired = false;
                }
                else if (dr["IsFeedBackRequired"].ToString().ToLower() == "true")
                {
                    item.IsFeedBackRequired = true;
                }
                else
                {
                    item.IsFeedBackRequired = false;
                }

                item.IsAgentEmailReq = DataLayer.Field2Bool(dr["IsAgentEmailReq"]);
                item.IsAgentActionReq = DataLayer.Field2Bool(dr["IsAgentActionReq"]);
                item.AgentSubmittedBy = dr["AgentSubmittedBy"].ToString();

                item.UserCreatedUserUID = dr["UserCreatedUserUID"].ToString();
                item.PrivateLabelUID = dr["PrivateLabelUID"].ToString();

                item.ReplyToEmail = CommonUtility.Util.if_s(dr["ReplyToEmail"]);

                item.MerchantID = dr["MerchantID"].ToString();
                item.Bank = dr["Bank"].ToString();


                if (DateTime.TryParse(dr["DueDate"].ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        item.DueDate = dt.ConvertPSTToUserTime(usrTimeZone);
                    }
                    else
                    {
                        item.DueDate = dt;
                    }
                    item.DueDateUTC = dt.ConvertPSTToUserTime(TimeZones.UTC);
                }

                item.TimeSpent = DataLayer.Field2Int(dr["TimeSpent"]);
                item.Tags = dr["Tags"].ToString();
                item.AttentionReq = DataLayer.Field2Bool(dr["AttentionReq"]);
                item.RepeatCallIndicator = DataLayer.Field2Int(dr["RepeatCallIndicator"]);
                item.InquiryCode = Convert.ToInt32(dr["InquiryCode"]);
                item.OriginDept = dr["OriginDept"].ToString();


                //to do mark
                if (dr["IsFTMerchant"] == DBNull.Value)
                {
                    item.IsFTMerchant = false;
                }
                else if (dr["IsFTMerchant"].ToString().ToLower() == "true")
                {
                    item.IsFTMerchant = true;
                }
                else
                {
                    item.IsFTMerchant = false;
                }

                item.IsFTEmailReq = DataLayer.Field2Bool(dr["IsFTEmailReq"]);
                item.FTEmail = dr["FTEmail"].ToString();
                item.IsDueDateHistory = DataLayer.Field2Bool(dr["IsDueDateHistory"]);
                item.AgentTypeUID = DataLayer.Field2Str(dr["AgentTypeUID"].ToString());
                item.MerchantFMAID = CommonUtility.Util.if_l(dr["FMAID"].ToString(), 0);
                item.ScavengerEmailFrom = DataLayer.Field2Str(dr["ScavengerEmailFrom"]);
                item.ScavengerEmailTo = DataLayer.Field2Str(dr["ScavengerEmailTo"]);
                item.EmailOutToEmail = DataLayer.Field2Str(dr["EmailOutToEmail"]);
                item.EmailOutCCEmail = DataLayer.Field2Str(dr["EmailOutCCEmail"]);
                item.EmailOutFromEmail = DataLayer.Field2Str(dr["EmailOutFromEmail"]);
                item.OfficeID = CommonUtility.Util.if_i(dr["OfficeID"], 0);

                item.MLEName = DataLayer.Field2Str(dr["MLEName"]);
                item.IsMLETicket = DataLayer.Field2Bool(dr["IsMLETicket"]);
                item.MLEAcqBankUID = DataLayer.Field2Str(dr["MLEAcqBankUID"]);
                //Niranjan : PXP-6929
                item.CreatedBy = dr["UserName"].ToString();
                //PXP-13364
                item.IsManagerApproval = DataLayer.Field2Bool(dr["IsManagerApproved"]);                
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public List<TicketStatusHistory> GetTicketStatus2(Ticket tkt, bool IsExternal, Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTicketStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            List<TicketStatusHistory> li = new List<TicketStatusHistory>();
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem gli = null;

            while (dr.Read())
            {
                TicketStatusHistory item = new TicketStatusHistory();
                item.TicketID = Convert.ToInt32(dr["TicketID"]);
                item.StatusUID = dr["StatusUID"].ToString();
                item.UserCreated = dr["UserCreated"].ToString();
                item.StatusChangedDate = CommonUtility.Util.if_d(dr["StatusChangedDate"]);
                item.UserUID = CommonUtility.Util.if_s(dr["UserUID"]);

                item.Status = CommonUtility.Util.if_s(dr["Status"]);
                item.User = CommonUtility.Util.if_s(dr["User"]);
                item.UserName = CommonUtility.Util.if_s(dr["UserName"]);

                li.Add(item);


                gli = new GenericListItem();
                string user = dr["UserName"].ToString();
                gli.ItemText = dr["Date"].ToString() + " - " + dr["Status"].ToString();
                if (!(user.Equals(string.Empty)))
                {
                    if (!IsExternal)
                    {
                        gli.ItemText += " - " + user;
                    }

                }
                list.Add(gli);

            }

            tkt.StatusHistory = list;

            dr.Close();
            return li;
        }

        public IList<GenericListItem> GetTicketStatus(Hashtable prms, bool isExternal)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTicketStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                string user = dr["UserName"].ToString();
                item.ItemText = dr["Date"].ToString() + " - " + dr["Status"].ToString();
                if (!(user.Equals(string.Empty)))
                {
                    if (!isExternal)
                    {
                        item.ItemText += " - " + user;
                    }

                }
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetTicketStatus(Hashtable prms)
        {
            return this.GetTicketStatus(prms, false);
        }

        public IList<TicketDepartment> GetTicketDepartments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTicketDepartments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<TicketDepartment> list = new List<TicketDepartment>();

            while (dr.Read())
            {
                list.Add(new TicketDepartment
                {
                    DepartmentID = CommonUtility.Util.if_i(dr["DeptID"], 0),
                    DepartmentManager = CommonUtility.Util.if_s(dr["DepartmentManager"]),
                    DepartmentManagerEmail = CommonUtility.Util.if_s(dr["ManagerEmail"]),
                    Description = CommonUtility.Util.if_s(dr["Description"]),
                    EmailFrom = CommonUtility.Util.if_s(dr["EmailFrom"]),
                    Name = CommonUtility.Util.if_s(dr["Name"]),
                    ReplyToEmail = CommonUtility.Util.if_s(dr["ReplyToEmail"]),
                    UID = CommonUtility.Util.if_s(dr["UID"]),
                });
            }

            dr.Close();

            return list;
        }


        // refactor this too 
        //public DataTable GetTicketDepartment(int id)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_GetTicketDepartments";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    SqlParameter prm = new SqlParameter("@DeptID", id);
        //    cmd.Parameters.Add(prm);

        //    DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        //    return ds.Tables[0];
        //}

        //public DataSet GetTicketCategoriesDS(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_GetTicketCategories3";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        //    return ds;

        //}

        public IList<TicketCategories> GetTicketCategories(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetTicketCategories3";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<TicketCategories> list = new List<TicketCategories>();

            while (dr.Read())
            {
                list.Add(new TicketCategories
                {
                    CategoryDescription = dr["CategoryDescription"].ToString(),
                    CatID = dr["CatID"].ToString(),
                    DepartmentID = dr["DepartmentID"].ToString(),
                    DepartmentName = dr["DepartmentName"].ToString(),
                    Name = dr["Name"].ToString(),
                    NameWithDept = dr["NameWithDept"].ToString(),
                    ParentID = CommonUtility.Util.if_i(dr["ParentID"], 0),
                    ShowMerchant = CommonUtility.Util.if_b(dr["ShowMerchant"], false),
                    ShowPaymentXP = CommonUtility.Util.if_b(dr["ShowPaymentXP"], false),
                    ShowZeus = CommonUtility.Util.if_b(dr["ShowZeus"], false),
                    ShowAgent = CommonUtility.Util.if_b(dr["ShowAgent"], false)
                });

            }
            dr.Close();
            return list;

        }

        // refactor this
        //public IList<GenericListItem> GetTicketCategoryList(Hashtable prms)
        //{
        //    IList<GenericListItem> list = new List<GenericListItem>();

        //    using (SqlCommand cmd = new SqlCommand())
        //    {
        //        cmd.CommandText = "sp_GetTicketCategories3";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        DataLayer.AppendParamters(cmd, prms);


        //        using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
        //        {
        //            while (dr.Read())
        //            {
        //                list.Add(new GenericListItem()
        //                    {
        //                        ItemText = dr["Name"].ToString(),
        //                        ItemValue = dr["CatID"].ToString()
        //                    });
        //            }
        //        }
        //    }

        //    return list;
        //}

        // refactor this
        //public IList<GenericListItem> GetTicketCategories(Hashtable prms, bool SearchForm)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_GetTicketCategories";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

        //    IList<GenericListItem> list = new List<GenericListItem>();
        //    GenericListItem item = null;

        //    while (dr.Read())
        //    {
        //        item = new GenericListItem();
        //        if (SearchForm)
        //            item.ItemText = dr["NameWithDept"].ToString();
        //        else
        //            item.ItemText = dr["Name"].ToString();
        //        item.ItemValue = dr["CatID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}


        public static DataTable GetPendingTickets(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPendingTickets";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds.Tables[0];
        }

        public DataTable GetTicketsCategoryByRole(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTicketsByRole";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            //Return only the Ops Dispute tickets, so that all other binding happens normally.
            if (prms["@OpDisputeTicket"] != null)
            {
                if ((bool)prms["@OpDisputeTicket"] == true)
                {
                    DataTable dt = ds.Tables[1].Clone();
                    DataRow[] rows = ds.Tables[1].Select("SubCategoryID = '1304'"); //1304 is Operations| Chanrgeback : Disputes
                    foreach (DataRow dr in rows)
                    {
                        dt.ImportRow(dr);
                    }
                    return dt;
                }
            }

            return ds.Tables[1];


        }

        public static DataTable GetTicketsByRole(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTicketsByRole";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            //Return only the Ops Dispute tickets, so that all other binding happens normally.
            if (prms["@OpDisputeTicket"] != null)
            {
                if ((bool)prms["@OpDisputeTicket"] == true)
                {
                    DataTable dt = ds.Tables[0].Clone();
                    DataRow[] rows = ds.Tables[0].Select("CategoryID = '1304'"); //1304 is Operations| Chanrgeback : Disputes
                    foreach (DataRow dr in rows)
                    {
                        dt.ImportRow(dr);
                    }
                    return dt;
                }
            }

            return ds.Tables[0];



        }

       public static DataTable GetTicketsPaging(Hashtable prms, int PageSize, int CurrentPage, bool IsGMAAgent = false)
        {
            DataSet ds = new DataSet();

            if (IsGMAAgent)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchTickets_Paging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

                SqlCommand cmdGMA = new SqlCommand();
                cmdGMA.CommandText = "sp_SearchTickets_Paging_GMAAgent";
                cmdGMA.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmdGMA, prms);

                DataSet dscmdGMA = DataLayer.GetDataSet(cmdGMA, DataLayer.ConnectStringBuild());

                ds.Merge(dscmdGMA);
            }
            else
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchTickets_Paging";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());


            }


            return ds.Tables[0];


        }

       public static int GetTicketsPagingCount(Hashtable prms, int PageSize, int CurrentPage, bool IsGMAAgent = false)
        {
            string rows = string.Empty;
            string rowsGMA = string.Empty;
            int count = 0;

            if (IsGMAAgent)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchTickets_PagingCount";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

                SqlCommand cmdGMA = new SqlCommand();
                cmdGMA.CommandText = "sp_SearchTickets_PagingCount_GMAAgent";
                cmdGMA.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmdGMA, prms);

                rowsGMA = DataLayer.ExecuteScalar(cmdGMA, DataLayer.ConnectStringBuild());

                count = Convert.ToInt32(rows) + Convert.ToInt32(rowsGMA);
            }
            else
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SearchTickets_PagingCount";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

                count = Convert.ToInt32(rows);
            }


            return count;
        }

        public int UpdateTicket(Ticket ticket)
        {
            return UpdateTicket(ticket, TimeZones.NoTimeZone);
        }

        public int UpdateTicket(Ticket ticket, TimeZones usrTimeZone)
        {
            DateTime dt;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTicket";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@UID", ticket.TicketUID);
            prms.Add("@ID", ticket.TicketID);
            prms.Add("@StatusUID", ticket.StatusID);
            prms.Add("@DepartmentID", ticket.DepartmentID);
            prms.Add("@CategoryID", ticket.CategoryID);
            prms.Add("@ContactName", ticket.BusinessContact.ToString());
            prms.Add("@ContactCellPhone", ticket.BusinessPhone.ToString());
            prms.Add("@ContactFax", ticket.BusinessFax.ToString());
            prms.Add("@ContactEmail", ticket.BusinessEmailAddress.ToString());
            prms.Add("@Problem", ticket.Problem.ToString());
            prms.Add("@Solution", ticket.Solution.ToString());
            prms.Add("@DateModified", DateTime.Now);
            prms.Add("@UserModified", ticket.UserModified);
            prms.Add("@TimeZone", ticket.TimeZone);
            prms.Add("@Priority", ticket.Priority);

            if (!ticket.CallbackDate.Year.Equals(0001))
                prms.Add("@CallbackDate", ticket.CallbackDate);
            else
                prms.Add("@CallbackDate", DBNull.Value);

            if (!ticket.ResolutionDate.Year.Equals(0001))
            {
                if (DateTime.TryParse(ticket.ResolutionDate.ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        prms.Add("@ResolutionDate", dt.ConvertUserTimeToPST(usrTimeZone));
                    }
                    else
                    {
                        prms.Add("@ResolutionDate", dt);
                    }

                }
            }

            else
                prms.Add("@ResolutionDate", DBNull.Value);

            if (!ticket.DueDate.Year.Equals(0001))
            {

                if (DateTime.TryParse(ticket.DueDate.ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        prms.Add("@DueDate", dt.ConvertUserTimeToPST(usrTimeZone));
                    }
                    else
                    {
                        prms.Add("@DueDate", dt);
                    }

                }
            }
            else
                prms.Add("@DueDate", DBNull.Value);

            if (ticket.UserID != "-1")
            {
                prms.Add("@UserUID", DataLayer.UID2Field(ticket.UserID));
            }

            prms.Add("@AgentUID", DataLayer.UID2Field(ticket.AgentUID));
            prms.Add("@MerchantUID", DataLayer.UID2Field(ticket.MerchantAppUID));


            prms.Add("@TicketSource", ticket.TicketSource);
            prms.Add("@IsLastNoteInternal", ticket.IsLastNoteInternal);

            prms.Add("@AgentSubmittedBy", ticket.AgentSubmittedBy);

            if (!string.IsNullOrEmpty(ticket.UserCreatedUserUID))
            {
                prms.Add("@UserCreatedUserUID", ticket.UserCreatedUserUID);
            }

            if (!string.IsNullOrEmpty(ticket.PrivateLabelUID))
            {
                prms.Add("@PrivateLabelUID", ticket.PrivateLabelUID);
            }


            prms.Add("@Origin", ticket.Origin);
            prms.Add("@IsAgentEmailReq", ticket.IsAgentEmailReq);
            prms.Add("@IsAgentActionReq", ticket.IsAgentActionReq);
            prms.Add("@Tags", ticket.Tags);
            prms.Add("@TimeSpent", DataLayer.Int2Field(ticket.TimeSpent));
            prms.Add("@AttentionReq", DataLayer.Bool2Field(ticket.AttentionReq));
            prms.Add("@RepeatCallIndicator", DataLayer.Int2Field(ticket.RepeatCallIndicator));
            prms.Add("@InquiryCode", DataLayer.Int2Field(ticket.InquiryCode));
            prms.Add("@EmailOutFromEmail", ticket.EmailOutFromEmail);
            prms.Add("@EmailOutToEmail", ticket.EmailOutToEmail);
            prms.Add("@EmailOutCCEmail", ticket.EmailOutCCEmail);
            if (ticket.OfficeID > 0)
            {
                prms.Add("@OfficeID", ticket.OfficeID);
            }

            //to do mark
            prms.Add("@IsFTEmailReq", DataLayer.Bool2Field(ticket.IsFTEmailReq));

            if (!string.IsNullOrEmpty(ticket.ChangeReason) && ticket.ChangeReason != "-1")
            {
                prms.Add("@ChangeReasonID", ticket.ChangeReasonID);
                prms.Add("@ChangeReason", ticket.ChangeReason);
            }

            prms.Add("@IsMLETicket", ticket.IsMLETicket);
            prms.Add("@MLEName", ticket.MLEName.Trim());
            prms.Add("@MLEAcqBankUID", DataLayer.UID2Field(ticket.MLEAcqBankUID));
            //PXP-13364
            prms.Add("@IsManagerApproval", ticket.IsManagerApproval);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateTicket_IsFeedBackRequired(string TicketUID, bool IsFeedBackRequired)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTicket_IsFeedBackRequired";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@UID", TicketUID);
            prms.Add("@IsFeedBackRequired", IsFeedBackRequired);

            DataLayer.AppendParamters(cmd, prms);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return intRows;
        }

        public void InsertTicket(Ticket ticket, TimeZones usrTimeZone)
        {
            DateTime dt;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTickets";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            //prms.Add("@ID", ticket.TicketID);
            prms.Add("@StatusUID", ticket.StatusID);
            prms.Add("@DepartmentID", ticket.DepartmentID);
            prms.Add("@CategoryID", ticket.CategoryID);
            prms.Add("@ContactName", ticket.BusinessContact.ToString());
            prms.Add("@ContactCellPhone", ticket.BusinessPhone.ToString());
            prms.Add("@ContactFax", ticket.BusinessFax.ToString());
            prms.Add("@ContactEmail", ticket.BusinessEmailAddress.ToString());
            prms.Add("@Problem", ticket.Problem.ToString());
            prms.Add("@Solution", ticket.Solution.ToString());
            prms.Add("@DateModified", DateTime.Now);
            prms.Add("@UserModified", ticket.UserModified);
            prms.Add("@UserCreated", ticket.UserCreated);
            prms.Add("@DateCreated", DateTime.Now);
            prms.Add("@TimeZone", ticket.TimeZone);
            prms.Add("@Priority", ticket.Priority);
          
            if (!ticket.CallbackDate.Year.Equals(0001))
                prms.Add("@CallbackDate", ticket.CallbackDate);
            else
                prms.Add("@CallbackDate", DBNull.Value);

            if (!ticket.ResolutionDate.Year.Equals(0001))
            {
                if (DateTime.TryParse(ticket.ResolutionDate.ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        prms.Add("@ResolutionDate", dt.ConvertUserTimeToPST(usrTimeZone));
                    }
                    else
                    {
                        prms.Add("@ResolutionDate", dt);
                    }

                }
            }

            else
                prms.Add("@ResolutionDate", DBNull.Value);

            if (!ticket.DueDate.Year.Equals(0001))
                if (DateTime.TryParse(ticket.DueDate.ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        prms.Add("@DueDate", dt.ConvertUserTimeToPST(usrTimeZone));
                    }
                    else
                    {
                        prms.Add("@DueDate", dt);
                    }

                }
                else
                    prms.Add("@DueDate", DBNull.Value);    
            
            prms.Add("@UserUID", DataLayer.UID2Field(ticket.UserID));
            prms.Add("@AgentUID", DataLayer.UID2Field(ticket.AgentUID));
            prms.Add("@MerchantUID", DataLayer.UID2Field(ticket.MerchantAppUID));


            prms.Add("@TicketSource", ticket.TicketSource);
            prms.Add("@IsLastNoteInternal", ticket.IsLastNoteInternal);
            prms.Add("@IsFeedBackRequired", ticket.IsFeedBackRequired);
            prms.Add("@AgentSubmittedBy", ticket.AgentSubmittedBy);

            if (!string.IsNullOrEmpty(ticket.UserCreatedUserUID))
            {
                prms.Add("@UserCreatedUserUID", ticket.UserCreatedUserUID);
            }

            if (!string.IsNullOrEmpty(ticket.PrivateLabelUID))
            {
                prms.Add("@PrivateLabelUID", ticket.PrivateLabelUID);
            }


            prms.Add("@Origin", ticket.Origin);
            prms.Add("@IsAgentEmailReq", ticket.IsAgentEmailReq);
            prms.Add("@IsAgentActionReq", ticket.IsAgentActionReq);
            prms.Add("@Tags", ticket.Tags);
            prms.Add("@TimeSpent", DataLayer.Int2Field(ticket.TimeSpent));
            prms.Add("@AttentionReq", DataLayer.Bool2Field(ticket.AttentionReq));
            prms.Add("@RepeatCallIndicator", DataLayer.Int2Field(ticket.RepeatCallIndicator));
            prms.Add("@InquiryCode", DataLayer.Int2Field(ticket.InquiryCode));
            prms.Add("@IsFTEmailReq", DataLayer.Bool2Field(ticket.IsFTEmailReq));
            prms.Add("@TicketType", Convert.ToInt32(ticket.TicketType));

            if (ticket.OfficeID > 0)
            {
                prms.Add("@OfficeID", ticket.OfficeID);
            }

            prms.Add("@IsMLETicket", DataLayer.Bool2Field(ticket.IsMLETicket));
            prms.Add("@MLEName", ticket.MLEName.Trim());
            prms.Add("@MLEAcqBankUID", DataLayer.UID2Field(ticket.MLEAcqBankUID));
            //PXP-13364
            prms.Add("@IsManagerApproval", ticket.IsManagerApproval);

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@ID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                ticket.TicketUID = cmd.Parameters["@UID"].Value.ToString();
                ticket.TicketID = "000000" + cmd.Parameters["@ID"].Value.ToString();
                //ticket.TicketID = ticket.TicketID.Substring(ticket.TicketID.Length - 6, 6);
            }
            else
            {
                ticket.TicketUID = "-1";
                ticket.TicketID = "-1";
            }
        }

        public void InsertTicket(Ticket ticket)
        {
            InsertTicket(ticket, TimeZones.NoTimeZone);
        }

        /*First Team Procedures*/

        public DataSet GetFTManagerView(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetFTManagerView";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetFTRepView(Hashtable prms)
        {
            DataSet ds = null;

            if (prms != null && prms.ContainsKey("@UserUID") && prms["@UserUID"] != null)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetFTRepView";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);
                ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            }

            return ds;
        }

        public DataTable GetSLATickets(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSLATickets";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds.Tables[0];
        }
           public DataTable GetTicketSummary(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTicketSummaryByUser";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds.Tables[0];
        }

        public DataSet GetDueDateChangeReasons(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectDueDateChangeReasons";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;
        }

        public IList<Ticket> GetLastNewApplicationTicket(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchNewApplicationTicket";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            IList<Ticket> list = new List<Ticket>();
            Ticket item = null;

            while (dr.Read())
            {
                item = new Ticket();
                item.TicketUID = dr["TicketUID"].ToString();
                item.TicketID = dr["TicketID"].ToString();
                item.AgentUID = dr["AgentUID"].ToString();
                item.CategoryID = dr["CategoryID"].ToString();
                item.BusinessPhone = dr["ContactCellPhone"].ToString();
                item.BusinessEmailAddress = dr["ContactEmail"].ToString();
                item.BusinessFax = dr["ContactFax"].ToString();
                item.BusinessContact = dr["ContactName"].ToString();
                item.DateCreated = Convert.ToDateTime(dr["DateCreated"].ToString());
                item.DateModified = Convert.ToDateTime(dr["DateModified"].ToString());
                item.DepartmentID = dr["DepartmentID"].ToString();
                item.MerchantAppUID = dr["MerchantUID"].ToString();
                item.Problem = dr["Problem"].ToString();
                if (!dr["ResolutionDate"].ToString().Equals(string.Empty))
                    item.ResolutionDate = Convert.ToDateTime(dr["ResolutionDate"].ToString());
                item.Solution = dr["Solution"].ToString();
                item.StatusID = dr["StatusUID"].ToString();
                item.Status = dr["Status"].ToString();
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserID = dr["UserUID"].ToString();
                item.UserModified = dr["UserModified"].ToString();
                item.BusinessDBAName = dr["DBAName"].ToString();
                item.AgentFullName = dr["AgentFullName"].ToString();
                item.TimeZone = dr["CallbackTimeZone"].ToString();
                if (!dr["CallbackDate"].ToString().Equals(string.Empty))
                    item.CallbackDate = Convert.ToDateTime(dr["CallbackDate"].ToString());
                item.Priority = dr["Priority"].ToString();
                item.Department = dr["Department"].ToString();
                item.Category = dr["Category"].ToString();

                item.IsLastNoteInternal = dr["IsLastNoteInternal"].ToString();
                item.TicketSource = dr["TicketSource"].ToString();
                item.AgentEmail = dr["AgentEmail"].ToString();
                item.ManagerEmail = dr["ManagerEmail"].ToString();
                item.AgentDBA = dr["AgentDBA"].ToString();
                item.ZID = dr["ZID"].ToString();
                item.Origin = Convert.ToInt32(dr["Origin"]);
                item.ParentID = DataLayer.Field2Str(dr["ParentID"]);

                if (dr["IsFeedBackRequired"] == DBNull.Value)
                {
                    item.IsFeedBackRequired = false;
                }
                else if (dr["IsFeedBackRequired"].ToString().ToLower() == "true")
                {
                    item.IsFeedBackRequired = true;
                }
                else
                {
                    item.IsFeedBackRequired = false;
                }

                item.IsAgentEmailReq = DataLayer.Field2Bool(dr["IsAgentEmailReq"]);
                item.AgentSubmittedBy = dr["AgentSubmittedBy"].ToString();

                item.UserCreatedUserUID = dr["UserCreatedUserUID"].ToString();
                item.PrivateLabelUID = dr["PrivateLabelUID"].ToString();

                item.ReplyToEmail = CommonUtility.Util.if_s(dr["ReplyToEmail"]);

                item.MerchantID = dr["MerchantID"].ToString();
                item.Bank = dr["Bank"].ToString();

                if (!dr["DueDate"].ToString().Equals(string.Empty))
                    item.DueDate = Convert.ToDateTime(dr["DueDate"].ToString());

                item.TimeSpent = DataLayer.Field2Int(dr["TimeSpent"]);
                item.Tags = dr["Tags"].ToString();
                item.AttentionReq = DataLayer.Field2Bool(dr["AttentionReq"]);
                item.RepeatCallIndicator = DataLayer.Field2Int(dr["RepeatCallIndicator"]);
                item.InquiryCode = Convert.ToInt32(dr["InquiryCode"]);

                if (dr["IsFTMerchant"] == DBNull.Value)
                {
                    item.IsFTMerchant = false;
                }
                else if (dr["IsFTMerchant"].ToString().ToLower() == "true")
                {
                    item.IsFTMerchant = true;
                }
                else
                {
                    item.IsFTMerchant = false;
                }

                item.IsFTEmailReq = DataLayer.Field2Bool(dr["IsFTEmailReq"]);
                item.FTEmail = dr["FTEmail"].ToString();
                item.AgentTypeUID = DataLayer.Field2Str(dr["AgentTypeUID"].ToString());

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public List<UserFilter> GetUserTicketFilter(string userUID)
        {
            List<UserFilter> userfilters = new List<UserFilter>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUserTicketFilter";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserUID", userUID);

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    UserFilter uf = new UserFilter()
                    {
                        AssignedRoles = dr["UserRoles"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        UserID = CommonUtility.Util.if_i(dr["UserID"], 0),
                        Filtered = CommonUtility.Util.if_b(dr["Filtered"], false)
                    };

                    userfilters.Add(uf);
                }

                dr.Close();
            }

            return userfilters;
        }

        public void UpdateUserTicketFilter(string userID, string userFilterIds)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserTicketFilter";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@UserFilterID", userFilterIds);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet BulkAssignTickets(string ticketIds, string username, string assignto)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_BulkAssignTickets";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("TicketIds", ticketIds);
            cmd.Parameters.Add("@UserName", username);
            cmd.Parameters.Add("@UserID", assignto);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;

        }

        public DataTable GetTicketAccessHistory(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTicketAccessHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        public int InsertTicketAccessHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTicketAccessHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            
            DataLayer.AppendParamters(cmd, prms);
            
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;
            
        }

        public DataTable GetTicketTemplates(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTicketTemplates";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }
        
        public bool TicketTemplateNameExists(string TicketTemplateName,int TicketTemplateID)
        {
            bool exist = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckExistingTicketTemplate";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TicketTemplateName", TicketTemplateName);

            if(TicketTemplateID > 0)
                cmd.Parameters.AddWithValue("@TicketTemplateID", TicketTemplateID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    exist = DataLayer.Field2Bool(rdr["TitleExists"]);
                }

                rdr.Close();
            }

            return exist;
        }

        public int UpdateTicketTemplate(TicketTemplate ticketTemp)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTicketTemplate";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@TicketTemplateID", ticketTemp.TicketTemplateID);
            prms.Add("@TicketTemplateName", ticketTemp.TicketTemplateName);
            prms.Add("@Description", ticketTemp.Description);
            prms.Add("@DepartmentID", ticketTemp.DepartmentID);
            prms.Add("@CategoryID", ticketTemp.CategoryID);
            prms.Add("@SubCategoryID", ticketTemp.SubCategoryID);
            prms.Add("@DueDays", ticketTemp.DueDays);
            prms.Add("@OfficeID", ticketTemp.OfficeID);
            prms.Add("@Issue", ticketTemp.Issue);
            prms.Add("@IsActive", ticketTemp.IsActive);
            prms.Add("@UserUpdated", ticketTemp.UserUpdated);
            
            DataLayer.AppendParamters(cmd, prms);
            
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            
            return intRows;
        }

        public void InsertTicketTemplate(TicketTemplate ticketTemp)
        {            
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTicketTemplate";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@TicketTemplateName", ticketTemp.TicketTemplateName);
            prms.Add("@Description", ticketTemp.Description);
            prms.Add("@DepartmentID", ticketTemp.DepartmentID);
            prms.Add("@CategoryID", ticketTemp.CategoryID);
            prms.Add("@SubCategoryID", ticketTemp.SubCategoryID);
            prms.Add("@DueDays", ticketTemp.DueDays);
            prms.Add("@OfficeID", ticketTemp.OfficeID);
            prms.Add("@Issue", ticketTemp.Issue);
            prms.Add("@IsActive", ticketTemp.IsActive);
            prms.Add("@UserCreated", ticketTemp.UserCreated);

            SqlParameter prm = new SqlParameter("@TicketTemplateID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                ticketTemp.TicketTemplateID = CommonUtility.Util.if_i(cmd.Parameters["@TicketTemplateID"].Value,0);
            }
            else
            {
                ticketTemp.TicketTemplateID = 0;
            }
        }

        public TicketTemplate GetTicketTemplate(Hashtable prms, TimeZones usrTimeZone)
        {
            IList<TicketTemplate> list = this.GetTicketTemplates(prms, usrTimeZone);
            prms.Clear();

            if (list.Count > 0)
            {                
                return list[0];
            }
             
            return null;
        }

        public IList<TicketTemplate> GetTicketTemplates(Hashtable prms, TimeZones usrTimeZone)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "dbo.sp_SelectTicketTemplates";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<TicketTemplate> list = new List<TicketTemplate>();
            TicketTemplate item = null;
            DateTime dt;
            while (dr.Read())
            {
                item = new TicketTemplate();
                item.TicketTemplateID = CommonUtility.Util.if_i(dr["TicketTemplateID"],0);
                item.TicketTemplateName = dr["TicketTemplateName"].ToString();
                item.Description = dr["Description"].ToString();
                item.Issue = dr["Issue"].ToString();
                item.DepartmentID = CommonUtility.Util.if_i(dr["DepartmentID"], 0);
                item.CategoryID = CommonUtility.Util.if_i(dr["CategoryID"], 0);
                item.SubCategoryID = CommonUtility.Util.if_i(dr["SubCategoryID"], 0);
                item.DueDays = CommonUtility.Util.if_i(dr["DueDays"], 0);
                item.OfficeID = CommonUtility.Util.if_i(dr["OfficeID"], 0);
                item.IsActive = CommonUtility.Util.if_b(dr["IsActive"], false);
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserUpdated = dr["UserUpdated"].ToString();
                if (DateTime.TryParse(dr["DateCreated"].ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        item.DateCreated = dt.ConvertPSTToUserTime(usrTimeZone);
                    }
                    else
                    {
                        item.DateCreated = dt;
                    }

                    item.DateCreatedUTC = dt.ConvertPSTToUserTime(TimeZones.UTC);
                }

                if (DateTime.TryParse(dr["DateUpdated"].ToString(), out dt))
                {
                    if (usrTimeZone != TimeZones.NoTimeZone)
                    {
                        item.DateUpdated = dt.ConvertPSTToUserTime(usrTimeZone);
                    }
                    else
                    {
                        item.DateUpdated = dt;
                    }

                    item.DateUpdatedUTC = dt.ConvertPSTToUserTime(TimeZones.UTC);
                }

                list.Add(item);
            }

            dr.Close();

            return list;
        }
        
        public void CopyTicketNotesandDocs(string CopyTicketUID, string CurrrentTicketUID, int copyItem)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CopyTicketNotesandDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@CopyTicketUID", CopyTicketUID);
            prms.Add("@CurrrentTicketUID", CurrrentTicketUID);
            prms.Add("@CopyItemID", copyItem);

            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }


        public bool GMATicketValidationCheck(User ObjUser, Ticket ObjTicket)
        {

                         bool Validation = true;
                        List<bool> ListCheck = new List<bool>();

                       PaymentXP.DataObjects.DataMerchantApp ObjDataMerchantApp = new DataMerchantApp();
                      List<int> AdditionalofficeAccess = ObjDataMerchantApp.GetMerchantOfficeAccess(ObjTicket.ZID);

                      if (AdditionalofficeAccess.Count == 0)
                      {
                          AdditionalofficeAccess.Add(ObjTicket.OfficeID);

                      }

                    List<CommonUtility.Util.Offices> MerchantOfficeSearch = new List<CommonUtility.Util.Offices>();
                    foreach (int loop in AdditionalofficeAccess)
                    {
                        MerchantOfficeSearch.Add((CommonUtility.Util.Offices)loop);

                    }          
                        
                    if (ObjUser.OfficeAccess.Count > 0)
                    {
                        foreach (Office objUserOffice in ObjUser.OfficeAccess)
                        {

                            if ((!(objUserOffice.OfficeID == (int)(CommonUtility.Util.Offices.LosAngeles)) &&
                                   (((CommonUtility.Util.Offices)ObjTicket.OfficeID).Equals(CommonUtility.Util.Offices.LosAngeles)))

                                      && (MerchantOfficeSearch.Find(x => x.Equals((CommonUtility.Util.Offices)objUserOffice.OfficeID)) == 0)
                                   )
                            {
                                ListCheck.Add(false);
                            }
                        }
                        if (ListCheck.Count == ObjUser.OfficeAccess.Count)
                        {
                            Validation = false;
                        }
                    }
                    else
                    {
                        if ((!((int)(ObjUser.Office) == (int)(CommonUtility.Util.Offices.LosAngeles)) &&
                                  (((CommonUtility.Util.Offices)ObjTicket.OfficeID).Equals(CommonUtility.Util.Offices.LosAngeles)))

                                     && (MerchantOfficeSearch.Find(x => x.Equals(ObjUser.Office)) == 0)
                                  )
                        {
                            Validation = false;
                        }


                    }
                     return Validation;

                    }

        #region QA Ticket Errors

        public void InsertQATicketErrors(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertQATicketErrors";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public void UpdateQATicketErrors(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateQATicketErrors";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }
        public void DeleteQATicketErrors(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteQATicketErrors";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public QATicketErrors GetQATicketErrorDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchQATicketErrorsDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());


            QATicketErrors item = null;
            if (dr.HasRows)
            {
                dr.Read();
                item = new QATicketErrors();
                item.QATicketErrorID = DataLayer.Field2Int(dr["QATicketErrorID"]);
                item.ZID = DataLayer.Field2Int(dr["ZID"]);
                item.TicketID = DataLayer.Field2Int(dr["TicketID"]);
                item.Rep = DataLayer.Field2Str(dr["Rep"]);
                item.Category = DataLayer.Field2Str(dr["Category"]);
                item.SubCategory = DataLayer.Field2Str(dr["SubCategory"]);
                item.Description = DataLayer.Field2Str(dr["Description"]);
                item.DateErrorFound = DataLayer.Field2Date(dr["DateErrorFound"]);
                item.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                item.IsEnabled = DataLayer.Field2Bool(dr["IsEnabled"]);
                item.UserCreated = DataLayer.Field2Str(dr["UserCreated"]);
                item.UserUpdated = DataLayer.Field2Str(dr["UserUpdated"]);
                item.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
            }
            dr.Close();
            return item;
        }

           #endregion

            }
}
