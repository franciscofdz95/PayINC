using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CBRuleset
    {

        #region " Standard Properties "

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }
        
        private string _RulesetName;

        public string RulesetName
        {
            get { return _RulesetName; }
            set { _RulesetName = value; }
        }

        private string _MerchantID;

        public string MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private int _CardTypeID;

        public int CardTypeID
        {
            get { return _CardTypeID; }
            set { _CardTypeID = value; }
        }

        private string _CBReasonCodeID;

        public string CBReasonCodeID
        {
            get { return _CBReasonCodeID; }
            set { _CBReasonCodeID = value; }
        }

        private string _DisputeBody;

        public string DisputeBody
        {
            get { return _DisputeBody; }
            set { _DisputeBody = value; }
        }
               
        private string _DefaultPricePointMessage;

        public string DefaultPricePointMessage
        {
            get { return _DefaultPricePointMessage; }
            set { _DefaultPricePointMessage = value; }
        }

        private string _DefaultAVSMessage;

        public string DefaultAVSMessage
        {
            get { return _DefaultAVSMessage; }
            set { _DefaultAVSMessage = value; }
        }

        private string _DefaultCVVMessage;

        public string DefaultCVVMessage
        {
            get { return _DefaultCVVMessage; }
            set { _DefaultCVVMessage = value; }
        }

        private DateTime _CreatedDate;

        public DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }

        private int _CBDisputeTemplateID;

        public int CBDisputeTemplateID
        {
            get { return _CBDisputeTemplateID; }
            set { _CBDisputeTemplateID = value; }
        }

        private string _CardType;

        public string CardType
        {
            get { return _CardType; }
            set { _CardType = value; }
        }

        private string _CardName;
        public string CardName
        {
            get { return _CardName; }
            set { _CardName = value; }
        }



        private Dictionary<String, CBRulesetBase> _diRuleset = null;

        public Dictionary<String, CBRulesetBase> DiRuleset
        {
            get
            {
                return this._diRuleset;
            }
            set
            {
                this._diRuleset = value;
            }
        }

        #endregion

        public CBRuleset()
        {
            this._diRuleset = new Dictionary<String, CBRulesetBase>();

            // set default values here!
        }

        
    }
}
