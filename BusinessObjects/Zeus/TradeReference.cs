using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TradeReference : ICloneable
    {

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public TradeReference Clone()
        {
            return (TradeReference)this.MemberwiseClone();
        }

        public TradeReference TradeReferenceClone = null;

        public void CloneTradeReference()
        {
            this.TradeReferenceClone = (TradeReference)this.MemberwiseClone();
        }

        string m_TradeReferenceID = string.Empty;
        string m_MerchantAppsUID = string.Empty;
        string m_VendorName = string.Empty;
        string m_AccountNumber = string.Empty;
        string m_ContactName = string.Empty;
        string m_PhoneNumber = string.Empty;

        //Added for phone Country Code and Extention 
        string m_PhoneNumberCountryCode = string.Empty;
        string m_PhoneNumberExt = string.Empty;

        int m_Position;
        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;
        string m_Address = string.Empty;

        public string Address
        {
            get { return m_Address; }
            set { m_Address = value; }
        }
        public string TradeReferenceID
        {
            get { return m_TradeReferenceID; }
            set { m_TradeReferenceID = value; }
        }
        public string MerchantAppsUID
        {
            get { return m_MerchantAppsUID; }
            set { m_MerchantAppsUID = value; }
        }
        public string VendorName
        {
            get { return m_VendorName; }
            set { m_VendorName = value; }
        }
        public string AccountNumber
        {
            get { return m_AccountNumber; }
            set { m_AccountNumber = value; }
        }
        public string ContactName
        {
            get { return m_ContactName; }
            set { m_ContactName = value; }
        }
        public string PhoneNumber
        {
            get { return m_PhoneNumber; }
            set { m_PhoneNumber = value; }
        }

        //Added for phone Country Code and Extention 
        public string PhoneNumberCountryCode
        {
            get { return m_PhoneNumberCountryCode; }
            set { m_PhoneNumberCountryCode = value; }
        }

        //Added for phone Country Code and Extention 
        public string PhoneNumberExt
        {
            get { return m_PhoneNumberExt; }
            set { m_PhoneNumberExt = value; }
        }

        public int Position
        {
            get { return m_Position; }
            set { m_Position = value; }
        }
        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }
        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }
        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }
    }
}
