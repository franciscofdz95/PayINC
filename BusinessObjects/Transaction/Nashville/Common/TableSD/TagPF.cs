using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class TagPF : TableSDBase
    {
        public TagPF(TableSDBase tableSD, CreditCardTransaction m_inputInfo)
        {
            Length = 6; 
            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
        }

        public override List<byte> GetData()
        {
            Data = tableSD.GetData();

            //DM-3919 Table SD Tag PF not applicable for type 400
            switch (m_inputInfo.TransTypeID)
            {                
                case TransTypeID.CCCreditReversal:                
                case TransTypeID.CCVoid:
                    return Data;
            }            

            switch (m_inputInfo.CardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                case CardType.CT_315_MasterCard_07_16:                
                    Data.Add(0x50); // P
                    Data.Add(0x46); // F
                    Data.Add(0x30); // Length 0
                    Data.Add(0x30); // Length 0
                    Data.Add(0x31); // Length 1

                    if (m_inputInfo.Amount == 0)
                    {
                        Data.Add(0x30); // 0
                        tagValue = "0";
                    }
                    else
                    {
                        Data.Add(0x31); // 1
                        tagValue = "1";
                    }

                    isValidTag = true;

                    break;
            }

            return Data;
        }
      
        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag PF " + tagValue;
            else
                return tableSD.GetDescription();
        }

        public override int GetLength()
        {
            if (isValidTag)
                return tableSD.GetLength() + Length;
            else
                return tableSD.GetLength();
        }
    }
}
