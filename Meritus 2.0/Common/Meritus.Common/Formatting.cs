using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.Common
{
    public static class Formatting
    {

        #region FormatAddress

        public enum eAddressFormatBreaks : int
        {
            newlines = 1,
            htmlbr = 2,
            htmlp = 3
        }

        public static string FormatAddress(string name, string address1, string address2, string city, string state, string zip, eAddressFormatBreaks afb)
        {
            StringBuilder sb = new StringBuilder();

            string s_name = Validation.if_s(name);
            string s_address1 = Validation.if_s(address1);
            string s_address2 = Validation.if_s(address2);
            string s_city = Validation.if_s(city);
            string s_state = Validation.if_s(state);
            string s_zip = Validation.if_s(zip);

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

        #endregion

    }
}
