using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    /// <summary>
    /// Special Condition Record "S"
    /// </summary>
    public class SpecialConditionRecord : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant "S"
        /// Size 1
        /// </summary>        
        private string _recordID = "S";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Quasi Cash Indicator
        /// Size 1
        /// Enum Quasi_Cash_Indicator
        /// </summary>
        private string _quasiCashIndicator = string.Empty;
        public string QuasiCash_Indicator { get { return _quasiCashIndicator; } set { _quasiCashIndicator = value; } }


        /// <summary>
        /// Special Condition Indicator
        /// Size 1
        /// Enum SpecialCondition_Indicator
        /// </summary>
        private string _specialConditionIndicator = string.Empty;
        public string SpecialCondition_Indicator { get { return _specialConditionIndicator; } set { _specialConditionIndicator = value; } }

        /// <summary>
        /// Filler
        /// Size 39
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        /// <summary>
        /// Sequence Number
        /// From 0 up to 999999
        /// Size 6
        /// </summary>        
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Transaction Time
        /// Size 6
        /// Format HHMMSS
        /// </summary>        
        private string _transactionTime = string.Empty;
        public string TransactionTime { get { return _transactionTime; } set { _transactionTime = value; } }

        /// <summary>
        /// Invoice Number
        /// Size 12        
        /// </summary>        
        private string _invoiceNo = string.Empty;
        public string InvoiceNo { get { return _invoiceNo; } set { _invoiceNo = value; } }

        /// <summary>
        /// Filler
        /// Size 1
        /// Space Filled
        /// </summary>
        private string _filler2 = string.Empty;
        public string Filler2 { get { return _filler2; } set { _filler2 = value; } }

        /// <summary>
        /// Merchant Transaction Indicator
        /// Size 1
        /// Enum MerchantTransaction_Indicator
        /// </summary>
        private string _merchantTransactionIndicator = string.Empty;
        public string MerchantTransaction_Indicator { get { return _merchantTransactionIndicator; } set { _merchantTransactionIndicator = value; } }

        /// <summary>
        /// Filler
        /// Size 1
        /// Space Filled
        /// </summary>
        private string _filler3 = string.Empty;
        public string Filler3 { get { return _filler3; } set { _filler3 = value; } }

        /// <summary>
        /// MasterCard Transaction Indicator
        /// Size 1
        /// Enum MasterCardTransaction_Indicator
        /// </summary>
        private string _masterCardTransactionIndicator = string.Empty;
        public string MasterCardTransaction_Indicator { get { return _masterCardTransactionIndicator; } set { _masterCardTransactionIndicator = value; } }

        /// <summary>
        /// Filler
        /// Size 1
        /// Space Filled
        /// </summary>
        private string _filler4 = string.Empty;
        public string Filler4 { get { return _filler4; } set { _filler4 = value; } }

        /// <summary>
        /// Automated Furl Dispenser (AFD) Completion Advice
        /// Size 1
        /// Enum Automated_Furl_Dispenser_AFD
        /// </summary>
        private string _automatedFurlDispenser = string.Empty;
        public string AutomatedFurlDispenser_AFD { get { return _automatedFurlDispenser; } set { _automatedFurlDispenser = value; } }

        /// <summary>
        /// Pump Identifier
        /// Size 4
        /// Identifies the pump used in the transaction
        /// </summary>
        private string _pumpIdentifier = string.Empty;
        public string PumpIdentifier { get { return _pumpIdentifier; } set { _pumpIdentifier = value; } }

        /// <summary>
        /// Filler
        /// Size 3
        /// Space Filled
        /// </summary>
        private string _filler5 = string.Empty;
        public string Filler5 { get { return _filler5; } set { _filler5 = value; } }

        #endregion
    }
}
