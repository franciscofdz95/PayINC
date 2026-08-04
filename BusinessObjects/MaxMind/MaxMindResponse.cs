using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MaxMindResponse
    {

        

        //Geographical IP address location checking
        public int countryMatch;
        public string countryCode;
        public int highRiskCountry;
        public int distance;
        public string ip_region;
        public string ip_city;
        public decimal ip_latitude;
        public decimal ip_longitude;
        public string ip_isp;
        public string ip_org;
        
        //Proxy Detection;
        public int anonymousProxy;
        public decimal proxyScore;
        public int isTransProxy;
        
        //E-mail and Login Checks;
        public int freeMail;
        public int carderEmail;
        public int highRiskUsername;
        public int highRiskPassword;
        
        //Issuing Bank BIN Number Checks;
        public int binMatch;
        public string binCountry;
        public int binNameMatch;
        public string binName;
        public int binPhoneMatch;
        public string binPhone;
        
        //Address and Phone Number Checks;
        public int custPhoneInBillingLoc;
        public int shipForward;
        public int cityPostalMatch;
        public int shipCityPostalMatch;
        
        //Risk Score;
        public decimal score;
        public string explanation;
        public decimal riskScore;
        
        //Account Information;
        public string queriesRemaining;
        public string maxmindID;
        public string mmResponse;
        public string err;


    }
}
