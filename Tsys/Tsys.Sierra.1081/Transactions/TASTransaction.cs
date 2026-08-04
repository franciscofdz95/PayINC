using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Records;

namespace Tsys.Sierra1081.Transactions
{
    public class TASTransaction : ITASTransaction
    {
        private ILogging _Log = new TASLogging();
        private List<Level3LineItem> _L3LineItems = new List<Level3LineItem>();
        private ITASMerchant _Merchant;

        private TransactionCode _TransCode;
        private long _TransID;
        private string _CardNumber;
        private CardType _CardType = CardType.Unknown;
        private decimal _SettlementAmt;
        private decimal _AuthorizedAmt;
        private string _AuthCode;
        private char _AVSResultCode;
        private string _CAVVResponseCode;
        private string _ResponseCode;
        private string _TransactionIdentifier;
        private string _ValidationCode;
        private char _RequestedACI;
        private char _ReturnedACI;
        private char _AuthorizationSourceCode;
        private string _MerchantData;
        private char _AccountDataSourceCode;
        private char _CardholderIdCode;
        private string _LocalTransTime;
        private string _LocalTransDate;
        private bool _IsLevel2 = false;
        private bool _IsRecurring = false;
        private decimal _LocalTaxAmount;
        private string _DestinationZipCode;
        private string _ShipFromZipCode;
        private string _ReferenceNumber;
        private decimal _DiscountAmount;
        private decimal _DutyAmount;
        private decimal _FrieghtAmount;
        private decimal _TaxAmount;
        private decimal _TaxRate;
        private LocalTaxIncludedFlag _LocalTaxFlag;
        private string _CardProductCode;
        private bool _IsInstallment = false;
        private int _MultipleClearingSequenceNumber;
        private int _MultipleClearingSequenceCount;
        private long _OriginalTransID;
        private long _SettleTransID;
        
        public TASTransaction()
        {

        }

        public TASTransaction(ILogging log)
        {
            this._Log = log;
        }

        public TransactionCode TransCode
        {
            get
            {
                return this._TransCode;
            }
            set
            {
                this._TransCode = value;
            }
        }

        public ITASMerchant Merchant
        {
            get
            {
                return this._Merchant;
            }
            set
            {
                this._Merchant = value;
            }
        }

        public long TransID
        {
            get
            {
                return this._TransID;
            }
            set
            {
                this._TransID = value;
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
                this._CardNumber = value;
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

        public decimal SettlementAmt
        {
            get
            {
                return this._SettlementAmt;
            }
            set
            {
                this._SettlementAmt = value;
            }
        }

        public decimal AuthorizedAmt
        {
            get
            {
                return this._AuthorizedAmt;
            }
            set
            {
                this._AuthorizedAmt = value;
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
                this._AuthCode = value;
            }
        }

        public char AVSResultCode
        {
            get
            {
                return this._AVSResultCode;
            }
            set
            {
                this._AVSResultCode = value;
            }
        }

        public string ResponseCode
        {
            get
            {
                return this._ResponseCode;
            }
            set
            {
                this._ResponseCode = value;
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
                this._TransactionIdentifier = value;
            }
        }

        public string ValidationCode
        {
            get
            {
                return this._ValidationCode;
            }
            set
            {
                this._ValidationCode = value;
            }
        }

        public char RequestedACI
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

        public char ReturnedACI
        {
            get
            {
                return this._ReturnedACI;
            }
            set
            {
                this._ReturnedACI = value;
            }
        }

        public char AuthorizationSourceCode
        {
            get
            {
                return this._AuthorizationSourceCode;
            }
            set
            {
                this._AuthorizationSourceCode = value;
            }
        }

        public string MerchantData
        {
            get
            {
                return this._MerchantData;
            }
            set
            {
                this._MerchantData = value;
            }
        }

        public char AccountDataSourceCode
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

        public char CardholderIdCode
        {
            get
            {
                return this._CardholderIdCode;
            }
            set
            {
                this._CardholderIdCode = value;
            }
        }

        public IEnumerable<Level3LineItem> Level3LineItems
        {
            get
            {
                return this._L3LineItems;
            }
        }

        public bool IsRecurring
        {
            get
            {
                return this.RecurID > 0;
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

        public bool IsLevel2
        {
            get
            {
                return this._IsLevel2;
            }
            set
            {
                this._IsLevel2 = value;
            }
        }

        public bool IsLevel3
        {
            get
            {
                return this.L2L3Qualified;
            }
        }

        public LocalTaxIncludedFlag LocalTaxFlag
        {
            get
            {
                return _LocalTaxFlag;
            }
            set
            {
                _LocalTaxFlag = value;
        }
        }

        public decimal LocalTaxAmount
        {
            get
            {
                return this._LocalTaxAmount;
            }
            set
            {
                this._LocalTaxAmount = value;
            }
        }

        public string DestinationZipCode
        {
            get
            {
                return this._DestinationZipCode;
            }
            set
            {
                this._DestinationZipCode = value;
            }
        }

        public string ShipFromZipCode
        {
            get
            {
                return this._ShipFromZipCode;
            }
            set
            {
                this._ShipFromZipCode = value;
            }
        }

        public string ReferenceNumber
        {
            get
            {
                return this._ReferenceNumber;
            }
            set
            {
                this._ReferenceNumber = value;
            }
        }

        public string LocalTransDate
        {
            get { return this._LocalTransDate; }
            set { this._LocalTransDate = value; }
        }

        public string LocalTransTime
        {
            get { return this._LocalTransTime; }
            set { this._LocalTransTime = value; }
        }

        public DateTime OrderDate
        {
            get
            {
                DateTime dt;
                DateTime.TryParseExact(this._LocalTransDate + this._LocalTransTime, "MMddyyHHmmss", System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
                return dt;
            }
        }

        public decimal DiscountAmount
        {
            get
            {
                return this._DiscountAmount;
            }
            set
            {
                this._DiscountAmount = value;
            }
        }

        public decimal DutyAmount
        {
            get
            {
                return this._DutyAmount;
            }
            set
            {
                this._DutyAmount = value;
            }
        }

        public decimal FrieghtAmount
        {
            get
            {
                return this._FrieghtAmount;
            }
            set
            {
                this._FrieghtAmount = value;
            }
        }

        public decimal TaxAmount
        {
            get
            {
                return this._TaxAmount;
            }
            set
            {
                this._TaxAmount = value;
            }
        }

        public decimal TaxRate
        {
            get
            {
                return this._TaxRate;
            }
            set
            {
                this._TaxRate = value;
            }
        }

        public string CardProductCode
        {
            get 
            {
                return this._CardProductCode;
            }

            set
            {
                this._CardProductCode = value;
            }
        }

        public int MultipleClearingSequenceNumber
        {
            get
            {
                return this._MultipleClearingSequenceNumber;
            }

            set
            {
                this._MultipleClearingSequenceNumber = value;
            }
        }

        public int MultipleClearingSequenceCount
        {
            get
            {
                return this._MultipleClearingSequenceCount;
            }

            set
            {
                this._MultipleClearingSequenceCount = value;
            }
        }



        public void AddL3LineItem(Level3LineItem lineItem)
        {
            //add line items here and perform any business logic
            if(lineItem != null)
            {
                this._L3LineItems.Add(lineItem);
            }
        }

        public int BatchID { get; set; }

        public bool L2L3Qualified { get; set; }

        public string AlternateTaxID { get; set; }

        public int AlternateTaxAmt { get; set; }

        public TransactionType TransType { get; set; }

        public DateTime ResponseDate { get; set; }

        public string DestinationCountryCode { get; set; }
        
        public decimal FreightAmt { get; set; }

        public decimal DiscountAmt { get; set; }

        public decimal DutyAmt { get; set; }
        
        public long RecurID { get; set; }

        public int EntryMode { get; set; }

        public long OriginalTransID
        {
            get
            {
                return _OriginalTransID;
            }
            set
            {
                _OriginalTransID = value;
            }
        }

        public TransTypeID TransTypeID { get; set; }
        
        public long SettleTransID
        {
            get
            {
                return _SettleTransID;
            }
            set
            {
                _SettleTransID  = value;
            }
        }

    }
}
