using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records.ODG
{
    public class ODG12 : OptionalDataGroup
    {
        private int _MultipleClearingSequenceNumber;
        private int _MultipleClearingSequenceCount;
        private string _EciIndicator;

        public ODG12(int multipleClearingSequenceNumber, int multipleClearingSequenceCount, string eciIndicator)
        {
            this._ODGType = ODG.ODG_12;

            this._MultipleClearingSequenceNumber = multipleClearingSequenceNumber;
            this._MultipleClearingSequenceCount = multipleClearingSequenceCount;
            this._EciIndicator = eciIndicator;
        }

        public override string ToString()
        {
            Validate();


            return this._MultipleClearingSequenceNumber.ToString().PadLeft(2, RecordConstants.ZEROC) + this._MultipleClearingSequenceCount.ToString().PadLeft(2, RecordConstants.ZEROC) + this._EciIndicator;
        }

        private void Validate()
        {
            if (this._MultipleClearingSequenceNumber < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Multiple Clearing Sequence Number in ODG 12: Sequence number [{0}] cannot be negative", this._MultipleClearingSequenceNumber),5);
            }

            string Num = String.Format("{0:0}", this._MultipleClearingSequenceNumber).PadLeft(2, RecordConstants.ZEROC);

            if (this._MultipleClearingSequenceNumber > 0 && !Num.IsValid(2, true, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Multiple Clearing Sequence Number in ODG 12: [{0}]", this._MultipleClearingSequenceNumber));
            }

            if (this._MultipleClearingSequenceCount < 0)
            {
                throw new OptionalDataGroupException(string.Format("Invalid Multiple Clearing Sequence Count in ODG 12: Sequence count [{0}] cannot be negative", this._MultipleClearingSequenceCount));
            }

            string cnt = String.Format("{0:0}", this._MultipleClearingSequenceCount).PadLeft(2, RecordConstants.ZEROC);

            if (this._MultipleClearingSequenceCount > 0 && !cnt.IsValid(2,true, Validator.NumericOnly))
            {
                throw new OptionalDataGroupException(string.Format("Invalid Multiple Clearing Sequence count in ODG 12: [{0}]", this._MultipleClearingSequenceCount));
            }
        }

    }
}
