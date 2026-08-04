using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    class G3v048: G3
    {
        public G3v048()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.FortyEight;
            this._VersionNumber = "048";
        }

        public override void Validate()
        {
            //no need to validate
        }

        public override string ToRequestString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
