using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ZeusBusinessProfile
    {
        public int BusinessProfileID
        {
            get;
            set;
        }
        public DateTime? DateCreated
        {
            get;
            set;
        }
        public string UserCreated
        {
            get;
            set;
        }
        public DateTime? DateModified
        {
            get;
            set;
        }
        public string UserModified
        {
            get;
            set;
        }
        public string ResponseXML
        {
            get;
            set;
        }
        public int MerchantID
        {
            get;
            set;
        }
        public string ReqOpInitials
        {
            get;
            set;
        }
        public string ReqSubCode
        {
            get;
            set;
        }
        public string ReqBusinessName
        {
            get;
            set;
        }
        public string ReqCurrentAddress
        {
            get;
            set;
        }
        public string ReqCurrentAddressStreet
        {
            get;
            set;
        }
        public string ReqCurrentAddressCity
        {
            get;
            set;
        }
        public string ReqCurrentAddressState
        {
            get;
            set;
        }
        public string ReqCurrentAddressZip
        {
            get;
            set;
        }
        public string ReqVendorNumber
        {
            get;
            set;
        }
        public string ReqCustomerName
        {
            get;
            set;
        }
        public string ReqOwnerLastName
        {
            get;
            set;
        }
        public string ReqOwnerFirstName
        {
            get;
            set;
        }
        public string ReqOwnerSSN
        {
            get;
            set;
        }
        public string ReqOwnerAddressStreet
        {
            get;
            set;
        }
        public string ReqOwnerAddressCity
        {
            get;
            set;
        }
        public string ReqOwnerAddressState
        {
            get;
            set;
        }
        public string ReqOwnerAddressZip
        {
            get;
            set;
        }
        public int ResCreditScore
        {
            get;
            set;
        }
        public DateTime? ResCreditReportDate
        {
            get;
            set;
        }
        public DateTime? ResLastTradeDate
        {
            get;
            set;
        }
        public int ResNumOfTrade
        {
            get;
            set;
        }
        public decimal ResRealEstateLoanBalance
        {
            get;
            set;
        }
        public bool IsCurrent
        {
            get;
            set;
        }
        [ParameterIgnore()]
        public int DocID
        {
            get;
            set;
        }
        [ParameterIgnore()]
        public DateTime LastCreditDate
        { get; set; }
    }
}
