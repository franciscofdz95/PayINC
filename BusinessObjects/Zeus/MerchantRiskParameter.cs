using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantRiskParameter : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public MerchantRiskParameter Clone()
        {
            return (MerchantRiskParameter)this.MemberwiseClone();
        }

        string m_UID = string.Empty;
        decimal m_Threshold;
        bool m_Enabled = false;

        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;
        //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants Start  
        string m_SicCode = string.Empty;
        //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants End  
        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        
        

        public decimal Threshold
        {
            get { return m_Threshold; }
            set { m_Threshold = value; }
        }

        public bool Enabled
        {
            get { return m_Enabled; }
            set { m_Enabled = value; }
        }

   
        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        
        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }


        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }
        //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants Start  
        public string MCC
        {
            get { return m_SicCode; }
            set { m_SicCode = value; }
        }
        //Added by Koshlendra for PXP-2023: Zeus: Set default Risk parameters for PaymentXP merchants End  

        //DM-6026
        private int _RiskID;
        public int RiskID
        {
            get { return _RiskID; }
            set { _RiskID = value; }
        }
    }
}
