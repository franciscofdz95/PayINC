using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{



    public class WSComplianceItem
    {

        private int _WSComplianceAssocID;

        public int WSComplianceAssocID
        {
            get { return _WSComplianceAssocID; }
            set { _WSComplianceAssocID = value; }
        }

        private int _WSComplianceID;

        public int WSComplianceID
        {
            get { return _WSComplianceID; }
            set { _WSComplianceID = value; }
        }

        private int _WSComplianceItemID;

        public int WSComplianceItemID
        {
            get { return _WSComplianceItemID; }
            set { _WSComplianceItemID = value; }
        }


        private string _ComplianceDescription;

        public string ComplianceDescription
        {
            get { return _ComplianceDescription; }
            set { _ComplianceDescription = value; }
        }

        private string _WSComplianceItemAnswerUID;

        public string WSComplianceItemAnswerUID
        {
            get
            {

                // the idea here is, for yes/no dropdowns, if the database value is null, then we default it to say NO.
                if ((eWSComplianceQuestionType)CommonUtility.Util.if_i(this._WSComplianceQuestionTypeID, 0) == eWSComplianceQuestionType.YesNoDropdown)
                {
                    if (string.IsNullOrEmpty(_WSComplianceItemAnswerUID))
                    {
                        return Constants.COMPLIANCE_ANSWER_NO;
                    }
                    else
                    {
                        return _WSComplianceItemAnswerUID;
                    }
                }
                else
                {
                    return _WSComplianceItemAnswerUID;
                }

            }
            set { _WSComplianceItemAnswerUID = value; }
        }

        private string _WSComplianceItemAnswer;

        public string WSComplianceItemAnswer
        {
            get { return _WSComplianceItemAnswer; }
            set { _WSComplianceItemAnswer = value; }
        }

        private string _Comment;

        public string Comment
        {
            get { return _Comment; }
            set { _Comment = value; }
        }

        private DateTime _DateCreated;

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        private DateTime _DateUpdated;

        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }

        private string _UserUpdated;

        public string UserUpdated
        {
            get { return _UserUpdated; }
            set { _UserUpdated = value; }
        }

        private Dictionary<int, WSComplianceItem> _diComplianceItem;

        public Dictionary<int, WSComplianceItem> diComplianceItem
        {
            get { return _diComplianceItem; }
            set { _diComplianceItem = value; }
        }

        private int _ParentID;

        public int ParentID
        {
            get { return _ParentID; }
            set { _ParentID = value; }
        }


        private int _WSComplianceQuestionTypeID;

        public int WSComplianceQuestionTypeID
        {
            get { return _WSComplianceQuestionTypeID; }
            set { _WSComplianceQuestionTypeID = value; }
        }

        private string _CssClass;

        public string CssClass
        {
            get { return _CssClass; }
            set { _CssClass = value; }
        }

        private int _SortOrder;

        public int SortOrder
        {
            get { return _SortOrder; }
            set { _SortOrder = value; }
        }


        private eWSComplianceWeight _WSComplianceWeightID = eWSComplianceWeight.NotSet;

        public eWSComplianceWeight WSComplianceWeightID
        {
            get { return (eWSComplianceWeight)_WSComplianceWeightID; }
            set { _WSComplianceWeightID = value; }
        }

        private bool _HasNA = false;

        public bool HasNA
        {
            get { return _HasNA; }
            set { _HasNA = value; }
        }

        private int _MaxPoints = 0;

        public int MaxPoints
        {
            get { return _MaxPoints; }
            set { _MaxPoints = value; }
        }

        private string _Importance = "";

        public string Importance
        {
            get { return _Importance; }
            set { _Importance = value; }
        }

        private string _InternalComment = "";

        public string InternalComment
        {
            get { return _InternalComment; }
            set { _InternalComment = value; }
        }

        private int _ParentQuestionID = 0;

        public int ParentQuestionID
        {
            get { return _ParentQuestionID; }
            set { _ParentQuestionID = value; }
        }

        private string _ParentAnswerUID = "";

        public string ParentAnswerUID
        {
            get { return _ParentAnswerUID; }
            set { _ParentAnswerUID = value; }
        }

        public WSComplianceItem()
        {
            this._WSComplianceAssocID = 0;
            this._WSComplianceID = 0;
            this._WSComplianceItemID = 0;
            this._ComplianceDescription = "";
            this._WSComplianceItemAnswerUID = "";
            this._WSComplianceItemAnswer = "";
            this._Comment = "";
            this._DateCreated = DateTime.MinValue;
            this._DateUpdated = DateTime.MinValue;
            this._UserUpdated = "";
            this._WSComplianceQuestionTypeID = 0;

            this._diComplianceItem = new Dictionary<int, WSComplianceItem>();

            this._CssClass = null;
            this._SortOrder = 0;

            this._InternalComment = "";

            this._ParentQuestionID = 0;

            this._ParentAnswerUID = "";
        }

    }
}
