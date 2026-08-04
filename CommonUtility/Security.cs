using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using System.Web;
using System.Linq;
using System.Web.UI.DataVisualization.Charting;

namespace CommonUtility
{
    public class Security
    {
        static Crypto crypto = new Crypto();
        // TAKEN DIRECTLY FROM: http://msdn.microsoft.com/en-us/library/system.security.cryptography.md5.aspx

        // Hash an input string and return the hash as
        // a 32 character hexadecimal string.
        public static string getMd5Hash(string input)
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

        // Verify a hash against a string.
        public static bool verifyMd5Hash(string input, string hash)
        {
            // Hash the input.
            string hashOfInput = getMd5Hash(input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Given a Hashtable object, build the md5 hash for it's parameters.
        /// </summary>
        /// <param name="ht"></param>
        /// <returns></returns>
        public static string GenerateMD5ForObject(Hashtable ht)
        {
            //NOTE: only calculates on int, dec, string, and boolean. currently, we dont calculate for other types.

            StringBuilder sb = new StringBuilder();

            if (ht != null)
            {

                // sort keys!!

                List<string> liKeys = new List<string>();
                foreach (string key in ht.Keys)
                {
                    liKeys.Add(key);
                }
                liKeys.Sort();

                foreach (string key in liKeys)
                {
                    string mytype = "System.String";
                    string mystr = "";

                    if (ht[key] != null)
                    {
                        Type t = ht[key].GetType();
                        mytype = t.ToString();

                        switch (mytype)
                        {
                            case "System.Int32":
                                mystr = ((int)ht[key]).ToString();
                                break;

                            case "System.Decimal":
                                mystr = string.Format("{0:f}", (decimal)ht[key]);
                                break;

                            case "System.String":
                                mystr = ((string)ht[key]).ToString();
                                break;

                            case "System.Boolean":
                                mystr = ((Boolean)ht[key]).ToString();
                                break;
                        }

                    }

                    sb.Append(string.Format("|{0}:{1}", key, mystr));
                }
            }

            return Security.getMd5Hash(sb.ToString());
        }
        public static string CreateTokenData(string value, char[] separetor = null, DateTimeIntervalType interval = DateTimeIntervalType.Days, int period = 1, DateTime? expirationDate = null)
        {
            if (separetor == null || string.IsNullOrWhiteSpace(separetor[0].ToString()))
                separetor = new char[] { '_' };

            var date = expirationDate == null ? DateTimeUtil.AddDate(period, interval, DateTime.UtcNow).ToString() : expirationDate.ToString();
            string tokenTmp = crypto.Encrypt(value + separetor[0] + date);
            byte[] tokenByte = Encoding.ASCII.GetBytes(tokenTmp);
            string token = Convert.ToBase64String(tokenByte);
            return token;
        }
        public static string[] GetTokenValue(string token, char[] separator = null)
        {
            if (separator == null || string.IsNullOrWhiteSpace(separator[0].ToString()))
                separator = new char[] { '_' };
            byte[] data = Convert.FromBase64String(token);
            string value = crypto.Decrypt(Encoding.ASCII.GetString(data, 0, data.Length));
            return value.Split(separator);
        }
    }
}
