using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class OTPKey
    {
        int _OTPKeyID;
        int _MerchantID;
        string _MerchantKey;
        string _SecretKey;
        string _EmailAddress;
        bool _IsValid;
        string _CreatedBy;
        DateTime _DateCreated;
        string _UpdatedBy;
        DateTime _DateUpdated;
        int _Counter;
        int _KeyAttempts = 0;
        string _SecondaryEmailAddress;

        public int OTPKeyID
        {
            set { _OTPKeyID = value; }
            get { return _OTPKeyID; }
        }

        public int MerchantID
        {
            set { _MerchantID = value; }
            get { return _MerchantID; }
        }

        public string MerchantKey
        {
            set { _MerchantKey = value; }
            get { return _MerchantKey; }
        }

        public string SecretKey
        {
            set { _SecretKey = value; }
            get { return _SecretKey; }
        }

        public string EmailAddress
        {
            set { _EmailAddress = value; }
            get { return _EmailAddress; }
        }

        public bool IsValid
        {
            set { _IsValid = value; }
            get { return _IsValid; }
        }

        public string CreatedBy
        {
            set { _CreatedBy = value; }
            get { return _CreatedBy; }
        }

        public DateTime DateCreated
        {
            set { _DateCreated = value; }
            get { return _DateCreated; }
        }

        public string UpdatedBy
        {
            set { _UpdatedBy = value; }
            get { return _UpdatedBy; }
        }

        public DateTime DateUpdated
        {
            set { _DateUpdated = value; }
            get { return _DateUpdated; }
        }

        public int Counter
        {
            set { _Counter = value; }
            get { return _Counter; }
        }
        
        public int KeyAttempts
        {
            set { _KeyAttempts = value; }
            get { return _KeyAttempts; }
        }
        //Start Code added for PXP-16258
        public string SecondaryEmailAddress
        {
            set { _SecondaryEmailAddress = value; }
            get { return _SecondaryEmailAddress; }
        }
        //End Code added for PXP-16258
        
    }
}
