using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// FI tag - Master Card CIT / MIT Indicator
    /// </summary>
    public class TagFI : TableSDBase
    {
        public TagFI(TableSDBase tableSD, CreditCardTransaction m_inputInfo, NashvilleUtil m_Nashvilleutil)
        {
            Length = 9; // 5(header) + 4(data)
            this.tableSD = tableSD;
            this.m_inputInfo = m_inputInfo;
            this.m_Nashvilleutil = m_Nashvilleutil;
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

            switch (m_inputInfo.Merchant.Classification)
            {
                case Constants.CLASSIFICATION_ECOMM:
                case Constants.CLASSIFICATION_MOTO:

                    switch (m_inputInfo.CardType)
                    {
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_315_MasterCard_07_16:

                            List<byte> tmpData = new List<byte>();
                            tmpData.Add(0x46); // F
                            tmpData.Add(0x49); // I
                            tmpData.Add(0x30); // Length
                            tmpData.Add(0x30); // Length
                            tmpData.Add(0x34); // Length  

                            if (m_inputInfo.IsCIT || m_inputInfo.IsCITSubsequent)
                            {
                                //DM-4101
                                if (m_inputInfo.BillingMethod == Constants.BILLINGMETHOD_INITIAL_RECURRING)
                                {
                                    if (m_inputInfo.SubscriptionAmtFixed)
                                    {
                                        /*
                                         * DM-4101
                                         * Send & save C103 when credential-on-file transaction is;
                                         * Initiated_By = customer initiated (CIT), 
                                         * and BillingMethod: initial_recurring 
                                         * AND 'SubscriptionAmtFixed' = '1'
                                         */
                                        tmpData.Add(0x43); // C
                                        tmpData.Add(0x31); // 1
                                        tmpData.Add(0x30); // 0
                                        tmpData.Add(0x33); // 3

                                        m_inputInfo.MCTxnInitiatedIndicator = "C103";
                                    }
                                    else
                                    {                                        
                                        /*
                                         * DM-4070
                                         * Send & save C102 when credential-on-file transaction is:
                                         * Initiated_By = customer initiated (CIT), 
                                         * and BillingMethod: initial_recurring, 
                                         * regardless if transaction is scheduled/unscheduled, stored/used
                                         */
                                        tmpData.Add(0x43); // C
                                        tmpData.Add(0x31); // 1
                                        tmpData.Add(0x30); // 0
                                        tmpData.Add(0x32); // 2

                                        m_inputInfo.MCTxnInitiatedIndicator = "C102";
                                    }                                   
                                }
                                else
                                {
                                    /*
                                     * DM-4070
                                     * Send & save C101 when credential-on-file transaction is:
                                     * Initiated_By = customer initiated (CIT), 
                                     * and BillingMethod: empty or straightsale, 
                                     * regardless if transaction is scheduled/unscheduled, stored/use
                                     */
                                    tmpData.Add(0x43); // C
                                    tmpData.Add(0x31); // 1
                                    tmpData.Add(0x30); // 0
                                    tmpData.Add(0x31); // 1

                                    m_inputInfo.MCTxnInitiatedIndicator = "C101";                                
                                }

                                isValidTag = true;
                            }
                            else if ((m_inputInfo.IsMIT || m_inputInfo.IsMITSubsequent)) 
                            {
                                if (IsPreviousSubsequentTransactionDeclined())
                                {
                                    tmpData.Add(0x4D); // M
                                    tmpData.Add(0x32); // 2
                                    tmpData.Add(0x30); // 0
                                    tmpData.Add(0x38); // 8

                                    m_inputInfo.MCTxnInitiatedIndicator = "M208";                                    
                                }
                                else if ((m_inputInfo.BillingMethod == Constants.BILLINGMETHOD_FIRST_RECURRING || m_inputInfo.BillingMethod == Constants.BILLINGMETHOD_RECURRING)
                                && m_inputInfo.IsRecurring) //TODO: Check this
                                {
                                    if (m_inputInfo.SubscriptionAmtFixed)
                                    {
                                        /*
                                         * DM-4101
                                         * Send & save M103 when credential-on-file transaction is:
                                         * Initiated_By = merchant initiated (MIT), 
                                         * and BillingMethod: firstrecurring; recurring, 
                                         * 'SubscriptionAmtFixed' = '1' 
                                         * AND IsRecurring = '1'
                                         */
                                        tmpData.Add(0x4D); // M
                                        tmpData.Add(0x31); // 1
                                        tmpData.Add(0x30); // 0
                                        tmpData.Add(0x33); // 3

                                        m_inputInfo.MCTxnInitiatedIndicator = "M103";
                                    }
                                    else
                                    {
                                        /*
                                         * DM-4070
                                         * Send & save M102 when credential-on-file transaction is:
                                         * Initiated_By = merchant initiated (MIT), 
                                         * and BillingMethod: firstrecurring; recurring, 
                                         * AND IsRecurring = '1'
                                         */
                                        tmpData.Add(0x4D); // M
                                        tmpData.Add(0x31); // 1
                                        tmpData.Add(0x30); // 0
                                        tmpData.Add(0x32); // 2

                                        m_inputInfo.MCTxnInitiatedIndicator = "M102";
                                    }                                   
                                }
                                else
                                {
                                    /*
                                     * DM-4070
                                     * Send & save M101 when credential-on-file transaction is:
                                     * Initiated_By = merchant initiated (MIT), 
                                     * and BillingMethod: empty or straightsale 
                                     * AND IsRecurring = '0'
                                     */
                                    tmpData.Add(0x4D); // M
                                    tmpData.Add(0x31); // 1
                                    tmpData.Add(0x30); // 0
                                    tmpData.Add(0x31); // 1

                                    m_inputInfo.MCTxnInitiatedIndicator = "M101";
                                }
                                isValidTag = true;
                            }

                            if (isValidTag)
                            {
                                Data.AddRange(tmpData);
                            }

                            break;
                    }
                    break;
            }
            return Data;
        }

        private bool IsPreviousSubsequentTransactionDeclined()
        {
            return m_Nashvilleutil.IsPreviousSubsequentTransactionDeclined(m_inputInfo.InitialTransactionID, m_inputInfo.MerchantID);
        }

        public override string GetDescription()
        {
            if (isValidTag)
                return tableSD.GetDescription() + ", Tag FI " + m_inputInfo.MCTxnInitiatedIndicator;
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
