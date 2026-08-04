using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum BillRetryActionTypes
    {
        DeactivateRecurring = 1,
        Undefined = 0
    }

    public class BillRetryAction
    {
        private int billRetryActionID = int.MinValue;
        public int BillRetryActionID
        {
            get
            {
                return billRetryActionID;
            }
            set
            {
                billRetryActionID = value;
            }
        }

        private BillRetryActionTypes key = BillRetryActionTypes.Undefined;
        public BillRetryActionTypes Key
        {
            get
            {
                return key;
            }
            set
            {
                key = value;
            }
        }

        private string description = string.Empty;
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
            }
        }
    }
}
