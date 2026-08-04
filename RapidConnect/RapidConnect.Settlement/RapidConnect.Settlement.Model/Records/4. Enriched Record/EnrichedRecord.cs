using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    /// <summary>
    /// Enriched Record "E"
    /// </summary>
    public class EnrichedRecord : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant "E"
        /// Size 1
        /// </summary>        
        private string _recordID = "E";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Store ID
        /// Size 4
        /// Left Justify, space filled. Optional
        /// </summary>
        private string _storeID = string.Empty;
        public string StoreID { get { return _storeID; } set { _storeID = value; } }

        /// <summary>
        /// Terminal ID
        /// Size 4
        /// Left Justify, space filled. Optional
        /// </summary>
        private string _terminalID = string.Empty;
        public string TerminalID { get { return _terminalID; } set { _terminalID = value; } }

        /// <summary>
        /// Merchant Category Code
        /// Size 4
        /// MCC in the authorization request message
        /// </summary>
        private string _merchantCategoryCode = string.Empty;
        public string MerchantCategoryCode { get { return _merchantCategoryCode; } set { _merchantCategoryCode = value; } }

        /// <summary>
        /// Cardholder Activated Terminal
        /// Size 1
        /// Enum For Cardholder Activated Terminal
        /// </summary>
        private string _cardholderActivatedTerminal = string.Empty;
        public string CardholderActivatedTerminal { get { return _cardholderActivatedTerminal; } set { _cardholderActivatedTerminal = value; } }

        /// <summary>
        /// Magnetic Stripe Status
        /// Size 2
        /// Enum For Magnetic Stripe Status
        /// </summary>
        private string _magneticStripeStatus = string.Empty;
        public string MagneticStripeStatus { get { return _magneticStripeStatus; } set { _magneticStripeStatus = value; } }

        /// <summary>
        /// Filler
        /// Size 38
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }
        #endregion
    }
}
