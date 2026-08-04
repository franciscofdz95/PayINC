using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    /// <summary>
    /// ODG 2 is used for Gratuity
    /// </summary>
    public class ODG2 : OptionalDataGroup
    {
        private decimal _GratuityAmount = 0;

        public ODG2(decimal gratuityAmount)
        {
            this._ODGType = ODG.ODG_2;
            this._GratuityAmount = gratuityAmount;
        }

        public override string ToString()
        {
            Validate();

            decimal dAmount = this._GratuityAmount * 100;

            return String.Format("{0:f0}", dAmount).PadLeft(12, RecordConstants.ZEROC);
        }

        private void Validate()
        {
            if (this._GratuityAmount < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Gratutiy Amount in ODG 2: Amount [{0}] cannot be negative", this._GratuityAmount));
            }

            string amt = String.Format("{0:f0}", this._GratuityAmount * 100).PadLeft(12, RecordConstants.ZEROC);

            //if (!amt.IsValid(12, true, TsysValidator.Validator.NumericOnly))
            //{
            //    throw new OptionalDataGroupException(string.Format("Invalid Gratutiy Amount in ODG 2: [{0}]", this._GratuityAmount));
            //}

        }

    }
}
