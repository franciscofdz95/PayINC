using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// Enum for FXP Review Action. FXPReviewAction enum values are derived
    /// from the the TransactionTypes lookup table in transdb
    /// </summary>
    public enum FXPReviewAction
    {
        /// <summary>
        /// Release action corresponds to an auth transaction type
        /// </summary>
        Release = 310,

        /// <summary>
        /// Voids transaction
        /// </summary>
        Void = 313
    }

    public class FXPSetting : ICloneable
    {
        private FXPReviewAction _ReviewAction = FXPReviewAction.Void;
        private int _ReviewExpiration = 7;

        public FXPSetting()
        {

        }

        #region Implementing ICloneable

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public FXPSetting Clone()
        {
            return (FXPSetting)this.MemberwiseClone();
        }

        public FXPSetting FXPSettingClone = null;

        public void CloneFXPSetting()
        {
            this.FXPSettingClone = (FXPSetting)this.MemberwiseClone();
        }

        #endregion

        public FXPReviewAction ReviewAction
        {
            get
            {
                return this._ReviewAction;
            }
            set
            {
                this._ReviewAction = value;
            }
        }

        public int ReviewExpiration
        {
            get
            {
                return this._ReviewExpiration;
            }
            set
            {
                this._ReviewExpiration = value;
            }
        }

        public string GetChangedValues()
        {
            if (this.FXPSettingClone == null)
                return null;

            StringBuilder sb = new StringBuilder();

            sb.Append(this.LogIfDifferent("Review Action", this.FXPSettingClone.ReviewAction.GetHashCode().ToString(), this.ReviewAction.GetHashCode().ToString()));
            sb.Append(this.LogIfDifferent("Review Expiration", this.FXPSettingClone.ReviewExpiration.ToString(), this.ReviewExpiration.ToString()));

            return sb.ToString();
        }

        private string LogIfDifferent(string propertyName, bool cloneValue, bool originalValue)
        {
            return this.LogIfDifferent(propertyName, cloneValue.ToString(), originalValue.ToString());
        }

        private string LogIfDifferent(string propertyName, string cloneValue, string originalValue)
        {
            if (cloneValue.Trim() != originalValue.Trim())
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(propertyName, cloneValue, originalValue));
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
