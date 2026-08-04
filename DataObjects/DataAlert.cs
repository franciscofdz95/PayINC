using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    /// <summary>
    /// Data Layer for Merchant and Agent Alerts
    /// </summary>
    public class DataAlert
    {
        /// <summary>
        /// Gets a list of Merchants and their contacts who subscribed to a portal alert
        /// Pass in alert enum and the Portal ID
        /// </summary>
        /// <param name="alertType"></param>
        /// <param name="portalID"></param>
        /// <returns></returns>
        public static Dictionary<int, PaymentXP.BusinessObjects.MerchantAlert> GetMerchantAlerts(PaymentXP.BusinessObjects.Alerts alertType, int portalID)
        {
            Dictionary<int, PaymentXP.BusinessObjects.MerchantAlert> merchantAlertList = new Dictionary<int, MerchantAlert>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetMerchantAlertSubscribersByAlertID";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AlertID", (int)alertType));
                cmd.Parameters.Add(new SqlParameter("@PortalID", portalID));

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    int merchantID;

                    while (reader.Read())
                    {
                        merchantID = int.Parse(reader["MerchantID"].ToString());

                        MerchantAlert merchantAlert = null;

                        //try to get it from the collection
                        if (merchantAlertList.ContainsKey(merchantID))
                        {
                            merchantAlert = merchantAlertList[merchantID];
                        }
                        
                        //if it wasn't found, add it to the collection
                        if (merchantAlert == null)
                        {
                            merchantAlert = new MerchantAlert()
                            {
                                MerchantID = DataLayer.Field2Int(reader["MerchantID"]),
                                MerchantUID = DataLayer.Field2Str(reader["MerchantUID"]),
                                BusinessDBAName = DataLayer.Field2Str(reader["BusinessDBAName"]),
                                AlertID = DataLayer.Field2Int(reader["AlertID"]),
                                Name = DataLayer.Field2Str(reader["AlertName"])
                            };
                        }

                        if (merchantAlert.ContactList == null) { merchantAlert.ContactList = new List<Contact>(); }
                        
                        //add contact to the contact list
                        merchantAlert.ContactList.Add(new Contact()
                        {
                            FirstName = DataLayer.Field2Str(reader["FirstName"]),
                            MiddleName = DataLayer.Field2Str(reader["MiddleName"]),
                            LastName = DataLayer.Field2Str(reader["LastName"]),
                            EmailAddress = DataLayer.Field2Str(reader["EmailAddress"])
                        });

                        //if the merchantAlert is not part of dictionary list, add it
                        if (!merchantAlertList.ContainsKey(merchantID))
                        {
                            merchantAlertList.Add(merchantID, merchantAlert);
                        }
                    }
                }
            }

            return (merchantAlertList.Count > 0) ? merchantAlertList : null;
        }
    }
}
