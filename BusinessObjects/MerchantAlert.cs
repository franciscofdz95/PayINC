using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantAlert : BaseAlert, IMerchant
    {
        private int m_MerchantID = int.MinValue;
        public int MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }

        private string m_MerchantUID = string.Empty;
        public string MerchantUID
        {
            get { return m_MerchantUID; }
            set { m_MerchantUID = value; }
        }

        private string m_BusinessDBAName = string.Empty;
        public string BusinessDBAName
        {
            get { return m_BusinessDBAName; }
            set { m_BusinessDBAName = value; }
        }
    }
}
