using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DBConn
{
    public static class Util
    {

        public static string QuoteConvert(string strValue)
        {
            return strValue.Replace("'", "''");
        }

        public static string Str2Field(string strValue)
        {
            if (strValue == string.Empty)
            {
                return "Null";
            }
            else
            {
                return "'" + QuoteConvert(strValue) + "'";
            }
        }

        public static int Field2Int(object obj)
        {
            int result = 0;
            return (Int32.TryParse(Field2Str(obj), out result)) ? result : 0;

            //if (obj == DBNull.Value || obj == null)
            //    return 0;
            //else
            //    return Convert.ToInt32(obj);
        }

        public static int Field2IntSafe(object obj)
        {
            try
            {
                if (obj == DBNull.Value || obj == null)
                    return 0;
                else
                    return Convert.ToInt32(obj);
            }
            catch
            {
                return 0;
            }
        }

        public static bool Field2Bool(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return false;
            else
                return Convert.ToBoolean(obj);
        }



        public static long Field2Long(object obj)
        {
            if (obj == DBNull.Value)
                return 0;
            else
                return Convert.ToInt64(obj);
        }

        public static string Field2Str(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return string.Empty;
            else
                return obj.ToString();
        }

        public static string Field2StrQuoted(object obj)
        {
            if (obj == DBNull.Value)
                return (char)34 + string.Empty + (char)34;
            else
                return (char)34 + obj.ToString() + (char)34;
        }

        public static double Field2Dbl(object obj)
        {
            if (obj == DBNull.Value)
                return 0;
            else
                return Convert.ToDouble(obj);
        }

        public static decimal Field2Dec(object obj)
        {
            if (obj == DBNull.Value)
                return 0;
            else
            {
                if (obj.ToString().Contains("(") && obj.ToString().Contains(")"))
                    return -Convert.ToDecimal(obj.ToString().Substring(1, obj.ToString().Length - 2)); // -2 because first char '(' and last char ')'

                return Convert.ToDecimal(obj);
            }
        }

        public static decimal Field2DecSafe(object obj)
        {
            try
            {
                if (obj == DBNull.Value)
                    return 0;
                else
                {
                    if (obj.ToString().Contains("(") && obj.ToString().Contains(")"))
                        return -Convert.ToDecimal(obj.ToString().Substring(1, obj.ToString().Length - 2)); // -2 because first char '(' and last char ')'

                    return Convert.ToDecimal(obj);
                }
            }
            catch
            {
                return 0.00m;
            }
        }

        public static DateTime Field2Date(object obj)
        {
            if (obj == null || obj == DBNull.Value)
                return DateTime.MinValue;
            else
                return Convert.ToDateTime(obj);
        }

        public static object Int2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty)
                return DBNull.Value;
            else
                return Convert.ToInt32(obj);
        }

        public static object UID2Field(object obj)
        {
            if (obj == null || obj.ToString() == "-1" || obj.ToString() == string.Empty)
                return DBNull.Value;
            else
                return obj.ToString();
        }

        public static object Date2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty || Convert.ToDateTime(obj) <= DateTime.MinValue || Convert.ToDateTime(obj) >= DateTime.MaxValue || Convert.ToDateTime(obj) <= new DateTime(1753, 1, 1))
                return DBNull.Value;
            else
                return Convert.ToDateTime(obj);
        }

        public static byte Bool2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty)
                return 0;
            else if (Convert.ToBoolean(obj))
                return 1;
            else
                return 0;
        }

        public static decimal Decimal2Field(object obj)
        {
            if (obj == null || obj.ToString() == string.Empty || obj.ToString() == "NaN")
                return 0;
            else
                return Convert.ToDecimal(obj);
        }

        public static string FilePadAmount(decimal decAmount, Int32 intLen)
        {
            string strAmount = string.Empty;
            strAmount = decAmount.ToString("######0.00").Replace(".", "");
            strAmount = strAmount.PadLeft(intLen, '0');
            strAmount = strAmount.Substring(strAmount.Length - intLen, intLen);

            return strAmount;
        }

        public static string FilePadNumber(long lngNumber, Int32 intLen)
        {
            string strNumber = string.Empty;
            strNumber = lngNumber.ToString().PadLeft(intLen, '0');
            strNumber = strNumber.Substring(strNumber.Length - intLen, intLen);

            return strNumber;
        }

        public static string FilePadString(string strValue, Int32 intLen)
        {
            string str = string.Empty;
            str = strValue.PadRight(intLen, ' ');
            str = str.Substring(0, intLen);

            return Convert.ToString(str);
        }

        public static bool IsDate(string strDate)
        {
            DateTime dt;
            bool isDate = true;
            try
            {
                dt = DateTime.Parse(strDate);
            }
            catch
            {
                isDate = false;
            }
            return isDate;
        }

        public static bool IsNumeric(string strAmount)
        {
            decimal amt;
            bool isNumeric = true;
            try
            {
                amt = decimal.Parse(strAmount);
            }
            catch
            {
                isNumeric = false;
            }
            return isNumeric;
        }

        public static string NullSafe(object obj)
        {
            if (obj == null || obj == System.DBNull.Value)
                return "";

            return obj.ToString().Trim();
        }

        public static bool IsNullSafe(object obj)
        {
            if (obj == null || obj == System.DBNull.Value)
                return false;

            return true;
        }

        public static string Right(string strParam, int iLen)
        {
            if (iLen > 0)
                return strParam.Substring(strParam.Length - iLen, iLen);
            else
                return strParam;
        }

        public static string Left(string strParam, int iLen)
        {
            if (iLen > 0)
                return strParam.Substring(0, iLen);
            else
                return strParam;
        }

        public static string RemoveInvalidXMLChar(string strParam)
        {
            string escapedText = System.Security.SecurityElement.Escape(strParam);

            return escapedText;
        }



        public static bool ColumnExists(SqlDataReader Reader, string ColumnName)
        {
            Reader.GetSchemaTable().DefaultView.RowFilter = "ColumnName= '" + ColumnName + "'";
            return (Reader.GetSchemaTable().DefaultView.Count > 0);
        }

        public static Guid Field2Guid(object p)
        {
            Guid g = Guid.Empty;

            string str = Field2Str(p);

            if (!string.IsNullOrWhiteSpace(str))
            {

                try
                {
                    g = new Guid(str);
                }
                catch
                {
                    g = Guid.Empty;
                }
            }

            return g;
        }

        /// <summary>
        /// checks to see if this column exists in the SqlDataReader
        /// </summary>
        /// <param name="sdr"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public static bool IsExistingColumn(DataRow dr, string columnName)
        {
            return (dr != null && dr.Table.Columns.Contains(columnName));
        }
    }
}
