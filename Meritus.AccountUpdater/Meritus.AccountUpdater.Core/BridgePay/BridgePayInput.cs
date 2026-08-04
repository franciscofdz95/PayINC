using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Meritus.AccountUpdater.Records;

namespace Meritus.AccountUpdater.BridgePay
{
    class BridgePayInput : IBridgePayInput
    {
        private const string ClientID = "42";
        private const string ClientName = "PaysafeIrvine";
        private string _rowID = "0";
        private string _cardNumber = string.Empty;
        private string _expirationDate = string.Empty;
        private string _batchID = string.Empty;

        public string rowID
        {
            get
            {
                return this._rowID;
            }

        }

        public string cardNumber
        {
            get
            {
                return this._cardNumber.Trim();
            }
        }

        public string expirationDate
        {
            get
            {
                return this._expirationDate.Trim();
            }
        }

        public string batchID
        {
            get
            {
                return this._batchID.Trim();
            }
        }

        public BridgePayInput(string cardNumber, string expirationDate, string rowID, string batchID)
        {
            this._cardNumber = cardNumber;
            this._expirationDate = expirationDate;
            this._rowID = rowID.ToString();
            this._batchID = batchID;
        }

        public string GetRecordString()
        {
            StringBuilder sb = new StringBuilder();

            //ClientID
            sb.Append(ClientID.ToString().AppendPipe());

            //RowID
            sb.Append(this.rowID.ToString().AppendPipe());

            //CardNumber
            if (this.cardNumber.Length < 16)
                throw new AUFormatException(string.Format("Invalid CardNumber [len={0}] in BridgePay Request", this.cardNumber.Length), AUFormatErrorCode.CardNumberLength);

            sb.Append(this.cardNumber.Trim().AppendPipe());

            sb.Append(this.expirationDate.AppendPipe());

            sb.Append(this.batchID);

            return sb.ToString();
        }
    }
}
