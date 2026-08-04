using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Paysafe.RapidConnect.Utility;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class DescriptorRecord : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant 'N'
        /// Size 1
        /// </summary>        
        private string _recordID = "N";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Merchant DBA Name
        /// Size 19
        /// </summary>
        private string _merchantName = string.Empty;
        public string MerchantName { get { return _merchantName; } set { _merchantName = value; } }

        /// <summary>
        /// Merchant Adress City
        /// Size 13
        /// </summary>
        private string _merchantCity = string.Empty;
        public string MerchantCity { get { return _merchantCity; } set { _merchantCity = value; } }

        /// <summary>
        /// State/Province/Country
        /// U.S Merchant State two-letter state code
        /// Canadian Merchant two-letter province code with an asterisk in third position
        /// Other Foreign Merchant must contain three-letter Country Code
        /// Size 3
        /// </summary>
        private string _stateProvinceCountry = string.Empty;
        public string StateProvinceCountry { get { return _stateProvinceCountry; } set { _stateProvinceCountry = value; } }

        /// <summary>
        /// From 0 up to 999999
        /// Size 3
        /// </summary>        
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Space Filled
        /// Size 38
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        #endregion
    }
}
