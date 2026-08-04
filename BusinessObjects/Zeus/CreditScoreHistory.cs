using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CreditScoreHistory
    {
        string m_UID = string.Empty;
        string m_OwnershipUID = string.Empty;
        string m_CreditScore = string.Empty;
        string m_Notes = string.Empty;
        string m_UserCreated = string.Empty;

        int m_NoofTrades;
        DateTime m_OldestTrade;
        DateTime m_CreditDate;
        DateTime m_CreditChangedDate;


        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public string OwnershipUID
        {
            get { return m_OwnershipUID; }
            set { m_OwnershipUID = value; }
        }

        public string CreditScore
        {
            get { return m_CreditScore; }
            set { m_CreditScore = value; }
        }

        public DateTime CreditDate
        {
            get { return m_CreditDate; }
            set { m_CreditDate = value; }
        }

        public DateTime CreditChangedDate
        {
            get { return m_CreditChangedDate; }
            set { m_CreditChangedDate = value; }
        }

        public string Notes
        {
            get { return m_Notes; }
            set { m_Notes = value; }
        }

        public int NoofTrades
        {
            get { return m_NoofTrades; }
            set { m_NoofTrades = value; }
        }

        public DateTime OldestTrade
        {
            get { return m_OldestTrade; }
            set { m_OldestTrade = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public int CreditTypeID { set; get; }

        public string CreditType { set; get; }

    }
}
