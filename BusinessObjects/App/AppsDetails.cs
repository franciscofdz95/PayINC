using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AppsDetails
    {
        private string m_uid;
        private string m_appuid;
        string m_io_ResultCode;
        string m_io_Reason;
        long m_io_DeviceID;
        string m_io_BeginBlackbox;
        string m_io_EndBlackbox;
        long m_io_TrackingNumber;
        string m_io_EndUserIP;
        int m_mm_countryMatch;
        string m_mm_countryCode;
        string m_mm_highRiskCountry;
        int m_mm_distance;
        string m_mm_ip_region;
        string m_mm_ip_city;
        decimal m_mm_ip_latitude;
        decimal m_mm_ip_longitude;
        string m_mm_ip_isp;
        string m_mm_ip_org;
        int m_mm_anonymousProxy;
        decimal m_mm_proxyScore;
        int m_mm_isTransProxy;
        int m_mm_freeMail;
        int m_mm_carderEmail;
        int m_mm_highRiskUsername;
        int m_mm_highRiskPassword;
        int m_mm_binMatch;
        string m_mm_binCountry;
        int m_mm_binNameMatch;
        string m_mm_binName;
        int m_mm_binPhoneMatch;
        string m_mm_binPhone;
        int m_mm_custPhoneInBillingLoc;
        int m_mm_shipForward;
        int m_mm_cityPostalMatch;
        int m_mm_shipCityPostalMatch;
        decimal m_mm_score;
        string m_mm_explanation;
        decimal m_mm_riskScore;
        string m_mm_maxmindID;
        string m_mm_response;


        public string UID
        {
            get { return m_uid; }
            set { m_uid = value; }
        }

        public string AppUID
        { get { return m_appuid; } set { m_appuid = value; } }

        public string io_ResultCode { get { return m_io_ResultCode; } set { m_io_ResultCode = value; } }

        public string io_Reason { get { return m_io_Reason; } set { m_io_Reason = value; } }

        public long io_DeviceID { get { return m_io_DeviceID; } set { m_io_DeviceID = value; } }

        public string io_BeginBlackbox { get { return m_io_BeginBlackbox; } set { m_io_BeginBlackbox = value; } }

        public string io_EndBlackbox { get { return m_io_EndBlackbox; } set { m_io_EndBlackbox = value; } }

        public long io_TrackingNumber { get { return m_io_TrackingNumber; } set { m_io_TrackingNumber = value; } }

        public string io_EndUserIP { get { return m_io_EndUserIP; } set { m_io_EndUserIP = value; } }

        public int mm_countryMatch { get { return m_mm_countryMatch; } set { m_mm_countryMatch = value; } }

        public string mm_countryCode { get { return m_mm_countryCode; } set { m_mm_countryCode = value; } }

        public string mm_highRiskCountry { get { return m_mm_highRiskCountry; } set { m_mm_highRiskCountry = value; } }

        public int mm_distance { get { return m_mm_distance; } set { m_mm_distance = value; } }

        public string mm_ip_region { get { return m_mm_ip_region; } set { m_mm_ip_region = value; } }

        public string mm_ip_city { get { return m_mm_ip_city; } set { m_mm_ip_city = value; } }

        public decimal mm_ip_latitude { get { return m_mm_ip_latitude; } set { m_mm_ip_latitude = value; } }

        public decimal mm_ip_longitude { get { return m_mm_ip_longitude; } set { m_mm_ip_longitude = value; } }

        public string mm_ip_isp { get { return m_mm_ip_isp; } set { m_mm_ip_isp = value; } }

        public string mm_ip_org { get { return m_mm_ip_org; } set { m_mm_ip_org = value; } }

        public int mm_anonymousProxy { get { return m_mm_anonymousProxy; } set { m_mm_anonymousProxy = value; } }

        public decimal mm_proxyScore { get { return m_mm_proxyScore; } set { m_mm_proxyScore = value; } }

        public int mm_isTransProxy { get { return m_mm_isTransProxy; } set { m_mm_isTransProxy = value; } }

        public int mm_freeMail { get { return m_mm_freeMail; } set { m_mm_freeMail = value; } }

        public int mm_carderEmail { get { return m_mm_carderEmail; } set { m_mm_carderEmail = value; } }

        public int mm_highRiskUsername { get { return m_mm_highRiskUsername; } set { m_mm_highRiskUsername = value; } }

        public int mm_highRiskPassword { get { return m_mm_highRiskPassword; } set { m_mm_highRiskPassword = value; } }

        public int mm_binMatch { get { return m_mm_binMatch; } set { m_mm_binMatch = value; } }

        public string mm_binCountry { get { return m_mm_binCountry; } set { m_mm_binCountry = value; } }

        public int mm_binNameMatch { get { return m_mm_binNameMatch; } set { m_mm_binNameMatch = value; } }

        public string mm_binName { get { return m_mm_binName; } set { m_mm_binName = value; } }

        public int mm_binPhoneMatch { get { return m_mm_binPhoneMatch; } set { m_mm_binPhoneMatch = value; } }

        public string mm_binPhone { get { return m_mm_binPhone; } set { m_mm_binPhone = value; } }

        public int mm_custPhoneInBillingLoc { get { return m_mm_custPhoneInBillingLoc; } set { m_mm_custPhoneInBillingLoc = value; } }

        public int mm_shipForward { get { return m_mm_shipForward; } set { m_mm_shipForward = value; } }

        public int mm_cityPostalMatch { get { return m_mm_cityPostalMatch; } set { m_mm_cityPostalMatch = value; } }

        public int mm_shipCityPostalMatch { get { return m_mm_shipCityPostalMatch; } set { m_mm_shipCityPostalMatch = value; } }

        public decimal mm_score { get { return m_mm_score; } set { m_mm_score = value; } }

        public string mm_explanation { get { return m_mm_explanation; } set { m_mm_explanation = value; } }

        public decimal mm_riskScore { get { return m_mm_riskScore; } set { m_mm_riskScore = value; } }

        public string mm_maxmindID { get { return m_mm_maxmindID; } set { m_mm_maxmindID = value; } }

        public string mm_response { get { return m_mm_response; } set { m_mm_response = value; } }

    }
}
