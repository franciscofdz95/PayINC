using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonUtility
{
    public static class ConfigManagerExtensions
    {
        public static bool IsKeyExist(this NameValueCollection source, string key)
        {
            return source.AllKeys.Contains(key);
        }

        public static string GetKeyValue(this NameValueCollection source, string key)
        {
            return source.IsKeyExist(key) ? source[key].ToString() : null;
        }
    }
}
