using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Util
{
    public static class Validator
    {
        public static string RemoveTab(string text)
        {
            return text.Replace("\t", "");
        }

        public static string RemoveAll(string text)
        {
            return Regex.Replace(text, @"\t|\n|\r", "");
        }
    }
}
