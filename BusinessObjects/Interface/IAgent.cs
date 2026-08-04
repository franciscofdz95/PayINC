using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public interface IAgent
    {
        int AgentID { get; set; }
        string AgentUID { get; set; }
    }
}
