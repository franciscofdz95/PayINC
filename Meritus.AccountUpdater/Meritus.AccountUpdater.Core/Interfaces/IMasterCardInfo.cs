using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    public interface IMasterCardInfo : ICard
    {
        string ICA
        {
            get;
        }
    }
}
