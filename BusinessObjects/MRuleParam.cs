using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class MRuleParam : ICloneable
    {
        private int _MRuleParamID = 0;

        public int MRuleParamID
        {
            get { return _MRuleParamID; }
            set { _MRuleParamID = value; }
        }

        private int _MRuleID = 0;

        public int MRuleID
        {
            get { return _MRuleID; }
            set { _MRuleID = value; }
        }

        private string _DefaultName;

        public string DefaultName
        {
            get { return _DefaultName; }
            set { _DefaultName = value; }
        }

        private string _DefaultValue;

        public string DefaultValue
        {
            get { return _DefaultValue; }
            set { _DefaultValue = value; }
        }


        public string ParamName
        {
            get { return this._DefaultName; }
        }

        private string _ParamValue;

        public string ParamValue
        {
            get { return _ParamValue ?? this._DefaultValue; }
            set { _ParamValue = value; }
        }

        private bool _IsEnabled;

        public bool IsEnabled
        {
            get { return _IsEnabled; }
            set { _IsEnabled = value; }
        }

        private int _MerchantID;

        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private string _MerchantAppUID;

        public string MerchantAppUID
        {
            get { return _MerchantAppUID; }
            set { _MerchantAppUID = value; }
        }

        private string _BusinessDBAName;

        public string BusinessDBAName
        {
            get { return _BusinessDBAName; }
            set { _BusinessDBAName = value; }
        }

        public MRuleParam()
        {

        }


        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public MRuleParam Clone()
        {
            this.MRuleParamClone = (MRuleParam)this.MemberwiseClone();
            return this.MRuleParamClone;
        }

        public MRuleParam MRuleParamClone = null;


        #endregion

        public string GetDifferences()
        {

            if (this.MRuleParamClone == null)
            {
                // quit if not cloned.
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(this.LogIfDifferent("DefaultName", this.MRuleParamClone.DefaultName, this.DefaultName));
            sb.Append(this.LogIfDifferent("DefaultValue", this.MRuleParamClone.DefaultValue, this.DefaultValue));
            sb.Append(this.LogIfDifferent("ParamValue", this.MRuleParamClone.ParamValue, this.ParamValue));
           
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
