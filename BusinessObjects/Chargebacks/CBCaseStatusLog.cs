using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CBCaseStatusLog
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

        private CBCase.eCBCaseStatus _CBCaseStatusID;

        public CBCase.eCBCaseStatus CBCaseStatusID
        {
            get { return _CBCaseStatusID; }
            set { _CBCaseStatusID = value; }
        }

        private int _CBCaseID;

        public int CBCaseID
        {
            get { return _CBCaseID; }
            set { _CBCaseID = value; }
        }

        private string _UserUID;

        public string UserUID
        {
            get { return _UserUID; }
            set { _UserUID = value; }
        }

        private string _Notes;

        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }

        private DateTime _CreatedDate;

        public DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }

        private string _CBCaseStatusName;

        public string CBCaseStatusName
        {
            get { return _CBCaseStatusName; }
            set { _CBCaseStatusName = value; }
        }

        private string _CBCaseStatusNameNice;

        public string CBCaseStatusNameNice
        {
            get { return _CBCaseStatusNameNice; }
            set { _CBCaseStatusNameNice = value; }
        }

        public CBCaseStatusLog()
        {
            this.initialize();
        }

        private void initialize()
        {
            this.ID = CBCase.UNINITIALIZED_INT;
            this.UID = "";
            this.CBCaseStatusID = CBCase.eCBCaseStatus.UNKNOWN;
            this.CBCaseID = CBCase.UNINITIALIZED_INT;
            this.UserUID = "";
            this.Notes = "";
            this.CreatedDate = DateTime.MinValue;
            this.CBCaseStatusName = "";
            this.CBCaseStatusNameNice = "";

        }

    }
}
