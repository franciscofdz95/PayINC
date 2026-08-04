using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ETFStatusHistory
    {
        private string _ETFUID;

        public string ETFUID
        {
            get { return _ETFUID; }
            set { _ETFUID = value; }
        }

        private string _ETFID;

        public string ETFID
        {
            get { return _ETFID; }
            set { _ETFID = value; }
        }

        private string _StatusUID;

        public string StatusUID
        {
            get { return _StatusUID; }
            set { _StatusUID = value; }
        }

        private string _UserCreated;

        public string UserCreated
        {
            get { return _UserCreated; }
            set { _UserCreated = value; }
        }

        private DateTime _StatusChangedDate;

        public DateTime StatusChangedDate
        {
            get { return _StatusChangedDate; }
            set { _StatusChangedDate = value; }
        }

        private string _UserUID;

        public string UserUID
        {
            get { return _UserUID; }
            set { _UserUID = value; }
        }

        private string _Status;

        public string Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        public ETFStatusHistory()
        {

        }
    }
}
