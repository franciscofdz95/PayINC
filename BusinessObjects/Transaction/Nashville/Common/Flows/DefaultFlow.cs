using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// This class contains default field values of any flow    
    /// </summary>
    public class DefaultFlow : IDataFiller
    {
        protected string defaultStringValue = string.Empty;
        protected CreditCardTransaction m_inputInfo;
        protected NashvilleUtil m_Nashvilleutil = new NashvilleUtil();
        protected TransTypeID itransType;
        protected FieldValues fieldValues;

        public DefaultFlow(CreditCardTransaction m_inputInfo, TransTypeID itransType)
        {
            this.m_inputInfo = m_inputInfo;
            this.itransType = itransType;
            this.fieldValues = new FieldValues(FieldValues.Flows.Default);
        }

        virtual public byte[] Fill_BuildTable14CreditCardCreditReversal()
        {
            throw new NotImplementedException();
        }

        virtual public byte[] Fill_BuildTable60()
        {
            throw new NotImplementedException();
        }

        virtual public string Fill_DE_003ProcessingCode()
        {
            return fieldValues.DE0003;  //"000000"
        }

        virtual public string Fill_DE_025POSConditionCode(string DE_022POSEntryMode)
        {
            return m_Nashvilleutil.GetField025POSConditionCode(m_inputInfo.Merchant.Classification, m_inputInfo.CardType, DE_022POSEntryMode, this.m_inputInfo.SourceApp, this.m_inputInfo.IsRecurring, this.m_inputInfo.IsPrepaidCard, this.m_inputInfo.Amount, this.m_inputInfo);
        }

        virtual public string Fill_DE_038AuthCode()
        {
            return defaultStringValue;
        }

        virtual public string Fill_DE_048AdditionalPrivateData()
        {
            throw new NotImplementedException();
        }

        virtual public string Fill_DE_060AdditionalPOSInfo()
        {
            if (m_inputInfo.Merchant.Classification == Constants.CLASSIFICATION_RETAIL)  // applicable to retail only!!!            
                return fieldValues.DE0060(FieldValues.Classification.Retail);
            else
                return fieldValues.DE0060(FieldValues.Classification.Default);
        }

        virtual public byte[] Fill_TableSDForVPR()
        {
            throw new NotImplementedException();
        }
    }
}
