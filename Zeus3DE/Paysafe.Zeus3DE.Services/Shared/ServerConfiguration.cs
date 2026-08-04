using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Services
{
    public static class ServerConfiguration
    {
        public enum SiteVersion : int { LOCAL = 1, STAGE = 2, LIVE = 3 };
        public static SiteVersion Get_SiteVersion(int SiteID) { return (SiteVersion)Convert.ToInt32(SiteID); }
        public static SiteVersion Get_SiteVersion(string SiteName) { return (SiteVersion)Enum.Parse(typeof(SiteVersion), SiteName); }
        public static int Get_SiteVersionID(SiteVersion Site) { return (int)Site; }
        public static int Get_SiteVersionID(string SiteName) { return (int)Enum.Parse(typeof(SiteVersion), SiteName); }

        public static SiteVersion CurrentSite { get { return Get_SiteVersion(ConfigurationManager.AppSettings["ServerSite"]); } }

        private static string _currentSiteURL = String.Empty;
        public static string CurrentSiteURL
        {
            get
            {
                switch (CurrentSite)
                {
                    case SiteVersion.LOCAL: _currentSiteURL = "http://localhost:51445"; break;
                    case SiteVersion.STAGE: _currentSiteURL = "https://uatzeus.merituspayment.com:8181"; break;
                    case SiteVersion.LIVE: _currentSiteURL = ""; break;
                }
                return _currentSiteURL;
            }
        }

        private static string _token = String.Empty;
        public static string Token
        {
            get
            {
                switch (CurrentSite)
                {
                    case SiteVersion.LOCAL: _token = ConfigurationManager.AppSettings["Dev_Token3de"]; break;
                    case SiteVersion.STAGE: _token = ConfigurationManager.AppSettings["Dev_Token3de"]; break;
                    case SiteVersion.LIVE: _token = ConfigurationManager.AppSettings["Token3de"]; break;
                }
                return _token;
            }
        }

        private static string _get3DEResponseURL = String.Empty;
        public static string Get3DEResponseURL
        {
            get
            {
                switch (CurrentSite)
                {
                    case SiteVersion.LOCAL: _get3DEResponseURL = ConfigurationManager.AppSettings["Dev_Get3DEResponseURL"]; break;
                    case SiteVersion.STAGE: _get3DEResponseURL = ConfigurationManager.AppSettings["Dev_Get3DEResponseURL"]; break;
                    case SiteVersion.LIVE: _get3DEResponseURL = ConfigurationManager.AppSettings["Get3DEResponseURL"]; break;
                }
                return _get3DEResponseURL;
            }
        }

        //private static string _postRequest = String.Empty;
        //public static string PostRequest
        //{
        //    get
        //    {
        //        switch (CurrentSite)
        //        {
        //            case SiteVersion.LOCAL: _postRequest = ConfigurationManager.AppSettings["Token3de"]; break;
        //            case SiteVersion.STAGE: _postRequest = ConfigurationManager.AppSettings["Token3de"]; break;
        //            case SiteVersion.LIVE: _postRequest = ConfigurationManager.AppSettings["Zeus3dePostRequest"]; break;
        //        }
        //        return _postRequest;
        //    }
        //}

        //private static string _callBackURL = String.Empty;
        //public static string CallBackURL
        //{
        //    get
        //    {
        //        switch (CurrentSite)
        //        {
        //            case SiteVersion.LOCAL: _callBackURL = ConfigurationManager.AppSettings["Token3de"]; break;
        //            case SiteVersion.STAGE: _callBackURL = ConfigurationManager.AppSettings["Token3de"]; break;
        //            case SiteVersion.LIVE: _callBackURL = ConfigurationManager.AppSettings["Zeus3deCallBackURL"]; break;
        //        }
        //        return _callBackURL;
        //    }
        //}
    }
}
