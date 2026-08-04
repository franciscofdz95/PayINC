using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public interface IOptionalDataGroup
    {
        ODG ODGType
        {
            get;
        }

        string ToString();
    }
}
