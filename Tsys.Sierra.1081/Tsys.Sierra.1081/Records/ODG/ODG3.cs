using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG3 : OptionalDataGroup
    {
        private decimal _TotalAuthorizedAmount;
        private PurchaseIdentifierFormat _PurchaseIdentifierFormatCode = PurchaseIdentifierFormat.Reserved1;
        private string _PurchaseIdentifier;

        public ODG3 (decimal totalAuthorizedAmount, PurchaseIdentifierFormat purchaseIdentifierFormatCode, string purchaseIdentifier)
        {
            this._ODGType = ODG.ODG_3;
            this._TotalAuthorizedAmount = totalAuthorizedAmount;
            this._PurchaseIdentifierFormatCode = purchaseIdentifierFormatCode;
            this._PurchaseIdentifier = purchaseIdentifier;
        }

        public override string ToString()
        {
            Validate();

            decimal dAmount = this._TotalAuthorizedAmount * 100;
            string amount = String.Format("{0:f0}", dAmount).PadLeft(12, RecordConstants.ZEROC);

            if (this._PurchaseIdentifier.Length > 25)
                this._PurchaseIdentifier = this._PurchaseIdentifier.Substring(0, 25);
            else
                this._PurchaseIdentifier = this._PurchaseIdentifier.PadRight(25, RecordConstants.SPACEC);

            return amount + Convert.ToString((char)this._PurchaseIdentifierFormatCode.GetHashCode()) + this._PurchaseIdentifier;
        }

        private void Validate()
        {
            if (this._TotalAuthorizedAmount < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Total Authorized Amount in ODG 3: Amount [{0}] cannot be negative", this._TotalAuthorizedAmount));
            }

            string amt = String.Format("{0:f0}", this._TotalAuthorizedAmount * 100).PadLeft(12, RecordConstants.ZEROC);

            if (!amt.IsValid(12, true, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Total Authorized Amount in ODG 3: [{0}]", this._TotalAuthorizedAmount));
            }

            if (!this._PurchaseIdentifier.IsValid(25, Validator.AlphaNumericWithSpaceOnly) || this._PurchaseIdentifier.Substring(0, 1) == RecordConstants.SPACE)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Purchase Identifier in ODG 3: [{0}]", this._PurchaseIdentifier));
            }

        }


    }
}
