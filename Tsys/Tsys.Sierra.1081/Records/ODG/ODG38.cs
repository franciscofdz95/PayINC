using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG38 : OptionalDataGroup
    {
        private string _VersionNumber;
        private string _CardLevelResults;

        public ODG38(string versionNumber, string cardLevelResults)
        {
            this._ODGType = ODG.ODG_38;
            this._VersionNumber = versionNumber;
            this._CardLevelResults = cardLevelResults;
        }

        public override string ToString()
        {
            if (this._VersionNumber.Length > 3)
                this._VersionNumber = this._VersionNumber.Substring(0, 3);
            else
                this._VersionNumber = this._VersionNumber.PadLeft(3, RecordConstants.ZEROC);

            if (this._CardLevelResults.Length > 2)
                this._CardLevelResults = this._CardLevelResults.Substring(0, 2);
            else
                this._CardLevelResults = this._CardLevelResults.PadLeft(2, RecordConstants.SPACEC);

            return this._VersionNumber + this._CardLevelResults;
        }

    }
}
