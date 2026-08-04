using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.DataObjects
{
    public static class DataAccess
    {
        public static DataETF DataETFDao
        {
            get { return DataETF.GetInstance(); }
        }

        public static DataAchTransaction DataAchTransactionDao
        {
            get { return DataAchTransaction.GetInstance(); }
        }

        public static DataCreditCardTransaction DataCreditCardTransactionDao
        {
            get { return DataCreditCardTransaction.GetInstance(); }
        }

        //public static DataRecurringPayment DataRecurringPaymentDao
        //{
        //    get { return DataRecurringPayment.GetInstance(); }
        //}

        public static DataLead DataLeadDao
        {
            get { return DataLead.GetInstance(); }
        }

        public static DataAgent DataAgentDao
        {
            get { return DataAgent.GetInstance(); }
        }

        public static DataLeadNotes DataLeadNotesDao
        {
            get { return DataLeadNotes.GetInstance(); }
        }

        public static DataAppointment DataAppointmentDao
        {
            get { return DataAppointment.GetInstance(); }
        }

        public static DataCommunication DataCommunicationDao
        {
            get { return DataCommunication.GetInstance(); }
        }

        public static DataUser DataUserDao
        {
            get { return DataUser.GetInstance(); }
        }

        public static DataEquipment DataEquipmentDao
        {
            get { return DataEquipment.GetInstance(); }
        }

        public static DataTransactionDate DataDWTransDateDao
        {
            get { return new DataTransactionDate(); }
        }

        public static DataMerchantApp DataMerchantAppDao
        {
            get { return DataMerchantApp.GetInstance(); }
        }

        public static DataMerchantRequiredDocument DataMerchantRequiredDocumentDao
        {
            get { return new DataMerchantRequiredDocument(); }
        }

        public static DataVerifications DataVerificationsDao
        {
            get { return new DataVerifications(); }
        }

        public static DataPendingTerminals DataPendingTerminals
        {
            get { return new DataPendingTerminals(); }
        }

        public static DataAchMerchant DataAchMerchantDao
        {
            get { return new DataAchMerchant(); }
        }

        public static DataResiduals DataResidualsDao
        {
            get { return DataResiduals.GetInstance(); }
        }

        public static DataNews DataNewsDao
        {
            get { return DataNews.GetInstance(); }
        }

        public static DataDocuments DataDocumentsDao
        {
            get { return DataDocuments.GetInstance(); }
        }

        public static DataRisk DataRiskDao
        {
            get { return DataRisk.GetInstance(); }
        }

        public static DataBankFiles DataBankFilesDao
        {
            get { return DataBankFiles.GetInstance(); }
        }

        public static DataTicket DataTicketDao
        {
            get { return DataTicket.GetInstance(); }
        }
        //PXP-7674 abarua
        public static DataCompliance DataComplianceDao
        {
            get { return DataCompliance.GetInstance(); }
        }

        public static DataTicketNotes DataTicketNotesDao
        {
            get { return DataTicketNotes.GetInstance(); }
        }

        public static DataTicketCategories DataTicketCategoriesDao
        {
            get { return DataTicketCategories.GetInstance(); }
        }

        public static DataCrawler DataCrawlerDao
        {
            get { return DataCrawler.GetInstance(); }
        }

        public static DataRules DataRulesDao
        {
            get { return DataRules.GetInstance(); }
        }

        public static DataMeritusAlerts DataMeritusAlertsDao
        {
            get { return DataMeritusAlerts.GetInstance(); }
        }

        public static DataMeritusNews DataMeritusNewsDao
        {
            get { return DataMeritusNews.GetInstance(); }
        }

        public static DataUnderwritng DataUnderwritingDao
        {
            get { return DataUnderwritng.GetInstance(); }
        }

        public static DataCreditDecisionCall DataCreditDecisionCall
        {
            get { return DataCreditDecisionCall.GetInstance(); }
        }
    }
}
