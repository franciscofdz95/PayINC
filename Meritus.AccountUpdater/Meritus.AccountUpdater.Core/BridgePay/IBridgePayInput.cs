using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.BridgePay
{
    interface IBridgePayInput
    {
        string rowID
        {
            get;
        }

        string cardNumber
        {
            get;
        }

        string expirationDate
        {
            get;
        }

        string batchID
        {
            get;
        }

    }
}
