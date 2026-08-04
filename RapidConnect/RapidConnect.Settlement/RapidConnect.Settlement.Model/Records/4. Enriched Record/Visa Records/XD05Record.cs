using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    /// <summary>
    /// Market Specific Data Record 
    /// 
    /// </summary>
    public class XD05Record : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant 'XD05'
        /// Size 4
        /// </summary>        
        private string _recordID = "XD05";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Sequence Number
        /// Size 6
        /// </summary>
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Purchase ID Format
        /// Size 1
        /// Static PurchaseIDFormat
        /// </summary>
        private string _purchaseIDFormat = string.Empty;
        public string PurchaseIDFormat { get { return _purchaseIDFormat; } set { _purchaseIDFormat = value; } }

        /// <summary>
        /// No Show Indicator
        /// Size 1
        /// Static NoShow_Indicator
        /// </summary>
        private string _noShowIndicator = string.Empty;
        public string NoShowIndicator { get { return _noShowIndicator; } set { _noShowIndicator = value; } }

        /// <summary>
        /// Extra Charges Indicator
        /// Size 6
        /// Static ExtraCharges_Indicator
        /// </summary>
        private string _extraChargesIndicator = string.Empty;
        public string ExtraChargesIndicator { get { return _extraChargesIndicator; } set { _extraChargesIndicator = value; } }

        /// <summary>
        /// Market Specific Date
        /// Size 6
        /// YYMMDD Format
        /// For Visa Car Rental Use Return Date
        /// For Visa Lodging Use Check-In Date
        /// For Visa MasterCard Purchase Card Use Order Date
        /// Required for purchasing Card Level 2
        /// All Other Transactions zero filled
        /// </summary>
        private string _marketSpecificDate = string.Empty;
        public string MarketSpecificDate { get { return _marketSpecificDate; } set { _marketSpecificDate = value; } }

        /// <summary>
        /// Market Specific Auth Indicator
        /// Size 1
        /// Static MarketSpecificAuth_Indicator
        /// </summary>
        private string _marketSpecificAuthIndicator = string.Empty;
        public string MarketSpecificAuthIndicator { get { return _marketSpecificAuthIndicator; } set { _marketSpecificAuthIndicator = value; } }

        /// <summary>
        /// Visa Card Level Indicator
        /// Size 2
        /// The value to supply in this field is the value that is returned to the merchant in the authorization response message
        /// Space filled for Visa Referral sales, Visa Offline sales, STAR transactions/all returns and all Non-Visa
        /// </summary>
        private string _visaCardLevelIndicator = string.Empty;
        public string VisaCardLevelIndicator { get { return _visaCardLevelIndicator; } set { _visaCardLevelIndicator = value; } }

        /// <summary>
        /// Service Code
        /// Size 3
        /// Service code extracted from the track data in Field 35. 
        /// For all card types, Service code is mandatory for all merchants who directly settle through First Data. 
        /// This field is mandatory for all non-keyed transactions and critical for chargeback resolution related to chip liability shift
        /// </summary>
        private string _serviceCode = string.Empty;
        public string ServiceCode { get { return _serviceCode; } set { _serviceCode = value; } }

        /// <summary>
        /// Visa POS Condition Code
        /// Size 2
        /// Identify transaction condition at the point of sale or point of service.
        /// Space filled for STAR.
        /// Static VisaPOSCondition_Code
        /// </summary>
        private string _visaPOSConditionCode = string.Empty;
        public string VisaPOSConditionCode { get { return _visaPOSConditionCode; } set { _visaPOSConditionCode = value; } }

        /// <summary>
        /// Chip Condition Code
        /// Size 1
        /// This represents information about magnetic stripe read transactions of EMV-compliant chip cards at EMV-compliant terminals.
        /// Visa only.
        /// Space filled for Mastercard and STAR transactions. 
        /// Static ChipCondition_Code
        /// </summary>
        private string _chipConditionCode = string.Empty;
        public string ChipConditionCode { get { return _chipConditionCode; } set { _chipConditionCode = value; } }

        /// <summary>
        /// Spend Qualified Indicator
        /// Size 1
        /// Static SpendQualified_Indicator
        /// </summary>
        private string _spendQualifiedIndicator = string.Empty;
        public string SpendQualifiedIndicator { get { return _spendQualifiedIndicator; } set { _spendQualifiedIndicator = value; } }

        /// <summary>
        /// Wallet ID
        /// Size 3
        /// Wallet Identifier for MasterPass (MasterCard only).
        /// Space filled for STAR transactions.
        /// </summary>
        private string _walletID = string.Empty;
        public string WalletID { get { return _walletID; } set { _walletID = value; } }

        /// <summary>
        /// Filler
        /// Size 31
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }
        #endregion
    }
}
