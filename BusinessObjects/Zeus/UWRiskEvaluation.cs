using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class UWRiskEvaluation
    {
        string m_UID = string.Empty;
        string m_Period = string.Empty;
        string m_MerchantAppUID = string.Empty;

        int m_SalesCount = 0;
        int m_CBCount = 0;
        int m_RefundCount = 0;

        decimal m_SalesAmount = 0.0M;
        decimal m_CBAmount = 0.0M;
        decimal m_CBRatio = 0.0M;
        decimal m_RefundAmount = 0.0M;
        decimal m_RefundRatio = 0.0M;
        decimal m_ATS = 0.0M;
        decimal m_RollingReserve = 0.0M;
        decimal m_Reserve = 0.0M;

        //decimal TotalChargebackPercentage;
        //decimal TotalRefundsPercentage;
        //decimal AnnualVolume;
        //decimal AutomatedRiskCalculations;
        //decimal EstimatedDeliveryDays;
        //decimal EstimatedReturnDays;
        //decimal ChargebacksRisk;
        //decimal RefundRisk;
        //decimal ProcessedVolumePerDay;
        //decimal DelayedDelivery;
        //decimal ReservePerDay;
        //decimal Total;
        //int DaystobeRiskFree;
        //decimal UpfrontReserve;
        //int MonthstobeRiskFree;
        //decimal RollingReserve;
        //decimal NetRiskExposure;


        public string UID
        {
            set { m_UID = value; }
            get { return m_UID; }
        }

        public string Period
        {
            set { m_Period = value; }
            get { return m_Period; }
        }

        public string MerchantAppUID
        {
            set { m_MerchantAppUID = value; }
            get { return m_MerchantAppUID; }
        }

        public int SalesCount
        {
            set { m_SalesCount = value; }
            get { return m_SalesCount; }
        }

        public int CBCount
        {
            set { m_CBCount = value; }
            get { return m_CBCount; }
        }

        public int RefundCount
        {
            set { m_RefundCount = value; }
            get { return m_RefundCount; }
        }

        public decimal SalesAmount
        {
            set { m_SalesAmount = value; }
            get { return m_SalesAmount; }
        }

        public decimal CBAmount
        {
            set { m_CBAmount = value; }
            get { return m_CBAmount; }
        }

        public decimal CBRatio
        {
            set { m_CBRatio = value; }
            get { return m_CBRatio; }
        }

        public decimal RefundAmount
        {
            set { m_RefundAmount = value; }
            get { return m_RefundAmount; }
        }

        public decimal RefundRatio
        {
            set { m_RefundRatio = value; }
            get { return m_RefundRatio; }
        }

        public decimal ATS
        {
            set { m_ATS = value; }
            get { return m_ATS; }
        }

        public decimal RollingReserve
        {
            set { m_RollingReserve = value; }
            get { return m_RollingReserve; }
        }

        public decimal Reserve
        {
            set { m_Reserve = value; }
            get { return m_Reserve; }
        }

    }
}
