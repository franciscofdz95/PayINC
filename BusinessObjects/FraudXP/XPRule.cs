using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum XPAction
    {
        Decline = 0
        , Review = 1
    }

    public class XPRule
    {
        int m_RuleID;
        int m_MerchantID;
        string m_RuleName = string.Empty;
        string m_RuleDesc = string.Empty;
        string m_ResponseMessage = string.Empty;
        XPAction m_RuleAction = XPAction.Decline;
        string m_ActionType = string.Empty;
        bool m_Active = true;
        int m_Priority = 1;
        DateTime m_DateCreated;
        string m_UserCreated;
        DateTime m_DateDeleted;
        string m_UserDeleted;
        DateTime m_DateDisabled;
        string m_UserDisabled;
        IList<XPCondition> m_RuleConditions = null;

        public int RuleID
        {
            get { return m_RuleID; }
            set { m_RuleID = value; }
        }

        public int MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }

        public string RuleName
        {
            get { return m_RuleName; }
            set { m_RuleName = value; }
        }

        public string RuleDescription
        {
            get { return m_RuleDesc; }
            set { m_RuleDesc = value; }
        }

        public string ResponseMessage
        {
            get { return m_ResponseMessage; }
            set { m_ResponseMessage = value; }
        }

        public int RuleAction
        {
            get { return Convert.ToInt32(m_RuleAction); }
            set { m_RuleAction = (XPAction)value; }
        }

        public string ActionType
        {
            get { return m_ActionType; }
            set { m_ActionType = value; }
        }

        public bool Active
        {
            get { return m_Active; }
            set { m_Active = value; }
        }

        public int Priority
        {
            get { return m_Priority; }
            set { m_Priority = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public DateTime DateDeleted
        {
            get { return m_DateDeleted; }
            set { m_DateDeleted = value; }
        }

        public string UserDeleted
        {
            get { return m_UserDeleted; }
            set { m_UserDeleted = value; }
        }

        public DateTime DateDisabled
        {
            get { return m_DateDisabled; }
            set { m_DateDisabled = value; }
        }

        public string UserDisabled
        {
            get { return m_UserDisabled; }
            set { m_UserDisabled = value; }
        }

        public IList<XPCondition> RuleConditions
        {
            get { return m_RuleConditions; }
            set { m_RuleConditions = value; }
        }
    }
}
