using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG39 : OptionalDataGroup
    {
        private string _RequesterName;
        private decimal _TotalTaxAmount;
        private string _TaxTypeCode = "056";

        //38 A/N 4.252 Requester Name
        //12 Num 4.311 Total Tax Amount
        //3 Num 4.294 Tax Type Code

        public ODG39(string requesterName, decimal totalTaxAmount)
        {
            this._ODGType = ODG.ODG_39;
            this._RequesterName = requesterName;
            this._TotalTaxAmount = totalTaxAmount;
        }

        public override string ToString()
        {
            Validate();

            decimal dAmount = this._TotalTaxAmount * 100;

            if (this._RequesterName.Length > 38)
                this._RequesterName = this._RequesterName.Substring(0, 38);
            else
                this._RequesterName = this._RequesterName.PadRight(38, RecordConstants.SPACEC);

            string amount = String.Format("{0:f0}", dAmount).PadLeft(12, RecordConstants.ZEROC);

            return this._RequesterName + amount + this._TaxTypeCode;

        }

        private void Validate()
        {
            //if (!this._RequesterName.IsValid(20, TsysValidator.Validator.AlphaNumericWithSpaceOnly))
            //{
            //    throw new OptionalDataGroupException(string.Format("Invalid Requester Name in ODG 39: '{0}'", this._RequesterName));
            //}

            //string amount = String.Format("{0:f0}", this._TotalTaxAmount).PadLeft(12, RecordConstants.ZEROC).Replace(".","").Replace(",","");

            //if (this._TotalTaxAmount < 0 || !amount.IsValid(13, Validator.NumericOnly))
            //{
            //    throw new OptionalDataGroupException(string.Format("Invalid Total Tax Amount in ODG 39: '{0}'", this._TotalTaxAmount));
            //}

        }
    }
}
