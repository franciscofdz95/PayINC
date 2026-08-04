using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    internal class VisaInfo : IVisaInfo
    {
        private const string TRANCODE = "01";
        private const char CARDCODE = 'V';
        private string _ProcessorName = "";
        private string _AcquirerBin = "";

        public VisaInfo(string acqBin, string processorName)
        {
            this._AcquirerBin = acqBin;
            this._ProcessorName = processorName;
        }

        public string TranCode
        {
            get
            {
                return TRANCODE;
            }
        }

        public char CardCode
        {
            get
            {
                return CARDCODE;
            }
        }

        public string ProcessorName
        {
            get
            {
                return this._ProcessorName.Trim();
            }
        }

        public string AcquirerBin
        {
            get
            {
                return this._AcquirerBin.Trim();
            }
        }

        public string GetRecordString()
        {
            StringBuilder sb = new StringBuilder();

            //tran code [0-1]
            sb.Append(this.TranCode);

            //card type code [2]
            sb.Append(this.CardCode);

            //filler [3-18]
            sb.Append(string.Empty.PadLeft(16, ' '));

            if (!this.AcquirerBin.IsNumeric(6))
                throw new AUFormatException(string.Format("Invalid Acquirer BIN [len={0}, '{1}'] in Request Visa", this.AcquirerBin.Length, this.AcquirerBin), AUFormatErrorCode.AcquirerBIN);

            //visa acquirer bin [19-24]
            sb.Append(this.AcquirerBin.PadRight(6, ' '));

            //filler [25-34]
            sb.Append(string.Empty.PadLeft(10, ' '));

            if (this.ProcessorName.Length > 0 && !this.ProcessorName.IsAlphaNumeric(25))
                throw new AUFormatException(string.Format("Invalid Processor Name [len={0}, '{1}'] in Request Visa", this.ProcessorName.Length, this.ProcessorName), AUFormatErrorCode.ProcessorName);

            //processor name [35-59]
            sb.Append(this.ProcessorName.ToUpper().PadRight(25, ' '));

            //filler [60-79]
            sb.Append(string.Empty.PadLeft(20, ' '));

            return sb.ToString();
        }
    }
}
