using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class OnlineRefundFlow : DefaultFlow
    {
        public OnlineRefundFlow(CreditCardTransaction m_inputInfo, TransTypeID itransType) : base(m_inputInfo, itransType)
        {
            this.fieldValues = new FieldValues(FieldValues.Flows.OnlineRefund);
        }

        override public string Fill_DE_003ProcessingCode()
        {
            return fieldValues.DE0003;  //"200000"
        }

        override public string Fill_DE_025POSConditionCode(string DE_022POSEntryMode)
        {
            return this.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, itransType, this.m_inputInfo.IsOnlineRefundAuth);
        }

        override public string Fill_DE_038AuthCode()
        {
            if (itransType.Equals(TransTypeID.CCCreditReversal))
                return m_inputInfo.AuthCode;
            else
                return defaultStringValue;
        }

        public string GetField025POSConditionCode(string classification, CardType cardType, string entryMode, string sourceApp, bool isRecurring, bool isPrepaidCard, TransTypeID transTypeID, bool isOnlineRefundAuth)
        {
            switch (classification)
            {
                case Constants.CLASSIFICATION_RETAIL:             // RETAIL

                    switch (cardType)
                    {
                        case CardType.CT_306_VISA_04_16:

                            if (entryMode == "0902")  // Swiped: Normal Presentment (i.e., customer is present with card)
                                return "00";
                            else
                                return "71";          // Card Present — Magnetic Stripe Cannot be Read   

                        case CardType.CT_310_Diners_03_14:
                        case CardType.CT_302_Discover_06_16:
                        case CardType.CT_309_JCB_03_16:
                        case CardType.CT_305_MasterCard_05_16:
                        case CardType.CT_315_MasterCard_07_16:
                        case CardType.CT_305_MasterCard_36_16:
                        case CardType.CT_307_AMEX_03_15:
                            return "00";
                    }

                    break;
                case Constants.CLASSIFICATION_MOTO:  // MOTO

                    if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                    {
                        return "04";
                    }

                    return "08";  // moto                    

                case Constants.CLASSIFICATION_ECOMM:     // ECOMMERCE

                    if (((!string.IsNullOrWhiteSpace(sourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(sourceApp.Trim().ToUpper()))
                                || isRecurring) && !isPrepaidCard)
                    {
                        return "04";
                    }

                    return "59";  // ecommerce                      
            }

            return string.Empty;
        }

    }
}
