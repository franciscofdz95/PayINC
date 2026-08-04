using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class TagOR : TableSDBase
    {
        public TagOR(TableSDBase tableSD, CreditCardTransaction m_inputInfo)
        {
            Length = 6;

            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
        }

        public override List<byte> GetData()
        {
            Data = tableSD.GetData();

            if (m_inputInfo.IsOnlineRefundAuth)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:        //VISA
                    case CardType.CT_302_Discover_06_16:    //Discover
                    case CardType.CT_310_Diners_03_14:
                    case CardType.CT_309_JCB_03_16:
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:
                        Data.Add(0x4F); // O
                        Data.Add(0x52); // R
                        Data.Add(0x30); // Length
                        Data.Add(0x30); // Length
                        Data.Add(0x31); // Length  
                        Data.Add(0x31); // OR 1

                        tagValue = "1";
                        isValidTag = true;
                        break;
                }
            }

            return Data;
        }

        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag OR " + tagValue;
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
