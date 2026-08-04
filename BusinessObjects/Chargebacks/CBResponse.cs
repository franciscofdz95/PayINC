using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CBResponse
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

        private int _CBCaseID;

        public int CBCaseID
        {
            get { return _CBCaseID; }
            set { _CBCaseID = value; }
        }

        private CBCase.eCBDeliveryStatus _CBDeliveryStatusID;

        public CBCase.eCBDeliveryStatus CBDeliveryStatusID
        {
            get { return _CBDeliveryStatusID; }
            set { _CBDeliveryStatusID = value; }
        }

        private bool _IsFinal;

        public bool IsFinal
        {
            get { return _IsFinal; }
            set { _IsFinal = value; }
        }

        private string _DisputeBody;

        public string DisputeBody
        {
            get { return _DisputeBody; }
            set { _DisputeBody = value; }
        }

        private string _FinalVersionDispute;

        public string FinalVersionDispute
        {
            get { return _FinalVersionDispute; }
            set { _FinalVersionDispute = value; }
        }

        private DateTime _ModifiedDate;

        public DateTime ModifiedDate
        {
            get { return _ModifiedDate; }
            set { _ModifiedDate = value; }
        }

        private DateTime _CreateDate;

        public DateTime CreateDate
        {
            get { return _CreateDate; }
            set { _CreateDate = value; }
        }

        private DateTime _DateResponseSent;

        public DateTime DateResponseSent
        {
            get { return _DateResponseSent; }
            set { _DateResponseSent = value; }
        }

        private string _AVSMessage;

        public string AVSMessage
        {
            get { return _AVSMessage; }
            set { _AVSMessage = value; }
        }

        private string _CVVMessage;

        public string CVVMessage
        {
            get { return _CVVMessage; }
            set { _CVVMessage = value; }
        }

        private string _PricePointMessage;

        public string PricePointMessage
        {
            get { return _PricePointMessage; }
            set { _PricePointMessage = value; }
        }

        private string _PDFLocation;

        public string PDFLocation
        {
            get { return _PDFLocation; }
            set { _PDFLocation = value; }
        }

        private string _FinalVersionCover;

        public string FinalVersionCover
        {
            get { return _FinalVersionCover; }
            set { _FinalVersionCover = value; }
        }


        public CBResponse()
        {
            this.initialize();
        }

        protected void initialize()
        {
            this.ID = CBCase.UNINITIALIZED_INT;
            this.UID = "";
            this.CBCaseID = CBCase.UNINITIALIZED_INT;
            this.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.NoAttempt;
            this.IsFinal = false;
            this.DisputeBody = "";
            this.FinalVersionDispute = "";
            this.ModifiedDate = DateTime.MinValue;
            this.CreateDate = DateTime.MinValue;
            this.DateResponseSent = DateTime.MinValue;
            this.AVSMessage = "";
            this.CVVMessage = "";
            this.PricePointMessage = "";
            this.PDFLocation = "";
            this.FinalVersionCover = "";
        }
    }
}
