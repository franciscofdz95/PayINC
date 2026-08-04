using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.SalesPartners
{

    /// <summary>
    /// enum for agent group ids to be used to identify type of Sales partner
    /// this references the table AgentGroup in database
    /// </summary>
    public enum SalesPartnerType
    {
        Unknown = 0,
        MidMarket = 1,
        DirectSales = 2,
        IndependentContractor = 3,
        House = 4,
        StrategicAlliance = 5
    }

    public interface ISalesPartner
    {
        int SalesPartnerID
        {
            get;
        }
    }
}
