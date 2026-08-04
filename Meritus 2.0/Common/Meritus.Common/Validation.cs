using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Meritus.Common
{
    public static class Validation
    {

        #region REGEX
        // if you're using regex's keep them all defined here.

        private static Regex _AlphaNumeric = new Regex(@"^[\w]+$");
        private static Regex _Numbers = new Regex("[^\\d]");
        private static Regex _Numeric = new Regex(@"[0-9]+$");
        private static Regex _Email = new Regex(@"(([^<>()[\]\\.,;:\s@\""]+(\.[^<>()[\]\\.,;:\s@\""]+)*)|(\"".+\""))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$");
        private static Regex _Phone = new Regex(@"^\d{10}$");

        private static Regex _PhoneNumber = new Regex(@"^\D?(\d{3})\D?\D?(\d{3})\D?(\d{4})$");
        private static Regex _Zip = new Regex(@"^(\d{5}-\d{4}|\d{5}|\d{9})$|^([a-zA-Z]\d[a-zA-Z] \d[a-zA-Z]\d)$");
        private static Regex _TaxID = new Regex(@"^(\d{9})$");
        private static Regex _RoutingNumber = new Regex(@"^([0-9]{9})$");
        private static Regex _AccountNumber = new Regex(@"^\d{1,17}$");
        private static Regex _WebSite = new Regex(@"^(([\w]+:)?\/\/)?(([\d\w]|%[a-fA-f\d]{2,2})+(:([\d\w]|%[a-fA-f\d]{2,2})+)?@)?([\d\w][-\d\w]{0,253}[\d\w]\.)+[\w]{2,4}(:[\d]+)?(\/([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)*(\?(&?([-+_~.\d\w]|%[a-fA-f\d]{2,2})=?)*)?(#([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)?$");
        private static Regex _SSN = new Regex(@"(?!000)([0-6]\d{2}|7([0-6]\d|7[012]))([ -]?)(?!00)\d\d\3(?!0000)\d{4}$");

        #endregion

        #region IS_STAR

        public static bool IsNumeric(this string input, int length)
        {
            return _Numeric.IsMatch(input) && input.Length == length;
        }

        public static bool IsAlphaNumeric(this string input)
        {
            return IsAlphaNumeric(input, -1);
        }

        public static bool IsAlphaNumeric(this string input, int maxSize)
        {
            // coalesce it to be empty string if null
            string myinput = input ?? ""; 
            return _AlphaNumeric.IsMatch(myinput) && (maxSize < 0 || myinput.Length <= maxSize);
        }

        public static bool IsUID(this string input)
        {
            Guid result;
            return Guid.TryParse(input, out result);
        }

        public static bool IsValidDateTime(this string strdate)
        {
            DateTime dTransactionDate = new DateTime();

            return DateTime.TryParse(strdate, out dTransactionDate);
        }

        public static bool IsValidInt32(this string input)
        {
            int num;
            return int.TryParse(input, out num);
        }

        public static bool IsValidLong(this string input)
        {
            long num;
            return long.TryParse(input, out num);
        }

        public static bool IsValidDec(this string input)
        {
            decimal num;
            return decimal.TryParse(input, out num);
        }

        /// <summary>
        /// Determines if an email is valid or not.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static bool IsValidEmail(this string email)
        {
            // force it to empty string if null is passed in.
            if (string.IsNullOrEmpty(email))
                return false;
            
            return _Email.IsMatch(email.Trim(), 0);
        }

        /// <summary>
        /// Determines if an phone number is valid or not.
        /// </summary>
        /// <param name="phone"></param>
        /// <returns></returns>
        public static bool IsValidPhoneNumber(string phone)
        {
            // force it to empty string if null is passed in.
            phone = phone ?? "";

            string[] str = phone.Split('x');

            if (str.Length > 0)
            {
                string phoneNo = str[0].Trim();

                if (!string.IsNullOrWhiteSpace(phoneNo))
                {
                    return _PhoneNumber.IsMatch(phoneNo, 0) || _Phone.IsMatch(GetNumbersFromString(phoneNo),0);
                }
            }

            return false;
        }
                
        /// <summary>
        /// Determines if an zip code is valid or not.
        /// </summary>
        /// <param name="zipcode"></param>
        /// <returns></returns>
        public static bool IsValidZip(string zipcode)
        {
            // force it to empty string if null is passed in.
            zipcode = zipcode ?? "";
            return _Zip.IsMatch(zipcode.Trim(), 0);
        }
                
        /// <summary>
        /// Determines if an tax id is valid or not.
        /// </summary>
        /// <param name="taxid"></param>
        /// <returns></returns>
        public static bool IsValidTaxID(string taxid)
        {
            // force it to empty string if null is passed in.
            taxid = taxid ?? "";
            return _TaxID.IsMatch(taxid.Trim(), 0);
        }
        
        /// <summary>
        /// Determines if an routing number is valid or not.
        /// </summary>
        /// <param name="routingnumber"></param>
        /// <returns></returns>
        public static bool IsValidRoutingNumber(string routingnumber)
        {
            // force it to empty string if null is passed in.
            routingnumber = routingnumber ?? "";
            return _RoutingNumber.IsMatch(routingnumber.Trim(), 0);
        }
        
        /// <summary>
        /// Determines if an account number is valid or not.
        /// </summary>
        /// <param name="accountnumber"></param>
        /// <returns></returns>
        public static bool IsValidAccountNumber(string accountnumber)
        {
            // force it to empty string if null is passed in.
            accountnumber = accountnumber ?? "";
            return _AccountNumber.IsMatch(accountnumber.Trim(), 0);
        }

        /// <summary>
        /// Determines if an website is valid or not.
        /// </summary>
        /// <param name="website"></param>
        /// <returns></returns>
        public static bool IsValidWebsite(this string website)
        {
            // force it to empty string if null is passed in.
            website = website ?? "";
            return _WebSite.IsMatch(website.Trim(), 0);
        }

        /// <summary>
        /// Determines if an SSN is valid or not.
        /// </summary>
        /// <param name="website"></param>
        /// <returns></returns>
        public static bool IsValidSSN(string SSN)
        {
            // force it to empty string if null is passed in.
            SSN = SSN ?? "";
            return _SSN.IsMatch(SSN.Trim(), 0);
        }

        #endregion

        #region IF_UNDERSCORE_STAR

        public static bool if_b(object o, bool default_boolean)
        {
            if (o == null)
            {
                return default_boolean;
            }
            else if (o == DBNull.Value)
            {
                return default_boolean;
            }
            else if (Convert.ToString(o) == "")
            {
                return default_boolean;
            }
            else if (Convert.ToString(o).Trim() == "0" || Convert.ToString(o).Trim().ToLower() == "false")
            {
                return false;
            }
            else if (Convert.ToString(o).Trim() == "1" || Convert.ToString(o).Trim().ToLower() == "true")
            {
                return true;
            }
            else
            {
                return default_boolean;
            }
        }

        /// <summary>
        /// pulls string from the object, returns empty string on default.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static string if_s(object o)
        {
            return if_s(o, "");
        }

        /// <summary>
        /// pulls string from the object, returns default_str
        /// </summary>
        /// <param name="o"></param>
        /// <param name="default_str"></param>
        /// <returns></returns>
        public static string if_s(object o, string default_str)
        {
            if (o == null)
            {
                return default_str;
            }
            else if (o == DBNull.Value)
            {
                return default_str;
            }
            else
            {
                return o.ToString();
            }
        }

        /// <summary>
        /// if null or dbnull, then return c# datetime min value
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static DateTime if_d(object o)
        {
            return if_d(o, DateTime.MinValue);
        }
               
        /// <summary>
        /// use to determine if a datetime is equal to DateTime.MinValue
        /// if it is then return a System.DBNull.Value so that we can
        /// pass in a null value for a SQL parameter 
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static object DBNullDate(this DateTime d)
        {
            if (d == DateTime.MinValue)
                return System.DBNull.Value;

            return d;
        }

        public static DateTime if_d(object o, DateTime dt)
        {
            if (o == null)
            {
                return dt;
            }
            else if (o == DBNull.Value)
            {
                return dt;
            }
            else
            {
                return (DateTime)o;
            }
        }

        public static DateTime if_date(string o, DateTime dt)
        {
            if (o == null)
            {
                return dt;
            }
            else if (o == string.Empty)
            {
                return dt;
            }
            else
            {
                if (IsValidDateTime(o))
                    return DateTime.Parse(o);
            }
            return dt;
        }


        /// <summary>
        /// returns an integer from the object (ie string), puts default_int otherwise.
        /// </summary>
        /// <param name="o"></param>
        /// <param name="default_int"></param>
        /// <returns></returns>
        public static int if_i(object o, int default_int)
        {
            if (o == null)
            {
                return default_int;
            }
            else if (o == DBNull.Value)
            {
                return default_int;
            }
            else if (o.ToString() == "")
            {
                return default_int;
            }
            else if (GetNumbersFromString(o.ToString()) == o.ToString().Trim())
            {
                return Convert.ToInt32(o);
            }
            else
            {
                return default_int;
            }
        }

        /// <summary>
        /// returns a long from the object (ie string), puts default_long otherwise.
        /// </summary>
        /// <param name="o"></param>
        /// <param name="default_int"></param>
        /// <returns></returns>
        public static long if_l(object o, long default_long)
        {
            if (o == null)
            {
                return default_long;
            }
            else if (o == DBNull.Value)
            {
                return default_long;
            }
            else if (o.ToString() == "")
            {
                return default_long;
            }
            else if (Validation.GetNumbersFromString(o.ToString()) == o.ToString())
            {
                return Convert.ToInt64(o);
            }
            else
            {
                return default_long;
            }
        }

        public static decimal if_dec(object o, decimal default_d)
        {

            if (o == null)
            {
                return default_d;
            }
            else if (o == DBNull.Value)
            {
                return default_d;
            }
            else if (o.ToString() == "")
            {
                return default_d;
            }
            else if (Validation.IsValidDec(o.ToString()) == true)
            {
                return Convert.ToDecimal(o);
            }
            else
            {
                return default_d;
            }
        }

        /// <summary>
        /// pulls value from dictionary if value exists for given key
        /// </summary>
        /// <param name="di"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string if_di(Dictionary<string, string> di, string key)
        {
            return Validation.if_di(di, key, "");
        }

        /// <summary>
        /// pulls value from dictionary if value exists for given key, otherwise returns default_str
        /// </summary>
        /// <param name="di"></param>
        /// <param name="key"></param>
        /// <param name="default_str"></param>
        /// <returns></returns>
        public static string if_di(Dictionary<string, string> di, string key, string default_str)
        {

            if (di == null)
            {
                return default_str;
            }
            else if (di.ContainsKey(key))
            {
                return di[key];
            }
            else
            {
                return default_str;
            }
        }

        public static object if_ht(Hashtable ht, string key, object default_value)
        {
            if (ht == null)
            {
                return default_value;
            }
            else if (ht.ContainsKey(key))
            {
                return ht[key];
            }
            else
            {
                return default_value;
            }
        }

        #endregion

        #region GET_STAR

        public static string GetNumbersFromString(this string string_containing_numbers)
        {
            return string.Join(null, _Numbers.Split(string_containing_numbers));
        }

        #endregion

    }
}
