using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    public class G3v067: G3
    {
        //Undefined Authorization Indicator
        string _AuthorizationIndicator = "U";
        public G3v067()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.SixtySeven;
            this._VersionNumber = "067";
        }

        public G3v067(string AuthorizationIndicator)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.SixtySeven;
            this._VersionNumber = "067";
            this._AuthorizationIndicator = AuthorizationIndicator;
        }

        public string AuthorizationIndicator
        {
            get
            {
                return this._AuthorizationIndicator;
            }
        }

        public override void Validate()
        {
            //no need to validate anything, this G is pretty much hardcoded
        }

        public override string ToRequestString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append(this._AuthorizationIndicator);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
