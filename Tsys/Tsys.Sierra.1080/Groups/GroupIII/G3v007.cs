using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;
using Tsys.TsysUtility;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    public class G3v007 : G3
    {
        private string _CVV;
        private CVVPresent _CVVPresent = CVVPresent.NotProvided;

        public G3v007(string cvv)
            : base()
        {
            
            this._G3VersionNumber = GroupIII.G3VersionNumber.Seven;
            this._VersionNumber = "007";
            this._CVV = cvv.PadLeft(4,' ');
        
            if (string.IsNullOrWhiteSpace(this._CVV))
            {
                this._CVVPresent = CVVPresent.NotProvided;
            }
            else
            {
                if (this._CVV == "000")
                {
                    // Verification Code is present but illegible
                    this._CVVPresent = Fields.CVVPresent.Illegible;
                }
                else
                {
                    this._CVVPresent = Fields.CVVPresent.Present;
                }
            }

        }

        public CVVPresent CVVPresent
        {
            get
            {
                return this._CVVPresent;
            }
            set
            {
                this._CVVPresent = value;
            }
        }

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.5

            if (this._CVV.Length > 4)
            {
                throw new GroupException(string.Format("Invalid CVV in G3V007 : '{0}'", this._CVV));
            }
            if (!this._CVV.IsValid(4, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new GroupException(string.Format("Invalid CVV in G3V007: '{0}'", this._CVV));
            }

        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);

            sb.Append(this._CVVPresent.GetHashCode());

            //0 = Only the normal Response Code should be returned
            //1 = Response code and the Verification Code result code should be returned
            if (this._CVVPresent == Fields.CVVPresent.Present)
            {
                sb.Append("1");
            }
            else
            {
                sb.Append("0");
            }

            sb.Append(this._CVV.PadLeft(4, ' '));
            sb.Append(GS);

            return sb.ToString();

        }
    }
}
