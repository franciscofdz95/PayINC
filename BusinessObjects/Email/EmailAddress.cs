using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Email
{
    public enum EmailAddressTypes
    {
        From,
        To,
        CC,
        BCC,
    }

    public class EmailAddress
    {
        private int emailAddressID = 0;
        public int EmailAddressID
        {
            get
            {
                return emailAddressID;
            }
            set
            {
                emailAddressID = value; 
            }
        }

        //private string emailAddress = string.Empty;
        //public string EmailAddress
        //{
        //    get
        //    {
        //        return emailAddress;
        //    }
        //    set
        //    {
        //        emailAddress = value;
        //    }
        //}

        public static bool IsValidEmail(string email)
        {
            // Return true if strIn is in valid e-mail format.
            //return Regex.IsMatch(strIn, @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");
            return false;//left this temporarily
        }


        //there are different types of email addresses
        /* Receipt Emails
         * Alert Emails
         * NotificationEmails
         * AdministrativeEmails
         */
    }
}
