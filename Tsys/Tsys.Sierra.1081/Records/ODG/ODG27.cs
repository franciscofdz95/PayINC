using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    /// <summary>
    /// ODG MasterCard Enhanced Data (Non-T&E and Fleet Non-fuel)
    /// </summary>
    public class ODG27 : OptionalDataGroup
    {
        private decimal _FreightAmt = 0;
        private decimal _DutyAmt = 0;
        private string _DestinationZipCode = string.Empty;
        private string _ShipFromZipCode = string.Empty;
        private string _DestinationCountryCode = string.Empty;
        private decimal _AlternateTaxAmt = 0;
        private bool _AlternateTaxIndicator = false;
        private int _LineItemCount = 0;

        public ODG27()
        {
            this._ODGType = ODG.ODG_27;
        }

        //12 NUM 4.130 Freight Amount
        //12 NUM 4.107 Duty Amount
        //10 A/N 4.98 Destination Postal / Zip Code
        //10 A/N 4.271 Ship From Postal / Zip Code
        //3 A/N 4.97 Destination Country Code
        //1 A/N 4.25 Alternate Tax Amount Indicator
        //9 NUM 4.24 Alternate Tax Amount
        //3 NUM 4.167 Line Item Count

        #region Properties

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

        public decimal AlternateTaxAmt
        {
            get
            {
                return this._AlternateTaxAmt;
            }
            set
            {
                this._AlternateTaxAmt = value;
            }
        }

        public bool AlternateTaxIndicator
        {
            get
            {
                return this._AlternateTaxIndicator;
            }
            set
            {
                this._AlternateTaxIndicator = value;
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

            sb.Append(String.Format("{0:f0}", this._FreightAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(String.Format("{0:f0}", this._DutyAmt * 100).PadLeft(12, RecordConstants.ZEROC));

            sb.Append(this._DestinationZipCode.PadRight(10, RecordConstants.SPACEC));

            sb.Append(this._ShipFromZipCode.PadRight(10, RecordConstants.SPACEC));

            sb.Append(this._DestinationCountryCode.PadRight(3, RecordConstants.SPACEC));

            if (this._AlternateTaxIndicator)
                sb.Append("Y");
            else
                sb.Append("N");

            sb.Append(String.Format("{0:f0}", this._AlternateTaxAmt * 100).PadLeft(9, RecordConstants.ZEROC));

            sb.Append(this._LineItemCount.ToString().PadLeft(3, RecordConstants.ZEROC));

            if(sb.Length != 60)
                throw new OptionalDataGroupException("Invalid ODG 27: ODG 27 must be 60 characters");

            return sb.ToString();
        }

        private void Validate()
        {
            string amt = String.Format("{0:f0}", this._FreightAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (this._FreightAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Freight Amount in ODG 27: Amount [{0}] cannot be negative", this._FreightAmt));
            }

            if (amt.Length > 0 && !amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Freight Amount in ODG 27: [{0}]", this._FreightAmt));
            }

            amt = String.Format("{0:f0}", this._DutyAmt * 100).PadLeft(12, RecordConstants.ZEROC);

            if (this._DutyAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Duty Amount in ODG 27: Amount [{0}] cannot be negative", this._DutyAmt));
            }

            if (amt.Length > 0 && !amt.IsValid(12, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Duty Amount in ODG 27: [{0}]", this._DutyAmt));
            }

            if (!this._DestinationZipCode.IsValid(10, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Destination Zip Code in ODG 27: '{0}'", this._DestinationZipCode));
            }

            if (!this._ShipFromZipCode.IsValid(10, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Ship From Zip Code in ODG 27: '{0}'", this._ShipFromZipCode));
            }

            if (!this._DestinationCountryCode.IsValid(3, Validator.AlphaNumericWithSpaceOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Destination Country Code in ODG 27: '{0}'", this._DestinationCountryCode));
            }

            amt = String.Format("{0:f0}", this._AlternateTaxAmt * 100).PadLeft(9, RecordConstants.ZEROC);

            if (this._AlternateTaxAmt < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Alternative Tax Amount in ODG 27: Amount [{0}] cannot be negative", this._AlternateTaxAmt));
            }

            if (!amt.IsValid(9, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Alternative Tax Amount in ODG 27: [{0}]", this._AlternateTaxAmt));
            }

            amt = this._LineItemCount.ToString().PadLeft(3, RecordConstants.ZEROC);

            if (this._LineItemCount < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Line Item Count in ODG 27: Count [{0}] cannot be negative", this._LineItemCount));
            }

            if (amt.Length > 0 && !amt.IsValid(3, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Line Item Count in ODG 27: [{0}]", this._LineItemCount));
            }
        }
    }
}
