using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Collections;
using System.Reflection;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace CommonUtility
{
    public static class Util
    {
        public enum ePasswordError 
        {
            UnknownFailure = 0,
            CurrentPasswordMismatch = -1,
            UsedWithinLastXAttempts = -2
        }
        //PXP:5768: Ani: Zeus: Rename 'Cambridge' office as 'London'
        public enum Offices
        {
            NoOffice = -1,
            Irvine = 1,
            Montreal = 2,
            London = 3,
            Gatineau = 4,
            LosAngeles = 5,
            Dallas = 6
        }

        public static bool IsValidGuid(string input)
        {
            try
            {
                Guid g = new Guid(input);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static bool IsValidInt32(string input)
        {
            try
            {
                int num = Int32.Parse(input);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static bool IsValidLong(string input)
        {
            try
            {
                long num = long.Parse(input);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static bool IsValidDec(string input)
        {
            try
            {
                decimal num = decimal.Parse(input);
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Takes a url formatted string and returns a dictionary
        /// </summary>
        /// <param name="pUrl"></param>
        /// <returns></returns>
        public static Dictionary<string, string> UrlToDict(string pUrl)
        {
            Dictionary<string, string> diResponse = null;

            if (pUrl.Trim() != "")
            {
                string[] arr = pUrl.Split(new char[] { '&' });

                if (arr.Length > 0)
                {
                    diResponse = new Dictionary<string, string>();

                    foreach (string item in arr)
                    {
                        string[] kvp = item.Split(new char[] { '=' });

                        if (kvp.Length == 1)
                        {
                            // for the case where there is only a LHS
                            if (kvp[0].Trim() != "" & !diResponse.ContainsKey(kvp[0]))
                            {
                                diResponse.Add(kvp[0], "");
                            }
                        }
                        else if (kvp.Length == 2)
                        {
                            // for the case where there is both a LHS and RHS
                            if (kvp[0].Trim() != "" && kvp[1].Trim() != "" && !diResponse.ContainsKey(kvp[0]))
                            {
                                diResponse.Add(kvp[0], kvp[1]);
                            }
                        }
                    }
                }
            }
            return diResponse;
        }

        /// <summary>
        /// takes in a dictionary and returns a url formatted string.
        /// </summary>
        /// <param name="diUrl"></param>
        /// <returns></returns>
        public static string DictToUrl(Dictionary<string, string> diUrl)
        {
            return DictToUrl(diUrl, false);
        }

        /// <summary>
        ///  takes in a dictionary and returns a url formatted string.
        /// </summary>
        /// <param name="diUrl"></param>
        /// <param name="prependQuestionMark">set to true of you want the leading "?"</param>
        /// <returns></returns>
        public static string DictToUrl(Dictionary<string, string> diUrl, bool prependQuestionMark)
        {
            int count = 0;
            string delim = "&";

            StringBuilder sb = new StringBuilder();
            if (diUrl != null && diUrl.Count > 0)
            {
                foreach (KeyValuePair<string, string> kvp in diUrl)
                {
                    if (count == 0)
                    {
                        delim = (prependQuestionMark == true) ? "?" : "";
                    }
                    else
                    {
                        delim = "&";
                    }

                    sb.Append(string.Format("{0}{1}={2}", delim, kvp.Key, kvp.Value));
                    ++count;
                }
            }
            return sb.ToString();
        }

        public static string GetFriendlyDateDiffLeft(DateTime dtTarget)
        {
            return GetFriendlyDateDiffLeft(dtTarget, DateTime.Now);
        }
        public static string GetFriendlyDateDiffLeft(DateTime dtTarget, DateTime dtCurrent)
        {
            string ret = "";

            if (dtTarget.Date == dtCurrent.Date)
            {
                return "Today";
            }
            else if (dtTarget.Date < dtCurrent.Date)
            {
                return dtTarget.ToString();
            }



            TimeSpan dr = dtTarget.Subtract(dtCurrent);


            if (dr.Days >= 1)
            {
                ret = (dr.Days + 1).ToString() + " days left";
            }
            else if (dr.TotalHours <= 24)
            {
                ret = "1 day left";
            }
            else
            {
                ret = dtTarget.ToString();
            }

            return ret;
        }


        /// <summary>
        /// returns seconds/minutes/hours/days ago string
        /// </summary>
        /// <param name="dtTarget"></param>
        /// <returns></returns>
        public static string GetFriendlyDateDiff(DateTime dtTarget)
        {
            return Util.GetFriendlyDateDiff(dtTarget, DateTime.Now);
        }

        /// <summary>
        /// returns seconds/minutes/hours/days ago string
        /// </summary>
        /// <param name="dtTarget"></param>
        /// <param name="dtCurrent"></param>
        /// <returns></returns>
        public static string GetFriendlyDateDiff(DateTime dtTarget, DateTime dtCurrent)
        {
            string ret = "";
            TimeSpan dr = dtCurrent.Subtract(dtTarget);

            if (dr.TotalSeconds >= 0 && dr.TotalSeconds < 60)
            {
                if (dr.TotalSeconds == 1)
                {
                    ret = dr.Seconds.ToString() + " second ago";
                }
                else
                {
                    ret = dr.Seconds.ToString() + " seconds ago";
                }
            }
            else if (dr.TotalSeconds >= 60 && dr.TotalSeconds < 3600) // 60 x 60
            {
                if (dr.Minutes == 1)
                {
                    ret = dr.Minutes.ToString() + " minute ago";
                }
                else
                {
                    ret = dr.Minutes.ToString() + " minutes ago";
                }
            }
            else if (dr.TotalSeconds >= 3600 && dr.TotalSeconds < 86400) // 60m x 60h x 24hours
            {
                if (dr.Hours == 1)
                {
                    ret = dr.Hours.ToString() + " hour ago";
                }
                else
                {
                    ret = dr.Hours.ToString() + " hours ago";
                }
            }
            else if (dr.TotalSeconds >= 86400 && dr.TotalSeconds < 1209600) // 60 x 60 x 24hours x 14 days
            {
                // TODO: add 1 day to this.

                if (dr.Days == 1)
                {
                    ret = dr.Days.ToString() + " day ago";
                }
                else
                {
                    ret = dr.Days.ToString() + " days ago";
                }
            }
            else
            {
                ret = dtTarget.ToString();
            }

            return ret;
        }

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
            return Util.if_s(o, "");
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
        /// Fady Massoud PXP-16274 pulls string from the object, returns default_str
        /// Check Max No. of Characters
        /// </summary>
        /// <param name="o"></param>
        /// <param name="default_str"></param>
        /// <returns></returns>
        public static string if_s(object o, int MaxChar = 0)
        {
            string _return = string.Empty;
            if (o != null || o != DBNull.Value)
            {
                _return = o.ToString();
                if (MaxChar > 0 && _return.Length > MaxChar)
                {
                    _return = _return.Substring(0, MaxChar);
                }
            }
            return _return;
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
            else if (Util.GetNumbersFromString(o.ToString()) == o.ToString().Trim())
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
            else if (Util.GetNumbersFromString(o.ToString()) == o.ToString())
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
            else if (CommonUtility.Util.IsValidDec(o.ToString()) == true)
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
            return Util.if_di(di, key, "");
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

        /// <summary>
        /// strips out everything except number numbers. ie. good for cleaning telephone numbers
        /// </summary>
        /// <param name="phone"></param>
        /// <returns></returns>
        public static string GetNumbersFromString(string phone)
        {
            return string.Join(null, System.Text.RegularExpressions.Regex.Split(phone, "[^\\d]"));
        }

        /// <summary>
        /// Determines if an email is valid or not.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static bool IsValidEmail(string email)
        {
            // force it to empty string if null is passed in.
            email = email ?? "";

            //For valid email format info, go to: http://en.wikipedia.org/wiki/Email_address
            Regex valid_email = new Regex(@"(([^<>()[\]\\.,;:\s@\""]+(\.[^<>()[\]\\.,;:\s@\""]+)*)|(\"".+\""))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$");

            return valid_email.IsMatch(email.Trim(), 0);
        }
        public static void ValidateBillingEmail(ref string BillingEmail, ref string Request, ref string StatusName)
        {
            if (!IsValidEmail(BillingEmail)
                || (BillingEmail.Split('@').Length - 1) > 1
                || BillingEmail.IndexOf(" ") >= 0
                || BillingEmail.Split('@')[1].IndexOf("_") >= 0 //Validating domain
                || BillingEmail.Split('@')[0].Length > 64) //Validating user name of email
            {
                BillingEmail = null;
                var reqTmp = HttpUtility.ParseQueryString(Request);
                reqTmp.Set("EmailAddress", "");
                Request = reqTmp.ToString();
                StatusName = "521";
            }
        }

        public static string IsValidEmailList(string emaillist)
        {
            // force it to empty string if null is passed in.
            emaillist = emaillist ?? "";

            string error = string.Empty;

            string[] emails = emaillist.Split(new char[] { ',', ';' });

            foreach (string email in emails)
            {
                string clean_email = email.Trim();

                // if email is empty, then we just skip.
                if (!string.IsNullOrEmpty(clean_email))
                {
                    if (!IsValidEmail(clean_email))
                    {
                        error += clean_email + ";";
                    }
                }
            }

            return error;

        }

        /// <summary>
        /// takes in the query portion of a uri and returns the dictionary equivalent of that.
        /// </summary>
        /// <param name="uri_query"></param>
        /// <returns></returns>
        public static Dictionary<string, string> UriQueryToDict(string uri_query)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            if (uri_query.StartsWith("?") == true)
            {
                uri_query = uri_query.TrimStart(new char[] { '?' });
            }

            string[] arrQuery = uri_query.Split(new char[] { '&' });

            foreach (string str in arrQuery)
            {
                string[] couple = str.Split(new char[] { '=' });

                if (couple.Length > 0 // array must contain something.
                    && couple[0].Trim() != "" // we dont store empty string as keys
                    && !dict.ContainsKey(couple[0].Trim()) // dont store it if the key already exists
                    )
                {
                    if (couple.Length == 1)
                    {
                        dict.Add(couple[0], "");
                    }
                    else if (couple.Length == 2)
                    {
                        dict.Add(couple[0], couple[1]);
                    }

                }
            }

            return dict;
        }

        /// <summary>
        /// does the opposite of UriQueryToDict()
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static string UriDictToString(Dictionary<string, string> dict)
        {
            StringBuilder sb = new StringBuilder();
            int count = 0;
            foreach (KeyValuePair<string, string> kvp in dict)
            {
                sb.Append(string.Format("{0}{1}={2}", (count++ == 0) ? "?" : "&", kvp.Key, kvp.Value));
            }
            return sb.ToString();
        }

        public static string UriDictToString_NoQuestionMark(Dictionary<string, string> dict)
        {
            StringBuilder sb = new StringBuilder();
            int count = 0;
            foreach (KeyValuePair<string, string> kvp in dict)
            {
                sb.Append(string.Format("{0}{1}={2}", (count++ == 0) ? "" : "&", kvp.Key, kvp.Value));
            }
            return sb.ToString();
        }

        /// <summary>
        /// takes in a list string and returns a delimited value
        /// </summary>
        /// <param name="li"></param>
        /// <param name="delimiter"></param>
        /// <returns></returns>
        public static string implode(List<string> li, string delimiter)
        {
            if (delimiter.Length > 1)
            {
                StringBuilder sb = new StringBuilder();
                int i = 1;
                int max = li.Count;
                foreach (string str in li)
                {
                    sb.Append(str);
                    if (i < max)
                    {
                        sb.Append(delimiter);
                    }
                    ++i;
                }
                return sb.ToString();
            }

            if (delimiter.Length == 1)
            {
                char c = delimiter[0];

                StringBuilder sb = new StringBuilder();
                foreach (string str in li)
                {
                    sb.Append(str + c.ToString());
                }
                return sb.ToString().TrimEnd(new char[] { c });
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                foreach (string str in li)
                {
                    sb.Append(str);
                }
                return sb.ToString();
            }


        }

        public static string TruncateText(string str, int maxlen)
        {
            return (str.Length > maxlen) ? str.Substring(0, maxlen) + "..." : str;
        }

        public static bool IsValidDateTime(string strdate)
        {
            DateTime dTransactionDate = new DateTime();
            return DateTime.TryParse(strdate, out dTransactionDate);
        }

        public static string EscapeJSON(string raw)
        {
            string ret = "";
            if (!string.IsNullOrEmpty(raw))
            {
                ret = raw.ToString().Replace("'", "\'").Replace("\"", "\\\"");
            }
            return ret;
        }

        static public string EncodeTo64(string toEncode)
        {

            byte[] toEncodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(toEncode);

            string returnValue = System.Convert.ToBase64String(toEncodeAsBytes);

            return returnValue;

        }

        static public string DecodeFrom64(string encodedData)
        {

            byte[] encodedDataAsBytes = System.Convert.FromBase64String(encodedData);

            string returnValue = System.Text.ASCIIEncoding.ASCII.GetString(encodedDataAsBytes);

            return returnValue;

        }

        public static bool IsBase64String(string s)
        {
            s = s.Trim();
            return (s.Length % 4 == 0) && Regex.IsMatch(s, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);

        }

        /// <summary>
        /// returns a timestamp string down to the millisecond.
        /// </summary>
        /// <returns></returns>
        static public string GetDateTimeStamp()
        {
            return string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), DateTime.Now.Millisecond.ToString().PadRight(3, '0'));
        }


        /// <summary>
        /// Function to get byte array from a file
        /// </summary>
        /// <param name="_FileName">File name to get byte array</param>
        /// <returns>Byte Array</returns>
        public static byte[] FileToByteArray(string _FileName)
        {
            byte[] _Buffer = null;

            // Open file for reading
            System.IO.FileStream _FileStream = new System.IO.FileStream(_FileName, System.IO.FileMode.Open, System.IO.FileAccess.Read);

            // attach filestream to binary reader
            System.IO.BinaryReader _BinaryReader = new System.IO.BinaryReader(_FileStream);

            // get total byte length of the file
            long _TotalBytes = new System.IO.FileInfo(_FileName).Length;

            // read entire file into buffer
            _Buffer = _BinaryReader.ReadBytes((Int32)_TotalBytes);

            // close file reader
            _FileStream.Close();
            _FileStream.Dispose();
            _BinaryReader.Close();


            return _Buffer;
        }

        /// <summary>
        /// Function to save byte array to a file
        /// </summary>
        /// <param name="_FileName">File name to save byte array</param>
        /// <param name="_ByteArray">Byte array to save to external file</param>
        /// <returns>Return true if byte array save successfully, if not return false</returns>
        public static bool ByteArrayToFile(string _FileName, byte[] _ByteArray)
        {
            try
            {
                // Open file for reading
                System.IO.FileStream _FileStream = new System.IO.FileStream(_FileName, System.IO.FileMode.Create, System.IO.FileAccess.Write);

                // Writes a block of bytes to this stream using data from a byte array.
                _FileStream.Write(_ByteArray, 0, _ByteArray.Length);

                // close file stream
                _FileStream.Close();

                return true;
            }
            catch (Exception _Exception)
            {
                // Error
                Console.WriteLine("Exception caught in process: {0}", _Exception.ToString());
            }

            // error occured, return false
            return false;
        }

        /// <summary>
        /// keeps only numbers and asterisks. discards all else.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string GetValidAccountNumbers(string str)
        {
            StringBuilder sb = new StringBuilder();

            foreach (char c in str)
            {
                if (Char.IsNumber(c) || c == '*')
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        public static string GetUTCSeconds()
        {
            DateTime objUTC = DateTime.Now.ToUniversalTime();
            long epoch = (objUTC.Ticks - 621355968000000000) / 10000000;  // gets the value in seconds
            return epoch.ToString();
        }

        public static DateTime GetUTCDateTime(string utc_seconds)
        {
            DateTime objDate = new DateTime(((Convert.ToInt64(utc_seconds) * 10000000) + 621355968000000000), DateTimeKind.Utc);
            return objDate;
        }

        public static string Right(string strParam, int iLen)
        {
            if (iLen > 0)
                return strParam.Substring(strParam.Length - iLen, iLen);
            else
                return strParam;
        }

        /// <summary>
        /// this function should mimic exactly the behavior of HttpContext.Current.Request
        /// reference: http://msdn.microsoft.com/en-us/library/system.web.httprequest.params.aspx
        /// for instance, the behavior of this dictionary should be the EXACT same if you did Request["myvariable"]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Dictionary<string, string> ConvertHTTPRequestToDictionary(HttpRequest request)
        {
            Dictionary<string, string> di = null;

            if (request != null)
            {

                // VERY NECESSARY. the request indices are case in-sensitive. 
                di = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                // GET variables first
                if (request.QueryString != null)
                {
                    foreach (string key in request.QueryString.Keys)
                    {
                        if (!di.ContainsKey(key))
                        {
                            di.Add(key, request.QueryString[key]);
                        }
                    }
                }


                // POST second
                if (request.Form != null)
                {
                    foreach (string key in request.Form.Keys)
                    {
                        if (!di.ContainsKey(key))
                        {
                            di.Add(key, request.Form[key]);
                        }
                    }
                }

                // COOKIES third
                if (request.Cookies != null)
                {
                    foreach (string key in request.Cookies.Keys)
                    {
                        if (!di.ContainsKey(key))
                        {
                            di.Add(key, request.Cookies[key].Value);
                        }
                    }
                }

                // Server Variables last
                if (request.ServerVariables != null)
                {

                    foreach (string key in request.ServerVariables.AllKeys)
                    {
                        if (!di.ContainsKey(key))
                        {
                            di.Add(key, request.ServerVariables[key]);
                        }
                    }
                }
            }

            return di;
        }

        public static Hashtable ConvertHTTPRequestToHashtable(HttpRequest request)
        {
            Hashtable prms = null;

            if (request != null)
            {

                // VERY NECESSARY. the request indices are case in-sensitive. 
                prms = new Hashtable(StringComparer.OrdinalIgnoreCase);

                // GET variables first
                if (request.QueryString != null)
                {
                    foreach (string key in request.QueryString.Keys)
                    {
                        string lkey = key.ToLower().Trim();

                        if (!prms.ContainsKey(lkey))
                        {
                            prms.Add(lkey, request.QueryString[key]);
                        }
                    }
                }

                // POST second
                if (request.Form != null)
                {
                    foreach (string key in request.Form.Keys)
                    {
                        string lkey = key.ToLower().Trim();

                        if (!prms.ContainsKey(lkey))
                        {
                            prms.Add(lkey, request.Form[key]);
                        }
                    }
                }

            }

            return prms;
        }

        public static string GetMaskedCreditCard(string raw_card_number)
        {
            string ret = "";

            int len = raw_card_number.Length;

            if (len > 8)
            {
                ret = string.Format("{0}{1}{2}", raw_card_number.Substring(0, 4), new String('*', (len - 8)), raw_card_number.Substring(len - 4, 4));
            }

            return ret;
        }

        public static List<string> Explode(string mylist, char[] delim_list)
        {
            List<string> myL = new List<string>();

            string[] a = mylist.Split(delim_list);

            foreach (string str in a)
            {
                if (str.Trim() != "")
                {
                    myL.Add(str.Trim());
                }
            }

            return myL;

        }

        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            if (fi != null)
            {
                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes != null && attributes.Length > 0)
                {
                    return attributes[0].Description;
                }
                else
                {
                    return value.ToString();
                }
            }

            return value.ToString();
        }

        public static string LogIfDifferent(string PropertyName, string CloneValue, string OriginalValue)
        {
            if (CloneValue.Trim() != OriginalValue.Trim())
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, CloneValue, OriginalValue));
            }
            else
            {
                return string.Empty;
            }
        }

        public static bool CompareByteArray(byte[] a, byte[] b)
        {

            if (a.Length != b.Length)
                return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                    return false;
            }

            return true;
        }

        /// <summary>
        /// given a string, transforms it into a url-friendly-name. 
        /// copied from: http://predicatet.blogspot.com/2009/04/improved-c-slug-generator-or-how-to.html
        /// </summary>
        /// <param name="phrase"></param>
        /// <returns></returns>
        public static string GenerateSlug(string phrase)
        {
            if (CommonUtility.Util.if_s(phrase, "") != "")
            {
                string str = Util.RemoveAccent(phrase).ToLower();

                str = Regex.Replace(str, @"[^a-z0-9\s-]", ""); // invalid chars           
                str = Regex.Replace(str, @"\s+", " ").Trim(); // convert multiple spaces into one space   
                str = str.Substring(0, str.Length <= 45 ? str.Length : 45).Trim(); // cut and trim it   
                str = Regex.Replace(str, @"\s", "-"); // hyphens   

                return str;
            }
            else
            {
                return "";
            }
        }

        // removes accents from certain languages
        public static string RemoveAccent(string txt)
        {
            byte[] bytes = System.Text.Encoding.GetEncoding("Cyrillic").GetBytes(txt);
            return System.Text.Encoding.ASCII.GetString(bytes);
        }

        public static string ByteArrayToHexString(this byte[] data)
        {
            if (data == null)
                return "";

            string[] byteData = new string[data.Length];

            for (int i = 0; i < byteData.Length; i++)
                byteData[i] = string.Format("{0:x2}", data[i]);

            return string.Join(" ", byteData);
        }

        /// <summary>
        /// ($3.44) -> -3.44
        /// $6.44 -> 6.44
        /// $33,234.00 -> 33234.00
        /// </summary>
        /// <param name="currency"></param>
        /// <returns></returns>
        public static decimal ConvertCurrencyToDecimal(string currency)
        {
            return CommonUtility.Util.if_dec(currency.Replace("$", "").Replace("(", "-").Replace(")", "").Replace(",", ""), 0);
        }


        public static double ConvertBytesToMegabytes(long bytes)
        {
            return (bytes / 1024f) / 1024f;
        }

        public static double ConvertKilobytesToMegabytes(long kilobytes)
        {
            return kilobytes / 1024f;
        }


        public static string ConvertDictionaryToJSON(Dictionary<string, string> di)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");

            int count = 0;
            int len = di.Count;
            foreach (KeyValuePair<string, string> kvp in di)
            {
                sb.AppendFormat("\"{0}\":\"{1}\"", kvp.Key, kvp.Value);

                if (++count < len)
                {
                    sb.Append(",");
                }
            }
            sb.Append("}");

            return sb.ToString();
        }

        public static string ConvertHashTableToJSON(Hashtable table)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            int count = 0;
            int len = table.Count;

            foreach (DictionaryEntry kvp in table)
            {
                sb.AppendFormat("\"{0}\":\"{1}\"", kvp.Key, kvp.Value);

                if (++count < len)
                    sb.Append(",");
            }
            sb.Append("}");

            return sb.ToString();
        }
        /// <summary>
        /// takes a class object in a list, and converts it to a datatable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(IEnumerable<T> collection)
        {
            DataTable dt = new DataTable("DataTable");
            Type t = typeof(T);
            PropertyInfo[] pia = t.GetProperties();


            //Inspect the properties and create the columns in the DataTable
            foreach (PropertyInfo pi in pia)
            {


                Type ColumnType = pi.PropertyType;

                if (ColumnType == typeof(DateTime))
                {
                    dt.Columns.Add(pi.Name, typeof(DateTime));
                }
                else if ((ColumnType.IsGenericType))
                {
                    ColumnType = ColumnType.GetGenericArguments()[0];
                    dt.Columns.Add(pi.Name, ColumnType);
                }
                else
                {
                    dt.Columns.Add(pi.Name, ColumnType);
                }

            }

            //Populate the data table
            if (collection != null)
            {
                foreach (T item in collection)
                {
                    DataRow dr = dt.NewRow();
                    dr.BeginEdit();
                    foreach (PropertyInfo pi in pia)
                    {
                        if (pi.GetValue(item, null) != null)
                        {
                            dr[pi.Name] = pi.GetValue(item, null);
                        }
                    }
                    dr.EndEdit();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        // thank you! http://stackoverflow.com/questions/129389/how-do-you-do-a-deep-copy-an-object-in-net-c-specifically
        public static T DeepClone<T>(T obj)
        {
            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                ms.Position = 0;

                return (T)formatter.Deserialize(ms);
            }
        }

        // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, total transaction By Koshlendra on 08-11-2017 start

        /// <summary>
        /// PXP-3237-Code- function used for Get toatl transaction of batch file Transaction by Koshlendra 0n08-11-2017
        /// </summary>
        /// <param name="fi"></param>
        /// <returns></returns>
        public static decimal GetBatFileTotalAmount(HttpPostedFile fi)
        {
            decimal toatalAmount = 0;
            try
            {

                string exttension = ((System.IO.Path.GetExtension(fi.FileName)).Replace(".", "")).ToUpper();

                switch (exttension)
                {
                    case "CCB":
                        toatalAmount = GetTotalCCBatchAmount(fi);
                        break;

                    case "ACH":
                        toatalAmount = GetTotalACHBatchAmount(fi);
                        break;
                }
                return toatalAmount;
            }
            catch (Exception)
            {

                return toatalAmount;
            }
        }

        /// <summary>
        /// PXP-3237-Code- function used for GetCCBatchfileTotal Transaction by Koshlendra 0n08-11-2017
        /// </summary>
        /// <param name="fiCC"></param>
        /// <returns></returns>
        public static decimal GetTotalCCBatchAmount(HttpPostedFile fiCC)
        {
            decimal batchCCTotalAmlount = 0;
            string strCCLine = string.Empty;
            string ccQualifier = string.Empty;

            try
            {
                using (StreamReader srCC = new StreamReader(fiCC.InputStream))
                {
                    // read first line; if a qualifier exist => remove it.
                    if (string.IsNullOrEmpty(ccQualifier))
                        strCCLine = srCC.ReadLine();
                    else
                        strCCLine = srCC.ReadLine().Replace(ccQualifier, string.Empty);

                    string[] fields = strCCLine.Split(new char[] { '\t' }, StringSplitOptions.None);

                    // check if the file has a header; read the first line of text
                    int numerHeader = 0;
                    if (!int.TryParse(fields[1], out numerHeader))
                        strCCLine = string.IsNullOrEmpty(ccQualifier) ? srCC.ReadLine() : srCC.ReadLine().Replace(ccQualifier, string.Empty);

                    // continue to read until you reach end of file
                    while (strCCLine != null)
                    {
                        if (!string.IsNullOrEmpty(ccQualifier))
                            strCCLine = strCCLine.Replace(ccQualifier, string.Empty);

                        fields = strCCLine.Split(new char[] { '\t' }, StringSplitOptions.None);
                        if (!string.IsNullOrWhiteSpace(fields[4].Replace("\"", "")))
                            batchCCTotalAmlount += Math.Round(decimal.Parse(fields[4].Replace("\"", "")), 2);

                        // read the next line
                        strCCLine = srCC.ReadLine();
                    }

                }
            }
            catch (Exception)
            {

                batchCCTotalAmlount = 0;
            }
            return batchCCTotalAmlount;

        }

        /// <summary>
        /// PXP-3237-Code- function used for GetACHBatchfileTotal Transaction by Koshlendra 0n08-11-2017
        /// </summary>
        /// <param name="fiACH"></param>
        /// <returns></returns>
        public static decimal GetTotalACHBatchAmount(HttpPostedFile fiACH)
        {
            decimal batchACHTotalAmount = 0;
            string strLine = string.Empty;
            string Qualifier = string.Empty;
            try
            {
                using (StreamReader sr = new StreamReader(fiACH.InputStream))
                {

                    // read first line; if a qualifier exist => remove it.
                    if (string.IsNullOrEmpty(Qualifier))
                        strLine = sr.ReadLine();
                    else
                        strLine = sr.ReadLine().Replace(Qualifier, string.Empty);

                    string[] fields = strLine.Split(new char[] { '\t' }, StringSplitOptions.None);

                    switch (fields.Length)
                    {
                        case 9:
                        case 45:
                            break;
                        default:
                            fields = strLine.Split(new char[] { ',' }, StringSplitOptions.None);
                            switch (fields.Length)
                            {
                                case 9:
                                case 45:
                                    break;
                                default:
                                    break;
                            }
                            break;
                    }



                    // check if the file has a header; read the first line of text
                    int numerHeader = 0;
                    if (!int.TryParse(fields[1], out numerHeader))
                        strLine = string.IsNullOrEmpty(Qualifier) ? sr.ReadLine() : sr.ReadLine().Replace(Qualifier, string.Empty);

                    // continue to read until you reach end of file
                    while (strLine != null)
                    {

                        if (!string.IsNullOrEmpty(Qualifier))
                            strLine = strLine.Replace(Qualifier, string.Empty);

                        fields = strLine.Split(new char[] { '\t' }, StringSplitOptions.None);
                        if (!string.IsNullOrWhiteSpace(fields[6].Replace("\"", "")))
                            batchACHTotalAmount += Math.Round(decimal.Parse(fields[6].Replace("\"", "")), 2);


                        // read the next line
                        strLine = sr.ReadLine();

                    }

                }

            }
            catch (Exception ex)
            {
                batchACHTotalAmount = 0;
            }
            return batchACHTotalAmount;

        }

        // PXP-3237-Code modified for validate duplicate batch file basis on FileName,TotalAmount, total transaction By Koshlendra on 08-11-2017 end

        //Code added by amit for PXP-7684
        public static bool uploadRawDataFiles(string FTPAddress, string FTPUserName, string FTPPassword, string jobFuzzyPrivateKeyFilePath, string jobFuzzyKeyPassPhrase, string remoteFilePath, string reportDate, string remoteFileName, string localFileName)
        {
            bool isUploadFile = false;
            try
            {
                if (!Directory.Exists(remoteFilePath + DateTime.Parse(reportDate).Year.ToString()))
                {
                    Directory.CreateDirectory(remoteFilePath + DateTime.Parse(reportDate).Year.ToString());
                }
                if (!Directory.Exists(remoteFilePath + DateTime.Parse(reportDate).Year.ToString() + "/" + (DateTime.Parse(reportDate).Month.ToString("00"))))
                {
                    Directory.CreateDirectory(remoteFilePath + DateTime.Parse(reportDate).Year.ToString() + "/" + (DateTime.Parse(reportDate).Month.ToString("00")));
                }
                if (!Directory.Exists(remoteFilePath + DateTime.Parse(reportDate).Year.ToString() + "/" + (DateTime.Parse(reportDate).Month.ToString("00")) + "/" + (DateTime.Parse(reportDate).Day).ToString("00")))
                {
                    Directory.CreateDirectory(remoteFilePath + DateTime.Parse(reportDate).Year.ToString() + "/" + (DateTime.Parse(reportDate).Month.ToString("00")) + "/" + (DateTime.Parse(reportDate).Day).ToString("00"));
                }
                string uploadFolderPath = remoteFilePath + DateTime.Parse(reportDate).Year.ToString() + "/" + (DateTime.Parse(reportDate).Month.ToString("00")) + "/" + (DateTime.Parse(reportDate).Day).ToString("00") + "/";
                isUploadFile = SFTPHandler.Upload(FTPAddress, 22, FTPUserName, FTPPassword, jobFuzzyPrivateKeyFilePath, jobFuzzyKeyPassPhrase, uploadFolderPath + remoteFileName, localFileName);
            }
            catch (Exception ex)
            {
                isUploadFile = false;
            }
            return isUploadFile;
        }
        //End Code added by amit for PXP-7684

        /// <summary>
        /// function added to truncate text with exact maxlength with no other...  for PXP-9525 by koshlendra
        /// </summary>
        /// <returns></returns>
        public static string TruncateTextWithLength(string text, int maxlen)
        {
            return (text.Length > maxlen) ? text.Substring(0, maxlen) : text;

        }



    }

}
