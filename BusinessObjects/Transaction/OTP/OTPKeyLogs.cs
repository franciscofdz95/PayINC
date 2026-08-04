using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class OTPKeyLogs
    {
        int _LogID;
        int _OTPKeyID;
        long _TransID;
        DateTime _DateCreated;
        string _CreatedBy;

        public int LogID
        {
            set { _LogID = value; }
            get { return _LogID; }
        }

        public int OTPKeyID
        {
            set { _OTPKeyID = value; }
            get { return _OTPKeyID; }
        }

        public long TransID
        {
            set { _TransID = value; }
            get { return _TransID; }
        }

        public DateTime DateCreated
        {
            set { _DateCreated = value; }
            get { return _DateCreated; }
        }


        public string CreatedBy
        {
            set { _CreatedBy = value; }
            get { return _CreatedBy; }
        }

    }
}
