using System; 
using System.Collections.Generic; 
using System.Text; 

namespace PaymentXP.DenariiAPI
{
    public class DenariiResponse
    {
        public bool m_bSuccess; 
        public long m_nTransactionId; 
        public double m_nAmount; 
        public int m_nResponseCode; 
        public string m_sResponseText; 
        public string m_sAuthorizationCode; 
        public long m_nReferenceTransactionId; 
        public string m_sName; 
        public string m_sAddress; 
        public string m_sCity; 
        public string m_sState; 
        public string m_sZipcode; 
        public string m_sCountry;
        public string m_sExplanation;
        public string m_SubscriptionID;
    }
}
