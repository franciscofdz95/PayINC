using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    internal class Header : IHeader
    {
        private const string TRANCODE = "00";
        private const char SYSTEMINDICATOR = 'N';

        private string _MerchantName = "";
        private string _MerchantNumber = "";
        private string _FileTraceNumber = "";
        private bool _TestMode = false;

        public Header()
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

        public string FileTraceNumber
        {
            get
            {
                return this._FileTraceNumber.Trim();
            }
            set
            {
                this._FileTraceNumber = value;
            }
        }

        public char SystemIndicator
        {
            get
            {
                return SYSTEMINDICATOR;
            }
        }

        public bool TestMode
        {
            get
            {
                return this._TestMode;
            }
            set
            {
                this._TestMode = value;
            }
        }

        public string GetRecordString()
        {
            StringBuilder sb = new StringBuilder();

            //tran code [0-1]
            sb.Append(this.TranCode);

            //filler [2]
            sb.Append(" ");

            //merchant name [3-27]
            if (this.MerchantName.Length > 0 && !this.MerchantName.IsAlphaNumericSpace(25))
            {
                throw new AUFormatException(string.Format("Invalid Merchant Name [len={0}, '{1}'] in Request Header", this.MerchantName.Length, this.MerchantName), AUFormatErrorCode.MerchantName);
            }
            
            sb.Append(this.MerchantName.ToUpper().PadRight(25, ' '));

            //filler [28]
            sb.Append(" ");

            //merchant number [29-40]
            if (!this.MerchantNumber.IsNumericLen(12))
                throw new AUFormatException(string.Format("Invalid Merchant Number [len={0}, '{1}'] in Request Header", this.MerchantNumber.Length, this.MerchantNumber), AUFormatErrorCode.MerchantNumber);
            
            sb.Append(this.MerchantNumber.PadLeft(12, ' '));

            //filler [41-44]
            sb.Append("    ");

            //creation date [45-48]
            sb.Append(DateTime.Now.ToString("MMdd"));

            //filler [49-60]
            sb.Append(string.Empty.PadLeft(12, ' '));

            //merchant file trace number [61-63]
            if (!this.FileTraceNumber.IsAlphaNumericSpace(3))
                throw new AUFormatException(string.Format("Invalid File Trace Number [len={0}, '{1}'] in Request Header", this.FileTraceNumber.Length, this.FileTraceNumber), AUFormatErrorCode.FileTraceNumber);

            sb.Append(this.FileTraceNumber.PadLeft(3, ' '));

            //filler [64-70]
            sb.Append(string.Empty.PadLeft(7, ' '));

            //system indicator [71]
            sb.Append(this.SystemIndicator);

            //test/prod indicator [72-75]
            if (this.TestMode)
            {
                sb.Append("TEST");
            }
            else
            {
                sb.Append("    ");
            }

            //file type [76-79]
            sb.Append("CAU1");

            return sb.ToString();
        }


    }
}
