using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    /// <summary>
    /// Data Layer for Receipt Configuration
    /// </summary>
    public class DataReceiptConfiguration
    {
        /// <summary>
        /// Inserts a new Receipt Configuration for a Merchant
        /// </summary>
        /// <param name="merchantAppID"></param>
        /// <param name="enableCopyToCustomer"></param>
        /// <param name="enableCopyToMerchant"></param>
        /// <param name="includeSignatureLine"></param>
        /// <param name="UserId"></param>
        /// <param name="emailHeader"></param>
        /// <param name="emailFooter"></param>
        /// <param name="merchantCopyFrom"></param>
        /// <param name="merchantCopyTo"></param>
        /// <param name="merchantCopyCC"></param>
        /// <param name="merchantCopyBCC"></param>
        public static void InsertReceiptConfiguration(
                                        int merchantAppID,
                                        bool enableCopyToCustomer,
                                        bool enableCopyToMerchant,
                                        bool enableVoidToCustomer,
                                        bool enableVoidToMerchant,
                                        bool enableCreditToCustomer,
                                        bool enableCreditToMerchant,
                                        bool enableDeclinedToCustomer,
                                        bool enableDeclinedToMerchant,
                                        bool includeSignatureLine,
                                        int UserId,
                                        string emailHeader,
                                        string emailFooter,
                                        string merchantCopyTo,
                                        string merchantCopyCC,
                                        string merchantCopyBCC,
                                        bool enableThermalPrinting)
        {
            string merchantCopyFrom = Constants.GLOBAL_EMAIL_FROM_ADDRESS; //for now, we force using the same address

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertReceiptConfiguration";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppID", merchantAppID));
                cmd.Parameters.Add(new SqlParameter("@EnableCopyToCustomer", enableCopyToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableCopyToMerchant", enableCopyToMerchant));
                cmd.Parameters.Add(new SqlParameter("@EnableVoidToCustomer", enableVoidToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableVoidToMerchant", enableVoidToMerchant));
                cmd.Parameters.Add(new SqlParameter("@EnableCreditToCustomer", enableCreditToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableCreditToMerchant", enableCreditToMerchant));
                cmd.Parameters.Add(new SqlParameter("@EnableDeclinedToCustomer", enableDeclinedToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableDeclinedToMerchant", enableDeclinedToMerchant));
                cmd.Parameters.Add(new SqlParameter("@IncludeSignatureLine", includeSignatureLine));
                cmd.Parameters.Add(new SqlParameter("@UserCreated", UserId));
                cmd.Parameters.Add(new SqlParameter("@EmailHeader", emailHeader));
                cmd.Parameters.Add(new SqlParameter("@EmailFooter", emailFooter));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyFrom", merchantCopyFrom));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyTo", merchantCopyTo));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyCC", merchantCopyCC));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyBCC", merchantCopyBCC));
                cmd.Parameters.Add(new SqlParameter("@EnableThermalPrinting", enableThermalPrinting));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        /// <summary>
        /// Updates Receipt Configuration
        /// </summary>
        /// <param name="receiptConfigurationID"></param>
        /// <param name="merchantAppID"></param>
        /// <param name="enableCopyToCustomer"></param>
        /// <param name="enableCopyToMerchant"></param>
        /// <param name="includeSignatureLine"></param>
        /// <param name="isActive"></param>
        /// <param name="UserId"></param>
        /// <param name="emailHeader"></param>
        /// <param name="emailFooter"></param>
        /// <param name="merchantCopyFrom"></param>
        /// <param name="merchantCopyTo"></param>
        /// <param name="merchantCopyCC"></param>
        /// <param name="merchantCopyBCC"></param>
        public static void UpdateReceiptConfiguration(
                                        int receiptConfigurationID,
                                        int merchantAppID,
                                        bool enableCopyToCustomer,
                                        bool enableCopyToMerchant,
                                        bool enableVoidToCustomer,
                                        bool enableVoidToMerchant,
                                        bool enableCreditToCustomer,
                                        bool enableCreditToMerchant,
                                        bool enableDeclinedToCustomer,
                                        bool enableDeclinedToMerchant,
                                        bool includeSignatureLine,
                                        bool isActive,
                                        int UserId,
                                        string emailHeader,
                                        string emailFooter,
                                        string merchantCopyTo,
                                        string merchantCopyCC,
                                        string merchantCopyBCC,
                                        bool enableThermalPrinting
                                        )
        {
            string merchantCopyFrom = Constants.GLOBAL_EMAIL_FROM_ADDRESS; //for now, we force using the same address

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateReceiptConfiguration";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ReceiptConfigurationID", receiptConfigurationID));
                cmd.Parameters.Add(new SqlParameter("@MerchantAppID", merchantAppID));

                cmd.Parameters.Add(new SqlParameter("@EnableCopyToCustomer", enableCopyToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableCopyToMerchant", enableCopyToMerchant));

                cmd.Parameters.Add(new SqlParameter("@EnableVoidToCustomer", enableVoidToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableVoidToMerchant", enableVoidToMerchant));

                cmd.Parameters.Add(new SqlParameter("@EnableCreditToCustomer", enableCreditToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableCreditToMerchant", enableCreditToMerchant));

                cmd.Parameters.Add(new SqlParameter("@EnableDeclinedToCustomer", enableDeclinedToCustomer));
                cmd.Parameters.Add(new SqlParameter("@EnableDeclinedToMerchant", enableDeclinedToMerchant));

                cmd.Parameters.Add(new SqlParameter("@IncludeSignatureLine", includeSignatureLine));
                cmd.Parameters.Add(new SqlParameter("@IsActive", isActive));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserId));
                cmd.Parameters.Add(new SqlParameter("@EmailHeader", emailHeader));
                cmd.Parameters.Add(new SqlParameter("@EmailFooter", emailFooter));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyFrom", merchantCopyFrom));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyTo", merchantCopyTo));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyCC", merchantCopyCC));
                cmd.Parameters.Add(new SqlParameter("@MerchantCopyBCC", merchantCopyBCC));

                cmd.Parameters.Add(new SqlParameter("@EnableThermalPrinting", enableThermalPrinting));


                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        /// <summary>
        /// Changes isActive to false
        /// </summary>
        /// <param name="receiptConfigurationID"></param>
        /// <param name="merchantAppID"></param>
        public static void DeleteReceiptConfiguration(int receiptConfigurationID, int merchantAppID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_DeleteReceiptConfiguration";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ReceiptConfigurationID", receiptConfigurationID));
                cmd.Parameters.Add(new SqlParameter("@MerchantAppID", merchantAppID));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static ReceiptConfiguration GetActiveReceiptConfiguration(int merchantAppID)
        {
            List<ReceiptConfiguration> receiptConfigurationList = PaymentXP.DataObjects.DataReceiptConfiguration.GetReceiptConfigurationList(merchantAppID);
            return DataReceiptConfiguration.GetActiveReceiptConfiguration(receiptConfigurationList);
        }

        /// <summary>
        /// Gets all Receipt Configurations for MerchantID
        /// </summary>
        /// <param name="merchantAppID"></param>
        /// <returns></returns>
        public static List<ReceiptConfiguration> GetReceiptConfigurationList(int merchantAppID)
        {
            List<ReceiptConfiguration> receiptConfigurationList = new List<ReceiptConfiguration>();
            ReceiptConfiguration receiptConfiguration = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectReceiptConfiguration";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppID", merchantAppID));

            using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (reader.Read())
                {
                    receiptConfiguration = new ReceiptConfiguration();

                    receiptConfiguration.ReceiptConfigurationID = DataLayer.Field2Int(reader["ReceiptConfigurationID"]);

                    receiptConfiguration.EnableCopyToCustomer = DataLayer.Field2Bool(reader["EnableCopyToCustomer"]);
                    receiptConfiguration.EnableCopyToMerchant = DataLayer.Field2Bool(reader["EnableCopyToMerchant"]);

                    receiptConfiguration.EnableVoidToCustomer = DataLayer.Field2Bool(reader["EnableVoidToCustomer"]);
                    receiptConfiguration.EnableVoidToMerchant = DataLayer.Field2Bool(reader["EnableVoidToMerchant"]);

                    receiptConfiguration.EnableCreditToCustomer = DataLayer.Field2Bool(reader["EnableCreditToCustomer"]);
                    receiptConfiguration.EnableCreditToMerchant = DataLayer.Field2Bool(reader["EnableCreditToMerchant"]);

                    receiptConfiguration.EnableDeclinedToCustomer = DataLayer.Field2Bool(reader["EnableDeclinedToCustomer"]);
                    receiptConfiguration.EnableDeclinedToMerchant = DataLayer.Field2Bool(reader["EnableDeclinedToMerchant"]);

                    if (receiptConfiguration.EnableCopyToMerchant)
                    {
                        receiptConfiguration.MerchantEmailAddressList = new List<EmailAddress>();
                    }

                    receiptConfiguration.IncludeSignatureLine = DataLayer.Field2Bool(reader["IncludeSignatureLine"]);
                    receiptConfiguration.IsActive = DataLayer.Field2Bool(reader["IsActive"]);
                    receiptConfiguration.EmailHeader = DataLayer.Field2Str(reader["EmailHeader"]);
                    receiptConfiguration.EmailFooter = DataLayer.Field2Str(reader["EmailFooter"]);

                    receiptConfiguration.EnableThermalPrinting = DataLayer.Field2Bool(reader["EnableThermalPrinting"]);
                    
                    receiptConfigurationList.Add(receiptConfiguration);
                }

                if (reader.NextResult() && receiptConfigurationList.Count > 0)
                {
                    List<EmailAddress> emailAddressList = new List<EmailAddress>();
                    EmailAddress emailAddress = null;

                    while (reader.Read())
                    {
                        emailAddress = new EmailAddress();
                        emailAddress.EmailAddressID = DataLayer.Field2Int(reader["EmailAddressID"]);
                        emailAddress.Address = DataLayer.Field2Str(reader["EmailAddress"]);
                        emailAddress.Type = (EmailAddressTypes)Enum.Parse(typeof(EmailAddressTypes), reader["Key"].ToString());

                        foreach (ReceiptConfiguration receiptConfig in receiptConfigurationList)
                        {
                            if (receiptConfig.ReceiptConfigurationID == DataLayer.Field2Int(reader["ReceiptConfigurationID"]))
                            {
                                if (receiptConfig.MerchantEmailAddressList == null) { receiptConfig.MerchantEmailAddressList = new List<EmailAddress>(); }
                                receiptConfig.MerchantEmailAddressList.Add(emailAddress);
                            }
                        }
                    }
                }
            }

            //Convert List<MerchantEmailAddress> to simple <string> types
            foreach (ReceiptConfiguration rc in receiptConfigurationList)
            {
                rc.ConvertListToCsv();
            }

            return (receiptConfigurationList.Count > 0) ? receiptConfigurationList : null;
        }

        /// <summary>
        /// Gets active receipt configuration
        /// [safe with null input]
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static ReceiptConfiguration GetActiveReceiptConfiguration(List<ReceiptConfiguration> list)
        {
            if (list == null) { return null; }

            foreach (ReceiptConfiguration rc in list)
            {
                if (rc.IsActive == true)
                {
                    return rc;
                }
            }
            return null;
        }
    }
}
