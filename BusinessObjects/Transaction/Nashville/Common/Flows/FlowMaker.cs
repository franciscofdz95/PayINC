using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class FlowMaker
    {
        private IDataFiller _filler;
        private static CreditCardTransaction m_inputInfo;

        private FlowMaker(IDataFiller ifiller)
        {
            _filler = ifiller;
        }

        public static FlowMaker GetFlowInstance(CreditCardTransaction m_inputInfoParameter, TransTypeID itransType)
        {
            m_inputInfo = m_inputInfoParameter;

            if (IsRecurringOrIsRebill())
                return new FlowMaker(new RecurringFlow(m_inputInfo, itransType));
            else if (m_inputInfo.IsOnlineRefundAuth)
                return new FlowMaker(new OnlineRefundFlow(m_inputInfo, itransType));
            else if ((IsAmex() || IsMasterCard()) && m_inputInfo.BillingMethod.ToUpper().Equals(Constants.BILLINGMETHOD_INITIAL_RECURRING) && m_inputInfo.Amount > 0)
                return new FlowMaker(new InitialRecurringFlow(m_inputInfo, itransType));
            else
                return new FlowMaker(new DefaultFlow(m_inputInfo, itransType));
        }

        #region Conditions
        static bool IsRecurringOrIsRebill()
        {
            //check to see if this is a recurring or rebill transaction, if it's either a 
            //recurring or rebill then we'll just set the processing code for nashville
            //according the nashville 8583 specs see page Bitmap 3 - Processing Code

            bool isRecurring = m_inputInfo.IsRecurring;
            bool isMITSubsequent = m_inputInfo.IsMITSubsequent;

            if (m_inputInfo.TransTypeID == TransTypeID.CCVoid)
            {
                isRecurring = m_inputInfo.IsOrgRecurring;
                isMITSubsequent = m_inputInfo.IsOrgMITSubsequent;
            }
                
            bool result = ((!string.IsNullOrWhiteSpace(m_inputInfo.SourceApp) && BaseNashvilleServerObject.RecurringSources.Contains(m_inputInfo.SourceApp.Trim().ToUpper()))
                    || isRecurring) && !m_inputInfo.IsPrepaidCard;

            result = result && (isMITSubsequent || (m_inputInfo.Amount > 0 && (IsAmex() || IsMasterCard())));

            return result;            
        }

        static bool IsMasterCard()
        {
            return m_inputInfo.CardType == CardType.CT_305_MasterCard_05_16
                || m_inputInfo.CardType == CardType.CT_315_MasterCard_07_16
                || m_inputInfo.CardType == CardType.CT_305_MasterCard_36_16;
        }

        static bool IsAmex()
        {
            return m_inputInfo.CardType == CardType.CT_307_AMEX_03_15;
        }

        static bool IsRetail()
        {
            return m_inputInfo.Merchant.Classification == "00";
        }

        #endregion

        public string Get_DE_003ProcessingCode()
        {
            return _filler.Fill_DE_003ProcessingCode();
        }

        public string Get_DE_060AdditionalPOSInfo()
        {
            return _filler.Fill_DE_060AdditionalPOSInfo();
        }

        public string Get_DE_025POSConditionCode(string DE_022POSEntryMode)
        {
            return _filler.Fill_DE_025POSConditionCode(DE_022POSEntryMode);
        }

        public string Get_DE_038AuthCode()
        {
            return _filler.Fill_DE_038AuthCode();
        }
    }
}
