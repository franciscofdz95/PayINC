using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// This class represents each time we tried to bill a recurring transaction. 
    /// It represents both successful and unsuccessful transactions.
    /// </summary>
    public class RecurringLog
    {
        private int recurringLogId = int.MinValue;
        public int RecurringLogId
        {
            get
            {
                return recurringLogId;
            }
            set
            {
                recurringLogId = value;
            }
        }
        
        private int recur_ID = int.MinValue;
        public int Recur_ID
        {
            get
            {
                return recur_ID;
            }
            set
            {
                recur_ID = value;
            }
        }

        private string statusID = string.Empty;
        public string StatusID
        {
            get
            {
                return statusID;
            }
            set
            {
                statusID = value;
            }
        }

        private string responseCode = string.Empty;
        public string ResponseCode
        {
            get
            {
                return responseCode;
            }
            set
            {
                responseCode = value;
            }
        }

        private int originalTransID = int.MinValue;
        public int OriginalTransID
        {
            get
            {
                return originalTransID;
            }
            set
            {
                originalTransID = value;
            }
        }

        private decimal originalAmount = int.MinValue;
        public decimal OriginalAmount
        {
            get
            {
                return originalAmount;
            }
            set
            {
                originalAmount = value;
            }
        }
        
        private int transID = int.MinValue;
        public int TransID
        {
            get
            {
                return transID;
            }
            set
            {
                transID = value;
            }
        }

        private int billRetryId = int.MinValue;
        public int BillRetryId
        {
            get
            {
                return billRetryId;
            }
            set
            {
                billRetryId = value;
            }
        }

        private DateTime transDate = DateTime.MinValue;
        public DateTime TransDate
        {
            get
            {
                return transDate;
            }
            set
            {
                transDate = value;
            }
        }
    }
}
