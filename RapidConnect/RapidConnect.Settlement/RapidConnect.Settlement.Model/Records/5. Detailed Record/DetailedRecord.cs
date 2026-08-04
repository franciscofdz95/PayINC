using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    public class DetailedRecord : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant "D"
        /// Size 1
        /// </summary>        
        private string _recordID = "D";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Cardholder Account Number
        /// Size 16
        /// Right justify, Leading zeros
        /// </summary>
        private string _cardholderaccountNo = string.Empty;
        public string CardholderAccountNo { get { return _cardholderaccountNo; } set { _cardholderaccountNo = value; } }

        /// <summary>
        /// Transaction Code
        /// Size 1
        /// Static TransactionCode
        /// </summary>
        private string _transactionCode = string.Empty;
        public string TransactionCode { get { return _transactionCode; } set { _transactionCode = value; } }

        /// <summary>
        /// Transaction Amount
        /// Size 8
        /// </summary>
        private string _transactionAmount = string.Empty;
        public string TransactionAmount { get { return _transactionAmount; } set { _transactionAmount = value; } }

        /// <summary>
        /// Transaction Amount
        /// Size 4
        /// MMDD
        /// </summary>
        private string _transactionDate = string.Empty;
        public string TransactionDate { get { return _transactionDate; } set { _transactionDate = value; } }

        /// <summary>
        /// Authorization Code
        /// Size 6
        /// Required for Transaction Codes 5,7 & R
        /// Space filled for all other transactions.
        /// </summary>
        private string _authorizationCode = string.Empty;
        public string AuthorizationCode { get { return _authorizationCode; } set { _authorizationCode = value; } }

        /// <summary>
        /// Authorization Date
        /// Size 4
        /// MMDD
        /// Required for Transaction Codes 5,7 & R
        /// Space filled for all other transactions.
        /// </summary>
        private string _authorizationDate = string.Empty;
        public string AuthorizationDate { get { return _authorizationDate; } set { _authorizationDate = value; } }

        /// <summary>
        /// Card Expiration Date
        /// Size 4
        /// MMYY
        /// </summary>
        private string _cardExpirationDate = string.Empty;
        public string CardExpirationDate { get { return _cardExpirationDate; } set { _cardExpirationDate = value; } }

        /// <summary>
        /// Reference Number
        /// Size 8
        /// Must Be numeric and not all zeros
        /// </summary>
        private string _referenceNo = string.Empty;
        public string ReferenceNo { get { return _referenceNo; } set { _referenceNo = value; } }

        /// <summary>
        /// Sequence Number
        /// From 0 up to 999999
        /// Size 6
        /// </summary>
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// RPS Indicator ( Request Payment Service Indicator
        /// Size 1
        /// For Visa with MCCs 3351-3500, 3501-3999, 4111, 4112, 4121, 4131, 4411, 4457, 5812, 5813, 7011, 7033, 7394, 7512, 7513, 7519, 7996, and 7999         
        /// Default value is spaces
        /// Static RPS_Indicator
        /// </summary>
        private string _rPSIndicator = string.Empty;
        public string RPSIndicator { get { return _rPSIndicator; } set { _rPSIndicator = value; } }

        /// <summary>
        /// Prepaid Card Indicator
        /// Size 1
        /// Static PrepaidCard_Indicator
        /// </summary>
        private string _prepaidCardIndicator = string.Empty;
        public string PrepaidCardIndicator { get { return _prepaidCardIndicator; } set { _prepaidCardIndicator = value; } }

        /// <summary>
        /// Transaction Identifier
        /// Size 15
        /// For Visa CPS transactions and AMX transactions (Tran. Code 5), this field must contain the transaction identifier received in the authorization response.
        /// For all other transactions, this field should be zero-filled.
        /// </summary>
        private string _transactionIdentifier = string.Empty;
        public string TransactionIdentifier { get { return _transactionIdentifier; } set { _transactionIdentifier = value; } }

        /// <summary>
        /// Filler
        /// Size 1
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        /// <summary>
        /// Validation Code
        /// Size 4
        /// For Visa CPS transactions, this field must contain the validation code received in the authorization response.  
        /// For all other transactions, this field should be space filled.
        /// </summary>
        private string _validationCode = string.Empty;
        public string ValidationCode { get { return _validationCode; } set { _validationCode = value; } }
        #endregion

    }
}
