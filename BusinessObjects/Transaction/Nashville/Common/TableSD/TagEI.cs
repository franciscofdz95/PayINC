using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// EI tag - Business Application Identifier
    /// </summary>
    public class TagEI : TableSDBase
    {
        public TagEI(TableSDBase tableSD, CreditCardTransaction m_inputInfo)
        {
            Length = 7;
            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
        }

        public override List<byte> GetData()
        {
            Data = tableSD.GetData();

            if (m_inputInfo.IsCIT || m_inputInfo.IsUnscheduledSubsequent || m_inputInfo.IsCITSubsequent || m_inputInfo.IsMIT)
            {
                return Data;
            }
            
            if (m_inputInfo.IsMITSubsequent)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:
                        //Tag EI - Business Application Identifier
                        // 22 - Consumer Bill Payment?
                        Data.Add(0x45); // E
                        Data.Add(0x49); // I
                        Data.Add(0x30); // Length
                        Data.Add(0x30); // Length
                        Data.Add(0x32); // Length  
                        Data.Add(0x32); // MIT Subsequent Visa 2
                        Data.Add(0x32); // MIT Subsequent Visa 2

                        tagValue = "22";
                        isValidTag = true;
                        break;
                }
                return Data;
            }

            return Data;
        }

        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag EI " + tagValue;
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
