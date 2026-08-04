using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantCardCurrency
    {
        private int _PlatformCurrencyCardID = 0;
        private string _CurrencyCode = "";
        private string _CurrencyNum = "";
        private CardType _CardType = CardType.Unknown;

        public MerchantCardCurrency()
        {

        }

        public int PlatformCurrencyCardID
        {
            get
            {
                return this._PlatformCurrencyCardID;
            }
            set
            {
                this._PlatformCurrencyCardID = value;
            }
        }

        public string CurrencyCode
        {
            get
            {
                return this._CurrencyCode;
            }
            set
            {
                this._CurrencyCode = value;
            }
        }

        public string CurrencyNum
        {
            get
            {
                return this._CurrencyNum;
            }
            set
            {
                this._CurrencyNum = value;
            }
        }

        public CardType CardType
        {
            get
            {
                return this._CardType;
            }
            set
            {
                this._CardType = value;
            }
        }
    }
}
