using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonUtility
{
    public static class StringExtensions
    {
        public static string MaskValue(this string value, int minLength = 4)
        {
            if (String.IsNullOrEmpty(value))
            {
                return "";
            }
            var index = value.Length < minLength ? value.Length : minLength;
            var last4 = value.Substring(value.Length - index);
            return last4.PadLeft(value.Length, '*');
        }
        public static bool IsValidDate(this string date, string format = "MM/dd/yyyy")
        {
            bool _return = false;
            try
            {
                var tempDate = DateTime.Now;
                _return = DateTime.TryParseExact(date, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.NoCurrentDateDefault, out tempDate);
            }
            catch
            {
                _return = false;
            }
            return _return;
        }

        public static string ChangeStringDateFormat(this string value, string From_StringDateFormat, string To_StringDateFormat)
        {
            string _return = string.Empty;
            try
            {
                DateTime _date = DateTime.ParseExact(value, From_StringDateFormat, CultureInfo.InvariantCulture);

                if (To_StringDateFormat.Contains("H", StringComparison.OrdinalIgnoreCase))
                    _date = new DateTime(_date.Year, _date.Month, _date.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second, DateTime.Now.Millisecond);

                _return = _date.ToString(To_StringDateFormat);
            }
            catch { }
            return _return;
        }

        public static bool Contains(this string source, string toCheck, StringComparison comp)
        {
            return source != null && source.IndexOf(toCheck, comp) >= 0;
        }

        //DM-2221 Emanuel
        public static string GetLast(this string source, int tail_length)
        {
            if (tail_length >= source.Length)
                return source;
            return source.Substring(source.Length - tail_length);
        }

        /// <summary>
        /// Checking if String is a number
        /// Used double to validate both positive and negative numbers.
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool IsDigits(this string source)
        {
            double numericValue;
            return !String.IsNullOrEmpty(source) && double.TryParse(source, out numericValue);
        }

        public static string MakeSafeFileName(this string name, string replacement = "")
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;

            var invalidChars = new HashSet<char>(Path.GetInvalidFileNameChars());
            invalidChars.UnionWith(new[] { ',', ';', '=', '"', '\'', '%', '&', '#', '@', '[', ']', '\r', '\n' });

            var builder = new StringBuilder(name.Length);

            foreach (char c in name)
            {
                builder.Append(invalidChars.Contains(c) ? replacement : c.ToString());
            }

            return builder.ToString();
        }

    }
}
