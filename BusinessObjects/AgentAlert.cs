using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AgentAlert : BaseAlert, IAgent
    {
        private int m_AgentID = int.MinValue;
        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        private string m_AgentUID = string.Empty;
        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }
    }
}
