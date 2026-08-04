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
    public class MerchantRecord : IBaseRecord
    {
        /// <summary>
        /// Record ID Constant M
        /// Size 1
        /// </summary>
        private string _recordID = "M";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Assigned by FDMS. Right justified leading zeros
        /// Size 12
        /// </summary>
        private string _merchantAccount = string.Empty;
        public string MerchantAccount { get { return _merchantAccount; } set { _merchantAccount = value; } }

        /// <summary>
        /// Constant "RR"
        /// Size 2
        /// </summary>                
        private string _referenceID = "RR";
        public string ReferenceID { get { return _referenceID; } set { _referenceID = value; } }


        /// <summary>
        /// Assigned by FDMS. Merchant ID/Security Code
        /// Size 4
        /// </summary>
        private string _merchantID = string.Empty;
        public string MerchantID { get { return _merchantID; } set { _merchantID = value; } }

        /// <summary>
        /// SubmissionType '7' (Channel-encrypted commerce transaction) - Visa
        /// Size 1
        /// </summary>
        private string _submissionType = string.Empty;
        public string SubmissionType { get { return _submissionType; } set { _submissionType = value; } }

        /// <summary>
        /// YYDDD (Julian) Format
        /// Size 5
        /// </summary>
        private string _juliansubmissionCreateDate = string.Empty;
        public string JulianSubmissionCreateDate { get { return _juliansubmissionCreateDate; } set { _juliansubmissionCreateDate = value; } }

        /// <summary>
        /// Unique per file submitted with the same Security Code & same Submission Create Date.
        /// Start with 0 Then incrementing by one for each additional file up to "9"
        /// if more than 9 Files the value must be incremented using uppercase English From "A" to "Z" up to 36
        /// Size 1
        /// </summary>
        private string _submissionSequenceNo = string.Empty;
        public string SubmissionSequenceNo { get { return _submissionSequenceNo; } set { _submissionSequenceNo = value; } }

        /// <summary>
        /// Assigned by FDMS.
        /// Size 4
        /// </summary>
        private string _securityCode = string.Empty;
        public string SecurityCode { get { return _securityCode; } set { _securityCode = value; } }

        /// <summary>
        /// MMDDYY (Gregorian) Format
        /// Size 6
        /// </summary>      
        private string _gregoriansubmissionCreateDate = string.Empty;
        public string GregorianSubmissionCreateDate { get { return _gregoriansubmissionCreateDate; } set { _gregoriansubmissionCreateDate = value; } }

        /// <summary>
        /// Physical record number and must be incremented by one up to 999999 records.
        /// Size 6
        /// </summary>
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Space if Merchant Account Number is provided
        /// "1" if External Merchant Account Number is provided
        /// Size 1
        /// </summary>
        private string _extensionInd = string.Empty;
        public string ExtensionInd { get { return _extensionInd; } set { _extensionInd = value; } }

        /// <summary>
        /// Assigned by FDMS. Space filled if not an FSP merchant.
        /// Size 1
        /// </summary>
        private string _platformID = string.Empty;
        public string PlatformID { get { return _platformID; } set { _platformID = value; } }

        /// <summary>
        /// Space filled.
        /// Size 1
        /// </summary>
        private string _filler1 = string.Empty;
        public string Filler1 { get { return _filler1; } set { _filler1 = value; } }

        /// <summary>
        /// Assigned by FDMS. Space filled if not an FSP merchant.
        /// Size 3
        /// </summary>
        private string _clearingCode = string.Empty;
        public string ClearingCode { get { return _clearingCode; } set { _clearingCode = value; } }

        /// <summary>
        /// External Merchant Account Number, left justified, trailing spaces.  Space fill if using Field #2. Space filled if not an FSP merchant.
        /// Size 16
        /// </summary>
        private string _extMerchantNo = string.Empty;
        public string ExtMerchantNo { get { return _extMerchantNo; } set { _extMerchantNo = value; } }

        /// <summary>
        /// Space filled.
        /// Size 4
        /// </summary>
        private string _filler2 = string.Empty;
        public string Filler2 { get { return _filler2; } set { _filler2 = value; } }

        /// <summary>
        /// BIN under which the merchant process. Required if using field number 15. Space filled if not an FSP merchant.
        /// Size 6
        /// </summary>
        private string _merchantBIN = string.Empty;
        public string MerchantBIN { get { return _merchantBIN; } set { _merchantBIN = value; } }

        /// <summary>
        /// ICA under which the merchant processes. Required if using field number 15. Space filled if not an FSP merchant.
        /// Size 6
        /// </summary>
        private string _merchantICA = string.Empty;
        public string MerchantICA { get { return _merchantICA; } set { _merchantICA = value; } }
    }
}
