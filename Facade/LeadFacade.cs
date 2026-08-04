using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Reflection;
using System.Collections;

namespace PaymentXP.Facade
{
    public class LeadFacade
    {
        private static List<LeadSource> _LeadSources = null;

        private static List<LeadSource> LeadSources
        {
            get
            {
                if (_LeadSources == null)
                {
                    _LeadSources = DataLead.GetInstance().GetLeadSources(new Hashtable());
                }

                return _LeadSources;
            }
        }

        public static List<LeadSourceRep> GetLeadSourceReps(int sourceId)
        {
            return DataAccess.DataLeadDao.GetLeadSourceReps(sourceId);
        }

        public static DataSet GetLeadSourceRepSummary()
        {
            return DataAccess.DataLeadDao.GetLeadSourceRepSummary();
        }

        public static void UpdateLeadSourceReps(int sourceId, string userIds)
        {
            DataAccess.DataLeadDao.UpdateLeadSourceReps(sourceId, userIds);
        }

        public static void UpdateAssignLeads(int assigneduserid, string leadids, string username)
        {
            DataTable Dt = DataAccess.DataLeadDao.UpdateAssignLeads(assigneduserid, leadids, username);

            StringBuilder emailbody = new StringBuilder();

            foreach (DataRow dr in Dt.Rows)
            {
               emailbody.Append("<tr><td>" + DataLayer.Field2Str(dr["LeadID"]) + "</td>");
               emailbody.Append("<td>" + DataLayer.Field2Str(dr["DBAName"]) + "</td>");
               emailbody.Append("<td>" + DataLayer.Field2Str(dr["Source"]) + "</td>");
               emailbody.Append("<td>" + DataLayer.Field2Str(dr["Email"]) + "</td>");
               emailbody.Append("<td>" + DataLayer.Field2Str(dr["PhoneNumber"]) + "</td></tr>");
            }

            TicketNotification.SendNewLeadAssignedEmail(emailbody.ToString(),assigneduserid);
        }

        public static void AddLead(Lead lead)
        {
            if (string.IsNullOrEmpty(lead.Source))
            {
                // on default, we set lead source to 247 payments.
                lead.SourceID = "3053B973-0CE7-4CF2-8760-A3BCBCCC5685";
                lead.Source = "247Payments";
            }
            else
            {
                LeadSource src = LeadSources.First<LeadSource>(p => p.Name.ToLower().Trim() == lead.Source.ToLower().Trim());

                if (src != null)
                {
                    lead.Source = src.Name;
                    lead.SourceID = src.LeadSourceID;
                }
                else
                {
                    throw new Exception("Invalid lead source.");
                }

            }

            lead.DateCreated = DateTime.Now;
            lead.StatusID = "410AC5DC-2721-459A-B346-BFB51662E231";

            DataAccess.DataLeadDao.InsertLead(lead);

            if (lead != null && lead.LeadID > 0)
            {
                // once lead insert is good, then we create a LeadContact object and save it.
                DataContact.InsertLeadContact(lead.LeadID, new Contact
                {
                    EmailAddress = lead.Email,
                    PhoneList = new List<Phone> { new Phone { PhoneNumber = lead.PhoneNumber } },
                    FirstName = lead.ContactName,
                    LastName = lead.ContactLastName,
                    ContactType = ContactType.Other,
                    IsActive = true,
                    IsPrimary = true
                });
            }
            else
            {
                throw new Exception("Failed to add lead.");
            }
        }

        public static void UpdateLeadsStatus(string statusuid, string leadids, string username)
        {
            DataAccess.DataLeadDao.UpdateLeadsStatus(statusuid, leadids, username);
        }

        public static Lead GetLead(string LeadID)
        {
            return DataAccess.DataLeadDao.GetLead(LeadID);
        }

    }
}
