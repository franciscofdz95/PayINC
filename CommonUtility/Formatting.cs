using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CommonUtility
{
    public class Formatting
    {
        public enum ePhoneFormat : int
        {
            dashes = 1,
            proper = 2,
            dots = 3
        }

        public enum eAddressFormatBreaks : int
        {
            newlines = 1,
            htmlbr = 2,
            htmlp = 3
        }

        public static string phone_format(Formatting.ePhoneFormat format, string phone)
        {
            string ret = phone;
            string clean = Util.GetNumbersFromString(phone);
            bool isGood = false;

            if (clean.Length == 10)
            {
                isGood = true;
            }
            else if (clean.Length == 11 && clean.StartsWith("1"))
            {
                // ie 18001234567
                clean = clean.TrimStart(new char[] { '1' });
                isGood = true;
            }

            if (isGood == true)
            {
                string area_code = clean.Substring(0, 3);
                string prefix = clean.Substring(3, 3);
                string last4 = clean.Substring(6, 4);

                switch ((int)format)
                {
                    case (int)Formatting.ePhoneFormat.dashes:
                        ret = String.Format("{0}-{1}-{2}", area_code, prefix, last4);
                        break;

                    case (int)Formatting.ePhoneFormat.proper:
                        ret = String.Format("({0}) {1}-{2}", area_code, prefix, last4);
                        break;

                    case (int)Formatting.ePhoneFormat.dots:
                        ret = String.Format("{0}.{1}.{2}", area_code, prefix, last4);
                        break;

                }
            }

            return ret;
        }

        public static string phone_format_with_ext(Formatting.ePhoneFormat format, string phone)
        {
            string ret = phone;
            string clean = Util.GetNumbersFromString(phone);
            bool isGood = false;

            if (clean.Length >= 10)
            {
                isGood = true;
            }
            else if (clean.Length == 11 && clean.StartsWith("1"))
            {
                // ie 18001234567
                clean = clean.TrimStart(new char[] { '1' });
                isGood = true;
            }

            if (isGood == true)
            {
                string area_code = clean.Substring(0, 3);
                string prefix = clean.Substring(3, 3);
                string last4 = clean.Substring(6, 4);

                string ext = clean.Substring(10).Trim();

                switch ((int)format)
                {
                    case (int)Formatting.ePhoneFormat.dashes:
                        ret = String.Format("{0}-{1}-{2} {3}", area_code, prefix, last4, (ext != "") ? "x" + ext: "");
                        break;

                    case (int)Formatting.ePhoneFormat.proper:
                        ret = String.Format("({0}) {1}-{2} {3}", area_code, prefix, last4, (ext != "") ? "x" + ext : "");
                        break;

                    case (int)Formatting.ePhoneFormat.dots:
                        ret = String.Format("{0}.{1}.{2} {3}", area_code, prefix, last4, (ext != "") ? "x" + ext : "");
                        break;

                }
            }

            return ret.Trim();
        }



        /// <summary>
        /// replaces new lines (\r\n or \n) with br's
        /// </summary>
        /// <param name="string_with_newlines"></param>
        /// <returns></returns>
        public static string nl2br(string string_with_newlines)
        {
            return string_with_newlines.Replace("\r\n", "<br />").Replace("\n", "<br />");
        }


        public static string FormatAddress(string name, string address1, string address2, string city, string state, string zip, eAddressFormatBreaks afb)
        {
            StringBuilder sb = new StringBuilder();

            string s_name = Util.if_s(name);
            string s_address1 = Util.if_s(address1);
            string s_address2 = Util.if_s(address2);
            string s_city = Util.if_s(city);
            string s_state = Util.if_s(state);
            string s_zip = Util.if_s(zip);

            if (s_zip.Length <= 5 && s_zip.Length > 0)
            {
                s_zip = s_zip.PadLeft(5, '0');
            }

            if (s_name != "")
            {
                sb.Append(Formatting._LineBreakType(s_name, afb));
            }

            if (s_address1 != "")
            {
                sb.Append(Formatting._LineBreakType(s_address1, afb));
            }


            if (s_address2 != "")
            {
                sb.Append(Formatting._LineBreakType(s_address2, afb));
            }


            StringBuilder sb3 = new StringBuilder();

            if (s_city != "")
            {
                sb3.Append(s_city);
            }

            if (s_city != "" && s_state != "")
            {
                sb3.Append(", " + s_state);
            }
            else if (s_city == "" && s_state != "")
            {
                sb3.Append(s_state);
            }


            if (s_city != "" && s_zip != "")
            {
                sb3.Append(". " + s_zip);
            }
            else if (s_city == "" && s_zip != "")
            {
                sb3.Append(s_zip);
            }

            sb.Append(Formatting._LineBreakType(sb3.ToString(), afb, true));

            return sb.ToString();
        }

        private static string _LineBreakType(string s, eAddressFormatBreaks afb)
        {
            return Formatting._LineBreakType(s, afb, false);
        }
        private static string _LineBreakType(string s, eAddressFormatBreaks afb, bool isLastLine)
        {
            StringBuilder sb = new StringBuilder();
            s = s.Trim();
            if (s != "")
            {
                if (afb == eAddressFormatBreaks.htmlp)
                {
                    sb.Append("<p>");
                }
                sb.Append(s);
                if (afb == eAddressFormatBreaks.htmlp)
                {
                    sb.Append("</p>");
                }
                else if (afb == eAddressFormatBreaks.htmlbr)
                {
                    if (isLastLine == false)
                    {

                        sb.Append("<br />");
                    }
                }
                else if (afb == eAddressFormatBreaks.newlines)
                {
                    if (isLastLine == false)
                    {
                        sb.Append("\n");
                    }
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Removes multiple spaces and converts them into single spaces.ie: "1  2 3    4 5" -> "1 2 3 4 5"
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string RemoveMultiSpaces(string str)
        {
            Regex regex = new Regex(@"[ ]{2,}", RegexOptions.None);
            return regex.Replace(str, @" ").Trim();
        }


        public static string GetLogItemFormatted(string FieldName, string CloneValue, string RealValue)
        {
            return GetLogItemFormatted(FieldName, CloneValue, RealValue, ",", "|");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="CloneValue"></param>
        /// <param name="RealValue"></param>
        /// <param name="ValueSeperator">ie, ","</param>
        /// <param name="FieldSeperator">ie, "|"</param>
        /// <returns></returns>
        public static string GetLogItemFormatted(string FieldName, string CloneValue, string RealValue, string ValueSeperator, string FieldSeperator)
        {
            return string.Format("{0}: {1}{2}{3}{4}"
                , FieldName
                , CloneValue.Replace(FieldSeperator, "").Replace(ValueSeperator, "")
                , ValueSeperator
                , RealValue.Replace(FieldSeperator, "").Replace(ValueSeperator, "")
                , FieldSeperator
            );

        }

        public static string FormatDate(string mydate)
        {
            return FormatDate(mydate, "MM/dd/yyyy", DateTime.MaxValue);
        }

        public static string FormatDate(string mydate, string date_format, DateTime dtDefault)
        {
            string ret = "";
            try
            {
                DateTime dt = DateTime.Parse(mydate);
                ret = dt.ToString(date_format);
            }
            catch
            {
                ret = dtDefault.ToString(date_format);
            }

            return ret;

        }

        public static string FormatCurrency(decimal amount)
        {
            return string.Format("{0:C2}", amount);
        }

        public static string FormatCurrency(string amount)
        {
            string ret = "0.00";

            if (!string.IsNullOrEmpty(amount))
            {
                decimal d = Convert.ToDecimal(amount);
                ret = string.Format("{0:C2}", d);
            }

            return ret;
        }

        /// <summary>
        /// Returns a dictionary where the key is the field that changed and the value is: [0] old value and [1] new value
        /// </summary>
        /// <param name="changes">full formatted string</param>
        /// <returns></returns>
        public static Dictionary<string, string[]> ParseLogItem(string changes)
        {
            return ParseLogItem(changes, ',', '|');
        }

        public static Dictionary<string, string[]> ParseLogItem(string changes, char ValueSeperator, char FieldSeperator)
        {
            Dictionary<string, string[]> di = null;

            if (!string.IsNullOrEmpty(changes))
            {

                string[] arr = changes.Split(new char[] { FieldSeperator });

                if (arr.Length > 0)
                {
                    di = new Dictionary<string, string[]>();

                    foreach (string str in arr)
                    {
                        if (str.Trim().Length == 0)
                        {
                            // skip empty strings
                            continue;
                        }

                        // we just need the first index to get the column name.
                        string[] myarr = str.Split(new char[] { ':' });
                        string field_name = "";
                        if (myarr.Length > 0)
                        {
                            field_name = myarr[0].Trim();
                        }

                        // read evertying after the column name and space and colon.


                        string rest = str.Substring(str.IndexOf(':') + 1);

                        if (rest.Trim().Length > 0)
                        {
                            string[] vals = rest.Split(new char[] { ValueSeperator });

                            if (vals.Length == 2)
                            {
                                if (di.ContainsKey(field_name))
                                {
                                    di[field_name] = new string[] { vals[0].Trim(), vals[1].Trim() };
                                }
                                else
                                {
                                    di.Add(field_name, new string[] { vals[0].Trim(), vals[1].Trim() });
                                }
                            }
                        }
                    }
                }
            }

            return di;
        }


        public static double GetRatio(int sum, int total)
        {
            if (total == 0)
            {
                return (double)0;
            }
            else
            {
                return (((double)sum / total));
            }

        }

        public static string GetTotalPercentageString(double total)
        {
            return string.Format("{0:0.00%}", total);
        }

        public static string CleanDecimalString(string Value)
        {
            return Value.Replace("$", "").Replace("(", "").Replace(")", "").Replace("%", "");
        }

        public static string CleanExactDecimalString(string Value)
        {
            return Value.Replace("$", "").Replace("(", "-").Replace(")", "").Replace("%", "");
        }
    }
}
