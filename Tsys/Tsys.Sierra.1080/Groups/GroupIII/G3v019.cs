using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// MasterCard universal cardholder authentication field. see section 4.2.15
    /// </summary>
    public class G3v019 : G3
    {
        private UCAFIndicator _UCAFIndicator;
        private string _AuthenticationData;

        public G3v019(UCAFIndicator indicator, string authData)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.Nineteen;
            this._VersionNumber = "019";
            this._UCAFIndicator = indicator;
            this._AuthenticationData = authData;
        }

        public UCAFIndicator UCAFIndicator
        {
            get
            {
                return this._UCAFIndicator;
            }
        }

        public string AuthenticationData
        {
            get
            {
                return this._AuthenticationData;
            }
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.15
           
           if(this._AuthenticationData.Length > 32)
               throw new GroupException(string.Format("Invalid UCAF authentication data in G3V019 : '{0}'", this._AuthenticationData));

        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append((char)this._UCAFIndicator.GetHashCode());

            if(this._UCAFIndicator != Fields.UCAFIndicator.NotSupported)
                sb.Append(this._AuthenticationData);

            sb.Append(FS);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
