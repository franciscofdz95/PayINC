using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// MOTO/ e-Commerce (G3v014) indicator. see section 4.2.11 for more details
    /// </summary>
    public class G3v014 : G3
    {
        private MotoEcommIndicator _MotoEcommIndicator;

        public G3v014(MotoEcommIndicator indicator)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.Fourteen;
            this._VersionNumber = "014";
            this._MotoEcommIndicator = indicator;
        }

        public MotoEcommIndicator MotoEcommIndicator
        {
            get
            {
                return this._MotoEcommIndicator;
            }
        }
        
        public override void Validate()
        {
            //no need to validate anything
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append((char)this._MotoEcommIndicator.GetHashCode());
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
