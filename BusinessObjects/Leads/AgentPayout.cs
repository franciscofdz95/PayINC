using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class AgentPayout : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public AgentPayout Clone()
        {
            return (AgentPayout)this.MemberwiseClone();
        }

        string m_UID = string.Empty;
        string m_AgentUID = string.Empty;
        int m_AgentID;
        int m_ZID;
        string m_PayoutAgentUID = string.Empty;
        int m_ID;
        int m_Level;
        decimal m_Rate;
        int m_DbaID;
        string m_Dba = string.Empty;
        bool m_Payout = false;

        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;


        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }

        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        public int ZID
        {
            get { return m_ZID; }
            set { m_ZID = value; }
        }

        public string PayoutAgentUID
        {
            get { return m_PayoutAgentUID; }
            set { m_PayoutAgentUID = value; }
        }

        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public int Level
        {
            get { return m_Level; }
            set { m_Level = value; }
        }

        public decimal Rate
        {
            get { return m_Rate; }
            set { m_Rate = value; }
        }

        public int DbaID
        {
            get { return m_DbaID; }
            set { m_DbaID = value; }
        }

        public string Dba
        {
            get { return m_Dba; }
            set { m_Dba = value; }
        }

        public bool Payout
        {
            get { return m_Payout; }
            set { m_Payout = value; }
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
    }
}
