using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// BillRetry is a part of a List of Configurations that a Merchant has set up.
    /// A Merchant has a List of BillRetries.
    /// </summary>
    public class BillRetry
    {
        /// <summary>
        /// Identifies the configuration
        /// </summary>
        private int billRetryID = int.MinValue;
        public int BillRetryID
        {
            get
            {
                return billRetryID;
            }
            set
            {
                billRetryID = value;
            }
        }

        /// <summary>
        /// DayInterval specifies when, after the previous try, we try to bill again.
        /// </summary>
        private int dayInterval = int.MinValue;
        public int DayInterval
        {
            get
            {
                return dayInterval;
            }
            set
            {
                dayInterval = value;
            }
        }

        /// <summary>
        /// SequenceId determines the order of BillRetry configurations.
        /// BillRetry (Sequence 1) might say, try again after 7 days (DayInterval:7), then BillRetry (Sequence 2) might say, try again after 14 days.
        /// </summary>
        private int sequenceID = int.MinValue;
        public int SequenceID
        {
            get
            {
                return sequenceID;
            }
            set
            {
                sequenceID = value;
            }
        }

        /// <summary>
        /// Records when the merchant created the configuration
        /// </summary>
        private DateTime dateCreated = DateTime.MinValue;
        public DateTime DateCreated
        {
            get
            {
                return dateCreated;
            }
            set
            {
                dateCreated = value;
            }
        }
    }
}
