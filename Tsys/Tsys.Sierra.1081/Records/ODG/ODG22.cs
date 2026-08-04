using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG22 : OptionalDataGroup
    {
        private decimal _OptionalAmount;
        private string  _OptionalAmountIdentifier = "0";
        private string _PurchaseOrderNoCustomerRefID;

        public ODG22(string optionalamountidentifier, decimal optionalamount, string purchaseordernocustomerrefID)
        {
            this._ODGType = ODG.ODG_22;
            this._OptionalAmountIdentifier = optionalamountidentifier;
            this._OptionalAmount = optionalamount;
            this._PurchaseOrderNoCustomerRefID = purchaseordernocustomerrefID;
        }

        public override string ToString()
        {
            decimal dAmount = this._OptionalAmount * 100;

            if (this._PurchaseOrderNoCustomerRefID.Length > 17)
                this._PurchaseOrderNoCustomerRefID = this._PurchaseOrderNoCustomerRefID.Substring(0, 17);
            else
                this._PurchaseOrderNoCustomerRefID = this._PurchaseOrderNoCustomerRefID.PadRight(17, RecordConstants.SPACEC);

            if (this._OptionalAmountIdentifier.Length > 1)
                this._OptionalAmountIdentifier = this._OptionalAmountIdentifier.Substring(0, 1);

            if (this._OptionalAmountIdentifier == "0")
                dAmount = 0m;

            string amount = String.Format("{0:f0}", dAmount).PadLeft(12, RecordConstants.ZEROC);

            return amount + this._OptionalAmountIdentifier + this._PurchaseOrderNoCustomerRefID;

        }
    }
}

