using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace Paysafe.RapidConnect.Utility
{
    public enum Validator
    {
        NumericOnly = 0,
        AlphaNumericOnly = 1,
        AlphaNumericWithSpaceOnly = 2
    }
    public static class RCValidator
    {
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

                        return RCValidator.IsNumericOnly(value);

                    case Validator.AlphaNumericOnly:

                        return RCValidator.IsAlphaNumericOnly(value);

                    case Validator.AlphaNumericWithSpaceOnly:

                        return RCValidator.IsAlphaNumericWithSpaceOnly(value);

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

                            return RCValidator.IsNumericOnly(value);

                        case Validator.AlphaNumericOnly:

                            return RCValidator.IsAlphaNumericOnly(value);

                        case Validator.AlphaNumericWithSpaceOnly:

                            return RCValidator.IsAlphaNumericWithSpaceOnly(value);

                        default:

                            break;
                    }
                }

                return false;
            }

            return RCValidator.IsValid(value, maxLength, validator);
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

        public static string RemoveWhitespace(this string input)
        {
            return new string(input.ToCharArray()
                                .Where(c => !Char.IsWhiteSpace(c))
                                .ToArray());
        }

        #region "static string GetConfigValue"
        public static string GetConfigValue(string filePath, string key)
        {
            string result = "";

            XmlDocument configXml = new XmlDocument();
            string configFile = filePath;

            XmlTextReader configXmlReader = new XmlTextReader(configFile);
            configXml.Load(configXmlReader);
            configXmlReader.Close();

            XmlNodeList configNodes = configXml.GetElementsByTagName("appSettings");
            IDictionary settings = null;
            foreach (XmlNode configNode in configNodes)
            {
                if (configNode.LocalName == "appSettings")
                {
                    DictionarySectionHandler handler = new DictionarySectionHandler();
                    settings = (IDictionary)handler.Create(null, null, configNode);
                }
            }

            if (settings.Contains(key))
                result = (string)settings[key];

            return result;
        }
        #endregion

        #region "static string GetConfigFilePath"
        public static string GetConfigFilePath(string payProcessorName)
        {
            string configFile = @"c:\ProcessorConfiguration\Meritus.config";
            string strDefaultPath = "";

            XmlDocument configXml = new XmlDocument();

            XmlTextReader configXmlReader = new XmlTextReader(configFile);
            configXml.Load(configXmlReader);
            configXmlReader.Close();

            XmlNodeList configNodes = configXml.GetElementsByTagName("appSettings");
            IDictionary settings = null;
            foreach (XmlNode configNode in configNodes)
            {
                if (configNode.LocalName == "appSettings")
                {
                    DictionarySectionHandler handler = new DictionarySectionHandler();
                    settings = (IDictionary)handler.Create(null, null, configNode);
                }
            }

            if (settings.Contains(payProcessorName))
                strDefaultPath = (string)settings[payProcessorName];

            return strDefaultPath;
        }
        #endregion

        /// <summary>
        /// //////////Deletes empty Xml tags from the passed xml
        /// </summary>
        /// <param name="xml"></param>
        /// <returns></returns>
        public static string CleanEmptyTags(String xml)
        {
            Regex regex = new Regex(@"(\s)*<(\w)*(\s)*/>");
            return regex.Replace(xml, string.Empty);
        }

        /// <summary>
        /// pulls string from the object, returns empty string on default.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static string if_s(object o)
        {
            return RCValidator.if_s(o, "");
        }

        /// <summary>
        /// pulls string from the object, returns default_str
        /// </summary>
        /// <param name="o"></param>
        /// <param name="default_str"></param>
        /// <returns></returns>
        public static string if_s(object o, string default_str)
        {
            if (o == null)
            {
                return default_str;
            }
            else if (o == DBNull.Value)
            {
                return default_str;
            }
            else
            {
                return o.ToString();
            }
        }


    }
}
