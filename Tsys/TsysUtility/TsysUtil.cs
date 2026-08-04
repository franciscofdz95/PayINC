using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Tsys.TsysUtility
{
    public enum Validator
    {
        NumericOnly = 0,
        AlphaNumericOnly = 1,
        AlphaNumericWithSpaceOnly = 2
    }

    public static class TsysValidator
    {
        public static readonly string RF_HEADER_RECORD = "K";
        public static readonly string RF_PARAMETER_RECORD = "K";
        public static readonly string RF_DETAIL_RECORD = "K";
        public static readonly string RF_TRAILER_RECORD = "K";


        public static readonly string RI_FILE_HEADER = "FH";
        public static readonly string RI_BATCH_HEADER = "BH";
        public static readonly string RI_TRANS_DETAIL_REC = "TD";
        public static readonly string RI_RESP_DETAIL_REC = "RD";
        public static readonly string RI_BATCH_TRAILER = "BT";
        public static readonly string RI_FILE_TRAILER = "FT";

        public static readonly string ERR_LENGTH = " - length";
        public static readonly string ERR_EMPTY = " - empty";
        public static readonly string ERR_INVALID_DATA = " - invalid data";
        public static readonly string ERR_INVALID_DATA_LENGTH = " - invalid data/length";

        public static readonly char FS = (char)28;
        public static readonly char GS = (char)29;


        public static bool IsNumericOnly(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (!((int)value[i] >= 48 && (int)value[i] <= 57))
                    return false;
            }

            return true;
        }

        public static bool IsAlphaNumericOnly(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122))))
                    return false;
            }

            return true;
        }

        public static bool IsAlphaNumericWithSpaceOnly(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                if (!((((int)value[i] >= 48 && (int)value[i] <= 57) || ((int)value[i] >= 65 && (int)value[i] <= 90) || ((int)value[i] >= 97 && (int)value[i] <= 122) || ((int)value[i] == 32))))
                    return false;
            }

            return true;
        }

        public static bool IsValid(this string value, int length, Validator validator)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (value.Length == length)
            {
                switch (validator)
                {
                    case Validator.NumericOnly:

                        return TsysValidator.IsNumericOnly(value);

                    case Validator.AlphaNumericOnly:

                        return TsysValidator.IsAlphaNumericOnly(value);

                    case Validator.AlphaNumericWithSpaceOnly:

                        return TsysValidator.IsAlphaNumericWithSpaceOnly(value);

                    default:

                        break;
                }
            }

            return false;
        }

        public static bool IsValid(this string value, int maxLength, bool variableLength, Validator validator)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (variableLength)
            {
                if (value.Length <= maxLength)
                {
                    switch (validator)
                    {
                        case Validator.NumericOnly:

                            return TsysValidator.IsNumericOnly(value);

                        case Validator.AlphaNumericOnly:

                            return TsysValidator.IsAlphaNumericOnly(value);

                        case Validator.AlphaNumericWithSpaceOnly:

                            return TsysValidator.IsAlphaNumericWithSpaceOnly(value);

                        default:

                            break;
                    }
                }

                return false;
            }

            return TsysValidator.IsValid(value, maxLength, validator);
        }

        /// <summary>
        /// pulls bool value from the object, returns default_boolean.
        /// </summary>
        /// <param name="o"></param>
        /// <param name="default_boolean"></param>
        /// <returns></returns>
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
        public static object TryParseDateTimeDB(string dateTimeString, bool nullable = true)
        {
            DateTime dt;
            if (string.IsNullOrEmpty(dateTimeString.Trim()) && !nullable)
                return new DateTime();
            else if (string.IsNullOrEmpty(dateTimeString.Trim()) && nullable)
                return DBNull.Value;

            bool isValidDateTime = DateTime.TryParse(dateTimeString, out dt);

            if (!isValidDateTime)    
                if (nullable)
                    return DBNull.Value;
                else
                    return new DateTime();
            else
                return dt;
        }
        public static object TryParseIntDB(string intString, bool nullable = true)
        {
            int number;
            if (string.IsNullOrEmpty(intString.Trim()) && !nullable)
                return 0;
            else if (string.IsNullOrEmpty(intString.Trim()) && nullable)
                return DBNull.Value;

            bool isValidInt = int.TryParse(intString, out number);

            if (!isValidInt)
                if (nullable)
                    return DBNull.Value;
                else
                    return 0;
            else
                return number;
        }
        public static object TryParseFloatDB(string floatString, bool nullable = true)
        {
            float number;
            if (string.IsNullOrEmpty(floatString.Trim()) && !nullable)
                return 0;
            else if (string.IsNullOrEmpty(floatString.Trim()) && nullable)
                return DBNull.Value;

            bool isValidFloat = float.TryParse(floatString, out number);

            if (!isValidFloat)
                if (nullable)
                    return DBNull.Value;
                else
                    return 0;
            else
                return number;
        }
        public static object TryParseBoolDB(string boolString, bool nullable = true)
        {
            bool statement;
            if (string.IsNullOrEmpty(boolString.Trim()) && !nullable)
                return false;
            else if (string.IsNullOrEmpty(boolString.Trim()) && nullable)
                return DBNull.Value;

            bool isValidBool = bool.TryParse(boolString, out statement);

            if (!isValidBool)
                if (nullable)
                    return DBNull.Value;
                else
                    return false;
            else
                return statement;
        }
        public static string MySubString(this string s, int start, int end)
        {
            return s.Substring(start, end - start);
        }

        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        public static string RemoveSpecialCharacters(this string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        public static string RemoveSpecialCharactersNoWhiteSpace(this string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || Char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        public static string RemoveWhitespace(this string input)
        {
            return new string(input.ToCharArray()
                                .Where(c => !Char.IsWhiteSpace(c))
                                .ToArray());
        }
        public static string GetFormatPhone(string Number)
        {
            string validPhone = string.Empty;

            if (string.IsNullOrWhiteSpace(Number))
                return string.Empty;

            if (Number.StartsWith("-"))
                return validPhone;

            List<char> phoneChar = Number.ToList();
            phoneChar.RemoveAll(x => x == '-' || x == ' ');// remove all - and  space from string

            if (Number.StartsWith("1"))
                phoneChar.RemoveAt(0);// to Remove 1 from starting place.\

            if (phoneChar.Count < 3)
                return string.Empty;

            if (phoneChar.Count < 10)
            {
                int PCount = phoneChar.Count;
                for (int i = 1; i <= 10 - PCount; i++)
                {
                
                    phoneChar.Add(' ');

                }
            }

            phoneChar = phoneChar.Take(10).ToList();
            phoneChar.Insert(3, '-');// inserting - on 3 postion.
            validPhone = string.Join("", phoneChar);
            return validPhone;
        }
      
    }
}
