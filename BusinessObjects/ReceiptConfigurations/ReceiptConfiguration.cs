using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.IO;
using System.Web;

namespace PaymentXP.BusinessObjects
{
    public class ReceiptConfiguration
    {
        private int receiptConfigurationID = 0;
        public int ReceiptConfigurationID
        {
            get
            {
                return receiptConfigurationID;
            }
            set
            {
                receiptConfigurationID = value;
            }
        }

        public bool EnableCopyToCustomer { get; set; }
        public bool EnableCopyToMerchant { get; set; }

        public bool EnableVoidToCustomer { get; set; }
        public bool EnableVoidToMerchant { get; set; }

        public bool EnableCreditToCustomer { get; set; }
        public bool EnableCreditToMerchant { get; set; }

        public bool EnableDeclinedToCustomer { get; set; }
        public bool EnableDeclinedToMerchant { get; set; }

        public bool EnableThermalPrinting { get; set; }

        private List<EmailAddress> merchantEmailAddressList = null;
        public List<EmailAddress> MerchantEmailAddressList
        {
            get
            {
                return merchantEmailAddressList;
            }
            set
            {
                merchantEmailAddressList = value;
            }
        }

        #region Facade Properties

        //Note: Once we go to .NET 4.0, we can create an interface/extension to implement this! And then we can pull this out. [sabbushi]

        private string merchantEmailCsvFrom = string.Empty;
        public string MerchantEmailCsvFrom
        {
            get
            {
                return merchantEmailCsvFrom;
            }
            set
            {
                merchantEmailCsvFrom = value;
            }
        }

        private string merchantEmailCsvTo = string.Empty;
        public string MerchantEmailCsvTo
        {
            get
            {
                return merchantEmailCsvTo;
            }
            set
            {
                merchantEmailCsvTo = value;
            }
        }

        private string merchantEmailCsvCc = string.Empty;
        public string MerchantEmailCsvCc
        {
            get
            {
                return merchantEmailCsvCc;
            }
            set
            {
                merchantEmailCsvCc = value;
            }
        }

        private string merchantEmailCsvBcc = string.Empty;
        public string MerchantEmailCsvBcc
        {
            get
            {
                return merchantEmailCsvBcc;
            }
            set
            {
                merchantEmailCsvBcc = value;
            }
        }

        #region Facade Helper Functions

        string separator = ";";

        public void ConvertListToCsv()
        {
            //reset properties
            if (this.merchantEmailCsvFrom != string.Empty) { this.merchantEmailCsvFrom = string.Empty; }
            if (this.merchantEmailCsvTo != string.Empty) { this.merchantEmailCsvTo = string.Empty; }
            if (this.merchantEmailCsvCc != string.Empty) { this.merchantEmailCsvCc = string.Empty; }
            if (this.merchantEmailCsvBcc != string.Empty) { this.merchantEmailCsvBcc = string.Empty; }

            //populate properties
            if (this.merchantEmailAddressList != null)
            {
                foreach (EmailAddress address in this.merchantEmailAddressList)
                {
                    switch (address.Type)
                    {
                        case EmailAddressTypes.From:
                            if (this.merchantEmailCsvFrom.Length > 0) { this.merchantEmailCsvFrom += separator; }
                            this.merchantEmailCsvFrom += address.Address;
                            break;
                        case EmailAddressTypes.To:
                            if (this.merchantEmailCsvTo.Length > 0) { this.merchantEmailCsvTo += separator; }
                            this.merchantEmailCsvTo += address.Address;
                            break;
                        case EmailAddressTypes.CC:
                            if (this.merchantEmailCsvCc.Length > 0) { this.merchantEmailCsvCc += separator; }
                            this.merchantEmailCsvCc += address.Address;
                            break;
                        case EmailAddressTypes.BCC:
                            if (this.merchantEmailCsvBcc.Length > 0) { this.merchantEmailCsvBcc += separator; }
                            this.merchantEmailCsvBcc += address.Address;
                            break;
                    }
                }
            }
        }

        private void ConvertCsvToList()
        {
            //reset property
            this.merchantEmailAddressList = new List<EmailAddress>();

            //populate property
            AddCsvToList(this.merchantEmailCsvFrom, EmailAddressTypes.From);
            AddCsvToList(this.merchantEmailCsvTo, EmailAddressTypes.To);
            AddCsvToList(this.merchantEmailCsvCc, EmailAddressTypes.CC);
            AddCsvToList(this.merchantEmailCsvBcc, EmailAddressTypes.BCC);
        }

        private void AddCsvToList(string csvProperty, EmailAddressTypes emailAddressType)
        {
            if (csvProperty.Length > 0)
            {
                foreach (string em in csvProperty.Split(separator.ToCharArray()))
                {
                    this.merchantEmailAddressList.Add(new EmailAddress() { Type = emailAddressType, Address = em });
                }
            }
        }

        #endregion

        #endregion

        private bool includeSignatureLine = true;
        public bool IncludeSignatureLine
        {
            get
            {
                return includeSignatureLine;
            }
            set
            {
                includeSignatureLine = value;
            }
        }

        private bool isActive = true;
        public bool IsActive
        {
            get
            {
                return isActive;
            }
            set
            {
                isActive = value;
            }
        }

        private string emailHeader = string.Empty;
        public string EmailHeader
        {
            get
            {
                return emailHeader;
            }
            set
            {
                emailHeader = value;
            }
        }

        private string emailFooter = string.Empty;
        public string EmailFooter
        {
            get
            {
                return emailFooter;
            }
            set
            {
                emailFooter = value;
            }
        }
    }
}
