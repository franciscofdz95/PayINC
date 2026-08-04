using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class WebsiteURL
    {
        public string URLID = string.Empty;
        public string MerchantID = string.Empty;
        public string URL = string.Empty;
        public bool Enabled = false;
        public string UserUpdated = string.Empty;
        public DateTime DateUpdated;
        public bool CheckTC = false;
        public bool CrawlURL = false;
        public string URLTypeID = "2";
    }
}
