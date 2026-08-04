using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    /// <summary>
    /// Supplemental Visa Detail Record
    /// Transaction-level information required for Visa CPS qualification
    /// </summary>
    public class XD01Record : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant 'XD01'
        /// Size 4
        /// </summary>        
        private string _recordID = "XD01";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// From 0 up to 999999
        /// Size 6
        /// </summary>        
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Initial Auth. Amount
        /// Size 12
        /// Required for Visa CPS Transactions (tran code 5)
        /// From Initial Auth. Response Message
        /// </summary>        
        private string _initialAuthAmount = string.Empty;
        public string InitialAuthAmount { get { return _initialAuthAmount; } set { _initialAuthAmount = value; } }

        /// <summary>
        /// Auth. Currency Code
        /// Size 3
        /// Transaction Currency code from authorization request
        /// US currency = 840
        /// </summary>        
        private string _authCurrencyCode = string.Empty;
        public string AuthCurrencyCode { get { return _authCurrencyCode; } set { _authCurrencyCode = value; } }

        /// <summary>
        /// Auth. Response Code
        /// Size 2
        /// Response Code from Auth. response message.        
        /// </summary>        
        private string _authResponseCode = string.Empty;
        public string AuthResponseCode { get { return _authResponseCode; } set { _authResponseCode = value; } }

        /// <summary>
        /// Cash Back Amount
        /// Size 7
        /// For Cash Back Amount Transaction. if not zero fill        
        /// </summary>        
        private string _cashBackAmount = string.Empty;
        public string CashBackAmount { get { return _cashBackAmount; } set { _cashBackAmount = value; } }

        /// <summary>
        /// ACI  Auth. Characteristic Indicator
        /// Size 1
        /// Static AuthCharacteristic_Indicator_ACI
        /// </summary>        
        private string _authCharacteristicIndicator = string.Empty;
        public string AuthCharateristicIndicator { get { return _authCharacteristicIndicator; } set { _authCharacteristicIndicator = value; } }

        /// <summary>
        /// AVS Response
        /// Size 1
        /// </summary>        
        private string _AVSResponse = string.Empty;
        public string AVSResponse { get { return _AVSResponse; } set { _AVSResponse = value; } }

        /// <summary>
        /// Acknowledgment Transaction ID
        /// Size 15
        /// Initialize to zeros
        /// </summary>        
        private string _acknowledgmentTransactionID = string.Empty;
        public string AcknowledgmentTransactionID { get { return _acknowledgmentTransactionID; } set { _acknowledgmentTransactionID = value; } }

        /// <summary>
        /// Acknowledgment Validation Code
        /// Size 4
        /// Initialize to spaces
        /// </summary>        
        private string _acknowledgmentValidationCode = string.Empty;
        public string AcknowledgmentValidationCode { get { return _acknowledgmentValidationCode; } set { _acknowledgmentValidationCode = value; } }

        /// <summary>
        /// CVV2 Result Code
        /// Size 1
        /// Static CVV2ResultCode
        /// </summary>        
        private string _CVV2ResultCode = string.Empty;
        public string CVV2ResultCode { get { return _CVV2ResultCode; } set { _CVV2ResultCode = value; } }


        /// <summary>
        /// Filler
        /// Size 24        
        /// </summary>        
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }
        #endregion
    }
}
