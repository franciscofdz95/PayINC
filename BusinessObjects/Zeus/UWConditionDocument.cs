using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class UWConditionDocument
    {

       
        private int _MerchantID;
        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private int _ConditionID;
        public int ConditionID
        {
            get { return _ConditionID; }
            set { _ConditionID = value; }
        }

        private int _ConditionDetailID;
        public int ConditionDetailID
        {
            get { return _ConditionDetailID; }
            set { _ConditionDetailID = value; }
        }

        private int _DocTypeID;
        public int DocTypeID
        {
            get { return _DocTypeID; }
            set { _DocTypeID = value; }
        }

        private int _DocID;
        public int DocID
        {
            get { return _DocID; }
            set { _DocID = value; }
        }

        private string _ConditionName;
        public string ConditionName
        {
            get { return _ConditionName; }
            set { _ConditionName = value; }
        }

        private string _DocTypeName;
        public string DocTypeName
        {
            get { return _DocTypeName; }
            set { _DocTypeName = value; }
        }

        private string _DocName;
        public string DocName
        {
            get { return _DocName; }
            set { _DocName = value; }
        }

        private DateTime _DateUploaded;
        public DateTime DateUploaded
        {
            get { return _DateUploaded; }
            set { _DateUploaded = value; }
        }

        private string _OrigName;
        public string OrigName
        {
            get { return _OrigName; }
            set { _OrigName = value; }
        }

        private string _MerchantUID;
        public string MerchantUID
        {
            get { return _MerchantUID; }
            set { _MerchantUID = value; }
        }

        private int _ApprovalStatusID;
        public int ApprovalStatusID
        {
            get { return _ApprovalStatusID; }
            set { _ApprovalStatusID = value; }
        }

        private string _MessageZeus;
        public string MessageZeus
        {
            get { return _MessageZeus; }
            set { _MessageZeus = value; }
        }

        private string _MessageAgent;
        public string MessageAgent
        {
            get { return _MessageAgent; }
            set { _MessageAgent = value; }
        }

        private string _BusinessDBAName;
        public string BusinessDBAName
        {
            get { return _BusinessDBAName; }
            set { _BusinessDBAName = value; }
        }

        private string _AgentFirstname;
        public string AgentFirstname
        {
            get { return _AgentFirstname; }
            set { _AgentFirstname = value; }
        }

        private string _AgentLastname;
        public string AgentLastname
        {
            get { return _AgentLastname; }
            set { _AgentLastname = value; }
        }

        private string _AgentDBA;
        public string AgentDBA
        {
            get { return _AgentDBA; }
            set { _AgentDBA = value; }
        }

        private string _AssignToUID;
        public string AssignToUID
        {
            get { return _AssignToUID; }
            set { _AssignToUID = value; }
        }

        private string _AssignToUsername;
        public string AssignToUsername
        {
            get { return _AssignToUsername; }
            set { _AssignToUsername = value; }
        }

        private DateTime _ApprovalEmailSent;
        public DateTime ApprovalEmailSent
        {
            get { return _ApprovalEmailSent; }
            set { _ApprovalEmailSent = value; }
        }

        private string _AgentEmail;
        public string AgentEmail
        {
            get { return _AgentEmail; }
            set { _AgentEmail = value; }
        }

        public UWConditionDocument()
        {
            this._MerchantID = 0;
            this._ConditionID = 0;
            this._ConditionDetailID = 0;
            this._DocTypeID = 0;
            this._DocID = 0;
            this._ConditionName = string.Empty;
            this._DocTypeName = "";
            this._DocName = "";
            this._DateUploaded = DateTime.MinValue;
            this._OrigName = "";
            this._MerchantUID = "";
            this._ApprovalStatusID = 0;
            this._MessageZeus = "";
            this._MessageAgent = "";
            this._BusinessDBAName = "";
            this._AgentFirstname = "";
            this._AgentLastname = "";
            this._AgentDBA = "";
            this._AssignToUID = "";
            this._AssignToUsername = "";
            this._ApprovalEmailSent = DateTime.MinValue;
            this._AgentEmail = "";
        }
    }
}
