using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{


    public class CBCaseStatus
    {

        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private string _CBCaseStatusName;

        public string CBCaseStatusName
        {
            get { return _CBCaseStatusName; }
            set { _CBCaseStatusName = value; }
        }

        private string _CBQueueStatusName;

        public string CBQueueStatusName
        {
            get { return _CBQueueStatusName; }
            set { _CBQueueStatusName = value; }
        }

        private DateTime _CreatedDate;

        public DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }

        private string _CBCaseStatusNameNice;

        public string CBCaseStatusNameNice
        {
            get { return _CBCaseStatusNameNice; }
            set { _CBCaseStatusNameNice = value; }
        }

        public CBCaseStatus()
        {
            this.initialize();
        }

        protected void initialize()
        {
            this.ID = CBCase.UNINITIALIZED_INT;
            this.UID = "";
            this.CBCaseStatusName = "";
            this.CBQueueStatusName = "";
            this.CreatedDate = DateTime.MinValue;
            this.CBCaseStatusNameNice = "";
        }

    }
}
