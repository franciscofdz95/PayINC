using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG41 : OptionalDataGroup
    {
        public ODG41()
        {
            InitODGTags();
        }

        private List<ODG41Tags> _ODG41Tags = new List<ODG41Tags>(23);

        private void InitODGTags()
        {
            for (int i = 0; i < 23; i++)
            {
                this._ODG41Tags.Add(new ODG41Tags());
            }
        }

        public void SetOptionalDataGroup41(ODG41Tags odgTag, int index)
        {
            this._ODGType = ODG.ODG_41;

            if (odgTag == null)
            {
                throw new ArgumentNullException("ODG Tag is null.");
            }

            //set odg tag
            this._ODG41Tags[index] = odgTag;
        }


        public override string ToString()
        {
            string str = string.Empty;

            for (int i = 0; i < this._ODG41Tags.Count; i++)
            {
                str += this._ODG41Tags[i].ToString();
            }


            int groupLength = str.Length + 4;

            return groupLength.ToString().PadLeft(4, RecordConstants.ZEROC) + str;
        }


    }

    public class ODG41Tags
    {
        //4 Num 4.141 Group Length
        //Variable A/N 4.140 Group Fields
        //ODG 41 Tag Description
        //TAG Max size Format Reference Content/Description
        //OAI 1 A/N 4.221 Optional Amount Identifier
        //OA 12 NUM 4.220 Optional Amount
        //PON 25 A/N 4.237 Purchase Order Number
        //PTI 3 NUM 4.229 Payment Transaction Indicator
        //IIA 1 A/N 4.182 MC IIAS Indicator
        //SID 20 A/N 4.191 Merchant Seller ID
        //CDV 82 A/N 4.88 Custom Identifier Detail
        //ATS 10 NUM 4.35 Association Timestamp
        //TTT 2 NUM 4.319 Transit Transaction Type Indicator
        //TMI 2 NUM 4.320 Transportation Mode Indicator
        //TFA 9 A/N 4.313 Transaction Fee Amount with Indicator
        //MDO 1 A/N 4.104 Domain Server
        //Group Field Length Format Reference Content
        //EIS 1081 v13.3 ©2006-2015, TSYS Acquiring Solutions, L.L.C. Record types 51
        //MDE 2 A/N 4.201 Mobile Device Type
        //DTC 1 A/N 4.149 Invoice Level Discount Treatment Code
        //TTC 1 A/N 4.293 Tax Treatment Code
        //SQI 1 A/N 4.279 Spend Qualified Indicator
        //TAL 2 A/N 4.306 Token Assurance Level
        //TRI 11 A/N 4.307 Token Requestor ID
        //ARS 1 A/N 4.2 Account Range Status
        //WID 3 A/N 4.183 MasterCard Wallet Identifier
        //ISO 11 NUM 4.151 ISO ID
        //PFI 11 NUM 4.229 Payment Facilitator ID
        //NOTE: The presence of this tag requires use of the
        //SMI TAG as well as Usage2 of ODG 36 Location Detail Transaction Advice Addenda.
        //SMI 15 A/N 4.285 Sub-Merchant ID
        //NOTE: The presence of this tag requires use of the
        //PFI TAG as well as Usage 2 of ODG 36 “Location Detail Transaction Advice Addenda.”

        //private int _GroupLength;
        private string _TagName;
        private int _Size;
        private string _Value;
        private int _MaxSize;
        private Type _Format;
        private bool _IsRightJustified;

        public ODG41Tags()
        {
            this._TagName = string.Empty;
            this._Value = string.Empty;
            this._MaxSize = 0;
        }

        public ODG41Tags(string tagname, string value, int maxsize, Type format, bool isRightJustified)
        {
            this._TagName = tagname;
            this._Value = value;
            this._MaxSize = maxsize;
            this._Size = 5;
            this._Format = format;
            this._IsRightJustified = isRightJustified;
        }

        public override string ToString()
        {
            if (this._Value.Length > 0)
            {
                if (this._Value.Length > this._MaxSize)
                    this._Value = this._Value.Substring(0, this._MaxSize);

                this._Size = this._Value.Length;

                char toFill = new char();

                if (this._Format == typeof(string))
                {
                    toFill = RecordConstants.SPACEC;
                }
                else
                {
                    toFill = RecordConstants.ZEROC;
                }

                if (this._IsRightJustified)
                {
                    this._Value = this._Value.PadLeft(this._Size, toFill);
                }
                else
                {
                    this._Value = this._Value.PadRight(this._Size, toFill);
                }

                string groupField = this._TagName.PadRight(3, RecordConstants.SPACEC) + this._Size.ToString().PadLeft(2, RecordConstants.ZEROC) + this._Value;

                return groupField;
            }

            return string.Empty;

        }

    }
}
