using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Additional amounts (G3v022). Support for additional amount.
    /// </summary>
    public class G3v022 : G3
    {
        //TO DO: As of now this calss does not support additional amounts, we'll need to 
        //implement it support additional amounts if there is a need for it. What this class 
        //currently does is send a Request message - Additional amounts participant 
        //(no request amounts, version 022). PLEASE SEE SECTION 4.2.18 FOR MORE DETAILS
        public G3v022()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.TwentyTwo;
            this._VersionNumber = "022";
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.18
            //no need to validate as this is used to receive a value after authorization
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);
            sb.Append(GS);

            return sb.ToString();
        }
    }
}
