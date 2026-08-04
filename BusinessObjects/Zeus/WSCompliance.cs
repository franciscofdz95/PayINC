using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{

    public enum eWSComplianceRequestType : int
    {
        NotSet = 0,
        Scheduled = 1,
        Requested = 2,
        UserInitiated = 3
    }

    public enum eWSComplianceQuestionType : int
    {
        NotSet = 0,
        ComplianceDropdown = 1,
        YesNoDropdown = 2,
        CustomDropdown = 3,
        RequiredText = 4,
        PassNoPassDropdown = 5,
        AcceptabilityDropdown = 6
    }

    public enum eWSComplianceWeight : int
    {
        NotSet = 0,
        Low = 1,
        Medium = 2,
        High = 3
    }

    public class WSCompliance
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

        private int _MerchantID;

        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private int _TicketID;

        public int TicketID
        {
            get { return _TicketID; }
            set { _TicketID = value; }
        }

        private string _TicketUID;

        public string TicketUID
        {
            get { return _TicketUID; }
            set { _TicketUID = value; }
        }

        private DateTime _DateCreated;

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        private string _UserCreated;

        public string UserCreated
        {
            get { return _UserCreated; }
            set { _UserCreated = value; }
        }

        private DateTime _DateUpdated;

        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }

        private eWSComplianceRequestType _RequestType;

        public eWSComplianceRequestType RequestType
        {
            get { return _RequestType; }
            set { _RequestType = value; }
        }

        private string _StatusUID;

        public string StatusUID
        {
            get { return _StatusUID; }
            set { _StatusUID = value; }
        }

        private string _CompletedBy;

        public string CompletedBy
        {
            get { return _CompletedBy; }
            set { _CompletedBy = value; }
        }

        private DateTime _DateCompletedBy;

        public DateTime DateCompletedBy
        {
            get { return _DateCompletedBy; }
            set { _DateCompletedBy = value; }
        }

        private string _UserUpdated;

        public string UserUpdated
        {
            get { return _UserUpdated; }
            set { _UserUpdated = value; }
        }

        private decimal _PointsPossible = 0;

        public decimal PointsPossible
        {
            get { return _PointsPossible; }
            set { _PointsPossible = value; }
        }

        private decimal _PointsEarned = 0;

        public decimal PointsEarned
        {
            get { return _PointsEarned; }
            set { _PointsEarned = value; }
        }

        private int _RiskIndex = 0;

        public int RiskIndex
        {
            get { return _RiskIndex; }
            set { _RiskIndex = value; }
        }


        ////////////////////// these are not part of the tables, but they are fetched from the query and filled.

        private string _StatusName;

        public string StatusName
        {
            get { return _StatusName; }
            set { _StatusName = value; }
        }

        private Dictionary<int, WSComplianceItem> _diComplianceItem;

        public Dictionary<int, WSComplianceItem> diComplianceItem
        {
            get { return _diComplianceItem; }
            set { _diComplianceItem = value; }
        }

        public WSCompliance()
        {
            this.ID = 0;
            this.UID = "";
            this.MerchantID = 0;
            this.TicketID = 0;
            this.DateCreated = DateTime.MinValue;
            this.UserCreated = "";
            this.DateUpdated = DateTime.MinValue;
            //this.RequestType = (int)eWSComplianceRequestType.NotSet;
            this.RequestType = eWSComplianceRequestType.NotSet;
            this.StatusUID = "";
            this.PointsPossible = 0;
            this.PointsEarned = 0;
            this.RiskIndex = 0;

            this._diComplianceItem = new Dictionary<int, WSComplianceItem>();
        }

    }
}
