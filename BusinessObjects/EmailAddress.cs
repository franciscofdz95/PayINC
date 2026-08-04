using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// Reflects db's EmailAddressType
    /// </summary>
    public enum EmailAddressTypes
    {
        From = 1,
        To = 2,
        CC = 3,
        BCC = 4
    }

    /// <summary>
    /// A single Email Address. Address must have a type (From,To,CC,BCC) in order to be used.
    /// </summary>
    [Serializable]
    public class EmailAddress
    {

        
        private int emailAddressID = 0;
        public int EmailAddressID
        {
            get
            {
                if (this.type == null) { throw new System.Exception("Missing Address Type"); }
                return emailAddressID;
            }
            set
            {
                emailAddressID = value;
            }
        }

        private string address = string.Empty;
        public string Address
        {
            get
            {
                if (this.type == null) { throw new System.Exception("Missing Address Type"); }
                return address;
            }
            set
            {
                address = value;
            }
        }

        private EmailAddressTypes? type;
        public EmailAddressTypes? Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }

        public static bool IsEmailAddressValid(string emailAddress)
        {
            return CommonUtility.Util.IsValidEmail(emailAddress);
        }

        public override string ToString()
        {
            return this.Address;
        }

    }
}
