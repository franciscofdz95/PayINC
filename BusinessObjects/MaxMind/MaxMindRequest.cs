using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace PaymentXP.BusinessObjects
{
    public class MaxMindRequest
    {
        //Required
        public string i;
        public string city;
        public string region;
        public string postal;
        public string country;
        public string license_key;

        public string domain;
        public string bin;
        public string binName;
        public string binPhone;
        public string custPhone;
        public string requested_type;
        public string forwardedIP;
        public string emailMD5;
        public string usernameMD5;
        public string passwordMD5;
        public string shipAddr;
        public string shipCity;
        public string shipRegion;
        public string shipPostal;
        public string shipCountry;
        public string txnID;
        public string sessionID;
        public string user_agent;
        public string accept_language;


        public static string ExtractDomainFromEmail(string emailaddress)
        {
            try
            {
                if (string.IsNullOrEmpty(emailaddress))
                    return string.Empty; ;

                string email = emailaddress;
                int startIndex = email.IndexOf("@");
                int endIndex = email.IndexOf(".", startIndex);
                string domain = email.Substring(startIndex + 1, email.Length - startIndex -1);

                return domain;
            }
            catch (Exception exc)
            {
                return string.Empty;
            }
        } 

        public static string GetMD5Hash(string input)
        {
            // Create a new instance of the MD5CryptoServiceProvider object.
            MD5 md5Hasher = MD5.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));
            
            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }


        //public static string GetMD5Hash(string input)
        //{
        //    System.Security.Cryptography.MD5CryptoServiceProvider x = new System.Security.Cryptography.MD5CryptoServiceProvider();
        //    byte[] bs = System.Text.Encoding.UTF8.GetBytes(input);
        //    bs = x.ComputeHash(bs);
        //    System.Text.StringBuilder s = new System.Text.StringBuilder();
        //    foreach (byte b in bs)
        //    {
        //        s.Append(b.ToString("x2").ToLower());
        //    }
        //    string password = s.ToString();
        //    return password;
        //}


    }
}
