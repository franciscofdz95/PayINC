using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Meritus.AccountUpdater.Records
{
    internal static class RecordUtil
    {
        private static Regex _AlphaNumeric = new Regex(@"^[\w]+$");
        private static Regex _AlphaNumericSpace = new Regex(@"^[\w\s]+$");
        private static Regex _SpecialCharacter = new Regex(@"[^\w\s]+");
        private static Regex _Numeric = new Regex(@"^[0-9]+$");
        private static Regex _NumericSpace = new Regex(@"^[0-9\s]+$");

        public static bool IsAlphaNumeric(this string input, int maxSize)
        {
            return _AlphaNumeric.IsMatch(input) && input.Length <= maxSize;
        }

        public static bool IsAlphaNumericLen(this string input, int length)
        {
            return _AlphaNumeric.IsMatch(input) && input.Length == length;
        }

        public static bool IsAlphaNumericSpace(this string input, int maxSize)
        {
            //empty string is valid in this conext because we'll just pad it later with spaces
            if (input.Length == 0)
                return true;

            return _AlphaNumericSpace.IsMatch(input) && input.Length <= maxSize;
        }

        public static bool IsNumeric(this string input, int maxSize)
        {
            return _Numeric.IsMatch(input) && input.Length <= maxSize;
        }

        public static bool IsNumericLen(this string input, int length)
        {
            return _Numeric.IsMatch(input) && input.Length == length;
        }

        public static bool IsNumericSpace(this string input, int maxSize)
        {
            //empty string is valid in this conext because we'll just pad it later with spaces
            if (input.Length == 0)
                return true;

            return _NumericSpace.IsMatch(input) && input.Length <= maxSize;
        }

        public static string StripSpecialCharacter(this string input)
        {
            return _SpecialCharacter.Replace(input, "");
        }

        public static string StripSpecialCharacterTrim(this string input)
        {
            return _SpecialCharacter.Replace(input, "").Trim();
        }

        public static string GetMaskedCreditCard(this string raw_card_number)
        {
            string ret = "";

            int len = raw_card_number.Length;

            if (len > 8)
            {
                ret = string.Format("{0}{1}{2}", raw_card_number.Substring(0, 4), new String('*', (len - 8)), raw_card_number.Substring(len - 4, 4));
            }

            return ret;
        }

        public static string AppendPipe(this string input)
        {
            return String.Concat(input, "|");
        }

    }
}
