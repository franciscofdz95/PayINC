using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AccountUpdater.Records
{
    public interface IRecord
    {
        string TranCode
        {
            get;
        }

        string GetRecordString();
    }
}
