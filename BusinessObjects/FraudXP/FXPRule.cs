using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum Operator : byte
    {
        Unknown = 0,
        Equal = 1,
        LessThan = 4,
        GreaterThan = 2,
        EqualToOrLessThan = 5,
        EqualToOrGreaterThan = 3
    }

    public class FXPRule : ICloneable
    {
        private int _RuleID = 0;
        private int _FilterID = 0;
        private FilterType _FilterType = 0;
        private string _FilterName = string.Empty;
        private string _FilterKey = string.Empty;
        private object _Threshold = string.Empty;
        private DataType _ThresholdType = DataType.String;
        private byte _Operator = 0;
        private string _Comments = string.Empty;
        private string _UserCreated = string.Empty;
        private DateTime _DateCreated;

        private string _ResponseCode = string.Empty;
        private bool _GlobalEnabled = false;
        private bool _Basic = false;
        private long _FilterDelay = 0;
        private bool _FilterHit = false;

        private FraudXPPaymentType _PaymentType = FraudXPPaymentType.CC;

        public FXPRule()
        {

        }

        public int RuleID
        {
            get { return this._RuleID; }
            set { this._RuleID = value; }
        }

        public int FilterID
        {
            get { return this._FilterID; }
            set { this._FilterID = value; }
        }

        public FilterType Filter
        {
            get { return this._FilterType; }
            set { this._FilterType = value; }
        }

        public string FilterName
        {
            get { return this._FilterName; }
            set { this._FilterName = value; }
        }

        public string FilterKey
        {
            get { return this._FilterKey; }
            set { this._FilterKey = value; }
        }

        public object Threshold
        {
            get { return this._Threshold; }
            set { this._Threshold = value; }
        }

        public DataType ThresholdType
        {
            get { return this._ThresholdType; }
            set { this._ThresholdType = value; }
        }

        public Operator RuleOperator
        {
            get
            {
                switch (this._Operator)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        return (Operator)this._Operator;

                    default:
                        return PaymentXP.BusinessObjects.Operator.Unknown;
                }
            }
        }
         
        public byte Operator
        {
            get { return this._Operator; }
            set { this._Operator = value; }
        }

        public string Comments
        {
            get { return this._Comments; }
            set { this._Comments = value; }
        }

        public string UserCreated
        {
            get { return this._UserCreated; }
            set { this._UserCreated = value; }
        }

        public DateTime DateCreated
        {
            get { return this._DateCreated; }
            set { this._DateCreated = value; }
        }

        public string ResponseCode
        {
            get { return this._ResponseCode; }
            set { this._ResponseCode = value; }
        }

        public bool GlobalEnabled
        {
            get { return this._GlobalEnabled; }
            set { this._GlobalEnabled = value; }
        }

        public bool Basic
        {
            get { return this._Basic; }
            set { this._Basic = value; }
        }

        /// <summary>
        /// used to measure the execution time of this FXPMerchantFilter on a per transaction basis
        /// </summary>
        public long FilterDelay
        {
            get { return this._FilterDelay; }
            set { this._FilterDelay = value; }
        }

        /// <summary>
        /// used to determine if this FXPMerchantFilter rule exceeded a threshold on a per transaction basis
        /// </summary>
        public bool FilterHit
        {
            get { return this._FilterHit; }
            set { this._FilterHit = value; }
        }

        public FraudXPPaymentType PaymentType
        {
            get
            {
                return this._PaymentType;
            }
            set
            {
                this._PaymentType = value;
            }

        }

        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public FXPRule Clone()
        {
            this.FXPRuleClone = (FXPRule)this.MemberwiseClone();
            return this.FXPRuleClone;
        }

        private FXPRule FXPRuleClone = null;


        #endregion

        public string GetDifferences()
        {

            if (this.FXPRuleClone == null)
            {
                // quit if not cloned.
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(this.LogIfDifferent(this.FilterName + "- Threshold", Convert.ToString(this.FXPRuleClone.Threshold), Convert.ToString(this.Threshold)));

            return sb.ToString();
        }

        private string LogIfDifferent(string PropertyName, string CloneValue, string OriginalValue)
        {
            if (CloneValue.Trim() != OriginalValue.Trim())
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, CloneValue, OriginalValue));
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
