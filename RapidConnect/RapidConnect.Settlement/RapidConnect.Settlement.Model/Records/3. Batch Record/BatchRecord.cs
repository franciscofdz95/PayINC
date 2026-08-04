using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    public class BatchRecord : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant 'B'
        /// Size 1
        /// </summary>        
        private string _recordID = "B";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Batch Number
        /// Size 12
        /// Right Justify, zero fill. MUst be unique
        /// </summary>
        private string _batchNumber = string.Empty;
        public string BatchNumber { get { return _batchNumber; } set { _batchNumber = value; } }

        /// <summary>
        /// Batch Terminal ID
        /// Size 5
        /// Store/Register Number
        /// </summary>
        private string _batchTerminalID = string.Empty;
        public string BatchTerminalID { get { return _batchTerminalID; } set { _batchTerminalID = value; } }

        /// <summary>
        /// Batch Creation Date
        /// Size 5
        /// YYDDD (Julian) Format
        /// </summary>
        private string _batchCreationDate = string.Empty;
        public string BatchCreationDate { get { return _batchCreationDate; } set { _batchCreationDate = value; } }

        /// <summary>
        /// Filler
        /// Size 13
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        /// <summary>
        /// From 0 up to 999999
        /// Size 6
        /// </summary>        
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Filler2
        /// Size 38
        /// Space Filled
        /// </summary>
        private string _filler2 = string.Empty;
        public string Filler2 { get { return _filler2; } set { _filler2 = value; } }
        #endregion
    }
}
