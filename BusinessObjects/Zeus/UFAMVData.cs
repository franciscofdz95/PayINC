using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Zeus
{
   public  class UFAMVData
    {
        int m_ZID;
        int m_NDXDay;
        decimal m_HighTicket;
        decimal m_AvgTicket;
        decimal m_ApprovedVolume;
        string m_CPCNP;
        string m_TID;
        decimal m_TotalApprovedVolume;
        string m_RiskType;

        public int ZID
        {
            set { m_ZID = value; }
            get { return m_ZID; }
        }

        public int NDXDay
        {
            set { m_NDXDay = value; }
            get { return m_NDXDay; }
        }

        public decimal HighTicket
        {
            set { m_HighTicket = value; }
            get { return m_HighTicket; }
        }

        public decimal AvgTicket
        {
            set { m_AvgTicket = value; }
            get { return m_AvgTicket; }
        }

        public decimal ApprovedVolume
        {
            set { m_ApprovedVolume = value; }
            get { return m_ApprovedVolume; }
        }

        public string CPCNP
        {
            set { m_CPCNP = value; }
            get { return m_CPCNP; }
        }

        public string TID
        {
            set { m_TID = value; }
            get { return m_TID; }
        }

        public decimal TotalApprovedVolume
        {
            set { m_TotalApprovedVolume = value; }
            get { return m_TotalApprovedVolume; }
        }
        public string RiskType 
        {
            set { m_RiskType = value; }
            get { return m_RiskType; }
        }

    }
}

