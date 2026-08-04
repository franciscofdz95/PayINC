using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Spend qualified indicator (G3v061). This group should be sent on all Visa transactions.
    /// see section 4.2.57
    /// </summary>
    public class G3v061 : G3
    {
        public G3v061()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.SixtyOne;
            this._VersionNumber = "061";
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
