using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Records;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    
    /// <summary>
    /// ODG 25 is Commercial Card / Level II (Non-T&E and Fleet Non-fuel)
    /// </summary>
    public class ODG25 : OptionalDataGroup
    {
        private decimal _TotalAuthAmt = 0;
        private PurchaseIdentifierFormat _PurchaseIdFormatCode = PurchaseIdentifierFormat.Reserved1;
        private string _PurchaseIdentifier = string.Empty;
        private LocalTaxIncludedFlag _TaxFlag = LocalTaxIncludedFlag.SalesTaxNotProvided;
        private decimal _LocalTaxAmt = 0;
        private bool _NationalTaxIncluded = false;
        private decimal _NationalTaxAmt = 0;
        private string _PurchaseOrderNo = string.Empty;// Cardholder reference ID

        //12 NUM 4.306 Total Authorized Amount
        //1 A/N 4.236 Purchase Identifier Format Code
        //25 A/N 4.235 Purchase Identifier
        //1 NUM 4.174 Local Tax Included Flag
        //12 NUM 4.173 Local Tax
        //1 NUM 4.209 National Tax Included Flag
        //12 NUM 4.208 National Tax Amount
        //17 A/N 4.237 Purchase Order No. / Cust.


        public ODG25()
        {
            this._ODGType = ODG.ODG_25;
        }

        public decimal TotalAuthAmt
        {
            get
            {
                return this._TotalAuthAmt;
            }
            set
            {
                this._TotalAuthAmt = value;
            }
        }

        public PurchaseIdentifierFormat PurchaseIdFormatCode
        {
            get
            {
                return this._PurchaseIdFormatCode;
            }
            set
            {
                this._PurchaseIdFormatCode = value;
            }
        }

        public string PurchaseIdentifier
        {
            get
            {
                return this._PurchaseIdentifier;
            }
            set
            {
                this._PurchaseIdentifier = value.PadRight(25, RecordConstants.SPACEC); 
            }
        }

        public LocalTaxIncludedFlag TaxFlag
        {
            get
            {
                return this._TaxFlag;
            }
            set
            {
                this._TaxFlag = value;
            }
        }

        public decimal LocalTaxAmt
        {
            get
            {
                return this._LocalTaxAmt;
            }
            set
            {
                this._LocalTaxAmt = value;
            }
        }

        public bool NationalTaxIncluded
        {
            get
            {
                return this._NationalTaxIncluded;
            }
            set
            {
                this._NationalTaxIncluded = value;
            }
        }

        public decimal NationalTaxAmt
        {
            get
            {
                return this._NationalTaxAmt;
            }
            set
            {
                this._NationalTaxAmt = value;
            }
        }

        public string PurchaseOrderNo
        {
            get
            {
                return this._PurchaseOrderNo;
            }
            set
            {
                this._PurchaseOrderNo = value.PadRight(17, RecordConstants.SPACEC);
            }
        }

        public override string ToString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(String.Format("{0:f0}", this._TotalAuthAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append((char)this._PurchaseIdFormatCode.GetHashCode());

            sb.Append(this._PurchaseIdentifier.PadRight(25, RecordConstants.SPACEC));

            sb.Append(this._TaxFlag.GetHashCode());

            sb.Append(String.Format("{0:f0}", this._LocalTaxAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(this._NationalTaxIncluded.GetHashCode());

            sb.Append(String.Format("{0:f0}", this._NationalTaxAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(this._PurchaseOrderNo.PadRight(17, RecordConstants.SPACEC));

            if (sb.Length != 81)
                throw new OptionalDataGroupException("Invalid ODG 25: ODG 25 must be 81 characters");

            return sb.ToString();
        }

        private void Validate()
        {
            if(this._TotalAuthAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Total Authorized Amount in ODG 25: Amount [{0}] cannot be negative", this._TotalAuthAmt));
            }

            string amt = String.Format("{0:f0}", this._TotalAuthAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if(!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Total Authorized Amount in ODG 25: [{0}]", this._TotalAuthAmt));
            }

            if (!this._PurchaseIdentifier.IsValid(25, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Purchase Identifier in ODG 25: '{0}'", this._PurchaseIdentifier));
            }

            if (this._LocalTaxAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Local Tax Amount in ODG 25: Amount [{0}] cannot be negative", this._LocalTaxAmt));
            }

            amt = String.Format("{0:f0}", this._LocalTaxAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Local Tax Amount in ODG 25: [{0}]", this._LocalTaxAmt));
            }

            if(this._NationalTaxAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid National Tax Amount in ODG 25: Amount [{0}] cannot be negative", this._NationalTaxAmt));
            }

            amt = String.Format("{0:f0}", this._NationalTaxAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (!amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid National Tax Amount in ODG 25: [{0}]", this._NationalTaxAmt));
            }

            if (this._PurchaseOrderNo.Length > 0 && !this._PurchaseOrderNo.IsValid(17, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Purchase Order Number in ODG 25: '{0}'", this._PurchaseOrderNo));
            }
        }
    }
}
