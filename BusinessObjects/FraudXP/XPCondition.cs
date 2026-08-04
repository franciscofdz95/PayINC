using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum XPRuleOperator
    {
        Equal = 0
       ,GreaterThan = 1
       ,GreaterThanOrEqual = 2
       ,LessThan = 3
       ,LessThanOrEqual = 4
    }

    public enum XPRuleDataTypes
    {
        Decimal = 1
       ,String = 2
       ,IPAddress = 3
    }

    public class XPCondition
    {
        string m_FieldName = string.Empty;
        string m_FieldValue = string.Empty;
        string m_operatorName = string.Empty;
        string m_DataTypeDesc = string.Empty;

        int m_RuleID = 0;
        int m_FieldID = 0;
        int m_ConditionID = 0;
        int m_DataType = 0;

        XPRuleOperator m_FieldComparison = XPRuleOperator.Equal;

        bool m_Active = true;

        public bool Active
        {
            get { return m_Active; }
            set { m_Active = value; }
        }

        public string FieldName
        {
            get { return m_FieldName; }
            set { m_FieldName = value; }
        }

        public string FieldValue
        {
            get { return m_FieldValue; }
            set { m_FieldValue = value; }
        }

        public int RuleID
        {
            get { return m_RuleID; }
            set { m_RuleID = value; }
        }

        public int ConditionID
        {
            get { return m_ConditionID; }
            set { m_ConditionID = value; }
        }

        public int FieldComparison
        {
            get { return Convert.ToInt32(m_FieldComparison); }
            set { m_FieldComparison = (XPRuleOperator)value; }
        }

        public string OperatorName
        {
            get { return m_operatorName; }
            set { m_operatorName = value; }
        }

        public string DataTypeDesc
        {
            get { return m_DataTypeDesc; }
            set { m_DataTypeDesc = value; }
        }

        public int DataType
        {
            get { return m_DataType; }
            set { m_DataType = value; }
        }

        public int FieldID
        {
            get { return m_FieldID; }
            set { m_FieldID = value; }
        }
    }
}
