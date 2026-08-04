using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Developer information (G3v020). see section 4.2.16
    /// </summary>
    public class G3v020 : G3
    {
        //default developer and version id for Paysafe - Irvine (Meritus)
        private string _DeveloperId = "001521";
        private string _VersionId = "B333";

        public G3v020()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.Twenty;
            this._VersionNumber = "020";
        }

        public G3v020(string developerId, string versionId)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.Twenty;
            this._VersionNumber = "020";
            this._DeveloperId = developerId;
            this._VersionNumber = versionId;
        }

        public string DeveloperId
        {
            get
            {
                return this._DeveloperId;
            }
        }

        public string VersionId
        {
            get
            {
                return this._VersionId;
            }
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.16
            if (!this._DeveloperId.IsValid(6, Validator.AlphaNumericOnly))
            {
                throw new GroupException(string.Format("Invalid Developer Id in G3V020 : '{0}'", this._DeveloperId));
            }

            if (!this._VersionId.IsValid(4, Validator.AlphaNumericOnly))
            {
                throw new GroupException(string.Format("Invalid Version Id in G3V020 : '{0}'", this._VersionId));
            }
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append(this._DeveloperId);
            sb.Append(this._VersionId);
            sb.Append(FS);

            //skip gateway id
            sb.Append(FS);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
