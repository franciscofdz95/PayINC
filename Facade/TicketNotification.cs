using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections;
using System.Linq;
using CommonUtility;
using PaymentXP.BusinessObjects.Notify;
using System.Web;
using System.Data;
using System.Diagnostics;
using System.Configuration;
using System.Dynamic;

namespace PaymentXP.Facade
{
    public class TicketNotification
    {
        public static string GLOBAL_BCC = Constants.RELATIONSHIP_MANAGEMENT_EMAIL;


        #region PUBLIC

        //Over loading this method for backward compatibility. This method will still be used on portals other than Zeus.
        // emailMerchant will be false to teh main method, when a ticket is created from PXP/Insight.
        public static void NewTicketCreated(string TicketUID, bool emailAgent, string userOffice = null)
        {
            NewTicketCreated(TicketUID, emailAgent, false, string.Empty, userOffice);
        }

        //emailMerchant will be used to determine if the new ticket notification needs to be sent to Merchant.
        public static void NewTicketCreated(string TicketUID, bool emailAgent, bool emailMerchant)
        {
            NewTicketCreated(TicketUID, emailAgent, emailMerchant, string.Empty);
        }

        public static void TicketNoteCreated(string TicketUID, string TicketNote, bool AlertAgent, bool AlertInternal)
        {
            TicketNotification.TicketNoteCreated(TicketUID, TicketNote, AlertAgent, AlertInternal, false);
        }

        public static void TicketNoteCreated(string TicketUID, string TicketNote, bool AlertAgent, bool AlertInternal, bool AlertMerchant, bool IsGMAAgent = false)
        {
            TicketNotification.TicketNoteCreated(TicketUID, TicketNote, AlertAgent, AlertInternal, AlertMerchant, string.Empty, false, IsGMAAgent);
        }

        public static void TicketClosed(string TicketUID, bool emailAgent)
        {
            TicketClosed(TicketUID, emailAgent, string.Empty);
        }

        public static void TicketAssignment(string TicketUID)
        {
            TicketAssignment(TicketUID, string.Empty);
        }

        public static void TicketReOpened(string TicketUID, bool emailAgent)
        {
            TicketReOpened(TicketUID, emailAgent, string.Empty);
        }

        // emailMerchant is added here as we have a requirement 6571. The basic purpose of adding this is to 
        // allow users to notify Agent or Merchant about the ticket creation when the source is internal,
        // and users want to notify the customer about the work. 
        public static void NewTicketCreated(string TicketUID, bool emailAgent, bool emailMerchant, string FTEmail, string office = null)
        {
            List<string> liEmail = new List<string>();

            // get ticket by TicketUID
            Ticket t = TicketNotification.GetTicket(TicketUID);

            if (t == null)
            {
                return;
            }

            // figure the agent's email address related to this ticket.
            string agent_email = "";
            string merchant_email = "";
            string paymentxp_email = "";
            // The below names of the parameters look similar but they are different and are used only when the source is internal.
            string agentEmail = ""; // used when ticket source is m,x,i 
            string merchantEmail = ""; // used when ticket source is internal

            // only send email to agent if ticket source is agent
            if (t.TicketSource == "a")
            {
                agent_email = TicketNotification.DetermineAgentEmailOfTicket(t);
            }
            else if (t.TicketSource == "m")
            {
                merchant_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }
            else if (t.TicketSource == "x")
            {
                paymentxp_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }

            // figure out the internal agent who's supposed to work on this ticket. (if none, then department)
            string internal_email = TicketNotification.DetermineInternalEmail(t);

            if (emailAgent && t.TicketSource != "a")
                agentEmail = TicketNotification.DetermineAgentEmailOfTicket(t);
            if (emailMerchant && t.TicketSource != "m")
                merchantEmail = TicketNotification.DetermineMerchantEmailOfTicket(t);


            // for debugging
            DebugEmail(ref internal_email, ref agent_email, ref merchant_email, ref paymentxp_email);

            string body = "";

            // setup our values and fill our template.
            CommonUtility.Template objTemplate = new CommonUtility.Template();
            Dictionary<string, string> di = new Dictionary<string, string>();

            di = TicketNotification.GetTemplateInfo(t);

           
            string subject = di["pl_CompanyName"] + ": New Ticket Created #" + t.TicketID;

            // send to agent
            if (agent_email != "")
            {
                TicketNotification.SendAgentTicketNotification(NotificationType.AgentTicketCreated, t, agent_email, "", "");
            }
            if (!string.IsNullOrEmpty(agentEmail))
            {
                TicketNotification.SendAgentTicketNotification(NotificationType.AgentTicketCreated, t, agentEmail, "", "");
            }

            if (!string.IsNullOrEmpty(merchantEmail))
            {
                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketCreated, t, merchantEmail, "", "");
            }

            //send to merchant
            //Do not bcc the partner about Ticket creation. This may be relooked (Sedavelli)
            if (merchant_email != "")
            {
                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketCreated, t, merchant_email, "", "");
            }

            // send to paymentxp
            if (paymentxp_email != "")
            {
                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketCreated, t, paymentxp_email, "", "");
            }

            // New Rule, if an agent creates a ticket, we notify mboucher and jantoine about it.
            if (agent_email != "")
            {
                if (t.DepartmentID == "7" && office == CommonUtility.Util.Offices.LosAngeles.ToString() ) //send ticket email to risk department of GMA 
                {
                    internal_email += ";" + Constants.RISK_EMAIL_GMA + ";";
                }
                else
                {
                    internal_email += ";" + Constants.RELATIONSHIP_MANAGEMENT_EMAIL + ";";
                }
            }

            // send to department or userid
            TicketNotification.GetSingleEmails(liEmail, internal_email);

            objTemplate.getTemplateAndFill_FromString(TEMPLATE_NEW_TICKET_INTERNAL, di, ref body);

            if (FTEmail != string.Empty)
                liEmail.Add(FTEmail);

            foreach (string email in liEmail)
            {
                //Do not bcc the partner about Ticket creation. This may be relooked(Sedavelli)
                MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], email, "", "", new Hashtable(), "", "");
                agentEmail = "";
            }
        }

        private static List<Ticket> CreateTicketsFromTable(DataTable dt)
        {
            List<Ticket> Tickets = new List<Ticket>();

            foreach (DataRow dr in dt.Rows)
            {
                Ticket objTicket = new Ticket();

                objTicket.TicketUID = dr["TicketUID"].ToString();
                objTicket.TicketID = dr["TicketID"].ToString();
                objTicket.AgentUID = dr["AgentUID"].ToString();
                objTicket.CategoryID = dr["CategoryID"].ToString();
                objTicket.BusinessEmailAddress = dr["ContactEmail"].ToString();
                objTicket.BusinessContact = dr["ContactName"].ToString();
                objTicket.DepartmentID = dr["DepartmentID"].ToString();
                objTicket.MerchantAppUID = dr["MerchantUID"].ToString();
                objTicket.Problem = dr["Problem"].ToString();
                objTicket.Solution = dr["Solution"].ToString();
                objTicket.StatusID = dr["StatusUID"].ToString();
                objTicket.Status = dr["Status"].ToString();
                objTicket.UserCreated = dr["UserCreated"].ToString();
                objTicket.UserID = dr["UserUID"].ToString();
                objTicket.UserModified = dr["UserModified"].ToString();
                objTicket.BusinessDBAName = dr["DBAName"].ToString();
                objTicket.AgentFullName = dr["AgentFullName"].ToString();
                objTicket.Priority = dr["Priority"].ToString();
                objTicket.Department = dr["Department"].ToString();
                objTicket.Category = dr["Category"].ToString();
                objTicket.IsLastNoteInternal = dr["IsLastNoteInternal"].ToString();
                objTicket.TicketSource = dr["TicketSource"].ToString();
                objTicket.AgentEmail = dr["AgentEmail"].ToString();
                objTicket.ManagerEmail = dr["ManagerEmail"].ToString();
                objTicket.AgentDBA = dr["AgentDBA"].ToString();
                objTicket.ZID = dr["ZID"].ToString();
                objTicket.ParentID = DataLayer.Field2Str(dr["ParentID"]);
                if (dr["IsFeedBackRequired"] == DBNull.Value)
                {
                    objTicket.IsFeedBackRequired = false;
                }
                else if (dr["IsFeedBackRequired"].ToString().ToLower() == "true")
                {
                    objTicket.IsFeedBackRequired = true;
                }
                else
                {
                    objTicket.IsFeedBackRequired = false;
                }

                objTicket.IsAgentEmailReq = DataLayer.Field2Bool(dr["IsAgentEmailReq"]);
                objTicket.AgentSubmittedBy = dr["AgentSubmittedBy"].ToString();
                objTicket.UserCreatedUserUID = dr["UserCreatedUserUID"].ToString();
                objTicket.PrivateLabelUID = dr["PrivateLabelUID"].ToString();
                objTicket.ReplyToEmail = CommonUtility.Util.if_s(dr["ReplyToEmail"]);
                objTicket.MerchantID = dr["MerchantID"].ToString();
                objTicket.AttentionReq = DataLayer.Field2Bool(dr["AttentionReq"]);
                objTicket.OriginDept = dr["OriginDept"].ToString();
                //to do mark
                if (dr["IsFTMerchant"] == DBNull.Value)
                {
                    objTicket.IsFTMerchant = false;
                }
                else if (dr["IsFTMerchant"].ToString().ToLower() == "true")
                {
                    objTicket.IsFTMerchant = true;
                }
                else
                {
                    objTicket.IsFTMerchant = false;
                }
                objTicket.IsFTEmailReq = DataLayer.Field2Bool(dr["IsFTEmailReq"]);
                objTicket.FTEmail = dr["FTEmail"].ToString();
                objTicket.AgentTypeUID = DataLayer.Field2Str(dr["AgentTypeUID"].ToString());
                objTicket.MerchantFMAID = CommonUtility.Util.if_l(dr["FMAID"].ToString(), 0);
                objTicket.OfficeID = CommonUtility.Util.if_i(dr["OfficeID"], 0);

                Tickets.Add(objTicket);
            }

            return Tickets;
        }

        private static List<TicketNotes> GetNotesFromTable(string TicketID, DataTable dt, ref List<TicketNotes> notes)
        {

            if (notes.Count == 0)
            {
                foreach (DataRow dr in dt.Rows)
                {

                    TicketNotes item = new TicketNotes();
                    item = new TicketNotes();
                    item.TicketNotesUID = dr["UID"].ToString();
                    item.TicketID = dr["TicketID"].ToString();
                    item.TicketNotesID = dr["TicketNoteID"].ToString();
                    item.Description = dr["Description"].ToString();
                    item.DateCreated = Convert.ToDateTime(dr["DateCreated"]);
                    item.UserCreated = dr["UserCreated"].ToString();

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

                    notes.Add(item);
                }

            }

            return notes.Where(o => Convert.ToInt32(o.TicketID) == Convert.ToInt32(TicketID)).ToList<TicketNotes>();

        }


        public static void TicketNoteCreated(string TicketUID, string TicketNote, bool AlertAgent, bool AlertInternal, bool AlertMerchant, string FTEmail, bool AlertSender, bool IsGMAAgent=false)
        {
            List<string> liEmail = new List<string>();
            //This is to ensure that we always pass only decoded html content to the email so that the browser renders it properly.
            TicketNote = HttpContext.Current.Server.HtmlDecode(TicketNote);
            // get ticket by TicketUID
            Ticket t = TicketNotification.GetTicket(TicketUID);

            if (t == null)
            {
                return;
            }

            // figure the agent's email address related to this ticket.
            string agent_email = "";
            string merchant_email = "";
            string paymentxp_email = "";
            string sender_emails = "";

            // only send email to agent if ticket source is agent
            if (t.TicketSource == "a")
            {
                agent_email = TicketNotification.DetermineAgentEmailOfTicket(t);
            }
            else if (IsGMAAgent && t.TicketSource == "i")
            {
                agent_email = TicketNotification.DetermineAgentEmailOfTicket(t);
            }
            else if (t.TicketSource == "m")
            {
                merchant_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }
            else if (t.TicketSource == "x")
            {
                paymentxp_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }

            if (agent_email == "" && AlertAgent)
            {
                agent_email = TicketNotification.DetermineAgentEmailOfTicket(t);
            }

            if (merchant_email == "" && AlertMerchant)
            {
                merchant_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }

            if (AlertSender)
            {
                sender_emails = t.EmailOutToEmail;
            }

            // figure out the internal agent who's supposed to work on this ticket. (if none, then department)
            string internal_email = TicketNotification.DetermineInternalEmail(t);

            // for debugging
            DebugEmail(ref internal_email, ref agent_email, ref merchant_email, ref paymentxp_email);


            string subject = "";
            string body = "";

            // setup our values and fill our template.
            CommonUtility.Template objTemplate = new CommonUtility.Template();
            Dictionary<string, string> di = new Dictionary<string, string>();

            if (AlertInternal)
            {
                di = TicketNotification.GetTemplateInfo(t.Clone());
                di.Add("ticketnote", TicketNote);
                // note added, send to associiated user. if no user is set, then sends to department
                TicketNotification.GetSingleEmails(liEmail, internal_email);

                subject = String.Format("{1}: Note added to Ticket #{0}", t.TicketID, di["pl_CompanyName"]);
                objTemplate.getTemplateAndFill_FromString(TEMPLATE_NOTE_ADDED_INTERNAL, di, ref body);

                if (FTEmail != string.Empty)
                    liEmail.Add(FTEmail);

                foreach (string email in liEmail)
                {
                    MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], email, "", "", new Hashtable(), "", "");
                }
            }


            if (AlertAgent && agent_email != "")
            {
                // send to agent
                Ticket tmpNotifyTicket = t.Clone();
                tmpNotifyTicket.TicketNotes = tmpNotifyTicket.TicketNotes.Where(x => x.ViewAgent.Equals(true)).ToList();
                tmpNotifyTicket.TicketNotes.ToList().ForEach(i => { if (i.IsInternal.Equals("1")) { i.UserCreated = "Meritus"; } });

                TicketNotification.SendAgentTicketNotification(NotificationType.AgentTicketNoteAdded, tmpNotifyTicket, agent_email, "", TicketNote);

            }

            if (AlertMerchant && merchant_email != "")
            {
                // send to merchant
                Ticket tmpNotifyTicket = t.Clone();
                tmpNotifyTicket.TicketNotes = tmpNotifyTicket.TicketNotes.Where(x => x.ViewMerchant.Equals(true)).ToList();
                tmpNotifyTicket.TicketNotes.ToList().ForEach(i => { if (i.IsInternal.Equals("1")) { i.UserCreated = "Meritus"; } });

                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketNoteAdded, tmpNotifyTicket, merchant_email, "", TicketNote);
            }

            if (AlertMerchant && paymentxp_email != "")
            {
                // send to merchant
                Ticket tmpNotifyTicket = t.Clone();
                tmpNotifyTicket.TicketNotes = tmpNotifyTicket.TicketNotes.Where(x => x.ViewMerchant.Equals(true)).ToList();
                tmpNotifyTicket.TicketNotes.ToList().ForEach(i => { if (i.IsInternal.Equals("1")) { i.UserCreated = "Meritus"; } });

                di = TicketNotification.GetTemplateInfo(tmpNotifyTicket);
                di.Add("ticketnote", TicketNote);
                subject = String.Format("{1}: Attention Required: Note added to Ticket #{0}", t.TicketID, di["pl_CompanyName"]);
                objTemplate.getTemplateAndFill_FromString(TEMPLATE_NOTE_ADDED_PAYMENTXP, di, ref body);
                MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], paymentxp_email, "", "", new Hashtable(), "", "");
            }

            if (AlertSender && sender_emails != "")
            {
                List<string> liSenderEmail = new List<string>();

                Ticket tmpNotifyTicket = t.Clone();
                tmpNotifyTicket.TicketNotes = tmpNotifyTicket.TicketNotes.Where(x => x.ViewSender.Equals(true)).ToList();
                tmpNotifyTicket.TicketNotes.ToList().ForEach(i => { if (i.IsInternal.Equals("1")) { i.UserCreated = "System"; } });
                di = TicketNotification.GetTemplateInfo(tmpNotifyTicket);
                di.Add("ticketnote", TicketNote);
                // note added, send to associiated user. if no user is set, then sends to department
                TicketNotification.GetSingleEmails(liSenderEmail, sender_emails);

                //Space here after TicketID is important as this will have an impact on response emails on Scavneger.
                //The Scavenger parses the Subject and requires a space to add a note to existing ticket. Else it would create a new ticket.
                subject = String.Format("TICKET{0} -Note Added", t.TicketID);
                objTemplate.getTemplateAndFill_FromString(TEMPLATE_NOTE_ADDED_SCAVENGER, di, ref body);

                foreach (string email in liSenderEmail)
                {
                    MerchantFacade.SendEmail(subject, "", body.Replace("\n", "<br/>"), t.EmailOutFromEmail, email, t.EmailOutCCEmail, "", new Hashtable(), "", "");
                }

            }
        }

        private static void SendScavengerTicketNotification(NotificationType notificationType, string sender_emails, string TicketNote)
        {
            throw new NotImplementedException();
        }

        public static void TicketClosed(string TicketUID, bool emailAgent, string FTEmail)
        {
            List<string> liEmail = new List<string>();

            // get ticket by TicketUID
            Ticket t = TicketNotification.GetTicket(TicketUID);

            if (t == null)
            {
                return;
            }

            // figure the agent's email address related to this ticket.
            string agent_email = "";
            string merchant_email = "";
            string paymentxp_email = "";
            string AgentEmail = "";

            // only send email to agent if ticket source is agent
            if (t.TicketSource == "a")
            {
                agent_email = TicketNotification.DetermineAgentEmailOfTicket(t);
            }
            else if (t.TicketSource == "m")
            {
                merchant_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }
            else if (t.TicketSource == "x")
            {
                paymentxp_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }

            // figure out the internal agent who's supposed to work on this ticket. (if none, then department)
            string internal_email = TicketNotification.DetermineInternalEmail(t);

            if (emailAgent && t.TicketSource != "a")
                AgentEmail = TicketNotification.DetermineAgentEmailOfTicket(t);

            // for debugging
            DebugEmail(ref internal_email, ref agent_email, ref merchant_email, ref paymentxp_email);

            string body = "";

            // setup our values and fill our template.
            CommonUtility.Template objTemplate = new CommonUtility.Template();
            Dictionary<string, string> di = new Dictionary<string, string>();

            di = TicketNotification.GetTemplateInfo(t);

            string subject = String.Format("{1}: Ticket #{0} has been closed", t.TicketID, di["pl_CompanyName"]);

            if (agent_email != "")
            {
                //send to agent
                TicketNotification.SendAgentTicketNotification(NotificationType.AgentTicketClosed, t, agent_email, "", "");
            }

            if (merchant_email != "")
            {
                //send to merchant
                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketClosed, t, merchant_email, AgentEmail, "");
            }

            if (paymentxp_email != "")
            {
                // send to merchant
                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketClosed, t, paymentxp_email, AgentEmail, "");
                
            }

            // on ticket closed, send email to user and department.
            TicketNotification.GetSingleEmails(liEmail, internal_email);
            TicketNotification.GetSingleEmails(liEmail, t.ManagerEmail);

            // always send email to interal agent who originally created the ticket
            DataUser dataU = DataAccess.DataUserDao;
            IList<User> list = new List<User>();
            Hashtable htprms = new Hashtable();
            htprms.Add("@UserName", t.UserCreated);
            list = dataU.GetUsers(htprms);

            if (list != null
                    && list.Count > 0
                    && list[0].IsInternal == true
                    && list[0].Email.Trim() != string.Empty)
            {
                TicketNotification.GetSingleEmails(liEmail, list[0].Email);
            }

            objTemplate.getTemplateAndFill_FromString(TEMPLATE_TICKET_CLOSED_INTERNAL, di, ref body);

            if (FTEmail != string.Empty)
                liEmail.Add(FTEmail);

            foreach (string email in liEmail)
            {
                MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], email, "", AgentEmail, new Hashtable(), "", "");
                AgentEmail = "";
            }

        }

        public static void TicketAssignment(string TicketUID, string FTEmail)
        {
            List<string> liEmail = new List<string>();

            string BCC = GLOBAL_BCC;

            // get ticket by TicketUID
            Ticket t = TicketNotification.GetTicket(TicketUID);

            if (t == null)
            {
                return;
            }

            // figure out the internal agent who's supposed to work on this ticket. (if none, then department)
            User objU = new User();
            string internal_email = TicketNotification.DetermineInternalEmail(t, ref objU);

            //previously email was sent to only assigned user but now the usercreated is also included
            IList<User> obj = new List<User>();
            internal_email = TicketNotification.DetermineInternalEmails(t, ref obj);

            // for debugging
            string agent_email = "";
            string merchant_email = "";
            string paymentxp_email = "";

            DebugEmail(ref internal_email, ref agent_email, ref merchant_email, ref paymentxp_email);

            string body = "";

            // setup our values and fill our template.
            CommonUtility.Template objTemplate = new CommonUtility.Template();
            Dictionary<string, string> di = new Dictionary<string, string>();

            di = TicketNotification.GetTemplateInfo(t);
            di.Add("userfullname", String.Format("{0} {1}", objU.FirstName, objU.LastName));

            string subject = String.Format("{3}: Ticket #{0} has been assigned to {1} {2}", t.TicketID, objU.FirstName, objU.LastName, di["pl_CompanyName"]);

            // on ticket assignment or pending, send email to agent involved.
            TicketNotification.GetSingleEmails(liEmail, internal_email);

            objTemplate.getTemplateAndFill_FromString(TEMPLATE_TICKET_ASSIGNED_INTERNAL, di, ref body);

            if (FTEmail != string.Empty)
                liEmail.Add(FTEmail);

            foreach (string email in liEmail)
            {
                MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], email, "", "", new Hashtable(), "", "");
            }

        }

        public static void TicketReOpened(string TicketUID, bool emailAgent, string FTEmail)
        {
            List<string> liEmail = new List<string>();

            // get ticket by TicketUID
            Ticket t = TicketNotification.GetTicket(TicketUID);

            if (t == null)
            {
                return;
            }

            string BCC = GLOBAL_BCC;

            // figure the agent's email address related to this ticket.
            string agent_email = "";
            string merchant_email = "";
            string paymentxp_email = "";
            string agentEmail = "";

            // only send email to agent if ticket source is agent
            if (t.TicketSource == "a")
            {
                agent_email = TicketNotification.DetermineAgentEmailOfTicket(t);
            }
            else if (t.TicketSource == "m")
            {
                merchant_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }
            else if (t.TicketSource == "x")
            {
                paymentxp_email = TicketNotification.DetermineMerchantEmailOfTicket(t);
            }

            // figure out the internal agent who's supposed to work on this ticket. (if none, then department)
            string internal_email = TicketNotification.DetermineInternalEmail(t);

            if (emailAgent && t.TicketSource != "a")
                agentEmail = TicketNotification.DetermineAgentEmailOfTicket(t);

            // for debugging
            DebugEmail(ref internal_email, ref agent_email, ref merchant_email, ref paymentxp_email);

            string body = "";

            // setup our values and fill our template.
            CommonUtility.Template objTemplate = new CommonUtility.Template();
            Dictionary<string, string> di = new Dictionary<string, string>();

            di = TicketNotification.GetTemplateInfo(t);

            string subject = di["pl_CompanyName"] + ": Ticket #" + t.TicketID + " Has Been Reopened";

            if (agent_email != "")
            {
                //send to agent
                TicketNotification.SendAgentTicketNotification(NotificationType.AgentTicketReopned, t, agent_email, "", "");
            }

            if (merchant_email != "")
            {
                //send to merchant
                TicketNotification.SendMerchantTicketNotification(NotificationType.MerchantTicketReopened, t, merchant_email, agentEmail, "");
            }

            if (paymentxp_email != "")
            {
                // send to merchant
                objTemplate.getTemplateAndFill_FromString(TEMPLATE_TICKET_REOPENED_PAYMENTXP, di, ref body);
                MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], paymentxp_email, "", agentEmail, new Hashtable(), "", "");
            }

            objTemplate.getTemplateAndFill_FromString(TEMPLATE_TICKET_REOPENED_INTERNAL, di, ref body);

            // on ticket repoen, send email to managers and assigned agent.
            TicketNotification.GetSingleEmails(liEmail, internal_email);
            TicketNotification.GetSingleEmails(liEmail, t.ManagerEmail);

            if (FTEmail != string.Empty)
                liEmail.Add(FTEmail);

            foreach (string email in liEmail)
            {
                MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], email, "", agentEmail, new Hashtable(), "", "");
                agentEmail = "";
            }

        }

        #endregion

        #region PRIVATE

        private static List<string> GetSingleEmails(List<string> li, string email_list)
        {
            if (li != null)
            {
                string[] arr = email_list.Split(new char[] { ';' });

                foreach (string email in arr)
                {
                    string clean = email.Trim();

                    if (clean != "" && CommonUtility.Util.IsValidEmail(clean) && !li.Contains(clean))
                    {
                        li.Add(clean);
                    }
                }
            }

            return li;
        }

        private static Dictionary<string, string> GetTemplateInfo(Ticket t)
        {
            Dictionary<string, string> di = new Dictionary<string, string>();

            di.Add("ticketid", t.TicketID);
            di.Add("ticketsource", TicketNotification.GetTicketSourceText(t.TicketSource));
            di.Add("datecreated", DateTime.Today.ToString("MM/dd/yyyy"));
            di.Add("agentfullname", t.AgentFullName);
            di.Add("status", t.Status);
            di.Add("department", t.Department);
            di.Add("category", t.Category);
            di.Add("businessdbaname", t.BusinessDBAName);
            di.Add("problem", CommonUtility.Formatting.nl2br(t.Problem));
            di.Add("solution", t.Solution);
            di.Add("agentdba", t.AgentDBA);
            string originalPath = ConfigurationManager.AppSettings["InternalEmail_ZeusURL"];
            di.Add("zeusticketurl", originalPath + "/SecureTicketForms/frmTicketDetail.aspx?TicketUID=" + t.TicketUID + "&Adding=false");

            if (t.TicketNotes != null && t.TicketNotes.Count > 0)
            {
                StringBuilder notesList = new StringBuilder();
                notesList.Append("<p><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>");
                int j = 1;
                for (int i = 0; i < t.TicketNotes.Count; i++)
                {
                    notesList.Append(Convert.ToString(j++));
                    notesList.Append(": ");
                    notesList.Append(t.TicketNotes[i].UserCreated);
                    notesList.Append(" (");
                    notesList.Append(t.TicketNotes[i].DateCreated);
                    notesList.Append(" PST ) says... <br>");
                    notesList.Append(t.TicketNotes[i].Description);
                    notesList.Append("<br><br>");
                }

                notesList.Append("</span></p>");
                di.Add("notes", notesList.ToString());
            }

            if (t.AgentSubmittedBy.Trim() != "")
            {
                di.Add("html_agentsubmittedby", "<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Submitted By:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> " + t.AgentSubmittedBy + "</span><br><br>");
            }

            string base_url = "";

            if (!string.IsNullOrEmpty(t.PrivateLabelUID))
            {
                PrivateLabel objPL = DataAccess.DataMerchantAppDao.GetPrivateLabel(t.PrivateLabelUID);

                // TODO: NOTE: i assume the protocal for all these private labels is https.

                di.Add("pl_CompanyName", objPL.PLCompanyName);
                di.Add("pl_MerchantPortalURL", "https://" + objPL.MerchantPortalUrl);
                di.Add("pl_AgentPortalURL", "https://" + objPL.AgentPortalUrl);
                di.Add("pl_VTURL", "https://" + objPL.VTURL);

                di.Add("pl_Phone", objPL.PLPhone);
                di.Add("ReplyToEmail", objPL.PLEmail);
            }
            else
            {
                di.Add("pl_CompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                di.Add("pl_MerchantPortalURL",Constants.INSIGHT_URL);
                di.Add("pl_AgentPortalURL",Constants.APEX_URL);
                di.Add("pl_VTURL", Constants.PXP_URL);

                di.Add("pl_Phone", "888.851.7558");
                di.Add("ReplyToEmail", CommonUtility.Util.if_s(t.ReplyToEmail, Constants.CLIENT_SERVICE_EMAIL));
            }

            switch (t.TicketSource)
            {
                case "a":
                    base_url = string.Format("{0}/web/SecureTicketForms/frmTicketDetail.aspx?Adding=false&TicketID={1}", di["pl_AgentPortalURL"], t.TicketID.ToString());
                    break;

                case "x":
                    base_url = string.Format("{0}/FormTickets/frmTicketDetail.aspx?Adding=false&TicketID={1}", di["pl_VTURL"], t.TicketID.ToString());
                    break;

                case "m":
                    base_url = string.Format("{0}/web/SecureTicketForms/frmTicketDetail.aspx?Adding=false&TicketID={1}", di["pl_MerchantPortalURL"], t.TicketID.ToString());
                    break;

            }

            di.Add("ticketurl", "To review your ticket, go to: " + base_url);

            return di;
        }

        private static void DebugEmail(ref string internal_email, ref string agent_email, ref string merchant_email, ref string paymentxp_email)
        {
            // NOTES: PRODUCTION: make sure the body of this function is COMMENTED OUT!!!

            //string test_email = "stol@merituspayment.com";

            //internal_email = (!String.IsNullOrEmpty(internal_email)) ? test_email : String.Empty;
            //agent_email = (!String.IsNullOrEmpty(agent_email)) ? test_email : String.Empty;
            //merchant_email = (!String.IsNullOrEmpty(merchant_email)) ? test_email : String.Empty;
            //paymentxp_email = (!String.IsNullOrEmpty(paymentxp_email)) ? test_email : String.Empty;
        }

        private static void SendMerchantTicketNotification(NotificationType emailNotificationID, Ticket ticket, string toEmail, string bcc, string ticketNote)
        {
            MerchantNotification notification = NotificationService.GetMerchantNotification(ticket.MerchantAppUID, emailNotificationID, ticket.PrivateLabelUID);

            TicketNotification.SetTicketNotification(notification, ticket, toEmail, bcc, ticketNote);
            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);

            if (notification.Brand == MerchantBrand.Optimal && string.IsNullOrWhiteSpace(ticket.PrivateLabelUID))
            {
                //Set CompanyHeader and CompanyFooter
                notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["OptimalLogoUrl"]);
                notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["OptimalWebsite"]));
                notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["OptimalFacebookUrl"]);
                notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["OptimalLinkedInUrl"]);
                notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["OptimalTwitterUrl"]);

                //override PL Company if brand is optimal and there is not private label assigned
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);

            }


            if (notification.Brand == MerchantBrand.Meritus && string.IsNullOrWhiteSpace(ticket.PrivateLabelUID))
            {
                //Set CompanyHeader and CompanyFooter
                notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
                notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
                notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
                notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
                notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);

                //override PL Company if brand is optimal and there is not private label assigned
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
            }

            //This is only for Optimal version of the private lable.
            if (ticket.PrivateLabelUID.ToUpper().Equals(PrivateLabel.PRIVATELABEL_OPTIMALPAYMENTS))
            {
                //Set CompanyHeader and CompanyFooter
                notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["OptimalLogoUrl"]);
                notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["OptimalWebsite"]));
                notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["OptimalFacebookUrl"]);
                notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["OptimalLinkedInUrl"]);
                notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["OptimalTwitterUrl"]);

                //override PL Company if brand is optimal and there is not private label assigned
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);

            }

            // Set Private label for GMA
            if (!string.IsNullOrWhiteSpace(ticket.PrivateLabelUID) && ticket.PrivateLabelUID.ToUpper().Equals(PrivateLabel.PRIVATELABEL_GMA))
            {
                notification.SetMessageParameter("CompanyHeader", notification.MessageParameters["ImagePath"].ToString() + "/" + notification.PrivateLabel.PLLogo);
                notification.SetMessageParameter("Website", notification.PrivateLabel.PLWebsite);
                notification.SetMessageParameter("FacebookLink", string.Empty);
                notification.SetMessageParameter("LinkedinLink", string.Empty);
                notification.SetMessageParameter("TwitterLink", string.Empty);

                //override PL Company if GMA Customer
                notification.SetMessageParameter("PLCompanyName", notification.PrivateLabel.PLCompanyName);
                notification.SetSubjectParameter("PLCompanyName", notification.PrivateLabel.PLCompanyName);
            }

            NotificationService.SendNotification(notification);
        }

        private static void SendAgentTicketNotification(NotificationType emailNotificationID, Ticket ticket, string toEmail, string bcc, string ticketNote)
        {
            AgentNotification notification = NotificationService.GetAgentNotification(ticket.AgentUID, emailNotificationID, ticket.PrivateLabelUID);

            TicketNotification.SetTicketNotification(notification, ticket, toEmail, bcc, ticketNote);

            if (ticket.AgentSubmittedBy.Trim() != "")
            {
                notification.SetMessageParameter("HTML_AgentSubmittedBy", "<p><b><span style='font-size:10.0pt;'>Submitted By:</span></b><span style='font-size:10.0pt;'> " + ticket.AgentSubmittedBy + "</span><br><br>");
            }
            notification.SetMessageParameter("ImagePath", Constants.APPXP_IMAGES);

            if (notification.Brand == MerchantBrand.Optimal)
            {
                //Set CompanyHeader and CompanyFooter

                notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["OptimalLogoUrl"]);
                notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["OptimalWebsite"]));
                notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["OptimalFacebookUrl"]);
                notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["OptimalLinkedInUrl"]);
                notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["OptimalTwitterUrl"]);

                //override PL Company if brand is optimal and there is not private label assigned
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["OptimalCompanyName"]);
                
            }


            if (notification.Brand == MerchantBrand.Meritus)
            {
                //Set CompanyHeader and CompanyFooter

                notification.SetMessageParameter("CompanyHeader", ResourceService.AppResources["MeritusLogoUrl"]);
                notification.SetMessageParameter("Website", string.Format("<b>{0}</b>", ResourceService.AppResources["MeritusWebsite"]));
                notification.SetMessageParameter("FacebookLink", ResourceService.AppResources["MeritusFacebookUrl"]);
                notification.SetMessageParameter("LinkedinLink", ResourceService.AppResources["MeritusLinkedInUrl"]);
                notification.SetMessageParameter("TwitterLink", ResourceService.AppResources["MeritusTwitterUrl"]);

                //override PL Company if brand is optimal and there is not private label assigned
                notification.SetMessageParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
                notification.SetSubjectParameter("PLCompanyName", ResourceService.AppResources["MeritusCompanyName"]);
            }

            // Set Private label for GMA 
            if (!string.IsNullOrWhiteSpace(ticket.PrivateLabelUID) && ticket.PrivateLabelUID.ToUpper().Equals(PrivateLabel.PRIVATELABEL_GMA))
            {
                notification.SetMessageParameter("CompanyHeader", notification.MessageParameters["ImagePath"].ToString() + "/" + notification.PrivateLabel.PLLogo);
                notification.SetMessageParameter("Website", notification.PrivateLabel.PLWebsite);
                notification.SetMessageParameter("FacebookLink", string.Empty);
                notification.SetMessageParameter("LinkedinLink", string.Empty);
                notification.SetMessageParameter("TwitterLink", string.Empty);

                //override PL Company if GMA Customer
                notification.SetMessageParameter("PLCompanyName", notification.PrivateLabel.PLCompanyName);
                notification.SetSubjectParameter("PLCompanyName", notification.PrivateLabel.PLCompanyName);
            }

            NotificationService.SendNotification(notification);
        }

        private static void SetTicketNotification(Notification notification, Ticket ticket, string toEmail, string bcc, string ticketNote)
        {
            string fromAddress = CommonUtility.Util.if_s(notification.PrivateLabel.PLEmail, ticket.ReplyToEmail);

            notification.AddRecipient(toEmail);
            notification.AddRecipient(bcc);
            notification.FromAddress = fromAddress;
           
            notification.SetMessageParameter(ticket);
            notification.SetMessageParameter(notification.PrivateLabel);
            notification.SetMessageParameter("DateCreated", DateTime.Today.ToString("MM/dd/yyyy"));
            notification.SetMessageParameter("ReplyToEmail", fromAddress);
            notification.SetMessageParameter("TicketNote", ticketNote);

            notification.SetSubjectParameter("TicketID", ticket.TicketID);

            if (ticket.TicketNotes.Count > 0)
            {
                StringBuilder notesList = new StringBuilder();
                notesList.Append("<p><span style='font-size:10.0pt;'>");
                int j = 1;

                for (int i = 0; i < ticket.TicketNotes.Count; i++)
                {
                    notesList.Append(Convert.ToString(j++));
                    notesList.Append(": ");
                    notesList.Append(ticket.TicketNotes[i].UserCreated);
                    notesList.Append(" (");
                    notesList.Append(ticket.TicketNotes[i].DateCreated);
                    notesList.Append(" PST ) says... <br>");
                    notesList.Append(ticket.TicketNotes[i].Description);
                    notesList.Append("<br><br>");
                }

                notesList.Append("</span></p>");

                notification.SetMessageParameter("Notes", notesList.ToString());
            }

            switch (ticket.TicketSource)
            {
                case "a":
                    notification.SetMessageParameter("TicketUrl", string.Format("To review your ticket go to:</br> {0}/web/SecureTicketForms/frmTicketDetail.aspx?Adding=false&TicketID={1}", notification.PrivateLabel.AgentPortalUrl, ticket.TicketID));
                    break;

                case "x":
                    notification.SetMessageParameter("TicketUrl", string.Format("To review your ticket go to:</br> {0}/FormTickets/frmTicketDetail.aspx?Adding=false&TicketID={1}", notification.PrivateLabel.VTURL, ticket.TicketID));
                    break;

                case "m":
                    notification.SetMessageParameter("TicketUrl", string.Format("To review your ticket go to:</br> {0}/web/SecureTicketForms/frmTicketDetail.aspx?Adding=false&TicketID={1}", notification.PrivateLabel.MerchantPortalUrl, ticket.TicketID));
                    break;

            }
        }

        // a helper function just to get the ticket object, is this file already written somewhere else?
        private static Ticket GetTicket(string TicketUID)
        {
            // get ticket by TicketUID
            DataTicket data = DataAccess.DataTicketDao;
            Ticket t = new Ticket();
            Hashtable prms = new Hashtable();
            prms.Add("@UID", TicketUID);

            return data.GetTicket(prms);
        }

        private static Ticket GetTicket(string TicketUID, TimeZones usrTimeZone)
        {
            // get ticket by TicketUID
            DataTicket data = DataAccess.DataTicketDao;
            Ticket t = new Ticket();
            Hashtable prms = new Hashtable();
            prms.Add("@UID", TicketUID);

            return data.GetTicket(prms, usrTimeZone);
        }

        private static string DetermineInternalEmail(Ticket t, ref User pUser)
        {
            string retEmail = "";

            DataUser du = DataAccess.DataUserDao;
            pUser = null;

            // if the ticket is assigned, then email goes to that person.
            // if the ticket is not assigned, then the email goes to the head of the deparment. 
            if (t.UserID != null && t.UserID != "")
            {
                // ticket assigned to agent.

                User objU = du.GetUser(t.UserID);
                if (objU != null)
                {
                    retEmail = objU.Email;
                    pUser = objU;
                }
            }
            else
            {
                // no assignment yet, so we sent to manager's email
                retEmail = t.ManagerEmail;
            }

            return retEmail;
        }

        private static string DetermineInternalEmails(Ticket t, ref IList<User> pUser)
        {
            string retEmail = "";

            DataUser du = DataAccess.DataUserDao;
            pUser = null;

            // if the ticket is assigned, then email goes to that person.
            // if the ticket is not assigned, then the email goes to the head of the deparment. 
            if (t.UserID != null && t.UserID != "")
            {
                // ticket assigned to agent.

                User objU = du.GetUser(t.UserID);
                if (objU != null)
                {
                    pUser = new List<User>();
                    retEmail = objU.Email;
                    pUser.Add(objU);
                }
            }
            else
            {
                // no assignment yet, so we sent to manager's email
                retEmail = t.ManagerEmail;
            }

            if (t.UserCreatedUserUID != null && t.UserCreatedUserUID != "")
            {
                User obj = du.GetUser(t.UserCreatedUserUID);
                if (obj != null && obj.IsInternal == true)
                {
                    if (pUser == null) pUser = new List<User>();
                    retEmail += ";" + obj.Email;
                    pUser.Add(obj);
                }
            }

            return retEmail;
        }

        private static string DetermineMerchantEmailOfTicket(Ticket t)
        {
            string retEmail = "";

            if (t != null && t.UserCreatedUserUID != "")
            {
                DataUser du = DataAccess.DataUserDao;
                User objU = du.GetUser(t.UserCreatedUserUID);
                retEmail = objU.Email;
            }

            if (t != null && t.MerchantAppUID != "")
            {
                DataMerchantApp da = DataAccess.DataMerchantAppDao;

                MerchantApp a = da.GetMerchantAppZeus(t.MerchantAppUID);
                a.ContactList = DataContact.SearchContact(Convert.ToInt32(a.ID), eControlContactType.Merchant);

                if (a.NotificationEmails.Trim() != "" && a.NotificationEmails.Trim() != "NULL")
                {
                    // TODO: make sure its a valid email. might have comma's, might have semicolons. double check!
                    retEmail = a.NotificationEmails;
                }

                    //Send email only to the Primary email contact instead of sending to the whole list of users set as contacts.
                else if (a.ContactList != null)
                {
                    retEmail = a.ContactList.Find(X => X.IsPrimary = true).EmailAddress;
                }
            }

            return retEmail;
        }

        private static string DetermineInternalEmail(Ticket t)
        {
            //User dummy = new User();
            //return DetermineInternalEmail(t, ref dummy);

            IList<User> dummy = new List<User>();
            return DetermineInternalEmails(t, ref dummy);
        }

        private static string DetermineAgentEmailOfTicket(Ticket t)
        {
            string retEmail = "";


            if (t != null && t.AgentUID != "")
            {
                DataAgent da = DataAccess.DataAgentDao;

                Agent a = da.GetAgent(t.AgentUID);

                if (a.NotificationEmails.Trim() != "" && a.NotificationEmails.Trim() != "NULL")
                {
                    // TODO: make sure its a valid email. might have comma's, might have semicolons. double check!
                    retEmail = a.NotificationEmails;
                }
                else if (a.Email != "")
                {
                    retEmail = a.Email;
                }
            }

            return retEmail;
        }

        private static string GetTicketSourceText(string ts)
        {
            string ret = "";
            switch (ts.ToLower().Trim())
            {
                case "m":
                    ret = "Insight";
                    break;

                case "a":
                    ret = "Apex";
                    break;

                case "x":
                    ret = "Payment XP";
                    break;

                case "e":
                    ret = "Scavenger";
                    break;

                default:
                    ret = "Zeus";
                    break;
            }
            return ret;
        }

        #endregion

        #region ZEUS_TEMPLATES
        //TO DO - Change this to the EmailTemplates table when we have formatted and language support.
        //<OPMRK /> is added as Scavenger needs this for parsing. This will not be visible when rendered on emails.
        private const string TEMPLATE_NOTE_ADDED_SCAVENGER = @"<OPMRK/>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>New Note Added To Ticket #[[ticketid]]</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Sales Partner Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[agentdba]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
";


        private const string TEMPLATE_NEW_TICKET_INTERNAL = @"
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>New Ticket Notification</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> <a href=[[zeusticketurl]] target='_blank'>[[ticketid]]</a></span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
";
        private const string TEMPLATE_NOTE_ADDED_INTERNAL = @"
<span style='font-size:16.0pt;color:#CE3201;text-decoration: underline;'>New Note Added To Ticket #[[ticketid]]</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> <a href=[[zeusticketurl]] target='_blank'>[[ticketid]]</a></span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br><hr>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
";

        private const string TEMPLATE_TICKET_CLOSED_INTERNAL = @"
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Closed</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> <a href=[[zeusticketurl]] target='_blank'>[[ticketid]]</a></span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Solution:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[solution]]</span><br><br><hr>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
";

        private const string TEMPLATE_TICKET_ASSIGNED_INTERNAL = @"
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Assigned To [[userfullname]]</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> <a href=[[zeusticketurl]] target='_blank'>[[ticketid]]</a></span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]] -> [[userfullname]] </span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
";

        private const string TEMPLATE_TICKET_REOPENED_INTERNAL = @"
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Reopened</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> <a href=[[zeusticketurl]] target='_blank'>[[ticketid]]</a></span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
";

        #endregion

        #region AGENTWEB_TEMPLATES

        private const string TEMPLATE_NEW_TICKET_AGENT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>New Ticket Notification</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To access your ticket, go to: [[ticketurl]]</div><br />
[[html_agentsubmittedby]]
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Sales Partner Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[agentdba]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Your ticket has been received, and you should have a response within 24 hours - 48 hours</div><br />
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>This is an auto generated email. For more information regarding this ticket please reply to the email or call Sales Support at [[pl_Phone]].  Please visit the Apex,Partner Portal at [[pl_AgentPortalURL]] to view your current Ticket settings or to make any adjustments.</div>
";

        private const string TEMPLATE_NOTE_ADDED_AGENT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Attention Required: Note Added To Ticket #[[ticketid]]</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>New Note Added:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketnote]]</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To respond to your ticket, go to: [[ticketurl]]</div><br />
[[html_agentsubmittedby]]
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Sales Partner Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[agentdba]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>This is an auto generated email. For more information regarding this ticket please reply to the email or call Sales Support at [[pl_Phone]].  Please visit the Apex, Partner Portal at [[pl_AgentPortalURL]] to view your current Ticket settings or to make any adjustments.</div>
";



        private const string TEMPLATE_TICKET_CLOSED_AGENT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Closed</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. If you are not satisfied with this solution, please re-open the ticket at: [[ticketurl]]</div><br />
[[html_agentsubmittedby]]
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Sales Partner Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[agentdba]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Solution:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[solution]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>This is an auto generated email. For more information regarding this ticket please reply to the email or call Sales Support at [[pl_Phone]].  Please visit the Apex, Partner Portal at [[pl_AgentPortalURL]] to view your current Ticket settings or to make any adjustments.</div>
";

        private const string TEMPLATE_TICKET_REOPENED_AGENT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Reopened</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To access your ticket, go to: [[ticketurl]]</div><br />
[[html_agentsubmittedby]]
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Sales Partner Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[agentdba]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Your ticket has been received, and you should have a response within 24 hours - 48 hours</div><br />
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>This is an auto generated email. For more information regarding this ticket please reply to the email or call Sales Support at [[pl_Phone]].  Please visit the Apex, Partner Portal at [[pl_AgentPortalURL]] to view your current Ticket settings or to make any adjustments.</div>
";

        #endregion

        #region MERCHANT_TEMPLATES

        private const string TEMPLATE_NEW_TICKET_MERCHANT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>New Ticket Notification</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>[[pl_CompanyName]] has received the ticket you submitted via our Merchant Portal at [[pl_MerchantPortalURL]] and will respond to your request within 24 hours - 48 hours.  Please DO NOT RESPOND to this email. To access your ticket, go to: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Your ticket has been received, and you should have a response within 24 hours - 48 hours</div><br />
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";

        private const string TEMPLATE_NOTE_ADDED_MERCHANT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Attention Required: Note Added To Ticket #[[ticketid]]</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>New Note Added:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketnote]]</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To respond to your ticket, go to: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";



        private const string TEMPLATE_TICKET_CLOSED_MERCHANT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Closed</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. If you are not satisfied with this solution, please re-open the ticket at: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Solution:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[solution]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";

        private const string TEMPLATE_TICKET_REOPENED_MERCHANT = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Reopened</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To access your ticket, go to: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";

        #endregion

        #region PAYMENTXP_TEMPLATES

        private const string TEMPLATE_NEW_TICKET_PAYMENTXP = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>New Ticket Notification</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To access your ticket, go to: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Your ticket has been received, and you should have a response within 24 hours - 48 hours</div><br />
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";

        private const string TEMPLATE_NOTE_ADDED_PAYMENTXP = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Attention Required: Note Added To Ticket #[[ticketid]]</span><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>New Note Added:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketnote]]</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To respond to your ticket, go to: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";



        private const string TEMPLATE_TICKET_CLOSED_PAYMENTXP = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Closed</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. If you are not satisfied with this solution, please re-open the ticket at: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Solution:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[solution]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Notes:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[notes]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";

        private const string TEMPLATE_TICKET_REOPENED_PAYMENTXP = @"
<span style='font-size:22.0pt;color:#024c8b'>[[pl_CompanyName]]</span><br><br>
<span style='font-size:18.0pt;color:#CE3201;text-decoration: underline;'>Ticket #[[ticketid]] Has Been Reopened</span><br>
<br /><div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Please DO NOT RESPOND to this email. To access your ticket, go to: [[ticketurl]]</div><br />
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>TicketID:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[ticketid]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Date:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[datecreated]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Status:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[status]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Department:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[department]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Category:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[category]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>DBA Name:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[businessdbaname]]</span><br><br>
<p><b><span style='font-size:10.0pt;font-family:Verdana,sans-serif'>Issue:</span></b><span style='font-size:10.0pt;font-family:Verdana,sans-serif;'> [[problem]]</span><br><br>
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>Your ticket has been received, and you should have a response within 24 hours - 48 hours</div><br />
<div style='font-size:10.0pt;font-family:Verdana,sans-serif;'>For further service you may call Merchant Support at [[pl_Phone]] or email us at [[ReplyToEmail]].</div>
";
        #endregion

        #region MERCHANT_NOTES

        //public static void AddMerchantNoteProblem(string ticketid, string merchantappuid, string user_created, string problem, bool ViewAgent, bool ViewBank)
        //{
        //    if (!string.IsNullOrEmpty(merchantappuid))
        //    {
        //        MerchantNotes objMN = new MerchantNotes();

        //        objMN.MerchantAppUID = merchantappuid;
        //        objMN.Subject = string.Format("TicketID: {0}. Problem", ticketid);
        //        objMN.Notes = string.Format("TicketID: {0}. Problem: {1}", ticketid, problem);
        //        objMN.Complaint = false;
        //        objMN.RepeatIssue = false;
        //        objMN.RequiresCallback = false;
        //        objMN.UserCreated = user_created;

        //        objMN.View_MPSAll = true;
        //        objMN.View_Agent = ViewAgent;
        //        objMN.View_Bank = ViewBank;

        //        DataMerchantApp.GetInstance().InsertMerchantNotes(objMN);

        //    }
        //}

        //public static void AddMerchantNoteProblem(string ticketid, string merchantappuid, string user_created, string problem)
        //{
        //    AddMerchantNoteProblem(ticketid, merchantappuid, user_created, problem, false, false);
        //}


        //public static void AddMerchantNoteSolution(string ticketid, string merchantappuid, string user_created, string solution, bool ViewAgent, bool ViewBank)
        //{
        //    if (!string.IsNullOrEmpty(merchantappuid))
        //    {
        //        MerchantNotes objMN = new MerchantNotes();

        //        objMN.MerchantAppUID = merchantappuid;
        //        objMN.Subject = string.Format("TicketID: {0}. Solution", ticketid);
        //        objMN.Notes = string.Format("TicketID: {0}. Solution: {1}", ticketid, solution);
        //        objMN.Complaint = false;
        //        objMN.RepeatIssue = false;
        //        objMN.RequiresCallback = false;
        //        objMN.UserCreated = user_created;

        //        objMN.View_MPSAll = true;
        //        objMN.View_Agent = ViewAgent;
        //        objMN.View_Bank = ViewBank;

        //        DataMerchantApp.GetInstance().InsertMerchantNotes(objMN);

        //    }
        //}

        //public static void AddMerchantNoteSolution(string ticketid, string merchantappuid, string user_created, string solution)
        //{
        //    AddMerchantNoteSolution(ticketid, merchantappuid, user_created, solution, false, false);
        //}


        //public static void AddMerchantNoteNote(string ticketid, string merchantappuid, string user_created, string note, bool ViewAgent, bool ViewBank)
        //{
        //    if (!string.IsNullOrEmpty(merchantappuid))
        //    {
        //        MerchantNotes objMN = new MerchantNotes();

        //        objMN.MerchantAppUID = merchantappuid;
        //        objMN.Subject = string.Format("TicketID: {0}. Note", ticketid);
        //        objMN.Notes = string.Format("TicketID: {0}. Note: {1}", ticketid, note);
        //        objMN.Complaint = false;
        //        objMN.RepeatIssue = false;
        //        objMN.RequiresCallback = false;
        //        objMN.UserCreated = user_created;

        //        objMN.View_MPSAll = true;
        //        objMN.View_Agent = ViewAgent;
        //        objMN.View_Bank = ViewBank;

        //        DataMerchantApp.GetInstance().InsertMerchantNotes(objMN);

        //    }
        //}

        //public static void AddMerchantNoteNote(string ticketid, string merchantappuid, string user_created, string note)
        //{
        //    AddMerchantNoteNote(ticketid, merchantappuid, user_created, note, true, true);

        //}

        public static void AddMerchantNoteProblem(string ticketid, string merchantappuid, string user_created, string problem, string subject, bool ViewAgent, bool ViewBank)
        {
            if (!string.IsNullOrEmpty(merchantappuid))
            {
                MerchantNotes objMN = new MerchantNotes();

                objMN.MerchantAppUID = merchantappuid;
                objMN.Subject = subject;// string.Format("TicketID: {0}. Problem", ticketid);
                objMN.Notes = string.Format("Issue: {0}", problem);
                objMN.Complaint = false;
                objMN.RepeatIssue = false;
                objMN.RequiresCallback = false;
                objMN.UserCreated = user_created;

                objMN.View_MPSAll = true;
                objMN.View_Agent = ViewAgent;
                objMN.View_Bank = ViewBank;
                objMN.TicketID = ticketid;

                DataMerchantApp.GetInstance().InsertMerchantNotes(objMN);

            }
        }

        public static void AddMerchantNoteProblem(string ticketid, string merchantappuid, string user_created, string problem, string subject)
        {
            AddMerchantNoteProblem(ticketid, merchantappuid, user_created, problem, subject, false, false);
        }


        public static void AddMerchantNoteSolution(string ticketid, string merchantappuid, string user_created, string solution, string subject, bool ViewAgent, bool ViewBank)
        {
            if (!string.IsNullOrEmpty(merchantappuid))
            {
                MerchantNotes objMN = new MerchantNotes();

                objMN.MerchantAppUID = merchantappuid;
                objMN.Subject = subject;// string.Format("TicketID: {0}. Solution", ticketid);
                objMN.Notes = string.Format("Solution: {0}", solution);
                objMN.Complaint = false;
                objMN.RepeatIssue = false;
                objMN.RequiresCallback = false;
                objMN.UserCreated = user_created;

                objMN.View_MPSAll = true;
                objMN.View_Agent = ViewAgent;
                objMN.View_Bank = ViewBank;
                objMN.TicketID = ticketid;

                DataMerchantApp.GetInstance().InsertMerchantNotes(objMN);

            }
        }

        public static void AddMerchantNoteSolution(string ticketid, string merchantappuid, string user_created, string solution, string subject)
        {
            AddMerchantNoteSolution(ticketid, merchantappuid, user_created, solution, subject, false, false);
        }


        public static void AddMerchantNoteNote(string ticketid, string merchantappuid, string user_created, string note, string subject, bool ViewAgent, bool ViewBank, bool ViewMerchant)
        {
            if (!string.IsNullOrEmpty(merchantappuid))
            {
                MerchantNotes objMN = new MerchantNotes();

                objMN.MerchantAppUID = merchantappuid;
                objMN.Subject = subject;// string.Format("TicketID: {0}. Note", ticketid);
                objMN.Notes = string.Format("Note: {0}", note);
                objMN.Complaint = false;
                objMN.RepeatIssue = false;
                objMN.RequiresCallback = false;
                objMN.UserCreated = user_created;

                objMN.View_MPSAll = true;
                objMN.View_Agent = ViewAgent;
                objMN.View_Bank = ViewBank;
                objMN.View_Merchant = ViewMerchant;
                objMN.TicketID = ticketid;

                DataMerchantApp.GetInstance().InsertMerchantNotes(objMN);

            }
        }

        public static void AddMerchantNoteNote(string ticketid, string merchantappuid, string user_created, string note, string subject)
        {
            AddMerchantNoteNote(ticketid, merchantappuid, user_created, note, subject, true, true, true);

        }

        private static DataTable MakeNotesTable(List<TicketNotes> TicketNotes, User user)
        {
            DataTable dtNotes = new DataTable("TicketNotes");

            dtNotes.Columns.Add("TicketID", typeof(Int32));
            dtNotes.Columns.Add("ViewAgent", typeof(bool));
            dtNotes.Columns.Add("ViewMerchant", typeof(bool));
            dtNotes.Columns.Add("ViewBank", typeof(bool));
            dtNotes.Columns.Add("ViewSender", typeof(bool));
            dtNotes.Columns.Add("IsInternal", typeof(bool));
            dtNotes.Columns.Add("Description", typeof(string));
            dtNotes.Columns.Add("DateCreated", typeof(DateTime));
            dtNotes.Columns.Add("UserCreated", typeof(string));

            //For MerchantNotes
            dtNotes.Columns.Add("Subject", typeof(string));
            dtNotes.Columns.Add("MerchantAPPUID", typeof(string));

            foreach (TicketNotes note in TicketNotes)
            {
                DataRow dr = dtNotes.NewRow();
                dr["TicketID"] = note.TicketID;
                dr["ViewAgent"] = note.ViewAgent;
                dr["ViewMerchant"] = note.ViewMerchant;
                dr["ViewBank"] = note.ViewBank;
                dr["ViewSender"] = note.ViewSender;
                dr["IsInternal"] = note.IsInternal;
                dr["Description"] = note.Description;
                dr["DateCreated"] = DateTime.Now;
                dr["UserCreated"] = user.UserName;
                dr["MerchantAPPUID"] = DataLayer.UID2Field(note.MerchantAppUID);
                dr["Subject"] = note.MerchantNoteSubject;

                dtNotes.Rows.Add(dr);
            }

            return dtNotes;

        }



        public static bool BulkAddNotes(List<TicketNotes> TicketNotes, User user, string Solution)
        {
            try
            {
                DataTicketNotes data = DataAccess.DataTicketNotesDao;
                DataSet dsOutputEmailData = data.BulkInsertTicketNotes(MakeNotesTable(TicketNotes, user), HttpContext.Current.Server.HtmlEncode(Solution.Trim()));
                if (dsOutputEmailData.Tables[0].Rows.Count > 0)
                {
                    return true;
                }

                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }

        //This method takes care of adding a ticket note for this ticket and adds teh same note to the MerchantNotes for individual merchants with a different ID in DB.
        //It has been discussed and decided to replicate the merchant note on each merchant to improve performance, else it will be a over head to search on MLE Name on the dbo.MerchantNotes table
        public static bool AddMLENotes(Ticket t, string my_description, bool chkSender, bool chkSolution, bool chkEmailFT, User CurrentUser, string MerchantNoteSubject, bool IsTicketNote)
        {
            if (string.IsNullOrWhiteSpace(my_description))
            {
                return false;
            }

            //We encode it here because the note has to be encoded and saved in the merchantnotes table.
            my_description = HttpContext.Current.Server.HtmlEncode(my_description.Trim());
            User user = CurrentUser;
            DataTicketNotes data = DataAccess.DataTicketNotesDao;

            TicketNotes notes = new TicketNotes();
            notes.DateCreated = DateTime.Now;
            notes.Description = my_description;
            notes.UserCreated = user.UserName;
            notes.TicketID = t.TicketID;
            notes.IsInternal = user.IsInternal;
            notes.ViewAgent = false;
            notes.ViewMerchant = false;
            notes.ViewBank = true;
            notes.ViewSender = chkSender;
            notes.MLEAcqBankUID = t.MLEAcqBankUID;
            notes.MLEName = t.MLEName;
            notes.IsMLENote = t.IsMLETicket;

            data.InsertMLETicketNotes(notes, t.MLEName, MerchantNoteSubject, IsTicketNote);

            if (IsTicketNote)
            {
                string FTEmail = chkEmailFT ? t.FTEmail : string.Empty;
                PaymentXP.Facade.TicketNotification.TicketNoteCreated(t.TicketUID, notes.Description, false, true, false, FTEmail, chkSender);
            }
            return true;
        }



        //This method would be compatable when passing my_description from Infragistics web html editor.
        public static bool AddNotes(Ticket t, string my_description, bool IsReqAtt, bool isSystemGenerated, bool chkAgent, bool chkMerchant, bool chkSender, bool chkSolution, bool chkEmailFT, User CurrentUser, string MerchantNoteSubject)
        {
            if (my_description == string.Empty)
            {
                return false;
            }
            //Niranjan: PXP-3409 Add new variable for adding ticket note description without HTML encoding 
            string tn_Description = my_description;
            //We encode it here because the note has to be encoded and saved in the merchantnotes table.
            my_description = HttpContext.Current.Server.HtmlEncode(my_description.Trim());
            Ticket ticket = t;
            User user = CurrentUser;

            DataTicketNotes data = DataAccess.DataTicketNotesDao;

            TicketNotes notes = new TicketNotes();
            notes.DateCreated = DateTime.Now;
            notes.Description = tn_Description;
            notes.IsFeedBackRequired = IsReqAtt;
            notes.UserCreated = isSystemGenerated == true ? "System" : user.UserName;
            notes.TicketID = t.TicketID;
            notes.IsInternal = user.IsInternal;
            notes.ViewAgent = chkAgent;
            notes.ViewMerchant = chkMerchant;
            notes.ViewBank = true;
            notes.ViewSender = chkSender;

            if (t.TicketSource == "i")
            {
                notes.IsFeedBackRequired = false; // only agent tickets can be allowed to require feedback.
            }

            data.InsertTicketNotes(notes);

            t.IsLastNoteInternal = (user.IsInternal) ? "1" : "0";
            // notify all parties
            string ticket_source_subject = "";
            string FTEmail = chkEmailFT ? ticket.FTEmail : string.Empty;

            switch (t.TicketSource)
            {
                case "a":
                    PaymentXP.Facade.TicketNotification.TicketNoteCreated(t.TicketUID, notes.Description, chkAgent, true, chkMerchant, FTEmail, false);
                    ticket_source_subject = "TicketSource: Partner: New Note. TicketID: " + t.TicketID;
                    break;

                case "m":
                    PaymentXP.Facade.TicketNotification.TicketNoteCreated(t.TicketUID, notes.Description, chkAgent, true, chkMerchant, FTEmail, false);
                    ticket_source_subject = "TicketSource: Merchant: New Note. TicketID: " + t.TicketID;
                    break;

                case "x":
                    PaymentXP.Facade.TicketNotification.TicketNoteCreated(t.TicketUID, notes.Description, chkAgent, true, chkMerchant, FTEmail, false);
                    ticket_source_subject = "TicketSource: PaymentXP: New Note. TicketID: " + t.TicketID;
                    break;
                case "e":
                    PaymentXP.Facade.TicketNotification.TicketNoteCreated(t.TicketUID, notes.Description, chkAgent, true, chkMerchant, FTEmail, chkSender);
                    ticket_source_subject = "TicketSource: Scavenger: New Note. TicketID: " + t.TicketID;
                    break;
                default:
                    PaymentXP.Facade.TicketNotification.TicketNoteCreated(t.TicketUID, notes.Description, chkAgent, true, chkMerchant, FTEmail, false);
                    ticket_source_subject = "TicketSource: Internal: New Note. TicketID: " + t.TicketID;
                    break;
            }

            // attach ticket note to Merchant Notes if a merchant is specified.
            if (t != null && !string.IsNullOrEmpty(t.MerchantAppUID))
            {
                string subject = MerchantNoteSubject;
                TicketNotification.AddMerchantNoteNote(t.TicketID
                    , t.MerchantAppUID
                    , user.UserName
                    , user.UserName + ": " + my_description
                    , subject
                    , chkAgent
                    , true//chkBank.Checked
                    , chkMerchant
                    );
            }

            // attach ticket note to agent Notes if only agent is specified.
            if (t != null && !string.IsNullOrEmpty(t.AgentUID) && string.IsNullOrEmpty(t.MerchantAppUID))
            {
                string subject = MerchantNoteSubject;
                TicketNotification.AddAgentNote(t.TicketID
                    , t.AgentUID
                    ,user.UserName
                    , user.UserName + ": " + my_description
                    , Constants.AGENTNOTECODE_TICKET 
                    , chkAgent
                    , chkMerchant
                    );
            }
            return true;

        }

        #endregion

        public static bool BulkAssign(string ticketIds, string username, string assignto)
        {
            DataTicket data = DataAccess.DataTicketDao;
            DataSet dsOutputEmailData = data.BulkAssignTickets(ticketIds, username, assignto);

            // Passing the TicketNotes object as we need Ticket object.             
            BulkTicketAssignNotification(dsOutputEmailData);

            return dsOutputEmailData.Tables[0].Rows.Count > 0;

        }

        private static void BulkTicketAssignNotification(DataSet dsEmails)
        {
            List<Ticket> Tickets = CreateTicketsFromTable(dsEmails.Tables[0]);

            foreach (DataRow dr in dsEmails.Tables[0].Rows)
            {
                Ticket t = Tickets.FirstOrDefault(o => o.TicketID == dr["TicketID"].ToString());
                List<string> liEmail = new List<string>();

                //previously email was sent to only assigned user but now the usercreated is also included
                string internal_email = dr["InternalEmail"].ToString() + ";" + dr["ManagerEmail"].ToString();

                string body = "";

                // setup our values and fill our template.
                CommonUtility.Template objTemplate = new CommonUtility.Template();
                Dictionary<string, string> di = new Dictionary<string, string>();

                di = TicketNotification.GetTemplateInfo(t);
                di.Add("userfullname", String.Format("{0}", dr["UserName"].ToString()));

                string subject = String.Format("{2}: Ticket #{0} has been assigned to {1}", t.TicketID, dr["UserName"].ToString(), di["pl_CompanyName"]);

                // on ticket assignment or pending, send email to agent involved.
                TicketNotification.GetSingleEmails(liEmail, internal_email);

                objTemplate.getTemplateAndFill_FromString(TEMPLATE_TICKET_ASSIGNED_INTERNAL, di, ref body);

                if (t.FTEmail != string.Empty)
                    liEmail.Add(t.FTEmail);

                foreach (string email in liEmail)
                {
                    MerchantFacade.SendEmail(subject, "", body, di["ReplyToEmail"], email, "", "", new Hashtable(), "", "");
                }

            }

        }

        public static string GetTicketParentCategory(int subcategoryid)
        {
            // dont worry. it's cached.
            List<TicketCategories> liC = CachedLookupFacade.GetCachedTicketCategoryList(null).ToList<TicketCategories>();

            try
            {
                return liC.Find(b => Convert.ToInt32(b.CatID) == liC.Find(a => Convert.ToInt32(a.CatID) == subcategoryid).ParentID).Name;
            }
            catch
            {
                // swallow exception.
                return string.Empty;
            }
        }

        public static void SendNewLeadAssignedEmail(string emailbody, int UserID)
        {
            int notificationMsgID = (int)PaymentXP.BusinessObjects.Notify.NotificationType.NewLeadAssigned;
            InternalNotification notification = new InternalNotification();

            //Get Template
            MPSEmailTemplate msg = DataMPSEmailTemplate.Instance.GetTemplate("NewLeadAssigned");

            //Get User by UserID
            DataUser du = DataAccess.DataUserDao;
            User user = du.GetUserByUserID(UserID);

            if (msg != null)
            {
                NotificationMessage notificationMsg = new NotificationMessage()
                {
                    Message = msg.Content,
                    Subject = msg.Subject,
                    NotificationMessageID = notificationMsgID
                };

                notification.AddMessage(notificationMsg);
            }

            notification.SetMessageParameter("Leads", emailbody);
            notification.SetMessageParameter("Date", DateTime.Now.ToString() + " PST");
            notification.AddRecipient(user.Email);
            notification.FromAddress = Constants.CLIENT_SERVICE_EMAIL;
            NotificationService.SendNotification(notification);
        }


        public static int InsertTicketAccessHistory(Guid UserUID, Guid TicketUID)
        {
            return DataTicket.GetInstance().InsertTicketAccessHistory(new Hashtable
            {
                {"@TicketUID", TicketUID},
                {"@UserUID", UserUID}
            });
        }

        public static List<dynamic> GetTicketAccessOfUser(Guid useruid)
        {
            DataTable dt = DataTicket.GetInstance().GetTicketAccessHistory(new Hashtable { { "@UserUID", useruid } });

            List<dynamic> li = new List<dynamic>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dynamic item = new ExpandoObject();

                    item.TicketUID = Convert.ToString(dr["TicketUID"]);
                    item.TicketID = Convert.ToInt32(dr["TicketID"]);
                    item.BusinessDBAName = Convert.ToString(dr["BusinessDBAName"]);
                    item.DateLastAccessed = Convert.ToDateTime(dr["DateLastAccessed"]);

                    li.Add(item);
                }
            }

            return li;

        }

        public static List<dynamic> GetTicketAccessOfTicket(Guid ticketuid)
        {
            DataTable dt = DataTicket.GetInstance().GetTicketAccessHistory(new Hashtable { { "@TicketUID", ticketuid } });

            List<dynamic> li = new List<dynamic>();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dynamic item = new ExpandoObject();

                    item.UserUID = Convert.ToString(dr["UserUID"]);
                    item.Username = Convert.ToString(dr["Username"]);
                    item.DateLastAccessed = Convert.ToDateTime(dr["DateLastAccessed"]);

                    li.Add(item);
                }
            }

            return li;
        }



        public static void AddAgentNote(string ticketid, string agentuid, string user_created, string note, string notecode, bool ViewAgent, bool ViewMerchant)
        {
            DataAgent data = new DataAgent();
            data.InsertAgentNotes(agentuid, note, user_created, notecode,ViewAgent,ViewMerchant,ticketid);
        }
    }
}
