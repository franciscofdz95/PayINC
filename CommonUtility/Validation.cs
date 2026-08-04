using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CommonUtility
{
    public static class Validation
    {
        // DM-1872 by Jorge
        public const string WebSiteStandardRegex = @"^(?:(?:https?|ftp):\/\/)?(?:(?!(?:10|127)(?:\.\d{1,3}){3})(?!(?:169\.254|192\.168)(?:\.\d{1,3}){2})(?!172\.(?:1[6-9]|2\d|3[0-1])(?:\.\d{1,3}){2})(?:[1-9]\d?|1\d\d|2[01]\d|22[0-3])(?:\.(?:1?\d{1,2}|2[0-4]\d|25[0-5])){2}(?:\.(?:[1-9]\d?|1\d\d|2[0-4]\d|25[0-4]))|(?:(?:[a-z\u00a1-\uffff0-9]-*)*[a-z\u00a1-\uffff0-9]+)(?:\.(?:[a-z\u00a1-\uffff0-9]-*)*[a-z\u00a1-\uffff0-9]+)*(?:\.(?:[a-z\u00a1-\uffff]{2,})))(?::\d{2,5})?(?:\/\S*)?$";
        
        

        private static Regex _AlphaNumeric = new Regex(@"^[\w]+$");
        private static Regex _AlphaNumericSpace = new Regex(@"^[\w\s]+$");
        private static Regex _SpecialCharacter = new Regex(@"[^\w\s]+");
        private static Regex _Numeric = new Regex(@"^[0-9]+$");
        private static Regex _NumericSpace = new Regex(@"[0-9\s]+$");
        private static Regex _SoftDescriptor = new Regex(@"([\w\s]|[\.\<\(\+\&\!\$\*\)\;\-\'\%_\>\?\:\#\@\\\~\=\""\{\}\^\[\]])+$");
        private static Regex _currency = new Regex(@"^[0-9]+[.][0-9]{1,4}$");
        private static Regex _AlphaNumericSpecialChars = new Regex(@"^[A-Za-z0-9 _:./-]+$");// Added for PXP-13243[Zeus: HR Descriptor Validation at 17 Characters] by koshlendra
        private static Regex _AlphaNumericPeriodSpace = new Regex(@"[^\w\s\.]+");

        private static Regex _MerchantDescriptor1 = new Regex(@"[a-zA-Z0-9 .]{3}[*][a-zA-Z0-9 .]{1,17}$");
        private static Regex _MerchantDescriptor2 = new Regex(@"[a-zA-Z0-9 .]{7}[*][a-zA-Z0-9 .]{1,13}$");
        private static Regex _MerchantDescriptor3 = new Regex(@"[a-zA-Z0-9 .]{12}[*][a-zA-Z0-9 .]{1,8}$");
       
        private static Regex _InternationalZip = new Regex(@"^[a-zA-Z0-9]{5,10}$");
        private static Regex _PhoneNumber = new Regex(@"^\D?(\d{3})\D?\D?(\d{3})\D?(\d{4})$");
        private static Regex _Website = new Regex(@"^(([\w]+:)?\/\/)?(([\d\w]|%[a-fA-f\d]{2,2})+(:([\d\w]|%[a-fA-f\d]{2,2})+)?@)?([\d\w][-\d\w]{0,253}[\d\w]\.)+[\w]{2,4}(:[\d]+)?(\/([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)*(\?(&?([-+_~.\d\w]|%[a-fA-f\d]{2,2})=?)*)?(#([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)?$");
        //Bug FIx PXP-7179 Fady Massoud 09/27/2018
        //DM-3719 by Gabriel, disable sensitive cases RegexOptions.IgnoreCase
        private static Regex _WebsiteStandard = new Regex(WebSiteStandardRegex, RegexOptions.IgnoreCase); // DM-1872 by Jorge

        private static Regex _DollarCurrency = new Regex(@"^\d+(\.\d{1,2})?$");
        private static Regex _SignedNumeric = new Regex(@"^-?[0-9]\d*(\.\d+)?$");
        private static Regex _UnsignedNumeric = new Regex(@"^[0-9]\d*(\.\d+)?$");

        // start DM-1872 by Jorge
        private static Regex _RemoveSpacesRegex = new Regex(@"\s");
        public static void RemoveSpaces(this string input)
        {
            input = _RemoveSpacesRegex.Replace(input, string.Empty);
        }
        // end DM-1872 by Jorge

        public static bool IsWebsite(this string input, int? maxSize)
        {
            return _Website.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }

        /// <summary>
        /// PXP-6738 Fady Massoud 09/18/2018
        /// Revalidate Website using .Net Framework URI Standards
        /// </summary>
        /// <returns></returns>
        public static bool IsWebsiteStandard(this string input)
        {
            return _WebsiteStandard.IsMatch(input);
        }

        public static bool IsValidMerchantDescriptor(this string input, int? maxSize)
        {
            return ((_MerchantDescriptor1.IsMatch(input) || _MerchantDescriptor2.IsMatch(input) || _MerchantDescriptor3.IsMatch(input)) && (maxSize == null || input.Length <= maxSize));
        }

        public static bool InternationalZip(this string input, int? maxSize)
        {
            return _InternationalZip.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }

        public static bool IsAlphaNumeric(this string input, int? maxSize)
        {
            return _AlphaNumeric.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }

        public static bool IsUID(this string input)
        {
            Guid result;
            return Guid.TryParse(input, out result);
        }

        public static bool IsAlphaNumericLen(this string input, int length)
        {
            return _AlphaNumeric.IsMatch(input) && input.Length == length;
        }

        public static bool IsAlphaNumericSpace(this string input, int? maxSize)
        {
            //empty string is valid in this conext because we'll just pad it later with spaces
            if (input.Length == 0)
                return true;

            return _AlphaNumericSpace.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }
        //code added for PXP-13243[Zeus: HR Descriptor Validation at 17 Characters] by koshlendra on 03/09/2020 start
        public static bool IsAlphaNumericSpaceSpecialChars(this string input, int? maxSize)
        {
                if (input.Length == 0)
                return true;   
           
            return _AlphaNumericSpecialChars.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }
        //code added for PXP-13243[Zeus: HR Descriptor Validation at 17 Characters] by koshlendra on 03/09/2020 end
        public static bool IsNumeric(this string input, int? maxSize)
        {
            return _Numeric.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }

        public static bool IsCurrency(this string input, int? maxSize)
        {
            return _currency.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }

        public static bool IsNumericLen(this string input, int length)
        {
            return _Numeric.IsMatch(input) && input.Length == length;
        }

        public static bool IsNumericSpace(this string input, int? maxSize)
        {
            //empty string is valid in this conext because we'll just pad it later with spaces
            if (input.Length == 0)
                return true;

            return _NumericSpace.IsMatch(input) && (maxSize == null || input.Length <= maxSize);
        }
        // Fady Massoud 03-18-2020 PXP-13379
        public static string StripAllExceptAlphaNumericPeriodSpace(this string input)
        {
            return _AlphaNumericPeriodSpace.Replace(input, "").Trim().Replace("_", "");
        }

        public static string StripSpecialCharacter(this string input)
        {
            return _SpecialCharacter.Replace(input, "");
        }

        public static string StripSpecialCharacterTrim(this string input)
        {
            return _SpecialCharacter.Replace(input, "").Trim();
        }

        public static bool IsSoftMerchantString(this string input, int maxSize)
        {
            return _SoftDescriptor.IsMatch(input) && input.Length <= maxSize;
        }

        public static bool IsValidCardTracks(string cardnumber, string expdate, string customer_fullname, string customer_firstname, string customer_lastname, string trackdata)
        {
            bool perform = true;

            string flipped_date = string.Format("{1}{0}", expdate.Substring(0, 2), expdate.Substring(2, 2));

            if (!string.IsNullOrEmpty(trackdata))
            {
                if (trackdata.Contains("=")) // track 2
                {
                    if (!(perform && trackdata.Contains(cardnumber.Trim())))
                    {
                        perform = false;
                    }

                    if (!(perform && trackdata.Contains(flipped_date.Trim())))
                    {
                        perform = false;
                    }
                }
                else if (trackdata.Contains("^")) // track 1
                {
                    if (!(perform && trackdata.Contains(cardnumber.Trim())))
                    {
                        perform = false;
                    }

                    if (!(perform && trackdata.Contains(flipped_date.Trim())))
                    {
                        perform = false;
                    }

                    if (string.IsNullOrEmpty(customer_fullname.Trim()) && !(perform && trackdata.Contains(customer_fullname.Trim())))
                    {
                        perform = false;
                    }

                    if (string.IsNullOrEmpty(customer_firstname.Trim()) && !(perform && trackdata.Contains(customer_firstname.Trim())))
                    {
                        perform = false;
                    }

                    if (string.IsNullOrEmpty(customer_lastname.Trim()) && !(perform && trackdata.Contains(customer_lastname.Trim())))
                    {
                        perform = false;
                    }

                }
            }

            return perform;
        }

        /// <summary>
        /// Password must be 16 characters long, contain letters and numbers, and at least 1 uppercase letter.
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string PasswordCheck(string password)
        {
            // at least 16 chars
            if (password.Length < 16)
            {
                return "Minimum sixteen characters required";
            }

            // at least 1 letter
            if (!Regex.IsMatch(password, @"[A-Za-z]"))
            {
                return "At least one letter is required";
            }

            // at least 1 number
            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                return "At least one number is required";
            }

            // at least 1 upper case letter
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                return "At least one letter must be uppercase";
            }

            return "";
        }

        /// <summary>
        /// returns true if its a valid date (MMYY) and if its in this month or future.
        /// </summary>
        /// <param name="mydate"></param>
        /// <returns></returns>
        public static bool IsValidCardExpDateMMYYandFutureDate(string mydate)
        {
            bool perform = true;

            perform = IsValidCardExpDateMMYY(mydate);

            if (perform)
            {

                try
                {
                    // convert our date
                    string month_part = mydate.Substring(0, 2);
                    string year_part = mydate.Substring(2, 2);
                    string year_begin = DateTime.Now.Year.ToString().Substring(0, 2);
                    string fulldate = string.Format("{0}/1/{1}{2}", month_part, year_begin, year_part);
                    DateTime dtRaw = new DateTime();
                    DateTime.TryParse(fulldate, out dtRaw);

                    // convert current date
                    DateTime dtToday = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                    perform = (dtRaw >= dtToday) ? true : false;
                }
                catch
                {
                    perform = false;
                }

            }


            return perform;
        }

        public static bool IsValidCardExpDateMMYY(string mydate)
        {
            bool perform = true;

            // make sure its not empty.
            if (perform && string.IsNullOrEmpty(mydate))
            {
                perform = false;
            }

            // check to make sure its only has numbers.
            if (perform && CommonUtility.Util.GetNumbersFromString(mydate) != mydate)
            {
                perform = false;
            }

            // check to make sure its 4 chars long
            if (perform && mydate.Length != 4)
            {
                perform = false;
            }

            // check to make sure converts to a date that really exists!
            if (perform)
            {
                string month_part = mydate.Substring(0, 2);
                string year_part = mydate.Substring(2, 2);
                string year_begin = DateTime.Now.Year.ToString().Substring(0, 2);

                string fulldate = string.Format("{0}/1/{1}{2}", month_part, year_begin, year_part);

                DateTime dt = new DateTime();

                try
                {
                    DateTime.TryParse(fulldate, out dt);

                    // make sure year match!
                    if (perform && (dt.Year.ToString() != year_begin + year_part))
                    {
                        perform = false;
                    }

                    // make sure month matches!
                    if (perform && (dt.Month.ToString().PadLeft(2, '0') != month_part))
                    {
                        perform = false;
                    }

                }
                catch
                {
                    perform = false;
                }

            }


            return perform;
        }

        public static bool ValidateCardNumber(string p_card_number)
        {
            bool ret = false;

            //Replace any character other than 0-9 with ""
            string CardNumber = Regex.Replace(p_card_number, @"[^0-9]", "");
            int CardSize = CardNumber.Length;

            //Creditcard number length must be between 13 and 16
            if (CardSize >= 13 && CardSize <= 16)
            {
                int odd = 0;
                int even = 0;
                char[] CardNumberArray = new char[CardSize];

                //Read the creditcard number into an array
                CardNumberArray = CardNumber.ToCharArray();

                //Reverse the array
                Array.Reverse(CardNumberArray, 0, CardSize);

                //Multiply every second number by two and get the sum. Get the sum of the rest of the numbers.
                for (int i = 0; i < CardSize; i++)
                {
                    if (i % 2 == 0)
                    {
                        odd += (Convert.ToInt32(CardNumberArray.GetValue(i)) - 48);
                    }
                    else
                    {
                        int temp = (Convert.ToInt32(CardNumberArray[i]) - 48) * 2;

                        //if the value is greater than 9, substract 9 from the value
                        if (temp > 9)
                        {
                            temp = temp - 9;
                        }
                        even += temp;
                    }
                }

                ret = ((odd + even) % 10 == 0) ? true : false;
            }

            return ret;
        }


        /// <summary>
        /// returns a list of valid emails extracted from a dirty list of emails.
        /// </summary>
        /// <param name="dirtylist"></param>
        /// <returns></returns>
        public static List<string> GetValidEmails(string dirtylist)
        {
            List<string> li = null;

            if (!string.IsNullOrEmpty(dirtylist))
            {
                li = new List<string>();

                string[] arr = dirtylist.Split(new char[] { ';', ' ', ',', '|', '/', '\r' });

                foreach (string email in arr)
                {
                    if (CommonUtility.Util.IsValidEmail(email.Trim()))
                    {
                        li.Add(email.Trim());
                        //li.Add(";");
                    }
                }
            }

            if (li != null && li.Count > 0)
            {
                return li;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// return formatted string if its a valid 10 digit number. empty string otherwise.
        /// </summary>
        /// <param name="rawnum"></param>
        /// <returns></returns>
        public static string ValidatePhoneNumber(string rawnum)
        {
            string ret = "";

            bool perform = true;

            string cleannum = CommonUtility.Util.GetNumbersFromString(rawnum);

            if (cleannum.Length != 10)
            {
                perform = false;
            }

            if (perform)
            {
                ret = CommonUtility.Formatting.phone_format(Formatting.ePhoneFormat.dashes, cleannum);
            }

            return ret;
        }

        /// <summary>
        /// return formatted string if its a valid 10 digit number. empty string otherwise. format the phone number with area code in brackets
        /// </summary>
        /// <param name="rawnum"></param>
        /// <returns></returns>
        public static string ValidateProperPhoneNumber(string rawnum)
        {
            string ret = "";

            bool perform = true;

            string cleannum = CommonUtility.Util.GetNumbersFromString(rawnum);

            if (cleannum.Length != 10)
            {
                perform = false;
            }

            if (perform)
            {
                ret = CommonUtility.Formatting.phone_format(Formatting.ePhoneFormat.proper, cleannum);
            }

            return ret;
        }

        /// <summary>
        /// returns properly formatted csv string. otherwise, empty string if any are invalid.
        /// </summary>
        /// <param name="rawnumlist"></param>
        /// <returns></returns>
        public static string ValidPhoneList(string rawnumlist)
        {
            bool found_one_bad = false;

            string[] arrNum = rawnumlist.Split(new char[] { ',' });

            List<string> liGood = new List<string>();

            foreach (string str in arrNum)
            {
                if (CommonUtility.Util.if_s(str).Trim() != "")
                {


                    string mynum = CommonUtility.Validation.ValidatePhoneNumber(str);
                    if (mynum == "")
                    {
                        found_one_bad = true;
                        break;
                    }
                    else
                    {
                        liGood.Add(mynum);
                    }
                }
            }

            if (found_one_bad)
            {
                return "";
            }
            else
            {
                return CommonUtility.Util.implode(liGood, ",");
            }


        }

        /// <summary>
        /// letters and numbers only. no spaces, dashes, underscores, etc...
        /// </summary>
        /// <param name="mystr"></param>
        /// <returns></returns>
        public static bool IsAlphaNumeric(string mystr)
        {
            Regex rgx = new Regex("[^a-zA-Z0-9]");
            return (rgx.Replace(mystr, "") == mystr) ? true : false;
        }

        /// <summary>
        /// numbers only. no spaces, dashes, underscores, etc...
        /// </summary>
        /// <param name="mystr"></param>
        /// <returns></returns>
        public static bool IsNumeric(string mystr)
        {
            Regex rgx = new Regex("[^0-9]");
            return (rgx.Replace(mystr, "") == mystr) ? true : false;
        }

        public static bool IsValidBoolean(string boolstr)
        {
            bool ret = false;

            if (!string.IsNullOrEmpty(boolstr))
            {
                if (Convert.ToString(boolstr).Trim() == "0"
                    || Convert.ToString(boolstr).Trim().ToLower() == "false"
                    || Convert.ToString(boolstr).Trim() == "1"
                    || Convert.ToString(boolstr).Trim().ToLower() == "true"
                    )
                {
                    ret = true;
                }
            }

            return ret;
        }


        public static bool IsUIDList(string input)
        {
            string[] str = input.Split(',');
            bool istrue = true;
            Guid uid;

            if (str == null || str.Length == 0)
                return false;

            foreach (string str1 in str)
            {
                if (!Guid.TryParse(str1, out uid))
                {
                    istrue = false;
                    break;
                }
            }

            return istrue;
        }

        public static bool IsValidUSAmountFormat(string str)
        {
            //ret = IsValidUSAmountFormat("1");             // true
            //ret = IsValidUSAmountFormat("1.");            // false
            //ret = IsValidUSAmountFormat("1.0");           // true
            //ret = IsValidUSAmountFormat("1.33");          // true
            //ret = IsValidUSAmountFormat("1.3333");        // false
            //ret = IsValidUSAmountFormat("1.000000");      // false
            //ret = IsValidUSAmountFormat("1.000.000");     // false
            //ret = IsValidUSAmountFormat("1,000.002");     // false
            //ret = IsValidUSAmountFormat("1,000.00");      // true
            //ret = IsValidUSAmountFormat("1.helo");        // false
            //ret = IsValidUSAmountFormat("test");          // false
            //ret = IsValidUSAmountFormat("1.9999999999");  // false
            //ret = IsValidUSAmountFormat("1.0000000001");  // false
            //ret = IsValidUSAmountFormat(",,,,,,,000");    // true

            return Validation._DollarCurrency.IsMatch(str);
        }

        public static bool IsSignedNumeric(string str)
        {
            return _SignedNumeric.IsMatch(str);
        }

        public static bool IsUnsignedNumeric(string str)
        {
            return _UnsignedNumeric.IsMatch(str);
        }

        /// <summary>
        /// PXP-2920-Code added for validate script tag in file content By Koshlendra on 23-10-2017 start
        /// </summary>
        /// <param name="stream"></param>
        /// <returns>bool</returns>
        public static bool ValidateFileLineData(string strLine)
        {

            if (!string.IsNullOrWhiteSpace(strLine))
            {
                if (strLine.Contains("<script>") || strLine.Contains("<SCRIPT>"))
                {
                    return false;
                }

            }

            return true;
        }
        // PXP-2920-Code added for validate script tag in file content By Koshlendra on 23-10-2017 end

        //Ani:Start:SC
        public static string RightPadding(string fieldName, int MaxLength)
        {
            StringBuilder dataString = new StringBuilder();
            for (int i = fieldName.Length; i < MaxLength; i++)
            {
                dataString.Append(" ");
            }
            return dataString.ToString();
        }

        public static string LeftPadding(string fieldName, int MaxLength, string paddingValue)
        {
            StringBuilder dataString = new StringBuilder();
            for (int i = fieldName.Length; i < MaxLength; i++)
            {
                dataString.Append(paddingValue);
            }
            dataString.Append(fieldName);
            return dataString.ToString();
        }
        public static string ResetPasswordMessage(int error)
        {
            switch (error)
            {
                case (int)Util.ePasswordError.UnknownFailure:
                    return "Not able to change the existing password.";
                case (int)Util.ePasswordError.CurrentPasswordMismatch:
                    return "Current password does not match supplied old password.";
                case (int)Util.ePasswordError.UsedWithinLastXAttempts:
                    return "New password should be different than last 5 times used passwords.";
                default:
                    return "Could not change password.";
            }
        }
        //Ani:End:SC
    }
}
