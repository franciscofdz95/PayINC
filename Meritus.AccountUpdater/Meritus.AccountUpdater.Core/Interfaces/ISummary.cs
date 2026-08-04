using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    public interface ISummary : IRecord
    {
        string MerchantName
        {
            get;
        }

        string MerchantNumber
        {
            get;
        }

        string DiscoverSE
        {
            get;
        }
    }
}
