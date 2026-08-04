using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public static class RDRReseller
    {
        public static readonly List<string> _codes = new List<string>() { "10.1","10.2","10.3","10.4","10.5","10.5","10.5","11.1","11.2","11.3"
                                                                        ,"12.1","12.2","12.3","12.4","12.5","12.6","12.6.1","12.6.2","12.7","13.1"
                                                                        ,"13.2","13.3","13.4","13.5","13.6","13.7","13.8","13.9" };

        private static readonly int[] _categories = new int[] { 10, 11, 12, 13 };

        public static bool PersonalAccountValidate(string BIN)
        {
            return BIN.Length == 6;
        }
        public static bool TransactionDateValidate(string date)
        {
            DateTime _date;
            return DateTime.TryParse(date, out _date);
        }
        public static bool TransactionAmountValidate(decimal amount)
        {
            if (amount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool TransactionCurrencyCodeValidate(string code)
        {
            return code.Length == 3 ? true : false;
        }
        public static bool PurchaseIdentifierValidate(string id)
        {
            return string.IsNullOrEmpty(id);
        }

        public static bool DisputeCategoryValidate(int IdCategory)
        {
            return _categories.Contains(IdCategory);
        }

        public static bool DisputeConditionCodeValidate(string codeCondition)
        {
            return _codes.Contains(codeCondition);
        }

    }

    public enum AttributesRDR
    {
        PersonalAccount = 1,
        TransactionDate = 2,
        TransactionAmount = 3,
        TransactionCurrencyCode = 4,
        PurchaseIdentifier = 5,
        DisputeCategory = 6,
        DisputeConditionCode = 7
    }

}
//10 - Fraud / 11 - Authorization / 12 - Processing Error / 13 - Consumer

//10.1 - EMV Liability Shift Counterfeit Fraud
//10.2 - EMV Liability Shift Non - Counterfeit Fraud
//10.3 - Other Fraud - Card Present Environment
//10.4 - Other Fraud - Card Absent Environment
//10.5 - Visa Fraud Monitoring Program
//11.1 - Card Recovery Bulletin
//11.2 - Declined Authorization
//11.3 - No Authorization
//12.1 - Late Presentment
//12.2 - Incorrect Transaction Code
//12.3 - Incorrect Currency
//12.4 - Incorrect Account Number
//12.5 - Incorrect Amount
//12.6 - Duplicate Processing / Paid by Other Means
//12.6.1 - Duplicate Processing
//12.6.2 - Paid by Other Means
//12.7 - Invalid Data
//13.1 - Merchandise / Services Not Received
//13.2 - Cancelled Recurring
//13.3 - Not as Described or Defective Merchandise / Services
//13.4 - Counterfeit Merchandise
//13.5 – Misrepresentation
//13.6 - Credit Not Processed
//13.7 - Cancelled Merchandise / Services
//13.8 - Original Credit Transaction Not Accepted
//13.9 - Non - Receipt of Cash or Load Transaction Value