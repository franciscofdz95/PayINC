using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Secure e-Commerce transaction. see section 4.2.13
    /// </summary>
    public class G3v017 : G3
    {
        private string _XID;
        private string _CAVV;

        public G3v017(string xid, string cavv)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.Seventeen;
            this._VersionNumber = "017";
            this._XID = xid;
            this._CAVV = cavv;
        }

        public string XID
        {
            get
            {
                return this._XID;
            }
        }

        public string CAVV
        {
            get
            {
                return this._CAVV;
            }
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.13
            
            if (!this._XID.IsValid(40,true, Validator.AlphaNumericOnly))
                throw new GroupException(string.Format("Invalid XID data in G3V017 : '{0}'", this._XID));

            if (!this._CAVV.IsValid(40, Validator.AlphaNumericOnly))
                throw new GroupException(string.Format("Invalid CAVV data in G3V017 : '{0}'", this._CAVV));
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);

            sb.Append(this._XID.PadLeft(40, 'A'));
            sb.Append(this._CAVV.PadLeft(40, 'A'));
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
