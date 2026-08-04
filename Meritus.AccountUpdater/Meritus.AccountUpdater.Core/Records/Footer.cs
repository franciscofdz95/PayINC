using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    internal class Footer : IFooter
    {
        private const string TRANCODE = "80";

        private string _MerchantName = "";
        private string _MerchantNumber = "";
        private int _RecordCount = 0;

        public Footer()
        {

        }

        public string TranCode
        {
            get
            {
                return TRANCODE;
            }
        }

        public string MerchantName
        {
            get
            {
                return this._MerchantName.Trim();
            }
            set
            {
                this._MerchantName = value;
            }
        }

        public string MerchantNumber
        {
            get
            {
                return this._MerchantNumber.Trim();
            }
            set
            {
                this._MerchantNumber = value;
            }
        }

        public int RecordCount
        {
            get
            {
                return this._RecordCount;
            }
            set
            {
                this._RecordCount = value;
            }
        }

        public string GetRecordString()
        {
            StringBuilder sb = new StringBuilder();

            //tran code [0-1]
            sb.Append(this.TranCode);

            //filler [2]
            sb.Append(" ");

            if (this.MerchantName.Length > 0 && !this.MerchantName.IsAlphaNumericSpace(25))
                throw new AUFormatException(string.Format("Invalid Merchant Name [len={0}, '{1}'] in Request Footer", this.MerchantName.Length, this.MerchantName), AUFormatErrorCode.MerchantName);

            //merchant name [3-27]
            sb.Append(this.MerchantName.ToUpper().PadRight(25, ' '));

            //filler [28]
            sb.Append(" ");

            if (!this.MerchantNumber.IsNumericLen(12))
                throw new AUFormatException(string.Format("Invalid Merchant Number [len={0}, '{1}'] in Request Footer", this.MerchantNumber.Length, this.MerchantNumber), AUFormatErrorCode.MerchantNumber);

            //merchant number [29-40]
            sb.Append(this.MerchantNumber.PadLeft(12, ' '));

            //filler [41-44]
            sb.Append("    ");

            //record count [45-53]
            sb.Append(this.RecordCount.ToString().PadLeft(9, '0'));

            //filler [54-79]
            sb.Append(string.Empty.PadLeft(26, ' '));

            return sb.ToString();
        }

    }
}
