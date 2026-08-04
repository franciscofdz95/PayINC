using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Product participation group (G3v026). see section 4.2.22
    /// </summary>
    public class G3v026 : G3
    {
        private string _ProductParticipationGroup = "A";

        public G3v026()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.TwentySix;
            this._VersionNumber = "026";
        }

        public G3v026(string prodParticipationGroup)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.TwentySix;
            this._VersionNumber = "026";
            this._ProductParticipationGroup = prodParticipationGroup;
        }


        public string ProductParticipationGroup
        {
            get
            {
                return this._ProductParticipationGroup;
            }
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.22
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append(this._ProductParticipationGroup);
            sb.Append(FS);
            sb.Append(GS);


            return sb.ToString();
        }
    }
}
