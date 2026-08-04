using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    public class TRecord : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant 'T'
        /// Size 1
        /// </summary>        
        private string _recordID = "T";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Total Sales Deposit Amount
        /// Size 12
        /// Total transaction amount of detail records with transaction code '5'. For Signature Debit (STAR) transactions, transaction code will be ‘K’.
        /// </summary>
        private string _totalSalesDepositAmount = string.Empty;
        public string TotalSalesDepositAmount { get { return _totalSalesDepositAmount; } set { _totalSalesDepositAmount = value; } }

        /// <summary>
        /// Total Credit Amount
        /// Size 12
        /// Total transaction amount of detail records with transaction code '6'. For Signature Debit (STAR) transactions, transaction code will be ‘L’.
        /// </summary>
        private string _totalCreditAmount = string.Empty;
        public string TotalCreditAmount { get { return _totalCreditAmount; } set { _totalCreditAmount = value; } }

        /// <summary>
        /// Total Cash Advance Deposit Amount
        /// Size 12
        /// Total transaction amount of detail records with transaction code “7”
        /// </summary>
        private string _totalCashAdvanceDepositAmount = string.Empty;
        public string TotalCashAdvanceDepositAmount { get { return _totalCashAdvanceDepositAmount; } set { _totalCashAdvanceDepositAmount = value; } }

        /// <summary>
        /// Total Sales Deposit Auth/ Request Amount
        /// Size 12
        /// Total transaction amount of detail records with transaction code “8”
        /// </summary>
        private string _totalSalesDepositRequestAmount = string.Empty;
        public string TotalSalesDeposit_RequestAmount { get { return _totalSalesDepositRequestAmount; } set { _totalSalesDepositRequestAmount = value; } }

        /// <summary>
        /// Total Cash Advance Deposit Auth/ Request Amount
        /// Size 12
        /// Total transaction amount of detail records with transaction code “9”
        /// </summary>
        private string _totalCashAdvanceDepositRequestAmount = string.Empty;
        public string TotalCashAdvanceDeposit_RequestAmount { get { return _totalCashAdvanceDepositRequestAmount; } set { _totalCashAdvanceDepositRequestAmount = value; } }

        /// <summary>
        /// Sequence Number
        /// From 0 up to 999999
        /// Size 6
        /// </summary>        
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }

        /// <summary>
        /// Filler
        /// Size 13
        /// Space Filled
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        #endregion
    }
}
