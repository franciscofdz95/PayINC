using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    public interface ICard : IRecord
    {
        char CardCode
        {
            get;
        }

        string ProcessorName
        {
            get;
        }
    }
}
