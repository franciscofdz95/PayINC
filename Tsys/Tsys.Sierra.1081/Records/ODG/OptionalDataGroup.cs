using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public abstract class OptionalDataGroup : IOptionalDataGroup
    {
        protected ODG _ODGType = ODG.NotSet;

        public ODG ODGType
        {
            get
            {
                return this._ODGType;
            }
        }

        public override abstract string ToString();

    }
}
