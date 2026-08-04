using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ChangeLogs
    {

        public ChangeLogs()
        {
            this.init_defaults();
        }

        protected void init_defaults()
        {
            this.LogID = 0;
            this.UID = "";
            this.ID = "";
            this.ObjectName = "";
            this.Change = "";
            this.UserID = "";
            this.DBA = "";
            this.DateAdded = DateTime.MinValue;
        }

        private int _LogID;

        public int LogID
        {
            get { return _LogID; }
            set { _LogID = value; }
        }

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private string _ID;

        public string ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private string _ObjectName;

        public string ObjectName
        {
            get { return _ObjectName; }
            set { _ObjectName = value; }
        }

        private string _Change;

        public string Change
        {
            get { return _Change; }
            set { _Change = value; }
        }

        private string _UserID;

        public string UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }

        private string _DBA;

        public string DBA
        {
            get { return _DBA; }
            set { _DBA = value; }
        }

        private DateTime _DateAdded;

        public DateTime DateAdded
        {
            get { return _DateAdded; }
            set { _DateAdded = value; }
        }

        private int _TotalRecordCount;

        public int TotalRecordCount
        {
            get { return _TotalRecordCount; }
            set { _TotalRecordCount = value; }
        }

        private int _MerchantID;

        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private string _BusinessDBAName;

        public string BusinessDBAName
        {
            get { return _BusinessDBAName; }
            set { _BusinessDBAName = value; }
        }

        private string _Username;

        public string Username
        {
            get { return _Username; }
            set { _Username = value; }
        }

        private string _UserUID;

        public string UserUID
        {
            get { return _UserUID; }
            set { _UserUID = value; }
        }
    }
}
