using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    public interface IHeader : IRecord
    {
        string MerchantName
        {
            get;
        }

        string MerchantNumber
        {
            get;
        }

        string FileTraceNumber
        {
            get;
        }

        char SystemIndicator
        {
            get;
        }

        bool TestMode
        {
            get;
        }

        

    }
}
