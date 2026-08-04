using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AccountUpdater.Logging;
using Meritus.AccountUpdater.Records;

namespace Meritus.AccountUpdater
{
    public class CardAccount : ICardDetail
    {
        protected const string TRANCODE = "80";

        public CardType Card { get; set; }

        public string CardNumber { get; set; }

        public string CardNumberMask
        {
            get
            {
                return this.CardNumber.GetMaskedCreditCard();
            }
        }

        public string CardExp { get; set; }

        public string UpdatedCardNumber { get; set; }

        public string UpdatedCardNumberMask
        {
            get
            {
                return this.UpdatedCardNumber.GetMaskedCreditCard();
            }
        }

        public string UpdatedCardExp { get; set; }

        public string ResponseCode { get; set; }

        public long BatchRecordID { get; set; }

        public bool ClosedAccount { get; set; }

        public DateTime ResponseDate { get; set; }

        public long CardTokenID { get; set; }

        public string TranCode
        {
            get
            {
                return TRANCODE;
            }
        }

        public string MerchantNumber { get; set; }

        public string MerchantName { get; set; }

        public string DiscoverSE { get; set; }

        public long SourceID { get; set; }

        public int MerchantID { get; set; }

        public int BatchID { get; set; }
        
        public string LastFour { get; set; }

        public string NewLastFour { get; set; }

        //Ani: START: PXP-2932
        public string NewCardFirstDigit { get; set; }

        public string ResponseStatus { get; set; }
       
        public string UpdateType { get; set; }
        //Ani: END: PXP-2932

        private ILog _Log = new Log();

        public CardAccount()
        {
            // set defaults
            this.Card = CardType.Unknown;
            this.BatchRecordID = 0;
            this.ResponseDate = DateTime.MinValue;
            this.ClosedAccount = false;
            this.CardTokenID = 0;
            this.MerchantNumber = string.Empty;
            this.MerchantName = string.Empty;
            this.DiscoverSE = string.Empty;
            this.MerchantID = 0;
            this.BatchID = 0;
            this.ResponseCode = string.Empty;
            this.CardNumber = string.Empty;
            this.UpdatedCardNumber = string.Empty;
            this.LastFour = string.Empty;
            this.NewLastFour = string.Empty;
            this.NewCardFirstDigit = string.Empty;
            //Ani: START: PXP-2932
            this.ResponseStatus = string.Empty;
            this.UpdateType = string.Empty;
            //Ani: END: PXP-2932
        }

        public CardAccount(ILog myLog)
            : this()
        {
            this._Log = myLog;
        }

        public string GetRecordString()
        {
            StringBuilder sb = new StringBuilder();

            //tran code
            sb.Append("C1");

            //card type code
            switch (this.Card)
            {
                case CardType.MasterCard:
                    sb.Append("M");
                    break;

                case CardType.Visa:
                    sb.Append("V");
                    break;

                case CardType.Discover:
                    sb.Append("D");
                    break;

                default:
                    throw new AUFormatException("Card Type not supported.", AUFormatErrorCode.CardTypeNotSupported);
            }

            //current card number
            sb.Append(this.CardNumber.PadRight(16, ' '));

            //current card exp
            sb.Append(this.CardExp.PadRight(4, ' '));

            //space fill
            sb.Append(string.Empty.PadLeft(22, ' '));

            //merchant reference number
            sb.Append(this.SourceID.ToString().PadRight(13, ' '));

            //space fill
            sb.Append(string.Empty.PadLeft(22, ' '));

            return sb.ToString();
        }
    }
}
