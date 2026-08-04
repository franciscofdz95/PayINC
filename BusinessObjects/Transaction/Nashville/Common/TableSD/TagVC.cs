using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// VC tag - Credential On File Indicator
    /// </summary>
    public class TagVC : TableSDBase
    {   
        public TagVC(TableSDBase tableSD, CreditCardTransaction m_inputInfo)
        {
            Length = 6;
            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
        }

        public override List<byte> GetData()
        {
            Data = tableSD.GetData();

            //DM-4165 Mastercard - Dont Send Tag VC, If Tag FI is Sent
            if (tableSD.GetDescription().Contains("Tag FI"))
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:
                        return Data;                        
                }
            }

            if (m_inputInfo.IsCIT)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:
                        BuildTagVC(0x46);    // CIT Visa F                       
                        break;
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:
                        //Per ISO documentation:
                        //Tag VC is not required for MasterCard initial transactions, when storing the credentials for the first time
                        //BuildTagVC(0x33);  // CIT MC 3: 
                        break;
                    case CardType.CT_307_AMEX_03_15:
                        BuildTagVC(0x34);  // CIT Amex 4
                        NashvilleLogger.LogEvent("Table SD for CIT AMEX: " + Encoding.ASCII.GetString(Data.ToArray()));
                        break;
                }
                return Data;
            }

            if (m_inputInfo.IsUnscheduledSubsequent)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:
                        BuildTagVC(0x31);    //Unscheduled Subsequent 1                     
                        break;
                }
                return Data;
            }

            if (m_inputInfo.IsCITSubsequent)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:                       
                        BuildTagVC(0x32);    // CIT Subsequent Visa 2
                        break;
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:
                        BuildTagVC(0x33);    // CIT Subsequent MC 3
                        break;
                    case CardType.CT_307_AMEX_03_15:
                        BuildTagVC(0x34);  // CIT Subsequent Amex 4
                        NashvilleLogger.LogEvent("Table SD for CIT Subsequent AMEX: " + Encoding.ASCII.GetString(Data.ToArray()));
                        break;
                }
                return Data;
            }

            if (m_inputInfo.IsMIT)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:
                        BuildTagVC(0x46);  // MIT F
                        break;
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:
                        //Per ISO documentation:
                        //Tag VC is not required for MasterCard initial transactions, when storing the credentials for the first time
                        //BuildTagVC(0x33);  // MIT MC 3: 
                        break;
                    case CardType.CT_307_AMEX_03_15:
                        BuildTagVC(0x34);  // MIT Subsequent Amex 4
                        NashvilleLogger.LogEvent("Table SD for MIT AMEX: " + Encoding.ASCII.GetString(Data.ToArray()));
                        break;
                }
                return Data;
            }

            if (m_inputInfo.IsMITSubsequent)
            {
                switch (m_inputInfo.CardType)
                {
                    case CardType.CT_306_VISA_04_16:
                        BuildTagVC(0x31);  // MIT Subsequent Visa 1                       
                        break;
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_36_16:
                    case CardType.CT_315_MasterCard_07_16:
                        BuildTagVC(0x33);  // MIT Subsequent MC 3
                        break;
                    case CardType.CT_307_AMEX_03_15:
                        BuildTagVC(0x34);  // MIT Subsequent Amex 4
                        NashvilleLogger.LogEvent("Table SD for MIT Subsequent AMEX: " + Encoding.ASCII.GetString(Data.ToArray()));
                        break;
                }
                return Data;
            }

            return Data;
        }

        private void BuildTagVC(byte vcCode)
        {         
            Data.Add(0x56); // V
            Data.Add(0x43); // C
            Data.Add(0x30); // Length
            Data.Add(0x30); // Length
            Data.Add(0x31); // Length  
            Data.Add(vcCode);

            tagValue = Encoding.ASCII.GetString(Data.ToArray(), Data.Count - 1, 1);
            isValidTag = true;
        }

        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag VC " + tagValue;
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
