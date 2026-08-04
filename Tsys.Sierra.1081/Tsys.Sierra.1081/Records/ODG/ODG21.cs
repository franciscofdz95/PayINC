using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG21 : OptionalDataGroup
    {
        private decimal _SalesTax;
        private string _ChargeDescriptor;
        private string _SupplierReferenceNumber;
        private string _CardholderReferenceNumber;
        private string _ShippedToZIPCode;
        
        //9 A/N 4.287 Supplier Reference
        //Number
        //17 A/N 4.59 Cardholder Reference
        //Number
        //6 A/N 4.277 Shipped To ZIP Code
        //6 N 4.262 Sales Tax
        //40 A/N 4.65 Charge Descriptor 1

        public ODG21(string supplierReference, string cardholderReference, string shippedToZipcode, decimal salesTax, string chargeDescriptor)
        {
            this._ODGType = ODG.ODG_21;
            this._ChargeDescriptor = chargeDescriptor;
            this._SalesTax = salesTax;
            this._SupplierReferenceNumber = supplierReference;
            this._CardholderReferenceNumber = cardholderReference;
            this._ShippedToZIPCode = shippedToZipcode;
        }

        public override string ToString()
        {
            decimal dAmount = this._SalesTax * 100;

            if (this._SupplierReferenceNumber.Length > 9)
                this._SupplierReferenceNumber = this._SupplierReferenceNumber.Substring(0, 9);                
            else
                this._SupplierReferenceNumber = this._SupplierReferenceNumber.PadRight(9, RecordConstants.SPACEC);

            if (this._CardholderReferenceNumber.Length > 17)
                this._CardholderReferenceNumber = this._CardholderReferenceNumber.Substring(0, 17);
            else
                this._CardholderReferenceNumber = this._CardholderReferenceNumber.PadRight(17, RecordConstants.SPACEC);

            if (this._ShippedToZIPCode.Length > 6)
                this._ShippedToZIPCode = this._ShippedToZIPCode.Substring(0, 6);
            else
                this._ShippedToZIPCode = this._ShippedToZIPCode.PadRight(6, RecordConstants.SPACEC);

            if (this._ChargeDescriptor.Length > 40)
                this._ChargeDescriptor = this._ChargeDescriptor.Substring(0, 40);
            else
                this._ChargeDescriptor = this._ChargeDescriptor.PadRight(40, RecordConstants.SPACEC);

            string amount = String.Format("{0:f0}", dAmount).PadLeft(6, RecordConstants.ZEROC);

            return this._SupplierReferenceNumber + this._CardholderReferenceNumber + this._ShippedToZIPCode + amount + this._ChargeDescriptor;

        }
    }
}

