using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class FXPRuleSet : ICloneable
    {
        private int _RuleSetID = 0;
        private int _MerchantID = 0;
        private int _Sequence = 0;
        private int _Action = 0;
        private bool _Enabled = false;
        private List<FXPRule> _FXPRules = new List<FXPRule>();

        public FXPRuleSet()
        {

        }

        public int RuleSetID
        {
            get { return this._RuleSetID; }
            set { this._RuleSetID = value; }
        }

        public int MerchantID
        {
            get { return this._MerchantID; }
            set { this._MerchantID = value; }
        }

        public int Sequence
        {
            get { return this._Sequence; }
            set { this._Sequence = value; }
        }

        public int Action
        {
            get { return this._Action; }
            set { this._Action = value; }
        }

        public bool Enabled
        {
            get { return this._Enabled; }
            set { this._Enabled = value; }
        }

        public List<FXPRule> FXPRules
        {
            get { return this._FXPRules; }
        }

        public bool FilterHit
        {
            get
            {
                if(this._FXPRules.Count == 0)
                    return false;

                bool hit = true;

                foreach (FXPRule rule in this._FXPRules)
                {
                    hit &= rule.FilterHit;

                    if (!hit)
                        break;
                }

                return hit;
            }
        }

        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public FXPRuleSet Clone()
        {
            this.FXPRuleSetClone = (FXPRuleSet)this.MemberwiseClone();
            return this.FXPRuleSetClone;
        }

        private FXPRuleSet FXPRuleSetClone = null;


        #endregion

        public string GetDifferences()
        {

            if (this.FXPRuleSetClone == null)
            {
                // quit if not cloned.
                return string.Empty;
            }

            string cloneAction = "";
            string thisAction = "";

            if (this.FXPRuleSetClone.Action == 19)
                cloneAction = "Decline";
            else if (this.FXPRuleSetClone.Action == 33)
                cloneAction = "Review";

            if (this.Action == 19)
                thisAction = "Decline";
            else if (this.Action == 33)
                thisAction = "Review";

            StringBuilder sb = new StringBuilder();
            sb.Append(this.LogIfDifferent("FXPRuleSet {0} - Enabled", this.FXPRuleSetClone.Enabled.ToString(), this.Enabled.ToString()));
            sb.Append(this.LogIfDifferent("FXPRuleSet {0} - Action", cloneAction, thisAction));
            sb.Append(this.LogIfDifferent("FXPRuleSet {0} - Sequence", Convert.ToString(this.FXPRuleSetClone.Sequence), Convert.ToString(this.Sequence)));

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
