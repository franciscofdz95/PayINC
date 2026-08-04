using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.Security
{
    public enum MPortal
    {
        Unknown = 0,
        Zeus = 1,
        Insight = 2,
        Apex = 3,
        PaymentXP = 4,
        AppXP = 5,
    }

    public interface IPortal
    {
        int PortalID
        {
            get;
        }

        MPortal MeritusPortal
        {
            get;
        }

        string PortalName
        {
            get;
        }

        string Description
        {
            get;
        }

        bool Enabled
        {
            get;
        }

    }
}
