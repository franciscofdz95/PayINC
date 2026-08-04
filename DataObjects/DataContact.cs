using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataContact
    {

        #region Manage Contacts

        /// <summary>
        /// shortcut method for fetching a single contact
        /// </summary>
        /// <param name="primarykey_id">leadid, agentid, or merchantid</param>
        /// <param name="ect"></param>
        /// <returns></returns>
        public static List<Contact> SearchContact(int primarykey_id, eControlContactType ect)
        {
            Hashtable prms = new Hashtable();

            switch (ect)
            {
                case eControlContactType.Agent:
                    prms.Add("@AgentID", primarykey_id);
                    break;

                case eControlContactType.Lead:
                    prms.Add("@LeadID", primarykey_id);
                    break;

                case eControlContactType.Merchant:
                    prms.Add("@MerchantID", primarykey_id);
                    break;
            }

            return SearchContact(prms, ect);
        }

        public static List<Contact> SearchContact(Hashtable prms, eControlContactType ect)
        {
            List<Contact> li = null;
            bool isMerchantContact = false;
            SqlCommand cmd = new SqlCommand();

            switch (ect)
            {
                case eControlContactType.Agent:
                    cmd.CommandText = "sp_SearchAgentContact";
                    break;

                case eControlContactType.Lead:
                    cmd.CommandText = "sp_SearchLeadContact";
                    break;

                case eControlContactType.Merchant:
                    cmd.CommandText = "sp_SearchMerchantContact";
                    isMerchantContact = true;
                    break;
            }

            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<Contact>();

                // fill merchant contact
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    Contact obj = DataContact.FillContact(dr,isMerchantContact);
                    li.Add(obj);
                }

                // fill email addresses
                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    EmailAddress obj = DataContact.FillEmailAddress(dr);

                    int contact_id = Convert.ToInt32(dr["ContactID"]);

                    foreach (Contact mc in li)
                    {
                        if (mc.ContactID == contact_id)
                        {
                            if (mc.EmailAddressList == null)
                            {
                                mc.EmailAddressList = new List<EmailAddress>();
                            }

                            mc.EmailAddressList.Add(obj);
                            break;
                        }
                    }
                }

                // fill phone numbers
                foreach (DataRow dr in ds.Tables[2].Rows)
                {
                    Phone obj = DataContact.FillPhone(dr);

                    int contact_id = Convert.ToInt32(dr["ContactID"]);

                    foreach (Contact mc in li)
                    {
                        if (mc.ContactID == contact_id)
                        {
                            if (mc.PhoneList == null)
                            {
                                mc.PhoneList = new List<Phone>();
                            }

                            mc.PhoneList.Add(obj);
                            break;
                        }
                    }
                }
            }

            return li;
        }

        private static Contact FillContact(DataRow dr, bool isMerchantContact)
        {
            Contact obj = null;

            if (dr != null)
            {
                obj = new Contact();

                obj.ContactID = CommonUtility.Util.if_i(dr["ContactID"], 0);
                obj.FirstName = CommonUtility.Util.if_s(dr["Firstname"]);
                obj.MiddleName = CommonUtility.Util.if_s(dr["MiddleName"]);
                obj.LastName = CommonUtility.Util.if_s(dr["LastName"]);
                obj.IsActive = CommonUtility.Util.if_b(dr["isactive"], false);
                obj.DateCreated = CommonUtility.Util.if_d(dr["DateCreated"]);

                // not part of the generic contact tables. these come from the specific types (ie: merchant, agent, lead, etc)
                obj.ContactType = (ContactType)Convert.ToInt32(dr["ContactTypeID"]);
                obj.IsPrimary = CommonUtility.Util.if_b(dr["isprimary"], false);
                if (isMerchantContact)
                {
                    obj.AccessLevel = (ContactAccessLevel)Convert.ToInt32(dr["AccessLevel"]); //PXP-2867 Rohit Thakur
                }
            }

            return obj;
        }

        public static EmailAddress FillEmailAddress(DataRow dr)
        {
            EmailAddress obj = null;

            if (dr != null)
            {
                obj = new EmailAddress();
                
                obj.Address = Convert.ToString(dr["EmailAddress"]);
                obj.EmailAddressID = Convert.ToInt32(dr["EmailAddressID"]);
                obj.Type = (EmailAddressTypes)Convert.ToInt32(dr["EmailAddressTypeID"]);
            }

            return obj;
        }

        public static Phone FillPhone(DataRow dr)
        {
            Phone obj = null;

            if (dr != null)
            {
                obj = new Phone();
                
                obj.PhoneNumber = Convert.ToString(dr["PhoneNumber"]);
                obj.PhoneID = Convert.ToInt32(dr["PhoneID"]);
                obj.PhoneType = (PhoneTypes)Convert.ToInt32(dr["PhoneTypeID"]);
                //Added for phone Country Code and Extention 
                obj.PhoneCountryCode = Convert.ToString(dr["PhoneCountryCode"]);
                obj.PhoneExt = Convert.ToString(dr["PhoneExt"]);

            }

            return obj;
        }

        /// <summary>
        /// Updates Contact Status - this is done at the Contact level
        /// </summary>
        /// <param name="contactId"></param>
        /// <param name="isActive"></param>
        public static void UpdateContactStatus(int contactId, bool isActive)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateContactStatus";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ContactID", contactId));
                cmd.Parameters.Add(new SqlParameter("@IsActive", isActive));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        #endregion

        #region Manage Merchant Contacts

        /// <summary>
        /// Inserts a Contact for Merchant
        /// </summary>
        /// <param name="merchantID"></param>
        /// <param name="contact"></param>
        public static int InsertMerchantContact(int merchantID, Contact contact)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantContact";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter outParam = new SqlParameter("@ContactID", SqlDbType.Int);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);

                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@ContactTypeID", (int)contact.ContactType));
                cmd.Parameters.Add(new SqlParameter("@AccessLevel", (int)contact.AccessLevel)); //PXP-2867 Rohit Thakur
                cmd.Parameters.Add(new SqlParameter("@IsPrimary", contact.IsPrimary));
                cmd.Parameters.Add(new SqlParameter("@FirstName", contact.FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", contact.MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", contact.LastName));
                cmd.Parameters.Add(new SqlParameter("@EmailAddressList", ConvertToCSV(contact.EmailAddressList)));
                cmd.Parameters.Add(new SqlParameter("@HomePhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Home)));
                cmd.Parameters.Add(new SqlParameter("@CellPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Cell)));
                cmd.Parameters.Add(new SqlParameter("@WorkPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Work)));
                cmd.Parameters.Add(new SqlParameter("@FaxPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Fax)));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                contact.ContactID = Convert.ToInt32(cmd.Parameters["@ContactID"].Value);

                return int.Parse(outParam.Value.ToString());
            }
        }

        /// <summary>
        /// Updates a Merchant's Contact
        /// </summary>
        /// <param name="merchantID"></param>
        /// <param name="contact"></param>
        public static void UpdateMerchantContact(int merchantID, Contact contact)
        {
            if (contact.ContactID == int.MinValue || contact.ContactID == 0) { throw new ArgumentNullException("ContactId"); }

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateMerchantContact";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ContactID", contact.ContactID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@ContactTypeID", (int)contact.ContactType));
                cmd.Parameters.Add(new SqlParameter("@AccessLevel", (int)contact.AccessLevel)); //PXP-2867 Rohit Thakur
                cmd.Parameters.Add(new SqlParameter("@IsPrimary", contact.IsPrimary));
                cmd.Parameters.Add(new SqlParameter("@IsActive", contact.IsActive));
                cmd.Parameters.Add(new SqlParameter("@FirstName", contact.FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", contact.MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", contact.LastName));
                cmd.Parameters.Add(new SqlParameter("@EmailAddressList", ConvertToCSV(contact.EmailAddressList)));
                cmd.Parameters.Add(new SqlParameter("@HomePhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Home)));
                cmd.Parameters.Add(new SqlParameter("@CellPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Cell)));
                cmd.Parameters.Add(new SqlParameter("@WorkPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Work)));
                cmd.Parameters.Add(new SqlParameter("@FaxPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Fax)));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        #endregion

        #region Manage Agent Contacts

        /// <summary>
        /// Inserts a Contact for an Agent
        /// </summary>
        /// <param name="agentID"></param>
        /// <param name="contact"></param>
        public static int InsertAgentContact(int agentID, Contact contact)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertAgentContact";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter outParam = new SqlParameter("@ContactID", SqlDbType.Int);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);

                cmd.Parameters.Add(new SqlParameter("@AgentID", agentID));
                cmd.Parameters.Add(new SqlParameter("@ContactTypeID", (int)contact.ContactType));
                cmd.Parameters.Add(new SqlParameter("@IsPrimary", contact.IsPrimary));
                cmd.Parameters.Add(new SqlParameter("@FirstName", contact.FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", contact.MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", contact.LastName));
                cmd.Parameters.Add(new SqlParameter("@EmailAddressList", ConvertToCSV(contact.EmailAddressList)));
                cmd.Parameters.Add(new SqlParameter("@HomePhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Home)));
                cmd.Parameters.Add(new SqlParameter("@CellPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Cell)));
                cmd.Parameters.Add(new SqlParameter("@WorkPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Work)));
                cmd.Parameters.Add(new SqlParameter("@FaxPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Fax)));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                return int.Parse(outParam.Value.ToString());
            }
        }

        /// <summary>
        /// Updates an Agent's Contact
        /// </summary>
        /// <param name="agentID"></param>
        /// <param name="contact"></param>
        public static void UpdateAgentContact(int agentID, Contact contact)
        {
            if (contact.ContactID == int.MinValue || contact.ContactID == 0) { throw new ArgumentNullException("ContactId"); }

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateAgentContact";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ContactID", contact.ContactID));
                cmd.Parameters.Add(new SqlParameter("@AgentID", agentID));
                cmd.Parameters.Add(new SqlParameter("@ContactTypeID", (int)contact.ContactType));
                cmd.Parameters.Add(new SqlParameter("@IsPrimary", contact.IsPrimary));
                cmd.Parameters.Add(new SqlParameter("@IsActive", contact.IsActive));
                cmd.Parameters.Add(new SqlParameter("@FirstName", contact.FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", contact.MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", contact.LastName));
                cmd.Parameters.Add(new SqlParameter("@EmailAddressList", ConvertToCSV(contact.EmailAddressList)));
                cmd.Parameters.Add(new SqlParameter("@HomePhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Home)));
                cmd.Parameters.Add(new SqlParameter("@CellPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Cell)));
                cmd.Parameters.Add(new SqlParameter("@WorkPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Work)));
                cmd.Parameters.Add(new SqlParameter("@FaxPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Fax)));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        #endregion

        #region Manage Lead Contacts

        /// <summary>
        /// Inserts a Contact for Lead
        /// </summary>
        /// <param name="merchantID"></param>
        /// <param name="contact"></param>
        public static int InsertLeadContact(int leadID, Contact contact)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertLeadContact";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter outParam = new SqlParameter("@ContactID", SqlDbType.Int);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);

                cmd.Parameters.Add(new SqlParameter("@LeadID", leadID));
                cmd.Parameters.Add(new SqlParameter("@ContactTypeID", (int)contact.ContactType));
                cmd.Parameters.Add(new SqlParameter("@IsPrimary", contact.IsPrimary));
                cmd.Parameters.Add(new SqlParameter("@FirstName", contact.FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", contact.MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", contact.LastName));
                cmd.Parameters.Add(new SqlParameter("@EmailAddressList", ConvertToCSV(contact.EmailAddressList)));
                cmd.Parameters.Add(new SqlParameter("@HomePhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Home)));
                cmd.Parameters.Add(new SqlParameter("@CellPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Cell)));
                cmd.Parameters.Add(new SqlParameter("@WorkPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Work)));
                cmd.Parameters.Add(new SqlParameter("@FaxPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Fax)));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                return int.Parse(outParam.Value.ToString());
            }
        }

        /// <summary>
        /// Updates a Lead's Contact
        /// </summary>
        /// <param name="merchantID"></param>
        /// <param name="contact"></param>
        public static void UpdateLeadContact(int leadID, Contact contact)
        {
            if (contact.ContactID == int.MinValue || contact.ContactID == 0) { throw new ArgumentNullException("ContactId"); }

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateLeadContact";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ContactID", contact.ContactID));
                cmd.Parameters.Add(new SqlParameter("@LeadID", leadID));
                cmd.Parameters.Add(new SqlParameter("@ContactTypeID", (int)contact.ContactType));
                cmd.Parameters.Add(new SqlParameter("@IsPrimary", contact.IsPrimary));
                cmd.Parameters.Add(new SqlParameter("@IsActive", contact.IsActive));
                cmd.Parameters.Add(new SqlParameter("@FirstName", contact.FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", contact.MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", contact.LastName));
                cmd.Parameters.Add(new SqlParameter("@EmailAddressList", ConvertToCSV(contact.EmailAddressList)));
                cmd.Parameters.Add(new SqlParameter("@HomePhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Home)));
                cmd.Parameters.Add(new SqlParameter("@CellPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Cell)));
                cmd.Parameters.Add(new SqlParameter("@WorkPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Work)));
                cmd.Parameters.Add(new SqlParameter("@FaxPhoneList", ConvertToCSV(contact.PhoneList, PhoneTypes.Fax)));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        #endregion

        #region Helper Methods

        //this will be replaced once we get SQL Server 2012 into production
        private static string ConvertToCSV(List<EmailAddress> emailAddresses)
        {
            if (emailAddresses == null) { return string.Empty; }

            System.Text.StringBuilder sb = new StringBuilder();

            if (emailAddresses != null)
            {
                foreach (EmailAddress x in emailAddresses)
                {
                    sb.Append(String.Format(",{0}", x.Address));
                }
            }

            return (sb.Length > 0) ? sb.ToString().Substring(1) : string.Empty;
        }

        //this will be replaced once we get SQL Server 2012 into production
        private static string ConvertToCSV(List<Phone> phones, PhoneTypes phoneType)
        {
            if (phones == null) { return string.Empty; }

            System.Text.StringBuilder sb = new StringBuilder();

            if (phones != null)
            {
                foreach (Phone x in phones)
                {
                    string phNumber;
                    string phExt;

                    if (x.PhoneNumberFormatted == "")
                    {
                        phNumber = "-";
                    }
                    else
                    {
                        phNumber = x.PhoneNumberFormatted;
                    }

                    if (x.PhoneExt == "")
                    {
                        phExt = "-";
                    }
                    else
                    {
                        phExt = x.PhoneExt;
                    }
                    if (x.PhoneType == phoneType)
                    {
                        //Added for phone Country Code and Extention 
                        sb.Append(String.Format(",{0}.{1}.{2}", phNumber, x.PhoneCountryCode, phExt));
                    }
                }
            }

            return (sb.Length > 0) ? sb.ToString().Substring(1) : string.Empty;
        }

        #endregion
    }
}
