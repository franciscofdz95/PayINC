using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Gen 2 terminal authentication (G3v049). see section 4.2.45
    /// </summary>
    public class G3v049 : G3
    {
        private string _GenKey;

        public G3v049(string genKey)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.FortyNine;
            this._VersionNumber = "049";
            this._GenKey = genKey;
        }

        public string GenKey
        {
            get
            {
                return this._GenKey;
            }
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.45
            if (this._GenKey.Length != 24)
            {
                throw new GroupException(string.Format("Invalid GenKey in G3V049 : '{0}'", this._GenKey));
            }
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append(this._GenKey);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
