using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Underwriting : ICloneable
    {

        public enum ePaymentFrequency : int
        {
            [Description("Every 1 Week")]
            ONE_WEEK = 1,
            [Description("Every 2 Weeks")]
            TWO_WEEK = 2,
            [Description("Every 4 Weeks")]
            FOUR_WEEK = 3,
            [Description("Every Mon to Thu")]
            MO_TO_TH = 4,
            [Description("Every Mon and Wed")]
            MO_WE = 5,
            [Description("Every Mon ,Wed and Fri")]
            MO_WE_FR = 6,
            [Description("Every Tue and Fri")]
            TU_FR = 7,
            [Description("Every Tue and Thu")]
            TU_TH = 8,
            [Description("Every Wed and Fri")]
            WE_FR = 9,
            [Description("Every weekday")]
            WEEKDAY = 10
        };

        public enum ePaymentSchedule : int
        {
            SCHEDULED = 1,
            MANUAL = 2
        }

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Underwriting Clone()
        {
            return (Underwriting)this.MemberwiseClone();
        }

        public Underwriting UnderwritingClone = null;

        public void CloneUnderwriting()
        {
            this.UnderwritingClone = (Underwriting)this.MemberwiseClone();
        }

        string m_UID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_NotesUW = string.Empty;
        string m_HighRiskDescriptor = string.Empty;
        string m_UWIssues = string.Empty;
        string m_AgentLevel = string.Empty;
        string m_DivertUponBoarding = string.Empty;
        string m_BuyPassIndicator = string.Empty;
        string m_RiskApproval = string.Empty;
        string m_ExecutiveApproval = string.Empty;
        string m_ApprovalRequestedBy = string.Empty;
        string m_ApprovedUser = string.Empty;
        string m_FlagsOffUponBoarding = string.Empty;
        string m_ProductTag = string.Empty;
        string m_AssociationNumber = string.Empty;

        bool m_HardCap = false;
        bool m_NotifyRiskDept = false;

        int m_ReservePeriod = 0;
        int m_HoldPeriod = 0;
        int m_EstimatedDeliveryDays = 0;
        int m_EstimatedReturnDays = 0;

        DateTime m_ApprovalRequestedOn;
        DateTime m_RiskApprovalDate;
        DateTime m_ExecutiveApprovalDate;
        DateTime m_BusinessStartDate;
        DateTime m_CUDate;

        decimal m_Reservepct = 0.0M;
        decimal m_AchAverageTicket = 0.0M;
        decimal m_AchHighTicket = 0.0M;
        decimal m_AchMonthlyVolume = 0.0M;
        decimal m_UpfrontPercent = 0.0M;

        bool m_HighRiskRegistered = false;
        bool m_VIRPHighRiskRegistered = false;
        bool m_PhysicalSiteVisit = false;
        DateTime m_PhysicalVisitOn;
        int m_PaymentScheduleID = -1;
        int m_PaymentFrequencyID = -1;

        string m_ACHApprovedUser = string.Empty;
        DateTime m_ACHCUDate;
        //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] start
        bool m_HRMonitoringFee = false;
        //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] end

        //Niranjan : PXP-9312
        string m_HighRiskRegisteredDate = string.Empty;
        string m_VIRPHighRiskRegisteredDate = string.Empty;

        #region Properties

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public string NotesUW
        {
            get { return m_NotesUW; }
            set { m_NotesUW = value; }
        }

        public string HighRiskDescriptor
        {
            get { return m_HighRiskDescriptor; }
            set { m_HighRiskDescriptor = value; }
        }

        public string UWIssues
        {
            get { return m_UWIssues; }
            set { m_UWIssues = value; }
        }

        public string AgentLevel
        {
            get { return m_AgentLevel; }
            set { m_AgentLevel = value; }
        }

        public string DivertUponBoarding
        {
            get { return m_DivertUponBoarding; }
            set { m_DivertUponBoarding = value; }
        }

        public string BuyPassIndicator
        {
            get { return m_BuyPassIndicator; }
            set { m_BuyPassIndicator = value; }
        }

        public string RiskApproval
        {
            get { return m_RiskApproval; }
            set { m_RiskApproval = value; }
        }

        public string ExecutiveApproval
        {
            get { return m_ExecutiveApproval; }
            set { m_ExecutiveApproval = value; }
        }

        public string ApprovalRequestedBy
        {
            get { return m_ApprovalRequestedBy; }
            set { m_ApprovalRequestedBy = value; }
        }

        public string ApprovedUser
        {
            get { return m_ApprovedUser; }
            set { m_ApprovedUser = value; }
        }

        public string FlagsOffUponBoarding
        {
            get { return m_FlagsOffUponBoarding; }
            set { m_FlagsOffUponBoarding = value; }
        }

        public string ProductTag
        {
            get { return m_ProductTag; }
            set { m_ProductTag = value; }
        }

        public bool HardCap
        {
            get { return m_HardCap; }
            set { m_HardCap = value; }
        }

        public bool NotifyRiskDept
        {
            get { return m_NotifyRiskDept; }
            set { m_NotifyRiskDept = value; }
        }

        public int ReservePeriod
        {
            get { return m_ReservePeriod; }
            set { m_ReservePeriod = value; }
        }

        public int HoldPeriod
        {
            get { return m_HoldPeriod; }
            set { m_HoldPeriod = value; }
        }

        public int EstimatedDeliveryDays
        {
            set { m_EstimatedDeliveryDays = value; }
            get { return m_EstimatedDeliveryDays; }
        }

        public int EstimatedReturnDays
        {
            set { m_EstimatedReturnDays = value; }
            get { return m_EstimatedReturnDays; }
        }

        public DateTime RiskApprovalDate
        {
            get { return m_RiskApprovalDate; }
            set { m_RiskApprovalDate = value; }
        }

        public DateTime ExecutiveApprovalDate
        {
            get { return m_ExecutiveApprovalDate; }
            set { m_ExecutiveApprovalDate = value; }
        }

        public DateTime ApprovalRequestedOn
        {
            get { return m_ApprovalRequestedOn; }
            set { m_ApprovalRequestedOn = value; }
        }

        public DateTime BusinessStartDate
        {
            get { return m_BusinessStartDate; }
            set { m_BusinessStartDate = value; }
        }

        public DateTime CUDate
        {
            get { return m_CUDate; }
            set { m_CUDate = value; }
        }

        public decimal AchAverageTicket
        {
            get { return m_AchAverageTicket; }
            set { m_AchAverageTicket = value; }
        }

        public decimal AchHighTicket
        {
            get { return m_AchHighTicket; }
            set { m_AchHighTicket = value; }
        }

        public decimal AchMonthlyVolume
        {
            get { return m_AchMonthlyVolume; }
            set { m_AchMonthlyVolume = value; }
        }

        public decimal Reservepct
        {
            get { return m_Reservepct; }
            set { m_Reservepct = value; }
        }

        public decimal UpfrontPercent
        {
            set { m_UpfrontPercent = value; }
            get { return m_UpfrontPercent; }
        }

        public bool HighRiskRegistered
        {
            set { m_HighRiskRegistered = value; }
            get { return m_HighRiskRegistered; }
        }

        public bool PhysicalSiteVisit
        {
            set { m_PhysicalSiteVisit = value; }
            get { return m_PhysicalSiteVisit; }
        }

        public DateTime PhysicalVisitOn
        {
            set { m_PhysicalVisitOn = value; }
            get { return m_PhysicalVisitOn; }
        }

        public bool UWCBMS
        {
            get;
            set;
        }

        public int PaymentScheduleID
        {
            set { m_PaymentScheduleID = value; }
            get { return m_PaymentScheduleID; }
        }

        public int PaymentFrequencyID
        {
            set { m_PaymentFrequencyID = value; }
            get { return m_PaymentFrequencyID; }
        }

        public string ACHApprovedUser
        {
            get { return m_ACHApprovedUser; }
            set { m_ACHApprovedUser = value; }
        }

        public DateTime ACHCUDate
        {
            get { return m_ACHCUDate; }
            set { m_ACHCUDate = value; }
        }


        //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] start
        public bool HRMonitoringFee
        {
            get { return m_HRMonitoringFee; }
            set { m_HRMonitoringFee = value; }
        }
        //Added code by koshlendra for PXP-4963[Add Monitoring Fee instructions automatically on Ops Form] end
        //Niranjan : PXP-9312

        public string HighRiskRegisteredDate
        {
            get { return m_HighRiskRegisteredDate; }
            set { m_HighRiskRegisteredDate = value; }
        }
        public string VIRPHighRiskRegisteredDate
        {
            get { return m_VIRPHighRiskRegisteredDate; }
            set { m_VIRPHighRiskRegisteredDate = value; }
        }

        public bool VIRPHighRiskRegistered
        {
            set { m_VIRPHighRiskRegistered = value; }
            get { return m_VIRPHighRiskRegistered; }
        }

        public string AssociationNumber
        {
            get { return m_AssociationNumber; }
            set { m_AssociationNumber = value; }
        }
        #endregion        

    }
}
