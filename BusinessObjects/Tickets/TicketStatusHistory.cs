using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TicketStatusHistory
    {

        private int _TicketID;

        public int TicketID
        {
            get { return _TicketID; }
            set { _TicketID = value; }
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
                
        private string _User;

        public string User
        {
            get { return _User; }
            set { _User = value; }
        }
                
        private string _UserName;

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }


        public TicketStatusHistory()
        {

        }
    }
}
