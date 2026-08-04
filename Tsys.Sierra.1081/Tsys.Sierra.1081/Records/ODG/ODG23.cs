using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG23 : OptionalDataGroup
    {
        private string _ODGMap;

        public ODG23(string odgMap)
        {
            this._ODGType = ODG.ODG_23;
            this._ODGMap = odgMap;
        }

        public override string ToString()
        {
            return this._ODGMap;
        }


    }
}
