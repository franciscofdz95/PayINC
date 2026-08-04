using System;
using System.Collections.Generic;
using System.Text;

namespace CommonUtility
{
    /// <summary>
    /// Provides scripts commonly used throughout all applications
    /// </summary>
    public class JSScriptProvider
    {
        //defaults
        private static string options = "width=1000,height=650, toolbar=yes, location=yes, directories=yes, status=yes, menubar=yes, scrollbars=yes, resizable=yes, copyhistory=no";

        public static string BuildOpenWindowScript(string url)
        {
            return _BuildOpenWindowScript(url, String.Format("win_{0}", Guid.NewGuid().ToString().Replace("-", "")), JSScriptProvider.options);
        }

        /// <summary>
        /// window name should be unique - try using Guid.NewGuid().ToString()
        /// </summary>
        /// <param name="url"></param>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public static string BuildOpenWindowScript(string url, string windowName)
        {
            return _BuildOpenWindowScript(url, windowName, JSScriptProvider.options);
        }

        public static string BuildOpenWindowScript(string url, string windowName, string options)
        {
            return _BuildOpenWindowScript(url, windowName, options);
        }

        #region BuildOpenWindowScript Internal
        private static string _BuildOpenWindowScript(string url, string windowName, string options)
        {
            return "popWindow = window.open('" + url + "','" + windowName + "', '" + options + "'); popWindow.moveTo(0, 0);";
        }
        #endregion
    }
}
