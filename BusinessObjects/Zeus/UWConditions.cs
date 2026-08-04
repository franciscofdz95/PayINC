using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class UWConditions
    {
        string m_ConditionID = string.Empty;
        string m_ConditionName = string.Empty;
        string m_EmailText = string.Empty;
        string m_MerchantAppsUID = string.Empty;
        string m_ConditionDetailID = string.Empty;
        string m_Type = string.Empty;
        string m_Comments = string.Empty;
        string m_AgentNote = string.Empty;

        bool m_NeedInfo;
        bool m_ReceivedInfo;

        DateTime m_ARDate;
        DateTime m_CUDate;


        //Properties
        public string ConditionDetailID
        {
            get { return m_ConditionDetailID; }
            set { m_ConditionDetailID = value; }
        }

        public string MerchantAppsUID
        {
            get { return m_MerchantAppsUID; }
            set { m_MerchantAppsUID = value; }
        }

        public string ConditionID
        {
            get { return m_ConditionID; }
            set { m_ConditionID = value; }
        }

        public string ConditionName
        {
            get { return m_ConditionName; }
            set { m_ConditionName = value; }
        }

        public string EmailText
        {
            get { return m_EmailText; }
            set { m_EmailText = value; }
        }

        public string Comments
        {
            get { return m_Comments; }
            set { m_Comments = value; }
        }

        public string AgentNote
        {
            get { return m_AgentNote; }
            set { m_AgentNote = value; }
        }

        public bool NeedInfo
        {
            get { return m_NeedInfo; }
            set { m_NeedInfo = value; }
        }

        public bool ReceivedInfo
        {
            get { return m_ReceivedInfo; }
            set { m_ReceivedInfo = value; }
        }

        public DateTime CUDate
        {
            get { return m_CUDate; }
            set { m_CUDate = value; }
        }

        public DateTime ARDate
        {
            get { return m_ARDate; }
            set { m_ARDate = value; }
        }

        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }

      
    }
}
