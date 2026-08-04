using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// American Express additional data. see section 4.2.24. 
    /// this class will hard code values sent for G3v028. 
    /// </summary>
    public class G3v028 : G3
    {
        public G3v028() :
            base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.TwentyEight;
            this._VersionNumber = "028";
        }

        public override void Validate()
        {
            //TO DO: no need to validate since we're hardcoding values.
            //but if we decide to accept merchant/customer values for AMEX
            //transaction, then heck yea, we'll need to validate
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);

            //for now we only have the ITD format but we may need to implement 
            //the APD format (section 5.17.2) for retail merchant
            sb.Append(this.GetITDFormat());
            
            sb.Append(FS);
            sb.Append(GS);

            return sb.ToString();
        }

        private string GetITDFormat()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("AX");
            sb.Append("ITD");

            //customer email tag, var length and value
            sb.Append("CE ");
            sb.Append("24");
            sb.Append("CFFROST@EMAILADDRESS.COM");

            //customer host name tag, var length and value
            sb.Append("CH ");
            sb.Append("14");
            sb.Append("PHX.QW.AOL.COM");

            //http browser type tag, var length and value
            sb.Append("HBT");
            sb.Append("46");
            sb.Append("MOZILLA/4.0 (COMPATIBLE; MSIE 5.0; WINDOWS 95)");

            //ship to country tag, var length and value
            sb.Append("STC");
            sb.Append("03");
            sb.Append("840");

            //shipping method tag, var length and value
            sb.Append("SM ");
            sb.Append("02");
            sb.Append("04");

            //Merchant Product SKU tag, var length and value
            sb.Append("MPS");
            sb.Append("10");
            sb.Append("1234567890");

            //customer IP 
            sb.Append("127.142.005.056");
            
            //customer ani
            sb.Append("6025551212");

            //customer II digits
            sb.Append("00");

            return sb.ToString();
        }
    }
}
