using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using PaymentXP.BusinessObjects;
using CommonUtility;
using System.Configuration;

namespace PaymentXP.PCCS
{
    public class PCCSConfig
    {
        private Crypto crypto = new Crypto();

        private string Config_IsLiveMode { get { return ConfigurationManager.AppSettings["PCCS_IsLiveMode"].ToString(); } }
        private bool IsLiveMode { get { return string.IsNullOrEmpty(Config_IsLiveMode) ? true : Convert.ToBoolean(Config_IsLiveMode); } }

        public string ApiBaseUrl { get { return IsLiveMode ? ConfigurationManager.AppSettings["PCCS_Endpoint"].ToString() : ConfigurationManager.AppSettings["PCCS_DevEndpoint"].ToString(); } }
        public string Token { get; private set; }

        public string PostAPI { get { return ConfigurationManager.AppSettings["PCCS_PostRequest"].ToString(); } }
        public string GetAPI { get { return ConfigurationManager.AppSettings["PCCS_GetConsent"].ToString();}}

        public bool IsEnabledPragmaHeaders
        { 
            get{
                bool flag = false;
                if (ConfigurationManager.AppSettings["EnabledPragmaHeaders"] != null && !string.IsNullOrEmpty(ConfigurationManager.AppSettings["EnabledPragmaHeaders"].ToString()))
                    flag = Convert.ToBoolean(ConfigurationManager.AppSettings["EnabledPragmaHeaders"].ToString());

                 return flag;
            }

        }
        public PCCSConfig()
        {
            Token = crypto.Decrypt(ConfigurationManager.AppSettings["PCCS_Token"].ToString());
        }     
    }
}
