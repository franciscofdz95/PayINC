using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    public class XE02Record : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant "D"
        /// Size 1
        /// </summary>        
        private string _recordID = "XE02";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Sequence Number
        /// From 0 up to 999999
        /// Size 6
        /// </summary>        
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }









        /// <summary>
        /// Filler
        /// Size 39
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        #endregion

    }
}
