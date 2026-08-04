using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class TagAR : TableSDBase
    {
        public TagAR(TableSDBase tableSD, CreditCardTransaction m_inputInfo)
        {
            Length = 9;

            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
        }

        public override List<byte> GetData()
        {
            Data = tableSD.GetData();

            //ISO Spec - Exlcude for 400 types
            switch (m_inputInfo.TransTypeID)
            {
                case TransTypeID.CCCreditReversal:
                case TransTypeID.CCVoid:
                    return Data;
            }

            Data.Add(0x41); // A
            Data.Add(0x52); // R
            Data.Add(0x30); // Length 0
            Data.Add(0x30); // Length 0
            Data.Add(0x34); // Length 4 
            Data.Add(0x30); // 0  
            Data.Add(0x30); // 0  
            Data.Add(0x30); // 0  
            Data.Add(0x30); // 0  

            tagValue = "0000";
            isValidTag = true;

            return Data;
        }

        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag AR " + tagValue;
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
