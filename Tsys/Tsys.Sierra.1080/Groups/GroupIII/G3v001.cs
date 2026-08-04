using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Commerical card request indicator. Use this version number for L2/L3 
    /// authorization, see section 4.2.4 for more details
    /// </summary>
    public class G3v001 : G3
    {
        
        public G3v001()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.One;
            this._VersionNumber = "001";
        }

        public override void Validate()
        {
            //no need to validate anything, this G is pretty much hardcoded
        }

        public override string ToRequestString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append("!010");

            sb.Append(GS);

            return sb.ToString();
        }
    }
}
