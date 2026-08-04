using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public enum EmailTemplateTypes
    {
        ContactTemplate = 1,
        CCReceiptTemplate = 2,
        ACHReceiptTemplate = 3,
        DemoAccountTemplate = 4,
        DemoAccountTemplate1 = 5,
        CCReceiptTemplate_V2 = 6,
        CCReceiptTemplate_V3 = 7,
        WoodForestApplicationPage1 = 8,
        WoodForestApplicationPage2 = 9,
        WoodForestApplicationPage3 = 10,
        WoodForestApplicationPage4 = 11,
        WoodForestApplicationPage5 = 12,
        WellsApplicationPage1 = 13,
        WellsApplicationPage2 = 14,
        WellsApplicationPage3 = 15,
        WellsApplicationPage4 = 16,
        WellsApplicationPage5 = 17,
        ApplicationXPCompletedMerchant = 18,
        CompleteYourApplicationMerchant = 19,
        ApplicationXPStartedMerchant = 20,
        FraudXPAlert = 21,
        FraudXPDailyAlert = 22,
        RecurringTransactionsReport = 23,
        RDRUnEnrollmentTemplate = 151,
        RDRZeusSubscribeMerchantTemplate = 155,
        RDRInsightSubscribeMerchantTemplate = 156,
        RDRSendChangesMerchantTemplate = 157,
        CustomerVaultNotification = 158,
        RDREnrollmentTemplate = 159
    }

    public class DataMPSEmailTemplate
    {
        private static readonly DataMPSEmailTemplate instance = new DataMPSEmailTemplate();

        public static DataMPSEmailTemplate Instance
        {
            get { return instance; }
        }

        private static Dictionary<string, MPSEmailTemplate> CachedTemplates;

        private static Dictionary<int, MPSEmailTemplate> CacheEmailNotifications;

        public static void ClearEmailTemplates()
        {
            if (CachedTemplates != null)
                CachedTemplates = null;

            if (CacheEmailNotifications != null)
                CacheEmailNotifications = null;
        }

        public MPSEmailTemplate GetTemplate(string Name)
        {
            if (CachedTemplates == null)
            {
                CachedTemplates = new Dictionary<string, MPSEmailTemplate>();

                MPSEmailTemplate SelectedTemplate = null;
                SqlCommand Cmd = new SqlCommand();

                Cmd.CommandText = "sp_SelectEmailTemplate";
                Cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader rdr = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
                {
                    while (rdr.Read())
                    {
                        SelectedTemplate = new MPSEmailTemplate();
                        SelectedTemplate.EmailTemplateID = (int)rdr["ID"];
                        SelectedTemplate.Name = (string)rdr["Name"];
                        SelectedTemplate.Content = (string)rdr["Content"];
                        SelectedTemplate.Subject = rdr["EmailSubject"].ToString();
                        if (!CachedTemplates.ContainsKey(SelectedTemplate.Name))
                            CachedTemplates.Add(SelectedTemplate.Name, SelectedTemplate);
                    }

                    rdr.Close();
                }
            }

            return CachedTemplates[Name];
        }

        public static MPSEmailTemplate GetTemplate(int emailTemplateID)
        {
            MPSEmailTemplate emailTemplate = new MPSEmailTemplate();

            Hashtable prms = new Hashtable();
            prms.Add("@ID", emailTemplateID);

            SqlCommand Cmd = new SqlCommand();
            Cmd.CommandText = "sp_SelectEmailTemplate";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            using (SqlDataReader rdr = DataLayer.GetDataReader(Cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    emailTemplate = new MPSEmailTemplate()
                    {
                        EmailTemplateID = DataLayer.Field2Int(rdr["ID"]),
                        Name = rdr["Name"].ToString(),
                        Content = rdr["Content"].ToString(),
                        Subject = rdr["EmailSubject"].ToString(),
                        LanguageID = DataLayer.Field2Int(rdr["LanguageID"]),
                        EmailNotificationID = DataLayer.Field2Int(rdr["EmailNotificationID"])
                    };
                }
                rdr.Close();
            }

            return emailTemplate;
        }      
    }
}
