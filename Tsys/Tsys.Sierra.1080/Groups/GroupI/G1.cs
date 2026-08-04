using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Groups.GroupI
{

    public class G1 : Group1080
    {
        private char _RecordFormat = 'D';
        private char _AppType = '4';
        private char _Delimiter = DELIMITER;

        //6 num
        private string _AcquirerBIN = "";
        
        //12 num
        private string _MerchantNumber = "";

        //4 num
        private string _StoreNumber = "";

        //4 num
        private string _TerminalNumber = "";

        private char _DeviceCode = DEVICE_CODE;

        private IndustryCode _IndustryCode = IndustryCode.Unknown;

        private string _CurrencyCode = US_CURRENCY_CODE;
        
        private string _CountryCode = US_CURRENCY_CODE;

        //9 AN This field is left-justified and space-filled.
        private string _CityCode = "";

        private string _LanguageIndicator = LANGUAGE_INDICATOR;

        private string _TimeZoneDiff = TIME_ZONE_DIFFERENTIAL;

        //4 num
        private string _MCC = "";

        private RequestedACI _RequestedACI = RequestedACI.CPS_Capable;

        //4 num
        private string _TransSeqNumber = "";

        //2 A/N
        private TransactionCode _TransactionCode = TransactionCode.NotSet;

        private CardholderIDCode _CardholderIdentificationCode;

        private AccountDataSourceCode _AccountDataSourceCode;

        //card holder account info
        private string _CardNumber = "";
        private string _CardExpMMYY = "";
        private string _CVV = "";
        private string _Track1Data = "";
        private string _Track2Data = "";

        //avs fields
        //21 A/N
        private string _BillingAddress = "";
        //7 A/N
        private string _BillingPostalCode = "";

       

        private decimal _TransAmount = 0.00m;

        private decimal _ReturnAmount = 0.00m;


        //card acceptor fields
        //25 A/N
        private string _MerchantName = "";
        //13 A/N
        private string _MerchantCity = "";
        //2 A/N
        private string _MerchantStateCode = "";

        //auth reversal fields
        //15 A/N
        private string _TransactionIdentifier = "";
        //6 A/N
        private string _AuthCode = "";
        //6 N
        private string _TransDate = "";
        //6 N
        private string _TransTime = "";
        //12 A/N
        private string _RetrievalRefNumber = "";

        private bool _IsRecurring;
        private bool _IsInstallment;

        public G1()
        {

        }

        #region Properties

        public string AcquirerBIN
        {
            get
            {
                return this._AcquirerBIN;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._AcquirerBIN = value;
                }
                else if (value.Length > 6)
                {
                    this._AcquirerBIN = value.Substring(0, 6);
                }
                else
                {
                    this._AcquirerBIN = value;
                }
            }
        }

        public string MerchantNumber
        {
            get
            {
                return this._MerchantNumber;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._MerchantNumber = value;
                }
                else if (value.Length > 12)
                {
                    this._MerchantNumber = value.Substring(0, 12);
                }
                else
                {
                    this._MerchantNumber = value;
                }
            }
        }

        public string StoreNumber
        {
            get
            {
                return this._StoreNumber;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._StoreNumber = value;
                }
                else if (value.Length > 4)
                {
                    this._StoreNumber = value.Substring(0, 4);
                }
                else
                {
                    this._StoreNumber = value;
                }
            }
        }

        public string TerminalNumber
        {
            get
            {
                return this._TerminalNumber;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._TerminalNumber = value;
                }
                else if (value.Length > 4)
                {
                    this._TerminalNumber = value.Substring(0, 4);
                }
                else
                {
                    this._TerminalNumber = value;
                }
            }
        }

        public char DeviceCode
        {
            get
            {
                return this._DeviceCode;
            }
        }

        public IndustryCode IndustryCode
        {
            get
            {
                return this._IndustryCode;
            }
            set
            {
                this._IndustryCode = value;
            }
        }

        public string CurrencyCode
        {
            get
            {
                return this._CurrencyCode;
            }
        }

        public string CountryCode
        {
            get
            {
                return this._CountryCode;
            }
        }

        public string CityCode
        {
            get
            {
                return this._CityCode;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._CityCode = value;
                }
                else if (value.Length > 9)
                {
                    this._CityCode = value.Substring(0, 9);
                }
                else
                {
                    this._CityCode = value;
                }
            }
        }

        public string LanguageIndicator
        {
            get
            {
                return this._LanguageIndicator;
            }
        }

        public string TimeZoneDiff
        {
            get
            {
                return this._TimeZoneDiff;
            }
        }

        public string MCC
        {
            get
            {
                return this._MCC;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._MCC = value;
                }
                else if (value.Length > 4)
                {
                    this._MCC = value.Substring(0, 4);
                }
                else
                {
                    this._MCC = value;
                }
            }
        }

        public RequestedACI RequestedACI
        {
            get
            {
                return this._RequestedACI;
            }
            set
            {
                this._RequestedACI = value;
            }
        }

        public string TransSeqNumber
        {
            get
            {
                return this._TransSeqNumber;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._TransSeqNumber = value;
                }
                else if (value.Length > 4)
                {
                    this._TransSeqNumber = value.Substring(0, 4);
                }
                else
                {
                    this._TransSeqNumber = value;
                }
            }
        }

        public TransactionCode TransactionCode
        {
            get
            {
                return this._TransactionCode;
            }
            set
            {
                this._TransactionCode = value;
            }
        }

        public CardholderIDCode CardholderIdentificationCode
        {
            get
            {
                return this._CardholderIdentificationCode;
            }
            set
            {
                this._CardholderIdentificationCode = value;
            }
        }

        public AccountDataSourceCode AccountDataSourceCode
        {
            get
            {
                return this._AccountDataSourceCode;
            }
            set
            {
                this._AccountDataSourceCode = value;
            }
        }

        public string CardNumber
        {
            get
            {
                return this._CardNumber;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._CardNumber = value;
                }
                else if (value.Length > 19)
                {
                    this._CardNumber = value.Substring(0, 19);
                }
                else
                {
                    this._CardNumber = value;
                }
            }
        }

        public string CardExpMMYY
        {
            get
            {
                return this._CardExpMMYY;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._CardExpMMYY = value;
                }
                else if (value.Length > 4)
                {
                    this._CardExpMMYY = value.Substring(0, 4);
                }
                else
                {
                    this._CardExpMMYY = value;
                }
            }
        }

        public string CVV
        {
            get
            {
                return this._CVV;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._CVV = value;
                }
                else if (value.Length > 4)
                {
                    this._CVV = value.Substring(0, 4);
                }
                else
                {
                    this._CVV = value;
                }
            }
        }

        public string Track1Data
        {
            get
            {
                return this._Track1Data;
            }
            set
            {
                if(string.IsNullOrEmpty(value))
                {
                    this._Track1Data = value;
                }
                else if (value.Length > 76)
                {
                    this._Track1Data = value.Substring(0, 76);
                }
                else
                {
                    this._Track1Data = value;
                }
            }
        }

        public string Track2Data
        {
            get
            {
                return this._Track2Data;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._Track2Data = value;
                }
                else if (value.Length > 37)
                {
                    this._Track2Data = value.Substring(0, 37);
                }
                else
                {
                    this._Track2Data = value;
                }
            }
        }

        public string BillingAddress
        {
            get
            {
                return this._BillingAddress;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._BillingAddress = value;
                }
                else if (value.Length > 21)
                {
                    this._BillingAddress = value.Substring(0, 21);
                }
                else
                {
                    this._BillingAddress = value;
                }
            }
        }

        public string BillingPostalCode
        {
            get
            {
                return this._BillingPostalCode;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._BillingPostalCode = value;
                }
                else if (value.Length > 9)
                {
                    this._BillingPostalCode = value.Substring(0, 9);
                }
                else
                {
                    this._BillingPostalCode = value;
                }
            }
        }

        public decimal TransAmount
        {
            get
            {
                return this._TransAmount;
            }
            set
            {
                this._TransAmount = value;
            }
        }

        public decimal ReturnAmount
        {
            get
            {
                return this._ReturnAmount;
            }
            set
            {
                this._ReturnAmount = value;
            }
        }


        public string MerchantName
        {
            get
            {
                return this._MerchantName;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._MerchantName = value;
                }
                else if (value.Length > 25)
                {
                    this._MerchantName = value.Substring(0, 25);
                }
                else
                {
                    this._MerchantName = value;
                }
            }
        }

        public string MerchantCity
        {
            get
            {
                return this._MerchantCity;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._MerchantCity = value;
                }
                else if (value.Length > 13)
                {
                    this._MerchantCity = value.Substring(0, 13);
                }
                else
                {
                    this._MerchantCity = value;
                }
            }
        }

        public string MerchantStateCode
        {
            get
            {
                return this._MerchantStateCode;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._MerchantStateCode = value;
                }
                else if(value.Length > 2)
                {
                    this._MerchantStateCode = value.Substring(0, 2);
                }
                else
                {
                    this._MerchantStateCode = value;
                }
            }
        }

        public string TransactionIdentifier
        {
            get
            {
                return this._TransactionIdentifier;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._TransactionIdentifier = value;
                }
                else if (value.Length > 15)
                {
                    this._TransactionIdentifier = value.Substring(0, 15);
                }
                else
                {
                    this._TransactionIdentifier = value;
                }
            }
        }

        public string AuthCode
        {
            get
            {
                return this._AuthCode;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._AuthCode = value;
                }
                else if (value.Length > 6)
                {
                    this._AuthCode = value.Substring(0, 6);
                }
                else
                {
                    this._AuthCode = value;
                }
            }
        }

        public string TransDate
        {
            get
            {
                return this._TransDate;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._TransDate = value;
                }
                else if (value.Length > 6)
                {
                    this._TransDate = value.Substring(0, 6);
                }
                else
                {
                    this._TransDate = value;
                }
            }
        }

        public string TransTime
        {
            get
            {
                return this._TransTime;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._TransTime = value;
                }
                else if (value.Length > 6)
                {
                    this._TransTime = value.Substring(0, 6);
                }
                else
                {
                    this._TransTime = value;
                }
            }
        }

        public string RetrievalRefNumber
        {
            get
            {
                return this._RetrievalRefNumber;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._RetrievalRefNumber = value;
                }
                else if (value.Length > 12)
                {
                    this._RetrievalRefNumber = value.Substring(0, 12);
                }
                else
                {
                    this._RetrievalRefNumber = value;
                }
            }
        }

        public bool IsRecurring
        {
            get
            {
                return this._IsRecurring;
            }

            set
            {
                this._IsRecurring = value;
            }
        }

        public bool IsInstallment
        {
            get
            {
                return this._IsInstallment;
            }

            set
            {
                this._IsInstallment = value;
            }
        }
        

        #endregion

        public override void Validate()
        {
            //TO DO: validate transactions
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._RecordFormat);
            sb.Append(this._AppType);
            sb.Append(this._Delimiter);

            sb.Append(this._AcquirerBIN);
            sb.Append(this._MerchantNumber.PadLeft(12, '0'));
            sb.Append(this._StoreNumber.PadLeft(4, '0'));
            sb.Append(this._TerminalNumber.PadLeft(4, '0'));

            sb.Append(this._DeviceCode);
            sb.Append((char)this._IndustryCode.GetHashCode());
            sb.Append(this._CurrencyCode);

            sb.Append(this._CountryCode);
            sb.Append(this._CityCode.PadRight(9, ' '));
            sb.Append(this._LanguageIndicator);

            sb.Append(this._TimeZoneDiff);
            sb.Append(this._MCC);
            sb.Append((char)this._RequestedACI.GetHashCode());

            sb.Append(this._TransSeqNumber.PadLeft(4, '0'));
            sb.Append(G1.GetTransactionCode(this._TransactionCode));
            sb.Append((char)this._CardholderIdentificationCode.GetHashCode());
            sb.Append((char)this._AccountDataSourceCode.GetHashCode());

            //customer data
            sb.Append(GetCardInfo());

            sb.Append(FS);

            if (!this._TransactionCode.Equals(TransactionCode.OnlineAuthReversal))
            {
                sb.Append(GetCardHolderIdData());
            }

            sb.Append(FS);

            //skip receiving institution
            sb.Append(FS);

            sb.Append((String.Format("{0:0.##}", (Decimal.Round(this._TransAmount, 2) * 100))));

            sb.Append(FS);

            //add secondary amt for Reversals
            if (this._TransactionCode.Equals(TransactionCode.OnlineAuthReversal))
            {
                sb.Append((String.Format("{0:0.##}", (Decimal.Round((this._TransAmount - this._ReturnAmount), 2) * 100))));
            }

            sb.Append(FS);

            //skip market specific data
            sb.Append(FS);

            sb.Append(this.GetCardAcceptorData());

            sb.Append(FS);

            //perform auth reversal
            if (this._TransactionCode.Equals(TransactionCode.OnlineAuthReversal))
            {
                sb.Append(this._TransactionIdentifier);

                sb.Append(FS);

                sb.Append(this.GetReversalCancelDataI());
                
                sb.Append(FS);
            }
            else
            {
                //skip Reversal and Incremental Transaction ID
                sb.Append(FS);

                //skip Reversal and Cancel Data I
                sb.Append(FS);
            }

            return sb.ToString();
        }

        private string GetCardInfo()
        {
            if(!string.IsNullOrWhiteSpace(this._Track1Data))
            {
                return this._Track1Data;
            }
            else if(!string.IsNullOrWhiteSpace(this._Track2Data))
            {
                return this._Track2Data;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(this._CardNumber);
            sb.Append(FS);
            sb.Append(this._CardExpMMYY);
            sb.Append(FS);
           
            //skip CVV
            //sb.Append(this._CVV);
            //sb.Append(FS);
            
            return sb.ToString();
        }

        private string GetCardHolderIdData()
        {
            if(string.IsNullOrEmpty(this._BillingAddress) && string.IsNullOrEmpty(this._BillingPostalCode))
            {
                return "";
            }

            StringBuilder sb = new StringBuilder();

            if(!string.IsNullOrWhiteSpace(this._BillingAddress))
                sb.Append(this._BillingAddress.Replace(" ", "").ToUpper());
            
            sb.Append(SP);

            if (!string.IsNullOrWhiteSpace(this._BillingPostalCode))
                sb.Append(this._BillingPostalCode.Replace(" ", "").ToUpper());

            return sb.ToString();
        }

        private string GetCardAcceptorData()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._MerchantName.ToUpper().PadRight(25, ' '));
            sb.Append(this._MerchantCity.ToUpper().PadRight(13, ' '));
            sb.Append(this._MerchantStateCode.ToUpper().PadRight(2, ' '));

            return sb.ToString();
        }

        private string GetReversalCancelDataI()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._AuthCode);
            sb.Append(this._TransDate);
            sb.Append(this._TransTime);
            sb.Append(this._RetrievalRefNumber);

            return sb.ToString();
        }

        private static string GetTransactionCode(TransactionCode code)
        {
            switch(code)
            {
                case TransactionCode.Purchase:
                    return "54";

                case TransactionCode.CardNotPresent:
                    return "56";

                case TransactionCode.CardAuthentication:
                    return "58";

                case TransactionCode.OnlineAuthReversal:
                    return "59";

                default:
                    throw new Exception("Transaction code not supported");
            }
        }
    }
}
