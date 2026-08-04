using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class TransLimitFilters
    {
        int m_TransLimitFilterID;
        public int TransLimitFilterID
        {
            get { return m_TransLimitFilterID; }
            set { m_TransLimitFilterID = value; }
        }

        string m_FilterName;
        public string FilterName
        {
            get { return m_FilterName; }
            set { m_FilterName = value; }
        }

        string m_KeyName;
        public string KeyName
        {
            get { return m_KeyName; }
            set { m_KeyName = value; }
        }

        string m_ResponseCode;
        public string ResponseCode
        {
            get { return m_ResponseCode; }
            set { m_ResponseCode = value; }
        }

        string m_ResponseMsg;
        public string ResponseMsg
        {
            get { return m_ResponseMsg; }
            set { m_ResponseMsg = value; }
        }

        int m_ThresholdDays;
        public int ThresholdDays
        {
            get { return m_ThresholdDays; }
            set { m_ThresholdDays = value; }
        }

        int m_ThresholdCount;
        public int ThresholdCount
        {
            get { return m_ThresholdCount; }
            set { m_ThresholdCount = value; }
        }

        bool m_Enabled;
        public bool Enabled
        {
            get { return m_Enabled; }
            set { m_Enabled = value; }
        }

        int m_PaymentTypeID;
        public int PaymentTypeID
        {
            get { return m_PaymentTypeID; }
            set { m_PaymentTypeID = value; }
        }

        bool m_MerchantFilterEnabled;
        public bool MerchantFilterEnabled
        {
            get { return m_MerchantFilterEnabled; }
            set { m_MerchantFilterEnabled = value; }
        }
    }
}
