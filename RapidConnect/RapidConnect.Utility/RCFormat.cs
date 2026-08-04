using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Utility
{
    public static class RCFormat
    {
        #region Time Formats

        /// <summary>
        /// Format Time to HHMMSS
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Get_Time_HHMMSS(DateTime date)
        {
            return String.Format("{0:hhmmss}", date);
        }
        #endregion

        #region Date Formats
        /// <summary>
        /// MMDD Date Format
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Get_Date_MMDD(DateTime date)
        {
            return String.Format("{0:MMdd}", date);
        }

        /// <summary>
        /// MMYY Date Format
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Get_Date_MMYY(DateTime date)
        {
            return String.Format("{0:MMyy}", date);
        }

        /// <summary>
        /// YYMMDD Date Format
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Get_Date_YYMMDD(DateTime date)
        {
            return String.Format("{0:yyMMdd}", date);
        }

        /// <summary>
        /// YYDDD (Julian) Format
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Get_Date_Julian(DateTime date)
        {
            return String.Format("{0:yy}{1:D3}", date, date.DayOfYear);
        }

        /// <summary>
        /// MMDDYY (Gregorian) Format
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Get_Date_Gregorian(DateTime date)
        {
            return String.Format("{0:MMddyy}", date);
        }
        #endregion
        
        #region Fixed Width
        /// <summary>
        /// Adding Leading zero to the left for fixed width
        /// </summary>
        /// <param name="widthlength"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public static string Get_LeadingZeroString(int widthlength, int num)
        {
            return String.Format("{0:D" + widthlength + "}", num);
        }

        /// <summary>
        /// Filling blanks for fixed width either right or left justified
        /// </summary>
        /// <param name="widthlength"></param>
        /// <param name="text"></param>
        /// <param name="IsLeftJustified"></param>
        /// <returns></returns>
        public static string Get_FixedWidthString(int widthlength, string text, bool IsLeftJustified = true)
        {
            return IsLeftJustified ? String.Format("{0,-" + widthlength + "}", text) : String.Format("{0," + widthlength + "}", text);
        }

        #endregion
        
        public static string ToUMFDateTimeFormat(this DateTime date)
        {
            return date.ToString("yyyyMMddHHmmss");
        }

        public static string ToUMFCurrencyFormat(this decimal amount)
        {
            return String.Format("{0:0.##}", (Decimal.Round(amount, 2) * 100));
        }

    }
}
