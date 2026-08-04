using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    public interface IDiscoverInfo : ICard
    {
        string PID
        {
            get;
        }

        char MailboxID
        {
            get;
        }
    }
}
