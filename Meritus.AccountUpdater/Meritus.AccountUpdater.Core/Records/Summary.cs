using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Records
{
    internal class Summary : ISummary
    {
        private const string TRANCODE = "70";
        private string _MerchantName = "";
        private string _MerchantNumber = "";
        private string _DiscoverSE = "";
        private List<CardAccount> _Accounts;

        public Summary(List<CardAccount> accounts, string merchantName, string merchantNumber, string discoverSE)
        {
            this._Accounts = accounts;
            this._MerchantName = merchantName;
            this._MerchantNumber = merchantNumber;
            this._DiscoverSE = discoverSE;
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
        }

        public string MerchantNumber
        {
            get
            {
                return this._MerchantNumber.Trim();
            }
        }

        public string DiscoverSE
        {
            get
            {
                return this._DiscoverSE.Trim();
            }
        }

        public string GetRecordString()
        {
            StringBuilder sb = new StringBuilder();

            foreach (CardAccount account in this._Accounts)
            {
                sb.AppendLine(account.GetRecordString());
            }

            //tran code [0-1]
            sb.Append(this.TranCode);

            //filler [2]
            sb.Append(" ");

            // we don't really check for max length because our dba names can be greater than 25. we just submit the first 25.
            if (this.MerchantName.Length == 0 )
                throw new AUFormatException(string.Format("Invalid Merchant Name [len={0}, '{1}'] in Request Summary", this.MerchantName.Length, this.MerchantName), AUFormatErrorCode.MerchantName);

            //merchant name [3-27]
            sb.Append(this.MerchantName.ToUpper().PadRight(25, ' ').Substring(0, 25));

            //filler [28]
            sb.Append(" ");

            if (!this.MerchantNumber.IsNumericLen(12))
                throw new AUFormatException(string.Format("Invalid Merchant Number [len={0}, '{1}'] in Request Summary", this.MerchantNumber.Length, this.MerchantNumber), AUFormatErrorCode.MerchantNumber);

            //merchant number [29-41]
            sb.Append(this.MerchantNumber.PadLeft(12, ' '));

            //filler [42-54]
            sb.Append(string.Empty.PadLeft(14, ' '));

            //transarmor token type [55-58]
            sb.Append("    ");

            //filler [59]
            sb.Append(" ");

            //merchant trace id [60-62]
            sb.Append("   ");

            //discover SE [63-77]
            if (this._Accounts.Count(p => p.Card == CardType.Discover) > 0)
            {
                if(this.DiscoverSE.Length == 0 || !this.DiscoverSE.IsAlphaNumeric(15))
                    throw new AUFormatException(string.Format("Invalid Discover SE Number [len={0}, '{1}'] for Merchant Number [{2}] in Request Summary", this.DiscoverSE.Length, this.DiscoverSE, this.MerchantNumber), AUFormatErrorCode.DiscoverSE);

                sb.Append(this.DiscoverSE.PadRight(15, ' '));
            }
            else
            {
                sb.Append(string.Empty.PadLeft(15, ' '));
            }

            //filler [78-79]
            sb.Append("  ");

            return sb.ToString();
        }
    }
}
