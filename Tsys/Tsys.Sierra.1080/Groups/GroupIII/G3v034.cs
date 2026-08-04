using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Card product code (G3v034). see section 4.2.30
    /// </summary>
    public class G3v034 : G3
    {
        public G3v034()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.ThirtyFour;
            this._VersionNumber = "034";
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
