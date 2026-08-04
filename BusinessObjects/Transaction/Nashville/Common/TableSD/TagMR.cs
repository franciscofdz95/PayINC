using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// MR tag - Visa Message Reason Code
    /// </summary>
    public class TagMR : TableSDBase
    {
        public TagMR(TableSDBase tableSD, CreditCardTransaction m_inputInfo, NashvilleUtil m_Nashvilleutil)
        {
            Length = 9; // 5(header) + 4(data)
            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
            this.m_Nashvilleutil = m_Nashvilleutil;
        }

        public override List<byte> GetData()
        {
            Data = tableSD.GetData();

            //DM-4201 Only send Tag MR if InitialTransactionID is present
            if (string.IsNullOrEmpty(m_inputInfo.InitialTransactionID))
                return Data;

            switch (m_inputInfo.Merchant.Classification)
            {
                case Constants.CLASSIFICATION_ECOMM:
                case Constants.CLASSIFICATION_MOTO:

                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_306_VISA_04_16:
                            if (m_inputInfo.IsMIT || m_inputInfo.IsMITSubsequent)
                            {
                                if (IsPreviousSubsequentTransactionDeclined())
                                {
                                    List<byte> tmpData = new List<byte>();
                                    tmpData.Add(0x4D); // M
                                    tmpData.Add(0x52); // R
                                    tmpData.Add(0x30); // Length
                                    tmpData.Add(0x30); // Length
                                    tmpData.Add(0x34); // Length  

                                    //3901 – Resubmission of Authorization
                                    tmpData.Add(0x33); // 3
                                    tmpData.Add(0x39); // 9
                                    tmpData.Add(0x30); // 0
                                    tmpData.Add(0x31); // 1

                                    isValidTag = true;
                                    tagValue = "3901";
                                    Data.AddRange(tmpData);
                                }
                                else if (m_inputInfo.IsMITSubsequent &&
                                    !string.IsNullOrEmpty(m_inputInfo.ScheduleIndicator) 
                                    && m_inputInfo.ScheduleIndicator.ToUpper() == Constants.SC_SCHEDULEDTRANSINDICATOR_UNSCHEDULED)
                                {
                                    List<byte> tmpData = new List<byte>();
                                    tmpData.Add(0x4D); // M
                                    tmpData.Add(0x52); // R
                                    tmpData.Add(0x30); // Length
                                    tmpData.Add(0x30); // Length
                                    tmpData.Add(0x34); // Length  

                                    //3903 – Reauthorization
                                    tmpData.Add(0x33); // 3
                                    tmpData.Add(0x39); // 9
                                    tmpData.Add(0x30); // 0
                                    tmpData.Add(0x33); // 3

                                    isValidTag = true;
                                    tagValue = "3903";
                                    Data.AddRange(tmpData);
                                }
                            }
                            
                            break;
                    }
                    break;
            }
            return Data;
        }

        private bool IsPreviousSubsequentTransactionDeclined()
        {
            return m_Nashvilleutil.IsPreviousTransactionDeclinedForMR(m_inputInfo.InitialTransactionID, m_inputInfo.MerchantID);
        }

        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag MR " + tagValue;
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
