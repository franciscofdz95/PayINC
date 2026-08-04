using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class AgentFee : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public AgentFee Clone()
        {
            return (AgentFee)this.MemberwiseClone();
        }

        string m_UID = string.Empty;
        string m_AgentUID = string.Empty;
        int m_AgentID = -1;
        decimal m_Cost;
        decimal m_MerchantCost;
        bool m_Enabled = false;

        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;

        //string m_Description = string.Empty;
        //string m_CardType = string.Empty;
        //string m_Fee = string.Empty;
        
        //public string Description
        //{
        //    get { return m_Description; }
        //    set { m_Description = value; }
        //}

        //public string CardType
        //{
        //    get { return m_CardType; }
        //    set { m_CardType = value; }
        //}

        //public string Fee
        //{
        //    get { return m_Fee; }
        //    set { m_Fee = value; }
        //}

        public AgentFee()
        {
        }

        public AgentFee(string uid, string agentuid, int agentid, decimal cost, bool enabled, DateTime datecreated, string usercreated, string userupdated, DateTime dateupdated)
        {
            this.m_UID = uid;
            this.m_AgentUID = agentuid;
            this.m_AgentID = agentid;
            this.m_Cost = cost;
            this.m_Enabled = enabled;

            this.m_DateCreated = datecreated;
            this.m_UserCreated = usercreated;
            this.m_UserUpdated = userupdated;
            this.m_DateUpdated = dateupdated;
        }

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
        
        public decimal Cost
        {
            get { return m_Cost; }
            set { m_Cost = value; }
        }

        public decimal MerchantCost
        {
            get { return m_MerchantCost; }
            set { m_MerchantCost = value; }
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
    }
}
