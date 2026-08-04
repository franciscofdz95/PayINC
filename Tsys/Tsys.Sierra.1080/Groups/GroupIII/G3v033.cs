using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// Reversal request/adjustment response code (G3v033). see section 4.2.29
    /// </summary>
    public class G3v033 : G3
    {
        private ReversalCode _ReversalCode;

        public G3v033(ReversalCode code)
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.ThirtyThree;
            this._VersionNumber = "033";
            this._ReversalCode = code;
        }

        public ReversalCode ReversalCode
        {
            get
            {
                return this._ReversalCode;
            }
        }

        public override void Validate()
        {
            //no need to validate
        }

        public override string ToRequestString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);

            sb.Append(G3v033.GetReversalRequestCode(this._ReversalCode));
            sb.Append(GS);

            return sb.ToString();
        }

        private static string GetReversalRequestCode(ReversalCode code)
        {
            if(code == ReversalCode.CustomerDirected)
            {
                return "17";
            }
            else if(code == ReversalCode.Partial)
            {
                return "32";
            }
            else if(code == ReversalCode.CNPSuspectFraud)
            {
                return "34";
            }

            throw new Exception("Unknown/Invalid Reversal Request Code");
        }

    }
}
