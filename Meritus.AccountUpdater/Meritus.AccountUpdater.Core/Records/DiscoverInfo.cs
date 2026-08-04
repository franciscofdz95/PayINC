using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    internal class DiscoverInfo : IDiscoverInfo
    {
        private const string TRANCODE = "01";
        private const char CARDCODE = 'D';
        private string _ProcessorName = "";
        private string _PID = "";
        private char _MailboxID = 'W';

        public DiscoverInfo(string pid, char mailboxId, string processorName)
        {
            this._PID = pid;
            this._MailboxID = mailboxId;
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

        public string PID
        {
            get
            {
                return this._PID.Trim();
            }
        }

        public char MailboxID
        {
            get
            {
                return this._MailboxID;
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

            if (!this.PID.IsNumeric(11))
                throw new AUFormatException(string.Format("Invalid PID [len={0}, '{1}'] in Request Discover", this.PID.Length, this.PID), AUFormatErrorCode.PID);

            //discover pid [19-29]
            sb.Append(this.PID.ToUpper().PadRight(11, ' '));

            //discover mailbox id [30]
            if(!(this.MailboxID == 'R' || this.MailboxID == 'W'))
                throw new AUFormatException(string.Format("Invalid Mailbox ID [{0}] in Request Discover", this.MailboxID), AUFormatErrorCode.MailBoxID);

            sb.Append(this.MailboxID);

            //filler [31-34]
            sb.Append(string.Empty.PadLeft(4, ' '));

            if (this.ProcessorName.Length > 0 && !this.ProcessorName.IsAlphaNumeric(25))
                throw new AUFormatException(string.Format("Invalid Processor Name [len={0}, '{1}'] in Request Discover", this.ProcessorName.Length, this.ProcessorName), AUFormatErrorCode.ProcessorName);

            //processor name [35-59]
            sb.Append(this.ProcessorName.Trim().ToUpper().PadRight(25, ' '));

            //filler [60-79]
            sb.Append(string.Empty.PadLeft(20, ' '));

            return sb.ToString();
        }
    }
}
