using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ResponseCustomer
    {
        private string m_CustomerID = string.Empty;


        private DateTime m_PostedDate = DateTime.Now;
        private string m_Message = string.Empty;
        private int m_Success = 3;
        private string m_Status = "CANCEL";

        private string m_CardNumber = string.Empty;
        private string m_CustomerName = string.Empty;
        private string m_BillingFirstName = string.Empty;
        private string m_BillingLastName = string.Empty;
        private string m_BillingAddress = string.Empty;
        private string m_BillingCity = string.Empty;
        private string m_BillingState = string.Empty;
        private string m_BillingZip = string.Empty;
        private string m_BillingCountry = string.Empty;
        private string m_BillingPhone = string.Empty;
        private string m_BillingFax = string.Empty;
        private string m_BillingEmail = string.Empty;

        string m_ShippingAddress1 = string.Empty;
        string m_ShippingAddress2 = string.Empty;
        string m_ShippingCity = string.Empty;
        string m_ShippingState = string.Empty;
        string m_ShippingZip = string.Empty;
        string m_ShippingCountry = string.Empty;
        string m_BankName = string.Empty;
        string m_AccountName = string.Empty;
        string m_RoutingNumber = string.Empty;
        string m_AccountNumber = string.Empty;
        string m_CardExpDate = string.Empty;
        string m_BankAccountType = string.Empty;

        string m_AvailablePaymentTypes = string.Empty;

        public string AvailablePaymentTypes
        {
            get { return m_AvailablePaymentTypes; }
            set { m_AvailablePaymentTypes = value; }
        }

        public DateTime PostedDate
        {
            get { return m_PostedDate; }
            set { m_PostedDate = value; }
        }

        public string Message
        {
            get { return m_Message; }
            set { m_Message = value; }
        }

        public int Success
        {
            get { return m_Success; }
            set
            {
                m_Success = value;

                switch (m_Success)
                {
                    case 0:
                        m_Status = "DENIED";
                        break;
                    case 1:
                        m_Status = "APPROVED";
                        break;
                    case 2:
                        m_Status = "TIMEOUT";
                        break;
                    case 3:
                        m_Status = "CANCEL";
                        break;
                    default:
                        m_Status = "TIMEOUT";
                        break;
                }

            }
        }

        public string Status
        {
            get { return m_Status; }
            set { m_Status = value; }
        }

        public string CardNumber
        {
            get { return this.m_CardNumber; }
            set { this.m_CardNumber = value; }
        }

        public string CustomerName
        {
            get { return m_CustomerName; }
            set { m_CustomerName = value; }
        }

        public string BillingFirstName
        {
            get
            {
                return m_BillingFirstName;
            }
            set
            {
                m_BillingFirstName = value;
            }
        }

        public string BillingLastName
        {
            get
            {
                return m_BillingLastName;
            }
            set
            {
                m_BillingLastName = value;
            }
        }

        public string BillingAddress
        {
            get
            {
                return m_BillingAddress;
            }
            set
            {

                m_BillingAddress = value;
            }
        }

        public string BillingCity
        {
            get
            {
                return m_BillingCity;
            }
            set
            {
                m_BillingCity = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingState
        {
            get
            {
                return m_BillingState;
            }
            set
            {
                m_BillingState = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingZip
        {
            get
            {
                return m_BillingZip;
            }
            set
            {
                //m_BillingZip = m_FDRutil.MakeIntoNumeric(value);
                m_BillingZip = value;
            }
        }

        public string BillingCountry
        {
            get
            {
                return m_BillingCountry;
            }
            set
            {
                m_BillingCountry = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingPhone
        {
            get
            {
                return m_BillingPhone;
            }
            set
            {
                m_BillingPhone = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingFax
        {
            get
            {
                return m_BillingFax;
            }
            set
            {
                m_BillingFax = value;
            }
        }

        public string BillingEmail
        {
            get
            {
                return m_BillingEmail;
            }
            set
            {
                m_BillingEmail = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string CustomerID
        {
            get { return m_CustomerID; }
            set { m_CustomerID = value; }
        }

        public string ShippingAddress1 { get { return m_ShippingAddress1; } set { m_ShippingAddress1 = value; } }
        public string ShippingAddress2 { get { return m_ShippingAddress2; } set { m_ShippingAddress2 = value; } }
        public string ShippingCity { get { return m_ShippingCity; } set { m_ShippingCity = value; } }
        public string ShippingState { get { return m_ShippingState; } set { m_ShippingState = value; } }
        public string ShippingZip { get { return m_ShippingZip; } set { m_ShippingZip = value; } }
        public string ShippingCountry { get { return m_ShippingCountry; } set { m_ShippingCountry = value; } }
        public string BankName { get { return m_BankName; } set { m_BankName = value; } }
        public string AccountName { get { return m_AccountName; } set { m_AccountName = value; } }
        public string RoutingNumber { get { return m_RoutingNumber; } set { m_RoutingNumber = value; } }
        public string AccountNumber { get { return m_AccountNumber; } set { m_AccountNumber = value; } }
        public string CardExpDate { get { return m_CardExpDate; } set { m_CardExpDate = value; } }
        public string BankAccountType { get { return m_BankAccountType; } set { m_BankAccountType = value; } }


        public override string ToString()
        {
            //return "PostedDate=" + this.m_PostedDate + "&" +
            //        "StatusID=" + this.m_Success + "&" +
            //        "Message=" + this.m_Message + "&" +
            //        "Status=" + this.m_Status;

            return "PostedDate=" + this.m_PostedDate + "&" +
                    "StatusID=" + this.m_Success + "&" +
                    "Message=" + this.m_Message + "&" +
                    "Status=" + this.m_Status + "&" +
                    "CardNumber=" + this.m_CardNumber + "&" +
                    "CustomerName=" + this.m_CustomerName + "&" +
                    "BillingNameFirst=" + this.m_BillingFirstName + "&" +
                    "BillingNameLast=" + this.m_BillingLastName + "&" +
                    "Address=" + this.m_BillingAddress + "&" +
                    "City=" + this.m_BillingCity + "&" +
                    "State=" + this.m_BillingState + "&" +
                    "Zip=" + this.m_BillingZip + "&" +
                    "Country=" + this.m_BillingCountry + "&" +
                    "Phone=" + this.m_BillingPhone + "&" +
                    "Fax=" + this.m_BillingFax + "&" +
                    "Email=" + this.m_BillingEmail + "&" +
                    "BankName=" + this.m_BankName + "&" +
                    "AccountName=" + this.m_AccountName + "&" +
                    "RoutingNumber=" + this.m_RoutingNumber + "&" +
                    "AccountNumber=" + this.m_AccountNumber + "&" +
                    "CardExpirationDate=" + this.m_CardExpDate + "&" +
                    "BankAccountType=" + this.m_BankAccountType + "&" +
                    "AvailablePaymentTypes=" + this.m_AvailablePaymentTypes + "&" +
                    "CustomerID=" + this.m_CustomerID + "&" +
                    "ShippingAddress=" + this.m_ShippingAddress1 + "&" +
                    "ShippingCity=" + this.m_ShippingCity + "&" +
                    "ShippingState=" + this.m_ShippingState + "&" +
                    "ShippingZip=" + this.m_ShippingZip + "&" +
                    "ShippingCountry=" + this.m_ShippingCountry + "&";


        }
    }
}
