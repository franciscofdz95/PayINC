using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    /// <summary>
    /// ODG 26 is Visa Card Enhanced Data (Non-T&E and Fleet Non-fuel)
    /// </summary>
    public class ODG26 : OptionalDataGroup
    {
        private string _MerchantVATRegNo = string.Empty;
        private string _CustomerVATRegNo = string.Empty;
        private string _SummaryCommodityCode = string.Empty;
        private decimal _DiscountAmt = 0;
        private decimal _FreightAmt = 0;
        private decimal _DutyAmt = 0;
        private string _DestinationZipCode = string.Empty;
        private string _ShipFromZipCode = string.Empty;
        private string _DestinationCountryCode = string.Empty;
        private string _ReferenceNumber = string.Empty;
        private string _OrderDate = string.Empty; //YYMMDD
        private decimal _TaxAmt = 0;
        private decimal _TaxRate = 0;
        private int _LineItemCount = 0;

        public ODG26()
        {
            this._ODGType = ODG.ODG_26;
        }

        #region Properties

        public string MerchantVATRegNo
        {
            get
            {
                return this._MerchantVATRegNo;
            }
            set
            {
                this._MerchantVATRegNo = value.PadRight(20, RecordConstants.SPACEC);
            }
        }

        public string CustomerVATRegNo
        {
            get
            {
                return this._CustomerVATRegNo;
            }
            set
            {
                this._CustomerVATRegNo = value.PadRight(13, RecordConstants.SPACEC);
            }
        }

        public string SummaryCommodityCode
        {
            get
            {
                return this._SummaryCommodityCode;
            }
            set
            {
                this._SummaryCommodityCode = value.PadRight(4, RecordConstants.SPACEC);
            }
        }

        public decimal DiscountAmt
        {
            get
            {
                return this._DiscountAmt;
            }
            set
            {
                this._DiscountAmt = value;
            }
        }

        public decimal FreightAmt
        {
            get
            {
                return this._FreightAmt;
            }
            set
            {
                this._FreightAmt = value;
            }
        }

        public decimal DutyAmt
        {
            get
            {
                return this._DutyAmt;
            }
            set
            {
                this._DutyAmt = value;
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
                this._DestinationZipCode = value.PadRight(10, RecordConstants.SPACEC);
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
                this._ShipFromZipCode = value.PadRight(10, RecordConstants.SPACEC);
            }
        }

        public string DestinationCountryCode
        {
            get
            {
                return this._DestinationCountryCode;
            }
            set
            {
                this._DestinationCountryCode = value.PadRight(3, RecordConstants.SPACEC);
            }
        }

        public string ReferenceNumber
        {
            get
            {
                return TsysValidator.Truncate(this._ReferenceNumber,15); 
            }
            set
            {
                this._ReferenceNumber = value.PadRight(15, RecordConstants.SPACEC);
            }
        }

        public string OrderDate
        {
            get
            {
                return this._OrderDate;
            }
            set
            {
                this._OrderDate = value;
            }
        }

        public decimal TaxAmt
        {
            get
            {
                return this._TaxAmt;
            }
            set
            {
                this._TaxAmt = value;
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

        public int LineItemCount
        {
            get
            {
                return this._LineItemCount;
            }
            set
            {
                this._LineItemCount = value;
            }
        }

        #endregion

        public override string ToString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._MerchantVATRegNo.PadRight(20, RecordConstants.SPACEC));

            sb.Append(this._CustomerVATRegNo.PadRight(13, RecordConstants.SPACEC));

            sb.Append(this._SummaryCommodityCode.PadRight(4, RecordConstants.SPACEC));

            sb.Append(String.Format("{0:f0}", this._DiscountAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(String.Format("{0:f0}", this._FreightAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(String.Format("{0:f0}", this._DutyAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(this._DestinationZipCode.PadRight(10, RecordConstants.SPACEC));

            sb.Append(this._ShipFromZipCode.PadRight(10, RecordConstants.SPACEC));

            sb.Append(this._DestinationCountryCode.PadRight(3, RecordConstants.SPACEC));

            sb.Append(this._ReferenceNumber.PadRight(15, RecordConstants.SPACEC));

            sb.Append(this._OrderDate.PadRight(6, RecordConstants.SPACEC));

            sb.Append(String.Format("{0:f0}", this._TaxAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(String.Format("{0:f0}", this._TaxRate * 100).PadLeft(4, RecordConstants.ZEROC));

            sb.Append(this._LineItemCount.ToString().PadLeft(3, RecordConstants.ZEROC));

            if(sb.Length != 136)
                throw new OptionalDataGroupException("Invalid ODG 26: ODG 26 must be 136 characters");

            return sb.ToString();
        }

        private void Validate()
        {
            if (!this._MerchantVATRegNo.IsValid(20, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Merchant VAT Registration Number in ODG 26: '{0}'", this._MerchantVATRegNo));
            }

            if (!this._CustomerVATRegNo.IsValid(13, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Customer VAT Registration Number in ODG 26: '{0}'", this._CustomerVATRegNo));
            }

            if (!this._SummaryCommodityCode.IsValid(4, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Summary Commodity Code in ODG 26: '{0}'", this._SummaryCommodityCode));
            }

            string amt = String.Format("{0:f0}", this._DiscountAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (this._DiscountAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Discount Amount in ODG 26: Amount [{0}] cannot be negative", this._DiscountAmt));
            }

            if (!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Discount Amount in ODG 26: [{0}]", this._DiscountAmt));
            }

            amt = String.Format("{0:f0}", this._FreightAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (this._FreightAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Freight Amount in ODG 26: Amount [{0}] cannot be negative", this._FreightAmt));
            }

            if (!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Freight Amount in ODG 26: [{0}]", this._FreightAmt));
            }

            amt = String.Format("{0:f0}", this._DutyAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (this._DutyAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Duty Amount in ODG 26: Amount [{0}] cannot be negative", this._DutyAmt));
            }

            if (!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Duty Amount in ODG 26: [{0}]", this._DutyAmt));
            }

            if (!this._DestinationZipCode.IsValid(10, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Destination Zip Code in ODG 26: '{0}'", this._DestinationZipCode));
            }

            if (!this._ShipFromZipCode.IsValid(10, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Ship From Zip Code in ODG 26: '{0}'", this._ShipFromZipCode));
            }

            if (!this._DestinationCountryCode.IsValid(3, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Destination Country Code in ODG 26: '{0}'", this._DestinationCountryCode));
            }

            if (!this._ReferenceNumber.IsValid(15, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Reference Number in ODG 26: '{0}'", this._ReferenceNumber));
            }

            if ( !string.IsNullOrWhiteSpace(this._OrderDate) && !this._OrderDate.IsValid(6, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Order Date in ODG 26: '{0}'", this._OrderDate));
            }

            amt = String.Format("{0:f0}", this._TaxAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (this._TaxAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Tax Amount in ODG 26: Amount [{0}] cannot be negative", this._TaxAmt));
            }

            if (!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Tax Amount in ODG 26: [{0}]", this._TaxAmt));
            }

            amt = String.Format("{0:f0}", this._TaxRate * 100).PadLeft(4, RecordConstants.ZEROC);

            if (this._TaxRate < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Tax Rate in ODG 26: Rate [{0}] cannot be negative", this._TaxRate));
            }

            if (!amt.IsValid(4, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Tax Rate in ODG 26: [{0}]", this._TaxRate));
            }

            amt = this._LineItemCount.ToString().PadLeft(3, RecordConstants.ZEROC);

            if (this._LineItemCount < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Line Item Count in ODG 26: Count [{0}] cannot be negative", this._LineItemCount));
            }

            if (!amt.IsValid(3, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Line Item Count in ODG 26: [{0}]", this._LineItemCount));
            }
        }
    }
}
