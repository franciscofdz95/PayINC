using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Customer : Transaction
    {
        Customer CustomerClone;

        //string m_UID = string.Empty;
        //string m_CustomerID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        int m_MerchantID;
        //string m_CustomerName = string.Empty;

        //string m_BillingAddress = string.Empty;
        //string m_BillingCity = string.Empty;
        //string m_BillingCountry = string.Empty;
        //string m_BillingZip = string.Empty;
        //string m_BillingFirstName = string.Empty;
        //string m_BillingLastName = string.Empty;
        //string m_BillingState = string.Empty;
        //string m_BillingPhone = string.Empty;
        //string m_BillingFax = string.Empty;
        //string m_BillingEmail = string.Empty;

        //string m_ShippingFirstName = string.Empty;
        //string m_ShippingLastName = string.Empty;
        //string m_ShippingAddress1 = string.Empty;
        //string m_ShippingAddress2 = string.Empty;
        //string m_ShippingCity = string.Empty;
        //string m_ShippingState = string.Empty;
        //string m_ShippingZip = string.Empty;
        //string m_ShippingCountry = string.Empty;
        string m_BankName = string.Empty;
        string m_AccountName = string.Empty;
        string m_RoutingNumber = string.Empty;
        string m_AccountNumber = string.Empty;
        string m_AccountNumberMask = string.Empty;
        string m_CardNumber = string.Empty;
        string m_CardNumberMask = string.Empty;
        string m_CardExpDate = string.Empty;
        ResponseCustomer m_Response = new ResponseCustomer();
        string m_BankAccountType = string.Empty;

        bool m_IsDeleted = false;
        int m_RecordID;

        public int RecordID { get { return m_RecordID; } set { m_RecordID = value; } }

        //DateTime m_DateCreated;
        //string m_UserCreated = string.Empty;
        //string m_UserUpdated = string.Empty;
        //DateTime m_DateUpdated;



        //public string UID { get { return m_UID; } set { m_UID = value; } }
        //public string CustomerID { get { return m_CustomerID; } set { m_CustomerID = value; } }
        public string MerchantAppUID { get { return m_MerchantAppUID; } set { m_MerchantAppUID = value; } }
        public int MerchantID { get { return m_MerchantID; } set { m_MerchantID = value; } }
        //public string CustomerName { get { return m_CustomerName; } set { m_CustomerName = value; } }
        //public string BillingAddress { get { return m_BillingAddress; } set { m_BillingAddress = value; } }
        //public string BillingZip { get { return m_BillingZip; } set { m_BillingZip = value; } }
        //public string BillingFirstName { get { return m_BillingFirstName; } set { m_BillingFirstName = value; } }
        //public string BillingLastName { get { return m_BillingLastName; } set { m_BillingLastName = value; } }
        //public string BillingCity { get { return m_BillingCity; } set { m_BillingCity = value; } }
        //public string BillingState { get { return m_BillingState; } set { m_BillingState = value; } }
        //public string BillingCountry { get { return m_BillingCountry; } set { m_BillingCountry = value; } }
        //public string BillingPhone { get { return m_BillingPhone; } set { m_BillingPhone = value; } }
        //public string BillingFax { get { return m_BillingFax; } set { m_BillingFax = value; } }
        //public string BillingEmail { get { return m_BillingEmail; } set { m_BillingEmail = value; } }
        //public string ShippingFirstName { get { return m_ShippingFirstName; } set { m_ShippingFirstName = value; } }
        //public string ShippingLastName { get { return m_ShippingLastName; } set { m_ShippingLastName = value; } }
        //public string ShippingAddress1 { get { return m_ShippingAddress1; } set { m_ShippingAddress1 = value; } }
        //public string ShippingAddress2 { get { return m_ShippingAddress2; } set { m_ShippingAddress2 = value; } }
        //public string ShippingCity { get { return m_ShippingCity; } set { m_ShippingCity = value; } }
        //public string ShippingState { get { return m_ShippingState; } set { m_ShippingState = value; } }
        //public string ShippingZip { get { return m_ShippingZip; } set { m_ShippingZip = value; } }
        //public string ShippingCountry { get { return m_ShippingCountry; } set { m_ShippingCountry = value; } }
        public string BankName { get { return m_BankName; } set { m_BankName = value; } }
        public string AccountName { get { return m_AccountName; } set { m_AccountName = value; } }
        public string RoutingNumber { get { return m_RoutingNumber; } set { m_RoutingNumber = value; } }
        public string AccountNumber { get { return m_AccountNumber; } set { m_AccountNumber = value; } }
        public string AccountNumberMask { get { return m_AccountNumberMask; } set { m_AccountNumberMask = value; } }
        public string CardNumber { get { return m_CardNumber; } set { m_CardNumber = value; } }
        public string CardNumberMask { get { return m_CardNumberMask; } set { m_CardNumberMask = value; } }
        public string CardExpDate { get { return m_CardExpDate; } set { m_CardExpDate = value; } }
        public ResponseCustomer Response { get { return m_Response; } set { m_Response = value; } }

        /* CK OR SA */
        public string BankAccountType { get { return m_BankAccountType; } set { m_BankAccountType = value; } }

        //public DateTime DateCreated
        //{
        //    get { return m_DateCreated; }
        //    set { m_DateCreated = value; }
        //}

        //public string UserCreated
        //{
        //    get { return m_UserCreated; }
        //    set { m_UserCreated = value; }
        //}

        //public string UserUpdated
        //{
        //    get { return m_UserUpdated; }
        //    set { m_UserUpdated = value; }
        //}

        //public DateTime DateUpdated
        //{
        //    get { return m_DateUpdated; }
        //    set { m_DateUpdated = value; }
        //}

        string m_UpdatedCardNumber = string.Empty;
        string m_UpdatedCardNumberMask = string.Empty;
        string m_UpdatedCardExpDate = string.Empty;

        //public string UpdatedCardNumber { get { return m_UpdatedCardNumber; } set { m_UpdatedCardNumber = value; } }
        //public string UpdatedCardNumberMask { get { return m_UpdatedCardNumberMask; } set { m_UpdatedCardNumberMask = value; } }
        //public string UpdatedCardExpDate { get { return m_UpdatedCardExpDate; } set { m_UpdatedCardExpDate = value; } }

        public bool IsDeleted { get { return m_IsDeleted; } set { m_IsDeleted = value; } }

        public bool L2L3Qualified { get; set; }

        public void CloneCustomer()
        {
            this.CustomerClone = (Customer)this.MemberwiseClone();
        }

        public string GetChangedValues()
        {
            if (this.CustomerClone == null)
                return null;


            StringBuilder sb = new StringBuilder();

            sb.Append(this.LogIfDifferent("CustomerID", this.CustomerClone.CustomerID, this.CustomerID));
            sb.Append(this.LogIfDifferent("CustomerName", this.CustomerClone.CustomerName, this.CustomerName));
            sb.Append(this.LogIfDifferent("BillingFirstName", this.CustomerClone.BillingFirstName, this.BillingFirstName));
            sb.Append(this.LogIfDifferent("BillingLastName", this.CustomerClone.BillingLastName, this.BillingLastName));
            sb.Append(this.LogIfDifferent("BillingPhone", this.CustomerClone.BillingPhone, this.BillingPhone));
            sb.Append(this.LogIfDifferent("BillingFax", this.CustomerClone.BillingFax, this.BillingFax));
            sb.Append(this.LogIfDifferent("BillingEmail", this.CustomerClone.BillingEmail, this.BillingEmail));
            sb.Append(this.LogIfDifferent("BillingAddress", this.CustomerClone.BillingAddress, this.BillingAddress));
            sb.Append(this.LogIfDifferent("BillingCity", this.CustomerClone.BillingCity, this.BillingCity));
            sb.Append(this.LogIfDifferent("BillingState", this.CustomerClone.BillingState, this.BillingState));
            sb.Append(this.LogIfDifferent("BillingZip", this.CustomerClone.BillingZip, this.BillingZip));
            sb.Append(this.LogIfDifferent("BillingCountry", this.CustomerClone.BillingCountry, this.BillingCountry));
            sb.Append(this.LogIfDifferent("ShippingAddress", this.CustomerClone.ShippingAddress, this.ShippingAddress));
            sb.Append(this.LogIfDifferent("ShippingCity", this.CustomerClone.ShippingCity, this.ShippingCity));
            sb.Append(this.LogIfDifferent("ShippingState", this.CustomerClone.ShippingState, this.ShippingState));
            sb.Append(this.LogIfDifferent("ShippingZip", this.CustomerClone.ShippingZip, this.ShippingZip));
            sb.Append(this.LogIfDifferent("ShippingCountry", this.CustomerClone.ShippingCountry, this.ShippingCountry));
            sb.Append(this.LogIfDifferent("BankName", this.CustomerClone.BankName, this.BankName));
            sb.Append(this.LogIfDifferent("AccountName", this.CustomerClone.AccountName, this.AccountName));
            sb.Append(this.LogIfDifferent("RoutingNumber", this.CustomerClone.RoutingNumber, this.RoutingNumber));

            //string acc_num_raw_clone = this.CustomerClone.acc
            if (!string.IsNullOrEmpty(this.LogIfDifferent("AccountNumber", this.CustomerClone.AccountNumber, this.AccountNumber)))
            {
                sb.Append(CommonUtility.Formatting.GetLogItemFormatted("AccountNumber", this.CustomerClone.AccountNumberMask, this.AccountNumberMask));
            }
            //sb.Append(this.LogIfDifferent("AccountNumber", this.CustomerClone.AccountNumber, this.AccountNumber));

            sb.Append(this.LogIfDifferent("BankAccountType", this.CustomerClone.BankAccountType, this.BankAccountType));

            if (!string.IsNullOrEmpty(this.LogIfDifferent("CardNumber", this.CustomerClone.CardNumber, this.CardNumber)))
            {
                sb.Append(CommonUtility.Formatting.GetLogItemFormatted("CardNumber", this.CustomerClone.CardNumberMask, this.CardNumberMask));
            }


            //sb.Append(this.LogIfDifferent("CardNumber", this.CustomerClone.CardNumberMask, this.CardNumberMask));
            sb.Append(this.LogIfDifferent("CardExpDate", this.CustomerClone.CardExpDate, this.CardExpDate));
            sb.Append(this.LogIfDifferent("UserUpdated", this.CustomerClone.UserUpdated, this.UserUpdated));
            //sb.Append(this.LogIfDifferent("DateUpdated", this.CustomerClone.DateUpdated.ToString("MM/dd/yyyy HH:mm:ss"), this.DateUpdated.ToString("MM/dd/yyyy HH:mm:ss")));


            return sb.ToString();
        }

        public string GetTransactionResponse()
        {
            Dictionary<string, string> di = new Dictionary<string, string>();

            di.Add("PostedDate", this.PostedDate.ToString());
            di.Add("StatusID", this.StatusID.ToString());
            di.Add("Message", this.Response.Message);
            di.Add("Status", this.Response.Status);
            di.Add("CardNumber", CommonUtility.Util.Right("    " + this.CardNumber, 4));
            di.Add("CustomerName", this.CustomerName);
            di.Add("BillingNameFirst", this.BillingFirstName);
            di.Add("BillingNameLast", this.BillingLastName);
            di.Add("Address", this.BillingAddress);
            di.Add("City", this.BillingCity);
            di.Add("State", this.BillingState);
            di.Add("Zip", this.ShippingZip);
            di.Add("Country", this.BillingCountry);
            di.Add("Phone", this.BillingPhone);
            di.Add("Fax", this.BillingFax);
            di.Add("Email", this.BillingEmail);
            di.Add("BankName", this.BankName);
            di.Add("AccountName", this.AccountName);
            di.Add("RoutingNumber", this.RoutingNumber);
            di.Add("AccountNumber", CommonUtility.Util.Right("    " + this.AccountNumber, 4));
            di.Add("CardExpirationDate", this.CardExpDate);
            di.Add("BankAccountType", this.BankAccountType);
            di.Add("ShippingAddress", this.ShippingAddress);
            di.Add("ShippingCity", this.ShippingCity);
            di.Add("ShippingState", this.ShippingState);
            di.Add("ShippingZip", this.ShippingZip);
            di.Add("ShippingCountry", this.ShippingCountry);


            return CommonUtility.Util.UriDictToString_NoQuestionMark(di);
        }

        public override string ToString()
        {
            Dictionary<string, string> di = new Dictionary<string, string>();

            di.Add("StatusID", this.StatusID.ToString());
            di.Add("CustomerID", this.CustomerID);
            di.Add("CustomerName", this.CustomerName);
            di.Add("BillingFirstName", this.BillingFirstName);
            di.Add("BillingLastName", this.BillingLastName);
            di.Add("BillingPhone", this.BillingPhone);
            di.Add("BillingFax", this.BillingFax);
            di.Add("BillingEmail", this.BillingEmail);
            di.Add("BillingAddress", this.BillingAddress);
            di.Add("BillingCity", this.BillingCity);
            di.Add("BillingState", this.BillingState);
            di.Add("BillingZip", this.BillingZip);
            di.Add("BillingCountry", this.BillingCountry);
            di.Add("ShippingAddress", this.ShippingAddress);
            di.Add("ShippingCity", this.ShippingCity);
            di.Add("ShippingState", this.ShippingState);
            di.Add("ShippingZip", this.ShippingZip);
            di.Add("ShippingCountry", this.ShippingCountry);
            di.Add("BankName", this.BankName);
            di.Add("AccountName", this.AccountName);
            di.Add("RoutingNumber", this.RoutingNumber);
            di.Add("AccountNumberMask", this.AccountNumberMask);
            di.Add("BankAccountType", this.BankAccountType);
            di.Add("CardNumberMask", this.CardNumberMask);
            di.Add("CardExpDate", this.CardExpDate);

            return CommonUtility.Util.UriDictToString(di);
        }



        public long PaymentTokenID { get; set; }
    }
}
