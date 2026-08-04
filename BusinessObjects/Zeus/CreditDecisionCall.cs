using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Zeus
{
    public class CreditDecisionCall
    {
        string m_AcquiredID;
        string m_MerchantAppTypeUID;
        string m_Name;
        bool m_IsEnabled;

        public string AcquiredID 
        { 
            get { return m_AcquiredID; } 
            set {  m_AcquiredID = value; }        
        }
        public string MerchantAppTypeUID
        {
            get { return m_MerchantAppTypeUID; }
            set { m_MerchantAppTypeUID = value; }
        }
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }
        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }
    }
}
