using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// Are we working with the global tables? or the derived tables? (ie, Merchant)
    /// </summary>
    public enum eControlRuleType
    {
        Global = 0,
        Merchant = 1
        //Agent = 2,            // todo later
    }

    [Serializable]
    public class MRule : Base, ICloneable
    {

        private int _MRuleID;

        public int MRuleID
        {
            get { return _MRuleID; }
            set { _MRuleID = value; }
        }

        private string _ProcedureName;

        public string ProcedureName
        {
            get { return _ProcedureName; }
            set { _ProcedureName = value; }
        }

        private string _DataSource;

        public string DataSource
        {
            get { return _DataSource; }
            set { _DataSource = value; }
        }

        private string _RuleName;

        public string RuleName
        {
            get { return _RuleName; }
            set { _RuleName = value; }
        }

        private bool _GlobalEnabled;

        public bool GlobalEnabled
        {
            get { return _GlobalEnabled; }
            set { _GlobalEnabled = value; }
        }

        private string _RuleDescription;

        public string RuleDescription
        {
            get { return _RuleDescription; }
            set { _RuleDescription = value; }
        }

        private string _RoleUID;

        public string RoleUID
        {
            get { return _RoleUID; }
            set { _RoleUID = value; }
        }

        private string _RoleName;

        public string RoleName
        {
            get { return _RoleName; }
            set { _RoleName = value; }
        }

        private bool _MerchantRuleEnabled;

        public bool MerchantRuleEnabled
        {
            get { return _MerchantRuleEnabled; }
            set { _MerchantRuleEnabled = value; }
        }

        private int _MerchantID = 0;

        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private string _BusinessDBAName;

        public string BusinessDBAName
        {
            get { return _BusinessDBAName; }
            set { _BusinessDBAName = value; }
        }

        private string _BusinessLegalName;

        public string BusinessLegalName
        {
            get { return _BusinessLegalName; }
            set { _BusinessLegalName = value; }
        }

        private string _FTRepUsername;

        public string FTRepUsername
        {
            get { return _FTRepUsername; }
            set { _FTRepUsername = value; }
        }

        private string _FTRepUserUID;

        public string FTRepUserUID
        {
            get { return _FTRepUserUID; }
            set { _FTRepUserUID = value; }
        }

        private DateTime _StartDate;

        public DateTime StartDate
        {
            get
            {
                if (this._StartDate == DateTime.MinValue)
                {
                    return DateTime.Today;
                }
                else
                {
                    return this._StartDate;
                }
            }
            set { _StartDate = value; }
        }

        private DateTime _EndDate;

        public DateTime EndDate
        {
            get
            {
                if (this._EndDate == DateTime.MinValue)
                {
                    return DateTime.MaxValue;
                }
                else
                {
                    return this._EndDate;
                }
            }
            set { _EndDate = value; }
        }

        private int _TotalRecordCount;

        public int TotalRecordCount
        {
            get { return _TotalRecordCount; }
            set { _TotalRecordCount = value; }
        }

        private string _MerchantAppUID = null;

        public string MerchantAppUID
        {
            get { return _MerchantAppUID; }
            set { _MerchantAppUID = value; }
        }

        private Dictionary<int, MRuleParam> _MRuleParamDict;

        /// <summary>
        /// key is MRuleParamID
        /// </summary>
        public Dictionary<int, MRuleParam> MRuleParamDict
        {
            get { return _MRuleParamDict; }
            set { _MRuleParamDict = value; }
        }

        private eTicketType _TicketType;

        public eTicketType TicketType
        {
            get { return _TicketType; }
            set { _TicketType = value; }
        }

        private int _TicketCategoryID;

        public int TicketCategoryID
        {
            get { return _TicketCategoryID; }
            set { _TicketCategoryID = value; }
        }

        private int _TicketSubCategoryID;

        public int TicketSubCategoryID
        {
            get { return _TicketSubCategoryID; }
            set { _TicketSubCategoryID = value; }
        }

        private int _TicketDepartmentID;

        public int TicketDepartmentID
        {
            get { return _TicketDepartmentID; }
            set { _TicketDepartmentID = value; }
        }

        private string _TicketProblemTemplate;

        public string TicketProblemTemplate
        {
            get { return _TicketProblemTemplate; }
            set { _TicketProblemTemplate = value; }
        }

        private int _DaysUntilDue;

        public int DaysUntilDue
        {
            get { return _DaysUntilDue; }
            set { _DaysUntilDue = value; }
        }

        private string _RuleNameNice;

        public string RuleNameNice
        {
            get { return _RuleNameNice; }
            set { _RuleNameNice = value; }
        }

        private int _DefaultDaysAgoStart;

        public int DefaultDaysAgoStart
        {
            get { return _DefaultDaysAgoStart; }
            set { _DefaultDaysAgoStart = value; }
        }
        private bool _UseDefaultParams;

        public bool UseDefaultParams
        {
            get { return _UseDefaultParams; }
            set { _UseDefaultParams = value; }
        }

        //public MRule()
        //{

        //}



        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public MRule Clone()
        {
            this.MRuleClone = (MRule)this.MemberwiseClone();
            return this.MRuleClone;
        }

        public MRule MRuleClone = null;


        #endregion

        public string GetDifferences()
        {

            if (this.MRuleClone == null)
            {
                // quit if not cloned.
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(this.LogIfDifferent("StartDate", this.MRuleClone.StartDate.ToShortDateString(), this.StartDate.ToShortDateString()));
            sb.Append(this.LogIfDifferent("EndDate", this.MRuleClone.EndDate.ToShortDateString(), this.EndDate.ToShortDateString()));
            sb.Append(this.LogIfDifferent("MerchantRuleEnabled", this.MRuleClone.MerchantRuleEnabled.ToString(), this.MerchantRuleEnabled.ToString()));
            sb.Append(this.LogIfDifferent("GlobalEnabled", this.MRuleClone.GlobalEnabled.ToString(), this.GlobalEnabled.ToString()));
            sb.Append(this.LogIfDifferent("UseDefaultParams", this.MRuleClone.UseDefaultParams.ToString(), this.UseDefaultParams.ToString()));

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
