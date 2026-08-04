using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ZeusPremierProfile
    {
        public int PremierProfileID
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
        public string ReqBusinessTaxID
        {
            get;
            set;
        }
        public DateTime? ResCreditReportDate
        {
            get;
            set;
        }
        public int ResIntelliScore
        {
            get;
            set;
        }
        public string ResIntelliRiskLevel
        {
            get;
            set;
        }
        public int ResFinancialStabilityScore
        {
            get;
            set;
        }
        public string ResFinancialStabilityRiskLevel
        {
            get;
            set;
        }
        public int ResDBT
        {
            get;
            set;
        }
        public int ResYearsOnFile
        {
            get;
            set;
        }
        public DateTime? ResIncorporationDate
        {
            get;
            set;
        }
        public string ResCurrentStatus
        {
            get;
            set;
        }
        public bool ResOFACMatch
        {
            get;
            set;
        }
        public string ResOFACDescription
        {
            get;
            set;
        }
        public string ResIncorporationState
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
        { get; set; }
        [ParameterIgnore()]
        public DateTime LastCreditDate
        { get; set; }
    }
}
