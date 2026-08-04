using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    public class RDBManual
    {

        private int _ManualID;

        public int ManualID
        {
            get { return _ManualID; }
            set { _ManualID = value; }
        }

        private int _ZID;

        public int ZID
        {
            get { return _ZID; }
            set { _ZID = value; }
        }

        private DateTime _ReportDate;

        public DateTime ReportDate
        {
            get { return _ReportDate; }
            set { _ReportDate = value; }
        }

        private decimal _Amount;

        public decimal Amount
        {
            get { return _Amount; }
            set { _Amount = value; }
        }

        private string _CollectionMethod;

        public string CollectionMethod
        {
            get { return _CollectionMethod; }
            set { _CollectionMethod = value; }
        }

        private string _UserCreated;

        public string UserCreated
        {
            get { return _UserCreated; }
            set { _UserCreated = value; }
        }

        private DateTime _DateCreated;

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        private string _UserUpdated;

        public string UserUpdated
        {
            get { return _UserUpdated; }
            set { _UserUpdated = value; }
        }

        private DateTime _DateUpdated;

        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }

        private int _JournalID;

        public int JournalID
        {
            get { return _JournalID; }
            set { _JournalID = value; }
        }

        private int _BankID;

        public int BankID
        {
            get { return _BankID; }
            set { _BankID = value; }
        }

        private string _BankName;

        public string BankName
        {
            get { return _BankName; }
            set { _BankName = value; }
        }

        private int _ManualCollectionID;

        public int ManualCollectionID
        {
            get { return _ManualCollectionID; }
            set { _ManualCollectionID = value; }
        }

        private string _Notes;

        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }

    }
}
